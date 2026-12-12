using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Diagnostics;
using System.Threading.Tasks;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
namespace Voice;
static partial class Program {
    static partial void Exercise(string[] args){
        using var log=new StreamWriter(Path.Combine(args[1],"ui.txt")){AutoFlush=true};
        try{
            RenderOptions.ProcessRenderMode=System.Windows.Interop.RenderMode.SoftwareOnly;
            var app=new Application();var w=new Main();
            app.DispatcherUnhandledException+=(_,e)=>{log.WriteLine(e.Exception);e.Handled=true;w.Close();};
            w.ContentRendered+=async (_,_)=>{if(!w.Running)await w.Exercise(args[1],log,int.Parse(args[2]));};
            app.Run(w);log.WriteLine("Closed");
        }catch(Exception e){log.WriteLine(e);}
    }
}
public partial class Main {
    public bool Running;
    [DllImport("user32.dll")]static extern bool PostMessage(IntPtr h,int msg,IntPtr wp,IntPtr lp);
    public async Task Exercise(string dir,TextWriter log,int duration){
        Running=true;
        void Check(bool ok,string name){log.WriteLine((ok?"PASS ":"FAIL ")+name);}
        void Shot(string name){
            UpdateLayout();
            var bmp=new RenderTargetBitmap((int)ActualWidth,(int)ActualHeight,96,96,PixelFormats.Pbgra32);
            bmp.Render((Visual)Content);
            var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(bmp));
            using var f=File.Create(Path.Combine(dir,name+".png"));enc.Save(f);
        }
        try{
            await Task.Delay(1500);
            log.WriteLine($"pid {self.Id} {Notice.Text} {Stats.Text} {issue}");
            Check(capture!=null&&Environment.TickCount64-capture.Last<250,"live audio");
            if(!registered)Panic.SelectedIndex=8;
            Check(!active&&output.Held==0&&registered,"startup / emergency registered");
            using var second=Process.Start(new ProcessStartInfo(Environment.ProcessPath){ArgumentList={"--probe",Path.Combine(dir,"parallel.txt")}});
            Shot("home");Switch(true);await Task.Delay(200);Shot("options");Switch(false);
            s.Apps.Clear();Modes.SelectedIndex=0;Start();Check(!active,"restrictive default");Switch(false);
            s.Key=135;ShowKey("F24");Modes.SelectedIndex=2;
            string guide=Path.Combine(dir,"guided.log");
            bool guided=duration<0;
            if(guided){File.Delete(guide+".ready");File.WriteAllText(guide,"");File.WriteAllText(guide+".prompt","");}
            using var target=Program.ReceiverProcess(guided?guide:null);
            void Prompt(string text){if(guided)File.WriteAllText(guide+".prompt",text);}
            async Task WaitUntil(Func<bool> ready,int seconds){
                for(int i=0;i<seconds*40&&!ready();i++){if(target.HasExited||closing)throw new Exception("closed");await Task.Delay(25);}
                if(!ready())throw new TimeoutException();
            }
            try{
                await Task.Delay(1200);target.Refresh();s.Apps.Add(Environment.ProcessPath);
                if(guided)await WaitUntil(()=>File.Exists(guide+".ready"),180);
                Native.SetForegroundWindow(target.MainWindowHandle);
                await WaitUntil(()=>Native.Allowed(s,false,0),20);
                Prompt("Verificando a transmissão e o foco. Aguarde sem trocar de janela…");
                Start();await Task.Delay(1100);
                Native.GetWindowThreadProcessId(Native.GetForegroundWindow(),out int frontId);
                log.WriteLine($"front={frontId} target={target.Id} allowed={Native.Allowed(s,false,0)} guard={output.Guard?.Ready} error={error} active={active} path={Environment.ProcessPath} query={Native.LastPath}");
                Check(output.Held==135,"open real F24 "+Notice.Text);
                if(guided){
                    if(duration!=-2){
                    Prompt("Pressione Ctrl + Alt + F10 ao mesmo tempo para testar a parada de emergência.");
                    await WaitUntil(()=>!active,60);
                    Check(info.Contains("Emergência")&&output.Held==0,"real emergency hotkey");
                    }else Stop();
                    await Task.Delay(600);
                    s.Key=74;Start();await WaitUntil(()=>output.Held==74,5);
                    Prompt("Agora segure a letra J no teclado até aparecer a mensagem para soltar.");
                    await WaitUntil(()=>output.Physical,40);
                    Check(output.Held==0&&Native.GetAsyncKeyState(74)<0,"physical takeover J");
                    Stop();Check(Native.GetAsyncKeyState(74)<0,"stop respects physical J");
                    Prompt("Solte a letra J. Aguarde a conclusão dos testes automáticos.");
                    await WaitUntil(()=>Native.GetAsyncKeyState(74)>=0,30);s.Key=135;
                }
                else PostMessage(hwnd,0x312,1,0);
                await Task.Delay(160);
                Check(!active&&output.Held==0,"WM_HOTKEY handler");
                Start();await Task.Delay(300);bool before=output.Held==135;
                Native.SetForegroundWindow(hwnd);await Task.Delay(250);
                Check(before&&output.Held==0,"focus loss");
                Native.SetForegroundWindow(target.MainWindowHandle);await Task.Delay(350);
                await WaitUntil(()=>output.Held==135,8);
                before=output.Held==135;Modes.SelectedIndex=1;
                Check(before&&!active&&output.Held==0,"switch mode");
                Modes.SelectedIndex=2;Start();await Task.Delay(300);before=output.Held==135;
                // End the real shared WASAPI stream unexpectedly. Keep the hardware settings intact.
                if(capture!=null){
                    var field=typeof(Capture).GetField("source",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
                    ((NAudio.CoreAudioApi.WasapiCapture)field.GetValue(capture)).StopRecording();
                }
                await Task.Delay(500);
                Check(before&&!active&&output.Held==0&&capture==null,"device error fail closed");
                await Task.Delay(3200);Check(capture!=null&&!active&&capture.Error==null&&Environment.TickCount64-capture.Last<200,"automatic recovery");
                Start();await Task.Delay(400);before=output.Held==135;Stop();Check(before&&output.Held==0,"manual stop");
                Start();await Task.Delay(350);before=output.Held==135;SetKey(134);
                Check(before&&!active&&output.Held==0&&s.Key==134,"change key while transmitting");
                SetKey(135);
                Prompt("Pronto! Pode voltar ao que estava fazendo. A janela fechará sozinha.");await Task.Delay(1600);
            }finally{Stop();if(!target.HasExited)target.CloseMainWindow();s.Apps.Clear();}
            Check(second.HasExited&&File.ReadAllText(Path.Combine(dir,"parallel.txt")).Contains("frames "),"concurrent mic process");
            var selected=Program.Devices().FirstOrDefault();
            if(selected!=null){
                Device.SelectedIndex=1;await Task.Delay(800);
                Check(capture!=null&&capture.Error==null&&!active&&s.MicId==selected.Id,"select named endpoint");
                Device.SelectedIndex=0;await Task.Delay(800);Check(capture!=null&&s.MicId=="","back to default");
            }
            s.MicId="{0.0.1.00000000}.{00000000-0000-0000-0000-000000000000}";
            OpenMic();Check(capture==null&&issue!=""&&!active,"missing endpoint rejected");
            s.MicId="";await Task.Delay(3700);
            Check(capture!=null&&capture.Error==null&&!active&&Environment.TickCount64-capture.Last<200,"recovered after absent endpoint");
            PostMessage(hwnd,0x218,4,0);await Task.Delay(200);Check(!active&&capture==null,"suspend handler");
            await Task.Delay(3500);Check(!active&&capture!=null,"resume capture without transmission");
            Modes.SelectedIndex=0;s.Key=67;ShowKey("C");
            WindowState=WindowState.Minimized;await Task.Delay(300);Check(!IsVisible&&tray.Visible,"tray");Restore();
            Calibrate.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Button.ClickEvent));
            await Task.Delay(3500);
            Check(measured>=50&&calibration==0&&!active,"calibration "+info);
            await Task.Delay(1000);
            var sw=Stopwatch.StartNew();var begin=self.TotalProcessorTime;
            for(int i=0;i<duration;i+=5){
                await Task.Delay(5000);self.Refresh();
                log.WriteLine($"t={sw.Elapsed.TotalSeconds:F1}s cpu={(self.TotalProcessorTime-begin).TotalSeconds*100/sw.Elapsed.TotalSeconds/Environment.ProcessorCount:F3}% ws={self.WorkingSet64/1048576d:F1} MiB private={self.PrivateMemorySize64/1048576d:F1} MiB last={Environment.TickCount64-capture.Last}ms");
            }
        }catch(Exception e){log.WriteLine(e);}finally{Close();}
    }
}
