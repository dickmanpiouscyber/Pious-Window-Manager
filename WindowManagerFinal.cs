using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Speech.Synthesis;
using Microsoft.Win32;
using D=System.Drawing;

[assembly:AssemblyTitle("Pious Mini-Bot")]
[assembly:AssemblyCompany("Pious")]
[assembly:AssemblyProduct("Pious Mini-Bot")]
[assembly:AssemblyDescription("Visible desktop window management and animated launcher")]
[assembly:AssemblyVersion("1.4.0.0")]
[assembly:AssemblyFileVersion("1.4.0.0")]
[assembly:AssemblyInformationalVersion("d.p.1")]
[assembly:AssemblyCopyright("Pious, India")]

// static class Native {
//  [DllImport("user32.dll")] internal static extern bool IsWindow(IntPtr h); [DllImport("user32.dll")] internal static extern bool EnumWindows(EnumWindowsProc cb,IntPtr l); internal delegate bool EnumWindowsProc(IntPtr h,IntPtr l); [DllImport("user32.dll")] internal static extern int GetWindowTextLength(IntPtr h); [DllImport("user32.dll",CharSet=CharSet.Unicode)] internal static extern int GetClassName(IntPtr h,System.Text.StringBuilder sb,int max); [DllImport("user32.dll",CharSet=CharSet.Unicode)] internal static extern int GetWindowText(IntPtr h,System.Text.StringBuilder sb,int max);
//  [DllImport("user32.dll")] internal static extern uint GetDoubleClickTime();
//  [DllImport("user32.dll")] internal static extern IntPtr GetWindow(IntPtr h,uint cmd);
//  internal static bool Above(IntPtr top,IntPtr bottom){for(IntPtr h=GetWindow(bottom,3);h!=IntPtr.Zero;h=GetWindow(h,3))if(h==top)return true;return false;}
//  [DllImport("user32.dll")] internal static extern bool IsWindowVisible(IntPtr h);
//  [DllImport("user32.dll")] internal static extern bool IsIconic(IntPtr h);
//  [DllImport("user32.dll")] internal static extern bool ShowWindowAsync(IntPtr h,int n);
//  [DllImport("user32.dll")] internal static extern bool SetForegroundWindow(IntPtr h);
//  [DllImport("user32.dll")] internal static extern bool SetWindowPos(IntPtr h,IntPtr a,int x,int y,int w,int ht,uint f);
//  [DllImport("user32.dll",EntryPoint="GetWindowLongW")] internal static extern int GetWindowLong(IntPtr h,int i);
//  [DllImport("user32.dll")] internal static extern uint GetWindowThreadProcessId(IntPtr h,out uint p);
//  internal static bool Pinned(IntPtr h){return(GetWindowLong(h,-20)&8)!=0;}
//  internal static bool Pin(IntPtr h,bool value){return SetWindowPos(h,new IntPtr(value?-1:-2),0,0,0,0,0x13);}
//  internal static bool Top(IntPtr h){if(IsIconic(h))ShowWindowAsync(h,9);return SetWindowPos(h,IntPtr.Zero,0,0,0,0,3);}
// }

