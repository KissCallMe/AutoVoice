using System;
using static Voice.Lang;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Threading;
using System.Windows.Interop;
using System.Windows.Input;
using System.Windows.Media;
using System.Diagnostics;
using System.Collections.Generic;
using Microsoft.Win32;
using Forms=System.Windows.Forms;
using Drawing=System.Drawing;

namespace Voice;
static partial class Program {
    static partial void Launch(){
        System.Windows.Media.RenderOptions.ProcessRenderMode=RenderMode.SoftwareOnly;
        var app=new Application();
        var win=new Main();
        app.DispatcherUnhandledException+=(_,e)=>{win.Fail("Falha inesperada. Transmissão interrompida.");e.Handled=true;};
        app.SessionEnding+=(_,_)=>win.Stop();
        app.Run(win);
    }
}
public partial class Main:Window {
    string[] names;
    readonly Settings s;
    readonly Gate gate=new();
    readonly Output output=new();
    readonly PhysicalInput physical;
    readonly Forms.NotifyIcon tray=new();
    readonly DispatcherTimer ticker=new(){Interval=TimeSpan.FromMilliseconds(32)};
    readonly DispatcherTimer saving=new(){Interval=TimeSpan.FromMilliseconds(450)};
    readonly Process self=Process.GetCurrentProcess();
    Process receiver;
    Capture capture;
    IntPtr hwnd;
    volatile bool active,calibrating;
    volatile float latestProbability,latestLevel=-100;
    bool binding,registered,loading=true,closing,permitted;
    long retry,statsTime,calibration,paintTime;
    double db=-100,baseline,confidence,peakNoise;
    int measured,generation,iconIndex=-1;
    volatile int epoch;
    TimeSpan prev;
    string info="",issue="",error="";
    readonly List<Drawing.Icon> icons=new();
    const string RunKey=@"Software\Microsoft\Windows\CurrentVersion\Run";
    public Main(){
        s=Settings.Load(Settings.PathName,out info);info??="";
        Lang.Set(s.Language);
        InitializeComponent();
        physical=new PhysicalInput(pressed=>{
            output.Physical=pressed;
            if(pressed&&output.Held!=0)output.Apply(0);
        });
        MaxHeight=SystemParameters.WorkArea.Height;
        Languages.ItemsSource=new[]{"Português (Brasil)","English (US)"};
        Languages.SelectedIndex=Pt?0:1;
        Languages.SelectionChanged+=(_,_)=>{if(Languages.SelectedIndex>=0)Translate(Languages.SelectedIndex==0?Portuguese:English);};
        Panic.ItemsSource=Enumerable.Range(1,11).Select(i=>"F"+i).ToArray();Panic.SelectedIndex=s.Panic-112;
        Sense.Value=s.Sensitivity;Delay.Value=s.Delay;Level.Value=s.Level;Confirm.Value=s.Confirm;
        Filter.IsChecked=s.Filter;Tray.IsChecked=s.Tray;Quiet.IsChecked=s.QuietStart;Motion.IsChecked=s.Motion;
        Startup.IsChecked=Registry.GetValue(@"HKEY_CURRENT_USER\"+RunKey,"AutoVoice",null) as string==QuotedPath;
        AutoLeague.IsChecked=s.AutoLeague;
        AutoLeague.Click+=(_,_)=>{
            Stop();s.AutoLeague=AutoLeague.IsChecked==true;
            s.Detected=[];RefreshApps();Changed();Paint();
        };
        InitUpdates();Translate(s.Language);
        SourceInitialized+=(_,_)=>{
            hwnd=new WindowInteropHelper(this).Handle;
            HwndSource.FromHwnd(hwnd).AddHook(Message);
            Register();WTSRegisterSessionNotification(hwnd,0);
            if(Environment.OSVersion.Version.Build>=17763){int dark=1;DwmSetWindowAttribute(hwnd,20,ref dark,4);}
        };
        Loaded+=(_,_)=>{
            if(!loading)return;
            InitTray();RefreshDevices();loading=false;OpenMic();UpdateValues();
            statsTime=Environment.TickCount64;prev=self.TotalProcessorTime;
            ticker.Start();Paint();
            if(s.QuietStart)Hide();
            if(s.CheckUpdates)_=CheckUpdates();
        };
        ticker.Tick+=(_,_)=>Tick();
        saving.Tick+=(_,_)=>Save();
        StateChanged+=(_,_)=>{if(WindowState==WindowState.Minimized&&s.Tray)Hide();};
        Closing+=(_,_)=>{closing=true;updateLifetime.Cancel();ticker.Stop();Stop();WTSUnRegisterSessionNotification(hwnd);CloseMic();Save();Native.UnregisterHotKey(hwnd,1);
            output.Guard?.Dispose();tray.Visible=false;tray.Dispose();foreach(var i in icons)i.Dispose();
            CloseReceiver();self.Dispose();};
        Guide.Click+=(_,_)=>{
            Stop();Paint();
            ShowModal(new GuideWindow(Native.Label(s.Key)));
        };
        Support.Click+=(_,_)=>{
            Stop();Paint();
            ShowModal(new SupportWindow());
        };
        Advanced.Click+=(_,_)=>Switch(Options.Visibility!=Visibility.Visible);
        Refresh.Click+=(_,_)=>{Stop();RefreshDevices();OpenMic();};
        Device.SelectionChanged+=(_,_)=>{if(!loading&&Device.SelectedItem is Mic m){Stop();s.MicId=m.Id;OpenMic();Changed();}};
        Modes.SelectionChanged+=(_,_)=>{
            if(translating||Modes.SelectedIndex<0)return;
            var next=(Mode)Modes.SelectedIndex;
            Stop();s.Mode=next;
            if(Modes.SelectedIndex!=(int)next){translating=true;Modes.SelectedIndex=(int)next;translating=false;}
            if(s.Mode!=Mode.Test)CloseReceiver();error="";
            UpdateValues();Changed();
        };
        Bind.Click+=(_,_)=>{Stop();binding=true;ShowKey(T("Pressione…","Press a key…"));Bind.Focus();};
        Bind.LostKeyboardFocus+=(_,_)=>CancelBinding();
        PreviewKeyDown+=(_,e)=>{if(binding){e.Handled=true;SetKey(KeyInterop.VirtualKeyFromKey(e.Key==Key.System?e.SystemKey:e.Key));}};
        PreviewMouseDown+=(_,e)=>{if(binding&&e.ChangedButton is MouseButton.XButton1 or MouseButton.XButton2){e.Handled=true;SetKey(e.ChangedButton==MouseButton.XButton1?5:6);}};
        foreach(var slider in new[]{Sense,Delay,Confirm,Level})slider.ValueChanged+=(_,_)=>{UpdateValues();Changed();};
        Filter.Click+=(_,_)=>{s.Filter=Filter.IsChecked==true;if(capture!=null)capture.Filter=s.Filter;Changed();};
        Tray.Click+=(_,_)=>{s.Tray=Tray.IsChecked==true;Changed();};
        Quiet.Click+=(_,_)=>{s.QuietStart=Quiet.IsChecked==true;Changed();};
        Motion.Click+=(_,_)=>{s.Motion=Motion.IsChecked==true;Changed();};
        Startup.Click+=(_,_)=>{
            try{using var key=Registry.CurrentUser.CreateSubKey(RunKey);
                if(Startup.IsChecked==true)key.SetValue("AutoVoice",QuotedPath);else key.DeleteValue("AutoVoice",false);
            }catch{Startup.IsChecked=Startup.IsChecked!=true;Fail("Não foi possível alterar a inicialização.");}
        };
        Any.Click+=(_,_)=>{
            Stop();
            if(Any.IsChecked==true&&!ConfirmAccess())Any.IsChecked=false;
        };
        AddApp.Click+=(_,_)=>ChooseApplication(false);
        RemoveApp.Click+=(_,_)=>RemoveSelectedApp();
        Panic.SelectionChanged+=(_,_)=>{
            Stop();int key=112+Panic.SelectedIndex;
            if(key==s.Key){info="Escolha um atalho diferente da tecla PTT.";Panic.SelectedIndex=s.Panic-112;return;}
            s.Panic=key;Register();Changed();
        };
        Toggle.Click+=async (_,_)=>{
            if(active||locating){Stop();Paint();}
            else await EnableAllowed();
        };
        Test.Click+=(_,_)=>BeginTest();
        Calibrate.Click+=(_,_)=>{Stop();if(capture==null)return;baseline=0;measured=0;peakNoise=0;calibrating=true;calibration=Environment.TickCount64+3000;info="Calibrando o ambiente…";};
    }
    static string QuotedPath=>"\""+Environment.ProcessPath+"\"";
    [System.Runtime.InteropServices.DllImport("dwmapi.dll")]static extern int DwmSetWindowAttribute(IntPtr h,int attr,ref int value,int size);
    void Switch(bool advanced){
        Scroll.ScrollToTop();Options.Visibility=advanced?Visibility.Visible:Visibility.Collapsed;Home.Visibility=advanced?Visibility.Collapsed:Visibility.Visible;
        if(advanced)UpdateStats();
        Advanced.Content=advanced?"\uE72B":"\uE713";Advanced.ToolTip=advanced?T("Voltar","Back"):T("Configurações e diagnóstico","Settings and diagnostics");
    }
    void SetKey(int key){
        Stop();
        if(Native.Valid(key)&&key!=s.Panic){s.Key=key;output.Physical=false;error="";Changed();info="";}
        else if(key!=27)info="Tecla indisponível ou reservada para emergência.";
        CancelBinding();
    }
    void CancelBinding(){binding=false;ShowKey(Native.Label(s.Key));}
    [System.Runtime.InteropServices.DllImport("Wtsapi32.dll")]static extern bool WTSRegisterSessionNotification(IntPtr h,int flags);
    [System.Runtime.InteropServices.DllImport("Wtsapi32.dll")]static extern bool WTSUnRegisterSessionNotification(IntPtr h);
    void Register(){Native.UnregisterHotKey(hwnd,1);registered=Native.RegisterHotKey(hwnd,1,0x4003,(uint)s.Panic);}
    IntPtr Message(IntPtr win,int msg,IntPtr w,IntPtr l,ref bool handled){
        if(msg==0x312&&w==1){Stop();info="Emergência acionada. Transmissão desativada.";handled=true;Paint();}
        if(msg==0x2B1&&w is 7 or 2 or 4){Stop();info="Sessão bloqueada ou desconectada.";}
        if(msg==0x218&&w==4){Stop();CloseMic();info="Suspensão detectada.";retry=Environment.TickCount64+3000;}

        return 0;
    }
    void Changed(){if(!loading){saving.Stop();saving.Start();}}
    void Save(){
        saving.Stop();var current=s.Mode;
        try{if(quickTest)s.Mode=previousMode;s.Save(Settings.PathName);}
        catch{info="Não foi possível salvar. Use uma pasta com permissão de escrita.";}
        finally{s.Mode=current;}
    }
    void UpdateValues(){
        s.Sensitivity=(int)Sense.Value;s.Delay=(int)Delay.Value;s.Level=(int)Level.Value;s.Confirm=(int)Confirm.Value;
        bool volume=s.Mode==Mode.Volume;
        Sense.Visibility=volume?Visibility.Collapsed:Visibility.Visible;Level.Visibility=volume?Visibility.Visible:Visibility.Collapsed;
        SenseTitle.Text=volume?T("Limiar de volume","Volume threshold"):T("Sensibilidade","Sensitivity");
        SenseValue.Text=volume?$"{s.Level} dBFS":$"{s.Sensitivity}%   ·   {T("limiar","threshold")} {85-s.Sensitivity*.7:F0}%";
        DelayValue.Text=s.Delay+" ms";ConfirmValue.Text=s.Confirm+" ms";
        Delay.IsEnabled=Sense.IsEnabled=Confirm.IsEnabled=s.Mode!=Mode.Open&&s.Mode!=Mode.Off;
    }
    void RefreshDevices(){
        bool old=loading;loading=true;
        try{
            var list=Program.Devices();list.Insert(0,new("",T("Padrão do Windows","Windows default")));
            if(!list.Exists(m=>m.Id==s.MicId))list.Add(new(s.MicId,T("Dispositivo desconectado","Disconnected device")));
            Device.ItemsSource=list;Device.SelectedItem=list.First(m=>m.Id==s.MicId);
        }catch{issue="Não foi possível listar os microfones.";}finally{loading=old;}
    }
    void CloseMic(){generation++;var old=capture;capture=null;old?.Dispose();db=-100;confidence=0;gate.Clear();}
    void OpenMic(){
        CloseMic();int id=generation;
        try{
            capture=new Capture(s.MicId,(p,v)=>{
                latestProbability=p;latestLevel=(float)v;
                int current=epoch;
                if(!active&&!calibrating)return;
                long stamp=Environment.TickCount64;
                Dispatcher.BeginInvoke(DispatcherPriority.Input,new Action(()=>{if(!closing&&id==generation&&current==epoch&&Environment.TickCount64-stamp<80)Frame(p,v);}));
            },s.Filter);
            issue="";
        }catch{issue="Microfone indisponível. Verifique as permissões e o dispositivo.";retry=Environment.TickCount64+3000;}
    }
    void Frame(float p,double value){
        if(capture==null)return;
        db=value;confidence=p;long now=Environment.TickCount64;
        if(calibration!=0){
            baseline+=value;peakNoise=Math.Max(peakNoise,p);measured++;
            if(now>=calibration){
                calibration=0;calibrating=false;
                if(measured<50||peakNoise>0.65)info="Calibração interrompida. Repita em silêncio.";
                else{
                    Level.Value=Math.Clamp(Math.Round(baseline/measured+12),-70,-18);
                    Sense.Value=Math.Clamp(Math.Round(65-peakNoise*75),25,65);
                    info="calibrated";
                }
            }
        }
        if(!active)return;
        permitted=CanSend();
        if(!permitted){gate.Clear();output.Apply(0);if(output.Error!=null)Fail(output.Error);return;}
        output.Apply(gate.Step(s,p,value,now)?s.Key:0);
        if(output.Error!=null)Fail(output.Error);
    }
    bool CanSend(){
        if(!active||output.Guard?.Ready!=true||capture==null||capture.Error!=null)return false;
        int pid=receiver!=null&&!receiver.HasExited?receiver.Id:0;
        return Native.Allowed(s,Any.IsChecked==true,pid);
    }
    void Start(){Stop();StartCore();}
    void StartCore(){
        CancelBinding();info=error="";
        if(output.Held!=0){Fail("Falha ao liberar a tecla anterior.");return;}
        output.Error=null;output.Physical=false;
        if(s.Mode==Mode.Off){info="Escolha um modo de transmissão.";return;}
        if(!registered)Register();
        if(!registered){Fail("Atalho de emergência indisponível. Confira as configurações.");return;}
        if(capture==null||capture.Error!=null){Fail("Selecione um microfone disponível.");return;}
        if(s.Mode!=Mode.Test&&Any.IsChecked!=true&&!s.HasApps){Switch(true);info="Adicione um aplicativo autorizado antes de ativar.";return;}
        if(!physical.Start(s.Key)){Fail("Monitor da tecla indisponível. Ativação bloqueada.");return;}
        output.Guard??=new();
        if(s.Mode==Mode.Test){
            if(receiver==null||receiver.HasExited){receiver?.Dispose();receiver=Program.ReceiverProcess();}
            else Native.SetForegroundWindow(receiver.MainWindowHandle);
        }
        active=true;Paint();
    }
    void CloseReceiver(){if(receiver==null)return;try{if(!receiver.HasExited)receiver.CloseMainWindow();}catch{}receiver.Dispose();receiver=null;}
    public void Stop(){locating=false;active=permitted=false;epoch++;gate.Clear();calibration=0;calibrating=false;output.Apply(0);physical.Dispose();EndQuickTest();info="";}
    public void Fail(string reason){Stop();error=reason;}
    void Tick(){
        long now=Environment.TickCount64;
        if(capture!=null&&(capture.Error!=null||now-System.Threading.Interlocked.Read(ref capture.Last)>1500)){
            issue=capture.Error!=null?"Falha na captura. Tentando reconectar…":"Sem dados do microfone.";Stop();CloseMic();retry=now+2500;
        }
        if(capture==null&&now>=retry){RefreshDevices();OpenMic();}
        if(output.Held!=0 && output.Error!=null && Native.GetAsyncKeyState(output.Held)>=0){
            output.ClearReleased();
        }
        if(output.Held!=0 && output.Error==null)output.Guard?.Pulse();
        if(active&&s.Mode==Mode.Test&&(receiver==null||receiver.HasExited))Stop();
        if(output.Guard!=null&&output.Guard.Exited){output.Guard.Dispose();output.Guard=null;
            if(output.Held!=0 && Native.GetAsyncKeyState(output.Held)>=0)output.ClearReleased();
            Fail("Proteção encerrada. Ative novamente.");}
        if(output.Held!=0&&(!CanSend()||now-capture.Last>220||s.Mode!=Mode.Open&&now>=gate.End)){
            output.Apply(0);gate.Clear();
        }
        if(active&&output.Error!=null)Fail(output.Error);
        if(now-statsTime>=1500){
            self.Refresh();var cpu=self.TotalProcessorTime;
            cpuUsage=(cpu-prev).TotalMilliseconds*100/(now-statsTime)/Environment.ProcessorCount;
            if(Options.IsVisible)UpdateStats();
            statsTime=now;prev=cpu;
        }
        if(now-paintTime>=(!IsVisible?250:IsActive||active?80:160)){Paint();paintTime=now;}
    }
    void Paint(){
        db=capture==null?-100:latestLevel;confidence=capture==null?0:latestProbability;
        bool down=output.Held!=0,broken=issue!=""||error!=""||!registered||output.Error!=null;
        string state=broken?T("Erro","Error"):down?T("Transmitindo","Transmitting"):
            active?permitted?T("Ouvindo","Listening"):T("Em pausa","Paused"):T("Desativado","Off");
        var color=broken?Brushes.Salmon:down?Brushes.MediumSpringGreen:active?Brushes.Plum:Brushes.LightSlateGray;
        Status.Text="●  "+state;Status.Foreground=color;
        Held.Text=down?T("Tecla pressionada","Key held"):active&&output.Physical?T("Uso físico","Held manually"):T("Tecla liberada","Key released");
        Held.Foreground=down?Brushes.MediumSpringGreen:Brushes.LightGray;
        Toggle.Content=locating?T("Cancelar","Cancel"):active?T("Desativar","Disable"):T("Ativar","Enable");
        if(!IsVisible&&tray.Text=="AutoVoice · "+state)return;
        // Change the visual scale only. Measuring the entire layout for each level is unnecessary.
        if(Home.IsVisible){
            double fraction=Math.Clamp((db+72)/72,0,1);
            double next=s.Motion?MeterScale.ScaleX*.4+fraction*.6:fraction;
            double pixels=Math.Max(1,Track.ActualWidth);
            if(Math.Abs(fraction-next)*pixels<1)next=fraction;
            MeterScale.ScaleX=Math.Round(next*pixels)/pixels;
            VoiceLabel.Text=capture==null?T("Sem sinal","No signal"):confidence>=.85-.007*s.Sensitivity?T("Voz detectada","Voice detected"):T("Sem voz","No voice");
        }else if(Options.IsVisible){
            Db.Text=capture==null?"—":$"{db:F0} dBFS";
            Confidence.Text=capture==null?"VAD  —":$"{T("Confiança VAD","VAD confidence")}   {confidence:P0}";
        }
        string notice=output.Error??(issue!=""?issue:error!=""?error:info);
        Notice.Text=!registered?T("Atalho ocupado. Escolha outro nas configurações.","Shortcut in use. Choose another in settings."):
            notice=="calibrated"?$"{T("Calibrado · ruído médio","Calibrated · average noise")} {baseline/measured:F0} dBFS":
            notice!=""?Lang.Message(notice):
            locating?T("Procurando o LoL…","Looking for LoL…"):
            active&&!permitted&&s.Detected.Length>0&&Any.IsChecked!=true&&s.Mode!=Mode.Test?LeagueStatus():
            active&&!permitted?T("Aguardando a janela autorizada.","Waiting for the allowed window."):
            s.Mode==Mode.Off?T("Escolha um modo nas configurações.","Choose a mode in settings."):
            s.Mode==Mode.Test?T("Somente receptor de teste","Test receiver only"):
            Any.IsChecked==true?T("Atenção · qualquer aplicativo","Warning · any app"):
            s.Mode==Mode.Open?T("Microfone aberto · transmissão contínua","Open mic · continuous transmission"):
            !active&&s.AutoLeague?T("Ao ativar, o AutoVoice detecta a partida e o lobby do LoL.","Enable to detect the LoL match and lobby automatically."):
            !active&&s.Apps.Count==0?T("Ao ativar, escolha onde usar o AutoVoice.","Choose an app when you enable AutoVoice."):
            $"{T("Parar","Stop")}   Ctrl + Alt + {Native.Label(s.Panic)}";
        int index=broken?3:down?2:active?1:0;
        if(icons.Count>0&&index!=iconIndex){tray.Icon=icons[index];iconIndex=index;}
        if(tray.Text!="AutoVoice · "+state)tray.Text="AutoVoice · "+state;
    }
    void Restore(){Show();WindowState=WindowState.Normal;Activate();}
    [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool DestroyIcon(IntPtr h);
    void InitTray(){
        foreach(var color in new[]{Drawing.Color.SlateGray,Drawing.Color.MediumPurple,Drawing.Color.MediumSeaGreen,Drawing.Color.IndianRed}){
            using var b=new Drawing.Bitmap(32,32);using var g=Drawing.Graphics.FromImage(b);g.Clear(color);
            using var pen=new Drawing.Pen(Drawing.Color.White,3);
            for(int i=0;i<5;i++){int h=11-Math.Abs(i-2)*4;g.DrawLine(pen,6+i*5,16-h,6+i*5,16+h);}
            var ptr=b.GetHicon();using var temp=Drawing.Icon.FromHandle(ptr);icons.Add((Drawing.Icon)temp.Clone());DestroyIcon(ptr);
        }
        CreateMenu();tray.DoubleClick+=(_,_)=>Restore();tray.Visible=true;
    }
    void CreateMenu(){
        var old=tray.ContextMenuStrip;
        var menu=tray.ContextMenuStrip=new Forms.ContextMenuStrip();
        old?.Dispose();
        menu.Items.Add(T("Abrir AutoVoice","Open AutoVoice"),null,(_,_)=>Restore());
        menu.Items.Add(T("Ativar","Enable"),null,async (_,_)=>{if(!active&&!locating)await EnableAllowed();});menu.Items.Add(T("Desativar","Disable"),null,(_,_)=>Stop());
        var modes=new Forms.ToolStripMenuItem(T("Modo","Mode"));menu.Items.Add(modes);
        for(int i=0;i<names.Length;i++){int j=i;modes.DropDownItems.Add(names[i],null,(_,_)=>Modes.SelectedIndex=j);}
        menu.Items.Add(T("Configurações","Settings"),null,(_,_)=>{Restore();Switch(true);});menu.Items.Add(T("Encerrar","Quit"),null,(_,_)=>Close());
    }
}
