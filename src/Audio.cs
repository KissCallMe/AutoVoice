using System;
using System.IO;
using System.Threading;
using Microsoft.ML.OnnxRuntime;
using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace Voice;
record Mic(string Id,string Name) { public override string ToString()=>Name; }
sealed class Detector : IDisposable {
    readonly InferenceSession model;
    readonly float[] audio=new float[576], memory=new float[256], next=new float[256], score=new float[1];
    readonly OrtValue[] inputs,outputs;
    readonly RunOptions run=new();
    static readonly string[] names={"input","state","sr"}, results={"output","stateN"};
    public Detector(){
        OrtEnv.Instance().DisableTelemetryEvents();
        using var opts=new SessionOptions{IntraOpNumThreads=1,InterOpNumThreads=1,EnableCpuMemArena=false};
        opts.AddSessionConfigEntry("session.intra_op.allow_spinning","0");
        model=new(Path.Combine(AppContext.BaseDirectory,"silero_vad.onnx"),opts);
        inputs=[Tensor(audio,1,576),Tensor(memory,2,1,128),OrtValue.CreateTensorValueFromMemory(new long[]{16000},Array.Empty<long>())];
        outputs=[Tensor(score,1,1),Tensor(next,2,1,128)];
    }
    static OrtValue Tensor(float[] a,params long[] dims)=>OrtValue.CreateTensorValueFromMemory(a,dims);
    public void Reset(){Array.Clear(memory);Array.Clear(audio);}
    public float Analyze(ReadOnlySpan<float> frame){
        frame.CopyTo(audio.AsSpan(64));
        model.Run(run,names,inputs,results,outputs);
        Array.Copy(next,memory,256); Array.Copy(audio,512,audio,0,64);
        return score[0];
    }
    public void Dispose(){foreach(var v in inputs)v.Dispose();foreach(var v in outputs)v.Dispose();run.Dispose();model.Dispose();}
}
sealed class Capture : IDisposable {
    readonly MMDevice device;
    readonly WasapiCapture source;
    readonly float[] block=new float[512];
    readonly Detector vad;
    int pos;
    volatile bool closing;
    float last, filtered;
    public volatile bool Filter;
    public volatile string Error;
    public readonly string Description;
    public long Last=Environment.TickCount64;
    public Capture(string id, Action<float,double> deliver,bool filter){
        Filter=filter;
        using var list=new MMDeviceEnumerator();
        device=string.IsNullOrEmpty(id)?list.GetDefaultAudioEndpoint(DataFlow.Capture,Role.Multimedia):list.GetDevice(id);
        try{
            using(var client=device.AudioClient)Description=device.FriendlyName+"  •  "+client.MixFormat.SampleRate+" Hz";
            vad=new();
            source=new(device,true,20){ShareMode=AudioClientShareMode.Shared,WaveFormat=new WaveFormat(16000,16,1)};
            source.RecordingStopped+=(_,e)=>{if(!closing) Error=e.Exception?.Message??"Captura interrompida";};
            source.DataAvailable+=(_,e)=>{
                if(closing || Error!=null)return;
                try{
                    for(int i=0;i+1<e.BytesRecorded;i+=2){
                        float x=BitConverter.ToInt16(e.Buffer,i)/32768f;
                        filtered=x-last+0.965f*filtered;last=x;
                        block[pos++]=Filter?filtered:x;
                        if(pos!=512)continue;
                        pos=0;
                        double power=0;foreach(float f in block)power+=f*f;
                        var p=vad.Analyze(block);
                        Interlocked.Exchange(ref Last,Environment.TickCount64);
                        if(!closing)deliver(p,10*Math.Log10(Math.Max(1e-10,power/512)));
                    }
                }catch(Exception ex){Error=ex.Message;}
            };
            source.StartRecording();
        }catch{Dispose();throw;}
    }
    public void Dispose(){closing=true;source?.Dispose();vad?.Dispose();device.Dispose();}
}
