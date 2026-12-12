using System;
using System.IO;
using System.Diagnostics;
using System.Threading;
using System.Collections.Generic;
using NAudio.CoreAudioApi;
namespace Voice;
static partial class Program{
    [STAThread] static void Main(string[] args){
#if TESTING
        if(args.Length>0 && args[0]=="--probe"){
            using var log=new StreamWriter(args[1]){AutoFlush=true};
            try{Probe(log);}catch(Exception e){log.WriteLine(e);}
            return;
        }
#endif
        Run(args);
    }
    static partial void Run(string[] args);
    public static List<Mic> Devices(){
        using var e=new MMDeviceEnumerator();
        List<Mic> found=new();
        foreach(var d in e.EnumerateAudioEndPoints(DataFlow.Capture,DeviceState.Active))using(d)found.Add(new(d.ID,d.FriendlyName));
        return found;
    }
#if TESTING
    static void Probe(TextWriter log){
        using var vad=new Detector();
        var frame=new float[512];
        var random=new Random(42);
        foreach(var sound in new[]{"silence","fan","typing","click","speech","quiet"}){
            vad.Reset();
            byte[] pcm=null;
            if(sound is "speech" or "quiet"){
                dynamic voice=Activator.CreateInstance(Type.GetTypeFromProgID("SAPI.SpVoice"));
                dynamic stream=Activator.CreateInstance(Type.GetTypeFromProgID("SAPI.SpMemoryStream"));
                stream.Format.Type=18;voice.AudioOutputStream=stream;
                voice.Speak("Testing the microphone. This is a continuous voice transmission for the audio test.",0);
                pcm=(byte[])stream.GetData();
            }
            int n=pcm==null?320:pcm.Length/1024, hits=0, first=-1,onset=-1;
            float max=0;double ms=0;
            for(int j=0;j<n;j++){
                for(int i=0;i<512;i++){
                    int t=j*512+i;
                    float noise=(float)(random.NextDouble()*2-1);
                    frame[i]=sound switch{
                        "fan"=>(float)Math.Sin(t*0.024)*0.025f+noise*0.022f,
                        "typing"=>noise*0.34f*MathF.Exp(-(t%2167)/75f),
                        "click"=>t%7151<30?noise*0.55f:0,
                        "silence"=>0,
                        _=>BitConverter.ToInt16(pcm,t*2)/32768f*(sound=="quiet"?0.08f:1)
                    };
                    if(onset<0 && Math.Abs(frame[i])>0.0003)onset=t;
                }
                var start=Stopwatch.GetTimestamp();float p=vad.Analyze(frame);ms+=Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                max=Math.Max(max,p); if(p>=0.5){hits++;if(first<0)first=j;}
            }
            log.WriteLine($"{sound}: {hits}/{n} peak={max:F4} onset={onset} first={first} delay={(first<0?-1:((first+1)*512-onset)/16.0):F2}ms inference={ms/n:F3}ms");
        }
        var devices=Devices();log.WriteLine($"devices={devices.Count}");
        foreach(var d in devices){
            try{
                int a=0,b=0;using var one=new Capture(d.Id,(_,_)=>a++,true);using var two=new Capture(d.Id,(_,_)=>b++,true);
                Thread.Sleep(2100);log.WriteLine($"{one.Description} frames {a}/{b} errors {one.Error} {two.Error}");
            }catch(Exception e){log.WriteLine(e);}
        }
    }
#endif
}
