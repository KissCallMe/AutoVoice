#if DEVICE_TEST
using System;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.IO;
using NAudio.CoreAudioApi;
namespace Voice;

static class DeviceSwitch {
    [STAThread] public static int Main(string[] args) {
        if(args.Length!=1) return 2;
        using var log=new StreamWriter(args[0]){AutoFlush=true};
        try {
            var app=new Application();
            var win=new Main { ShowActivated=false,ShowInTaskbar=false,WindowState=WindowState.Minimized };
            bool ran=false;
            win.Loaded+=async (_,_)=>{
                if(ran)return;
                ran=true;
                try { Environment.ExitCode=await win.CheckDevices(log); }
                catch(Exception ex){log.WriteLine($"FAIL {ex}");Environment.ExitCode=1;}
                finally { win.Close(); }
            };
            app.Run(win);
            return ran?Environment.ExitCode:1;
        }catch(Exception ex){log.WriteLine($"FAIL {ex}");return 1;}
    }
}

public partial class Main {
    public async Task<int> CheckDevices(TextWriter log){
        void Check(bool ok,string item){
            if(!ok)throw new InvalidOperationException(item);
            log.WriteLine("PASS "+item);
        }
        string ActualId(Capture c)=>((MMDevice)typeof(Capture)
            .GetField("device",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(c)).ID;
        bool IsClosed(Capture c)=>(bool)typeof(Capture)
            .GetField("closing",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(c);
        int ups=0;
        output.Send=(k,down)=>{
            if(down||k!=135)throw new InvalidOperationException("unexpected output");
            ups++;return true;
        };
        async Task SelectLive(Mic mic){
            var old=capture;
            int before=ups;
            // Simulate an owned key only in the state machine, never in Windows.
            output.Held=135;active=true;
            Device.SelectedItem=Device.Items.Cast<Mic>().Single(m=>m.Id==mic.Id);
            Check(ups==before+1&&!active&&output.Held==0,"one virtual release on device change");
            Check(old==null||IsClosed(old),"previous capture disposed");
            var current=capture;
            Check(current!=null&&s.MicId==mic.Id&&ActualId(current)==mic.Id,"WASAPI identity "+mic.Name);
            long stamp=Interlocked.Read(ref current.Last);
            await Task.Delay(1050);
            Check(current==capture&&current.Error==null&&Interlocked.Read(ref current.Last)-stamp>500
                &&Environment.TickCount64-current.Last<250&&!active&&output.Held==0,"fresh VAD frames, PTT off");
            Check(Settings.Load(Settings.PathName,out var warning).MicId==mic.Id&&warning==null,"selection persisted");
        }
        log.WriteLine(DateTimeOffset.Now.ToString("O"));
        using var audio=new MMDeviceEnumerator();
        var devices=Program.Devices().DistinctBy(m=>m.Id).ToArray();
        log.WriteLine($"active={devices.Length}");
        if(devices.Length==0){log.WriteLine("PENDING no microphone");return 3;}
        using var startDefault=audio.GetDefaultAudioEndpoint(DataFlow.Capture,Role.Multimedia);
        if(s.MicId!=""){Device.SelectedIndex=0;await Task.Delay(500);}
        RefreshDevices();
        await SelectLive(devices[0]);
        if(devices.Length>1){
            await SelectLive(devices[1]);
            await SelectLive(devices[0]);
            log.WriteLine("PASS A -> B -> A with distinct active endpoints");
        }
        var absent=audio.EnumerateAudioEndPoints(DataFlow.Capture,DeviceState.Unplugged);
        foreach(var endpoint in absent){
            using(endpoint){
                log.WriteLine("Unplugged: "+endpoint.FriendlyName);
                Stop();s.MicId=endpoint.ID;RefreshDevices();OpenMic();
                await Task.Delay(3600);
                Check(s.MicId==endpoint.ID&&capture==null&&!active&&issue!=""&&output.Held==0,"unplugged identifier remains unavailable after retry, no default fallback");
                await SelectLive(devices[0]);
            }
        }
        using var endDefault=audio.GetDefaultAudioEndpoint(DataFlow.Capture,Role.Multimedia);
        Check(startDefault.ID==endDefault.ID,"unchanged Windows default");
        if(devices.Length<2){
            log.WriteLine("PENDING A -> B -> A requires another active input");
            return 3;
        }
        return 0;
    }
}
#endif
