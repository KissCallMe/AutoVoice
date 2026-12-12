using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using static Voice.Lang;

namespace Voice;

internal sealed record ReleaseInfo(Version Version,Uri Source,long Bytes,string Hash);
internal static class Updates {
    internal const string Repo="KissCallMe/AutoVoice";
    internal static readonly Uri Latest=new($"https://api.github.com/repos/{Repo}/releases/latest");
    internal static readonly Version Current=Version.Parse(typeof(Updates).Assembly.GetName().Version.ToString(3));
    internal static string Pending;
    internal static ReleaseInfo Parse(byte[] json,Version current){
        using var doc=JsonDocument.Parse(json);
        var root=doc.RootElement;
        var tag=root.GetProperty("tag_name").GetString();
        if(root.GetProperty("draft").GetBoolean()||root.GetProperty("prerelease").GetBoolean()||
            tag==null||!Regex.IsMatch(tag,@"\Av\d{1,5}\.\d{1,5}\.\d{1,5}\z")||
            !Version.TryParse(tag[1..],out var version)||version<=current)return null;
        string name=$"AutoVoice-Setup-{version}-x64.exe";
        string url=$"https://github.com/{Repo}/releases/download/{tag}/{name}";
        foreach(var item in root.GetProperty("assets").EnumerateArray()){
            if(item.GetProperty("name").GetString()!=name)continue;
            var size=item.GetProperty("size").GetInt64();
            var hash=item.GetProperty("digest").GetString();
            if(size is <1000000 or >268435456||hash==null||!Regex.IsMatch(hash,@"\Asha256:[A-Fa-f0-9]{64}\z")||
                item.GetProperty("state").GetString()!="uploaded"||
                item.GetProperty("browser_download_url").GetString()!=url)throw new InvalidDataException();
            return new(version,new Uri(url),size,hash[7..]);
        }
        throw new InvalidDataException();
    }
    static HttpClient Client(){
        var client=new HttpClient(new HttpClientHandler{AllowAutoRedirect=false,UseCookies=false}){
            Timeout=TimeSpan.FromSeconds(20),MaxResponseContentBufferSize=1048576
        };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("AutoVoice/"+Current);
        return client;
    }
    internal static async Task<ReleaseInfo> Check(CancellationToken token){
        using var client=Client();
        using var reply=await client.GetAsync(Latest,token).ConfigureAwait(false);
        if(reply.StatusCode==HttpStatusCode.NotFound)return null;
        reply.EnsureSuccessStatusCode();
        return Parse(await reply.Content.ReadAsByteArrayAsync(token).ConfigureAwait(false),Current);
    }
    internal static bool ValidRedirect(Uri uri)=>uri is {IsAbsoluteUri:true,Scheme:"https",Port:443,UserInfo:""} &&
        uri.Host is "release-assets.githubusercontent.com" or "objects.githubusercontent.com";
    internal static async Task CopyVerified(Stream input,Stream output,ReleaseInfo release,CancellationToken token){
        using var hash=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var buffer=new byte[81920];long total=0;
        while(true){
            int n=await input.ReadAsync(buffer,token).ConfigureAwait(false);
            if(n==0)break;
            total+=n;
            if(total>release.Bytes)throw new InvalidDataException();
            hash.AppendData(buffer,0,n);
            await output.WriteAsync(buffer.AsMemory(0,n),token).ConfigureAwait(false);
        }
        if(total!=release.Bytes||!string.Equals(Convert.ToHexString(hash.GetHashAndReset()),release.Hash,StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException();
    }
    internal static async Task<string> Download(ReleaseInfo release,CancellationToken token){
        using var client=Client();
        var uri=release.Source;
        for(int i=0;i<4;i++){
            using var reply=await client.GetAsync(uri,HttpCompletionOption.ResponseHeadersRead,token).ConfigureAwait(false);
            if((int)reply.StatusCode is 301 or 302 or 303 or 307 or 308){
                uri=reply.Headers.Location;
                if(!ValidRedirect(uri))throw new InvalidDataException();
                continue;
            }
            reply.EnsureSuccessStatusCode();
            var folder=Directory.CreateDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "AutoVoice","Updates",Guid.NewGuid().ToString("N"))).FullName;
            var path=Path.Combine(folder,Path.GetFileName(release.Source.AbsolutePath));
            try{
                using var input=await reply.Content.ReadAsStreamAsync(token).ConfigureAwait(false);
                await using(var output=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None,81920,true))
                    await CopyVerified(input,output,release,token).ConfigureAwait(false);
                token.ThrowIfCancellationRequested();
                // Preserve Windows checks for executables downloaded from the Internet.
                File.WriteAllText(path+":Zone.Identifier","[ZoneTransfer]\r\nZoneId=3\r\nHostUrl="+release.Source.AbsoluteUri+"\r\n");
                return path;
            }catch{File.Delete(path);throw;}
        }
        throw new InvalidDataException();
    }
    internal static void RunPending(){
        if(Pending==null)return;
        try{Process.Start(new ProcessStartInfo(Pending){UseShellExecute=true,WorkingDirectory=Path.GetDirectoryName(Pending)})?.Dispose();}
        catch{MessageBox.Show(T("O instalador não foi aberto. Abra o AutoVoice para tentar novamente.","Setup did not start. Reopen AutoVoice to try again."),"AutoVoice");}
    }
}

