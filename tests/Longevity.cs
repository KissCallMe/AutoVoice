using System;
using System.Diagnostics;
using System.IO;
using NAudio.Wave;
namespace Voice;
static class Longevity {
#if LONG_TEST
    [STAThread] public static void Main(string[] args)=>Run(args);
#endif
    [STAThread] public static void Run(string[] args){
        using var log=new StreamWriter(args[1]){AutoFlush=true};
        try{
            using var process=Process.GetCurrentProcess();
            using var model=new Detector();
            using var reader=new WaveFileReader(args[0]);
            var gate=new Gate();var settings=new Settings();
            var bytes=new byte[1024];var audio=new float[512];
            int presses=0,releases=0,frame=0;
            var state=new Output{Busy=_=>false,Send=(_,down)=>{if(down)presses++;else releases++;return true;}};
            var watch=Stopwatch.StartNew();
            for(int minute=1;minute<=120;minute++){
                reader.Position=0;
                while(reader.Read(bytes,0,1024)==1024){
                    for(int i=0;i<audio.Length;i++)audio[i]=BitConverter.ToInt16(bytes,i*2)/32768f;
                    float p=model.Analyze(audio);
                    if(!float.IsFinite(p)||p<0||p>1)throw new InvalidDataException();
                    state.Apply(gate.Step(settings,p,-40,frame++*32L)?67:0);
                }
                if(minute%10==0||minute==1){
                    process.Refresh();
                    log.WriteLine($"minute={minute} frames={frame} down={presses} up={releases} ws={process.WorkingSet64/1048576.0:F2} private={process.PrivateMemorySize64/1048576.0:F2} elapsed={watch.Elapsed.TotalSeconds:F2}s");
                }
            }
            state.Apply(0);
            if(frame!=225000||presses<120||presses!=releases)throw new Exception("counts");
            log.WriteLine($"PASS {frame} frames, {presses} pairs, accelerated, simulated keys only");
        }catch(Exception ex){log.WriteLine(ex);Environment.ExitCode=1;}
    }
}
