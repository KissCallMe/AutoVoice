using System;
using static Voice.Lang;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
namespace Voice;
sealed class Receiver:Form,IMessageFilter {
    readonly ListBox events=new(){Dock=DockStyle.Fill,BackColor=Color.FromArgb(31,30,42),ForeColor=Color.White,BorderStyle=BorderStyle.None,Font=new Font("Consolas",12)};
    readonly string log;
    internal const int LocaleMessage=0x8000+72;
    readonly Label instructions=new(){Dock=DockStyle.Top,Height=85,Font=new Font("Segoe UI",11)};
    void Translate(){
        Text="AutoVoice  •  "+T("Receptor independente","Independent receiver");
        instructions.Text=T("TESTE LOCAL     /     Eventos de entrada\nMantenha esta janela em foco e fale. Consulte os horários abaixo.","LOCAL TEST     /     Input events\nKeep this window focused and speak. Check the timestamps below.");
        for(int i=0;i<events.Items.Count;i++){
            var line=(string)events.Items[i];
            events.Items[i]=Pt?line.Replace(" DOWN"," PRESSIONADA").Replace(" UP"," LIBERADA"):line.Replace(" PRESSIONADA"," DOWN").Replace(" LIBERADA"," UP");
        }
    }
    protected override void WndProc(ref Message msg){
        if(msg.Msg==LocaleMessage){Lang.Set(msg.WParam==1?Portuguese:English);Translate();return;}
        base.WndProc(ref msg);
    }
    public Receiver(string file=null){
#if TESTING
        log=file;
#else
        log=null;file=null;
#endif
        Application.AddMessageFilter(this);if(file!=null){TopMost=true;StartPosition=FormStartPosition.Manual;}
        Width=565;Height=420;StartPosition=FormStartPosition.CenterScreen;
        BackColor=Color.FromArgb(22,21,30);ForeColor=Color.White;Padding=new Padding(18);
        Controls.Add(events);
        Controls.Add(instructions);Translate();
        #if TESTING
        if(file!=null&&file.EndsWith("guided.log")){
            var label=(Label)Controls[1];label.Height=112;label.Font=new Font("Segoe UI",13);
            label.Text="Teste de segurança    /    Cerca de 20 segundos\nClique em Iniciar e mantenha esta janela em foco. Siga as instruções aqui.";
            var start=new Button{Text="Iniciar",Height=44,Dock=DockStyle.Bottom,BackColor=Color.MediumPurple,FlatStyle=FlatStyle.Flat};
            Controls.Add(start);
            var timer=new Timer{Interval=100};
            timer.Tick+=(_,_)=>{try{string text=File.ReadAllText(file+".prompt");if(text.Length>0)label.Text=text;}catch{}};
            start.Click+=(_,_)=>{File.WriteAllText(file+".ready","ready");start.Visible=false;timer.Start();};
            FormClosed+=(_,_)=>timer.Dispose();
            StartPosition=FormStartPosition.CenterScreen;
        }
        #endif
        Icon=Icon.ExtractAssociatedIcon(Environment.ProcessPath);
        Shown+=(_,_)=>{if(file!=null&&!file.EndsWith("guided.log"))Location=new Point(Cursor.Position.X-200,Cursor.Position.Y-150);Activate();Native.SetForegroundWindow(Handle);};
    }
    public bool PreFilterMessage(ref Message m){
        if(m.Msg is 0x100 or 0x101 or 0x104 or 0x105 or 0x20b or 0x20c){
            long time=Stopwatch.GetTimestamp();
            int k=m.Msg>=0x20b?4+((int)m.WParam>>16):(int)m.WParam;
            bool down=m.Msg is 0x100 or 0x104 or 0x20b;
            string line=$"{DateTime.Now:HH:mm:ss.fff}    {Native.Label(k),-12} {(down?T("PRESSIONADA","DOWN"):T("LIBERADA","UP"))}";
            if(events.Items.Count>=200)events.Items.RemoveAt(0);
            events.Items.Add(line);events.TopIndex=events.Items.Count-1;
            if(log!=null&&k is 135 or 5 or 6)File.AppendAllText(log,$"{time} {k} {(down?1:0)}\n");
            if(k is 5 or 6){return true;}
        }
        return false;
    }
}
static partial class Program{
    public static Process ReceiverProcess(string log=null)=>Process.Start(new ProcessStartInfo(Environment.ProcessPath){ArgumentList={"--receive",log??"",Lang.Current}});
    static partial void Run(string[] args){
        try{
            if(args.Length>0){
                if(args[0]=="--guard"){Guard.Watch(args);return;}
                if(args[0]=="--receive"){Lang.Set(args.Length>2?args[2]:Lang.Default);Application.Run(new Receiver(args.Length>1&&!string.IsNullOrEmpty(args[1])?args[1]:null));return;}
#if TESTING
                if(args[0]=="--unexpected"){UnexpectedExit(int.Parse(args[1]));return;}
                if(args[0]=="--live"){Live(args[1]);return;}
                if(args[0]=="--ui"){Exercise(args);return;}
                if(args[0]=="--bench"){Bench(args);return;}
 #endif
            }
            using(var mutex=new System.Threading.Mutex(true,"Local\\AutoVoice.Main.1",out var ok)){
                if(!ok)return;
                Launch();
            }
            Updates.RunPending();
        }catch(Exception e){if(args.Length==0)MessageBox.Show(T("Não foi possível abrir o AutoVoice.","AutoVoice could not start.")+$" (0x{e.HResult:X8})","AutoVoice");}
    }
    static partial void Launch();
    static partial void UnexpectedExit(int pid);
    static partial void Live(string path);
    static partial void Exercise(string[] args);
    static partial void Bench(string[] args);
}
