#if SUPPORT_TEST
using System;
using System.Diagnostics;
using System.IO;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Interop;

namespace Voice;
static partial class Program {
    public static void DispatchChild(string[] args)=>Run(args);
}
static class SupportChecks {
    public static void Shot(Window w,string path){
        w.UpdateLayout();
        var content=(FrameworkElement)w.Content;
        var target=new RenderTargetBitmap((int)Math.Ceiling(content.ActualWidth)+48,(int)Math.Ceiling(content.ActualHeight)+36,96,96,PixelFormats.Pbgra32);
        DrawingVisual back=new();
        using(var ctx=back.RenderOpen())ctx.DrawRectangle(w.Background,null,new Rect(0,0,target.PixelWidth,target.PixelHeight));
        target.Render(back);target.Render(content);
        var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(target));
        using var f=File.Create(path);enc.Save(f);
    }
    [STAThread] public static int Main(string[] args){
        if(args.Length>0&&args[0].StartsWith("--")){Program.DispatchChild(args);return 0;}
        using var log=new StreamWriter(Path.Combine(args[0],"checks.txt")){AutoFlush=true};
        int result=1;
        try{
            RenderOptions.ProcessRenderMode=RenderMode.SoftwareOnly;
            var app=new Application();
            var window=new Main();bool started=false;
            app.DispatcherUnhandledException+=(_,e)=>{log.WriteLine(e.Exception);e.Handled=true;window.Close();};
            window.ContentRendered+=async (_,_)=>{
                if(started)return;started=true;
                try{if(args.Length==2&&args[1]=="league")await window.VerifyLeague(args[0],log);else await window.Verify(args[0],log,args.Length==2&&args[1]=="paypal");result=0;}
                catch(Exception ex){log.WriteLine("FAIL "+ex);}
                finally{window.Close();}
            };
            app.Run(window);
        }catch(Exception e){log.WriteLine("FAIL "+e);}
        return result;
    }
}
public partial class Main {
    internal async Task Verify(string dir,TextWriter log,bool openBrowser){
        void Check(bool ok,string item){if(!ok)throw new Exception(item);log.WriteLine("PASS "+item);}
        void Click(Button b)=>b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        await Task.Delay(1100);
        Check(Lang.Detect(new CultureInfo("pt-PT"))=="pt-BR"&&Lang.Detect(new CultureInfo("pt-BR"))=="pt-BR"&&Lang.Detect(new CultureInfo("es-MX"))=="en-US"&&Lang.Detect(new CultureInfo("en-GB"))=="en-US","Windows language / English fallback");
        Check(!active&&output.Held==0&&capture!=null&&capture.Error==null,"safe start and working microphone");
        Check(s.Key==88&&s.Delay==500&&s.Mode==Mode.Speech,"old preferences X / 500 ms");
        var initial=capture;
        log.WriteLine("startup language "+Lang.Current);
        var oldSettings=Settings.Load(Settings.PathName,out _);
        Check(oldSettings.Language==Lang.Current,"loaded saved locale on launch "+Lang.Current);
        bool Dismiss(string title){
            var modal=OwnedWindows.Cast<Window>().FirstOrDefault(w=>w.IsVisible);
            bool ok=modal?.Title==title&&!tray.ContextMenuStrip.Enabled;
            modal?.Close();
            return ok;
        }
        foreach(int lang in new[]{1,0}){
            Switch(true);Languages.SelectedIndex=lang;await Task.Delay(300);
            bool pt=lang==0;string code=pt?"pt-BR":"en-US";
            Check(s.Language==code&&Lang.Current==code&&capture==initial,"live language without reopening WASAPI "+code);
            Check(Modes.SelectedIndex==0&&names[0].StartsWith(pt?"Inteligente":"Smart"),"modes "+code);
            Check(tray.ContextMenuStrip.Items[5].Text==(pt?"Encerrar":"Quit"),"tray "+code);
            Check((string)Bind.ToolTip==(pt?"Clique e pressione uma tecla ou botão lateral":"Click, then press a key or a side mouse button"),"tooltip "+code);
            Check((string)Calibrate.Content==(pt?"Calibrar":"Calibrate")&&Stats.Text.Contains(pt?"compartilhado":"Shared"),"settings "+code);
            var saved=Settings.Load(Settings.PathName,out var warning);
            Check(saved.Language==code&&warning==null&&saved.Key==88&&saved.Delay==500,"persisted "+code);
            SupportChecks.Shot(this,Path.Combine(dir,code+"-options.png"));
            var scrollbar=(System.Windows.Controls.Primitives.ScrollBar)Scroll.Template.FindName("PART_VerticalScrollBar",Scroll);
            var track=(System.Windows.Controls.Primitives.Track)scrollbar.Template.FindName("PART_Track",scrollbar);
            log.WriteLine($"bar width={scrollbar.ActualWidth}, thumb height={track.Thumb.ActualHeight}");Check(scrollbar.IsVisible&&track.Thumb.ActualHeight>0&&Math.Abs(scrollbar.ActualWidth-14)<=1,"scroll thumb "+code);
            System.Windows.Controls.Primitives.ScrollBar.PageDownCommand.Execute(null,scrollbar);
            await Task.Delay(160);
            Check(Scroll.VerticalOffset>0&&scrollbar.Value>0,"page down "+code);
            Scroll.ScrollToBottom();await Task.Delay(160);
            Check(Scroll.VerticalOffset==Scroll.ScrollableHeight&&scrollbar.Value==scrollbar.Maximum,"reach last setting "+code);
            Scroll.ScrollToTop();await Task.Delay(160);
            Check(Scroll.VerticalOffset==0&&scrollbar.Value==0,"return to top "+code);
            Switch(false);await Task.Delay(180);
            Check(KeyFace.Text=="X"&&MatchHint.Text.Contains("LoL")&&MatchHint.Text.Contains(pt?"mesma tecla":"same key"),"home "+code);
            SupportChecks.Shot(this,Path.Combine(dir,code+"-home.png"));
            SetKey(32);
            var example=new GuideWindow(Native.Label(s.Key)){Owner=this};example.Show();
            Check(example.Footnote.Text.Contains(pt?"Espaço":"Space")&&example.KeyStep.Text.EndsWith(KeyFace.Text),"guide follows changed key "+code);
            example.Close();SetKey(88);
            bool dismissed=false;
            _=Dispatcher.BeginInvoke(new Action(()=>dismissed=Dismiss(pt?"Escolher aplicativo":"Choose app")));
            s.AutoLeague=false;Click(Toggle);s.AutoLeague=true;
            Check(dismissed&&tray.ContextMenuStrip.Enabled&&s.Apps.Count==0&&!active,"cancel app selection "+code);
            _=Dispatcher.BeginInvoke(new Action(()=>dismissed=Dismiss(pt?"Permissão temporária":"Temporary access")));
            Any.IsChecked=true;Any.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Check(dismissed&&Any.IsChecked==false&&!active,"reject broad permission "+code);
            SetKey(s.Panic);Paint();
            Check(Notice.Text.Contains(pt?"emergência":"emergency")&&s.Key==88,"reserved key error "+code);
            SetKey(88);
            available=new ReleaseInfo(new Version(99,0,0),new Uri("https://example.invalid"),1,"");
            updateState=UpdateState.Available;ShowUpdates();
            Check(UpdateOffer.IsVisible&&UpdateOffer.Content.ToString().StartsWith(pt?"Atualizar":"Update"),"update notice "+code);
            _=Dispatcher.BeginInvoke(new Action(()=>dismissed=Dismiss("AutoVoice 99.0.0")));
            Click(UpdateOffer);
            Check(dismissed&&Updates.Pending==null&&!active,"cancel update without download "+code);
            available=null;updateState=UpdateState.Idle;ShowUpdates();
            var guide=new GuideWindow(Native.Label(s.Key)){Owner=this};guide.Show();await Task.Delay(250);
            Check(guide.KeyStep.Text.EndsWith("X")&&guide.Footnote.Text.Contains(pt?"Salvar":"Save"),"localized screenshot guide "+code);
            SupportChecks.Shot(guide,Path.Combine(dir,code+"-guide.png"));guide.Close();
            var pay=new SupportWindow {Owner=this};pay.Show();await Task.Delay(250);
            try {
                Check(pay.PixPanel.IsVisible==pt&&pay.PayPanel.IsVisible!=pt,"default payment method "+code);
                Click(pay.PixTab);await Task.Delay(220);
                Check(pay.Qr.Source!=null&&pay.OwnerName.Text==Donations.Name&&pay.BankName.Text=="Bradesco","Pix details "+code);
                SupportChecks.Shot(pay,Path.Combine(dir,code+"-pix.png"));
                var previous=Clipboard.GetDataObject();
                try{
                    Click(pay.CopyKeyButton);
                    Check(Clipboard.GetText()==Donations.Key&&pay.Feedback.Text.Contains(pt?"copiada":"copied"),"clipboard key "+code);
                    Click(pay.CopyCodeButton);
                    Check(Clipboard.GetText()==Donations.Payload&&pay.Feedback.Text.Contains(pt?"copiado":"copied"),"clipboard payload "+code);
                    File.WriteAllText(Path.Combine(dir,"pix.txt"),Clipboard.GetText());
                }finally{
                    if(Clipboard.GetText()==Donations.Payload||Clipboard.GetText()==Donations.Key){
                        if(previous==null)Clipboard.Clear();else Clipboard.SetDataObject(previous,true);
                    }
                }
                Click(pay.PayTab);await Task.Delay(230);
                SupportChecks.Shot(pay,Path.Combine(dir,code+"-paypal.png"));
                Check(pay.PayButton.IsVisible&&Donations.PayPal=="https://www.paypal.com/donate/?hosted_button_id=UDQWQXFRE3GLE","PayPal button and URL "+code);
                if(openBrowser&&pt){
                    Click(pay.PayButton);Check(pay.Feedback.Text.StartsWith("PayPal"),"PayPal shell launch");
                }
            }finally{pay.Close();}
        }
        Check(!active&&output.Held==0,"no activation from donations");
        if(registered){
            BeginTest();await Task.Delay(1000);
            Check(active&&receiver!=null&&!receiver.HasExited&&s.Mode==Mode.Test,"quick test launch");
            Languages.SelectedIndex=1;await Task.Delay(500);receiver.Refresh();
            Check(receiver.MainWindowTitle.Contains("Independent receiver"),"receiver changed to English");
            Check(Settings.Load(Settings.PathName,out _).Mode==Mode.Speech,"test mode not persisted");
            Stop();Check(s.Mode==Mode.Speech&&Modes.SelectedIndex==0&&!active,"quick test restores mode");
        }else throw new Exception("Emergency shortcut already registered");
        Check(s.Key==88&&s.Delay==500&&capture==initial,"preferences and stream preserved");
        log.WriteLine("DONE");
    }
}
#endif