static class Native {
 [DllImport("user32.dll")] internal static extern bool IsWindow(IntPtr h); [DllImport("user32.dll")] internal static extern bool EnumWindows(EnumWindowsProc cb,IntPtr l); internal delegate bool EnumWindowsProc(IntPtr h,IntPtr l); [DllImport("user32.dll")] internal static extern int GetWindowTextLength(IntPtr h); [DllImport("user32.dll",CharSet=CharSet.Unicode)] internal static extern int GetClassName(IntPtr h,System.Text.StringBuilder sb,int max); [DllImport("user32.dll",CharSet=CharSet.Unicode)] internal static extern int GetWindowText(IntPtr h,System.Text.StringBuilder sb,int max);
 [DllImport("user32.dll")] internal static extern uint GetDoubleClickTime();
 [DllImport("user32.dll")] internal static extern IntPtr GetWindow(IntPtr h,uint cmd);
 internal static bool Above(IntPtr top,IntPtr bottom){for(IntPtr h=GetWindow(bottom,3);h!=IntPtr.Zero;h=GetWindow(h,3))if(h==top)return true;return false;}
 [DllImport("user32.dll")] internal static extern bool IsWindowVisible(IntPtr h);
 [DllImport("user32.dll")] internal static extern bool IsIconic(IntPtr h);
 [DllImport("user32.dll")] internal static extern bool ShowWindowAsync(IntPtr h,int n);
 [DllImport("user32.dll")] internal static extern bool SetForegroundWindow(IntPtr h);
 [DllImport("user32.dll")] internal static extern bool SetWindowPos(IntPtr h,IntPtr a,int x,int y,int w,int ht,uint f);
 [DllImport("user32.dll",EntryPoint="GetWindowLongW")] internal static extern int GetWindowLong(IntPtr h,int i);
 [DllImport("user32.dll",EntryPoint="SetWindowLongW")] internal static extern int SetWindowLong(IntPtr h,int i,int v);
 [DllImport("user32.dll")] internal static extern uint GetWindowThreadProcessId(IntPtr h,out uint p);
 [DllImport("user32.dll",SetLastError=true)] internal static extern bool SetWindowDisplayAffinity(IntPtr h,uint a);
 [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)] internal static extern IntPtr CreateEventW(IntPtr a,bool m,bool i,string n);
 [DllImport("kernel32.dll",SetLastError=true)] internal static extern bool SetEvent(IntPtr h);
 [DllImport("kernel32.dll",SetLastError=true)] internal static extern bool ResetEvent(IntPtr h);
 [DllImport("kernel32.dll",SetLastError=true)] internal static extern bool CloseHandle(IntPtr h);
 [DllImport("kernel32.dll",SetLastError=true)] internal static extern IntPtr OpenProcess(uint a,bool i,int p);
 [DllImport("kernel32.dll",SetLastError=true)] internal static extern IntPtr VirtualAllocEx(IntPtr h,IntPtr a,uint s,uint t,uint p);
 [DllImport("kernel32.dll",SetLastError=true)] internal static extern bool WriteProcessMemory(IntPtr h,IntPtr b,byte[] buf,uint s,out IntPtr w);
 [DllImport("kernel32.dll",SetLastError=true)] internal static extern IntPtr CreateRemoteThread(IntPtr h,IntPtr a,uint s,IntPtr e,IntPtr p,uint f,out uint id);
 [DllImport("kernel32.dll",SetLastError=true)] internal static extern IntPtr GetProcAddress(IntPtr m,string n);
 [DllImport("kernel32.dll",SetLastError=true)] internal static extern IntPtr GetModuleHandle(string n);
 [DllImport("kernel32.dll",SetLastError=true)] internal static extern uint WaitForSingleObject(IntPtr h,uint ms);
 [DllImport("kernel32.dll",SetLastError=true)] internal static extern bool GetExitCodeThread(IntPtr h,out uint c);
 internal static bool Pinned(IntPtr h){return(GetWindowLong(h,-20)&8)!=0;}
 internal static bool Pin(IntPtr h,bool value){return SetWindowPos(h,new IntPtr(value?-1:-2),0,0,0,0,0x13);}
 internal static bool Top(IntPtr h){if(IsIconic(h))ShowWindowAsync(h,9);return SetWindowPos(h,IntPtr.Zero,0,0,0,0,3);}

 const int GWL_EXSTYLE=-20,WS_EX_TOOLWINDOW=0x80,WS_EX_APPWINDOW=0x40000;
 const uint SWP_NOMOVE=2,SWP_NOSIZE=1,SWP_NOZORDER=4,SWP_NOACTIVATE=0x10,SWP_FRAMECHANGED=0x20;
 const uint WDA_NONE=0,WDA_EXCLUDEFROMCAPTURE=0x11;
 static readonly HashSet<int> injected=new HashSet<int>();
 static string BaseDir{get{return System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location)??".";}}
 internal static void Log(string m){try{System.IO.File.AppendAllText(System.IO.Path.Combine(BaseDir,"pioushider.log"),DateTime.Now.ToString("HH:mm:ss.fff")+" "+m+"\r\n");}catch{}}

 internal static bool HideApp(IntPtr handle,int pid,string name){
  if(handle==IntPtr.Zero||!IsWindow(handle))return false;
  try{
   int st=GetWindowLong(handle,GWL_EXSTYLE);
   int ds=(st&~WS_EX_APPWINDOW)|WS_EX_TOOLWINDOW;
   if(ds!=st){SetWindowLong(handle,GWL_EXSTYLE,ds);SetWindowPos(handle,IntPtr.Zero,0,0,0,0,SWP_NOMOVE|SWP_NOSIZE|SWP_NOZORDER|SWP_FRAMECHANGED|SWP_NOACTIVATE);}
  }catch{}
  try{SetWindowDisplayAffinity(handle,WDA_EXCLUDEFROMCAPTURE);}catch{}
  try{
   IntPtr ev=CreateEventW(IntPtr.Zero,true,true,"Local\\PiousHiderHide_"+pid);
   if(ev!=IntPtr.Zero)SetEvent(ev);
  }catch{}
  if(!injected.Contains(pid)){
   string dll=System.IO.Path.Combine(BaseDir,"PiousHiderHelper.dll");
   if(System.IO.File.Exists(dll)){
    if(Inject(pid,dll)){injected.Add(pid);Log("INJECT OK pid="+pid+" "+name);}
    else Log("INJECT FAIL pid="+pid+" "+name);
   }else Log("DLL MISSING: "+dll);
  }
  try{MuteAudio(pid,true);}catch{}
  try{SetNotifications(name,false);}catch{}
  Log("HIDE pid="+pid+" hwnd="+handle+" "+name);
  return true;
 }

 internal static bool UnhideApp(IntPtr handle,int pid,string name){
  if(handle==IntPtr.Zero||!IsWindow(handle))return false;
  try{
   int st=GetWindowLong(handle,GWL_EXSTYLE);
   int ds=(st&~WS_EX_TOOLWINDOW)|WS_EX_APPWINDOW;
   if(ds!=st){SetWindowLong(handle,GWL_EXSTYLE,ds);SetWindowPos(handle,IntPtr.Zero,0,0,0,0,SWP_NOMOVE|SWP_NOSIZE|SWP_NOZORDER|SWP_FRAMECHANGED|SWP_NOACTIVATE);}
  }catch{}
  try{SetWindowDisplayAffinity(handle,WDA_NONE);}catch{}
  try{
   IntPtr ev=CreateEventW(IntPtr.Zero,true,false,"Local\\PiousHiderHide_"+pid);
   if(ev!=IntPtr.Zero)ResetEvent(ev);
  }catch{}
  try{MuteAudio(pid,false);}catch{}
  try{SetNotifications(name,true);}catch{}
  Log("UNHIDE pid="+pid+" hwnd="+handle+" "+name);
  return true;
 }

 static bool Inject(int pid,string dllPath){
  if(string.IsNullOrEmpty(dllPath)||!System.IO.File.Exists(dllPath))return false;
  const uint ALL=0x1F0FFF,MEM_COMMIT=0x1000,PAGE_RW=4;
  IntPtr hp=IntPtr.Zero,rm=IntPtr.Zero,th=IntPtr.Zero;
  try{
   hp=OpenProcess(ALL,false,pid);if(hp==IntPtr.Zero)return false;
   byte[] b=System.Text.Encoding.Unicode.GetBytes(dllPath+"\0");
   rm=VirtualAllocEx(hp,IntPtr.Zero,(uint)b.Length,MEM_COMMIT,PAGE_RW);if(rm==IntPtr.Zero)return false;
   IntPtr wr;if(!WriteProcessMemory(hp,rm,b,(uint)b.Length,out wr))return false;
   IntPtr ll=GetProcAddress(GetModuleHandle("kernel32.dll"),"LoadLibraryW");if(ll==IntPtr.Zero)return false;
   uint tid;th=CreateRemoteThread(hp,IntPtr.Zero,0,ll,rm,0,out tid);if(th==IntPtr.Zero)return false;
   WaitForSingleObject(th,5000);uint ec;if(!GetExitCodeThread(th,out ec))return false;
   return ec!=0;
  }catch{return false;}
  finally{if(th!=IntPtr.Zero)CloseHandle(th);if(hp!=IntPtr.Zero)CloseHandle(hp);}
 }

 static void SetNotifications(string procName,bool enabled){
  if(string.IsNullOrEmpty(procName))return;
  try{
   using(var r=Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Notifications\Settings")){
    if(r==null)return;
    foreach(var s in r.GetSubKeyNames()){
     if(s.IndexOf(procName,StringComparison.OrdinalIgnoreCase)<0)continue;
     using(var sub=r.OpenSubKey(s,true))if(sub!=null)sub.SetValue("Enabled",enabled?1:0,Microsoft.Win32.RegistryValueKind.DWord);
    }
   }
  }catch{}
 }

 [ComImport,Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]class MMEnum{}
 [Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]interface IMMDeviceEnumerator{int A();int GetDefaultAudioEndpoint(int d,int r,out object p);}
 [Guid("D666063F-1587-4E43-81F1-B948E807363F"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]interface IMMDevice{int Activate(ref Guid i,int c,IntPtr p,out object o);}
 [Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]interface IAudMgr2{int A();int B();int GetSessionEnumerator(out object s);}
 [Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]interface IAudEnum{int GetCount(out int c);int GetSession(int i,out object s);}
 [Guid("BFB7FF88-7239-4FC9-8FA2-07C950BE9C6D"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]interface IAudCtrl2{
  int GetState(out int s);int GetDisplayName([MarshalAs(UnmanagedType.LPWStr)]out string s);int SetDisplayName([MarshalAs(UnmanagedType.LPWStr)]string v,ref Guid c);
  int GetIconPath([MarshalAs(UnmanagedType.LPWStr)]out string p);int SetIconPath([MarshalAs(UnmanagedType.LPWStr)]string v,ref Guid c);
  int GetGroupingParam(out Guid g);int SetGroupingParam(ref Guid g,ref Guid c);
  int Reg(IntPtr n);int Unreg(IntPtr n);
  int GetSessionIdentifier([MarshalAs(UnmanagedType.LPWStr)]out string p);
  int GetSessionInstanceIdentifier([MarshalAs(UnmanagedType.LPWStr)]out string p);
  int GetProcessId(out uint p);int IsSystemSoundsSession();int SetDucking([MarshalAs(UnmanagedType.Bool)]bool o);
 }
 [Guid("87CE5498-68D6-44E5-9215-6DA47EF883D8"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]interface ISimpleVol{
  int SetMasterVolume(float l,ref Guid c);int GetMasterVolume(out float l);
  int SetMute([MarshalAs(UnmanagedType.Bool)]bool m,ref Guid c);int GetMute([MarshalAs(UnmanagedType.Bool)]out bool m);
 }

 static void MuteAudio(int pid,bool mute){
  try{
   var e=(IMMDeviceEnumerator)(new MMEnum());
   object d;if(e.GetDefaultAudioEndpoint(0,0,out d)!=0)return;
   var dev=(IMMDevice)d;Guid iid=typeof(IAudMgr2).GUID;object mo;
   if(dev.Activate(ref iid,23,IntPtr.Zero,out mo)!=0)return;
   var mgr=(IAudMgr2)mo;object eo;if(mgr.GetSessionEnumerator(out eo)!=0)return;
   var en=(IAudEnum)eo;int n;if(en.GetCount(out n)!=0)return;Guid ctx=Guid.Empty;
   for(int i=0;i<n;i++){
    object so;if(en.GetSession(i,out so)!=0)continue;
    var ctrl=so as IAudCtrl2;if(ctrl==null)continue;
    uint sp;if(ctrl.GetProcessId(out sp)!=0)continue;if(sp!=(uint)pid)continue;
    var vol=so as ISimpleVol;if(vol!=null)vol.SetMute(mute,ref ctx);break;
   }
  }catch{}
 }
}







public sealed class Row {
 internal IntPtr Handle;internal int Pid;
 public string Title{get;set;}public string App{get;set;} public string Pin{get;set;} public string State{get;set;}public ImageSource Icon{get;set;} public bool IsHidden{get;set;}
}
sealed class CosmicField:Canvas {
 sealed class Sprite{public FrameworkElement Image;public TranslateTransform Move;public ScaleTransform Scale;public string Kind;public double X,Y,W,H,Dx,Dy,Seconds;}
 readonly List<Sprite> objects=new List<Sprite>();readonly AxisAngleRotation3D earthSpin=new AxisAngleRotation3D(new Vector3D(0,1,0),0);readonly Random rng=new Random(191);readonly Point[] distantStars=Enumerable.Range(0,150).Select(i=>new Point(((i*137.507764)%360)/360,((i*71.6417)%360)/360)).ToArray();readonly Brush faintStar=Solid("#7791ACC7");readonly Brush brightStar=Solid("#B5D9F6FF");
 static Brush Solid(string x){var b=(Brush)new BrushConverter().ConvertFromString(x);b.Freeze();return b;}
 static Brush Shade(string a,string b){var g=new RadialGradientBrush((Color)ColorConverter.ConvertFromString(a),(Color)ColorConverter.ConvertFromString(b)){GradientOrigin=new Point(.32,.24)};g.Freeze();return g;}
 static Pen Edge(string c,double w){var p=new Pen(Solid(c),w);p.Freeze();return p;}
 static void E(DrawingContext d,Brush b,double x,double y,double rx,double ry,Pen p=null){d.DrawEllipse(b,p,new Point(x,y),rx,ry);}
 static void P(DrawingContext d,string g,Brush fill,Pen edge=null){var v=Geometry.Parse(g);v.Freeze();d.DrawGeometry(fill,edge,v);}
 ImageSource Asset(string kind){string file=System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Robot3D","Assets","Space",kind+".png");if(File.Exists(file)){try{var bmp=new BitmapImage();bmp.BeginInit();bmp.CacheOption=BitmapCacheOption.OnLoad;bmp.UriSource=new Uri(file);bmp.EndInit();bmp.Freeze();return bmp;}catch{}}return Art(kind);}
 DrawingImage Art(string kind){var group=new DrawingGroup();using(var d=group.Open()){
  d.DrawRectangle(Brushes.Transparent,null,new Rect(0,0,120,120));
  if(kind=="earth"){E(d,Shade("#ABC1D4","#152C52"),60,60,48,48);P(d,"M 30,35 Q 50,21 70,37 L 65,52 L 78,68 L 62,92 L 52,61 L 35,55 Z",Solid("#648A62"));}
  else if(kind=="satellite"){d.PushTransform(new RotateTransform(-23,60,60));var metal=new LinearGradientBrush(Color.FromRgb(215,221,227),Color.FromRgb(53,58,68),0);d.DrawRoundedRectangle(metal,Edge("#BBC1C5",1),new Rect(45,34,30,52),4,4);d.DrawRectangle(Solid("#27475F"),Edge("#9DB0B1",1),new Rect(4,45,36,27));d.DrawRectangle(Solid("#27475F"),Edge("#9DB0B1",1),new Rect(80,45,36,27));for(int x=10;x<114;x+=9)if(x<40||x>80)d.DrawLine(Edge("#7798B0",.7),new Point(x,45),new Point(x,72));E(d,metal,60,34,14,7);d.Pop();}
  else if(kind=="comet"){var tail=new LinearGradientBrush(Color.FromArgb(0,220,230,240),Color.FromArgb(185,235,245,255),0);P(d,"M 4,5 Q 57,20 95,91 Q 55,71 4,5 Z",tail);E(d,Shade("#E8F9FF","#00DBECFF"),92,88,17,17);E(d,Solid("#E9F6FF"),92,88,4,4);}
  else if(kind=="saturn"){d.PushTransform(new RotateTransform(-24,60,60));E(d,null,60,60,56,19,Edge("#7CB8C7",6));E(d,Shade("#F3D8A0","#65527B"),60,60,34,34);P(d,"M 9,64 Q 60,92 111,64",null,Edge("#F5CC89",5));d.Pop();}
  else if(kind=="sun"){E(d,Shade("#56FFD56A","#00FFB647"),60,60,59,59);E(d,Shade("#FFFFE2A0","#FFB45536"),60,60,34,34);}
  else if(kind=="moon"){E(d,Shade("#E4E9F5","#58647C"),60,60,39,39);foreach(var q in new[]{new Point(43,48),new Point(77,65),new Point(48,78),new Point(68,40)})E(d,Solid("#52647B"),q.X,q.Y,6,5);}
  else if(kind=="rocket"){d.PushTransform(new RotateTransform(32,60,60));var metal=new LinearGradientBrush(Color.FromRgb(229,235,240),Color.FromRgb(63,71,75),0);P(d,"M 60,4 Q 72,18 74,31 L 74,91 L 46,91 L 46,31 Q 48,18 60,4 Z",metal,Edge("#C9D1D4",.7));d.DrawRectangle(Solid("#333C40"),null,new Rect(46,45,28,6));d.DrawRectangle(Solid("#737D84"),null,new Rect(46,75,28,2));E(d,Shade("#E0F7FF","#293A42"),60,27,5,5);d.DrawRectangle(Solid("#33383D"),null,new Rect(51,91,18,6));E(d,Shade("#FFD9A0","#00FFA563"),60,105,6,12);d.Pop();}
  else if(kind=="ufo"){E(d,Shade("#B7FFDB","#387C87"),60,48,24,25,Edge("#97EADC",1));E(d,Solid("#233746"),52,47,4,7);E(d,Solid("#233746"),68,47,4,7);E(d,Shade("#C9F0FF","#3C5B95"),60,72,52,16,Edge("#72CBD9",1));for(int i=0;i<5;i++)E(d,Solid("#ACFFF4"),25+i*17,73,3,3);}
  else {E(d,Shade("#EDF8FF","#00CBEAFF"),60,60,43,43);P(d,"M 60,12 L 65,54 L 104,60 L 65,65 L 60,108 L 55,65 L 16,60 L 55,54 Z",Solid("#D4EEFF"));}
 }group.Freeze();var image=new DrawingImage(group);image.Freeze();return image;}
 FrameworkElement Globe(double size){string path=System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Robot3D","Assets","Space","earth_map.jpg");if(!File.Exists(path))return new Image{Source=Asset("earth"),Width=size,Height=size};
 var map=new BitmapImage();map.BeginInit();map.CacheOption=BitmapCacheOption.OnLoad;map.UriSource=new Uri(path);map.EndInit();map.Freeze();
 var texture=new ImageBrush(map){Stretch=Stretch.Fill};texture.Freeze();var material=new DiffuseMaterial(texture);material.Freeze();
 const int rings=24,slices=48;var mesh=new MeshGeometry3D();for(int i=0;i<=rings;i++){double phi=Math.PI*i/rings;for(int j=0;j<=slices;j++){double theta=2*Math.PI*j/slices;var n=new Vector3D(Math.Sin(phi)*Math.Cos(theta),Math.Cos(phi),Math.Sin(phi)*Math.Sin(theta));mesh.Positions.Add(new Point3D(n.X,n.Y,n.Z));mesh.Normals.Add(n);mesh.TextureCoordinates.Add(new Point((double)j/slices,(double)i/rings));}}
 for(int i=0;i<rings;i++)for(int j=0;j<slices;j++){int a=i*(slices+1)+j,b=a+slices+1;foreach(int x in new[]{a,a+1,b,a+1,b+1,b})mesh.TriangleIndices.Add(x);}mesh.Freeze();
 var planet=new GeometryModel3D(mesh,material){BackMaterial=material};var transform=new Transform3DGroup();transform.Children.Add(new RotateTransform3D(earthSpin));transform.Children.Add(new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0,0,1),-23.4)));planet.Transform=transform;
 var group=new Model3DGroup();group.Children.Add(new AmbientLight(Color.FromRgb(160,165,175)));group.Children.Add(new DirectionalLight(Color.FromRgb(210,210,210),new Vector3D(-.7,-.45,-1)));group.Children.Add(planet);
 var view=new Viewport3D{Width=size,Height=size,Camera=new OrthographicCamera(new Point3D(0,0,4),new Vector3D(0,0,-1),new Vector3D(0,1,0),2.08),IsHitTestVisible=false,ClipToBounds=true};view.Children.Add(new ModelVisual3D{Content=group});return view;
 }
 void Add(string kind,double x,double y,double w,double dx,double dy,double seconds){FrameworkElement im=kind=="earth"?Globe(w):(FrameworkElement)new Image{Source=Asset(kind),Width=w,Height=w,Opacity=kind=="star"?.65:.93,IsHitTestVisible=false,Stretch=Stretch.Uniform};var mv=new TranslateTransform();var sc=new ScaleTransform(1,1);var tg=new TransformGroup();tg.Children.Add(sc);tg.Children.Add(mv);im.RenderTransform=tg;im.RenderTransformOrigin=new Point(.5,.5);im.CacheMode=new BitmapCache(1);Children.Add(im);objects.Add(new Sprite{Image=im,Move=mv,Scale=sc,Kind=kind,X=x,Y=y,W=w,H=w,Dx=dx,Dy=dy,Seconds=seconds});}
 public CosmicField(){ClipToBounds=true;IsHitTestVisible=false;Add("sun",.12,.23,142,-16,5,18);Add("earth",.16,.46,260,-37,12,20);Add("saturn",.84,.48,142,-18,6,22);Add("moon",.82,.22,112,-30,10,18);Add("rocket",.88,.43,104,-62,28,12);Add("satellite",.32,.18,104,-40,16,13);Add("comet",.64,.14,124,-105,62,12);Add("ufo",.045,.78,46,11,-15,12);for(int i=0;i<14;i++){double x=i%2==0?.012+rng.NextDouble()*.07:.91+rng.NextDouble()*.075;Add("star",x,.05+rng.NextDouble()*.9,9+rng.NextDouble()*8,-20-i*2,8+i,5+rng.NextDouble()*9);}for(int i=0;i<12;i++){double x=.19+rng.NextDouble()*.62,y=.13+rng.NextDouble()*.47;Add("star",x,y,5+rng.NextDouble()*5,(x-.5)*110,(y-.45)*90,7+rng.NextDouble()*8);}SizeChanged+=delegate{ArrangeSprites();if(IsVisible&&ActualWidth>10)Start();};IsVisibleChanged+=delegate{if(IsVisible){ArrangeSprites();Start();}else Stop();};}
 protected override void OnRender(DrawingContext d){base.OnRender(d);for(int i=0;i<distantStars.Length;i++){var q=distantStars[i];double r=i%13==0?1.2:.55;d.DrawEllipse(i%13==0?brightStar:faintStar,null,new Point(q.X*ActualWidth,q.Y*ActualHeight),r,r);}}
 void ArrangeSprites(){foreach(var o in objects){SetLeft(o.Image,Math.Max(0,ActualWidth*o.X-o.W/2));SetTop(o.Image,Math.Max(0,ActualHeight*o.Y-o.H/2));}}
 static DoubleAnimationUsingKeyFrames Travel(double start,double end,double sec,double delay,bool opacity=false){var a=new DoubleAnimationUsingKeyFrames{Duration=TimeSpan.FromSeconds(sec),RepeatBehavior=RepeatBehavior.Forever,BeginTime=TimeSpan.FromMilliseconds(delay*1000)};if(opacity){a.KeyFrames.Add(new LinearDoubleKeyFrame(0,KeyTime.FromPercent(0)));a.KeyFrames.Add(new LinearDoubleKeyFrame(.95,KeyTime.FromPercent(.13)));a.KeyFrames.Add(new LinearDoubleKeyFrame(.95,KeyTime.FromPercent(.77)));a.KeyFrames.Add(new LinearDoubleKeyFrame(0,KeyTime.FromPercent(1)));}else{a.KeyFrames.Add(new LinearDoubleKeyFrame(start,KeyTime.FromPercent(0)));a.KeyFrames.Add(new EasingDoubleKeyFrame(end,KeyTime.FromPercent(1),new QuadraticEase{EasingMode=EasingMode.EaseIn}));}return a;}
 // A cinema flyby: object begins around the windshield's vanishing point, approaches,
 // then passes the observer to one side, above or below. Two complete route sets alternate.
 static Point FlyDirection(int objectIndex,int round){
  Point[] first={new Point(0,1),new Point(-1,0),new Point(.22,-1),new Point(1,.14),new Point(-.55,-1),new Point(.78,-1),new Point(-1,.40),new Point(1,-.48)};
  Point[] second={new Point(0,-1),new Point(1,.08),new Point(-.2,1),new Point(-1,-.14),new Point(.55,1),new Point(-.78,1),new Point(1,-.4),new Point(-1,.48)};
  return (round%2==0?first:second)[objectIndex];
 }
 static DoubleAnimationUsingKeyFrames FlybyTrack(int track,int index,double begin,double sec,double cycle,double viewportW,double viewportH,double baseX,double baseY,double size){
  var a=new DoubleAnimationUsingKeyFrames{Duration=TimeSpan.FromSeconds(cycle*2),RepeatBehavior=RepeatBehavior.Forever};a.KeyFrames.Add(new DiscreteDoubleKeyFrame(0,KeyTime.FromTimeSpan(TimeSpan.Zero)));
  double maxZoom=index<4?4.65:index==5?3.85:3.35;
  const int slices=36;
  for(int round=0;round<2;round++){double t0=begin+round*cycle;Point dir=FlyDirection(index,round);double farX=viewportW*.37-baseX,farY=viewportH*.40-baseY;
   double exitX=dir.X*(viewportW*.63+size*maxZoom*.55),exitY=dir.Y*(viewportH*.68+size*maxZoom*.55);
   for(int j=0;j<=slices;j++){double u=j/(double)slices,distance=Math.Pow(u,3.35),zoom=.27+(maxZoom-.27)*Math.Pow(u,2.35);
    double opacity=.98*Math.Min(1,Math.Min(u/.085,(1-u)/.11));opacity=Math.Max(0,opacity);
    double arc=viewportW*.15*Math.Sin(Math.PI*u);double value=track==0?farX+exitX*distance+arc:track==1?farY+exitY*distance:track==2?zoom:opacity;var time=KeyTime.FromTimeSpan(TimeSpan.FromSeconds(t0+u*sec));
    if(j==0)a.KeyFrames.Add(new DiscreteDoubleKeyFrame(value,time));else a.KeyFrames.Add(new LinearDoubleKeyFrame(value,time));}
  }
  a.KeyFrames.Add(new DiscreteDoubleKeyFrame(track==3?0:track==2?.27:0,KeyTime.FromTimeSpan(TimeSpan.FromSeconds(cycle*2))));return a;
 }
 internal bool TestFlybyRoutes(){return FlyDirection(0,0).Y>0&&FlyDirection(0,1).Y<0&&FlyDirection(1,0).X<0&&FlyDirection(1,1).X>0&&FlyDirection(2,0).Y<0&&FlyDirection(2,1).Y>0;}
 public int VisibleMajorCount{get{return objects.Count(o=>o.Kind!="star"&&o.Image.Opacity>.05);}}public double EarthScale{get{return objects.First(o=>o.Kind=="earth").Scale.ScaleX;}}
 void Start(){var axial=new DoubleAnimation(0,360,TimeSpan.FromSeconds(72)){RepeatBehavior=RepeatBehavior.Forever};Timeline.SetDesiredFrameRate(axial,24);earthSpin.BeginAnimation(AxisAngleRotation3D.AngleProperty,axial);
  var ordered=new[]{"earth","moon","sun","saturn","satellite","rocket","comet","ufo"};double[] durations={18,13,16,17,13,13,12,10};double total=durations.Sum();int index=0;
  foreach(var o in objects){bool star=o.Kind=="star";double dx=(o.X-.5)*ActualWidth,dy=(o.Y-.35)*ActualHeight,ix=-dx*.65,iy=-dy*.65,ex=dx*(star?.95:2.2),ey=dy*(star?.95:2.2);
   o.Move.X=ix;o.Move.Y=iy;o.Scale.ScaleX=o.Scale.ScaleY=star?.35:.23;o.Image.Opacity=0;
   if(star){double sec=15+index%8*1.5,delay=(index%12)*.36;o.Move.BeginAnimation(TranslateTransform.XProperty,Travel(ix,ex,sec,delay));o.Move.BeginAnimation(TranslateTransform.YProperty,Travel(iy,ey,sec,delay));o.Scale.BeginAnimation(ScaleTransform.ScaleXProperty,Travel(.35,1.15,sec,delay));o.Scale.BeginAnimation(ScaleTransform.ScaleYProperty,Travel(.35,1.15,sec,delay));o.Image.BeginAnimation(OpacityProperty,Travel(0,1,sec,delay,true));}
   else{int k=Array.IndexOf(ordered,o.Kind);if(k<0)continue;double begin=durations.Take(k).Sum(),sec=durations[k];double bx=Math.Max(0,ActualWidth*o.X-o.W*.5)+o.W*.5,by=Math.Max(0,ActualHeight*o.Y-o.H*.5)+o.H*.5;var x=FlybyTrack(0,k,begin,sec,total,ActualWidth,ActualHeight,bx,by,o.W);var y=FlybyTrack(1,k,begin,sec,total,ActualWidth,ActualHeight,bx,by,o.W);var z=FlybyTrack(2,k,begin,sec,total,ActualWidth,ActualHeight,bx,by,o.W);var opacity=FlybyTrack(3,k,begin,sec,total,ActualWidth,ActualHeight,bx,by,o.W);o.Move.BeginAnimation(TranslateTransform.XProperty,x);o.Move.BeginAnimation(TranslateTransform.YProperty,y);o.Scale.BeginAnimation(ScaleTransform.ScaleXProperty,z);o.Scale.BeginAnimation(ScaleTransform.ScaleYProperty,z.Clone());o.Image.BeginAnimation(OpacityProperty,opacity);}index++;}}
 void Stop(){earthSpin.BeginAnimation(AxisAngleRotation3D.AngleProperty,null);foreach(var o in objects){o.Move.BeginAnimation(TranslateTransform.XProperty,null);o.Move.BeginAnimation(TranslateTransform.YProperty,null);o.Scale.BeginAnimation(ScaleTransform.ScaleXProperty,null);o.Scale.BeginAnimation(ScaleTransform.ScaleYProperty,null);o.Image.BeginAnimation(OpacityProperty,null);}}
 public bool IsMoving{get{return earthSpin.Angle>.01&&objects.Count>=19&&objects.Any(o=>Math.Abs(o.Move.X)+Math.Abs(o.Move.Y)>.001);}}
}
sealed class HudFrame:FrameworkElement{readonly BitmapImage shell;public HudFrame(){RenderOptions.SetBitmapScalingMode(this,BitmapScalingMode.HighQuality);string path=System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Robot3D","Assets","Space","cockpit_shell.png");if(File.Exists(path)){var b=new BitmapImage();b.BeginInit();b.CacheOption=BitmapCacheOption.OnLoad;b.UriSource=new Uri(path);b.EndInit();b.Freeze();shell=b;}}
 static Brush B(string c){var v=(Brush)new BrushConverter().ConvertFromString(c);v.Freeze();return v;}
 static LinearGradientBrush Metal(){var g=new LinearGradientBrush{StartPoint=new Point(0,0),EndPoint=new Point(1,1)};g.GradientStops.Add(new GradientStop(Color.FromRgb(9,11,15),0));g.GradientStops.Add(new GradientStop(Color.FromRgb(63,72,80),.38));g.GradientStops.Add(new GradientStop(Color.FromRgb(13,17,20),.65));g.GradientStops.Add(new GradientStop(Color.FromRgb(27,35,40),1));g.Freeze();return g;}
 static void Shape(DrawingContext d,string p,Brush fill,Pen line){var g=Geometry.Parse(p);g.Freeze();d.DrawGeometry(fill,line,g);}
 protected override void OnRender(DrawingContext d){double w=ActualWidth,h=ActualHeight;if(w<10||h<10)return;if(shell!=null){d.DrawImage(shell,new Rect(0,0,w,h));return;}d.PushTransform(new ScaleTransform(w/1440,h/900));
  var metal=Metal();var dark=B("#11171C");var trim=new Pen(B("#64777B"),1.3);var edge=new Pen(B("#2B3D44"),2);
  // Two sweeping curved windshield ribs, overhead canopy and broad instrument deck.
  Shape(d,"M 0,0 L 292,0 C 77,195 46,445 213,687 L 179,720 C -10,437 11,181 199,0 Z",metal,trim);
  Shape(d,"M 1440,0 L 1148,0 C 1363,195 1394,445 1227,687 L 1261,720 C 1450,437 1429,181 1241,0 Z",metal,trim);
  Shape(d,"M 315,0 L 1125,0 L 1011,80 Q 720,139 429,80 Z",metal,edge);
  Shape(d,"M 448,68 C 190,182 218,466 365,638 L 390,622 C 261,431 278,232 485,72 Z",metal,trim);
  Shape(d,"M 992,68 C 1250,182 1222,466 1075,638 L 1050,622 C 1179,431 1162,232 955,72 Z",metal,trim);
  Shape(d,"M 0,740 L 210,658 L 350,608 Q 720,552 1090,608 L 1230,658 L 1440,740 L 1440,900 L 0,900 Z",new LinearGradientBrush(Color.FromRgb(42,50,57),Color.FromRgb(6,9,11),90),trim);
  Shape(d,"M 0,775 L 195,704 L 356,671 Q 720,628 1084,671 L 1245,704 L 1440,775",null,new Pen(B("#665D75"),2));
  Shape(d,"M 72,807 L 150,764 L 225,764 L 181,840 L 54,840 Z",dark,edge);Shape(d,"M 1368,807 L 1290,764 L 1215,764 L 1259,840 L 1386,840 Z",dark,edge);
  for(int i=0;i<5;i++){d.DrawRoundedRectangle(B(i==1?"#C3A5D2":"#34303D"),null,new Rect(80+i*18,814,10,4),2,2);d.DrawRoundedRectangle(B(i==3?"#D7B47C":"#34303D"),null,new Rect(1270+i*18,814,10,4),2,2);}
  d.Pop();}
}

sealed class Beam:Canvas{
 public Point From,To,LeftEye,RightEye;public bool EyeAnchored,Overlay;public double Phase;
 readonly MatrixTransform[] matrices={new MatrixTransform(),new MatrixTransform()};readonly Image[] rays=new Image[2];
 public static readonly DependencyProperty RevealProperty=DependencyProperty.Register("Reveal",typeof(double),typeof(Beam),new FrameworkPropertyMetadata(1.0,(obj,e)=>((Beam)obj).Refresh()));
 public double Reveal{get{return(double)GetValue(RevealProperty);}set{SetValue(RevealProperty,value);}}
 static DrawingImage RayArt(){var g=new DrawingGroup();using(var d=g.Open()){
  d.DrawRectangle(Brushes.Transparent,null,new Rect(0,0,1000,60));var gradient=new LinearGradientBrush(Color.FromArgb(110,242,232,255),Color.FromArgb(0,201,183,255),0);var geom=Geometry.Parse("M 0,26 L 1000,-190 L 1000,250 L 0,34 Z");d.DrawGeometry(gradient,null,geom);
  var core=new LinearGradientBrush(Color.FromArgb(130,249,241,255),Color.FromArgb(10,212,195,255),0);d.DrawLine(new Pen(core,1.5),new Point(0,30),new Point(1000,30));
 }g.Freeze();var a=new DrawingImage(g);a.Freeze();return a;}
 public Beam(){var art=RayArt();for(int i=0;i<2;i++){rays[i]=new Image{Source=art,Width=1000,Height=60,RenderTransform=matrices[i],IsHitTestVisible=false,Opacity=Overlay?.72:.42,Effect=new System.Windows.Media.Effects.BlurEffect{Radius=Overlay?18:26,KernelType=KernelType.Gaussian}};Children.Add(rays[i]);}IsHitTestVisible=false;ClipToBounds=true;}
 public void Refresh(){if(rays[0]==null)return;for(int i=0;i<2;i++){Point eye=EyeAnchored?(i==0?LeftEye:RightEye):new Point(From.X+(i==0?-10:10),From.Y);Vector delta=(To-eye)*Math.Max(.001,Math.Min(1,Reveal));double len=delta.Length;if(len<.01)continue;double c=delta.X/len,n=delta.Y/len,scale=len/1000.0,spread=Overlay?1.1:1.9;var m=new Matrix(c*scale,n*scale,-n*spread,c*spread,eye.X+30*n*spread,eye.Y-30*c*spread);if(matrices[i].Matrix!=m)matrices[i].Matrix=m;}}
 public bool Anchored{get{return EyeAnchored&&Math.Abs(matrices[0].Matrix.OffsetX)>0&&Math.Abs(matrices[1].Matrix.OffsetX)>0;}} public bool TracksTarget{get{return Anchored&&Math.Abs(Reveal-1)<.01&&matrices.All(m=>(m.Matrix.Transform(new Point(1000,30))-To).Length<.6);}}
}

sealed class Manager:Window {
 const double Bubble=200;const double DockInset=14;readonly Grid root=new Grid(),sceneLayer=new Grid();readonly Stopwatch flightClock=new Stopwatch();readonly DispatcherTimer hoverDelay=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(420)};Button hoverTile;string hoverName;double hoverSpeechUntil;bool spaceDragging;Point spaceOrigin;double manualHeading,manualTarget,manualStart,manualPitch,manualPitchTarget,manualPitchStart,lastFlightFrame;readonly RotateTransform cockpitRoll=new RotateTransform(),spaceRoll=new RotateTransform();readonly TranslateTransform cockpitShift=new TranslateTransform(),spaceShift=new TranslateTransform();readonly ScaleTransform cockpitZoom=new ScaleTransform(1.12,1.12);readonly Canvas telemetry=new Canvas{IsHitTestVisible=false};readonly TextBlock speedReadout=new TextBlock(),bankReadout=new TextBlock(),navReadout=new TextBlock();readonly Border speedBar=new Border(),bankBar=new Border();readonly Ellipse navGlow=new Ellipse();readonly List<Border> speedLeds=new List<Border>(),bankLeds=new List<Border>();double lastTelemetry;readonly EllipseGeometry heartIris=new EllipseGeometry();readonly Ellipse heartRing=new Ellipse{Stroke=new SolidColorBrush(Color.FromRgb(255,74,161)),StrokeThickness=3,Width=40,Height=40,IsHitTestVisible=false,Visibility=Visibility.Collapsed,HorizontalAlignment=HorizontalAlignment.Left,VerticalAlignment=VerticalAlignment.Top};readonly ScaleTransform heartRingScale=new ScaleTransform(1,1);bool heartOpening;readonly Border card=new Border();readonly Border backdrop=new Border{Visibility=Visibility.Collapsed,IsHitTestVisible=false};readonly CosmicField cosmic=new CosmicField{Visibility=Visibility.Collapsed,IsHitTestVisible=false};readonly HudFrame hud=new HudFrame{Visibility=Visibility.Collapsed,IsHitTestVisible=false};double lastCosmic,lastBeam;
 readonly Mascot mascot=new Mascot();readonly TextBlock greetingText=new TextBlock{FontFamily=new FontFamily("Segoe UI"),FontSize=13,FontWeight=FontWeights.SemiBold,Foreground=Brushes.White,HorizontalAlignment=HorizontalAlignment.Center};readonly Border greetingPanel=new Border{VerticalAlignment=VerticalAlignment.Bottom,HorizontalAlignment=HorizontalAlignment.Center,Padding=new Thickness(8,2,8,2),CornerRadius=new CornerRadius(8),Background=new SolidColorBrush(Color.FromArgb(175,15,15,22)),Visibility=Visibility.Collapsed,IsHitTestVisible=false};readonly DispatcherTimer greetingTimer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(85)};SpeechSynthesizer greetingVoice;System.Media.SoundPlayer greetingPlayer,hoverPlayer;int greetingTicks;const string Greeting="I'm Pious"; readonly Beam beam=new Beam{IsHitTestVisible=false,Visibility=Visibility.Collapsed}; readonly Beam eyeRays=new Beam{Overlay=true,IsHitTestVisible=false,Visibility=Visibility.Collapsed}; readonly CheckBox sound=new CheckBox{Content="Robot sound effects",IsChecked=true}; readonly Stopwatch beamClock=Stopwatch.StartNew(); System.Media.SoundPlayer player; readonly TranslateTransform panelMotion=new TranslateTransform(); readonly ScaleTransform panelScale=new ScaleTransform(1,1),topPulseScale=new ScaleTransform(1,1); readonly DispatcherTimer topFeedbackTimer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(560)}; bool pendingTopOff;
 readonly DispatcherTimer tap=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(Math.Max(360,Native.GetDoubleClickTime()))};bool alwaysOnTop=true;readonly CheckBox topMode=new CheckBox{Content="Keep Mini-Bot above other windows",IsChecked=true};
 readonly DispatcherTimer refresh=new DispatcherTimer{Interval=TimeSpan.FromSeconds(5)},snap=new DispatcherTimer{Interval=TimeSpan.FromSeconds(3)},autocollapse=new DispatcherTimer{Interval=TimeSpan.FromSeconds(60)};
 readonly TranslateTransform dockMotion=new TranslateTransform(),headerMotion=new TranslateTransform(); Border flightDock; DockPanel flightHeader;readonly StackPanel appDock=new StackPanel{Orientation=Orientation.Horizontal};readonly Border infoCard=new Border();readonly StackPanel infoBody=new StackPanel();readonly TranslateTransform infoMotion=new TranslateTransform();readonly ScaleTransform infoScale=new ScaleTransform(1,1);bool panelClosing;Row queuedRow;bool queuedSettings;readonly TextBlock infoHeading=new TextBlock(),infoStatus=new TextBlock();readonly Image infoIcon=new Image();StackPanel commandButtons;StackPanel settingsBody;bool infoOpen,showingSettings;int infoVersion; string selectedCategory="All"; StackPanel categoryBar; System.Collections.Generic.List<Row> allRows=new System.Collections.Generic.List<Row>(); string explorerApp=null; Row explorerRow=null;Button selectedDockButton;readonly DataGrid grid=new DataGrid();readonly TextBox query=new TextBox();readonly TextBlock status=new TextBlock(),themeText=new TextBlock(),appTitle=new TextBlock(),commandSelection=new TextBlock();
 readonly List<Button> buttons=new List<Button>();readonly Dictionary<string,ImageSource> iconCache=new Dictionary<string,ImageSource>();
 readonly TabControl tabs=new TabControl();readonly ComboBox theme=new ComboBox();readonly Button top,pin,min,restore;Button hideToggle; readonly System.Collections.Generic.HashSet<IntPtr> hiddenHandles=new System.Collections.Generic.HashSet<IntPtr>();readonly System.Collections.Generic.Dictionary<IntPtr,Row> savedHidden=new System.Collections.Generic.Dictionary<IntPtr,Row>();
 readonly string themePath=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Pious","MiniBotSettings","theme.txt");
 readonly ShakeGesture shake=new ShakeGesture();double lastPanicSound=-100;bool collapsed=true,transitioning,dragging,testing,flybyTesting;int tripCounter;Point dragOrigin,windowOrigin;Rect dock;EventHandler motionHandler;
 readonly bool externalRobot;
 public Manager(bool externalRobot=false){this.externalRobot=externalRobot;
  Title="Pious Mini-Bot";PreviewKeyDown+=delegate(object sender, System.Windows.Input.KeyEventArgs e){if(e.Key==Key.Escape&&!collapsed){Collapse(true);e.Handled=true;}};try{using(var appIcon=D.Icon.ExtractAssociatedIcon(System.Reflection.Assembly.GetEntryAssembly().Location)){if(appIcon!=null)Icon=System.Windows.Interop.Imaging.CreateBitmapSourceFromHIcon(appIcon.Handle,Int32Rect.Empty,BitmapSizeOptions.FromWidthAndHeight(64,64));}}catch{}WindowStyle=WindowStyle.None;AllowsTransparency=true;Background=Brushes.Transparent;ResizeMode=ResizeMode.NoResize;ShowInTaskbar=false;Topmost=true;WindowStartupLocation=WindowStartupLocation.Manual;
  Width=Bubble;Height=Bubble;Content=root;root.Children.Add(sceneLayer);sceneLayer.Children.Add(beam);sceneLayer.Children.Add(card);sceneLayer.Children.Add(eyeRays);root.Children.Add(heartRing);root.Children.Add(mascot);root.PreviewMouseLeftButtonDown+=SpaceDown;root.PreviewMouseMove+=SpaceMove;root.PreviewMouseLeftButtonUp+=SpaceUp;root.LostMouseCapture+=delegate{if(spaceDragging&&!root.IsMouseCaptured)EndSpaceDrag();};hoverDelay.Tick+=delegate{hoverDelay.Stop();if(hoverTile!=null&&hoverTile.IsMouseOver&&!collapsed&&!transitioning&&!spaceDragging&&sound.IsChecked==true)SpeakHover(hoverName);};sound.Unchecked+=delegate{CancelHover();};heartRing.RenderTransform=heartRingScale;heartRing.RenderTransformOrigin=new Point(.5,.5);
  greetingPanel.Child=greetingText;mascot.Children.Add(greetingPanel);greetingTimer.Tick+=delegate{greetingTicks++;greetingText.Text=Greeting.Substring(0,Math.Min(Greeting.Length,greetingTicks));mascot.Speaking=greetingTicks<Greeting.Length+3&&greetingTicks%4<2;if(greetingTicks>=36){greetingTimer.Stop();mascot.Speaking=false;Animate(greetingPanel,OpacityProperty,1,0,300,()=>greetingPanel.Visibility=Visibility.Collapsed);}};mascot.HorizontalAlignment=HorizontalAlignment.Left;mascot.VerticalAlignment=VerticalAlignment.Top;mascot.Cursor=Cursors.Hand;mascot.ToolTip="Click: open/close • Double-click: toggle Always on Top";mascot.MouseLeftButtonDown+=MouseDownBubble;mascot.MouseMove+=MouseMoveBubble;mascot.MouseLeftButtonUp+=MouseUpBubble;mascot.LostMouseCapture+=delegate{mascot.EndPanic();};
  var menu=new ContextMenu();menu.Items.Add(new MenuItem{Header="Exit",Command=new ActionCommand(()=>Close())});mascot.ContextMenu=menu;
  card.CornerRadius=new CornerRadius(26);card.Margin=new Thickness(14);card.Padding=new Thickness(27);card.BorderThickness=new Thickness(1.2);card.Opacity=0;card.Visibility=Visibility.Collapsed;var panel2d=new TransformGroup();panel2d.Children.Add(panelScale);panel2d.Children.Add(panelMotion);panel2d.Children.Add(cockpitRoll);panel2d.Children.Add(cockpitShift);card.RenderTransform=panel2d;card.RenderTransformOrigin=new Point(.5,.5);mascot.RenderTransform=topPulseScale;mascot.RenderTransformOrigin=new Point(.5,.5);
  card.Effect=null;ConfigureFlightInstruments();
  var layout=new Grid();card.Child=layout;layout.RowDefinitions.Add(new RowDefinition{Height=new GridLength(66)});layout.RowDefinitions.Add(new RowDefinition{Height=new GridLength(1,GridUnitType.Star)});layout.RowDefinitions.Add(new RowDefinition{Height=new GridLength(35)});
  var header=new DockPanel();Grid.SetRow(header,0);layout.Children.Add(header);
  var chrome=new StackPanel{Orientation=Orientation.Horizontal};DockPanel.SetDock(chrome,Dock.Right);header.Children.Add(chrome);
  var shrink=Make("−",false);shrink.Width=47;shrink.Padding=new Thickness(0);shrink.FontSize=24;shrink.FontFamily=new FontFamily("Segoe UI Symbol");shrink.Click+=delegate{Collapse(true);};var close=Make("×",false);close.Tag="danger";close.Width=47;close.Padding=new Thickness(0);close.FontSize=24;close.FontFamily=new FontFamily("Segoe UI Symbol");close.Click+=delegate{Close();};
  var labels=new StackPanel();appTitle.Text="PIOUS MINI-BOT";appTitle.FontSize=27;appTitle.FontWeight=FontWeights.SemiBold;labels.Children.Add(appTitle);labels.Children.Add(new TextBlock{Text="ORBITAL CONTROL  /  d.p.1",FontSize=11,Opacity=.65,Margin=new Thickness(2,3,0,0)});header.Children.Add(labels);
  Grid.SetRow(tabs,1);tabs.Template=CreateTabsTemplate();tabs.ItemContainerStyle=CreateTabStyle();layout.Children.Add(tabs);
  var windows=new TabItem{Header="01  /  WINDOWS"};var settings=new TabItem{Header="02  /  SETTINGS"};tabs.Items.Add(windows);tabs.Items.Add(settings);
  var pane=new Grid{Margin=new Thickness(14)};windows.Content=pane;pane.RowDefinitions.Add(new RowDefinition{Height=new GridLength(58)});pane.RowDefinitions.Add(new RowDefinition{Height=new GridLength(1,GridUnitType.Star)});pane.RowDefinitions.Add(new RowDefinition{Height=new GridLength(20)});pane.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(150)});pane.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});pane.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(248)});
  var searchbar=new DockPanel{Margin=new Thickness(0,0,0,12)};Grid.SetColumnSpan(searchbar,2);Grid.SetColumn(searchbar,1);pane.Children.Add(searchbar);var reload=Make("Refresh",false);reload.Click+=delegate{RefreshRows();};DockPanel.SetDock(reload,Dock.Right);searchbar.Children.Add(reload);query.Padding=new Thickness(8,5,8,5);query.FontSize=14;query.ToolTip="Search by window title or application";query.TextChanged+=delegate{RefreshRows();};searchbar.Children.Add(query);
  grid.IsReadOnly=true;grid.AutoGenerateColumns=false;grid.CanUserAddRows=false;grid.SelectionMode=DataGridSelectionMode.Single;grid.SelectionUnit=DataGridSelectionUnit.FullRow;grid.RowHeight=49;grid.CellStyle=CreateCellStyle();grid.HeadersVisibility=DataGridHeadersVisibility.Column;grid.GridLinesVisibility=DataGridGridLinesVisibility.None;grid.SelectionChanged+=delegate{UpdateActions();};
  var imageFactory=new FrameworkElementFactory(typeof(Image));imageFactory.SetValue(Image.WidthProperty,32.0);imageFactory.SetValue(Image.HeightProperty,32.0);imageFactory.SetBinding(Image.SourceProperty,new System.Windows.Data.Binding("Icon"));var glow=new System.Windows.Media.Effects.DropShadowEffect{Color=System.Windows.Media.Colors.Red,BlurRadius=14,ShadowDepth=0,Opacity=0.9};var template=new DataTemplate{VisualTree=imageFactory};var dtrig=new System.Windows.DataTrigger{Binding=new System.Windows.Data.Binding("IsHidden"),Value=true};dtrig.Setters.Add(new Setter(UIElement.EffectProperty,glow));template.Triggers.Add(dtrig);grid.Columns.Add(new DataGridTemplateColumn{Header="",CellTemplate=template,Width=new DataGridLength(48)});
  grid.Columns.Add(new DataGridTextColumn{Header="Window",Binding=new System.Windows.Data.Binding("Title"),Width=new DataGridLength(1,DataGridLengthUnitType.Star)});
  grid.Columns.Add(new DataGridTextColumn{Header="Application",Binding=new System.Windows.Data.Binding("App"),Width=new DataGridLength(125)});
  grid.Columns.Add(new DataGridTextColumn{Header="Pinned",Binding=new System.Windows.Data.Binding("Pin"),Width=new DataGridLength(80)});
  grid.Columns.Add(new DataGridTextColumn{Header="State",Binding=new System.Windows.Data.Binding("State"),Width=new DataGridLength(105)});Grid.SetRow(grid,1);Grid.SetRowSpan(grid,2);Grid.SetColumn(grid,1);grid.Margin=new Thickness(0,0,15,0);pane.Children.Add(grid);
  var actionCard=new Border{CornerRadius=new CornerRadius(20),Padding=new Thickness(14),BorderThickness=new Thickness(1),BorderBrush=BrushOf("#30466D"),Background=BrushOf("#101D30"),VerticalAlignment=VerticalAlignment.Stretch};Grid.SetRow(actionCard,1);Grid.SetRowSpan(actionCard,2);Grid.SetColumn(actionCard,2);pane.Children.Add(actionCard);
  var catScroll=new ScrollViewer{VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,Margin=new Thickness(0,0,10,0)};categoryBar=new StackPanel{Orientation=Orientation.Vertical};catScroll.Content=categoryBar;Grid.SetRow(catScroll,1);Grid.SetRowSpan(catScroll,2);Grid.SetColumn(catScroll,0);pane.Children.Add(catScroll); var actions=new StackPanel{Orientation=Orientation.Vertical};actionCard.Child=actions;
  actions.Children.Add(new TextBlock{Text="COMMAND LINK",FontSize=11,FontWeight=FontWeights.SemiBold,Foreground=BrushOf("#78DFFF"),Margin=new Thickness(2,4,0,9)});
  commandSelection.Text="Select a window";commandSelection.FontSize=16;commandSelection.FontWeight=FontWeights.SemiBold;commandSelection.Foreground=BrushOf("#E7ECFF");commandSelection.TextWrapping=TextWrapping.Wrap;commandSelection.Margin=new Thickness(2,0,0,18);actions.Children.Add(commandSelection);
  top=Make("Bring to front",true);pin=Make("Always on top",false);min=Make("Minimize",false);restore=Make("Restore",false);
  foreach(var b in new[]{top,pin,min,restore}){b.Width=215;b.Height=47;b.Margin=new Thickness(0,0,0,11);}
  top.Click+=delegate{PlayUi("front");Act(r=>{bool ok=Native.Top(r.Handle);Native.SetForegroundWindow(r.Handle);return ok;});};pin.Click+=delegate{ToggleSelectedPin();};min.Click+=delegate{PlayUi("min");Act(r=>Native.ShowWindowAsync(r.Handle,6));};restore.Click+=delegate{PlayUi("restore");Act(r=>Native.ShowWindowAsync(r.Handle,9));};
  var sp=new StackPanel{Margin=new Thickness(20)};settings.Content=sp;themeText.Text="Display theme";themeText.FontSize=22;themeText.FontWeight=FontWeights.SemiBold;sp.Children.Add(themeText);
  theme.Items.Add("Galaxy");theme.Items.Add("System");theme.Items.Add("Light");theme.Items.Add("Dark");theme.Width=200;theme.HorizontalAlignment=HorizontalAlignment.Left;theme.Margin=new Thickness(0,14,0,10);theme.SelectedIndex=0;sp.Children.Add(theme);sound.Margin=new Thickness(0,8,0,10);sp.Children.Add(sound);topMode.Margin=new Thickness(0,6,0,12);sp.Children.Add(topMode);topMode.Checked+=delegate{if(!alwaysOnTop)SetOwnTop(true,false);};topMode.Unchecked+=delegate{if(alwaysOnTop)SetOwnTop(false,false);};var exit=Make("EXIT MINI-BOT",false);exit.Tag="danger";exit.HorizontalAlignment=HorizontalAlignment.Left;exit.Click+=delegate{Close();};sp.Children.Add(exit);sp.Children.Add(new TextBlock{Text="3D articulated robot. Idle activity changes every ten seconds. Travel motions use distinct slow routes. Robot returns to the top-right.",TextWrapping=TextWrapping.Wrap,Opacity=.72});sp.Children.Add(new TextBlock{Text="Publisher: Pious  •  Country: India  •  Version: d.p.1",Margin=new Thickness(0,28,0,0),Opacity=.72});
  Grid.SetRow(status,2);status.VerticalAlignment=VerticalAlignment.Center;status.FontSize=12;layout.Children.Add(status);
  BuildCockpit(layout,header,chrome,actions,sp,settings,searchbar,reload);
  try{if(File.Exists(themePath)){var v=File.ReadAllText(themePath).Trim();if(theme.Items.Contains(v))theme.SelectedItem=v;}}catch{}
  ApplyTheme();theme.SelectionChanged+=delegate{ApplyTheme();if(testing)return;try{Directory.CreateDirectory(System.IO.Path.GetDirectoryName(themePath));File.WriteAllText(themePath,(theme.SelectedItem as string ?? "Galaxy"));}catch{}};
  topFeedbackTimer.Tick+=delegate{FinishTopOff();};tap.Tick+=delegate{tap.Stop();if(collapsed)Expand(true);else Collapse(true);};snap.Tick+=delegate{snap.Stop();Snap(true);};autocollapse.Tick+=delegate{autocollapse.Stop();Collapse(true);};refresh.Tick+=delegate{if(!collapsed&&!transitioning)RefreshRows();};
  Loaded+=delegate{var self=new System.Windows.Interop.WindowInteropHelper(this).Handle;if(self!=IntPtr.Zero){int ex=Native.GetWindowLong(self,-20);Native.SetWindowLong(self,-20,(ex|0x80)&~0x40000);Native.SetWindowPos(self,IntPtr.Zero,0,0,0,0,0x37);Native.SetWindowDisplayAffinity(self,0x11);}dock=Nearest(new Rect(SystemParameters.WorkArea.Right-Bubble, SystemParameters.WorkArea.Bottom-Bubble,Bubble,Bubble));Put(dock);CompositionTarget.Rendering+=RenderMascot;refresh.Start();if(externalRobot){Expand(false);mascot.Visibility=Visibility.Collapsed;mascot.Opacity=0;autocollapse.Stop();}};
  StateChanged+=delegate{if(WindowState==WindowState.Minimized){WindowState=WindowState.Normal;Collapse(true);}};
  Closed+=delegate{try{CancelHover();EndSpaceDrag();StopGreeting();if(greetingVoice!=null)greetingVoice.Dispose();if(greetingPlayer!=null)greetingPlayer.Dispose();}catch{}};
  UpdateActions();
 }
 void BuildCockpit(Grid layout,DockPanel header,StackPanel chrome,StackPanel actions,StackPanel sp,TabItem settings,DockPanel searchbar,Button reload){
  commandButtons=actions;settingsBody=sp;settings.Content=null;if(actions.Parent is Border)((Border)actions.Parent).Child=null;actions.Children.Remove(commandSelection);if(actions.Children.Count>0&&actions.Children[0] is TextBlock)actions.Children.RemoveAt(0);actions.Children.Clear();var commandGrid=new System.Windows.Controls.Primitives.UniformGrid{Columns=2};hideToggle=Make("Hide / OFF",false);hideToggle.Click+=delegate{var r=Selected();if(r==null)return;bool wasHidden=hiddenHandles.Contains(r.Handle);if(!wasHidden){Native.HideApp(r.Handle,r.Pid,r.App);hiddenHandles.Add(r.Handle);r.IsHidden=true;savedHidden[r.Handle]=r;}else{Native.UnhideApp(r.Handle,r.Pid,r.App);hiddenHandles.Remove(r.Handle);r.IsHidden=false;savedHidden.Remove(r.Handle);}var verify=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(260)};verify.Tick+=delegate{verify.Stop();RefreshRows();UpdateActions();PlayUi(wasHidden?"hide-off":"hide-on");};verify.Start();};foreach(var b in new[]{top,pin,min,restore,hideToggle}){b.Width=220;b.Margin=new Thickness(5);commandGrid.Children.Add(b);}actions.Children.Add(commandGrid);layout.Children.Clear();layout.RowDefinitions.Clear();layout.RowDefinitions.Add(new RowDefinition{Height=new GridLength(64)});layout.RowDefinitions.Add(new RowDefinition{Height=new GridLength(1,GridUnitType.Star)});layout.RowDefinitions.Add(new RowDefinition{Height=new GridLength(145)});layout.RowDefinitions.Add(new RowDefinition{Height=new GridLength(24)});
  card.Padding=new Thickness(12);card.BorderThickness=new Thickness(0);card.CornerRadius=new CornerRadius(0);card.Background=Brushes.Transparent;
  appTitle.Text="P I O U S   /   O R B I T A L";appTitle.FontFamily=new FontFamily("Segoe UI");appTitle.FontSize=24;flightHeader=header;header.RenderTransform=headerMotion;header.Visibility=Visibility.Collapsed;
  infoCard.Width=560;infoCard.MaxWidth=560;infoCard.VerticalAlignment=VerticalAlignment.Center;infoCard.HorizontalAlignment=HorizontalAlignment.Center;infoCard.Padding=new Thickness(24);infoCard.Background=BrushOf("#EB14181B");infoCard.BorderBrush=BrushOf("#88B8B0");infoCard.BorderThickness=new Thickness(1);infoCard.CornerRadius=new CornerRadius(22);var infoTransforms=new TransformGroup();infoTransforms.Children.Add(infoScale);infoTransforms.Children.Add(infoMotion);infoCard.RenderTransform=infoTransforms;infoCard.RenderTransformOrigin=new Point(.5,.5);infoCard.Opacity=0;infoCard.Visibility=Visibility.Collapsed;infoCard.Child=infoBody;Grid.SetRow(infoCard,1);layout.Children.Add(infoCard);
  infoHeading.FontFamily=new FontFamily("Segoe UI");infoHeading.FontSize=25;infoHeading.Foreground=BrushOf("#C4F0FF");infoHeading.Margin=new Thickness(0,0,0,12);infoIcon.Width=52;infoIcon.Height=52;infoIcon.HorizontalAlignment=HorizontalAlignment.Left;
  var dock=new Border{Background=Brushes.Transparent,BorderBrush=Brushes.Transparent,BorderThickness=new Thickness(0),CornerRadius=new CornerRadius(0),Padding=new Thickness(12,8,12,8),Margin=new Thickness(0,0,0,-1),VerticalAlignment=VerticalAlignment.Bottom,HorizontalAlignment=HorizontalAlignment.Center};flightDock=dock;dock.Visibility=Visibility.Collapsed;dock.RenderTransform=dockMotion;Grid.SetRow(dock,2);layout.Children.Add(dock);
  var dockLayout=new DockPanel();dock.Child=dockLayout;var controls=new StackPanel{Orientation=Orientation.Horizontal};DockPanel.SetDock(controls,Dock.Right);dockLayout.Children.Add(controls);
  
  var scroll=new ScrollViewer{HorizontalScrollBarVisibility=ScrollBarVisibility.Auto,VerticalScrollBarVisibility=ScrollBarVisibility.Disabled,Content=appDock};dockLayout.Children.Add(scroll);Grid.SetRow(status,3);status.Margin=new Thickness(24,0,0,0);status.Visibility=Visibility.Collapsed;layout.Children.Add(status);
  root.SetValue(System.Windows.Documents.TextElement.FontFamilyProperty,new FontFamily("Segoe UI"));
 }
 static ControlTemplate instrumentTemplate;
 static ControlTemplate InstrumentTemplate(){if(instrumentTemplate==null)instrumentTemplate=(ControlTemplate)System.Windows.Markup.XamlReader.Parse(@"<ControlTemplate xmlns=""http://schemas.microsoft.com/winfx/2006/xaml/presentation"" TargetType=""{x:Type Button}"" xmlns:x=""http://schemas.microsoft.com/winfx/2006/xaml""><ContentPresenter HorizontalAlignment=""Center"" VerticalAlignment=""Center""/></ControlTemplate>");return instrumentTemplate;}
 Button DockTile(string label,string glyph,ImageSource image,Action click,bool hidden=false){var tile=new Button{Width=78,Height=81,Margin=new Thickness(2,1,2,1),Padding=new Thickness(0),Background=Brushes.Transparent,BorderThickness=new Thickness(0),Foreground=BrushOf("#EDE9F2"),Cursor=Cursors.Hand,Template=InstrumentTemplate()};var panel=new StackPanel{VerticalAlignment=VerticalAlignment.Center};var socket=new Grid{Width=65,Height=51};
 var inset=new Border{Background=new LinearGradientBrush(Color.FromRgb(21,24,28),Color.FromRgb(5,7,9),90),BorderBrush=BrushOf("#41464C"),BorderThickness=new Thickness(.8),CornerRadius=new CornerRadius(3),Margin=new Thickness(1,1,1,1)};socket.Children.Add(inset);
 var glow=new Border{Margin=new Thickness(3),Background=new RadialGradientBrush(Color.FromArgb(50,210,177,245),Colors.Transparent),BorderBrush=BrushOf("#C9B2DF"),BorderThickness=new Thickness(.8),CornerRadius=new CornerRadius(3),Opacity=.22,IsHitTestVisible=false};socket.Children.Add(glow);
 if(image!=null)socket.Children.Add(new Image{Source=image,Width=30,Height=30});else socket.Children.Add(new TextBlock{Text=glyph,FontFamily=new FontFamily("Segoe UI Symbol"),FontSize=25,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,Foreground=BrushOf("#DED5F5")});
 var led=new Border{Height=2,Width=26,Background=BrushOf("#D6AEE9"),HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Bottom,Margin=new Thickness(0,0,0,3),Opacity=.38};socket.Children.Add(led);if(hidden){glow.Background=new RadialGradientBrush(Color.FromArgb(110,255,40,40),Colors.Transparent);glow.BorderBrush=BrushOf("#FF4A4A");glow.Opacity=1;led.Background=BrushOf("#FF3A3A");led.Opacity=1;}
 panel.Children.Add(socket);panel.Children.Add(new TextBlock{Text=label,FontSize=10,MaxWidth=76,TextTrimming=TextTrimming.CharacterEllipsis,HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(0,4,0,0)});tile.Content=panel;tile.ToolTip=label;
 tile.MouseEnter+=delegate{Animate(glow,OpacityProperty,glow.Opacity,1,100,null);Animate(led,OpacityProperty,led.Opacity,1,100,null);};tile.MouseLeave+=delegate{Animate(glow,OpacityProperty,glow.Opacity,.22,110,null);Animate(led,OpacityProperty,led.Opacity,.38,110,null);};tile.Click+=delegate{Animate(led,OpacityProperty,.15,1,150,null);click();};return tile;}
 void BuildDock(IEnumerable<Row> rows){CancelHover();appDock.Children.Clear();} void ShowAppsPopup(IEnumerable<Row> rows){var pop=new Window{Title="Apps",Width=360,Height=420,WindowStyle=WindowStyle.None,AllowsTransparency=true,Background=Brushes.Transparent,Topmost=true,ShowInTaskbar=false,WindowStartupLocation=WindowStartupLocation.CenterScreen,Owner=this};var outer=new Border{CornerRadius=new CornerRadius(18),Background=BrushOf("#EE0B1424"),BorderBrush=BrushOf("#446C9A"),BorderThickness=new Thickness(1),Padding=new Thickness(14)};pop.Content=outer;var sp=new StackPanel();outer.Child=sp;sp.Children.Add(new TextBlock{Text="APPLICATIONS",Foreground=BrushOf("#8BDDF5"),FontSize=14,FontWeight=FontWeights.SemiBold,Margin=new Thickness(4,2,4,10)});var sc=new ScrollViewer{VerticalScrollBarVisibility=ScrollBarVisibility.Auto,MaxHeight=330};sp.Children.Add(sc);var list=new StackPanel();sc.Content=list;foreach(var r0 in rows){var r=r0;var rowBtn=new Button{Margin=new Thickness(0,0,0,8),Padding=new Thickness(10,8,10,8),Background=r.IsHidden?BrushOf("#3D1418"):BrushOf("#152238"),BorderBrush=r.IsHidden?BrushOf("#FF4A4A"):BrushOf("#31527A"),BorderThickness=new Thickness(1),Foreground=Brushes.White,Cursor=Cursors.Hand,HorizontalContentAlignment=HorizontalAlignment.Stretch};var rowPanel=new StackPanel{Orientation=Orientation.Horizontal};rowPanel.Children.Add(new Image{Source=r.Icon,Width=28,Height=28,Margin=new Thickness(0,0,10,0)});var txt=new StackPanel{VerticalAlignment=VerticalAlignment.Center};txt.Children.Add(new TextBlock{Text=r.Title,FontSize=13,MaxWidth=230,TextTrimming=TextTrimming.CharacterEllipsis});txt.Children.Add(new TextBlock{Text=r.IsHidden?"HIDDEN":"VISIBLE",FontSize=10,Foreground=r.IsHidden?BrushOf("#FF6B6B"):BrushOf("#7DD8F0")});rowPanel.Children.Add(txt);rowBtn.Content=rowPanel;if(r.IsHidden){rowBtn.Effect=new System.Windows.Media.Effects.DropShadowEffect{Color=Colors.Red,BlurRadius=14,ShadowDepth=0,Opacity=.85};}rowBtn.Click+=delegate{pop.Close();SelectDock(r);};list.Children.Add(rowBtn);}var closeBtn=new Button{Content="Close",Margin=new Thickness(0,10,0,0),Padding=new Thickness(16,8,16,8),Background=BrushOf("#1D2C44"),Foreground=Brushes.White,Cursor=Cursors.Hand};closeBtn.Click+=delegate{pop.Close();};sp.Children.Add(closeBtn);pop.ShowDialog();}
 static string SpeakName(string name){if(String.IsNullOrWhiteSpace(name))return "Application";if(name.Equals("ChatGPT",StringComparison.OrdinalIgnoreCase))return "Chat G P T";if(name.IndexOf("CmdPal",StringComparison.OrdinalIgnoreCase)>=0)return "Microsoft Command Palette";if(name.Equals("SystemSettings",StringComparison.OrdinalIgnoreCase))return "Windows Settings";if(name.Equals("ApplicationFrameHost",StringComparison.OrdinalIgnoreCase))return "Windows Application";if(name.Equals("TextInputHost",StringComparison.OrdinalIgnoreCase))return "Windows Input Experience";return name.Replace('_',' ').Replace('.',' ');}
 void CancelHover(){hoverDelay.Stop();hoverTile=null;hoverName=null;if(hoverSpeechUntil>0&&!greetingTimer.IsEnabled)mascot.Speaking=false;hoverSpeechUntil=0;if(hoverPlayer!=null)try{hoverPlayer.Stop();}catch{}if(greetingVoice!=null)try{greetingVoice.SpeakAsyncCancelAll();}catch{}}
 static string HoverKey(string name){string key=new string((name??"").ToLowerInvariant().Where(Char.IsLetterOrDigit).ToArray());switch(key){
 case "chatgpt":return "chatgpt";case "microsoftcmdpal":case "microsoftcommandpalette":case "commandpalette":return "commandpalette";
 case "piousminibot":return "piousminibot";case "applicationframe":case "applicationframehost":case "windowsapplication":return "windowsapplication";
 case "systemsettings":case "windowssettings":return "windowssettings";case "textinputhost":case "windowsinputexperience":return "windowsinputexperience";
 case "chrome":case "googlechrome":return "googlechrome";case "msedge":case "microsoftedge":return "microsoftedge";case "code":case "vscode":case "visualstudiocode":return "visualstudiocode";
 case "explorer":case "fileexplorer":return "fileexplorer";case "winword":case "word":return "microsoftword";case "excel":return "microsoftexcel";case "powerpnt":case "powerpoint":return "microsoftpowerpoint";case "calculatorapp":return "calculator";case "taskmgr":return "taskmanager";case "windowsterminal":return "windowsterminal";default:return key;}}
 static string HoverFile(string name){return System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Robot3D","Assets","Space","HoverVoices",HoverKey(name)+".wav");}
 void SpeakHover(string name){if(String.IsNullOrWhiteSpace(name)||testing||sound.IsChecked!=true)return;try{string clip=HoverFile(name);if(!File.Exists(clip))return;if(greetingPlayer!=null)greetingPlayer.Stop();greetingTimer.Stop();greetingPanel.Visibility=Visibility.Collapsed;if(hoverPlayer!=null){hoverPlayer.Stop();hoverPlayer.Dispose();}hoverPlayer=new System.Media.SoundPlayer(clip);hoverPlayer.Load();long size=new FileInfo(clip).Length;hoverSpeechUntil=beamClock.Elapsed.TotalSeconds+Math.Max(.2,(size-44)/44100.0);hoverPlayer.Play();}catch{hoverSpeechUntil=0;}}
 bool SpaceHit(Point p,DependencyObject source){if(collapsed||transitioning||p.X<ActualWidth*.08||p.X>ActualWidth*.92||p.Y<ActualHeight*.12||p.Y>ActualHeight*.76)return false;for(DependencyObject d=source;d!=null&&d!=root;){if(d==mascot||d==infoCard||d==flightDock||d is Button||d is System.Windows.Controls.Primitives.ScrollBar||d is System.Windows.Controls.Primitives.Thumb)return false;try{d=VisualTreeHelper.GetParent(d);}catch{break;}}return true;}
 void SpaceDown(object sender,MouseButtonEventArgs e){Point p=e.GetPosition(root);if(!SpaceHit(p,e.OriginalSource as DependencyObject))return;CancelHover();spaceDragging=true;spaceOrigin=p;manualStart=manualHeading;manualPitchStart=manualPitch;root.CaptureMouse();e.Handled=true;}
 static double Steering(double start,double dx,double w){return Math.Max(-.28,Math.Min(.28,start+dx/Math.Max(1,w)*.85));}
 void SpaceMove(object sender,MouseEventArgs e){if(!spaceDragging)return;Point p=e.GetPosition(root);manualTarget=Steering(manualStart,p.X-spaceOrigin.X,ActualWidth);manualPitchTarget=Steering(manualPitchStart,p.Y-spaceOrigin.Y,ActualHeight);e.Handled=true;}
 void SpaceUp(object sender,MouseButtonEventArgs e){if(!spaceDragging)return;EndSpaceDrag();e.Handled=true;}
 void EndSpaceDrag(){spaceDragging=false;manualTarget=manualPitchTarget=0;if(root.IsMouseCaptured)root.ReleaseMouseCapture();}
 static bool TestSteering(){return Steering(0,-180,1000)<-.1&&Steering(0,180,1000)>.1&&Steering(0,-5000,1000)==-.28&&Steering(0,5000,1000)==.28&&Steering(0,-120,800)<-.1&&Steering(0,120,800)>.1&&SpeakName("ChatGPT")=="Chat G P T"&&File.Exists(HoverFile("Chat G P T"))&&File.Exists(HoverFile("Microsoft Command Palette"))&&File.Exists(HoverFile("SystemSettings"))&&File.Exists(HoverFile("Chrome"))&&Directory.GetFiles(System.IO.Path.GetDirectoryName(HoverFile("ChatGPT")),"*.wav").Length>=29;}
 Point EyeOrigin(){var eyes=mascot.ProjectionEyes();if(eyes.Length!=2)return mascot.TranslatePoint(new Point(100,69),root);return mascot.TranslatePoint(new Point((eyes[0].X+eyes[1].X)*.5,(eyes[0].Y+eyes[1].Y)*.5),root);}
 Point InfoCenter(){return infoCard.TranslatePoint(new Point(infoCard.ActualWidth*.5,infoCard.ActualHeight*.5),root);}
 Vector PanelOrigin(){Point origin=showingSettings?new Point(Width*.5,Height*.83):EyeOrigin();Point actual=InfoCenter();return origin-(actual-new Vector(infoMotion.X,infoMotion.Y));}
 void HideInfo(){if(!infoOpen||panelClosing)return;PlayUi("dock-close");panelClosing=true;infoOpen=false;int v=++infoVersion;Vector offset=PanelOrigin();
  infoMotion.X=0;infoMotion.Y=0;infoScale.ScaleX=infoScale.ScaleY=1;
  Animate(infoCard,OpacityProperty,infoCard.Opacity,0,440,()=>{if(v!=infoVersion)return;panelClosing=false;infoCard.Visibility=Visibility.Collapsed;infoBody.Children.Clear();HideEyeProjection(false);var next=queuedRow;bool settings=queuedSettings;queuedRow=null;queuedSettings=false;if(!collapsed&&!transitioning){if(next!=null)OpenRow(next);else if(settings)OpenSettings();}});}
 void PopInfo(){++infoVersion;infoOpen=true;panelClosing=false;infoCard.Visibility=Visibility.Visible;infoMotion.X=infoMotion.Y=0;infoScale.ScaleX=infoScale.ScaleY=1;infoCard.Opacity=0;UpdateLayout();Vector offset=showingSettings?new Vector(Width*.38,0):PanelOrigin();infoMotion.X=0;infoMotion.Y=0;infoScale.ScaleX=infoScale.ScaleY=1;Animate(infoCard,OpacityProperty,0,1,480,null,90);if(!showingSettings)ShowEyeProjection();}
 void SelectDock(Row row){if(row==null)return;row=grid.Items.Cast<Row>().FirstOrDefault(x=>x.Handle==row.Handle&&x.Pid==row.Pid)??row;if(panelClosing){queuedRow=row;queuedSettings=false;return;}if(infoOpen){if(!showingSettings&&Selected()!=null&&Selected().Handle==row.Handle){queuedRow=null;queuedSettings=false;HideInfo();return;}queuedRow=row;queuedSettings=false;HideInfo();return;}OpenRow(row);}
 void OpenAppsList(bool servicesOnly=false){bool isHiddenTab=explorerApp=="HiddenPinned";infoCard.Width=Math.Min(1050,Math.Max(820,Width-100));infoCard.MaxWidth=1050;infoCard.MaxHeight=Math.Max(520,Height-120);infoCard.HorizontalAlignment=HorizontalAlignment.Center;infoCard.VerticalAlignment=VerticalAlignment.Center;infoCard.Margin=new Thickness(0);infoCard.Background=new SolidColorBrush(Color.FromArgb(195,13,22,38));infoCard.ClipToBounds=true;infoCard.BorderBrush=isHiddenTab?BrushOf("#CCFF3A3A"):BrushOf("#88B8B0");infoCard.BorderThickness=new Thickness(isHiddenTab?2:1);infoBody.Children.Clear();infoBody.ClipToBounds=true;infoHeading.Text=explorerApp=="HiddenPinned"?"HIDDEN (A-Z)":"APPS (A-Z)";infoBody.Children.Add(infoHeading);var tabBox=new Border{Background=BrushOf("#101D30"),BorderBrush=BrushOf("#375C87"),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(8),Padding=new Thickness(3),HorizontalAlignment=HorizontalAlignment.Stretch,Margin=new Thickness(0,0,0,10)};var tabStack=new StackPanel{Orientation=Orientation.Horizontal};var hiddenTab=new Button{Content="◉ Hidden ("+savedHidden.Count+")",Height=30,Padding=new Thickness(10,2,10,2),FontSize=12,Foreground=Brushes.White,Background=BrushOf(explorerApp=="HiddenPinned"?"#5A2330":"Transparent"),BorderBrush=BrushOf("#FF4A4A"),BorderThickness=new Thickness(explorerApp=="HiddenPinned"?1:0),Tag="normal",Template=CreateButtonTemplate()};hiddenTab.Click+=delegate{explorerApp="HiddenPinned";OpenAppsList(false);};tabStack.Children.Add(hiddenTab);var appsTab=new Button{Content="▦ Apps ("+allRows.Count(r=>!r.IsHidden&&!hiddenHandles.Contains(r.Handle))+")",Height=30,Padding=new Thickness(10,2,10,2),FontSize=12,Foreground=Brushes.White,Background=BrushOf(explorerApp=="Apps"||String.IsNullOrEmpty(explorerApp)?"#284E78":"Transparent"),BorderThickness=new Thickness(0),Tag="normal",Template=CreateButtonTemplate()};appsTab.Click+=delegate{explorerApp="Apps";OpenAppsList(false);};tabStack.Children.Add(appsTab);var settingsTab=new Button{Content="⚙ Settings",Height=30,Padding=new Thickness(10,2,10,2),FontSize=12,Foreground=Brushes.White,Background=BrushOf(explorerApp=="Settings"?"#284E78":"Transparent"),BorderThickness=new Thickness(0),Tag="normal",Template=CreateButtonTemplate()};settingsTab.Click+=delegate{explorerApp="Settings";OpenSettings();};tabStack.Children.Add(settingsTab);var tabDock=new DockPanel{LastChildFill=false};DockPanel.SetDock(tabStack,Dock.Left);tabDock.Children.Add(tabStack);var refreshBtn=new Button{Content="↻ Refresh",Height=30,Padding=new Thickness(10,2,10,2),FontSize=12,Foreground=Brushes.White,Background=BrushOf("#1D3A5C"),BorderThickness=new Thickness(0),Tag="normal",Template=CreateButtonTemplate()};DockPanel.SetDock(refreshBtn,Dock.Right);refreshBtn.Click+=delegate{RefreshRows();var rt=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(320)};rt.Tick+=delegate{rt.Stop();if(explorerApp=="Settings")OpenSettings();else OpenAppsList(false);};rt.Start();};tabDock.Children.Add(refreshBtn);var searchBox=new TextBox{Width=180,Height=28,Margin=new Thickness(0,0,8,0),Padding=new Thickness(6,2,6,2),FontSize=12,Background=BrushOf("#0E1C30"),Foreground=Brushes.White,BorderBrush=BrushOf("#375C87"),BorderThickness=new Thickness(1),VerticalContentAlignment=VerticalAlignment.Center,Text=query.Text};DockPanel.SetDock(searchBox,Dock.Right);searchBox.TextChanged+=delegate{query.Text=searchBox.Text;RefreshRows();};tabDock.Children.Add(searchBox);tabBox.Child=tabDock;infoBody.Children.Add(tabBox);var scroll=new ScrollViewer{VerticalScrollBarVisibility=ScrollBarVisibility.Visible,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,Margin=new Thickness(0,0,0,8),CanContentScroll=false,VerticalAlignment=VerticalAlignment.Stretch};var wrap=new System.Windows.Controls.Primitives.UniformGrid{Columns=5,Width=double.NaN,Height=double.NaN};IEnumerable<Row> rowsQuery=explorerApp=="HiddenPinned"?savedHidden.Values.ToList():allRows;var sorted=rowsQuery.OrderBy(r=>r.Title,StringComparer.CurrentCultureIgnoreCase).ToList();foreach(var rr in sorted){Row item=rr;bool red=item.IsHidden||hiddenHandles.Contains(item.Handle);var rb=new Button{Height=95,Margin=new Thickness(5),Padding=new Thickness(8,5,8,5),HorizontalContentAlignment=HorizontalAlignment.Stretch,Background=red?BrushOf("#5A151D"):BrushOf("#18283D"),BorderBrush=red?BrushOf("#FF4A4A"):BrushOf("#375C87"),BorderThickness=new Thickness(red?2:1),Tag="normal"};rb.Template=CreateButtonTemplate();if(red){rb.Effect=new System.Windows.Media.Effects.DropShadowEffect{Color=Colors.Red,BlurRadius=16,ShadowDepth=0,Opacity=.85};}var sp=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};if(item.Icon!=null)sp.Children.Add(new Image{Source=item.Icon,Width=26,Height=26,Margin=new Thickness(0,0,8,0)});var tx=new StackPanel{VerticalAlignment=VerticalAlignment.Center};tx.Children.Add(new TextBlock{Text=item.Title,FontSize=12,Foreground=red?BrushOf("#FFD6D6"):Brushes.White,TextTrimming=TextTrimming.CharacterEllipsis,MaxWidth=210});tx.Children.Add(new TextBlock{Text=item.App+"  [pid "+item.Pid+"]",FontSize=10,Foreground=red?BrushOf("#FF8A8A"):BrushOf("#90C9DD")});sp.Children.Add(tx);rb.Content=sp;rb.Click+=delegate{var latest=allRows.FirstOrDefault(x=>x.Pid==item.Pid&&x.App==item.App&&x.Title==item.Title)??allRows.FirstOrDefault(x=>x.Pid==item.Pid&&x.App==item.App)??item;explorerRow=latest;grid.SelectedItem=latest;OpenWindowActions(latest);};wrap.Children.Add(rb);}if(sorted.Count==0)wrap.Children.Add(new TextBlock{Text=explorerApp=="HiddenPinned"?"No hidden windows":"No windows",Foreground=Brushes.Gray,Margin=new Thickness(10)});scroll.Content=wrap;scroll.Height=420;infoBody.Children.Add(scroll);PopInfo();} void OpenAppWindows(string cat){infoCard.Background=BrushOf("#EB14181B");infoCard.BorderBrush=BrushOf("#88B8B0");infoBody.Children.Clear();infoHeading.Text=(cat??"WINDOWS").ToUpperInvariant();infoBody.Children.Add(infoHeading);var listScroll=new ScrollViewer{VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,MaxHeight=280,Margin=new Thickness(0,0,0,12)};var list=new StackPanel{Margin=new Thickness(0)};var filtered=allRows.Where(r=>cat=="All"||GetCategory(r)==cat).ToList();foreach(var rr in filtered){Row item=rr;var rb=new Button{Height=42,Margin=new Thickness(0,0,0,6),Padding=new Thickness(8,4,8,4),HorizontalContentAlignment=HorizontalAlignment.Left,Background=BrushOf(item.IsHidden?"#3A1C24":"#18283D"),BorderBrush=BrushOf(item.IsHidden?"#FF4A4A":"#375C87"),BorderThickness=new Thickness(item.IsHidden?1.8:1),Tag="normal"};rb.Template=CreateButtonTemplate();var sp=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};if(item.Icon!=null)sp.Children.Add(new Image{Source=item.Icon,Width=22,Height=22,Margin=new Thickness(0,0,8,0)});sp.Children.Add(new TextBlock{Text=item.Title,FontSize=13,Foreground=Brushes.White,VerticalAlignment=VerticalAlignment.Center,TextTrimming=TextTrimming.CharacterEllipsis});rb.Content=sp;rb.Click+=delegate{var latest=allRows.FirstOrDefault(x=>x.Pid==item.Pid&&x.App==item.App&&x.Title==item.Title)??allRows.FirstOrDefault(x=>x.Pid==item.Pid&&x.App==item.App)??item;explorerRow=latest;grid.SelectedItem=latest;OpenWindowActions(latest);};list.Children.Add(rb);}listScroll.Content=list;infoBody.Children.Add(listScroll);var back=Make("← Back",false);back.Height=36;back.Click+=delegate{OpenAppsList(false);};infoBody.Children.Add(back);PopInfo();} void OpenWindowActions(Row row){infoCard.Background=BrushOf("#EB14181B");infoCard.BorderBrush=BrushOf("#88B8B0");infoBody.Children.Clear();infoHeading.Text=row.Title;infoIcon.Source=row.Icon;infoBody.Children.Add(infoIcon);infoBody.Children.Add(infoHeading);infoStatus.Text=row.App+"   /   "+row.State+"   /   "+(row.Pin=="On"?"Pinned":"Not pinned");infoStatus.Foreground=BrushOf("#90C9DD");infoStatus.Margin=new Thickness(0,0,0,12);infoBody.Children.Add(infoStatus);UpdateActions();if(commandButtons.Parent is Panel)((Panel)commandButtons.Parent).Children.Remove(commandButtons);infoBody.Children.Add(commandButtons);var btnRow=new StackPanel{Orientation=Orientation.Horizontal};var resetBtn=Make("↻ Reset",false);resetBtn.Height=34;resetBtn.Margin=new Thickness(0,10,8,0);resetBtn.Click+=delegate{var rr=Selected();if(rr!=null){Native.UnhideApp(rr.Handle,rr.Pid,rr.App);hiddenHandles.Remove(rr.Handle);Native.ShowWindowAsync(rr.Handle,9);}RefreshRows();var rt=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(260)};rt.Tick+=delegate{rt.Stop();OpenWindowActions(rr);};rt.Start();};btnRow.Children.Add(resetBtn);var back=Make("← Back",false);back.Height=34;back.Margin=new Thickness(0,10,0,0);back.Click+=delegate{explorerApp="Apps";OpenAppsList(false);};btnRow.Children.Add(back);infoBody.Children.Add(btnRow);PopInfo();} void OpenRow(Row row){if(row==null){OpenAppsList(false);return;}explorerApp=GetCategory(row);explorerRow=row;grid.SelectedItem=row;UpdateActions();OpenWindowActions(row);}
 void ShowSettings(){if(panelClosing){queuedRow=null;queuedSettings=true;return;}if(infoOpen){queuedSettings=!showingSettings;queuedRow=null;HideInfo();return;}OpenSettings();}
 void OpenSettings(){PlayUi("settings");showingSettings=true;HideEyeProjection(false);infoBody.Children.Clear();infoBody.ClipToBounds=true;infoCard.Width=Math.Min(1050,Math.Max(820,Width-100));infoCard.MaxWidth=1050;infoCard.MaxHeight=Math.Max(520,Height-120);infoCard.HorizontalAlignment=HorizontalAlignment.Center;infoCard.VerticalAlignment=VerticalAlignment.Center;infoCard.Background=new SolidColorBrush(Color.FromArgb(195,13,22,38));infoCard.BorderBrush=BrushOf("#88B8B0");infoCard.BorderThickness=new Thickness(1);infoCard.CornerRadius=new CornerRadius(22);infoHeading.Text="SETTINGS";infoBody.Children.Add(infoHeading);var tabBox=new Border{Background=BrushOf("#101D30"),BorderBrush=BrushOf("#375C87"),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(8),Padding=new Thickness(3),HorizontalAlignment=HorizontalAlignment.Stretch,Margin=new Thickness(0,0,0,10)};var tabStack=new StackPanel{Orientation=Orientation.Horizontal};var hiddenTab=new Button{Content="◉ Hidden ("+savedHidden.Count+")",Height=30,Padding=new Thickness(10,2,10,2),FontSize=12,Foreground=Brushes.White,Background=Brushes.Transparent,BorderBrush=BrushOf("#FF4A4A"),BorderThickness=new Thickness(1),Tag="normal",Template=CreateButtonTemplate()};hiddenTab.Click+=delegate{explorerApp="HiddenPinned";OpenAppsList(false);};tabStack.Children.Add(hiddenTab);var appsTab=new Button{Content="▦ Apps ("+allRows.Count(r=>!r.IsHidden&&!hiddenHandles.Contains(r.Handle))+")",Height=30,Padding=new Thickness(10,2,10,2),FontSize=12,Foreground=Brushes.White,Background=Brushes.Transparent,BorderThickness=new Thickness(0),Tag="normal",Template=CreateButtonTemplate()};appsTab.Click+=delegate{explorerApp="Apps";OpenAppsList(false);};tabStack.Children.Add(appsTab);var settingsTab=new Button{Content="⚙ Settings",Height=30,Padding=new Thickness(10,2,10,2),FontSize=12,Foreground=Brushes.White,Background=BrushOf("#284E78"),BorderThickness=new Thickness(0),Tag="normal",Template=CreateButtonTemplate()};settingsTab.Click+=delegate{explorerApp="Settings";OpenSettings();};tabStack.Children.Add(settingsTab);var tabDock=new DockPanel{LastChildFill=false};DockPanel.SetDock(tabStack,Dock.Left);tabDock.Children.Add(tabStack);var refreshBtn=new Button{Content="↻ Refresh",Height=30,Padding=new Thickness(10,2,10,2),FontSize=12,Foreground=Brushes.White,Background=BrushOf("#1D3A5C"),BorderThickness=new Thickness(0),Tag="normal",Template=CreateButtonTemplate()};DockPanel.SetDock(refreshBtn,Dock.Right);refreshBtn.Click+=delegate{RefreshRows();var rt=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(320)};rt.Tick+=delegate{rt.Stop();if(explorerApp=="Settings")OpenSettings();else OpenAppsList(false);};rt.Start();};tabDock.Children.Add(refreshBtn);var searchBox=new TextBox{Width=180,Height=28,Margin=new Thickness(0,0,8,0),Padding=new Thickness(6,2,6,2),FontSize=12,Background=BrushOf("#0E1C30"),Foreground=Brushes.White,BorderBrush=BrushOf("#375C87"),BorderThickness=new Thickness(1),VerticalContentAlignment=VerticalAlignment.Center,Text=query.Text};DockPanel.SetDock(searchBox,Dock.Right);searchBox.TextChanged+=delegate{query.Text=searchBox.Text;RefreshRows();};tabDock.Children.Add(searchBox);tabBox.Child=tabDock;infoBody.Children.Add(tabBox);if(settingsBody.Parent is Panel)((Panel)settingsBody.Parent).Children.Remove(settingsBody);settingsBody.Margin=new Thickness(4,6,4,4);infoBody.Children.Add(settingsBody);PopInfo();}
 static Brush BrushOf(string hex){return (Brush)new BrushConverter().ConvertFromString(hex);}
 static ControlTemplate sharedButtonTemplate;
 static ControlTemplate CreateButtonTemplate(){if(sharedButtonTemplate!=null)return sharedButtonTemplate;sharedButtonTemplate=(ControlTemplate)System.Windows.Markup.XamlReader.Parse(@"<ControlTemplate xmlns=""http://schemas.microsoft.com/winfx/2006/xaml/presentation"" xmlns:x=""http://schemas.microsoft.com/winfx/2006/xaml"" TargetType=""{x:Type Button}"">
 <Border x:Name=""Face"" Background=""{TemplateBinding Background}"" BorderBrush=""{TemplateBinding BorderBrush}"" BorderThickness=""1"" CornerRadius=""10"" SnapsToDevicePixels=""True"">
 <Grid><Border x:Name=""Accent"" Width=""3"" HorizontalAlignment=""Left"" Margin=""0,8,0,8"" CornerRadius=""2"" Background=""#68E5EF"" Opacity=""0""/>
 <Border x:Name=""Hover"" Background=""#2871D6E8"" CornerRadius=""9"" Opacity=""0"" IsHitTestVisible=""False""/>
 <ContentPresenter Margin=""{TemplateBinding Padding}"" HorizontalAlignment=""Center"" VerticalAlignment=""Center"" RecognizesAccessKey=""True""/>
 </Grid></Border>
 <ControlTemplate.Triggers>
 <Trigger Property=""IsMouseOver"" Value=""True""><Setter TargetName=""Face"" Property=""BorderBrush"" Value=""#79E8F4""/><Setter TargetName=""Accent"" Property=""Opacity"" Value=""1""/><Trigger.EnterActions><BeginStoryboard><Storyboard><DoubleAnimation Storyboard.TargetName=""Hover"" Storyboard.TargetProperty=""Opacity"" To=""1"" Duration=""0:0:0.09""/></Storyboard></BeginStoryboard></Trigger.EnterActions><Trigger.ExitActions><BeginStoryboard><Storyboard><DoubleAnimation Storyboard.TargetName=""Hover"" Storyboard.TargetProperty=""Opacity"" To=""0"" Duration=""0:0:0.10""/></Storyboard></BeginStoryboard></Trigger.ExitActions></Trigger>
 <Trigger Property=""IsPressed"" Value=""True""><Setter TargetName=""Face"" Property=""Opacity"" Value="".68""/></Trigger>
 <Trigger Property=""IsEnabled"" Value=""False""><Setter TargetName=""Face"" Property=""Opacity"" Value="".38""/></Trigger>
 </ControlTemplate.Triggers></ControlTemplate>");return sharedButtonTemplate;}
 static Style CreateTabStyle(){return (Style)System.Windows.Markup.XamlReader.Parse(@"<Style xmlns=""http://schemas.microsoft.com/winfx/2006/xaml/presentation"" xmlns:x=""http://schemas.microsoft.com/winfx/2006/xaml"" TargetType=""{x:Type TabItem}"">
 <Setter Property=""Foreground"" Value=""#91B6D7""/><Setter Property=""FontWeight"" Value=""SemiBold""/><Setter Property=""FontSize"" Value=""13""/><Setter Property=""Padding"" Value=""22,13""/><Setter Property=""Margin"" Value=""0,0,8,0""/>
 <Setter Property=""Template""><Setter.Value><ControlTemplate TargetType=""{x:Type TabItem}"">
 <Border x:Name=""TabFace"" Background=""#11213A"" BorderBrush=""#375C87"" BorderThickness=""1,1,1,0"" CornerRadius=""9,9,0,0"" Padding=""{TemplateBinding Padding}"">
  <ContentPresenter ContentSource=""Header"" HorizontalAlignment=""Center"" VerticalAlignment=""Center""/>
 </Border>
 <ControlTemplate.Triggers>
  <Trigger Property=""IsSelected"" Value=""True""><Setter TargetName=""TabFace"" Property=""Background""><Setter.Value><LinearGradientBrush StartPoint=""0,0"" EndPoint=""0,1""><GradientStop Color=""#244E78"" Offset=""0""/><GradientStop Color=""#152B50"" Offset=""1""/></LinearGradientBrush></Setter.Value></Setter><Setter TargetName=""TabFace"" Property=""BorderBrush"" Value=""#64DEFF""/><Setter Property=""Foreground"" Value=""#D7FAFF""/></Trigger>
  <Trigger Property=""IsMouseOver"" Value=""True""><Setter TargetName=""TabFace"" Property=""BorderBrush"" Value=""#71E1FF""/><Setter Property=""Foreground"" Value=""White""/></Trigger>
 </ControlTemplate.Triggers>
 </ControlTemplate></Setter.Value></Setter>
</Style>");}
 static ControlTemplate CreateTabsTemplate(){return (ControlTemplate)System.Windows.Markup.XamlReader.Parse(@"<ControlTemplate xmlns=""http://schemas.microsoft.com/winfx/2006/xaml/presentation"" xmlns:x=""http://schemas.microsoft.com/winfx/2006/xaml"" TargetType=""{x:Type TabControl}"">
 <Grid><Grid.RowDefinitions><RowDefinition Height=""Auto""/><RowDefinition Height=""*""/></Grid.RowDefinitions>
 <TabPanel Grid.Row=""0"" IsItemsHost=""True"" Margin=""10,0,0,0"" KeyboardNavigation.TabIndex=""1""/>
 <Border Grid.Row=""1"" BorderBrush=""#335E91"" BorderThickness=""1.2"" CornerRadius=""10"" Background=""{TemplateBinding Background}"" Padding=""3""><ContentPresenter x:Name=""PART_SelectedContentHost"" ContentSource=""SelectedContent""/></Border>
 </Grid>
</ControlTemplate>");}
 static Style CreateCellStyle(){return (Style)System.Windows.Markup.XamlReader.Parse(@"<Style xmlns=""http://schemas.microsoft.com/winfx/2006/xaml/presentation"" xmlns:x=""http://schemas.microsoft.com/winfx/2006/xaml"" TargetType=""{x:Type DataGridCell}"">
 <Setter Property=""Background"" Value=""Transparent""/><Setter Property=""Foreground"" Value=""#D4EFFF""/><Setter Property=""BorderThickness"" Value=""0""/><Setter Property=""Padding"" Value=""9,6""/>
 <Setter Property=""Template""><Setter.Value><ControlTemplate TargetType=""{x:Type DataGridCell}""><Border x:Name=""Cell"" Background=""{TemplateBinding Background}"" Padding=""{TemplateBinding Padding}"" BorderThickness=""0""><ContentPresenter VerticalAlignment=""Center""/></Border><ControlTemplate.Triggers><Trigger Property=""IsSelected"" Value=""True""><Setter TargetName=""Cell"" Property=""Background"" Value=""#315F94""/><Setter Property=""Foreground"" Value=""White""/></Trigger></ControlTemplate.Triggers></ControlTemplate></Setter.Value></Setter>
</Style>");}
 Button Make(string label,bool primary){var b=new Button{Content=label,Margin=new Thickness(0,0,9,0),Padding=new Thickness(17,8,17,8),Width=Math.Max(90,label.Length*8+34),Height=46,MinHeight=46,HorizontalAlignment=HorizontalAlignment.Left,VerticalAlignment=VerticalAlignment.Center,FontSize=14,FontWeight=FontWeights.SemiBold,Tag=primary?"accent":"normal",Cursor=Cursors.Hand};b.Template=CreateButtonTemplate();buttons.Add(b);return b;}
 bool Dark(){if((theme.SelectedItem as string ?? "Galaxy")=="Dark"||(theme.SelectedItem as string ?? "Galaxy")=="Galaxy")return true;if((theme.SelectedItem as string ?? "Galaxy")=="Light")return false;try{return Convert.ToInt32(Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize","AppsUseLightTheme",1))==0;}catch{return false;}}
 Brush Galaxy(){return new LinearGradientBrush(Color.FromRgb(1,2,3),Color.FromRgb(10,12,14),37);}
 static readonly Dictionary<string,byte[]> uiSounds=new Dictionary<string,byte[]>();
 static byte[] UiWave(string kind){byte[] saved;if(uiSounds.TryGetValue(kind,out saved))return saved;
  double from=490,to=760,duration=.115,grit=.12;
  switch(kind){case "pin-on":from=510;to=1180;duration=.20;break;case "pin-off":from=930;to=320;duration=.19;break;case "hide-on":from=440;to=155;duration=.22;grit=.22;break;case "hide-off":from=180;to=660;duration=.23;grit=.19;break;case "dock-open":from=280;to=1050;duration=.29;grit=.19;break;case "dock-close":from=800;to=230;duration=.25;break;case "front":from=680;to=820;duration=.105;break;case "min":from=570;to=260;duration=.14;break;case "restore":from=280;to=850;duration=.17;break;case "refresh":from=550;to=1060;duration=.13;break;case "settings":from=390;to=650;duration=.17;break;case "error":from=200;to=130;duration=.15;grit=.25;break;case "panic":from=570;to=340;duration=.85;grit=.08;break;}
  int hz=22050,n=(int)(duration*hz);using(var stream=new MemoryStream()){using(var w=new BinaryWriter(stream,System.Text.Encoding.ASCII,true)){w.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));w.Write(36+n*2);w.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));w.Write(16);w.Write((short)1);w.Write((short)1);w.Write(hz);w.Write(hz*2);w.Write((short)2);w.Write((short)16);w.Write(System.Text.Encoding.ASCII.GetBytes("data"));w.Write(n*2);double phase=0,noise=0;var rng=new Random(123+kind.Length);
   for(int j=0;j<n;j++){double t=j/(double)n;phase+=2*Math.PI*(from+(to-from)*t+(kind=="panic"?85*Math.Sin(t*32):0))/hz;noise=.7*noise+.3*(rng.NextDouble()*2-1);double env=Math.Min(1,t*22)*Math.Pow(1-t,1.65),click=Math.Exp(-t*40)*Math.Sin(phase*3.7);double v=kind=="panic"?(.48*Math.Sin(phase)+.25*Math.Sin(2*phase)+.22*Math.Sin(3*phase)+.09*Math.Sin(5*phase)+.06*noise)*Math.Pow(Math.Sin(Math.PI*t),.6)*(.86+.14*Math.Sin(t*50)):env*(.68*Math.Sin(phase)+.17*Math.Sin(phase*1.61)+grit*noise)+.13*click;w.Write((short)(4800*v));}}
  saved=stream.ToArray();uiSounds[kind]=saved;return saved;}}
 void PlayUi(string kind){if(testing||sound.IsChecked!=true)return;try{var bytes=UiWave(kind);if(player!=null)player.Dispose();player=new System.Media.SoundPlayer(new MemoryStream(bytes,false));player.Play();}catch{}}
 static bool TestUiSounds(){var names=new[]{"pin-on","pin-off","hide-on","hide-off","dock-open","dock-close","front","min","restore","refresh","settings","panic"};var data=names.Select(UiWave).ToArray();return data.All(x=>x.Length>44&&x[0]==82&&x[1]==73)&&data.Select(x=>Convert.ToBase64String(x)).Distinct().Count()==names.Length;}
 void PlayTone(bool rising,int durationMs=220){
  if(testing||sound.IsChecked!=true)return;try{
   int rate=22050,n=rate*Math.Max(100,Math.Min(1000,durationMs))/1000;var stream=new MemoryStream();var bw=new BinaryWriter(stream);bw.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));bw.Write(36+2*n);bw.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));bw.Write(16);bw.Write((short)1);bw.Write((short)1);bw.Write(rate);bw.Write(rate*2);bw.Write((short)2);bw.Write((short)16);bw.Write(System.Text.Encoding.ASCII.GetBytes("data"));bw.Write(2*n);
   double phase=0,filteredNoise=0;var noise=new Random(rising?251:941);
   for(int i=0;i<n;i++){double f=i/(double)n,frequency=rising?330+800*f:800-520*f;phase+=2*Math.PI*frequency/rate;double env=Math.Pow(Math.Sin(Math.PI*f),1.15)*Math.Exp(-.8*f);filteredNoise=.86*filteredNoise+.14*(noise.NextDouble()*2-1);
    double sweep=Math.Sin(phase)+.16*Math.Sin(phase*2.0)+.19*filteredNoise;
    bw.Write((short)(2650*env*sweep));}bw.Flush();stream.Position=0;if(player!=null)player.Dispose();player=new System.Media.SoundPlayer(stream);player.Play();
  }catch{}
 }
 void ApplyTheme(){
  bool dark=Dark();Brush bg=BrushOf(dark?"#0A1732":"#FFFFFF"),fg=BrushOf(dark?"#D3F6FF":"#20304A"),surface=BrushOf(dark?"#142B51":"#F2F6FC"),line=BrushOf(dark?"#356FA8":"#DCE5F2");
  card.Background=Brushes.Transparent;card.BorderBrush=dark?new LinearGradientBrush(Color.FromRgb(88,181,208),Color.FromRgb(123,91,231),36):line;card.SetValue(Control.ForegroundProperty,fg);sound.Foreground=fg;topMode.Foreground=fg;tabs.Background=(theme.SelectedItem as string ?? "Galaxy")=="Galaxy"?BrushOf("#15243E"):bg;tabs.Foreground=fg;grid.Background=dark?BrushOf("#0B1226"):bg;grid.Foreground=fg;grid.RowBackground=dark?BrushOf("#101933"):bg;grid.AlternatingRowBackground=dark?BrushOf("#131D37"):surface;grid.HorizontalGridLinesBrush=Brushes.Transparent;grid.BorderBrush=Brushes.Transparent;grid.BorderThickness=new Thickness(0);
  var hs=new Style(typeof(System.Windows.Controls.Primitives.DataGridColumnHeader));hs.Setters.Add(new Setter(Control.BackgroundProperty,surface));hs.Setters.Add(new Setter(Control.ForegroundProperty,fg));hs.Setters.Add(new Setter(Control.PaddingProperty,new Thickness(8,6,8,6)));grid.ColumnHeaderStyle=hs;
  query.Background=surface;query.Foreground=fg;query.BorderBrush=line;theme.Background=surface;theme.Foreground=fg;status.Foreground=fg;appTitle.Foreground=dark?BrushOf("#7DE8FF"):fg;appTitle.Effect=null;themeText.Foreground=fg;tabs.ItemContainerStyle=CreateTabStyle();if(dark)grid.CellStyle=CreateCellStyle();else{var lightCells=new Style(typeof(DataGridCell));lightCells.Setters.Add(new Setter(Control.ForegroundProperty,fg));lightCells.Setters.Add(new Setter(Control.BackgroundProperty,Brushes.Transparent));grid.CellStyle=lightCells;}
  foreach(var b in buttons){bool primary=(string)b.Tag=="accent";b.Background=dark?BrushOf(primary?"#38303E":"#282D30"):primary?BrushOf("#3579E8"):surface;b.Foreground=primary?Brushes.White:fg;b.BorderBrush=dark?BrushOf(primary?"#AF9AC6":"#596364"):primary?BrushOf("#3579E8"):line;if((string)b.Tag=="danger"){b.Background=BrushOf("#D43B52");b.Foreground=Brushes.White;b.BorderBrush=BrushOf("#F66C83");}}
 }
 ImageSource AppIcon(Process p){
  string path="";try{path=p.MainModule.FileName;}catch{}string key=String.IsNullOrEmpty(path)?p.ProcessName:path;ImageSource found;
  if(iconCache.TryGetValue(key,out found))return found;
  try{using(var icon=String.IsNullOrEmpty(path)?(D.Icon)D.SystemIcons.Application.Clone():D.Icon.ExtractAssociatedIcon(path)){
    if(icon!=null){var s=System.Windows.Interop.Imaging.CreateBitmapSourceFromHIcon(icon.Handle,Int32Rect.Empty,BitmapSizeOptions.FromWidthAndHeight(32,32));s.Freeze();iconCache[key]=s;return s;}}}catch{}
  using(var icon=(D.Icon)D.SystemIcons.Application.Clone()){var s=System.Windows.Interop.Imaging.CreateBitmapSourceFromHIcon(icon.Handle,Int32Rect.Empty,BitmapSizeOptions.FromWidthAndHeight(32,32));s.Freeze();iconCache[key]=s;return s;}
 }
 Row Selected(){return grid.SelectedItem as Row;}
 static bool Valid(Row r){if(r==null||!Native.IsWindow(r.Handle))return false;uint p;Native.GetWindowThreadProcessId(r.Handle,out p);return p==(uint)r.Pid;}
 bool scanning,scanAgain;
 void RefreshRows(){string q=query.Text.Trim();if(testing){ApplyRows(ScanRows(q));return;}if(scanning){scanAgain=true;return;}scanning=true;System.Threading.Tasks.Task.Factory.StartNew(()=>{List<Row> rows;try{rows=ScanRows(q);}catch{rows=null;}Dispatcher.BeginInvoke(new Action(()=>{scanning=false;if(rows!=null&&!collapsed&&q==query.Text.Trim())ApplyRows(rows);if(scanAgain&&!collapsed){scanAgain=false;RefreshRows();}}));});}
 List<Row> ScanRows(string q){var result=new List<Row>();int selfPid=Process.GetCurrentProcess().Id;Native.EnumWindows(delegate(IntPtr h,IntPtr l){try{if(h==IntPtr.Zero)return true;if(Native.GetWindowLong(h,-20)==0)return true;var cn=new System.Text.StringBuilder(128);Native.GetClassName(h,cn,128);string cls=cn.ToString();if(cls=="IME"||cls=="MSCTFIME UI"||cls=="tooltips_class32"||cls=="MozillaHiddenWindowClass"||cls=="MozillaBatteryClass"||cls=="MozillaCompositorInitialParentClass"||cls=="crashpad_SessionEndWatcher"||cls=="Base_PowerMessageWindow"||cls=="Chrome_WidgetWin_0"||cls=="Chrome_StatusTrayWindow")return true;uint pid2;Native.GetWindowThreadProcessId(h,out pid2);if(pid2==0||(int)pid2==selfPid)return true;int len=Native.GetWindowTextLength(h);if(len<=0)return true;var sb=new System.Text.StringBuilder(len+1);Native.GetWindowText(h,sb,len+1);string title=sb.ToString();if(String.IsNullOrWhiteSpace(title))return true;if(title=="WinEventWindow"||title=="Battery Watcher"||title=="Default IME"||title=="MSCTFIME UI")return true;if(!Native.IsWindowVisible(h) && !hiddenHandles.Contains(h))return true;string procName="";try{procName=Process.GetProcessById((int)pid2).ProcessName;}catch{return true;}if(q.Length>0&&(title+" "+procName).IndexOf(q,StringComparison.CurrentCultureIgnoreCase)<0)return true;result.Add(new Row{Handle=h,Pid=(int)pid2,Title=title,App=procName,Pin=Native.Pinned(h)?"On":"Off",State=Native.IsIconic(h)?"Minimized":"Visible",IsHidden=hiddenHandles.Contains(h),Icon=AppIcon(Process.GetProcessById((int)pid2))});}catch{}return true;},IntPtr.Zero);var dedup=result.GroupBy(r=>new{r.Pid,r.Title,r.App}).Select(g=>g.First()).ToList();return dedup.OrderBy(r=>r.Title,StringComparer.CurrentCultureIgnoreCase).ToList();}
 void ApplyRows(List<Row> ordered){allRows=ordered;ShowCategory();} void RebuildCategoryBar(){if(categoryBar!=null)categoryBar.Children.Clear();var cats=allRows.Select(GetCategory).Distinct().OrderBy(c=>c=="All"?0:1).ThenBy(c=>c).ToList();if(!cats.Contains("All"))cats.Insert(0,"All");if(selectedCategory!="All"&&!cats.Contains(selectedCategory))selectedCategory="All";foreach(var c in cats){string cat=c;var b=Make(cat,cat==selectedCategory);b.Width=138;b.Height=40;b.Margin=new Thickness(0,0,0,8);b.FontSize=12;b.Click+=delegate{selectedCategory=cat;ShowCategory();RebuildCategoryBar();};categoryBar.Children.Add(b);}} void ShowCategory(){var filtered=selectedCategory=="All"?allRows:allRows.Where(r=>GetCategory(r)==selectedCategory).ToList();Row old=Selected();grid.ItemsSource=filtered;BuildDock(filtered);if(old!=null)grid.SelectedItem=filtered.FirstOrDefault(r=>r.Handle==old.Handle&&r.Pid==old.Pid);UpdateActions();} static string GetCategory(Row r){if(r==null)return "Other";string a=(r.App??"").ToLowerInvariant();if(a=="chrome")return "Chrome";if(a=="firefox")return "Firefox";if(a=="msedge")return "Edge";if(a=="explorer"||a=="systemsettings"||a=="applicationframehost"||a=="textinputhost")return "Explorer / System";return String.IsNullOrEmpty(r.App)?"Other":r.App;}
 void UpdateActions(){if(top==null)return;Row r=Selected();bool ok=Valid(r);commandSelection.Text=ok?r.Title:"Select a window";foreach(var b in new[]{top,pin,min,restore,hideToggle})b.IsEnabled=ok;bool pinned=ok&&Native.Pinned(r.Handle);SetPinFace(pinned);pin.Background=BrushOf(pinned?"#665077":"#282D30");pin.BorderBrush=BrushOf(pinned?"#D9B8FF":"#677478");if(hideToggle!=null){hideToggle.IsEnabled=ok;bool hidden=ok&&hiddenHandles.Contains(r.Handle);SetHideFace(hidden);hideToggle.Background=BrushOf(hidden?"#594E31":"#282D30");if(ok)infoStatus.Text=r.App+"   /   "+(hidden?"Minimized":"Visible")+"   /   "+(pinned?"Pinned":"Not pinned");}status.Text=ok?r.App+" • "+r.Pin+" • "+r.State:grid.Items.Count+" visible windows • Select one to manage.";}
 bool hideWasOn;readonly TranslateTransform hideKnobMove=new TranslateTransform();Border hideTrack;TextBlock hideLabel;
 void SetHideFace(bool enabled){if(hideTrack==null){var wrap=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};hideLabel=new TextBlock{FontSize=12,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(0,0,10,0)};wrap.Children.Add(hideLabel);hideTrack=new Border{Width=42,Height=22,CornerRadius=new CornerRadius(11),Padding=new Thickness(3),VerticalAlignment=VerticalAlignment.Center};hideTrack.Child=new Ellipse{Width=16,Height=16,Fill=Brushes.White,HorizontalAlignment=HorizontalAlignment.Left,RenderTransform=hideKnobMove};wrap.Children.Add(hideTrack);hideToggle.Content=wrap;}hideLabel.Text=enabled?"HIDE ON":"HIDE OFF";hideTrack.Background=BrushOf(enabled?"#B08A48":"#555D62");if(hideWasOn!=enabled)Animate(hideKnobMove,TranslateTransform.XProperty,hideKnobMove.X,enabled?19:0,180,null);hideWasOn=enabled;}
 bool pinWasOn;TranslateTransform pinKnobMove=new TranslateTransform();Border pinTrack;TextBlock pinLabel;
 void SetPinFace(bool enabled){if(pinTrack==null){var wrap=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};pinLabel=new TextBlock{FontSize=12,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(0,0,10,0)};wrap.Children.Add(pinLabel);pinTrack=new Border{Width=42,Height=22,CornerRadius=new CornerRadius(11),Padding=new Thickness(3),VerticalAlignment=VerticalAlignment.Center};var knob=new Ellipse{Width=16,Height=16,Fill=Brushes.White,HorizontalAlignment=HorizontalAlignment.Left,RenderTransform=pinKnobMove};pinTrack.Child=knob;wrap.Children.Add(pinTrack);pin.Content=wrap;}
 pinLabel.Text=enabled?"TOP ON":"TOP OFF";pinTrack.Background=BrushOf(enabled?"#8E6DB8":"#555D62");if(pinWasOn!=enabled)Animate(pinKnobMove,TranslateTransform.XProperty,pinKnobMove.X,enabled?19:0,180,null);else if(pinKnobMove.X==(enabled?19:0))pinKnobMove.X=enabled?19:0;pinWasOn=enabled;}
 void ToggleSelectedPin(){Row r=Selected();if(!Valid(r))return;bool was=Native.Pinned(r.Handle);Act(x=>Native.Pin(x.Handle,!Native.Pinned(x.Handle)));UpdateActions();bool now=Native.Pinned(r.Handle);PlayUi(now==was?"error":now?"pin-on":"pin-off");var scale=new ScaleTransform(1,1);pin.RenderTransformOrigin=new Point(.5,.5);pin.RenderTransform=scale;Animate(scale,ScaleTransform.ScaleXProperty,.91,1,190,null);Animate(scale,ScaleTransform.ScaleYProperty,.91,1,190,null);Animate(pin,OpacityProperty,.55,1,230,null);}
 void Act(Func<Row,bool> action){var r=Selected();if(!Valid(r)){RefreshRows();return;}try{bool ok=action(r);if(ok&&alwaysOnTop){EnsureOwnTop();Dispatcher.BeginInvoke(DispatcherPriority.Background,new Action(EnsureOwnTop));}RefreshRows();if(!ok)status.Text="Windows did not accept that request.";}catch{status.Text="Unable to complete the request.";}}
 Point HeartOrigin(){return mascot.TranslatePoint(mascot.ProjectionHeart(),root);}
 void StartGreeting(){greetingTimer.Stop();greetingPanel.BeginAnimation(OpacityProperty,null);greetingText.Text="";greetingTicks=0;greetingPanel.Opacity=1;greetingPanel.Visibility=Visibility.Visible;greetingTimer.Start();if(testing||sound.IsChecked!=true)return;try{string clip=System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Robot3D","Assets","Space","pious-justin.wav");if(greetingPlayer==null){greetingPlayer=new System.Media.SoundPlayer(clip);greetingPlayer.Load();}greetingPlayer.Stop();greetingPlayer.Play();}catch{}}
 void StopGreeting(){greetingTimer.Stop();greetingPanel.BeginAnimation(OpacityProperty,null);greetingPanel.Visibility=Visibility.Collapsed;mascot.Speaking=false;if(greetingPlayer!=null)greetingPlayer.Stop();if(greetingVoice!=null)try{greetingVoice.SpeakAsyncCancelAll();}catch{}}
 void BeginHeartReveal(bool animated){heartOpening=animated;if(!animated){sceneLayer.Clip=null;heartRing.Visibility=Visibility.Collapsed;return;}Point p=HeartOrigin();heartIris.Center=p;heartIris.RadiusX=heartIris.RadiusY=0;sceneLayer.Clip=heartIris;heartRing.Margin=new Thickness(p.X-20,p.Y-20,0,0);heartRing.Visibility=Visibility.Visible;heartRing.Opacity=.88;double radius=Math.Sqrt(Width*Width+Height*Height)*1.2;Animate(heartIris,EllipseGeometry.RadiusXProperty,0,radius,950,null,300);Animate(heartIris,EllipseGeometry.RadiusYProperty,0,radius,950,null,300);Animate(heartRingScale,ScaleTransform.ScaleXProperty,.45,radius/20,950,null,300);Animate(heartRingScale,ScaleTransform.ScaleYProperty,.45,radius/20,950,null,300);Animate(heartRing,OpacityProperty,.88,0,950,()=>{heartOpening=false;sceneLayer.Clip=null;heartRing.Visibility=Visibility.Collapsed;},300);}
 void ShowEyeProjection(){int v=++projectionVersion;foreach(var b in new[]{beam,eyeRays}){b.Visibility=Visibility.Visible;b.Reveal=1;b.Opacity=0;}UpdateProjection();Animate(beam,OpacityProperty,0,.95,450,null);Animate(eyeRays,OpacityProperty,0,.98,450,null);}
 int projectionVersion;
 void HideEyeProjection(bool animated=true){int v=++projectionVersion;if(!animated){beam.Visibility=eyeRays.Visibility=Visibility.Collapsed;beam.Opacity=eyeRays.Opacity=0;return;}foreach(var b in new[]{beam,eyeRays}){var ray=b;Animate(ray,OpacityProperty,ray.Opacity,0,250,()=>{if(v==projectionVersion)ray.Visibility=Visibility.Collapsed;});}}
 void ConfigureFlightInstruments(){var sg=new TransformGroup();sg.Children.Add(new ScaleTransform(1.29,1.29));sg.Children.Add(spaceRoll);sg.Children.Add(spaceShift);cosmic.RenderTransform=sg;cosmic.RenderTransformOrigin=new Point(.5,.5);var hg=new TransformGroup();hg.Children.Add(cockpitZoom);hg.Children.Add(cockpitRoll);hg.Children.Add(cockpitShift);hud.RenderTransform=hg;hud.RenderTransformOrigin=new Point(.5,.5);var tg=new TransformGroup();tg.Children.Add(cockpitRoll);tg.Children.Add(cockpitShift);telemetry.RenderTransform=tg;telemetry.RenderTransformOrigin=new Point(.5,.5);
  foreach(var t in new[]{speedReadout,bankReadout,navReadout}){t.Visibility=Visibility.Collapsed;telemetry.Children.Add(t);}foreach(var b in new[]{speedBar,bankBar}){b.Height=2;b.Background=BrushOf("#D7ACF5");b.CornerRadius=new CornerRadius(1);telemetry.Children.Add(b);}foreach(var list in new[]{speedLeds,bankLeds})for(int j=0;j<7;j++){var led=new Border{Width=9,Height=2.7,CornerRadius=new CornerRadius(.8),Background=BrushOf(j<5?"#F5B46C":"#E5AEF4"),Opacity=.2};list.Add(led);telemetry.Children.Add(led);}navGlow.Width=120;navGlow.Height=14;navGlow.Fill=new RadialGradientBrush(Color.FromArgb(80,255,169,91),Colors.Transparent);navGlow.Opacity=.35;telemetry.Children.Add(navGlow);telemetry.Visibility=Visibility.Collapsed;telemetry.SizeChanged+=delegate{PlaceInstruments();};}
 void PlaceInstruments(){double w=telemetry.ActualWidth,h=telemetry.ActualHeight;if(w<10||h<10)return;Canvas.SetLeft(speedReadout,w*.085);Canvas.SetTop(speedReadout,h*.853);Canvas.SetLeft(speedBar,w*.098);Canvas.SetTop(speedBar,h*.898);Canvas.SetLeft(bankReadout,w*.855);Canvas.SetTop(bankReadout,h*.853);Canvas.SetLeft(bankBar,w*.855);Canvas.SetTop(bankBar,h*.898);Canvas.SetLeft(navReadout,w*.465);Canvas.SetTop(navReadout,h*.016);Canvas.SetLeft(navGlow,w*.5-60);Canvas.SetTop(navGlow,h*.026);for(int j=0;j<7;j++){Canvas.SetLeft(speedLeds[j],w*.09+j*2.3);Canvas.SetTop(speedLeds[j],h*.858+j*4.2);Canvas.SetLeft(bankLeds[j],w*.9-j*2.3);Canvas.SetTop(bankLeds[j],h*.858+j*4.2);}}
 void FlightMotion(){if(collapsed||!flightClock.IsRunning)return;return;double t=flightClock.Elapsed.TotalSeconds;double dt=Math.Max(.001,Math.Min(.10,t-lastFlightFrame));lastFlightFrame=t;double response=1-Math.Exp(-dt*(spaceDragging?22:2.2));manualHeading+=(manualTarget-manualHeading)*response;manualPitch+=(manualPitchTarget-manualPitch)*response;double a=t*2*Math.PI/30.0;double turn=.5*(1-Math.Cos(a));double roll=-4.0*Math.Sin(a)-manualHeading*12;cockpitRoll.Angle=roll;cockpitShift.X=-Math.Max(1,ActualWidth)*(.024*turn+.13*manualHeading);cockpitShift.Y=Math.Max(1,ActualHeight)*(.008*turn-.10*manualPitch);spaceRoll.Angle=-roll*.60;spaceShift.X=Math.Max(1,ActualWidth)*(.13*turn+manualHeading);spaceShift.Y=Math.Max(1,ActualHeight)*(-.0144*turn+manualPitch);if(t-lastTelemetry>.11){lastTelemetry=t;double speed=12.4+1.1*Math.Sin(t*.18);speedReadout.Text="SIM  "+speed.ToString("00.0")+" km/s";bankReadout.Text="BANK  "+roll.ToString("+0.0;-0.0;0.0")+"°";navReadout.Text="NAV   "+((int)(180+2*Math.Sin(a))).ToString("000")+"°";speedBar.Width=34+22*(.5+.5*Math.Sin(t*.18));bankBar.Width=20+32*Math.Abs(Math.Sin(a));for(int j=0;j<7;j++){speedLeds[j].Opacity=j<(int)(4.5+2*Math.Sin(t*.4))?.88:.14;bankLeds[j].Opacity=j<(int)(1+6*Math.Abs(Math.Sin(a)))?.84:.14;}navGlow.Opacity=.32+.18*Math.Sin(t*1.5);}}
 void UpdateProjection(){var eyes=mascot.ProjectionEyes();if(eyes.Length==2){Point l=mascot.TranslatePoint(eyes[0],root),r=mascot.TranslatePoint(eyes[1],root);Point to=(infoOpen||panelClosing)?infoCard.TranslatePoint(new Point(infoCard.ActualWidth*.5,infoCard.ActualHeight*.5),root):new Point(ActualWidth*.5,ActualHeight*.5);foreach(var b in new[]{beam,eyeRays}){b.EyeAnchored=true;b.LeftEye=l;b.RightEye=r;b.From=new Point((l.X+r.X)/2,(l.Y+r.Y)/2);b.To=to;b.Refresh();}}}
 void RenderMascot(object sender,EventArgs e){if(hoverSpeechUntil>beamClock.Elapsed.TotalSeconds&&!greetingTimer.IsEnabled)mascot.Speaking=Math.Sin(beamClock.Elapsed.TotalSeconds*19)>0;else if(hoverSpeechUntil>0){hoverSpeechUntil=0;mascot.Speaking=false;}if(mascot.Visibility==Visibility.Visible)mascot.Tick();FlightMotion();if(heartOpening){Point hp=HeartOrigin();heartIris.Center=hp;heartRing.Margin=new Thickness(hp.X-20,hp.Y-20,0,0);}if(beam.Visibility==Visibility.Visible){double t=beamClock.Elapsed.TotalSeconds;if(t-lastBeam<.025)return;lastBeam=t;UpdateProjection();beam.Phase=eyeRays.Phase=(t*.55)%1;beam.Refresh();eyeRays.Refresh();}}
 static Rect Corner(Rect bounds,Rect wa){return new Rect(wa.Right-Bubble-DockInset,wa.Top+DockInset,Bubble,Bubble);}
 Rect Nearest(Rect r){return Corner(r,SystemParameters.WorkArea);}
 Rect Current(){return new Rect(Left,Top,Width,Height);}
 void Put(Rect r){Left=r.X;Top=r.Y;Width=r.Width;Height=r.Height;}
 void StopMotion(){mascot.EndTravel();if(motionHandler!=null){CompositionTarget.Rendering-=motionHandler;motionHandler=null;}}
 static Point TravelPoint(Point a,Point b,Rect wa,int mode,int variant,double t){
  if(t<=0)return a;if(t>=1)return b;
  Vector d=b-a;double length=Math.Max(1,d.Length);Vector normal=new Vector(-d.Y/length,d.X/length);
  double amp=Math.Min(165,length*.25),sign=variant%2==0?1:-1;
  double x=t,y=t,side=0;
  switch(mode){
   case 0:side=amp*.28*Math.Sin(2*Math.PI*t);break;
   case 1:side=amp*.6*Math.Sin(3*Math.PI*t);break;
   case 2:side=-sign*amp*Math.Sin(Math.PI*t);x=t*.65+t*t*.35;break;
   case 3:x=t*t;y=1-(1-t)*(1-t);side=sign*amp*.2*Math.Sin(Math.PI*t);break;
   case 4:side=sign*amp*Math.Sin(Math.PI*t)*Math.Cos(Math.PI*t*1.2);x=t*t*(3-2*t);break;
   case 5:side=amp*.8*Math.Sin(4*Math.PI*t)*Math.Sin(Math.PI*t);break;
   case 6:x=1-Math.Pow(1-t,1.5);y=Math.Pow(t,1.5);side=sign*amp*.25*Math.Sin(Math.PI*t);break;
   case 7:side=sign*amp*Math.Sin(Math.PI*t);y=t*t*(3-2*t);break;
   case 8:side=amp*.38*Math.Sin(2*Math.PI*t);x=Math.Pow(t,.85);y=Math.Pow(t,1.3);break;
   default:side=amp*.7*Math.Sin(2*Math.PI*t)*Math.Sin(Math.PI*t);x=t*t*(3-2*t);y=t;break;
  }
  double px=a.X+d.X*x+normal.X*side,py=a.Y+d.Y*y+normal.Y*side;
  return new Point(Math.Max(wa.Left,Math.Min(wa.Right-Bubble,px)),Math.Max(wa.Top,Math.Min(wa.Bottom-Bubble,py)));
 }
 static double RouteLength(Point start,Point end,Rect wa,int mode,int variant){
  double sum=0;Point last=start;for(int i=1;i<=40;i++){Point p=TravelPoint(start,end,wa,mode,variant,i/40.0);sum+=(p-last).Length;last=p;}return sum;
 }
 static bool TestRoutes(){Rect wa=new Rect(0,0,1300,900);Point b=new Point(wa.Right-Bubble-DockInset,wa.Top+DockInset);var set=new HashSet<string>();foreach(var a in new[]{new Point(60,55),new Point(200,640),new Point(wa.Right-Bubble-10,wa.Bottom-Bubble-10)})for(int mode=0;mode<10;mode++){
  if(TravelPoint(a,b,wa,mode,0,0)!=a||TravelPoint(a,b,wa,mode,0,1)!=b)return false;
  for(int i=1;i<40;i++){Point p=TravelPoint(a,b,wa,mode,0,i/40.0);if(p.X<wa.Left||p.Y<wa.Top||p.X>wa.Right-Bubble||p.Y>wa.Bottom-Bubble)return false;}
  Point mid=TravelPoint(a,b,wa,mode,0,.42);set.Add(Math.Round(mid.X,1)+":"+Math.Round(mid.Y,1));}
  return set.Count>=24;
 }
 void Snap(bool animated){
  if(!collapsed||transitioning)return;dock=Nearest(Current());StopMotion();if(!animated){Put(dock);return;}
  Rect start=Current(),end=dock,wa=SystemParameters.WorkArea;Point a=start.Location,b=end.Location;
  if((b-a).Length<2){Put(end);return;}int id=tripCounter++%100,mode=id%10,variant=id/10;
  double len=RouteLength(a,b,wa,mode,variant),speed=new[]{92.0,78.0,100.0,115.0,90.0,88.0,94.0,110.0,92.0,86.0}[mode];
  double duration=Math.Max(1400,Math.Min(26000,1000*len/speed));var sw=Stopwatch.StartNew();mascot.StartTravel(id);mascot.WalkPhase=0;PlayTone(true);
  Point prev=a;double walked=0;
  motionHandler=delegate{double t=Math.Min(1,sw.Elapsed.TotalMilliseconds/duration),u=t*t*(3-2*t);Point p=TravelPoint(a,b,wa,mode,variant,u);Vector vel=p-prev;if(vel.Length>.05){walked+=vel.Length;mascot.Facing=vel.X<0?-1:1;mascot.Heading=Math.Atan2(vel.Y,vel.X)*180/Math.PI;}Left=p.X;Top=p.Y;mascot.WalkPhase=walked/82*Math.PI*2;prev=p;if(t>=1){Put(end);StopMotion();}};
  CompositionTarget.Rendering+=motionHandler;
 }
 Point ScreenPoint(MouseEventArgs e){Point p=PointToScreen(e.GetPosition(this));var src=PresentationSource.FromVisual(this);return src!=null?src.CompositionTarget.TransformFromDevice.Transform(p):p;}
 void MouseDownBubble(object s,MouseButtonEventArgs e){if(transitioning)return;StopMotion();snap.Stop();dragging=false;dragOrigin=ScreenPoint(e);shake.Reset(dragOrigin,beamClock.Elapsed.TotalSeconds);mascot.EndPanic();windowOrigin=new Point(Left,Top);mascot.CaptureMouse();e.Handled=true;}
 void MouseMoveBubble(object s,MouseEventArgs e){if(!mascot.IsMouseCaptured||transitioning||!collapsed)return;Point p=ScreenPoint(e);Vector delta=p-dragOrigin;if(!dragging&&delta.Length<5)return;tap.Stop();dragging=true;Left=windowOrigin.X+delta.X;Top=windowOrigin.Y+delta.Y;double now=beamClock.Elapsed.TotalSeconds;if(shake.Add(p,now)){mascot.Panic();if(now-lastPanicSound>1.2){lastPanicSound=now;PlayUi("panic");}}}
 void MouseUpBubble(object s,MouseButtonEventArgs e){if(!mascot.IsMouseCaptured)return;mascot.ReleaseMouseCapture();mascot.EndPanic();if(dragging){dragging=false;tap.Stop();snap.Start();}else RegisterTap();e.Handled=true;}
 void RegisterTap(){if(tap.IsEnabled){tap.Stop();ToggleTopFeedback();}else tap.Start();}
 void ResetTopPulse(){topPulseScale.BeginAnimation(ScaleTransform.ScaleXProperty,null);topPulseScale.BeginAnimation(ScaleTransform.ScaleYProperty,null);mascot.BeginAnimation(OpacityProperty,null);topPulseScale.ScaleX=topPulseScale.ScaleY=1;mascot.Opacity=1;}
 void ToggleTopFeedback(){
  bool target=pendingTopOff||!alwaysOnTop;topFeedbackTimer.Stop();pendingTopOff=false;ResetTopPulse();mascot.ShowTopFeedback(target);PlayTone(target,420);
  if(target){SetOwnTop(true,false);Animate(topPulseScale,ScaleTransform.ScaleXProperty,.62,1,490,null);Animate(topPulseScale,ScaleTransform.ScaleYProperty,.62,1,490,null);Animate(mascot,OpacityProperty,.23,1,490,null);}
  else{pendingTopOff=true;Animate(topPulseScale,ScaleTransform.ScaleXProperty,1,.58,520,null);Animate(topPulseScale,ScaleTransform.ScaleYProperty,1,.58,520,null);Animate(mascot,OpacityProperty,1,.12,520,null);topFeedbackTimer.Start();}
 }
 void FinishTopOff(){topFeedbackTimer.Stop();if(!pendingTopOff)return;pendingTopOff=false;SetOwnTop(false,true);ResetTopPulse();}
 internal bool TestTapToggle(){var h=new System.Windows.Interop.WindowInteropHelper(this).Handle;SetOwnTop(true,false);RegisterTap();RegisterTap();bool began=pendingTopOff;FinishTopOff();bool off=began&&!Topmost&&!alwaysOnTop&&!Native.Pinned(h)&&collapsed;RegisterTap();RegisterTap();bool on=Topmost&&alwaysOnTop&&Native.Pinned(h)&&collapsed;tap.Stop();ResetTopPulse();return off&&on;}
 void SetOwnTop(bool value,bool sendBack){alwaysOnTop=value;Topmost=value;if(topMode.IsChecked!=value)topMode.IsChecked=value;IntPtr h=new System.Windows.Interop.WindowInteropHelper(this).Handle;if(h!=IntPtr.Zero){Native.Pin(h,value);if(!value&&sendBack)Native.SetWindowPos(h,new IntPtr(1),0,0,0,0,0x13);}status.Text=value?"Mini-Bot Always on Top: ON":"Mini-Bot Always on Top: OFF";}
 void EnsureOwnTop(){if(!alwaysOnTop)return;Topmost=true;IntPtr h=new System.Windows.Interop.WindowInteropHelper(this).Handle;if(h!=IntPtr.Zero)Native.Pin(h,true);}
 static DoubleAnimation Fade(double from,double to,int ms){return new DoubleAnimation(from,to,TimeSpan.FromMilliseconds(ms)){EasingFunction=new CubicEase{EasingMode=EasingMode.EaseInOut},FillBehavior=FillBehavior.Stop};}
 void Animate(DependencyObject o,DependencyProperty p,double from,double to,int ms,Action done,int delay=0){var a=Fade(from,to,ms);a.BeginTime=TimeSpan.FromMilliseconds(delay);a.Completed+=delegate{o.SetValue(p,to);if(done!=null)done();};if(o is UIElement)((UIElement)o).BeginAnimation(p,a);else ((Animatable)o).BeginAnimation(p,a);}
 void Expand(bool animated){EnsureOwnTop();
  if(!collapsed||transitioning)return;StopMotion();snap.Stop();dock=Nearest(Current());Rect wa=new Rect(0,0,SystemParameters.PrimaryScreenWidth,SystemParameters.PrimaryScreenHeight);double w=Math.Min(1150,wa.Width-120),h=wa.Height-35;bool right=dock.X>wa.Left+wa.Width/2,bottom=dock.Y>wa.Top+wa.Height/2;
  Rect popup=wa;collapsed=false;transitioning=true;Put(popup);flightClock.Restart();lastFlightFrame=manualHeading=manualTarget=manualPitch=manualPitchTarget=0;lastTelemetry=-1;telemetry.Visibility=Visibility.Collapsed;backdrop.Background=Galaxy();card.Background=Brushes.Transparent;backdrop.Visibility=Visibility.Visible;cosmic.Visibility=Visibility.Collapsed;hud.Visibility=Visibility.Visible;backdrop.Opacity=animated?0:1;card.Width=w;card.Height=h;flightDock.Width=Math.Min(wa.Width*.51,740);card.HorizontalAlignment=HorizontalAlignment.Center;card.VerticalAlignment=VerticalAlignment.Center;card.Margin=new Thickness(12);
  mascot.Margin=new Thickness(Math.Max(0,dock.X-popup.X),Math.Max(0,dock.Y-popup.Y),0,0);card.Visibility=Visibility.Visible;card.Opacity=0;panelMotion.Y=animated?38:0;panelMotion.X=animated?12:0;panelScale.ScaleX=panelScale.ScaleY=animated?.84:1;
  HideInfo();HideEyeProjection(false);RefreshRows();mascot.BeginProjection(animated);BeginHeartReveal(animated);PlayTone(true,820);
  Action finish=delegate{dockMotion.Y=headerMotion.Y=0;flightDock.Opacity=flightHeader.Opacity=1;card.Opacity=1;panelMotion.X=panelMotion.Y=0;panelScale.ScaleX=panelScale.ScaleY=1;mascot.Visibility=externalRobot?Visibility.Collapsed:Visibility.Visible;mascot.Opacity=externalRobot?0:1;mascot.Projecting=true;HideEyeProjection(false);heartOpening=false;heartRing.Visibility=Visibility.Collapsed;sceneLayer.Clip=null;backdrop.Visibility=Visibility.Collapsed;backdrop.Opacity=0;cosmic.Visibility=Visibility.Collapsed;hud.Visibility=Visibility.Collapsed;telemetry.Visibility=Visibility.Collapsed;transitioning=false;autocollapse.Start();StartGreeting();explorerApp="Apps";OpenAppsList(false);};
  if(!animated){finish();return;}
  dockMotion.Y=90;headerMotion.Y=-26;flightDock.Opacity=0;flightHeader.Opacity=0;Animate(dockMotion,TranslateTransform.YProperty,90,0,690,null,650);Animate(headerMotion,TranslateTransform.YProperty,-26,0,650,null,550);Animate(flightDock,OpacityProperty,0,1,650,null,650);Animate(flightHeader,OpacityProperty,0,1,600,null,550);
  Animate(backdrop,OpacityProperty,0,1,870,null,280);Animate(panelMotion,TranslateTransform.XProperty,panelMotion.X,0,800,null,600);Animate(panelMotion,TranslateTransform.YProperty,panelMotion.Y,0,800,null,600);Animate(panelScale,ScaleTransform.ScaleXProperty,.84,1,800,null,600);Animate(panelScale,ScaleTransform.ScaleYProperty,.84,1,800,null,600);Animate(card,OpacityProperty,0,1,800,finish,600);
 }
 void Collapse(bool animated){
  if(flybyTesting)return;
  if(externalRobot){Close();return;}
  if(collapsed||transitioning)return;CancelHover();EndSpaceDrag();StopGreeting();queuedRow=null;queuedSettings=false;HideInfo();autocollapse.Stop();transitioning=true;Rect popup=Current();mascot.Margin=new Thickness(Math.Max(0,dock.X-popup.X),Math.Max(0,dock.Y-popup.Y),0,0);mascot.Visibility=Visibility.Visible;mascot.Opacity=1;PlayTone(false,520);mascot.EndProjection(animated);HideEyeProjection(false);
  bool right=dock.X>SystemParameters.WorkArea.Left+SystemParameters.WorkArea.Width/2,bottom=dock.Y>SystemParameters.WorkArea.Top+SystemParameters.WorkArea.Height/2;
  Action finish=delegate{card.Visibility=Visibility.Collapsed;card.Opacity=0;backdrop.Visibility=Visibility.Collapsed;backdrop.Opacity=0;cosmic.Visibility=Visibility.Collapsed;hud.Visibility=Visibility.Collapsed;telemetry.Visibility=Visibility.Collapsed;flightClock.Stop();cockpitRoll.Angle=spaceRoll.Angle=0;cockpitShift.X=cockpitShift.Y=spaceShift.X=spaceShift.Y=0;beam.Visibility=Visibility.Collapsed;eyeRays.Visibility=Visibility.Collapsed;mascot.Projecting=false;panelMotion.X=panelMotion.Y=0;panelScale.ScaleX=panelScale.ScaleY=1;beam.Reveal=eyeRays.Reveal=1;mascot.Margin=new Thickness(0);mascot.Opacity=1;collapsed=true;transitioning=false;Put(dock);};
  if(!animated){finish();return;}Animate(dockMotion,TranslateTransform.YProperty,0,72,550,null);Animate(headerMotion,TranslateTransform.YProperty,0,-26,500,null);Animate(flightDock,OpacityProperty,1,0,500,null);Animate(flightHeader,OpacityProperty,1,0,500,null);Animate(panelMotion,TranslateTransform.XProperty,0,right?16:-16,620,null);Animate(panelMotion,TranslateTransform.YProperty,0,bottom?28:-28,620,null);Animate(panelScale,ScaleTransform.ScaleXProperty,1,.86,620,null);Animate(panelScale,ScaleTransform.ScaleYProperty,1,.86,620,null);Animate(card,OpacityProperty,1,0,620,finish);Animate(backdrop,OpacityProperty,1,0,600,null);
 }
 internal void PreviewFlyby(string path){testing=true;flybyTesting=true;mascot.IsHitTestVisible=false;Expand(false);autocollapse.Stop();var watch=Stopwatch.StartNew();var times=new List<double>();var sizes=new List<double>();EventHandler observer=delegate{double t=watch.Elapsed.TotalSeconds;if(t>=10.0){times.Add(t);sizes.Add(cosmic.EarthScale);}};CompositionTarget.Rendering+=observer;WaitUi(15000);CompositionTarget.Rendering-=observer;UpdateLayout();int frameCount=times.Count;double fps=frameCount>1?(frameCount-1)/(times.Last()-times.First()):0;double maxGap=frameCount>1?times.Zip(times.Skip(1),(a,b)=>b-a).Max():0;bool monotonic=sizes.Count>1&&sizes.Zip(sizes.Skip(1),(a,b)=>b>=a-.0001).All(x=>x);File.WriteAllText(path+".metrics.txt","RENDER_CALLBACK_FPS="+fps.ToString("F1")+" MAX_FRAME_GAP_MS="+(maxGap*1000).ToString("F0")+" SCALE_START="+sizes.FirstOrDefault().ToString("F3")+" SCALE_END="+sizes.LastOrDefault().ToString("F3")+" MONOTONIC="+monotonic);int w=(int)Math.Ceiling(root.ActualWidth),h=(int)Math.Ceiling(root.ActualHeight);var bmp=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);bmp.Render(root);var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(bmp));using(var f=File.Create(path)){enc.Save(f);}if(cosmic.VisibleMajorCount!=1)throw new InvalidOperationException("Expected one visible flyby object");}
 internal void Preview(string path){
  testing=true;theme.SelectedItem="Galaxy";ApplyTheme();Expand(false);
  grid.ItemsSource=new[]{new Row{Title="Research Workspace",App="Sample app",Pin="On",State="Visible"},new Row{Title="Design Studio",App="Sample app",Pin="Off",State="Visible"},new Row{Title="Documentation",App="Sample app",Pin="Off",State="Minimized"}};
  BuildDock(grid.Items.Cast<Row>());grid.SelectedIndex=0;SelectDock(grid.SelectedItem as Row);WaitUi(750);foreach(var b in new[]{top,pin,min,restore,hideToggle})b.IsEnabled=true;
  UpdateLayout();var frame=new DispatcherFrame();Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle,new Action(()=>frame.Continue=false));Dispatcher.PushFrame(frame);UpdateLayout();mascot.Tick();UpdateProjection();beam.Refresh();eyeRays.Refresh();
  int w=(int)Math.Ceiling(root.ActualWidth),h=(int)Math.Ceiling(root.ActualHeight);
  var bmp=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);bmp.Render(root);var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(bmp));using(var f=File.Create(path)){enc.Save(f);}
 }
 internal bool TestTransition(){testing=true;Expand(true);WaitUi(1650);bool opened=Math.Abs(Width-SystemParameters.PrimaryScreenWidth)<1&&Math.Abs(Height-SystemParameters.PrimaryScreenHeight)<1&&beam.Visibility==Visibility.Collapsed&&eyeRays.Visibility==Visibility.Collapsed&&!heartOpening&&sceneLayer.Clip==null&&cosmic.IsMoving&&cosmic.VisibleMajorCount<=1&&cosmic.TestFlybyRoutes()&&greetingPanel.Visibility==Visibility.Visible&&!collapsed&&!transitioning&&Math.Abs(card.Opacity-1)<.02&&Math.Abs(panelScale.ScaleX-1)<.02;if(grid.Items.Count>0){var row=grid.Items[0] as Row;SelectDock(row);WaitUi(720);opened=opened&&infoOpen&&infoCard.Opacity>.9&&beam.TracksTarget&&eyeRays.TracksTarget&&beam.Visibility==Visibility.Visible;if(grid.Items.Count>1){var next=grid.Items[1] as Row;SelectDock(next);WaitUi(1300);opened=opened&&infoOpen&&Selected()==next&&beam.TracksTarget;SelectDock(next);}else SelectDock(row);WaitUi(560);opened=opened&&!infoOpen&&infoCard.Visibility==Visibility.Collapsed&&beam.Visibility==Visibility.Collapsed;}ShowSettings();WaitUi(720);opened=opened&&infoOpen&&showingSettings;ShowSettings();WaitUi(560);opened=opened&&!infoOpen;Collapse(true);WaitUi(1350);return opened&&collapsed&&!transitioning&&card.Visibility==Visibility.Collapsed;}
 void WaitUi(int ms){var f=new DispatcherFrame();var timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(ms)};timer.Tick+=delegate{timer.Stop();f.Continue=false;};timer.Start();Dispatcher.PushFrame(f);}
 internal bool TestUi(){testing=true;theme.SelectedItem="Dark";ApplyTheme();bool dark=Dark();theme.SelectedItem="Light";bool light=!Dark();theme.SelectedItem="Galaxy";ApplyTheme();dark=dark&&Dark();bool circle=collapsed&&ShowInTaskbar&&Topmost&&Width==Bubble;Expand(false);bool popup=!collapsed&&card.Visibility==Visibility.Visible&&autocollapse.IsEnabled;Collapse(false);bool closed=collapsed&&card.Visibility==Visibility.Collapsed&&Width==Bubble&&snap.Interval.TotalSeconds==3&&autocollapse.Interval.TotalSeconds==60;Rect wa=new Rect(0,0,1000,800);bool corners=Corner(new Rect(10,10,120,120),wa).Location==new Point(1000-Bubble-DockInset,14)&&Corner(new Rect(850,650,120,120),wa).Location==new Point(1000-Bubble-DockInset,14);return dark&&light&&circle&&popup&&closed&&corners&&TestTapToggle()&&TestUiSounds()&&File.Exists(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Robot3D","Assets","Space","pious-justin.wav"))&&TestSteering()&&ShakeGesture.Test()&&mascot.TestPanic()&&mascot.TestIdleCadence()&&mascot.TestRise()&&mascot.TestAllFrames()&&TestRoutes();}
}
sealed class ShakeGesture{
 Point anchor;Vector previous;double last,lastReverse;int reversals;
 public void Reset(Point p,double t){anchor=p;previous=new Vector();last=lastReverse=t;reversals=0;}
 public bool Add(Point p,double t){Vector v=p-anchor;double distance=v.Length;if(distance<11)return false;anchor=p;double dt=t-last;if(dt>.65){previous=new Vector();reversals=0;}if(t-lastReverse>.9)reversals=0;last=t;v.Normalize();if(previous.Length>.1&&Vector.Multiply(v,previous)<-.38){reversals++;lastReverse=t;}previous=v;return reversals>=1||(dt>=.025&&dt<.16&&distance/dt>1000);}
 public static bool Test(){var s=new ShakeGesture();s.Reset(new Point(0,0),0);bool normal=!s.Add(new Point(40,0),.1)&&!s.Add(new Point(90,0),.2)&&!s.Add(new Point(140,0),.3);s.Reset(new Point(0,0),0);return normal&&!s.Add(new Point(40,0),.10)&&s.Add(new Point(-40,0),.20)&&s.Add(new Point(40,0),.30);}
}
sealed class ActionCommand:ICommand{readonly Action a;public ActionCommand(Action action){a=action;}public bool CanExecute(object p){return true;}public void Execute(object p){a();}public event EventHandler CanExecuteChanged{add{}remove{}}}
static class Program{
 [STAThread]static int Main(string[] args){
  var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
  if(args.Length==2&&args[0]=="--sleep-test"){Directory.CreateDirectory(args[1]);var m=new Mascot();var w=new Window{Title="Pious Mini-Bot - sleep test",Width=200,Height=200,AllowsTransparency=true,WindowStyle=WindowStyle.None,Background=Brushes.Transparent,Content=m};w.Show();var frame=new DispatcherFrame();w.Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle,new Action(()=>frame.Continue=false));Dispatcher.PushFrame(frame);m.UpdateLayout();m.SaveSleepRotation(args[1]);w.Close();return 0;}
  if(args.Length==2&&args[0]=="--pose-test"){Directory.CreateDirectory(args[1]);var m=new Mascot();var w=new Window{Title="Pious Mini-Bot - pose test",Width=200,Height=200,AllowsTransparency=true,WindowStyle=WindowStyle.None,Background=Brushes.Transparent,Content=m,ShowInTaskbar=true};w.Show();var frame=new DispatcherFrame();w.Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle,new Action(()=>frame.Continue=false));Dispatcher.PushFrame(frame);m.UpdateLayout();m.SavePoseTest(args[1]);w.Close();return 0;}
  if(args.Length==2&&args[0]=="--flyby-preview"){var preview=new Manager();preview.Show();var first=new DispatcherFrame();preview.Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle,new Action(()=>first.Continue=false));Dispatcher.PushFrame(first);preview.PreviewFlyby(args[1]);preview.Close();return 0;}
  if(args.Length==2&&args[0]=="--preview"){var preview=new Manager();preview.Show();var first=new DispatcherFrame();preview.Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle,new Action(()=>first.Continue=false));Dispatcher.PushFrame(first);preview.Preview(args[1]);preview.Close();return 0;}
  if(args.Length==1&&args[0]=="--self-test"){
   var a=new Window{Title="Pious test A",Width=200,Height=100};var b=new Window{Title="Pious test B",Width=200,Height=100};a.Show();b.Show();var ha=new System.Windows.Interop.WindowInteropHelper(a).Handle;var hb=new System.Windows.Interop.WindowInteropHelper(b).Handle;
   bool ok=Native.Pin(ha,true)&&Native.Pinned(ha)&&Native.Top(hb)&&Native.Pinned(ha)&&!Native.Pinned(hb)&&Native.Pin(ha,false)&&!Native.Pinned(ha);bool precedence=Native.Pin(ha,true)&&Native.Pin(hb,true)&&Native.Pin(ha,true)&&Native.Above(ha,hb);Native.Pin(ha,false);Native.Pin(hb,false);ok=ok&&precedence;a.Close();b.Close();
   var m=new Manager();m.Show();var frame=new DispatcherFrame();m.Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle,new Action(()=>frame.Continue=false));Dispatcher.PushFrame(frame);ok=ok&&m.TestUi()&&m.TestTransition();m.Close();return ok?0:1;
  }
  bool isFirst;
  using(var instance=new System.Threading.Mutex(true,@"Local\PiousMiniBotDesktop_d_p_1",out isFirst)){
   if(!isFirst)return 0;
   app.ShutdownMode=ShutdownMode.OnMainWindowClose;return app.Run(new Manager(args.Length==1&&args[0]=="--panel"));
  }
 }
}







































































































