public partial class Main {
    enum UpdateState { Idle,Checking,Current,Available,Unavailable,Failed }
    UpdateState updateState;
    ReleaseInfo available;
    readonly CancellationTokenSource updateLifetime=new();
    void InitUpdates(){
        AutoCheck.IsChecked=s.CheckUpdates;
        AutoCheck.Click+=(_,_)=>{s.CheckUpdates=AutoCheck.IsChecked==true;Changed();};
        CheckNow.Click+=async (_,_)=>await CheckUpdates();
        UpdateOffer.Click+=(_,_)=>InstallUpdate();
    }
    void ShowUpdates(){
        if(closing)return;
        CheckNow.IsEnabled=updateState!=UpdateState.Checking;
        UpdateOffer.Visibility=available==null?Visibility.Collapsed:Visibility.Visible;
        UpdateOffer.Content=T($"Atualizar para a versão {available?.Version}",$"Update to version {available?.Version}");
        UpdateStatus.Text=$"AutoVoice {Updates.Current}  ·  "+(updateState switch {
            UpdateState.Checking=>T("Consultando o GitHub…","Checking GitHub…"),
            UpdateState.Current=>T("Versão atualizada","Up to date"),
            UpdateState.Available=>T("Nova versão disponível","Update available"),
            UpdateState.Unavailable=>T("Sem conexão ou serviço indisponível","Offline or service unavailable"),
            UpdateState.Failed=>T("Falha ao baixar ou verificar o instalador.","Could not download or verify setup."),
            _=>T("Atualizações pelo GitHub","Updates via GitHub")
        });
    }
    async Task CheckUpdates(){
        if(closing||updateState==UpdateState.Checking)return;
        available=null;updateState=UpdateState.Checking;ShowUpdates();
        try{
            using var timeout=CancellationTokenSource.CreateLinkedTokenSource(updateLifetime.Token);
            timeout.CancelAfter(TimeSpan.FromSeconds(10));
            available=await Updates.Check(timeout.Token);
            updateState=available==null?UpdateState.Current:UpdateState.Available;
        }catch{updateState=UpdateState.Unavailable;}
        ShowUpdates();
    }
    void InstallUpdate(){
        var release=available;
        if(release==null)return;
        Stop();Paint();
        var pane=new StackPanel{Margin=new Thickness(21)};
        var dialog=new Window{Title="AutoVoice "+release.Version,Width=424,SizeToContent=SizeToContent.Height,
            ResizeMode=ResizeMode.NoResize,WindowStartupLocation=WindowStartupLocation.CenterOwner,Background=Background,
            Foreground=Foreground,FontFamily=FontFamily,FontSize=14,Content=pane,ShowInTaskbar=false};
        var text=new TextBlock{TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,0,18),
            Text=T("Baixar do GitHub, fechar o AutoVoice e abrir o instalador? A instalação mantém as preferências existentes. Se você usa a versão portátil, ela continuará separada.",
                "Download from GitHub, close AutoVoice and open setup? Existing installed preferences are kept. A portable copy will remain separate.")};
        var row=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right};
        var cancel=new Button{Content=T("Cancelar","Cancel"),IsCancel=true,Style=(Style)FindResource(typeof(Button))};
        var install=new Button{Content=T("Baixar e instalar","Download and install"),Margin=new Thickness(10,0,0,0),Style=cancel.Style};
        pane.Children.Add(text);row.Children.Add(cancel);row.Children.Add(install);pane.Children.Add(row);
        using var download=CancellationTokenSource.CreateLinkedTokenSource(updateLifetime.Token);
        dialog.Closed+=(_,_)=>download.Cancel();
        string verified=null;
        install.Click+=async (_,_)=>{
            install.IsEnabled=false;text.Text=T("Baixando e verificando o instalador…","Downloading and verifying setup…");
            download.CancelAfter(TimeSpan.FromMinutes(5));
            try{
                var file=await Updates.Download(release,download.Token);
                if(dialog.IsVisible&&!closing){verified=file;dialog.DialogResult=true;}
            }catch{
                if(dialog.IsVisible){
                    text.Text=T("Não foi possível verificar o instalador. Feche e tente novamente.","Setup could not be verified. Close and try again.");
                    updateState=UpdateState.Failed;ShowUpdates();
                }
            }
        };
        if(ShowModal(dialog)&&verified!=null&&!closing){Updates.Pending=verified;Close();}
    }
}
