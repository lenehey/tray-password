using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using TrayPassword;
class ClipboardDiagnostic
{
 [DllImport("user32.dll", CharSet=CharSet.Unicode, SetLastError=true)] static extern IntPtr CreateWindowEx(uint ex,string cls,string title,uint style,int x,int y,int w,int h,IntPtr parent,IntPtr menu,IntPtr instance,IntPtr param);
 [DllImport("user32.dll", CharSet=CharSet.Unicode, SetLastError=true)] static extern IntPtr CreateWindowStation(string name, uint flags, uint access, IntPtr security);
 [DllImport("user32.dll", SetLastError=true)] static extern bool SetProcessWindowStation(IntPtr station);
 [DllImport("user32.dll", CharSet=CharSet.Unicode, SetLastError=true)] static extern IntPtr CreateDesktop(string name, IntPtr device, IntPtr devmode, uint flags, uint access, IntPtr security);
 [DllImport("user32.dll", SetLastError=true)] static extern bool SetThreadDesktop(IntPtr desktop);
 [DllImport("user32.dll")] static extern bool OpenClipboard(IntPtr owner);
 [DllImport("user32.dll")] static extern bool CloseClipboard();
 [DllImport("user32.dll")] static extern IntPtr GetClipboardData(uint format);
 [DllImport("kernel32.dll")] static extern IntPtr GlobalLock(IntPtr memory);
 [DllImport("kernel32.dll")] static extern bool GlobalUnlock(IntPtr memory);
 static string Read(IntPtr owner)
 {
  if(!OpenClipboard(owner)) throw new Exception("Cannot read isolated clipboard");
  try {
   IntPtr data=GetClipboardData(13); if(data==IntPtr.Zero) return "";
   IntPtr ptr=GlobalLock(data); if(ptr==IntPtr.Zero) throw new Exception("Cannot lock test text");
   try { return Marshal.PtrToStringUni(ptr); } finally {GlobalUnlock(data);}
  } finally {CloseClipboard();}
 }
 static void Main() { var thread = new System.Threading.Thread(Run); thread.Start(); thread.Join(); } static void Run()
 {
  IntPtr station=CreateWindowStation(null,0,0x37F,IntPtr.Zero);
  if(station==IntPtr.Zero || !SetProcessWindowStation(station)) throw new Exception("Cannot create isolated window station: "+Marshal.GetLastWin32Error());
  IntPtr desktop=CreateDesktop("ClipboardDiagnostic",IntPtr.Zero,IntPtr.Zero,0,0x10000000,IntPtr.Zero);
  if(desktop==IntPtr.Zero || !SetThreadDesktop(desktop)) throw new Exception("Cannot create isolated desktop: "+Marshal.GetLastWin32Error());
  {
   IntPtr handle=CreateWindowEx(0,"STATIC","ClipboardDiagnostic",0,0,0,0,0,new IntPtr(-3),IntPtr.Zero,IntPtr.Zero,IntPtr.Zero); if(handle==IntPtr.Zero) throw new Exception("Cannot create isolated owner: "+Marshal.GetLastWin32Error());
   string sample="Clipboard-test-only!";
   PrivateClipboard.Copy(handle,sample);
   var elapsed=System.Diagnostics.Stopwatch.StartNew();
   System.Threading.Thread.Sleep(31000);
   if(!PrivateClipboard.ClearIfUnchanged(handle,sample) || Read(handle)!="") throw new Exception("Unchanged clipboard did not clear");
   Console.WriteLine("PASS: unchanged text cleared after "+elapsed.Elapsed.TotalSeconds.ToString("F1")+" seconds");
   PrivateClipboard.Copy(handle,"Newer-test-text!");
   if(!PrivateClipboard.ClearIfUnchanged(handle,sample) || Read(handle)!="Newer-test-text!") throw new Exception("Different text was deleted");
   Console.WriteLine("PASS: newer different clipboard text preserved");
   PrivateClipboard.Copy(handle,sample+"suffix");
   if(!PrivateClipboard.ClearIfUnchanged(handle,sample) || Read(handle)!=sample+"suffix") throw new Exception("Prefix match deleted longer text");
   Console.WriteLine("PASS: prefix match preserves longer text");
   PrivateClipboard.Copy(handle,"x"+sample);
   if(!PrivateClipboard.ClearIfUnchanged(handle,sample) || Read(handle)!="x"+sample) throw new Exception("Substring match deleted text");
   Console.WriteLine("PASS: substring match preserves text");
   PrivateClipboard.Copy(handle,"Tiny");
   if(!PrivateClipboard.ClearIfUnchanged(handle,sample) || Read(handle)!="Tiny") throw new Exception("Shorter text deleted");
   Console.WriteLine("PASS: shorter clipboard allocation handled safely");
   if(!PrivateClipboard.ClearIfUnchanged(handle,null) || Read(handle)!="Tiny") throw new Exception("Null tracking deleted text");
   Console.WriteLine("PASS: absent pending copy preserves clipboard");
   PrivateClipboard.Copy(handle,"Historical-test-password!");
   if(!PrivateClipboard.ClearIfUnchanged(handle,"Historical-test-password!") || Read(handle)!="") throw new Exception("Historical text did not clear");
   Console.WriteLine("PASS: copied historical password clears");
  }
 }
}