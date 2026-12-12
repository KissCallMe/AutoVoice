using System;
using System.Linq;
using System.Threading.Tasks;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;
using Forms=System.Windows.Forms;
using static Voice.Lang;

namespace Voice;
public partial class Main {
    bool translating,quickTest;
    Mode previousMode;
    double cpuUsage;
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    static extern bool PostMessageW(IntPtr window,int message,IntPtr wParam,IntPtr lParam);
    void Translate(string language){
        translating=true;
        try{
            s.Language=language;Lang.Set(language);Lang.Apply(this);
            names=Pt?["Inteligente · VAD","Por volume","Microfone aberto","Desativado","Teste local · VAD"]
                    :["Smart · VAD","Volume","Open mic","Disabled","Local test · VAD"];
            Modes.ItemsSource=names;Modes.SelectedIndex=(int)s.Mode;
            if(!loading)RefreshDevices();
            if(!binding)CancelBinding();
            RefreshApps();UpdateValues();UpdateStats();ShowUpdates();
            Advanced.ToolTip=Options.IsVisible?T("Voltar","Back"):T("Configurações e diagnóstico","Settings and diagnostics");
            if(tray.ContextMenuStrip!=null)CreateMenu();
            if(receiver!=null&&!receiver.HasExited){
                receiver.Refresh();
                if(receiver.MainWindowHandle!=0)PostMessageW(receiver.MainWindowHandle,Receiver.LocaleMessage,Pt?1:0,0);
            }
        }finally{translating=false;}
        if(!loading){Save();Paint();}
    }
    void UpdateStats(){
        string source=capture?.Description??T("Sem captura","No capture");
        Stats.Text=$"{source}\n{T("WASAPI compartilhado","Shared WASAPI")}  ·  16 kHz mono  ·  32 ms\nCPU {cpuUsage:F2}%   ·   RAM {self.WorkingSet64/1048576.0:F1} MiB   ·   PID {self.Id}";
    }
    void ShowKey(string text){
        KeyFace.Text=text;
        KeyFace.FontSize=text.Length<=3?36:text.Length<=9?25:18;
        System.Windows.Automation.AutomationProperties.SetName(Bind,T("Tecla para falar ","Push-to-talk key ")+text);
    }
    void BeginTest(){
        Stop();CancelBinding();previousMode=s.Mode;quickTest=true;
        translating=true;Modes.SelectedIndex=(int)Mode.Test;translating=false;
        s.Mode=Mode.Test;UpdateValues();StartCore();
        if(!active)EndQuickTest();
    }
    void EndQuickTest(){
        if(!quickTest)return;
        quickTest=false;
        s.Mode=previousMode;translating=true;
        Modes.SelectedIndex=(int)s.Mode;translating=false;
        UpdateValues();CloseReceiver();
    }
    bool ShowModal(Window dialog){
        dialog.Owner=this;
        var menu=tray.ContextMenuStrip;
        if(menu!=null)menu.Enabled=false;
        try{return dialog.ShowDialog()==true;}
        finally{if(menu!=null&&!menu.IsDisposed)menu.Enabled=true;}
    }
    bool ConfirmAccess(){
        var pane=new StackPanel{Margin=new Thickness(20)};
        var dialog=new Window{Title=T("Permissão temporária","Temporary access"),Width=410,
            SizeToContent=SizeToContent.Height,ResizeMode=ResizeMode.NoResize,WindowStartupLocation=WindowStartupLocation.CenterOwner,
            Background=Background,Foreground=Foreground,FontFamily=FontFamily,FontSize=14,Content=pane,ShowInTaskbar=false};
        pane.Children.Add(new TextBlock{Text=T("Permitir qualquer aplicativo?","Allow any app?"),FontSize=20,FontWeight=FontWeights.SemiBold});
        pane.Children.Add(new TextBlock{Margin=new Thickness(0,10,0,18),TextWrapping=TextWrapping.Wrap,
            Text=T("A tecla poderá ser enviada a chats e documentos. Esta permissão vale até fechar o AutoVoice.",
                   "The key could be sent to chats and documents. Access lasts until you quit AutoVoice.")});
        var actions=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right};
        var cancel=new Button{Content=T("Cancelar","Cancel"),IsCancel=true,IsDefault=true,Style=(Style)FindResource(typeof(Button))};
        var allow=new Button{Content=T("Permitir","Allow"),Margin=new Thickness(10,0,0,0),Style=cancel.Style};
        allow.Click+=(_,_)=>dialog.DialogResult=true;
        actions.Children.Add(cancel);actions.Children.Add(allow);pane.Children.Add(actions);
        return ShowModal(dialog);
    }
    sealed record AppRow(string Path,string Name);
    bool locating;
    string LeagueStatus(){
        string target=s.Detected.Length==2?T("partida e lobby","match and lobby"):
            Path.GetFileName(s.Detected[0]).Equals(League.Game,StringComparison.OrdinalIgnoreCase)?T("partida","match"):T("lobby","lobby");
        return T($"LoL · {target} · Aguardando foco",$"LoL · {target} · Waiting for focus");
    }
    void RefreshApps(){
        var previous=(Apps.SelectedItem as AppRow)?.Path;
        var list=s.Detected.Concat(s.Apps).Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(path=>new AppRow(path,Path.GetFileName(path))).ToList();
        Apps.ItemsSource=list;
        Apps.SelectedItem=list.Find(row=>row.Path==previous);
    }
    void RemoveSelectedApp(){
        if(Apps.SelectedItem is not AppRow row)return;
        Stop();
        if(s.Detected.Contains(row.Path,StringComparer.OrdinalIgnoreCase)){
            // Respect explicit removal on later activations, retaining the other selection.
            foreach(var path in s.Detected)
                if(!s.Apps.Contains(path,StringComparer.OrdinalIgnoreCase))s.Apps.Add(path);
            s.Detected=[];AutoLeague.IsChecked=s.AutoLeague=false;
        }
        s.Apps.RemoveAll(path=>path.Equals(row.Path,StringComparison.OrdinalIgnoreCase));
        RefreshApps();Changed();Paint();
    }
    async Task EnableAllowed(){
        Stop();CancelBinding();
        if(s.Mode is Mode.Test or Mode.Off||Any.IsChecked==true){StartCore();return;}
        if(s.AutoLeague){
            var manual=s.Apps.ToArray();
            int request=epoch;
            locating=true;error="";Paint();
            var paths=await Task.Run(()=>League.Find(manual));
            // A stop, emergency, change of mode or device invalidates pending activation.
            if(closing||request!=epoch)return;
            locating=false;s.Detected=paths;RefreshApps();
        }
        if(!s.HasApps){
            Paint();Restore();ChooseApplication(true);
        }else StartCore();
    }
    void ChooseApplication(bool enable){
        Stop();
        var dialog=new Window {Owner=this,Title=T("Escolher aplicativo","Choose app"),Width=430,Height=425,
            MaxHeight=SystemParameters.WorkArea.Height,WindowStartupLocation=WindowStartupLocation.CenterOwner,
            Background=Background,Foreground=Foreground,FontFamily=FontFamily,FontSize=14,ShowInTaskbar=false,ResizeMode=ResizeMode.NoResize};
        var content=new DockPanel{Margin=new Thickness(20)};dialog.Content=content;
        var heading=new TextBlock{Text=T("Onde usar a tecla de voz?","Where should the voice key work?"),FontSize=20,FontWeight=FontWeights.SemiBold,Margin=new Thickness(0,0,0,6)};
        var hint=new TextBlock{Text=T("Escolha um aplicativo autorizado. A tecla só será usada quando a janela estiver em foco.","Choose an allowed app. The key will work only while its window has focus."),TextWrapping=TextWrapping.Wrap,Foreground=Brushes.LightGray,Margin=new Thickness(0,0,0,14)};
        foreach(var t in new[]{heading,hint}){DockPanel.SetDock(t,Dock.Top);content.Children.Add(t);}
        var actions=new DockPanel{Margin=new Thickness(0,14,0,0)};
        DockPanel.SetDock(actions,Dock.Bottom);content.Children.Add(actions);
        var file=new Button{Content=T("Procurar .exe","Browse for .exe"),Style=(Style)FindResource(typeof(Button)),Margin=new Thickness(0,0,10,0)};
        var use=new Button{Content=enable?T("Autorizar e ativar","Allow and enable"):T("Adicionar","Add"),Style=file.Style,Background=(Brush)new BrushConverter().ConvertFrom("#7845DD"),IsEnabled=false};
        actions.Children.Add(file);actions.Children.Add(use);
        var options=new ListBox{Background=(Brush)new BrushConverter().ConvertFrom("#1D1D29"),Foreground=Brushes.White,BorderThickness=new Thickness(0),Padding=new Thickness(5)};
        ScrollViewer.SetHorizontalScrollBarVisibility(options,ScrollBarVisibility.Disabled);
        content.Children.Add(options);
        var found=new System.Collections.Generic.SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach(var process in Process.GetProcesses()){
            using(process)try{
                if(process.Id==Environment.ProcessId||process.MainWindowHandle==0)continue;
                string path=Native.ImagePath(process.Id);
                if(path!=null&&!path.Equals(Environment.ProcessPath,StringComparison.OrdinalIgnoreCase)&&path.EndsWith(".exe",StringComparison.OrdinalIgnoreCase))found.Add(path);
            }catch(InvalidOperationException){}catch(System.ComponentModel.Win32Exception){}
        }
        void Append(string path){
            var item=new ListBoxItem {Tag=path,ToolTip=path,Padding=new Thickness(9,7,9,7),
                Content=new TextBlock{Text=Path.GetFileName(path),TextTrimming=TextTrimming.CharacterEllipsis}};
            options.Items.Add(item);
        }
        foreach(var path in found.OrderBy(p=>Path.GetFileName(p)))Append(path);
        options.SelectionChanged+=(_,_)=>use.IsEnabled=options.SelectedIndex>=0;
        file.Click+=(_,_)=>{
            var picker=new OpenFileDialog{Filter=T("Aplicativo Windows|*.exe","Windows application|*.exe"),Title=T("Escolher aplicativo","Choose app")};
            if(picker.ShowDialog(dialog)==true){
                Append(picker.FileName);options.SelectedIndex=options.Items.Count-1;options.ScrollIntoView(options.SelectedItem);
            }
        };
        use.Click+=(_,_)=>dialog.DialogResult=true;
        if(!ShowModal(dialog)||options.SelectedItem is not ListBoxItem selected)return;
        string chosen=(string)selected.Tag;
        if(!s.Apps.Contains(chosen,StringComparer.OrdinalIgnoreCase)){s.Apps.Add(chosen);RefreshApps();Changed();}
        if(enable)Start();
    }
}
