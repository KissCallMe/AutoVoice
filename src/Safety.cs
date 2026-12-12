using System;
using System.Runtime.InteropServices;
namespace Voice;

// Low-level notifications run on our own UI thread. Only the selected
// binding is compared. Never cancel, alter or store other input.
sealed class PhysicalInput : IDisposable {
    delegate IntPtr Callback(int code,IntPtr message,IntPtr data);
    [DllImport("user32.dll",SetLastError=true)]static extern IntPtr SetWindowsHookExW(int kind,Callback callback,IntPtr module,uint thread);
    [DllImport("user32.dll")]static extern bool UnhookWindowsHookEx(IntPtr hook);
    [DllImport("user32.dll")]static extern IntPtr CallNextHookEx(IntPtr hook,int code,IntPtr message,IntPtr data);
    [DllImport("kernel32.dll")]static extern IntPtr GetModuleHandleW(IntPtr name);
    readonly Callback callback;
    readonly Action<bool> changed;
    int key;
    IntPtr handle;
    public PhysicalInput(Action<bool> action){changed=action;callback=OnEvent;}
    public bool Start(int binding){
        Dispose();key=binding;
        handle=SetWindowsHookExW(key is 5 or 6?14:13,callback,GetModuleHandleW(0),0);
        return handle!=0;
    }
    IntPtr OnEvent(int code,IntPtr message,IntPtr data){
        if(code==0){
            int msg=(int)message;
            if(key is 5 or 6){
                if(msg is 0x20b or 0x20c && (Marshal.ReadInt32(data,12)&1)==0 &&
                    (Marshal.ReadInt32(data,8)>>16)==key-4)changed(msg==0x20b);
            }else if(Marshal.ReadInt32(data)==key&&(Marshal.ReadInt32(data,8)&0x10)==0){
                changed(msg is 0x100 or 0x104);
            }
        }
        return CallNextHookEx(0,code,message,data);
    }
    public void Dispose(){if(handle!=0){UnhookWindowsHookEx(handle);handle=0;}}
}
