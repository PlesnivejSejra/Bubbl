using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Path = System.IO.Path;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Web.Script.Serialization;
using Forms = System.Windows.Forms;
using Microsoft.Win32;

namespace Bubbl {
 public class Note { public string id {get;set;} public string parent {get;set;} public string text {get;set;} public double x {get;set;} public double y {get;set;} public bool done {get;set;} public double radius {get;set;} public string state {get;set;} }
 public class Profile { public string id {get;set;} public string name {get;set;} public string exe {get;set;} public string args {get;set;} public List<Note> nodes {get;set;} public double layoutWidth {get;set;} public double layoutHeight {get;set;} public double dockX {get;set;} public double dockY {get;set;} public long lastUsed {get;set;} }
 public class Database { public int version {get;set;} public List<Profile> profiles {get;set;} }
 public class ImportDoc { public List<Note> nodes {get;set;} public double layoutWidth {get;set;} public double layoutHeight {get;set;} }
 internal static class Native {
  [StructLayout(LayoutKind.Sequential)] internal struct RECT {public int L,T,R,B;}
  [StructLayout(LayoutKind.Sequential)] internal struct MONITORINFO {public int cbSize;public RECT monitor,work;public int flags;}
  [DllImport("user32.dll")] internal static extern IntPtr GetForegroundWindow();
  [DllImport("user32.dll",SetLastError=true)] internal static extern bool RegisterHotKey(IntPtr h,int id,uint modifiers,uint key);
  [DllImport("user32.dll")] internal static extern bool UnregisterHotKey(IntPtr h,int id);
  internal delegate bool EnumWindowProc(IntPtr h,IntPtr parameter);
  [DllImport("user32.dll")] [return:MarshalAs(UnmanagedType.Bool)] internal static extern bool EnumWindows(EnumWindowProc callback,IntPtr parameter);
  [DllImport("user32.dll")] internal static extern bool IsWindowVisible(IntPtr h);
  [DllImport("user32.dll")] internal static extern IntPtr GetShellWindow();
  [DllImport("user32.dll",CharSet=CharSet.Unicode)] internal static extern int GetWindowText(IntPtr h,StringBuilder text,int count);
  [DllImport("dwmapi.dll",EntryPoint="DwmGetWindowAttribute")] static extern int DwmGetWindowIntAttribute(IntPtr h,int attr,out int value,int size);
  [DllImport("kernel32.dll",SetLastError=true)] static extern IntPtr OpenProcess(uint access,bool inherit,uint pid);
  [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)] static extern bool QueryFullProcessImageName(IntPtr process,uint flags,StringBuilder name,ref int size);
  [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr handle);
  internal static bool IsCloaked(IntPtr h){try{int value;return DwmGetWindowIntAttribute(h,14,out value,4)==0&&value!=0;}catch{return false;}}
  internal static string ProcessPath(uint pid){
   IntPtr handle=IntPtr.Zero;
   try{handle=OpenProcess(0x1000,false,pid);if(handle!=IntPtr.Zero){int size=32768;var buffer=new StringBuilder(size);if(QueryFullProcessImageName(handle,0,buffer,ref size)&&size>0)return buffer.ToString();}}catch{}finally{if(handle!=IntPtr.Zero)CloseHandle(handle);}
   try{using(var proc=Process.GetProcessById((int)pid))return proc.MainModule.FileName;}catch{return null;}
  }
  [DllImport("user32.dll")] internal static extern uint GetWindowThreadProcessId(IntPtr h,out uint p);
  [DllImport("user32.dll")] internal static extern bool GetWindowRect(IntPtr h,out RECT r);
  [DllImport("user32.dll")] internal static extern IntPtr MonitorFromWindow(IntPtr h,uint flags);
  [DllImport("user32.dll",CharSet=CharSet.Auto)] internal static extern bool GetMonitorInfo(IntPtr h,ref MONITORINFO info);
  [DllImport("user32.dll")] internal static extern bool IsIconic(IntPtr h);
  [DllImport("user32.dll")] internal static extern int GetWindowLong(IntPtr h,int index);
  [DllImport("user32.dll")] internal static extern int SetWindowLong(IntPtr h,int index,int val);
  [DllImport("user32.dll")] internal static extern bool SetWindowPos(IntPtr h,IntPtr after,int x,int y,int w,int height,uint flags);
  [DllImport("user32.dll")] internal static extern bool SetProcessDPIAware();
  [DllImport("user32.dll")] internal static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h,int attr,out RECT value,int size);
  internal static bool CaptionBounds(IntPtr h,RECT window,out RECT r){r=new RECT();try{return DwmGetWindowAttribute(h,5,out r,Marshal.SizeOf(typeof(RECT)))==0&&r.L>=0&&r.R>r.L&&r.R<=window.R-window.L+16&&r.B>r.T&&r.T>=-16&&r.B<150;}catch{return false;}}
  internal static MONITORINFO Monitor(IntPtr h){var m=new MONITORINFO();m.cbSize=Marshal.SizeOf(typeof(MONITORINFO));GetMonitorInfo(MonitorFromWindow(h,2),ref m);return m;}
  internal static bool Fullscreen(IntPtr h){RECT r; if(!GetWindowRect(h,out r))return false;var m=Monitor(h).monitor;bool cover=Math.Abs(r.L-m.L)<=8&&Math.Abs(r.T-m.T)<=8&&Math.Abs(r.R-m.R)<=8&&Math.Abs(r.B-m.B)<=8;return cover&&(GetWindowLong(h,-16)&0x00C00000)==0;}
 }
 internal sealed class RunningApp {
  internal string Path,Name;
  internal readonly List<string> Titles=new List<string>();
  internal ImageSource Icon;
 }
 internal static class RunningApps {
  internal static ImageSource Icon(string path){try{using(var icon=System.Drawing.Icon.ExtractAssociatedIcon(path)){if(icon==null)return null;var image=Imaging.CreateBitmapSourceFromHIcon(icon.Handle,Int32Rect.Empty,System.Windows.Media.Imaging.BitmapSizeOptions.FromWidthAndHeight(32,32));image.Freeze();return image;}}catch{return null;}}
  internal static string Name(string path){try{var info=FileVersionInfo.GetVersionInfo(path);if(!String.IsNullOrWhiteSpace(info.FileDescription))return info.FileDescription.Trim();if(!String.IsNullOrWhiteSpace(info.ProductName))return info.ProductName.Trim();}catch{}return System.IO.Path.GetFileNameWithoutExtension(path);}
  internal static List<RunningApp> Scan(uint self,Dictionary<string,RunningApp> metadata,out int unavailable){
   var paths=new Dictionary<uint,string>();var found=new Dictionary<string,RunningApp>(StringComparer.OrdinalIgnoreCase);int skipped=0;IntPtr shell=Native.GetShellWindow();
   Native.EnumWindows((h,arg)=>{try{
    if(h==shell||!Native.IsWindowVisible(h)||(Native.GetWindowLong(h,-20)&0x80)!=0||Native.IsCloaked(h))return true;
    var text=new StringBuilder(2048);if(Native.GetWindowText(h,text,text.Capacity)<=0)return true;string title=text.ToString().Trim();if(title.Length==0)return true;
    uint pid;Native.GetWindowThreadProcessId(h,out pid);if(pid==0||pid==self)return true;
    string path;if(!paths.TryGetValue(pid,out path)){path=Native.ProcessPath(pid);paths[pid]=path;}
    if(String.IsNullOrEmpty(path)||!path.EndsWith(".exe",StringComparison.OrdinalIgnoreCase)||!File.Exists(path)){skipped++;return true;}
    string exe=System.IO.Path.GetFileName(path);
    // Shared UWP hosts do not uniquely identify the application.
    if(String.Equals(exe,"ApplicationFrameHost.exe",StringComparison.OrdinalIgnoreCase)||String.Equals(exe,"WWAHost.exe",StringComparison.OrdinalIgnoreCase)){skipped++;return true;}
    RunningApp item;if(!found.TryGetValue(path,out item)){
     RunningApp meta;if(!metadata.TryGetValue(path,out meta)){meta=new RunningApp{Path=path,Name=Name(path),Icon=Icon(path)};metadata[path]=meta;}
     item=new RunningApp{Path=path,Name=meta.Name,Icon=meta.Icon};found.Add(path,item);
    }
    item.Titles.Add(title);
   }catch{skipped++;}return true;},IntPtr.Zero);
   unavailable=skipped;return found.Values.OrderBy(a=>a.Name,StringComparer.CurrentCultureIgnoreCase).ThenBy(a=>a.Path,StringComparer.OrdinalIgnoreCase).ToList();
  }
 }
 internal static class Store {
  internal static string Dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Bubbl");
  internal static string FileName=Path.Combine(Dir,"profiles.json");
  internal static readonly string StartMinimizedFile=Path.Combine(Dir,"start-minimized.txt");
  internal static bool ReadStartMinimized(string path){
   try{bool value;return File.Exists(path)&&Boolean.TryParse(File.ReadAllText(path).Trim(),out value)&&value;}catch{return false;}
  }
  internal static void SaveStartMinimized(string path,bool enabled){
   Directory.CreateDirectory(Path.GetDirectoryName(path));string temp=path+".tmp";
   try{File.WriteAllText(temp,enabled?"true":"false");if(File.Exists(path))File.Replace(temp,path,null);else File.Move(temp,path);}
   finally{if(File.Exists(temp))File.Delete(temp);}
  }
  internal static JavaScriptSerializer Json=new JavaScriptSerializer {MaxJsonLength=8000000,RecursionLimit=512};
  internal static bool Valid(List<Note> a){if(a==null||a.Count==0||a.Count>1500)return false;var map=new Dictionary<string,Note>();foreach(var n in a){if(n==null||String.IsNullOrEmpty(n.id)||String.IsNullOrWhiteSpace(n.text)||n.text.Length>2000||map.ContainsKey(n.id)||Double.IsNaN(n.x)||Double.IsInfinity(n.x)||Double.IsNaN(n.y)||Double.IsInfinity(n.y)||Double.IsNaN(n.radius)||Double.IsInfinity(n.radius)||n.radius<0)return false;map.Add(n.id,n);}if(!map.ContainsKey("root")||map["root"].parent!=null)return false;foreach(var n in a){var p=n;var seen=new HashSet<string>();while(p.id!="root"){if(!seen.Add(p.id)||p.parent==null||!map.TryGetValue(p.parent,out p))return false;}}return true;}
  internal static Database Load(){Directory.CreateDirectory(Dir);if(File.Exists(FileName)){try{var d=Json.Deserialize<Database>(File.ReadAllText(FileName));if(d!=null&&d.profiles!=null&&d.profiles.All(p=>p!=null&&Valid(p.nodes)))return d;throw new Exception(L.T("invalid_data"));}catch(Exception e){MessageBox.Show(L.T("load_error")+e.Message,"Bubbl");File.Copy(FileName,FileName+".broken-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"),true);}}return new Database{version=1,profiles=new List<Profile>()};}
  internal static void Save(Database d){Directory.CreateDirectory(Dir);string pre07=FileName+".pre-v07";if(File.Exists(FileName)&&!File.Exists(pre07))File.Copy(FileName,pre07,false);string legacy=FileName+".pre-v03";if(File.Exists(FileName)&&!File.Exists(legacy))File.Copy(FileName,legacy,false);string tmp=FileName+".tmp";File.WriteAllText(tmp,Json.Serialize(d));if(File.Exists(FileName))File.Replace(tmp,FileName,FileName+".bak",true);else File.Move(tmp,FileName);}
  internal static ImportDoc ReadDocument(string path){string s=File.ReadAllText(path);var doc=s.TrimStart().StartsWith("[")?new ImportDoc{nodes=Json.Deserialize<List<Note>>(s)}:Json.Deserialize<ImportDoc>(s);if(doc==null||!Valid(doc.nodes))throw new Exception(L.T("invalid_tree"));return doc;}
  internal static List<Note> ReadNotes(string path){return ReadDocument(path).nodes;}
 }
 internal static class Ui {
  internal static Brush B(string hex){return (Brush)new BrushConverter().ConvertFromString(hex);}
  static ResourceDictionary theme;
  static ResourceDictionary Theme(){
   if(theme==null){using(var stream=typeof(Ui).Assembly.GetManifestResourceStream("Bubbl.Theme.xaml")){if(stream==null)throw new InvalidOperationException(L.T("theme_missing"));theme=(ResourceDictionary)System.Windows.Markup.XamlReader.Load(stream);}}
   return theme;
  }
  internal static Button Btn(string label,Action action){var b=new Button{Content=label};b.Click+=(s,e)=>action();return b;}
  internal static TextBlock Text(string text,double size=14){return new TextBlock{Text=text,FontSize=size,Foreground=B("#E3EDF0"),TextWrapping=TextWrapping.Wrap};}
  internal static TextBlock Heading(string text){var t=Text(text,16);t.FontWeight=FontWeights.SemiBold;return t;}
  internal static TextBlock Muted(string text,double size=12){var t=Text(text,size);t.Foreground=B("#AABCC4");return t;}
  static Button Caption(string glyph,string label,Action action){var b=Btn(glyph,action);b.ToolTip=label;b.Width=34;b.Height=32;b.Padding=new Thickness(0);b.Margin=new Thickness(3,0,0,0);b.Background=Brushes.Transparent;b.FontSize=17;b.VerticalAlignment=VerticalAlignment.Center;System.Windows.Automation.AutomationProperties.SetName(b,label);return b;}
  [StructLayout(LayoutKind.Sequential)] struct FramePoint{public int X,Y;}
  [StructLayout(LayoutKind.Sequential)] struct FrameLimits{public FramePoint reserved,maxSize,maxPosition,minTrack,maxTrack;}
  static IntPtr FrameHook(IntPtr hwnd,int msg,IntPtr wp,IntPtr lp,ref bool handled){
   if(msg==0x24){var m=Native.Monitor(hwnd);if(m.work.R>m.work.L&&m.work.B>m.work.T){var v=(FrameLimits)Marshal.PtrToStructure(lp,typeof(FrameLimits));v.maxPosition.X=m.work.L-m.monitor.L;v.maxPosition.Y=m.work.T-m.monitor.T;v.maxSize.X=m.work.R-m.work.L;v.maxSize.Y=m.work.B-m.work.T;Marshal.StructureToPtr(v,lp,false);handled=true;}}
   return IntPtr.Zero;
  }
  static void AddGrip(Grid layer,Window w,int dx,int dy){
   var grip=new System.Windows.Controls.Primitives.Thumb{Focusable=false,IsTabStop=false,Cursor=dx==0?Cursors.SizeNS:dy==0?Cursors.SizeWE:dx==dy?Cursors.SizeNWSE:Cursors.SizeNESW};
   var template=new ControlTemplate(typeof(System.Windows.Controls.Primitives.Thumb));var border=new FrameworkElementFactory(typeof(Border));border.SetValue(Border.BackgroundProperty,Brushes.Transparent);template.VisualTree=border;grip.Template=template;
   if(dx!=0){grip.Width=dy==0?6:12;grip.HorizontalAlignment=dx<0?HorizontalAlignment.Left:HorizontalAlignment.Right;}
   if(dy!=0){grip.Height=dx==0?6:12;grip.VerticalAlignment=dy<0?VerticalAlignment.Top:VerticalAlignment.Bottom;}
   if(dx==0)grip.Margin=new Thickness(12,0,12,0);if(dy==0)grip.Margin=new Thickness(0,12,0,12);
   Point start=new Point();Rect original=new Rect();Matrix fromDevice=Matrix.Identity;
   grip.DragStarted+=(s,e)=>{var pos=Forms.Cursor.Position;start=new Point(pos.X,pos.Y);original=new Rect(w.Left,w.Top,w.ActualWidth,w.ActualHeight);var source=PresentationSource.FromVisual(w);fromDevice=source==null?Matrix.Identity:source.CompositionTarget.TransformFromDevice;};
   grip.DragDelta+=(s,e)=>{if(w.WindowState!=WindowState.Normal)return;var pos=Forms.Cursor.Position;var delta=fromDevice.Transform(new Vector(pos.X-start.X,pos.Y-start.Y));double width=dx==0?original.Width:Math.Max(w.MinWidth,Math.Min(w.MaxWidth,original.Width+dx*delta.X));double height=dy==0?original.Height:Math.Max(w.MinHeight,Math.Min(w.MaxHeight,original.Height+dy*delta.Y));if(dx!=0){w.Width=width;if(dx<0)w.Left=original.Right-width;}if(dy!=0){w.Height=height;if(dy<0)w.Top=original.Bottom-height;}};
   w.StateChanged+=(s,e)=>grip.Visibility=w.WindowState==WindowState.Normal?Visibility.Visible:Visibility.Collapsed;
   Panel.SetZIndex(grip,10);layer.Children.Add(grip);
  }
  internal static Window Dialog(string title,UIElement content,double w,double h,bool dashboard=false,ImageSource logo=null){
   var window=new Window{Title=title,Width=w,Height=h,WindowStartupLocation=WindowStartupLocation.CenterScreen,WindowStyle=WindowStyle.None,AllowsTransparency=true,Background=Brushes.Transparent,Foreground=B("#E3EDF0"),FontFamily=new FontFamily("Segoe UI"),FontSize=13,ResizeMode=dashboard?ResizeMode.CanResize:ResizeMode.NoResize,ShowInTaskbar=dashboard,UseLayoutRounding=true,SnapsToDevicePixels=true};
   window.Resources.MergedDictionaries.Add(Theme());
   var layer=new Grid();var shell=new Border{Background=B("#141D24"),CornerRadius=new CornerRadius(14)};layer.Children.Add(shell);window.Content=layer;
   var frame=new DockPanel();shell.Child=frame;
   var top=new Grid{Margin=dashboard?new Thickness(24,16,24,0):new Thickness(20,12,16,0)};top.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});top.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
   var brand=new StackPanel{Orientation=Orientation.Horizontal,Background=Brushes.Transparent,VerticalAlignment=VerticalAlignment.Stretch};
   if(logo!=null)brand.Children.Add(new Image{Source=logo,Width=44,Height=44,Margin=new Thickness(0,0,12,0),VerticalAlignment=VerticalAlignment.Center});
   var heading=Text(dashboard?"Bubbl.":title,dashboard?34:20);heading.FontWeight=FontWeights.SemiBold;heading.VerticalAlignment=VerticalAlignment.Center;brand.Children.Add(heading);top.Children.Add(brand);
   Action toggle=()=>window.WindowState=window.WindowState==WindowState.Maximized?WindowState.Normal:WindowState.Maximized;
   brand.MouseLeftButtonDown+=(s,e)=>{if(dashboard&&e.ClickCount==2){toggle();e.Handled=true;return;}if(window.WindowState==WindowState.Normal){try{window.DragMove();}catch(InvalidOperationException){}}};
   var controls=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};Grid.SetColumn(controls,1);top.Children.Add(controls);
   if(dashboard){var version=Muted("0.8.1",12);version.Margin=new Thickness(0,0,12,0);version.VerticalAlignment=VerticalAlignment.Center;controls.Children.Add(version);controls.Children.Add(Caption("−",L.T("minimize"),()=>window.WindowState=WindowState.Minimized));var maximize=Caption("□",L.T("maximize"),toggle);window.StateChanged+=(s,e)=>maximize.Content=window.WindowState==WindowState.Maximized?"❐":"□";controls.Children.Add(maximize);}
   controls.Children.Add(Caption("×",dashboard?L.T("hide_tray"):L.T("close"),()=>window.Close()));
   var bar=new StackPanel();bar.Children.Add(top);bar.Children.Add(new Border{Height=1,Background=B("#30404A"),Margin=dashboard?new Thickness(24,14,24,0):new Thickness(20,12,20,0)});DockPanel.SetDock(bar,Dock.Top);frame.Children.Add(bar);frame.Children.Add(content);
   if(dashboard){window.SourceInitialized+=(s,e)=>{var source=HwndSource.FromHwnd(new WindowInteropHelper(window).Handle);if(source!=null)source.AddHook(FrameHook);};window.StateChanged+=(s,e)=>shell.CornerRadius=new CornerRadius(window.WindowState==WindowState.Maximized?0:14);for(int dx=-1;dx<=1;dx++)for(int dy=-1;dy<=1;dy++)if(dx!=0||dy!=0)AddGrip(layer,window,dx,dy);}
   return window;
  }
  internal static TextBox Field(string text,bool multi=false){return new TextBox{Text=text??"",Margin=new Thickness(0,5,0,12),AcceptsReturn=multi,TextWrapping=multi?TextWrapping.Wrap:TextWrapping.NoWrap};}
 }
 internal class Overlay : Window {
  internal Profile Current; internal bool Busy {get;private set;} internal bool Interacting {get{return Busy||g!=null||dockDrag;}} internal bool Preview;
  readonly Canvas board=new Canvas{ClipToBounds=false};
  readonly List<Rect> areas=new List<Rect>();
  string desktopKey; double desktopWidth,desktopHeight,dpiX=1,dpiY=1; int desktopLeft,desktopTop,desktopPixelWidth,desktopPixelHeight;
  readonly Action save,closePreview; readonly Action<Profile> editProfile;
  HashSet<string> lastVisible=new HashSet<string>();
  bool dockDrag,dockMoved; Point dockStart,dockOriginal; DateTime dockClick=DateTime.MinValue;
  Note reparentTarget;
  string focus; bool collapsed,finishing; IntPtr targetWindow;
  Gesture g; Point ghost,dock; bool dockValid; const double dockRadius=15;
  ContextMenu menu; TextBox editor; Note draft; ImageSource appIcon;
  readonly DispatcherTimer springTimer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(16)};
  readonly string[,] palette={{"#263F4C","#7EACBF"},{"#403B53","#A69BC9"},{"#30473D","#86B99C"},{"#493E35","#C2A581"}};
  class Gesture {internal Note n;internal Point start;internal bool child,moved,reparent;internal Dictionary<string,Point> original,visual;}
  internal Overlay(Action save,Action closePreview,Action<Profile> editProfile){
   this.save=save;this.closePreview=closePreview;this.editProfile=editProfile;WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;AllowsTransparency=true;Background=Brushes.Transparent;ShowActivated=false;ShowInTaskbar=false;Topmost=true;SizeToContent=SizeToContent.Manual;WindowStartupLocation=WindowStartupLocation.Manual;
   Content=board;springTimer.Tick+=(s,e)=>{if(g==null||g.child||!g.moved){springTimer.Stop();return;}if(SpringStep())Render();};
   SourceInitialized+=(s,e)=>{SetNoActivate(true);var source=HwndSource.FromHwnd(new WindowInteropHelper(this).Handle);if(source!=null)source.AddHook(WindowHook);};
   board.PreviewMouseWheel+=Wheel;
   board.PreviewMouseLeftButtonDown+=Down;board.PreviewMouseMove+=Move;board.PreviewMouseLeftButtonUp+=Up;
   board.LostMouseCapture+=(s,e)=>{if(g!=null)CancelGesture();if(dockDrag){dockDrag=false;UpdateDock();Render();}};board.PreviewMouseRightButtonUp+=Right;
   board.PreviewMouseUp+=(s,e)=>{if(e.ChangedButton==MouseButton.Middle&&!Interacting){var n=Hit(MousePoint(e));if(n!=null&&n.id!="root"&&!HitDock(MousePoint(e))){n.done=!n.done;Render();save();e.Handled=true;}}};
   Deactivated+=(s,e)=>{if(draft!=null&&!finishing)FinishDraft(true,false);};
  }
  void SetNoActivate(bool value){var h=new WindowInteropHelper(this).Handle;if(h==IntPtr.Zero)return;int style=Native.GetWindowLong(h,-20)|0x80;Native.SetWindowLong(h,-20,value?style|0x08000000:style&~0x08000000);}
  [StructLayout(LayoutKind.Sequential)] struct NativePoint {public int X,Y;}
  [StructLayout(LayoutKind.Sequential)] struct MinMaxInfo {public NativePoint reserved,maxSize,maxPosition,minTrack,maxTrack;}
  IntPtr WindowHook(IntPtr hwnd,int msg,IntPtr wp,IntPtr lp,ref bool handled){
   // WPF/Win32 must permit a window spanning the complete virtual desktop.
   if(msg==0x24&&desktopPixelWidth>0&&desktopPixelHeight>0){var mm=(MinMaxInfo)Marshal.PtrToStructure(lp,typeof(MinMaxInfo));mm.maxTrack.X=Math.Max(mm.maxTrack.X,desktopPixelWidth);mm.maxTrack.Y=Math.Max(mm.maxTrack.Y,desktopPixelHeight);Marshal.StructureToPtr(mm,lp,false);handled=true;}
   if(msg==0x020A&&((wp.ToInt64()&0x0008)!=0)&&!Busy&&g==null&&Current!=null){
    long pos=lp.ToInt64();var screen=new Point(unchecked((short)(pos&0xffff)),unchecked((short)((pos>>16)&0xffff)));
    int delta=unchecked((short)((wp.ToInt64()>>16)&0xffff));
    if(ResizeAt(board.PointFromScreen(screen),delta)){handled=true;return IntPtr.Zero;}
   }
   return IntPtr.Zero;
  }
  double Clamp(double x,double min,double max){return max<min?(min+max)/2:Math.Max(min,Math.Min(max,x));}
  Point ToBoard(Point p){return p;}
  Point MousePoint(MouseEventArgs e){return e.GetPosition(board);}
  Point InArea(Point p,double r,Rect a){return new Point(Clamp(p.X,a.Left+r,a.Right-r),Clamp(p.Y,a.Top+r,a.Bottom-r));}
  bool Covered(Point p,double r){
   // Adjacent monitors form one usable surface; do not jump at their seam.
   double left=p.X-r,right=p.X+r,top=p.Y-r,bottom=p.Y+r;
   var cuts=new List<double>{left,right};foreach(var a in areas){if(a.Left>left&&a.Left<right)cuts.Add(a.Left);if(a.Right>left&&a.Right<right)cuts.Add(a.Right);}cuts.Sort();
   for(int i=1;i<cuts.Count;i++){if(cuts[i]<=cuts[i-1])continue;double x=(cuts[i]+cuts[i-1])/2,y=top;
    foreach(var a in areas.Where(a=>a.Left<=x&&a.Right>=x).OrderBy(a=>a.Top)){if(a.Bottom<=y)continue;if(a.Top>y+.001)break;y=Math.Max(y,a.Bottom);if(y>=bottom-.001)break;}
    if(y<bottom-.001)return false;
   }return true;
  }
  Point Limit(Point p,double r){
   if(areas.Count==0||Covered(p,r))return p;
   Point best=p;double distance=Double.PositiveInfinity;
   foreach(var area in areas){var candidate=InArea(p,r,area);double d=(candidate-p).LengthSquared;if(d<distance){distance=d;best=candidate;}}
   return best;
  }
  Rect TargetArea(){
   if(areas.Count==0)return new Rect(0,0,Math.Max(1,desktopWidth),Math.Max(1,desktopHeight));
   var m=Native.Monitor(targetWindow).work;
   var point=new Point(((m.L+(double)m.R)/2-desktopLeft)/dpiX,((m.T+(double)m.B)/2-desktopTop)/dpiY);
   return areas.OrderBy(a=>(InArea(point,0,a)-point).LengthSquared).First();
  }
  bool KeepOnDesktop(){bool changed=false;if(Current==null)return false;
   foreach(var n in Current.nodes){var p=Limit(new Point(n.x,n.y),Radius(n)+4);if(Math.Abs(p.X-n.x)>.01||Math.Abs(p.Y-n.y)>.01){n.x=p.X;n.y=p.Y;changed=true;}}
   return changed;
  }
  bool ValidDimension(double n){return n>0&&!Double.IsInfinity(n)&&!Double.IsNaN(n);}
  internal bool RefreshDesktop(bool force=false){
   if(!IsVisible||Interacting)return false;
   var screens=Forms.Screen.AllScreens; if(screens.Length==0)return false;
   int l=screens.Min(a=>a.Bounds.Left),t=screens.Min(a=>a.Bounds.Top),r=screens.Max(a=>a.Bounds.Right),b=screens.Max(a=>a.Bounds.Bottom);
   var ps=PresentationSource.FromVisual(board);var matrix=ps==null?Matrix.Identity:ps.CompositionTarget.TransformToDevice;
   double dx=matrix.M11>0?matrix.M11:1,dy=matrix.M22>0?matrix.M22:1;
   string key=dx+":"+dy+":"+String.Join(";",screens.Select(a=>a.Bounds.ToString()+"/"+a.WorkingArea.ToString()).OrderBy(a=>a).ToArray());
   bool changed=desktopKey!=key;
   if(changed||force){
    desktopKey=key;desktopLeft=l;desktopTop=t;desktopPixelWidth=r-l;desktopPixelHeight=b-t;dpiX=dx;dpiY=dy;desktopWidth=(r-l)/dx;desktopHeight=(b-t)/dy;
    areas.Clear();foreach(var screen in screens){var a=screen.WorkingArea;areas.Add(new Rect((a.Left-l)/dx,(a.Top-t)/dy,a.Width/dx,a.Height/dy));}
    // Resize the WPF window itself, not only its HWND. No Viewbox or fixed canvas.
    Width=desktopWidth;Height=desktopHeight;Left=l/dx;Top=t/dy;
    var hwnd=new WindowInteropHelper(this).Handle;
    Native.SetWindowPos(hwnd,new IntPtr(-1),l,t,r-l,b-t,0x0010|0x0200);
    UpdateLayout();
    // A profile stores coordinates in DIPs relative to the virtual desktop.
    if(Current!=null){bool dirty=false;var a=TargetArea();
     bool legacy=!ValidDimension(Current.layoutWidth)||!ValidDimension(Current.layoutHeight);
     if(legacy){double oldScale=Math.Min(a.Width/1000.0,a.Height/660.0);foreach(var n in Current.nodes){n.x=a.Left+a.Width/2+(n.x-500)*oldScale;n.y=a.Top+a.Height/2+(n.y-330)*oldScale;}dirty=true;}
     else if(Math.Abs(Current.layoutWidth-desktopWidth)>.01||Math.Abs(Current.layoutHeight-desktopHeight)>.01){foreach(var n in Current.nodes){n.x=n.x/Current.layoutWidth*desktopWidth;n.y=n.y/Current.layoutHeight*desktopHeight;}dirty=true;}
     Current.layoutWidth=desktopWidth;Current.layoutHeight=desktopHeight;
     foreach(var n in Current.nodes){double radius=Radius(n);if(n.radius!=radius){n.radius=radius;dirty=true;}}
     if(KeepOnDesktop())dirty=true;if(dirty)save();
    }
    try{Native.RECT actual;Native.GetWindowRect(hwnd,out actual);File.WriteAllText(Path.Combine(Store.Dir,"overlay-layout.log"),String.Format("Virtual desktop px: {0},{1} {2}x{3}\r\nRequested WPF DIP: {4}x{5}\r\nActual WPF DIP: {6}x{7}\r\nCanvas DIP: {8}x{9}\r\nDPI scale: {10},{11}\r\nScreens: {12}\r\nActual HWND px: {13},{14} {15}x{16}\r\n",l,t,r-l,b-t,Width,Height,ActualWidth,ActualHeight,board.ActualWidth,board.ActualHeight,dx,dy,key,actual.L,actual.T,actual.R-actual.L,actual.B-actual.T));}catch{}
   }
   bool dockMoved=UpdateDock();if(changed||force||dockMoved)Render();return changed||force||dockMoved;
  }
  static ImageSource GetIcon(Profile p){return String.IsNullOrEmpty(p.exe)?null:RunningApps.Icon(p.exe);}
  bool UpdateDock(){
   bool old=dockValid;Point prev=dock;dockValid=false;
   if(!Preview&&targetWindow!=IntPtr.Zero&&IsVisible){
    Native.RECT r;if(Native.GetWindowRect(targetWindow,out r)){
     try{
      var ps=PresentationSource.FromVisual(board);double dpi=ps==null?1:ps.CompositionTarget.TransformToDevice.M11;
      Native.RECT buttons;bool hasButtons=Native.CaptionBounds(targetWindow,r,out buttons);
      double x=hasButtons?r.L+buttons.L-20*dpi:r.R-3*46*dpi-20*dpi;
      double y=hasButtons?r.T+(buttons.T+buttons.B)/2.0:r.T+20*dpi;
      var p=board.PointFromScreen(new Point(x,y));
      dock=Limit(p+new Vector(Current.dockX,Current.dockY),dockRadius+2);dockValid=true;
     }catch(InvalidOperationException){}
    }
   }
   return old!=dockValid||(dockValid&&(prev-dock).Length>.5);
  }
  internal void Present(Profile p,IntPtr target,bool preview){
   if(Interacting)return;
   bool reset=Current!=p||targetWindow!=target||Preview!=preview||!IsVisible;
   Preview=preview;targetWindow=target;
   if(Current!=p){CancelGesture();Current=p;appIcon=GetIcon(p);}
   if(reset){CancelGesture();lastVisible.Clear();dockClick=DateTime.MinValue;focus=null;collapsed=!preview;}
   if(!IsVisible){Width=Math.Max(1,SystemParameters.VirtualScreenWidth);Height=Math.Max(1,SystemParameters.VirtualScreenHeight);Left=SystemParameters.VirtualScreenLeft;Top=SystemParameters.VirtualScreenTop;Show();}
   RefreshDesktop(reset);
  }
  internal void Conceal(){if(Interacting)return;CancelGesture();if(IsVisible)Hide();dockValid=false;}
  Note Get(string id){return Current.nodes.FirstOrDefault(n=>n.id==id);}
  List<Note> Branch(string id){var list=new List<Note>();var q=new Queue<string>();q.Enqueue(id);while(q.Count>0){string a=q.Dequeue();var n=Get(a);if(n==null)continue;list.Add(n);foreach(var c in Current.nodes.Where(v=>v.parent==a))q.Enqueue(c.id);}return list;}
  HashSet<string> Visible(){if(collapsed)return Preview?new HashSet<string>{"root"}:new HashSet<string>();if(focus==null||Get(focus)==null)return new HashSet<string>(Current.nodes.Select(n=>n.id));var s=new HashSet<string>(Branch(focus).Select(n=>n.id));for(var n=Get(focus);n!=null;n=Get(n.parent))s.Add(n.id);return s;}
  double DefaultRadius(Note n){return n.id=="root"?40:n.parent=="root"?32:26;}
  double MaxRadius(){return areas.Count==0?180:Math.Max(16,Math.Min(180,areas.Min(a=>Math.Min(a.Width,a.Height))/2-5));}
  double Radius(Note n){return Clamp(n.radius>0?n.radius:DefaultRadius(n),16,MaxRadius());}
  double Font(Note n){return Clamp(Radius(n)*.36,9,36);}
  double ChildRadius(Note n){return n.id=="root"?32:26;}
  bool ResizeAt(Point p,int delta){
   if(Busy||g!=null||Current==null||HitDock(p))return false;var n=Hit(p);if(n==null)return false;
   n.radius=Clamp(Radius(n)*Math.Pow(1.12,delta/120.0),16,MaxRadius());
   var position=Limit(new Point(n.x,n.y),n.radius+4);n.x=position.X;n.y=position.Y;
   Render();save();return true;
  }
  void Wheel(object s,MouseWheelEventArgs e){if((Keyboard.Modifiers&ModifierKeys.Control)!=0&&ResizeAt(MousePoint(e),e.Delta))e.Handled=true;}
  int BranchColor(Note n){while(n.parent!=null&&n.parent!="root")n=Get(n.parent);var roots=Current.nodes.Where(x=>x.parent=="root").ToList();return Math.Max(0,roots.IndexOf(n))%4;}
  void Place(UIElement e,Point p,double r){Canvas.SetLeft(e,p.X-r);Canvas.SetTop(e,p.Y-r);board.Children.Add(e);}
  string NoteColor(Note n){return n.done?"#79BA99":n.state=="important"?"#E89185":n.state=="doing"?"#E4BD70":n.id=="root"?"#8FD5CD":palette[BranchColor(n),1];}
  string NoteFill(Note n){return n.done?"#243C31":n.state=="important"?"#503535":n.state=="doing"?"#51442C":palette[BranchColor(n),0];}
  Dictionary<string,double> ProgressValues(){var total=new Dictionary<string,int>();var done=new Dictionary<string,int>();var map=Current.nodes.ToDictionary(n=>n.id);foreach(var n in Current.nodes){for(var a=n.parent;a!=null;){if(!total.ContainsKey(a)){total[a]=0;done[a]=0;}total[a]++;if(n.done)done[a]++;Note parent;a=map.TryGetValue(a,out parent)?parent.parent:null;}}return total.ToDictionary(a=>a.Key,a=>(double)done[a.Key]/a.Value);}
  void Progress(Grid grid,double fraction,double r){if(fraction<=0)return;double rr=r-2;var path=new System.Windows.Shapes.Path{Stroke=Ui.B("#9CE3BC"),StrokeThickness=2.5,StrokeStartLineCap=PenLineCap.Round,StrokeEndLineCap=PenLineCap.Round,IsHitTestVisible=false};if(fraction>=1){grid.Children.Add(new Ellipse{Width=2*rr,Height=2*rr,Stroke=path.Stroke,StrokeThickness=2.5,IsHitTestVisible=false});return;}double angle=fraction*2*Math.PI;var figure=new PathFigure{StartPoint=new Point(r,r-rr)};figure.Segments.Add(new ArcSegment(new Point(r+rr*Math.Sin(angle),r-rr*Math.Cos(angle)),new Size(rr,rr),0,fraction>.5,SweepDirection.Clockwise,true));var geometry=new PathGeometry();geometry.Figures.Add(figure);path.Data=geometry;grid.Children.Add(path);}
  void AnimatePosition(FrameworkElement el,Point from,Point to,double radius,bool exiting){var ease=new QuadraticEase{EasingMode=EasingMode.EaseOut};var duration=new Duration(TimeSpan.FromMilliseconds(220));el.BeginAnimation(Canvas.LeftProperty,new DoubleAnimation(from.X-radius,to.X-radius,duration){EasingFunction=ease});el.BeginAnimation(Canvas.TopProperty,new DoubleAnimation(from.Y-radius,to.Y-radius,duration){EasingFunction=ease});el.BeginAnimation(OpacityProperty,new DoubleAnimation(exiting?1:0,exiting?0:1,duration){EasingFunction=ease});if(exiting){el.IsHitTestVisible=false;var a=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(240)};a.Tick+=(s,e)=>{a.Stop();board.Children.Remove(el);};a.Start();}}
  Point Position(Note n){Point p;if(g!=null&&g.visual!=null&&g.visual.TryGetValue(n.id,out p))return p;return new Point(n.x,n.y);}
  Point Anchor(Note n,HashSet<string> retained){for(var a=Get(n.parent);a!=null;a=Get(a.parent))if(retained.Contains(a.id))return Position(a);return dockValid?dock:Position(Get("root"));}
  void AnimateLine(Line line,Point fromA,Point fromB,Point toA,Point toB,bool leaving){var duration=new Duration(TimeSpan.FromMilliseconds(220));var ease=new QuadraticEase{EasingMode=EasingMode.EaseOut};line.BeginAnimation(Line.X1Property,new DoubleAnimation(fromA.X,toA.X,duration){EasingFunction=ease});line.BeginAnimation(Line.Y1Property,new DoubleAnimation(fromA.Y,toA.Y,duration){EasingFunction=ease});line.BeginAnimation(Line.X2Property,new DoubleAnimation(fromB.X,toB.X,duration){EasingFunction=ease});line.BeginAnimation(Line.Y2Property,new DoubleAnimation(fromB.Y,toB.Y,duration){EasingFunction=ease});line.BeginAnimation(OpacityProperty,new DoubleAnimation(leaving?line.Opacity:0,leaving?0:line.Opacity,duration){EasingFunction=ease});if(leaving){var timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(240)};timer.Tick+=(s,e)=>{timer.Stop();board.Children.Remove(line);};timer.Start();}}
  void DrawDock(){
   if(!dockValid)return;double r=dockRadius;var grid=new Grid{Width=2*r,Height=2*r,Cursor=Cursors.Hand};
   int pending=Current.nodes.Count(n=>n.id!="root"&&!n.done);bool important=Current.nodes.Any(n=>n.id!="root"&&!n.done&&n.state=="important");
   string tone=important?"#E89185":pending==0?(Current.nodes.Count>1?"#79BA99":"#71838C"):"#8FD5CD";
   grid.Children.Add(new Ellipse{Fill=Ui.B("#E6223038"),Stroke=Ui.B(tone),StrokeThickness=1.5});
   var shortNotes=Current.nodes.Where(n=>n.id!="root"&&!n.done).OrderByDescending(n=>n.state=="important").Take(6).Select(n=>n.text).ToArray();grid.ToolTip=pending==0?L.T("no_open_notes"):String.Join("\n",shortNotes)+(pending>6?"\n… +"+(pending-6):"");
   if(appIcon!=null)grid.Children.Add(new Image{Source=appIcon,Width=1.33*r,Height=1.33*r,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,IsHitTestVisible=false});
   else grid.Children.Add(new Ellipse{Width=r*.76,Height=r*.76,Fill=Ui.B("#8FD5CD"),IsHitTestVisible=false});
   if(pending>0){var count=new Border{Background=Ui.B(tone),CornerRadius=new CornerRadius(8),HorizontalAlignment=HorizontalAlignment.Right,VerticalAlignment=VerticalAlignment.Top,Padding=new Thickness(3,0,3,0),Margin=new Thickness(0,-3,-5,0),IsHitTestVisible=false,Child=new TextBlock{Text=pending>99?"99+":pending.ToString(),Foreground=Ui.B("#17242B"),FontSize=9,FontWeight=FontWeights.Bold}};grid.Children.Add(count);}
   Place(grid,dock,r);
  }
  internal void Render(bool animate=false){
   if(draft!=null&&editor!=null)return;
   board.Children.Clear();if(Current==null)return;var vis=Visible();var before=lastVisible;lastVisible=new HashSet<string>(vis);
   var draw=new HashSet<string>(vis);if(animate)draw.UnionWith(before);var progress=ProgressValues();
   foreach(var n in Current.nodes.Where(n=>n.parent!=null&&draw.Contains(n.id)&&draw.Contains(n.parent))){var parent=Get(n.parent);var a=Position(parent);var b=Position(n);var line=new Line{X1=a.X,Y1=a.Y,X2=b.X,Y2=b.Y,Stroke=Ui.B(NoteColor(n)),StrokeThickness=1.5,Opacity=n.done ? .28 : .65,IsHitTestVisible=false};board.Children.Add(line);if(animate&&before.Contains(n.id)!=vis.Contains(n.id)){bool leaving=!vis.Contains(n.id);var retained=leaving?vis:before;var aa=retained.Contains(parent.id)?a:Anchor(parent,retained);var bb=Anchor(n,retained);AnimateLine(line,leaving?a:aa,leaving?b:bb,leaving?aa:a,leaving?bb:b,leaving);}}
   foreach(var n in Current.nodes.Where(n=>draw.Contains(n.id))){
    double r=Radius(n);bool root=n.id=="root";int c=BranchColor(n);var color=Ui.B(NoteColor(n));var p=ToBoard(Position(n));
    if(vis.Contains(n.id)&&(!animate||before.Contains(n.id)))Place(new Ellipse{Width=2*r+8,Height=2*r+8,Stroke=color,StrokeThickness=1,Opacity=.20,IsHitTestVisible=false},p,r+4);
    var grid=new Grid{Width=2*r,Height=2*r,Tag=n,Cursor=Cursors.Hand};
    grid.Children.Add(new Ellipse{Stroke=color,StrokeThickness=focus==n.id||reparentTarget==n?2.5:1.4,Fill=root?new RadialGradientBrush((Color)ColorConverter.ConvertFromString("#3D6269"),(Color)ColorConverter.ConvertFromString("#223C42")):Ui.B(NoteFill(n)),Opacity=n.done ? .70 : .95});
    if(n==draft){
     editor=new TextBox{Text="",FontSize=Font(n),Foreground=Ui.B("#EDF3F5"),Background=Brushes.Transparent,BorderThickness=new Thickness(0),Padding=new Thickness(0),CaretBrush=Brushes.White,TextAlignment=TextAlignment.Center,TextWrapping=TextWrapping.Wrap,AcceptsReturn=false,MaxLength=180,MinHeight=16,Width=r*1.65,MaxHeight=r*1.45,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,FocusVisualStyle=null,VerticalScrollBarVisibility=ScrollBarVisibility.Hidden};
     editor.PreviewKeyDown+=(s,e)=>{if(e.Key==Key.Enter||e.Key==Key.Escape){e.Handled=true;FinishDraft(e.Key==Key.Enter,true);}};
     grid.Children.Add(editor);
    }else grid.Children.Add(new TextBlock{Text=n.text,FontSize=Font(n),Foreground=Ui.B(n.done?"#9EBBB1":"#EDF3F5"),TextAlignment=TextAlignment.Center,TextWrapping=TextWrapping.Wrap,TextTrimming=TextTrimming.CharacterEllipsis,TextDecorations=n.done?TextDecorations.Strikethrough:null,Width=r*1.65,MaxHeight=r*1.45,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,IsHitTestVisible=false});
    double fraction;if(progress.TryGetValue(n.id,out fraction))Progress(grid,fraction,r);Place(grid,p,r);
    if(animate&&before.Contains(n.id)!=vis.Contains(n.id)){bool leaving=!vis.Contains(n.id);Point anchor=Anchor(n,leaving?vis:before);AnimatePosition(grid,leaving?p:anchor,leaving?anchor:p,r,leaving);}
   }
   if(g!=null&&g.child&&g.moved){board.Children.Add(new Line{X1=g.n.x,Y1=g.n.y,X2=ghost.X,Y2=ghost.Y,Stroke=Ui.B("#A8E8D8"),StrokeThickness=1.5,StrokeDashArray=new DoubleCollection{4,5},IsHitTestVisible=false});double r=ChildRadius(g.n);Place(new Ellipse{Width=2*r,Height=2*r,Fill=Ui.B("#407BC9B7"),Stroke=Ui.B("#A8E8D8"),StrokeDashArray=new DoubleCollection{4,5},IsHitTestVisible=false},ToBoard(ghost),r);}
   DrawDock();
  }
  bool HitDock(Point p){return dockValid&&(ToBoard(p)-dock).Length<=dockRadius;}
  Note Hit(Point p){if(Current==null)return null;var vis=Visible();return Current.nodes.LastOrDefault(n=>vis.Contains(n.id)&&(new Point(n.x,n.y)-p).Length<=Radius(n));}
  void Toggle(){collapsed=!collapsed;focus=null;Render(true);}
  void Down(object s,MouseButtonEventArgs e){
   if(draft!=null){if(editor!=null&&editor.IsMouseOver)return;FinishDraft(true,true);e.Handled=true;return;}
   if(Busy||g!=null)return;var p=MousePoint(e);
   if(HitDock(p)){dockDrag=true;dockMoved=false;dockStart=p;dockOriginal=dock;Mouse.Capture(board);e.Handled=true;return;}
   var n=Hit(p);if(n==null)return;
   g=new Gesture{n=n,start=p,reparent=n.id!="root"&&(Keyboard.Modifiers&ModifierKeys.Shift)!=0,child=(Keyboard.Modifiers&ModifierKeys.Shift)==0&&(new Point(n.x,n.y)-p).Length>=Radius(n)-Math.Min(10,Radius(n)*.24),original=Branch(n.id).ToDictionary(a=>a.id,a=>new Point(a.x,a.y))};Mouse.Capture(board);e.Handled=true;
  }
  bool SpringStep(){if(g==null||g.visual==null)return false;bool changed=false;foreach(var id in g.original.Keys){var n=Get(id);var p=g.visual[id];var target=new Point(n.x,n.y);var d=target-p;if(d.Length>.2){g.visual[id]=id==g.n.id?target:p+d*.42;changed=true;}else g.visual[id]=target;}return changed;}
  void Move(object s,MouseEventArgs e){
   if(dockDrag){var pos=MousePoint(e);var delta=pos-dockStart;if(delta.Length>=5)dockMoved=true;if(dockMoved){dock=Limit(dockOriginal+delta,dockRadius+2);Render();}return;}
   if(g==null)return;var p=MousePoint(e);var d=p-g.start;if(!g.moved&&d.Length<8)return;g.moved=true;
   if(g.child)ghost=Limit(p,ChildRadius(g.n)+4);
   else{if(g.reparent){reparentTarget=Current.nodes.LastOrDefault(n=>!g.original.ContainsKey(n.id)&&Visible().Contains(n.id)&&(new Point(n.x,n.y)-p).Length<=Radius(n));}var start=g.original[g.n.id];var end=Limit(start+d,Radius(g.n)+4);var delta=end-start;foreach(var a in g.original){var n=Get(a.Key);n.x=a.Value.X+delta.X;n.y=a.Value.Y+delta.Y;}if(Current.nodes.Count<=150){if(g.visual==null)g.visual=new Dictionary<string,Point>(g.original);SpringStep();if(!springTimer.IsEnabled)springTimer.Start();}}
   Render();
  }
  void Up(object s,MouseButtonEventArgs e){
   if(dockDrag){dockDrag=false;board.ReleaseMouseCapture();e.Handled=true;if(dockMoved){var delta=dock-dockOriginal;Current.dockX+=delta.X;Current.dockY+=delta.Y;dockClick=DateTime.MinValue;save();}else{var now=DateTime.UtcNow;if((now-dockClick).TotalMilliseconds<=Forms.SystemInformation.DoubleClickTime){dockClick=DateTime.MinValue;QuickNote();}else{dockClick=now;Toggle();}}return;}
   if(g==null)return;var p=MousePoint(e);var a=g;g=null;springTimer.Stop();board.ReleaseMouseCapture();e.Handled=true;
   if(!a.moved){if(a.n.id=="root"){if(focus!=null){focus=null;collapsed=false;}else collapsed=!collapsed;}else{collapsed=false;focus=focus==a.n.id?null:a.n.id;}Render(true);return;}
   if(!a.child){if(a.reparent){var parent=reparentTarget;reparentTarget=null;if(parent==null){foreach(var x in a.original){var old=Get(x.Key);old.x=x.Value.X;old.y=x.Value.Y;}Render();return;}a.n.parent=parent.id;var desired=FreePosition(parent,Radius(a.n),a.original.Keys);var shift=desired-new Point(a.n.x,a.n.y);foreach(var x in a.original){var movedNote=Get(x.Key);movedNote.x+=shift.X;movedNote.y+=shift.Y;}focus=null;}else{var old=new Point(a.n.x,a.n.y);Nudge(a.n,a.original.Keys);var correction=new Point(a.n.x,a.n.y)-old;foreach(var id in a.original.Keys.Where(id=>id!=a.n.id)){var child=Get(id);child.x+=correction.X;child.y+=correction.Y;}Snap(a.n,a.original.Keys);}KeepOnDesktop();Render();save();return;}
   p=Limit(p,ChildRadius(a.n)+4);if((p-new Point(a.n.x,a.n.y)).Length<Radius(a.n)+ChildRadius(a.n)*.6){Render();return;}
   if(Current.nodes.Count>=1500){Render();return;}var n=new Note{id=Guid.NewGuid().ToString("N"),parent=a.n.id,text="",x=p.X,y=p.Y,radius=ChildRadius(a.n)};Current.nodes.Add(n);collapsed=false;if(focus!=null&&!Branch(focus).Contains(n))focus=a.n.id=="root"?null:a.n.id;
   BeginDraft(n);
  }
  Point FreePosition(Note parent,double radius,IEnumerable<string> ignored=null){var skip=new HashSet<string>(ignored??Enumerable.Empty<string>());var origin=new Point(parent.x,parent.y);Point best=Limit(origin+new Vector(Radius(parent)+radius+16,0),radius+4);double score=Double.PositiveInfinity;for(int ring=0;ring<5;ring++)for(int i=0;i<16;i++){double angle=i*Math.PI/8;double distance=Radius(parent)+radius+16+ring*(radius+12);var p=Limit(origin+new Vector(Math.Cos(angle)*distance,Math.Sin(angle)*distance),radius+4);double overlap=Current.nodes.Where(n=>!skip.Contains(n.id)).Sum(n=>Math.Max(0,Radius(n)+radius+8-(new Point(n.x,n.y)-p).Length));double cost=overlap*100+distance;if(cost<score){score=cost;best=p;}}return best;}
  void Snap(Note n,IEnumerable<string> ids){var p=new Point(n.x,n.y);double r=Radius(n)+4;var area=areas.OrderBy(a=>(InArea(p,0,a)-p).LengthSquared).FirstOrDefault();if(area.IsEmpty||area.Width<=0)return;double x=p.X,y=p.Y;if(Math.Abs(x-area.Left-r)<9)x=area.Left+r;else if(Math.Abs(x-area.Right+r)<9)x=area.Right-r;if(Math.Abs(y-area.Top-r)<9)y=area.Top+r;else if(Math.Abs(y-area.Bottom+r)<9)y=area.Bottom-r;var d=new Point(x,y)-p;foreach(var id in ids){var a=Get(id);a.x+=d.X;a.y+=d.Y;}}
  void Nudge(Note n,IEnumerable<string> ignored=null){var skip=new HashSet<string>(ignored??Enumerable.Empty<string>());var visible=Visible();for(int i=0;i<4;i++){Vector delta=new Vector();var p=new Point(n.x,n.y);foreach(var a in Current.nodes.Where(a=>a!=n&&!skip.Contains(a.id)&&visible.Contains(a.id))){var v=p-new Point(a.x,a.y);double d=v.Length,overlap=Radius(n)+Radius(a)+5-d;if(overlap>0){if(d<.1)v=new Vector(1,0);else v.Normalize();delta+=v*Math.Min(10,overlap*.5);}}if(delta.Length<.2)break;var q=Limit(p+delta,Radius(n)+4);n.x=q.X;n.y=q.Y;}}
  internal void QuickNote(){if(Interacting||Current==null||Current.nodes.Count>=1500)return;collapsed=false;focus=null;var root=Get("root");double radius=ChildRadius(root);var p=FreePosition(root,radius);var n=new Note{id=Guid.NewGuid().ToString("N"),parent=root.id,text="",x=p.X,y=p.Y,radius=radius};Current.nodes.Add(n);BeginDraft(n);}

  void CancelGesture(){var a=g;g=null;springTimer.Stop();reparentTarget=null;if(a!=null){if(!a.child&&Current!=null)foreach(var x in a.original){var n=Get(x.Key);if(n!=null){n.x=x.Value.X;n.y=x.Value.Y;}}if(board.IsMouseCaptured)board.ReleaseMouseCapture();Render();}}
  void BeginDraft(Note n){
   draft=n;Busy=true;Render();SetNoActivate(false);if(!Activate())Native.SetForegroundWindow(new WindowInteropHelper(this).Handle);
   if(editor!=null){editor.Focus();Keyboard.Focus(editor);}
  }
  void FinishDraft(bool accept,bool restoreTarget){
   if(draft==null||finishing)return;finishing=true;
   var n=draft;string text=editor==null?"":editor.Text.Trim();bool keep=accept&&text.Length>0;
   draft=null;editor=null;
   if(keep){n.text=text;Nudge(n);}else Current.nodes.Remove(n);
   SetNoActivate(true);Busy=false;UpdateDock();Render();
   if(restoreTarget&&!Preview&&targetWindow!=IntPtr.Zero&&Native.GetForegroundWindow()==new WindowInteropHelper(this).Handle)Native.SetForegroundWindow(targetWindow);
   finishing=false;if(keep)save();
  }
  void FitTree(){
   if(Current==null)return;var a=Current.nodes;var area=TargetArea();double pad=a.Max(n=>Radius(n))+4;double minx=a.Min(n=>n.x),maxx=a.Max(n=>n.x),miny=a.Min(n=>n.y),maxy=a.Max(n=>n.y);
   double k=Math.Min(1,Math.Min(Math.Max(1,area.Width-2*pad)/Math.Max(1,maxx-minx),Math.Max(1,area.Height-2*pad)/Math.Max(1,maxy-miny)));
   foreach(var n in a){n.x=area.Left+area.Width/2+(n.x-(minx+maxx)/2)*k;n.y=area.Top+area.Height/2+(n.y-(miny+maxy)/2)*k;}
   KeepOnDesktop();collapsed=false;focus=null;Render();save();
  }
  void Right(object s,MouseButtonEventArgs e){
   if(Busy)return;var p=MousePoint(e);bool onDock=HitDock(p);var n=onDock?Get("root"):Hit(p);if(n==null)return;
   e.Handled=true;Busy=true;menu=new ContextMenu();
   if(onDock){AddMenu(L.T("new_note"),QuickNote);AddMenu(L.T("profile_settings"),()=>editProfile(Current));AddMenu(L.T("reset_dock"),()=>{Current.dockX=Current.dockY=0;UpdateDock();Render();save();});}
   if(n.id!="root"){
    AddMenu(n.done?L.T("reopen"):L.T("mark_done"),()=>{n.done=!n.done;Render();save();});
    AddMenu(L.T("normal"),()=>{n.state=null;n.done=false;Render();save();});AddMenu(L.T("important"),()=>{n.state="important";n.done=false;Render();save();});AddMenu(L.T("in_progress"),()=>{n.state="doing";n.done=false;Render();save();});
    AddMenu(L.T("delete"),()=>{var ids=new HashSet<string>(Branch(n.id).Select(x=>x.id));if(ids.Count>1){Busy=true;try{if(MessageBox.Show(L.T("delete_branch"),"Bubbl",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;}finally{Busy=false;}}Current.nodes.RemoveAll(x=>ids.Contains(x.id));focus=null;Render();save();});
   }
   AddMenu(L.T("fit_tree"),FitTree);if(Preview)AddMenu(L.T("exit_demo"),closePreview);
   menu.Placement=System.Windows.Controls.Primitives.PlacementMode.MousePoint;menu.PlacementTarget=board;menu.Closed+=(a,b)=>{Busy=false;};menu.IsOpen=true;
  }
  void AddMenu(string title,Action a){var item=new MenuItem{Header=title};item.Click+=(s,e)=>Dispatcher.BeginInvoke(a,DispatcherPriority.Background);menu.Items.Add(item);}
 }
 internal class Controller {
  readonly Application app; readonly Database db; readonly Overlay overlay; readonly Window manager; readonly ListBox list,runningList; readonly TextBlock runningStatus,notesTitle,notesSummary; readonly TreeView notesTree; readonly Button addRunning; readonly TextBox searchBox,newNote; readonly Button noteFilter; int filterIndex; readonly ColumnDefinition runningGap,runningColumn; readonly DockPanel runningPane; bool refreshingSaved; bool hotkeyRegistered; Profile recentProfile; readonly DispatcherTimer runningTimer;
  readonly Dictionary<string,RunningApp> runningMetadata=new Dictionary<string,RunningApp>(StringComparer.OrdinalIgnoreCase); string runningSignature;
  readonly Forms.NotifyIcon tray; readonly System.Drawing.Icon customTrayIcon; readonly DispatcherTimer timer; bool preview, exiting; IntPtr lastTarget; uint self=(uint)Process.GetCurrentProcess().Id; uint cachedPid; string cachedPath; DateTime cachedAt;
  internal Controller(Application app){this.app=app;db=Store.Load();overlay=new Overlay(Save,()=>{preview=false;overlayHide();ShowManager();},p=>{ShowManager();SelectProfile(p);EditProfile();});
   var main=new DockPanel{Margin=new Thickness(24,22,24,14)};var brandIcon=RunningApps.Icon(Process.GetCurrentProcess().MainModule.FileName);
   bool startMinimized=Store.ReadStartMinimized(Store.StartMinimizedFile);
   var footer=new StackPanel();footer.Children.Add(new Border{Height=1,Background=Ui.B("#30404A"),Margin=new Thickness(0,0,0,12)});var actions=new WrapPanel();actions.Children.Add(Ui.Btn(L.T("select_exe"),Add));actions.Children.Add(Ui.Btn(L.T("launch"),Launch));actions.Children.Add(Ui.Btn("Import JSON",Import));actions.Children.Add(Ui.Btn("Export JSON",Export));actions.Children.Add(Ui.Btn(L.T("profile_settings"),EditProfile));actions.Children.Add(Ui.Btn(L.T("delete"),Remove));actions.Children.Add(Ui.Btn(L.T("demo"),Demo));actions.Children.Add(Ui.Btn(L.T("hide_tray"),()=>manager.Hide()));actions.Children.Add(Ui.Btn("Jazyk / Language",EditLanguage));footer.Children.Add(actions);
   var startupOptions=new WrapPanel();var startup=new CheckBox{Content=L.T("start_windows"),Foreground=Ui.B("#CBD8DD"),Margin=new Thickness(0,5,18,8),IsChecked=StartupEnabled()};startup.Click+=(s,e)=>{try{SetStartup(startup.IsChecked==true);}catch(Exception ex){MessageBox.Show(ex.Message,"Bubbl");startup.IsChecked=StartupEnabled();}};startupOptions.Children.Add(startup);
   var hideOnStartup=new CheckBox{Content=L.T("start_minimized"),Foreground=Ui.B("#CBD8DD"),Margin=new Thickness(0,5,0,8),IsChecked=startMinimized};
   hideOnStartup.Click+=(s,e)=>{try{Store.SaveStartMinimized(Store.StartMinimizedFile,hideOnStartup.IsChecked==true);}catch(Exception ex){hideOnStartup.IsChecked=Store.ReadStartMinimized(Store.StartMinimizedFile);MessageBox.Show(L.T("save_error")+ex.Message,"Bubbl");}};
   startupOptions.Children.Add(hideOnStartup);footer.Children.Add(startupOptions);footer.Children.Add(Ui.Muted(L.T("overlay_hint"),11));DockPanel.SetDock(footer,Dock.Bottom);main.Children.Add(footer);
   var tools=new DockPanel{Margin=new Thickness(0,0,0,14)};var showRunning=Ui.Btn(L.T("open_apps"),ToggleRunning);DockPanel.SetDock(showRunning,Dock.Right);tools.Children.Add(showRunning);searchBox=Ui.Field("");searchBox.Margin=new Thickness(0,0,8,0);searchBox.ToolTip=L.T("search_hint");var searchLabel=Ui.Muted(L.T("search"),12);searchLabel.VerticalAlignment=VerticalAlignment.Center;searchLabel.Margin=new Thickness(0,0,8,0);DockPanel.SetDock(searchLabel,Dock.Left);tools.Children.Add(searchLabel);tools.Children.Add(searchBox);DockPanel.SetDock(tools,Dock.Top);main.Children.Add(tools);
   var columns=new Grid{Margin=new Thickness(0,0,0,14)};columns.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});columns.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(18)});columns.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1.15,GridUnitType.Star)});runningGap=new ColumnDefinition{Width=new GridLength(18)};runningColumn=new ColumnDefinition{Width=new GridLength(1.15,GridUnitType.Star)};columns.ColumnDefinitions.Add(runningGap);columns.ColumnDefinitions.Add(runningColumn);
   var savedPanel=new DockPanel();var savedHead=Ui.Heading(L.T("my_apps"));savedHead.Margin=new Thickness(0,0,0,9);DockPanel.SetDock(savedHead,Dock.Top);savedPanel.Children.Add(savedHead);
   list=new ListBox{Foreground=Ui.B("#E3F0F0")};ScrollViewer.SetHorizontalScrollBarVisibility(list,ScrollBarVisibility.Disabled);list.MouseDoubleClick+=(s,e)=>{var source=e.OriginalSource as DependencyObject;if(source!=null&&ItemsControl.ContainerFromElement(list,source) is ListBoxItem)Launch();};savedPanel.Children.Add(list);columns.Children.Add(savedPanel);
   var notesPanel=new DockPanel();Grid.SetColumn(notesPanel,2);columns.Children.Add(notesPanel);
   notesTitle=Ui.Heading(L.T("notes"));notesTitle.Margin=new Thickness(0,0,0,6);DockPanel.SetDock(notesTitle,Dock.Top);notesPanel.Children.Add(notesTitle);
   notesSummary=Ui.Muted(L.T("select_app"));notesSummary.Margin=new Thickness(0,0,0,8);DockPanel.SetDock(notesSummary,Dock.Top);notesPanel.Children.Add(notesSummary);
   var filters=new WrapPanel{Margin=new Thickness(0,0,0,8)};noteFilter=Ui.Btn(L.T("filter_all"),CycleFilter);noteFilter.ToolTip=L.T("filter_hint");filters.Children.Add(noteFilter);DockPanel.SetDock(filters,Dock.Top);notesPanel.Children.Add(filters);
   var addRow=new DockPanel{Margin=new Thickness(0,6,0,0)};var addLabel=Ui.Muted(L.T("new_note_enter"),11);DockPanel.SetDock(addLabel,Dock.Top);addRow.Children.Add(addLabel);newNote=Ui.Field("");newNote.Margin=new Thickness(0,4,0,0);newNote.MaxLength=180;addRow.Children.Add(newNote);DockPanel.SetDock(addRow,Dock.Bottom);notesPanel.Children.Add(addRow);newNote.PreviewKeyDown+=(s,e)=>{if(e.Key==Key.Enter){AddManagerNote();e.Handled=true;}};
   notesTree=new TreeView{Foreground=Ui.B("#E3F0F0")};ScrollViewer.SetHorizontalScrollBarVisibility(notesTree,ScrollBarVisibility.Auto);notesPanel.Children.Add(notesTree);
   list.SelectionChanged+=(s,e)=>{if(!refreshingSaved)RefreshNotes();};
   var runningPanel=new DockPanel();runningPane=runningPanel;Grid.SetColumn(runningPanel,4);columns.Children.Add(runningPanel);
   var runningHead=Ui.Heading(L.T("open_apps"));runningHead.Margin=new Thickness(0,0,0,6);DockPanel.SetDock(runningHead,Dock.Top);runningPanel.Children.Add(runningHead);
   var runningHint=Ui.Muted(L.T("add_hint"));runningHint.Margin=new Thickness(0,0,0,8);DockPanel.SetDock(runningHint,Dock.Top);runningPanel.Children.Add(runningHint);
   var runningFooter=new StackPanel{Margin=new Thickness(0,8,0,0)};var runningActions=new WrapPanel();addRunning=Ui.Btn(L.T("add_selected"),AddRunning);addRunning.IsEnabled=false;runningActions.Children.Add(addRunning);runningActions.Children.Add(Ui.Btn(L.T("refresh"),()=>RefreshRunning(true)));runningFooter.Children.Add(runningActions);runningStatus=Ui.Muted(L.T("loading_windows"),11);runningFooter.Children.Add(runningStatus);DockPanel.SetDock(runningFooter,Dock.Bottom);runningPanel.Children.Add(runningFooter);
   runningList=new ListBox{Foreground=Ui.B("#E3F0F0")};
   ScrollViewer.SetHorizontalScrollBarVisibility(runningList,ScrollBarVisibility.Disabled);runningList.SelectionChanged+=(s,e)=>UpdateRunningButton();runningList.MouseDoubleClick+=(s,e)=>{var source=e.OriginalSource as DependencyObject;if(source!=null&&ItemsControl.ContainerFromElement(runningList,source) is ListBoxItem)AddRunning();};runningPanel.Children.Add(runningList);main.Children.Add(columns);
   manager=Ui.Dialog(L.T("dashboard_title"),main,Math.Min(1110,SystemParameters.WorkArea.Width),Math.Min(660,SystemParameters.WorkArea.Height),true,brandIcon);manager.MinWidth=Math.Min(760,SystemParameters.WorkArea.Width);manager.MinHeight=Math.Min(500,SystemParameters.WorkArea.Height);if(brandIcon!=null)manager.Icon=brandIcon;manager.Closing+=(s,e)=>{if(!exiting){e.Cancel=true;manager.Hide();}};
   try{customTrayIcon=System.Drawing.Icon.ExtractAssociatedIcon(Process.GetCurrentProcess().MainModule.FileName);}catch{}tray=new Forms.NotifyIcon{Icon=customTrayIcon??System.Drawing.SystemIcons.Application,Text="Bubbl",Visible=true};var menu=new Forms.ContextMenuStrip();menu.Items.Add(L.T("open_dashboard"),null,(s,e)=>ShowManager());menu.Items.Add(L.T("demo"),null,(s,e)=>Demo());menu.Items.Add(L.T("hide_demo"),null,(s,e)=>{preview=false;overlayHide();});menu.Items.Add(L.T("quit"),null,(s,e)=>Exit());tray.ContextMenuStrip=menu;tray.DoubleClick+=(s,e)=>ShowManager();
   timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(250)};timer.Tick+=(s,e)=>Poll();timer.Start();runningTimer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(3)};runningTimer.Tick+=(s,e)=>{if(!exiting&&manager.IsVisible&&manager.WindowState!=WindowState.Minimized&&manager.IsActive)RefreshRunning(false);};runningTimer.Start();manager.Activated+=(s,e)=>RefreshRunning(false);searchBox.TextChanged+=(s,e)=>Refresh();Refresh();if(!startMinimized)ShowManager();
   // Create the native handle even when the dashboard has never been shown.
   var hwnd=new WindowInteropHelper(manager).EnsureHandle();var hotkeySource=HwndSource.FromHwnd(hwnd);if(hotkeySource!=null)hotkeySource.AddHook(HotkeyHook);hotkeyRegistered=Native.RegisterHotKey(hwnd,701,0x4000|0x0001|0x0002,0x42);if(!hotkeyRegistered)footer.Children.Add(Ui.Muted(L.T("hotkey_unavailable"),11));else footer.Children.Add(Ui.Muted(L.T("hotkey_hint"),11));
  }
  void EditLanguage(){
   var panel=new StackPanel{Margin=new Thickness(20)};
   panel.Children.Add(Ui.Text(L.T("language_hint")));
   var choices=new ComboBox{Margin=new Thickness(0,12,0,12),MinHeight=30};
   choices.Items.Add("Automaticky / System");choices.Items.Add("Čeština");choices.Items.Add("English");
   string[] values={"auto","cs","en"};string previous=L.ReadPreference();
   choices.SelectedIndex=Array.IndexOf(values,previous);if(choices.SelectedIndex<0)choices.SelectedIndex=0;
   panel.Children.Add(choices);
   var w=Ui.Dialog(L.T("language_title"),panel,450,235);w.Owner=manager;w.WindowStartupLocation=WindowStartupLocation.CenterOwner;
   var row=new WrapPanel();panel.Children.Add(row);
   row.Children.Add(Ui.Btn(L.T("save"),()=>{try{if(choices.SelectedIndex<0)return;string value=values[choices.SelectedIndex];if(value!=previous){L.SavePreference(value);MessageBox.Show(L.T("language_saved"),"Bubbl");}w.Close();}catch(Exception ex){MessageBox.Show(L.T("language_error")+ex.Message,"Bubbl");}}));
   row.Children.Add(Ui.Btn(L.T("cancel"),()=>w.Close()));w.ShowDialog();
  }
  void CycleFilter(){filterIndex=(filterIndex+1)%3;noteFilter.Content=L.T("filter_prefix")+new string[]{L.T("all"),L.T("open"),L.T("completed")}[filterIndex];RefreshNotes();}
  void ToggleRunning(){bool show=runningPane.Visibility!=Visibility.Visible;runningPane.Visibility=show?Visibility.Visible:Visibility.Collapsed;runningGap.Width=new GridLength(show?18:0);runningColumn.Width=show?new GridLength(1.15,GridUnitType.Star):new GridLength(0);if(show)RefreshRunning(true);}
  IntPtr HotkeyHook(IntPtr hwnd,int msg,IntPtr wp,IntPtr lp,ref bool handled){if(msg==0x0312&&wp.ToInt32()==701){handled=true;QuickActive();}return IntPtr.Zero;}
  void QuickActive(){if(exiting||overlay.Interacting)return;IntPtr h=Native.GetForegroundWindow();if(h==IntPtr.Zero||h==Native.GetShellWindow()||Native.IsIconic(h)||Native.Fullscreen(h))return;uint pid;Native.GetWindowThreadProcessId(h,out pid);if(pid==self)return;string path=Native.ProcessPath(pid);if(String.IsNullOrEmpty(path)||!File.Exists(path)||!path.EndsWith(".exe",StringComparison.OrdinalIgnoreCase)||(String.Equals(Path.GetFileName(path),"ApplicationFrameHost.exe",StringComparison.OrdinalIgnoreCase)||String.Equals(Path.GetFileName(path),"WWAHost.exe",StringComparison.OrdinalIgnoreCase)))return;var p=FindProfile(path);if(p==null){string name=RunningApps.Name(path);p=new Profile{id=Guid.NewGuid().ToString("N"),name=name,exe=path,args="",nodes=new List<Note>{new Note{id="root",text=name,x=500,y=330}}};db.profiles.Add(p);}p.lastUsed=DateTime.UtcNow.Ticks;Save();preview=false;lastTarget=h;overlay.Present(p,h,false);overlay.QuickNote();}
  void AddManagerNote(){var p=Selected();var text=newNote.Text.Trim();if(p==null||text.Length==0||p.nodes.Count>=1500)return;var selected=notesTree.SelectedItem as TreeViewItem;var parent=selected==null?null:selected.Tag as Note;if(parent==null)parent=p.nodes.First(n=>n.id=="root");double r=parent.id=="root"?32:26;double x=parent.x+100,y=parent.y;double best=Double.PositiveInfinity;for(int i=0;i<24;i++){double angle=i*Math.PI/4,distance=100+(i/8)*65;double a=parent.x+Math.Cos(angle)*distance,b=parent.y+Math.Sin(angle)*distance;if(p.layoutWidth>0){a=Math.Max(r,Math.Min(p.layoutWidth-r,a));b=Math.Max(r,Math.Min(p.layoutHeight-r,b));}double cost=p.nodes.Sum(n=>Math.Max(0,(n.radius>0?n.radius:32)+r+8-Math.Sqrt((n.x-a)*(n.x-a)+(n.y-b)*(n.y-b))))*100+distance;if(cost<best){best=cost;x=a;y=b;}}p.nodes.Add(new Note{id=Guid.NewGuid().ToString("N"),parent=parent.id,text=text,x=x,y=y,radius=r});newNote.Clear();Save();}
  void overlayHide(){overlay.Conceal();}
  void Save(){try{if(db.profiles.Any(p=>!Store.Valid(p.nodes)))return;db.version=3;Store.Save(db);Refresh();if(manager.IsVisible&&manager.IsActive)RefreshRunning(false);}catch(Exception e){MessageBox.Show(L.T("save_error")+e.Message,"Bubbl");}}
  Profile Selected(){var item=list.SelectedItem as ListBoxItem;return item==null?null:item.Tag as Profile;}
  string Counts(Profile p){int total=p.nodes.Count(n=>n.id!="root");int done=p.nodes.Count(n=>n.id!="root"&&n.done);return total+L.T("count_total")+(total-done)+L.T("count_open")+done+L.T("count_done");}
  ImageSource ProfileIcon(Profile p){if(String.IsNullOrEmpty(p.exe))return RunningApps.Icon(Process.GetCurrentProcess().MainModule.FileName);RunningApp meta;if(!runningMetadata.TryGetValue(p.exe,out meta)){meta=new RunningApp{Path=p.exe,Name=RunningApps.Name(p.exe),Icon=RunningApps.Icon(p.exe)};runningMetadata[p.exe]=meta;}return meta.Icon;}
  void Refresh(){var current=Selected();refreshingSaved=true;try{list.Items.Clear();foreach(var p in db.profiles.OrderByDescending(a=>a.lastUsed).Where(a=>Matches(a))){var row=new DockPanel();var icon=ProfileIcon(p);if(icon!=null){var image=new Image{Source=icon,Width=30,Height=30,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(0,0,9,0)};DockPanel.SetDock(image,Dock.Left);row.Children.Add(image);}var stack=new StackPanel();var name=Ui.Text(p.name,15);name.FontWeight=FontWeights.SemiBold;stack.Children.Add(name);var counts=Ui.Muted(Counts(p),12);counts.Foreground=Ui.B("#8FD5CD");stack.Children.Add(counts);int total=p.nodes.Count(n=>n.id!="root");if(total>0){var progress=new Grid{Height=3,Margin=new Thickness(0,5,0,0)};int done=p.nodes.Count(n=>n.id!="root"&&n.done);progress.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(done,GridUnitType.Star)});progress.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(total-done,GridUnitType.Star)});var track=new Border{Background=Ui.B("#35454E"),CornerRadius=new CornerRadius(2)};Grid.SetColumnSpan(track,2);progress.Children.Add(track);if(done>0)progress.Children.Add(new Border{Background=Ui.B("#8FD5BD"),CornerRadius=new CornerRadius(2)});stack.Children.Add(progress);}row.Children.Add(stack);var item=new ListBoxItem{Content=row,Tag=p,HorizontalContentAlignment=HorizontalAlignment.Stretch,ToolTip=p.exe};list.Items.Add(item);if(current==p)item.IsSelected=true;}if(list.SelectedIndex<0&&list.Items.Count>0)list.SelectedIndex=0;}finally{refreshingSaved=false;}RefreshNotes();}
  bool ContainsText(string value,string query){return (value??"").IndexOf(query,StringComparison.CurrentCultureIgnoreCase)>=0;}
  bool Matches(Profile p){string q=searchBox.Text.Trim();return q.Length==0||ContainsText(p.name,q)||p.nodes.Any(n=>ContainsText(n.text,q));}
  bool NoteMatches(Note n,Profile p){string q=searchBox.Text.Trim();bool text=q.Length==0||ContainsText(p.name,q)||ContainsText(n.text,q);int filter=filterIndex;return text&&(filter<=0||filter==1&&!n.done||filter==2&&n.done);}
  void RefreshNotes(){notesTree.Items.Clear();var p=Selected();newNote.IsEnabled=p!=null;if(p==null){notesTitle.Text=L.T("notes");notesSummary.Text=L.T("select_app");return;}notesTitle.Text=L.T("notes");notesSummary.Text=p.name+" · "+Counts(p);if(p.nodes.Count<=1){notesTree.Items.Add(Ui.Text(L.T("empty_notes"),13));return;}
   var children=p.nodes.Where(n=>n.id!="root").ToLookup(n=>n.parent);foreach(var note in children["root"]){var item=NoteItem(note,children,p);if(item!=null)notesTree.Items.Add(item);}if(notesTree.Items.Count==0)notesTree.Items.Add(Ui.Muted(L.T("no_matches")));}
  TreeViewItem NoteItem(Note n,ILookup<string,Note> children,Profile p){var descendants=children[n.id].Select(c=>NoteItem(c,children,p)).Where(c=>c!=null).ToList();if(!NoteMatches(n,p)&&descendants.Count==0)return null;var header=new StackPanel{Orientation=Orientation.Horizontal,Margin=new Thickness(0,3,0,3)};var check=new CheckBox{IsChecked=n.done,VerticalAlignment=VerticalAlignment.Center,ToolTip=L.T("toggle_done")};check.Click+=(s,e)=>{n.done=check.IsChecked==true;Save();};header.Children.Add(check);var text=Ui.Text(n.text,13);text.MaxWidth=230;text.Foreground=Ui.B(n.done?"#9EBBB1":n.state=="important"?"#E89185":n.state=="doing"?"#E4BD70":"#DFE9ED");if(n.done)text.TextDecorations=TextDecorations.Strikethrough;header.Children.Add(text);var item=new TreeViewItem{Header=header,Tag=n,Foreground=Ui.B("#DFE9ED"),IsExpanded=true,ToolTip=(n.done?L.T("done_prefix"):L.T("open_prefix"))+n.text};foreach(var child in descendants)item.Items.Add(child);return item;}

  void ShowManager(){if(overlay.Interacting)return;preview=false;overlayHide();Refresh();if(!manager.IsVisible)manager.Show();if(manager.WindowState==WindowState.Minimized)manager.WindowState=WindowState.Normal;manager.Activate();RefreshRunning(true);}
  void Add(){var dialog=new OpenFileDialog{Title=L.T("exe_dialog"),Filter=L.T("exe_filter"),CheckFileExists=true};if(dialog.ShowDialog(manager)!=true)return;var path=dialog.FileName;if(db.profiles.Any(p=>String.Equals(p.exe,path,StringComparison.OrdinalIgnoreCase))){MessageBox.Show(L.T("profile_exists"),"Bubbl");return;}var name=Path.GetFileNameWithoutExtension(path);var pnew=new Profile{id=Guid.NewGuid().ToString("N"),name=name,exe=path,args="",nodes=new List<Note>{new Note{id="root",text=name,x=500,y=330}}};db.profiles.Add(pnew);Save();SelectProfile(pnew);EditProfile();}
  Profile FindProfile(string path){return db.profiles.FirstOrDefault(p=>String.Equals(p.exe,path,StringComparison.OrdinalIgnoreCase));}
  RunningApp SelectedRunning(){var item=runningList.SelectedItem as ListBoxItem;return item==null?null:item.Tag as RunningApp;}
  void UpdateRunningButton(){var a=SelectedRunning();addRunning.IsEnabled=a!=null;addRunning.Content=a!=null&&FindProfile(a.Path)!=null?L.T("show_profile"):L.T("add_selected");}
  void SelectProfile(Profile p){if(!Matches(p))searchBox.Clear();foreach(ListBoxItem item in list.Items)if(item.Tag==p){list.SelectedItem=item;list.ScrollIntoView(item);break;}}
  void AddRunning(){
   var a=SelectedRunning();if(a==null)return;var existing=FindProfile(a.Path);if(existing!=null){SelectProfile(existing);list.Focus();return;}
   if(!File.Exists(a.Path)){RefreshRunning(true);MessageBox.Show(L.T("exe_unavailable"),"Bubbl");return;}
   var p=new Profile{id=Guid.NewGuid().ToString("N"),name=a.Name,exe=a.Path,args="",nodes=new List<Note>{new Note{id="root",text=a.Name,x=500,y=330}}};
   db.profiles.Add(p);Save();SelectProfile(p);UpdateRunningButton();
  }
  void RefreshRunning(bool force){
   if(exiting||!manager.IsVisible||runningPane.Visibility!=Visibility.Visible)return;
   try{
    int unavailable;var apps=RunningApps.Scan(self,runningMetadata,out unavailable);
    string signature=Store.Json.Serialize(apps.Select(a=>new {a.Path,a.Name,Titles=a.Titles.OrderBy(t=>t).ToArray(),Added=FindProfile(a.Path)!=null}).ToArray());
    runningStatus.Text=apps.Count==0?L.T("no_apps"):apps.Count+L.T("apps_count");
    if(unavailable>0)runningStatus.Text+=" · "+unavailable+L.T("unavailable_windows");
    if(!force&&signature==runningSignature)return;
    runningSignature=signature;var selected=SelectedRunning();string selectedPath=selected==null?null:selected.Path;runningList.Items.Clear();
    foreach(var a in apps){
     bool added=FindProfile(a.Path)!=null;var row=new Grid();row.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(40)});row.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});
     if(a.Icon!=null)row.Children.Add(new Image{Source=a.Icon,Width=28,Height=28,HorizontalAlignment=HorizontalAlignment.Left,VerticalAlignment=VerticalAlignment.Center});else row.Children.Add(new Ellipse{Width=24,Height=24,Fill=Ui.B("#40565E"),HorizontalAlignment=HorizontalAlignment.Left,VerticalAlignment=VerticalAlignment.Center});
     var stack=new StackPanel();Grid.SetColumn(stack,1);row.Children.Add(stack);stack.Children.Add(new TextBlock{Text=a.Name,FontSize=14,Foreground=Ui.B("#E3F0F0"),TextTrimming=TextTrimming.CharacterEllipsis});
     string caption=a.Titles[0]+(a.Titles.Count>1?"  (+"+(a.Titles.Count-1)+L.T("other_windows"):"");stack.Children.Add(new TextBlock{Text=caption,Foreground=Ui.B("#AABCC4"),FontSize=11,TextTrimming=TextTrimming.CharacterEllipsis});
     if(added)stack.Children.Add(new TextBlock{Text=L.T("existing_profile"),FontSize=11,Foreground=Ui.B("#8FD5CD")});
     var item=new ListBoxItem{Content=row,Tag=a,HorizontalContentAlignment=HorizontalAlignment.Stretch,ToolTip=a.Path+"\n"+String.Join("\n",a.Titles.ToArray())};runningList.Items.Add(item);if(String.Equals(a.Path,selectedPath,StringComparison.OrdinalIgnoreCase))item.IsSelected=true;
    }
    UpdateRunningButton();
   }catch(Exception e){runningStatus.Text=L.T("windows_error")+e.Message;runningSignature=null;}
  }
  void EditProfile(){var p=Selected();if(p==null)return;var panel=new StackPanel{Margin=new Thickness(20)};panel.Children.Add(Ui.Text(L.T("profile_name")));var name=Ui.Field(p.name);panel.Children.Add(name);panel.Children.Add(Ui.Text(L.T("exe_path")));var exe=Ui.Field(p.exe);panel.Children.Add(exe);panel.Children.Add(Ui.Text(L.T("launch_args")));var args=Ui.Field(p.args);panel.Children.Add(args);var w=Ui.Dialog(L.T("profile_settings"),panel,510,375);w.Owner=manager;w.WindowStartupLocation=WindowStartupLocation.CenterOwner;var row=new WrapPanel();panel.Children.Add(row);row.Children.Add(Ui.Btn(L.T("save"),()=>{if(String.IsNullOrWhiteSpace(name.Text))return;string path=exe.Text.Trim();if(path!=""&&!File.Exists(path)){MessageBox.Show(L.T("exe_not_found"));return;}if(path!=""&&db.profiles.Any(a=>a!=p&&String.Equals(a.exe,path,StringComparison.OrdinalIgnoreCase))){MessageBox.Show(L.T("exe_has_profile"));return;}var root=p.nodes.First(n=>n.id=="root");if(root.text==p.name)root.text=name.Text.Trim();p.name=name.Text.Trim();p.exe=path;p.args=args.Text;Save();w.Close();}));row.Children.Add(Ui.Btn(L.T("cancel"),()=>w.Close()));w.ShowDialog();}
  void Launch(){var p=Selected();if(p==null)return;if(String.IsNullOrEmpty(p.exe)){Preview(p);return;}try{Process.Start(new ProcessStartInfo(p.exe,p.args??""){WorkingDirectory=Path.GetDirectoryName(p.exe),UseShellExecute=true});manager.Hide();}catch(Exception e){MessageBox.Show(e.Message,L.T("launch_title"));}}
  void Remove(){var p=Selected();if(p==null)return;if(MessageBox.Show(L.T("delete_profile"),"Bubbl",MessageBoxButton.YesNo)==MessageBoxResult.Yes){db.profiles.Remove(p);Save();}}
  void Import(){var p=Selected();if(p==null){MessageBox.Show(L.T("import_requires_profile"),"Bubbl");return;}var f=new OpenFileDialog{Filter="JSON (*.json)|*.json"};if(f.ShowDialog(manager)!=true)return;try{var doc=Store.ReadDocument(f.FileName);if(MessageBox.Show(L.T("replace_tree_prefix")+p.name+L.T("replace_tree_suffix"),"Bubbl",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;p.nodes=doc.nodes;p.layoutWidth=doc.layoutWidth;p.layoutHeight=doc.layoutHeight;Save();}catch(Exception e){MessageBox.Show(e.Message,L.T("import_title"));}}
  void Export(){var p=Selected();if(p==null)return;var f=new SaveFileDialog{Filter="JSON (*.json)|*.json",FileName="bubbl-notes.json"};if(f.ShowDialog(manager)!=true)return;try{File.WriteAllText(f.FileName,Store.Json.Serialize(new {version=2,nodes=p.nodes,layoutWidth=p.layoutWidth,layoutHeight=p.layoutHeight}));}catch(Exception e){MessageBox.Show(e.Message,L.T("export_title"));}}
  void Demo(){if(overlay.Busy)return;var p=db.profiles.FirstOrDefault(x=>x.id=="demo");if(p==null){try{var path=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Ukazka.json");p=new Profile{id="demo",name=L.T("demo_name"),exe="",args="",nodes=Store.ReadNotes(path)};db.profiles.Add(p);Save();}catch(Exception e){MessageBox.Show(e.Message,L.T("demo_title"));return;}}Preview(p);}
  void Preview(Profile p){if(overlay.Busy)return;preview=true;IntPtr target=new WindowInteropHelper(manager).Handle;if(target==IntPtr.Zero)target=Native.GetForegroundWindow();manager.Hide();lastTarget=target;overlay.Present(p,target,true);}
  string Exe(uint pid){if(pid==cachedPid&&(DateTime.UtcNow-cachedAt).TotalSeconds<3)return cachedPath;cachedPid=pid;cachedAt=DateTime.UtcNow;cachedPath=Native.ProcessPath(pid);return cachedPath;}
  void Poll(){if(exiting||overlay.Interacting)return;if(preview){overlay.RefreshDesktop();return;}IntPtr h=Native.GetForegroundWindow();if(h==IntPtr.Zero){overlayHide();return;}uint pid;Native.GetWindowThreadProcessId(h,out pid);if(pid==self){if(manager.IsActive)overlayHide();return;}if(Native.IsIconic(h)||Native.Fullscreen(h)){overlayHide();return;}var path=Exe(pid);var p=path==null?null:db.profiles.FirstOrDefault(a=>!String.IsNullOrEmpty(a.exe)&&String.Equals(a.exe,path,StringComparison.OrdinalIgnoreCase));if(p==null){recentProfile=null;overlayHide();return;}if(recentProfile!=p){recentProfile=p;long now=DateTime.UtcNow.Ticks;if(now-p.lastUsed>TimeSpan.FromSeconds(30).Ticks){p.lastUsed=now;Save();}}lastTarget=h;overlay.Present(p,h,false);}
  const string RunKey=@"Software\Microsoft\Windows\CurrentVersion\Run";
  bool StartupEnabled(){using(var k=Registry.CurrentUser.OpenSubKey(RunKey)){return k!=null&&k.GetValue("Bubbl")!=null;}}
  void SetStartup(bool enable){using(var k=Registry.CurrentUser.CreateSubKey(RunKey)){if(enable)k.SetValue("Bubbl","\""+Process.GetCurrentProcess().MainModule.FileName+"\"",RegistryValueKind.String);else k.DeleteValue("Bubbl",false);}}
  void Exit(){exiting=true;if(hotkeyRegistered)Native.UnregisterHotKey(new WindowInteropHelper(manager).Handle,701);timer.Stop();runningTimer.Stop();tray.Visible=false;tray.Dispose();if(customTrayIcon!=null)customTrayIcon.Dispose();app.Shutdown();}
 }
 public static class Program {
  [STAThread] public static void Main(){bool first;using(var mutex=new System.Threading.Mutex(true,"Local\\BubblDesktop01",out first)){if(!first){MessageBox.Show(L.T("already_running"),"Bubbl");return;}try{Native.SetProcessDPIAware();var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};app.DispatcherUnhandledException+=(s,e)=>{MessageBox.Show(e.Exception.ToString(),L.T("error_title"));e.Handled=true;};var controller=new Controller(app);app.Run();GC.KeepAlive(controller);}catch(Exception e){MessageBox.Show(e.ToString(),L.T("startup_error"));}}}
 }
}
