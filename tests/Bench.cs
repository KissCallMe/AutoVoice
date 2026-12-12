using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Linq;
using System.Collections.Generic;
namespace Voice;
static partial class Program {
    static partial void UnexpectedExit(int pid){
        var guard=new Guard();
        for(int i=0;i<100&&!guard.Ready;i++)Thread.Sleep(20);
        if(!guard.Ready||!Native.Allowed(new Settings{Mode=Mode.Test},false,pid))return;
        var test=new Output{Guard=guard};test.Apply(135);Thread.Sleep(100);
        Environment.Exit(42);
    }
    static partial void Bench(string[] args){
        using var log=new StreamWriter(Path.Combine(args[1],"bench.txt")){AutoFlush=true};
        try{
            void Check(bool ok,string name){log.WriteLine((ok?"PASS ":"FAIL ")+name);if(!ok)throw new Exception(name);}
            var s=new Settings(); var gate=new Gate();List<int> sent=new();
            var o=new Output{Busy=_=>false,Send=(k,d)=>{sent.Add(d?k:-k);return true;}};
            for(int t=0;t<3000;t+=32)o.Apply(gate.Step(s,t is >=1000 and <1300?0:1,-26,t)?67:0);
            Check(sent.SequenceEqual(new[]{67}),"continuous / pause");
            o.Apply(68);o.Apply(0);Check(sent.SequenceEqual(new[]{67,-67,68,-68}),"key switch / disable");
            Check(!gate.Step(s,0,-90,3600),"release timeout");
            s.Mode=Mode.Volume;Check(gate.Step(s,0,-35,4000)&&gate.Step(s,0,-41,5000)&&!gate.Step(s,0,-65,5600),"volume hysteresis");
            s.Mode=Mode.Open;Check(gate.Step(s,0,-99,6000),"open");s.Mode=Mode.Off;Check(!gate.Step(s,1,-1,6010),"disabled");
            o.Physical=true;o.Apply(67);Check(o.Held==0,"physical pre-held");o.Physical=false;
            o.Apply(67);o.Physical=true;o.Apply(0);Check(sent.Last()==67&&o.Held==0,"physical takeover");o.Physical=false;
            o.Send=(_,_)=>false;o.Apply(67);Check(o.Held==0&&o.Error!=null,"input blocked");
            int attempts=0;
            var blocked=new Output{Busy=_=>false,Send=(_,down)=>{if(!down)attempts++;return down;}};
            blocked.Apply(67);for(int i=0;i<500;i++)blocked.Apply(0);
            Check(attempts==3&&blocked.Error!=null&&blocked.Held==67,"bounded failed release");
            blocked.ClearReleased();Check(blocked.Held==0,"release recovery");
            var custom=new Settings{Confirm=96,Delay=100};gate.Clear();
            Check(!gate.Step(custom,.9f,-40,0)&&!gate.Step(custom,.9f,-40,32)&&gate.Step(custom,.9f,-40,64)&&gate.Step(custom,.34f,-40,96)&&gate.Step(custom,0,-40,195)&&!gate.Step(custom,0,-40,196),"confirmation, hysteresis and exact timeout");
            gate.Clear();var newDay=new Settings{Delay=480};long transitions=0;
            for(int t=0;t<86400000;t+=32){
                bool expectedState=t%3200<1600+448;
                bool actual=gate.Step(newDay,t%3200<1600?1:0,-25,t);
                if(actual!=expectedState)throw new Exception($"gate at {t}");
                if(t%3200==0)transitions++;
            }
            Check(transitions==27000,"24h virtual clock / 27000 cycles");
            string config=Path.Combine(args[1],"temporary.json");
            s.Save(config);Check(Settings.Load(config,out _).Mode==Mode.Off,"config");
            File.WriteAllText(config,"{");Settings.Load(config,out string error);Check(error!=null,"corrupt config");File.Delete(config);
            using var model=new Detector();
            using var wav=new NAudio.Wave.WaveFileReader(args[2]);
            byte[] bytes=new byte[1024];float[] samples=new float[512];
            foreach(var gain in new[]{1f,0.08f}){
                wav.Position=0;model.Reset();gate.Clear();s.Mode=Mode.Test;
                int first=-1,hit=0,frame=0,edges=0,onset=-1;bool was=false;
                while(wav.Read(bytes,0,1024)==1024){
                    for(int i=0;i<512;i++){samples[i]=BitConverter.ToInt16(bytes,i*2)/32768f*gain;if(onset<0&&Math.Abs(samples[i])>0.001f)onset=frame*512+i;}
                    float p=model.Analyze(samples);
                    if(p>=0.5){hit++;if(first==-1)first=frame;}
                    bool now=gate.Step(s,p,-20,frame*32);if(now&&!was)edges++;was=now;frame++;
                }
                Check(hit>100,$"human gain={gain} hits={hit}/{frame} onset={onset} first={first} delay={((first+1)*512-onset)/16.0:F2}ms segments={edges}");
            }
            string file=Path.Combine(args[1],"events.txt");File.WriteAllText(file,"");
            using var guard=new Guard();
            using var target=ReceiverProcess(file);
            var output=new Output{Guard=guard};
            try{
                Thread.Sleep(1100);target.WaitForInputIdle(5000);target.Refresh();Native.SetForegroundWindow(target.MainWindowHandle);
                for(int i=0;i<1200&&(!guard.Ready||!Native.Allowed(s,false,target.Id));i++)Thread.Sleep(50);
                // Window activation can precede dispatch to the child focus control.
                Thread.Sleep(1400);
                Check(guard.Ready,"guard ready");
                Check(Native.Allowed(s,false,target.Id),"receiver has focus");
                Check(!Native.Allowed(s,true,Environment.ProcessId),"wrong target rejected");
                List<long> times=new();List<int> expected=new();
                foreach(int k in new[]{135,135,135,135,135,5,6}){
                    if(k<7&&!Native.MouseOver(target.Id)){log.WriteLine("SKIP mouse outside receiver");continue;}
                    if(!Native.Allowed(s,false,target.Id))throw new Exception("focus lost");
                    times.Add(Stopwatch.GetTimestamp());expected.Add(k);
                    output.Apply(k);output.Apply(k);Thread.Sleep(80);
                    times.Add(Stopwatch.GetTimestamp());expected.Add(-k);output.Apply(0);Thread.Sleep(75);
                }
                var lines=File.ReadAllLines(file);Check(lines.Length==times.Count,"exact event count "+lines.Length);
                List<double> latencies=new();
                for(int i=0;i<lines.Length;i++){
                    var fields=lines[i].Split(' ');int value=int.Parse(fields[1])*(fields[2]=="1"?1:-1);
                    Check(value==expected[i],"received "+value);
                    latencies.Add(Stopwatch.GetElapsedTime(times[i],long.Parse(fields[0])).TotalMilliseconds);
                }
                log.WriteLine($"dispatch n={latencies.Count} min={latencies.Min():F3} mean={latencies.Average():F3} max={latencies.Max():F3} ms");
                foreach(float gain in new[]{1f,0.08f}){
                    wav.Position=0;model.Reset();gate.Clear();int offset=File.ReadAllLines(file).Length;
                    long start=Stopwatch.GetTimestamp(),detection=0;
                    for(int frame=0;frame<24;frame++){
                        wav.ReadExactly(bytes);
                        for(int i=0;i<512;i++)samples[i]=BitConverter.ToInt16(bytes,i*2)/32768f*gain;
                        while(Stopwatch.GetElapsedTime(start).TotalMilliseconds<(frame+1)*32)Thread.Sleep(1);
                        if(!Native.Allowed(s,false,target.Id))throw new Exception("focus lost");
                        if(gate.Step(s,model.Analyze(samples),-30,Environment.TickCount64)){
                            detection=Stopwatch.GetTimestamp();output.Apply(135);break;
                        }
                    }
                    Thread.Sleep(100);output.Apply(0);Thread.Sleep(100);
                    var records=File.ReadAllLines(file).Skip(offset).ToArray();
                    Check(records.Length==2&&records[0].EndsWith("135 1")&&records[1].EndsWith("135 0"),"stream to receiver");
                    long delivered=long.Parse(records[0].Split()[0]);
                    log.WriteLine($"gain={gain} first sample to receipt={Stopwatch.GetElapsedTime(start,delivered).TotalMilliseconds:F3}ms detection to receipt={Stopwatch.GetElapsedTime(detection,delivered).TotalMilliseconds:F3}ms");
                }
                if(!Native.Allowed(s,false,target.Id))throw new Exception("focus lost");
                int initial=File.ReadAllLines(file).Length;
                using(var stalled=new Guard()){
                    for(int i=0;i<100&&!stalled.Ready;i++)Thread.Sleep(25);
                    Check(stalled.Ready&&Native.Allowed(s,false,target.Id),"stalled guard ready");
                    var paused=new Output{Guard=stalled};paused.Apply(135);
                    var watch=Stopwatch.StartNew();bool focusLost=false;
                    while(watch.ElapsedMilliseconds<2200){
                        if(!Native.Allowed(s,false,target.Id))focusLost=true;
                        Thread.Sleep(20);
                    }
                    bool held=Native.GetAsyncKeyState(135)<0;
                    log.WriteLine($"stall guardExited={stalled.Exited} lostFocus={focusLost} held={held}");
                    if(held)paused.Apply(0);
                    Thread.Sleep(120);
                    var stall=File.ReadAllLines(file).Skip(initial).ToArray();
                    Check(!held&&!focusLost&&stalled.Exited&&stall.Length==2&&stall[0].EndsWith("135 1")&&stall[1].EndsWith("135 0"),"watchdog release during stall");
                }
                Check(Native.Allowed(s,false,target.Id),"receiver active before simulated crash");
                int old=File.ReadAllLines(file).Length;
                using var crash=Process.Start(Environment.ProcessPath,$"--unexpected {target.Id}");
                crash.WaitForExit(5000);Thread.Sleep(550);
                var recovery=File.ReadAllLines(file).Skip(old).ToArray();
                Check(recovery.Length==2&&recovery[0].EndsWith("135 1")&&recovery[1].EndsWith("135 0"),"guard released after unexpected exit");
            }finally{output.Apply(0);target.CloseMainWindow();}
        }catch(Exception ex){log.WriteLine(ex);}
    }
}
