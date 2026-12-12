using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.MemoryMappedFiles;
using System.Threading;
using System.Runtime.InteropServices;
using Keys=System.Windows.Forms.Keys;
namespace Voice;

enum Mode { Speech, Volume, Open, Off, Test }
sealed class Settings {
    public string Language {get;set;}=Lang.Default;
    public string MicId {get;set;}="";
    public int Key {get;set;}=88;
    public int Panic {get;set;}=121;
    public Mode Mode {get;set;}=Mode.Speech;
    public int Sensitivity {get;set;}=50;
    public int Level {get;set;}=-38;
    public int Confirm {get;set;}=32;
    public int Delay {get;set;}=500;
    public bool Filter {get;set;}=true;
    public bool Tray {get;set;}=true;
    public bool QuietStart {get;set;}
    public bool Motion {get;set;}=true;
    public bool CheckUpdates {get;set;}=true;
    public bool AutoLeague {get;set;}=true;
    // Manual permissions are the only paths persisted across launches.
    internal string[] Detected=[];
    internal bool HasApps=>Detected.Length!=0||Apps.Count!=0;
    internal bool AllowsPath(string path)=>path!=null&&
        (Array.Exists(Detected,a=>string.Equals(a,path,StringComparison.OrdinalIgnoreCase))||
         Apps.Exists(a=>string.Equals(a,path,StringComparison.OrdinalIgnoreCase)));
    public List<string> Apps {get;set;}=new();
    public static readonly string PathName=Path.Combine(AppContext.BaseDirectory,"preferencias.json");
    public static Settings Load(string path,out string error){
        error=null;
        if(!File.Exists(path))return new();
        try{
            var s=JsonSerializer.Deserialize<Settings>(File.ReadAllText(path));
            if(s==null||s.MicId==null||s.Apps==null||s.Apps.Exists(a=>!Path.IsPathFullyQualified(a))||!Enum.IsDefined(s.Mode)||!Native.Valid(s.Key)||s.Panic is <112 or >122||s.Key==s.Panic||s.Delay is <100 or >2000||s.Confirm is <32 or >320||s.Sensitivity is <0 or >100||s.Level is <-80 or >-10)throw new InvalidDataException();
            if(s.Language is not (Lang.Portuguese or Lang.English))s.Language=Lang.Default;
            return s;
        }catch{error="Preferências inválidas. Padrões restaurados.";return new();}
    }
    public void Save(string path){
        var tmp=path+".tmp";
        File.WriteAllText(tmp,JsonSerializer.Serialize(this,new JsonSerializerOptions{WriteIndented=true}));
        File.Move(tmp,path,true);
    }
}
sealed class Gate {
    int count;
    public long End;
    public bool Speech;
    public void Clear(){Speech=false;count=0;End=0;}
    public bool Step(Settings s,float p,double db,long now){
        if(s.Mode==Mode.Off){Clear();return false;}
        double limit=0.85-0.007*s.Sensitivity;
        bool hit=s.Mode==Mode.Volume?db>=s.Level-(Speech?5:0):p>=limit*(Speech?0.62:1);
        if(hit){
            count=Math.Min(320,count+32);
            if(count>=s.Confirm){Speech=true;End=now+s.Delay;}
        }else{count=0;Speech=false;}
        return s.Mode==Mode.Open||Speech||now<End;
    }
}
static class Native {
    [StructLayout(LayoutKind.Explicit,Size=40)]
    struct Input {
        [FieldOffset(0)]public uint type;
        [FieldOffset(8)]public ushort key;
        [FieldOffset(10)]public ushort scan;
        [FieldOffset(12)]public uint flags;
        [FieldOffset(16)]public uint mouseData;
        [FieldOffset(20)]public uint mouseFlags;
    }
    [DllImport("user32.dll",SetLastError=true)]static extern uint SendInput(uint count,ref Input data,int size);
    [DllImport("user32.dll")]public static extern short GetAsyncKeyState(int key);
    [DllImport("user32.dll")]public static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")]public static extern uint GetWindowThreadProcessId(IntPtr win,out int pid);
    [DllImport("user32.dll")]public static extern bool RegisterHotKey(IntPtr win,int id,uint mod,uint key);
    [DllImport("user32.dll")]public static extern bool UnregisterHotKey(IntPtr win,int id);
    [DllImport("user32.dll")]public static extern bool SetForegroundWindow(IntPtr win);
    [DllImport("user32.dll")]static extern uint MapVirtualKey(uint vk,uint kind);
    public static bool Valid(int k)=>k is 5 or 6 or 8 or 9 or 13 or 19 or 32 or >=33 and <=40 or 45 or 46 or >=48 and <=57 or >=65 and <=90 or >=96 and <=111 or >=112 and <=135 or >=186 and <=192 or >=219 and <=222;
    [DllImport("user32.dll",CharSet=CharSet.Unicode)]
    static extern int GetKeyNameText(int scan,System.Text.StringBuilder name,int length);
    static string LayoutKey(int key){
        var name=new System.Text.StringBuilder(32);
        return GetKeyNameText((int)MapVirtualKey((uint)key,0)<<16,name,name.Capacity)>0?name.ToString():((Keys)key).ToString();
    }
    public static string Label(int key)=>key switch{
        5=>"Mouse 4",6=>"Mouse 5",8=>"Backspace",13=>"Enter",32=>Lang.T("Espaço","Space"),
        33=>"Page Up",34=>"Page Down",37=>"←",38=>"↑",39=>"→",40=>"↓",
        >=48 and <=57=>((char)key).ToString(),>=96 and <=105=>"Num "+(key-96),
        106=>"Num ×",107=>"Num +",108=>"Num ,",109=>"Num −",110=>"Num .",111=>"Num /",
        >=186 and <=222=>LayoutKey(key),_=>((Keys)key).ToString()
    };
    public static bool Send(int key,bool down){
        if(!Valid(key))return false;
        Input data=key is 5 or 6?new(){mouseData=(uint)(key-4),mouseFlags=down?128u:256u}:
          new(){type=1,key=(ushort)key,scan=(ushort)MapVirtualKey((uint)key,0),flags=(down?0u:2u)|(key is >=33 and <=40 or 45 or 46 or 111?1u:0u)};
        return SendInput(1,ref data,40)==1;
    }
    [DllImport("user32.dll")]static extern IntPtr WindowFromPoint(System.Drawing.Point p);
    public static bool MouseOver(int target){GetWindowThreadProcessId(WindowFromPoint(System.Windows.Forms.Cursor.Position),out int pid);return target==pid;}
    [DllImport("kernel32.dll")]static extern Microsoft.Win32.SafeHandles.SafeProcessHandle OpenProcess(uint rights,bool inherit,int pid);
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode)]static extern bool QueryFullProcessImageName(Microsoft.Win32.SafeHandles.SafeProcessHandle h,uint flags,System.Text.StringBuilder path,ref int length);
    [ThreadStatic] static System.Text.StringBuilder pathBuffer;
    internal static string LastPath=>pathBuffer?.ToString();
    public static bool Allowed(Settings s,bool any,int receiver){
        // Block shortcuts such as Alt+F4 and Ctrl+C before a new press.
        if(GetAsyncKeyState(17)<0||GetAsyncKeyState(18)<0||GetAsyncKeyState(91)<0||GetAsyncKeyState(92)<0)return false;
        var hwnd=GetForegroundWindow();if(hwnd==0)return false;
        GetWindowThreadProcessId(hwnd,out int pid);
        if(s.Key is 5 or 6 && !MouseOver(pid))return false;
        if(s.Mode==Mode.Test)return receiver>0 && pid==receiver && hwnd==GetForegroundWindow();
        if(pid<=0||pid==Environment.ProcessId)return false;
        if(any)return hwnd==GetForegroundWindow();
        var path=ImagePath(pid);
        return s.AllowsPath(path)&&GetForegroundWindow()==hwnd;
    }
    public static string ImagePath(int pid){
        try{
            using var process=OpenProcess(0x1000,false,pid);
            if(process.IsInvalid)return null;
            var buffer=pathBuffer??=new System.Text.StringBuilder(2048);
            int length=buffer.Capacity;
            if(!QueryFullProcessImageName(process,0,buffer,ref length))return null;
            return buffer.ToString();
        }catch{return null;}
    }
}
// A separate process owns only the recovery record, never a microphone.
sealed class Guard : IDisposable {
    readonly MemoryMappedFile map;
    readonly MemoryMappedViewAccessor view;
    readonly Process child;
    public Guard(){
        string name="Local\\AutoVoice"+Guid.NewGuid().ToString("N");
        map=MemoryMappedFile.CreateNew(name,16);view=map.CreateViewAccessor();
        child=Process.Start(Environment.ProcessPath,$"--guard {Environment.ProcessId} {name}");
    }
    public bool Exited=>child.HasExited;
    public bool Ready=>!child.HasExited && view.ReadInt32(4)==1;
    public void Pulse()=>view.Write(12,Environment.TickCount);
    public void Set(int key){Pulse();view.Write(0,key);}
    public void Dispose(){view.Write(8,1);view.Dispose();map.Dispose();child.Dispose();}
    public static void Watch(string[] args){
        using var proc=Process.GetProcessById(int.Parse(args[1]));
        if(proc.MainModule.FileName!=Environment.ProcessPath)return;
        using var map=MemoryMappedFile.OpenExisting(args[2]);using var v=map.CreateViewAccessor();
        v.Write(4,1);
        while(!proc.WaitForExit(150)&&v.ReadInt32(8)==0){
            if(v.ReadInt32(0)!=0 && unchecked((uint)(Environment.TickCount-v.ReadInt32(12)))>1500){
                v.Write(4,0);
                break;
            }
        }
        int k=v.ReadInt32(0);
        if(Native.Valid(k))for(int i=0;i<3&&!Native.Send(k,false);i++)Thread.Sleep(50);
    }
}
sealed class Output {
    public int Held;
    public string Error;
    public bool Physical;
    int releaseFailures;
    public Guard Guard;
    public Func<int,bool,bool> Send=Native.Send;
    public Func<int,bool> Busy=k=>Native.GetAsyncKeyState(k)<0;
    public void ClearReleased(){releaseFailures=0;Held=0;Guard?.Set(0);}
    public void Apply(int requested){
        if(Held!=0&&Held!=requested){
            if(!Physical&&releaseFailures>=3)return;
            if(!Physical&&!Send(Held,false)){releaseFailures++;Error="Windows recusou a liberação. Solte a tecla manualmente.";return;}
            ClearReleased();
        }
        if(requested==0||Held!=0||Physical||Error!=null||Busy(requested))return;
        Guard?.Set(requested);
        if(Send(requested,true))Held=requested;
        else{Guard?.Set(0);Error="Entrada recusada pelo Windows. Transmissão interrompida.";}
    }
}
