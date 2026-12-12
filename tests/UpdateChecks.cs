#if UPDATE_CHECKS
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
namespace Voice;

static class UpdateChecks {
    static void Check(bool ok,string test){
        if(!ok)throw new Exception(test);
        Console.WriteLine("PASS "+test);
    }
    static async Task<int> Main(string[] args){
        try{
            var version=Updates.Current;
            Console.WriteLine($"Build {version}");
            var data=new byte[1000000];new Random(12).NextBytes(data);
            var hash="sha256:"+Convert.ToHexString(SHA256.HashData(data));
            byte[] Meta(string tag,bool draft=false,bool prerelease=false,string url=null,string digest=null,string asset=null){
                string name=asset??$"AutoVoice-Setup-{tag[1..]}-x64.exe";
                return JsonSerializer.SerializeToUtf8Bytes(new{tag_name=tag,draft,prerelease,assets=new[]{new{
                    name,size=data.Length,state="uploaded",digest=digest??hash,
                    browser_download_url=url??$"https://github.com/{Updates.Repo}/releases/download/{tag}/{name}"}}});
            }
            var next=$"v{version.Major}.{version.Minor+1}.0";
            var release=Updates.Parse(Meta(next),version);
            Check(release.Version>version,"new release");
            Check(Updates.Parse(Meta("v"+version),version)==null,"current release");
            Check(Updates.Parse(Meta("v1.0.0"),version)==null,"no downgrade");
            Check(Updates.Parse(Meta(next,true),version)==null,"skip draft");
            Check(Updates.Parse(Meta(next,false,true),version)==null,"skip prerelease");
            Check(Updates.Parse(Meta(next+"-rc1"),version)==null,"skip invalid tag");
            foreach(var sample in new[]{Meta(next,url:"https://example.org/other.exe"),Meta(next,digest:"sha256:bad"),Meta(next,asset:"Other.exe")}){
                try{Updates.Parse(sample,version);throw new Exception("unsafe metadata accepted");}
                catch(InvalidDataException){Check(true,"reject untrusted metadata");}
            }
            Check(Updates.ValidRedirect(new Uri("https://release-assets.githubusercontent.com/a"))&&
                !Updates.ValidRedirect(new Uri("https://release-assets.githubusercontent.com.example.org/a"))&&
                !Updates.ValidRedirect(new Uri("http://objects.githubusercontent.com/a")),"redirect policy");
            await Updates.CopyVerified(new MemoryStream(data),Stream.Null,release,default);
            Check(true,"verified payload");
            foreach(var sample in new[]{data[..^1],data.Append((byte)1).ToArray(),new byte[data.Length]}){
                try{await Updates.CopyVerified(new MemoryStream(sample),Stream.Null,release,default);throw new Exception("invalid payload accepted");}
                catch(InvalidDataException){Check(true,"reject incomplete, oversized or altered payload");}
            }
            try{await Updates.CopyVerified(new MemoryStream(data),Stream.Null,release,new CancellationToken(true));throw new Exception("cancel");}
            catch(OperationCanceledException){Check(true,"cancelled download");}
            Check(new Settings().CheckUpdates,"checks enabled by default");
            if(args.Length>0&&args[0]=="live"){
                using var timer=new CancellationTokenSource(TimeSpan.FromMinutes(4));
                Check(await Updates.Check(timer.Token)==null,"current build does not prompt");
                using var http=new System.Net.Http.HttpClient();
                http.DefaultRequestHeaders.UserAgent.ParseAdd("AutoVoice-Checks");
                var actual=Updates.Parse(await http.GetByteArrayAsync(Updates.Latest,timer.Token),new Version(1,2,0));
                Check(actual.Version==version,"previous build sees release");
                var downloaded=await Updates.Download(actual,timer.Token);
                using var file=File.OpenRead(downloaded);
                Check(Convert.ToHexString(SHA256.HashData(file)).Equals(args[1],StringComparison.OrdinalIgnoreCase),"public installer matches local build");
            }
            return 0;
        }catch(Exception ex){Console.WriteLine("FAIL "+ex.GetType().Name+" "+ex.Message);return 1;}
    }
}
#endif
