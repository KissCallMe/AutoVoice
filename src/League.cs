using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;
using System.Text.Json;

namespace Voice;

// Discovery runs on explicit enable, never on the audio or foreground polling path.
static class League {
    internal const string Lobby="LeagueClientUx.exe", Game="League of Legends.exe";
    const string Folder="League of Legends";
    static readonly StringComparer Paths=StringComparer.OrdinalIgnoreCase;
    static bool Unavailable(Exception e)=>e is IOException or UnauthorizedAccessException or
        ArgumentException or NotSupportedException or System.Security.SecurityException or JsonException;
    internal static string RootOf(string exe){
        if(string.IsNullOrWhiteSpace(exe))return null;
        string name=Path.GetFileName(exe),dir=Path.GetDirectoryName(exe);
        if(Paths.Equals(name,Lobby))return dir;
        if(Paths.Equals(name,Game)&&Paths.Equals(Path.GetFileName(dir),"Game"))return Path.GetDirectoryName(dir);
        return null;
    }
    internal static string[] Metadata(string riot){
        var roots=new List<string>();
        string yaml=Path.Combine(riot,"Metadata","league_of_legends.live","league_of_legends.live.product_settings.yaml");
        try{
            if(new FileInfo(yaml) is { Exists:true, Length:<=1048576 }){
                const string field="product_install_full_path:";
                foreach(string line in File.ReadLines(yaml)){
                    if(!line.StartsWith(field,StringComparison.Ordinal))continue;
                    var value=line[field.Length..].Trim();
                    roots.Add(value.StartsWith('"')?JsonSerializer.Deserialize<string>(value):value.Trim('\''));
                    break;
                }
            }
        }catch(Exception e)when(Unavailable(e)){}
        string json=Path.Combine(riot,"RiotClientInstalls.json");
        try{
            if(new FileInfo(json) is { Exists:true, Length:<=1048576 }){
                using var doc=JsonDocument.Parse(File.ReadAllBytes(json));
                if(doc.RootElement.ValueKind==JsonValueKind.Object&&
                   doc.RootElement.TryGetProperty("associated_client",out var apps)&&apps.ValueKind==JsonValueKind.Object)
                    foreach(var pair in apps.EnumerateObject())
                        if(Paths.Equals(Path.GetFileName(Path.TrimEndingDirectorySeparator(pair.Name)),Folder))roots.Add(pair.Name);
            }
        }catch(Exception e)when(Unavailable(e)){}
        return roots.ToArray();
    }
    internal static string[] SelectInstallation(IEnumerable<string> candidates){
        var seen=new HashSet<string>(Paths);
        string[] partial=[];
        foreach(string raw in candidates){
            try{
                if(string.IsNullOrWhiteSpace(raw)||!Path.IsPathFullyQualified(raw)||raw.Length<4||
                    !char.IsAsciiLetter(raw[0])||raw[1]!=':')continue;
                string root=Path.TrimEndingDirectorySeparator(Path.GetFullPath(raw));
                if(!seen.Add(root)||root.Length<=3||new DriveInfo(root).DriveType!=DriveType.Fixed)continue;
                string[] files=[Path.Combine(root,"Game",Game),Path.Combine(root,Lobby)];
                var found=files.Where(File.Exists).ToArray();
                if(found.Length==2)return found;
                if(partial.Length==0)partial=found;
            }catch(Exception e)when(Unavailable(e)){}
        }
        return partial;
    }
    static IEnumerable<string> Candidates(string[] manual){
        foreach(string exe in new[]{Game,Lobby}){
            foreach(var proc in Process.GetProcessesByName(Path.GetFileNameWithoutExtension(exe))){
                using(proc){
                    string root=RootOf(Native.ImagePath(proc.Id));
                    if(Paths.Equals(Path.GetFileName(root),Folder))yield return root;
                }
            }
        }
        foreach(var root in Metadata(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),"Riot Games")))yield return root;
        foreach(string exe in manual)yield return RootOf(exe);
        foreach(var drive in DriveInfo.GetDrives()){
            string prefix=drive.Name;
            foreach(var sub in new[]{"","Games","Jogos"})yield return Path.Combine(prefix,sub,"Riot Games",Folder);
            yield return Path.Combine(prefix,Folder);
        }
    }
    internal static string[] Find(string[] manual){
        try{return SelectInstallation(Candidates(manual));}
        catch(Exception e)when(Unavailable(e)||e is InvalidOperationException or System.ComponentModel.Win32Exception){return [];}
    }
}
