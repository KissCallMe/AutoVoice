using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
namespace Voice;
static partial class Program{
    static partial void Live(string path){
        using var log=new StreamWriter(path){AutoFlush=true};
        bool typing=path.EndsWith("typing.txt");var app=new Application();
        var win=new Window{Title="AutoVoice • Teste guiado",Width=560,Height=355,WindowStartupLocation=WindowStartupLocation.CenterScreen,Background=new SolidColorBrush(Color.FromRgb(26,24,38)),Foreground=Brushes.White,Topmost=true};
        var layout=new StackPanel{Margin=new Thickness(28)};win.Content=layout;
        var step=new TextBlock{Text="AUTOVOICE     /     TESTE DE MICROFONE",Foreground=Brushes.Plum,FontWeight=FontWeights.Bold};
        var prompt=new TextBlock{Text=typing?"Clique em Iniciar. Quando aparecer AGORA, digite várias letras sem falar por 8 segundos.":"Quando estiver pronto, clique em Iniciar e siga as instruções. Leva cerca de 1 minuto.",FontSize=21,TextWrapping=TextWrapping.Wrap,Height=105,Margin=new Thickness(0,18,0,0)};
        var meter=new ProgressBar{Height=8,Maximum=100,Foreground=Brushes.MediumPurple};
        var status=new TextBlock{Text="Sem gravação de áudio e sem envio de teclas.",Margin=new Thickness(0,12,0,16),FontSize=15};
        var start=new Button{Content="Iniciar",Background=Brushes.MediumPurple,Foreground=Brushes.White,BorderThickness=new Thickness(0),Height=43,FontSize=16};
        foreach(var item in new UIElement[]{step,prompt,meter,status,start})layout.Children.Add(item);
        Capture mic=null;bool closed=false;
        win.Closed+=(_,_)=>{closed=true;mic?.Dispose();log.WriteLine("closed");};
        start.Click+=async (_,_)=>{
            if(mic!=null){win.Close();return;}
            start.Visibility=Visibility.Collapsed;layout.Focusable=true;layout.Focus();
            int frames=0,hits=0,segments=0,keys=0,clicks=0;double peak=0,max=-100;bool previous=false;
            var gate=new Gate();var s=new Settings();
            win.PreviewKeyDown+=(_,e)=>{keys++;e.Handled=true;};win.PreviewMouseDown+=(_,_)=>clicks++;
            try{
                mic=new Capture("",(p,db)=>win.Dispatcher.BeginInvoke(new Action(()=>{
                    frames++;if(p>=.5)hits++;peak=Math.Max(peak,p);max=Math.Max(max,db);
                    bool on=gate.Step(s,p,db,Environment.TickCount64);if(on&&!previous)segments++;previous=on;
                    meter.Value=p*100;status.Text=$"{keys} teclas    •    Voz {p:P0}    •    {db:F0} dBFS    •    {(on?"PTT virtual ativo":"PTT virtual livre")}";
                })),true);
                log.WriteLine(mic.Description);
                string[] instructions={"Fique em silêncio para medir o ruído do ambiente.","Fale normalmente. Diga duas frases de sua escolha.","Fale baixo, mantendo a mesma distância do microfone.","Fale sem parar, contando de um até vinte.","Diga uma frase com pequenas pausas entre as palavras.","Digite várias letras sem falar, com esta janela em foco.","Clique várias vezes nesta área escura, sem falar.","Respire perto do microfone sem falar."};
                if(typing)instructions=[instructions[5]];
                for(int i=0;i<instructions.Length;i++){
                    step.Text=$"PREPARE-SE     /     {i+1} DE {instructions.Length}";prompt.Text=instructions[i];await Task.Delay(2000);if(closed)return;
                    frames=hits=segments=keys=clicks=0;peak=0;max=-100;previous=false;gate.Clear();
                    for(int t=typing?8:6;t>0;t--){step.Text=$"AGORA    •    {t} s      /      {i+1} DE {instructions.Length}";await Task.Delay(1000);if(closed)return;}
                    log.WriteLine($"{i+1} frames={frames} hits={hits} maxP={peak:F3} maxDB={max:F1} segments={segments} keys={keys} clicks={clicks} err={mic.Error}");
                }
                step.Text="TESTE CONCLUÍDO";prompt.Text="Obrigado! Os resultados já estão disponíveis. Pode fechar esta janela.";
                mic.Dispose();status.Text="Microfone liberado.";start.Content="Fechar";start.Visibility=Visibility.Visible;
                await Task.Delay(4500);if(!closed)win.Close();
            }catch(Exception e){log.WriteLine(e);prompt.Text=e.Message;}
        };
        log.WriteLine("ready");app.Run(win);
    }
}
