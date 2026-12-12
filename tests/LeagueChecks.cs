#if SUPPORT_TEST
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Voice;
public partial class Main {
    internal async Task VerifyLeague(string dir,TextWriter log){
        int sent=0;
        output.Send=(_,_)=>{sent++;return false;};
        output.Busy=_=>true;
        void Check(bool ok,string message){
            if(!ok)throw new Exception(message+" "+Notice.Text);
            log.WriteLine("PASS "+message);
        }
        void Click(Button b)=>b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        async Task Finish(){
            for(int n=0;locating&&n<300;n++)await Task.Delay(20);
            Check(!locating&&active,"enabled without picker");
        }
        await Task.Delay(750);
        var manual=s.Apps.ToArray();
        var temp=Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory,Guid.NewGuid().ToString("N"))).FullName;
        string root=Path.Combine(temp,"Jogos","League of Legends");
        Directory.CreateDirectory(Path.Combine(root,"Game"));
        string lobby=Path.Combine(root,League.Lobby),match=Path.Combine(root,"Game",League.Game);
        File.WriteAllBytes(Path.Combine(root,"LeagueClient.exe"),[]);
        Check(League.SelectInstallation([null,@"..\fake",@"\\server\fake",temp,root]).Length==0,"ignore invalid locations and launcher");
        File.WriteAllBytes(lobby,[]);
        Check(League.SelectInstallation([root]).SequenceEqual(new[]{lobby}),"lobby alone");
        string partial=Directory.CreateDirectory(Path.Combine(temp,"other","Game")).Parent.FullName;
        string one=Path.Combine(partial,"Game",League.Game);
        File.WriteAllBytes(one,[]);
        Check(League.SelectInstallation([partial,root]).SequenceEqual(new[]{one}),"game alone and never mix different installations");
        File.WriteAllBytes(match,[]);
        Check(League.SelectInstallation([partial,root,root.ToUpperInvariant()]).SequenceEqual(new[]{match,lobby}),"complete pair preferred");
        Check(League.RootOf(lobby)==root&&League.RootOf(match)==root&&League.RootOf(Path.Combine(root,"LeagueClient.exe"))==null,"infer both siblings from either path");
        var riot=Directory.CreateDirectory(Path.Combine(temp,"Metadata","league_of_legends.live")).FullName;
        string yaml=Path.Combine(riot,"league_of_legends.live.product_settings.yaml");
        string json=Path.Combine(temp,"RiotClientInstalls.json");
        File.WriteAllText(yaml,"product_install_full_path: "+JsonSerializer.Serialize(root));
        File.WriteAllText(json,"{");
        Check(League.Metadata(temp).Single()==root,"live YAML with broken JSON");
        File.WriteAllText(yaml,"product_install_full_path: \"bad");
        File.WriteAllText(json,JsonSerializer.Serialize(new{associated_client=new System.Collections.Generic.Dictionary<string,string>{{root.Replace('\\','/')+"/","ignored"},{temp,"ignored"}}}));
        Check(League.SelectInstallation(League.Metadata(temp)).SequenceEqual(new[]{match,lobby}),"JSON fallback with broken YAML");
        File.WriteAllText(yaml,"product_install_full_path: "+JsonSerializer.Serialize(partial));
        File.WriteAllText(json,"{}");
        Check(League.SelectInstallation(League.Metadata(temp)).Single()==one,"moved installation refreshed");
        var sw=Stopwatch.StartNew();
        var pair=League.Find([]);
        sw.Stop();
        Check(pair.Length==2&&pair.All(File.Exists)&&Path.GetFileName(pair[0])==League.Game&&Path.GetFileName(pair[1])==League.Lobby,"real LoL installation, no saved apps");
        log.WriteLine($"probe={sw.Elapsed.TotalMilliseconds:F2} ms");
        foreach(var path in pair)log.WriteLine(path);
        Check(s.AutoLeague&&s.Key==88&&s.Delay==500&&s.Mode==Mode.Speech,"1.1 migration");
        Check(s.Apps.Count==1&&s.Apps.Single().Equals(pair[1],StringComparison.OrdinalIgnoreCase),"existing lobby");
        Click(Toggle);await Finish();await Task.Delay(400);
        Check(Apps.Items.Count==2&&pair.All(s.AllowsPath)&&s.Apps.SequenceEqual(manual),"real button adds game without duplicate or changing manual list");
        Check(!s.AllowsPath(Path.Combine(temp,League.Game))&&!s.AllowsPath(Path.Combine(temp,League.Lobby))&&!s.AllowsPath(Path.Combine(root,"LeagueClient.exe"))&&s.AllowsPath(pair[1].ToUpperInvariant()),"full path filter, no namesakes");
        Check(Any.IsChecked==false&&s.Detected.Length==2,"restricted focus only");
        Switch(true);await Task.Delay(120);SupportChecks.Shot(this,Path.Combine(dir,"league-settings.png"));
        Switch(false);await Task.Delay(120);SupportChecks.Shot(this,Path.Combine(dir,"league-active.png"));
        Stop();Save();
        var saved=Settings.Load(Settings.PathName,out _);
        Check(saved.AutoLeague&&saved.Detected.Length==0&&saved.Apps.SequenceEqual(manual),"no auto paths persisted");
        s.Apps.Clear();s.Detected=[];RefreshApps();
        tray.ContextMenuStrip.Items[1].PerformClick();await Finish();
        Check(Apps.Items.Count==2&&pair.All(s.AllowsPath),"tray enable, empty list");
        Stop();Click(Toggle);Stop();await Task.Delay(400);
        Check(!active&&!locating,"stop cancels pending activation");
        Translate("en-US");Click(Toggle);await Finish();
        Check(LeagueStatus().Contains("match and lobby")&&AutoLeague.Content.ToString().Contains("match and lobby"),"English and repeated activation");
        Apps.SelectedIndex=0;Click(RemoveApp);Save();
        Check(!s.AutoLeague&&!active&&!s.AllowsPath(pair[0])&&s.AllowsPath(pair[1])&&!Settings.Load(Settings.PathName,out _).AutoLeague,"remove persists manual override");
        Click(Toggle);await Finish();
        Check(!s.AllowsPath(pair[0])&&s.Detected.Length==0,"manual override respected");
        Stop();Check(sent==0&&output.Held==0,"no input emitted");
        log.WriteLine("DONE");
    }
}
#endif
