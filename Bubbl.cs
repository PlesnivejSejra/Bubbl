using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Path = System.IO.Path;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Web.Script.Serialization;
using Forms = System.Windows.Forms;
using Microsoft.Win32;

namespace Bubbl {
 public class Note { public string id {get;set;} public string parent {get;set;} public string text {get;set;} public double x {get;set;} public double y {get;set;} public bool done {get;set;} }
 public class Profile { public string id {get;set;} public string name {get;set;} public string exe {get;set;} public string args {get;set;} public List<Note> nodes {get;set;} }
 public class Database { public int version {get;set;} public List<Profile> profiles {get;set;} }
 public class ImportDoc { public List<Note> nodes {get;set;} }
 internal static class Native {
  [StructLayout(LayoutKind.Sequential)] internal struct RECT {public int L,T,R,B;}
  [StructLayout(LayoutKind.Sequential)] internal struct MONITORINFO {public int cbSize;public RECT monitor,work;public int flags;}
  [DllImport("user32.dll")] internal static extern IntPtr GetForegroundWindow();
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
 internal static class Store {
  internal static string Dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Bubbl");
  internal static string FileName=Path.Combine(Dir,"profiles.json");
  internal static JavaScriptSerializer Json=new JavaScriptSerializer {MaxJsonLength=8000000,RecursionLimit=512};
  internal static bool Valid(List<Note> a){if(a==null||a.Count==0||a.Count>1500)return false;var map=new Dictionary<string,Note>();foreach(var n in a){if(n==null||String.IsNullOrEmpty(n.id)||String.IsNullOrWhiteSpace(n.text)||n.text.Length>2000||map.ContainsKey(n.id)||Double.IsNaN(n.x)||Double.IsInfinity(n.x)||Double.IsNaN(n.y)||Double.IsInfinity(n.y))return false;map.Add(n.id,n);}if(!map.ContainsKey("root")||map["root"].parent!=null)return false;foreach(var n in a){var p=n;var seen=new HashSet<string>();while(p.id!="root"){if(!seen.Add(p.id)||p.parent==null||!map.TryGetValue(p.parent,out p))return false;}}return true;}
  internal static Database Load(){Directory.CreateDirectory(Dir);if(File.Exists(FileName)){try{var d=Json.Deserialize<Database>(File.ReadAllText(FileName));if(d!=null&&d.profiles!=null&&d.profiles.All(p=>p!=null&&Valid(p.nodes)))return d;throw new Exception("Neplatná data");}catch(Exception e){MessageBox.Show("Poznámky se nepodařilo načíst. Původní soubor zůstane jako záloha.\n"+e.Message,"Bubbl");File.Copy(FileName,FileName+".broken-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"),true);}}return new Database{version=1,profiles=new List<Profile>()};}
  internal static void Save(Database d){Directory.CreateDirectory(Dir);string tmp=FileName+".tmp";File.WriteAllText(tmp,Json.Serialize(d));if(File.Exists(FileName))File.Replace(tmp,FileName,FileName+".bak",true);else File.Move(tmp,FileName);}
  internal static List<Note> ReadNotes(string path){string s=File.ReadAllText(path);var n=s.TrimStart().StartsWith("[")?Json.Deserialize<List<Note>>(s):Json.Deserialize<ImportDoc>(s).nodes;if(!Valid(n))throw new Exception("Neplatný strom poznámek.");return n;}
 }
 internal static class Ui {
  internal static Brush B(string hex){return (Brush)new BrushConverter().ConvertFromString(hex);}
  internal static Button Btn(string label,Action action){var b=new Button{Content=label,Padding=new Thickness(13,7,13,7),Margin=new Thickness(0,0,8,8),Background=B("#283740"),Foreground=B("#E3F0F0"),BorderBrush=B("#40565E")};b.Click+=(s,e)=>action();return b;}
  internal static TextBlock Text(string text,double size=14){return new TextBlock{Text=text,FontSize=size,Foreground=B("#DFE9ED"),TextWrapping=TextWrapping.Wrap};}
  internal static Window Dialog(string title,UIElement content,double w,double h){return new Window{Title=title,Content=content,Width=w,Height=h,WindowStartupLocation=WindowStartupLocation.CenterScreen,Background=B("#182229"),Foreground=B("#E3F0F0"),FontFamily=new FontFamily("Segoe UI"),ResizeMode=ResizeMode.NoResize,ShowInTaskbar=false};}
  internal static TextBox Field(string text,bool multi=false){return new TextBox{Text=text??"",Margin=new Thickness(0,5,0,12),Padding=new Thickness(8),Background=B("#10191F"),Foreground=B("#E3F0F0"),BorderBrush=B("#40565E"),CaretBrush=Brushes.White,AcceptsReturn=multi,TextWrapping=multi?TextWrapping.Wrap:TextWrapping.NoWrap};}
 }
 internal class Overlay : Window {
  internal Profile Current; internal bool Busy {get;private set;} internal bool Preview;
  readonly Canvas board=new Canvas{Width=1000,Height=660,ClipToBounds=false};
  readonly Viewbox view=new Viewbox{Stretch=Stretch.Uniform};
  readonly Action save,closePreview;
  string focus; bool collapsed,positioned,finishing; Native.RECT lastRect; IntPtr targetWindow;
  Gesture g; Point ghost,dock; bool dockValid; double scale=1,ox,oy,dockRadius=15;
  ContextMenu menu; TextBox editor; Note draft; ImageSource appIcon;
  readonly string[,] palette={{"#263F4C","#7EACBF"},{"#403B53","#A69BC9"},{"#30473D","#86B99C"},{"#493E35","#C2A581"}};
  class Gesture {internal Note n;internal Point start;internal bool child,moved;internal Dictionary<string,Point> original;}
  internal Overlay(Action save,Action closePreview){
   this.save=save;this.closePreview=closePreview;WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;AllowsTransparency=true;Background=Brushes.Transparent;ShowActivated=false;ShowInTaskbar=false;Topmost=true;Width=1000;Height=660;WindowStartupLocation=WindowStartupLocation.Manual;
   view.Child=board;Content=view;
   SourceInitialized+=(s,e)=>SetNoActivate(true);
   view.SizeChanged+=(s,e)=>{UpdateBoardSize();if(!Busy&&g==null)Render();};
   board.PreviewMouseLeftButtonDown+=Down;board.PreviewMouseMove+=Move;board.PreviewMouseLeftButtonUp+=Up;
   board.LostMouseCapture+=(s,e)=>{if(g!=null)CancelGesture();};board.PreviewMouseRightButtonUp+=Right;
   Deactivated+=(s,e)=>{if(draft!=null&&!finishing)FinishDraft(true,false);};
  }
  void SetNoActivate(bool value){var h=new WindowInteropHelper(this).Handle;if(h==IntPtr.Zero)return;int style=Native.GetWindowLong(h,-20)|0x80;Native.SetWindowLong(h,-20,value?style|0x08000000:style&~0x08000000);}
  void UpdateBoardSize(){
   if(view.ActualWidth<1||view.ActualHeight<1)return;
   scale=Math.Min(view.ActualWidth/1000.0,view.ActualHeight/660.0);
   board.Width=view.ActualWidth/scale;board.Height=view.ActualHeight/scale;
   ox=(board.Width-1000)/2;oy=(board.Height-660)/2;dockRadius=15/scale;
  }
  Point ToBoard(Point p){return new Point(p.X+ox,p.Y+oy);}
  Point MousePoint(MouseEventArgs e){var p=e.GetPosition(board);return new Point(p.X-ox,p.Y-oy);}
  double Clamp(double x,double min,double max){return max<min?(min+max)/2:Math.Max(min,Math.Min(max,x));}
  Point Limit(Point p,double r){return new Point(Clamp(p.X,r-ox,board.Width-r-ox),Clamp(p.Y,r-oy,board.Height-r-oy));}
  static ImageSource GetIcon(Profile p){try{if(String.IsNullOrEmpty(p.exe))return null;using(var icon=System.Drawing.Icon.ExtractAssociatedIcon(p.exe)){if(icon==null)return null;var image=Imaging.CreateBitmapSourceFromHIcon(icon.Handle,Int32Rect.Empty,System.Windows.Media.Imaging.BitmapSizeOptions.FromWidthAndHeight(32,32));image.Freeze();return image;}}catch{return null;}}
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
      dock=new Point(Clamp(p.X,dockRadius+2,board.Width-dockRadius-2),Clamp(p.Y,dockRadius+2,board.Height-dockRadius-2));dockValid=true;
     }catch(InvalidOperationException){}
    }
   }
   return old!=dockValid||(dockValid&&(prev-dock).Length>.5);
  }
  internal void Present(Profile p,IntPtr target,bool preview){
   bool reset=Current!=p||targetWindow!=target||Preview!=preview||!IsVisible;
   Preview=preview;targetWindow=target;
   if(Current!=p){CancelGesture();Current=p;appIcon=GetIcon(p);}
   if(reset){CancelGesture();focus=null;collapsed=!preview;}
   bool wasVisible=IsVisible;if(!wasVisible)Show();
   var h=new WindowInteropHelper(this).Handle;var r=Native.Monitor(target).work;
   bool moved=!wasVisible||!positioned||r.L!=lastRect.L||r.T!=lastRect.T||r.R!=lastRect.R||r.B!=lastRect.B;
   if(moved){Native.SetWindowPos(h,new IntPtr(-1),r.L,r.T,r.R-r.L,r.B-r.T,0x0010|0x0040);lastRect=r;positioned=true;UpdateLayout();UpdateBoardSize();UpdateLayout();}
   bool dockMoved=UpdateDock();if((reset||moved||dockMoved)&&g==null&&!Busy)Render();
  }
  internal void Conceal(){if(Busy)return;CancelGesture();if(IsVisible)Hide();dockValid=false;}
  Note Get(string id){return Current.nodes.FirstOrDefault(n=>n.id==id);}
  List<Note> Branch(string id){var list=new List<Note>();var q=new Queue<string>();q.Enqueue(id);while(q.Count>0){string a=q.Dequeue();var n=Get(a);if(n==null)continue;list.Add(n);foreach(var c in Current.nodes.Where(v=>v.parent==a))q.Enqueue(c.id);}return list;}
  HashSet<string> Visible(){if(collapsed)return Preview?new HashSet<string>{"root"}:new HashSet<string>();if(focus==null||Get(focus)==null)return new HashSet<string>(Current.nodes.Select(n=>n.id));var s=new HashSet<string>(Branch(focus).Select(n=>n.id));for(var n=Get(focus);n!=null;n=Get(n.parent))s.Add(n.id);return s;}
  double Radius(Note n){return n.id=="root"?62:n.parent=="root"?48:40;}
  int BranchColor(Note n){while(n.parent!=null&&n.parent!="root")n=Get(n.parent);var roots=Current.nodes.Where(x=>x.parent=="root").ToList();return Math.Max(0,roots.IndexOf(n))%4;}
  void Place(UIElement e,Point p,double r){Canvas.SetLeft(e,p.X-r);Canvas.SetTop(e,p.Y-r);board.Children.Add(e);}
  void DrawDock(){
   if(!dockValid)return;double r=dockRadius;var grid=new Grid{Width=2*r,Height=2*r,Cursor=Cursors.Hand};
   grid.Children.Add(new Ellipse{Fill=Ui.B("#E6223038"),Stroke=Ui.B(collapsed?"#9FC8CD":"#8FD5CD"),StrokeThickness=1.2/scale});
   if(appIcon!=null)grid.Children.Add(new Image{Source=appIcon,Width=1.33*r,Height=1.33*r,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,IsHitTestVisible=false});
   else grid.Children.Add(new Ellipse{Width=r*.76,Height=r*.76,Fill=Ui.B("#8FD5CD"),IsHitTestVisible=false});
   Place(grid,dock,r);
  }
  internal void Render(){
   if(draft!=null&&editor!=null)return;
   board.Children.Clear();if(Current==null)return;var vis=Visible();
   foreach(var n in Current.nodes.Where(n=>n.parent!=null&&vis.Contains(n.id)&&vis.Contains(n.parent))){var p=Get(n.parent);board.Children.Add(new Line{X1=p.x+ox,Y1=p.y+oy,X2=n.x+ox,Y2=n.y+oy,Stroke=Ui.B(palette[BranchColor(n),1]),StrokeThickness=1.5,Opacity=n.done ? .28 : .65,IsHitTestVisible=false});}
   foreach(var n in Current.nodes.Where(n=>vis.Contains(n.id))){
    double r=Radius(n);bool root=n.id=="root";int c=BranchColor(n);var color=Ui.B(n.done?"#679E84":root?"#8FD5CD":palette[c,1]);var p=ToBoard(new Point(n.x,n.y));
    Place(new Ellipse{Width=2*r+8,Height=2*r+8,Stroke=color,StrokeThickness=1,Opacity=.20,IsHitTestVisible=false},p,r+4);
    var grid=new Grid{Width=2*r,Height=2*r,Tag=n,Cursor=Cursors.Hand};
    grid.Children.Add(new Ellipse{Stroke=color,StrokeThickness=focus==n.id?2.5:1.4,Fill=root?new RadialGradientBrush((Color)ColorConverter.ConvertFromString("#3D6269"),(Color)ColorConverter.ConvertFromString("#223C42")):Ui.B(n.done?"#24332F":palette[c,0]),Opacity=n.done ? .78 : .95});
    if(n==draft){
     editor=new TextBox{Text="",FontSize=n.parent=="root"?13:11.5,Foreground=Ui.B("#EDF3F5"),Background=Brushes.Transparent,BorderThickness=new Thickness(0),Padding=new Thickness(0),CaretBrush=Brushes.White,TextAlignment=TextAlignment.Center,TextWrapping=TextWrapping.Wrap,AcceptsReturn=false,MaxLength=180,MinHeight=16,Width=r*1.65,MaxHeight=r*1.45,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,FocusVisualStyle=null,VerticalScrollBarVisibility=ScrollBarVisibility.Hidden};
     editor.PreviewKeyDown+=(s,e)=>{if(e.Key==Key.Enter||e.Key==Key.Escape){e.Handled=true;FinishDraft(e.Key==Key.Enter,true);}};
     grid.Children.Add(editor);
    }else grid.Children.Add(new TextBlock{Text=n.text,FontSize=root?19:n.parent=="root"?13:11.5,Foreground=Ui.B(n.done?"#9EBBB1":"#EDF3F5"),TextAlignment=TextAlignment.Center,TextWrapping=TextWrapping.Wrap,TextTrimming=TextTrimming.CharacterEllipsis,Width=r*1.65,MaxHeight=r*1.45,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,IsHitTestVisible=false});
    Place(grid,p,r);
   }
   if(g!=null&&g.child&&g.moved){board.Children.Add(new Line{X1=g.n.x+ox,Y1=g.n.y+oy,X2=ghost.X+ox,Y2=ghost.Y+oy,Stroke=Ui.B("#A8E8D8"),StrokeThickness=1.5,StrokeDashArray=new DoubleCollection{4,5},IsHitTestVisible=false});double r=g.n.id=="root"?48:40;Place(new Ellipse{Width=2*r,Height=2*r,Fill=Ui.B("#407BC9B7"),Stroke=Ui.B("#A8E8D8"),StrokeDashArray=new DoubleCollection{4,5},IsHitTestVisible=false},ToBoard(ghost),r);}
   DrawDock();
  }
  bool HitDock(Point p){return dockValid&&(ToBoard(p)-dock).Length<=dockRadius;}
  Note Hit(Point p){if(Current==null)return null;var vis=Visible();return Current.nodes.LastOrDefault(n=>vis.Contains(n.id)&&(new Point(n.x,n.y)-p).Length<=Radius(n));}
  void Toggle(){collapsed=!collapsed;focus=null;Render();}
  void Down(object s,MouseButtonEventArgs e){
   if(draft!=null){if(editor!=null&&editor.IsMouseOver)return;FinishDraft(true,true);e.Handled=true;return;}
   if(Busy||g!=null)return;var p=MousePoint(e);
   if(HitDock(p)){Toggle();e.Handled=true;return;}
   var n=Hit(p);if(n==null)return;
   g=new Gesture{n=n,start=p,child=(new Point(n.x,n.y)-p).Length>=Radius(n)-12,original=Branch(n.id).ToDictionary(a=>a.id,a=>new Point(a.x,a.y))};Mouse.Capture(board);e.Handled=true;
  }
  void Move(object s,MouseEventArgs e){
   if(g==null)return;var p=MousePoint(e);var d=p-g.start;if(!g.moved&&d.Length<8)return;g.moved=true;
   if(g.child)ghost=Limit(p,g.n.id=="root"?48:40);
   else{var start=g.original[g.n.id];var end=Limit(start+d,Radius(g.n));var delta=end-start;foreach(var a in g.original){var n=Get(a.Key);n.x=a.Value.X+delta.X;n.y=a.Value.Y+delta.Y;}}
   Render();
  }
  void Up(object s,MouseButtonEventArgs e){
   if(g==null)return;var p=MousePoint(e);var a=g;g=null;board.ReleaseMouseCapture();e.Handled=true;
   if(!a.moved){if(a.n.id=="root"){if(focus!=null){focus=null;collapsed=false;}else collapsed=!collapsed;}else{collapsed=false;focus=focus==a.n.id?null:a.n.id;}Render();return;}
   if(!a.child){Render();save();return;}
   p=Limit(p,a.n.id=="root"?48:40);if((p-new Point(a.n.x,a.n.y)).Length<Radius(a.n)+25){Render();return;}
   var n=new Note{id=Guid.NewGuid().ToString("N"),parent=a.n.id,text="",x=p.X,y=p.Y};Current.nodes.Add(n);collapsed=false;if(focus!=null&&!Branch(focus).Contains(n))focus=a.n.id=="root"?null:a.n.id;
   BeginDraft(n);
  }
  void CancelGesture(){var a=g;g=null;if(a!=null){if(!a.child&&Current!=null)foreach(var x in a.original){var n=Get(x.Key);if(n!=null){n.x=x.Value.X;n.y=x.Value.Y;}}if(board.IsMouseCaptured)board.ReleaseMouseCapture();Render();}}
  void BeginDraft(Note n){
   draft=n;Busy=true;Render();SetNoActivate(false);if(!Activate())Native.SetForegroundWindow(new WindowInteropHelper(this).Handle);
   if(editor!=null){editor.Focus();Keyboard.Focus(editor);}
  }
  void FinishDraft(bool accept,bool restoreTarget){
   if(draft==null||finishing)return;finishing=true;
   var n=draft;string text=editor==null?"":editor.Text.Trim();bool keep=accept&&text.Length>0;
   draft=null;editor=null;
   if(keep)n.text=text;else Current.nodes.Remove(n);
   SetNoActivate(true);Busy=false;UpdateBoardSize();UpdateDock();Render();
   if(restoreTarget&&!Preview&&targetWindow!=IntPtr.Zero&&Native.GetForegroundWindow()==new WindowInteropHelper(this).Handle)Native.SetForegroundWindow(targetWindow);
   finishing=false;if(keep)save();
  }
  void FitTree(){
   if(Current==null)return;var a=Current.nodes;double pad=70;double minx=a.Min(n=>n.x),maxx=a.Max(n=>n.x),miny=a.Min(n=>n.y),maxy=a.Max(n=>n.y);
   double k=Math.Min(1,Math.Min(Math.Max(1,board.Width-2*pad)/Math.Max(1,maxx-minx),Math.Max(1,board.Height-2*pad)/Math.Max(1,maxy-miny)));
   foreach(var n in a){n.x=500+(n.x-(minx+maxx)/2)*k;n.y=330+(n.y-(miny+maxy)/2)*k;}
   collapsed=false;focus=null;Render();save();
  }
  void Right(object s,MouseButtonEventArgs e){
   if(Busy)return;var p=MousePoint(e);bool onDock=HitDock(p);var n=onDock?Get("root"):Hit(p);if(n==null)return;
   e.Handled=true;Busy=true;menu=new ContextMenu();
   if(n.id!="root"){
    AddMenu(n.done?"Znovu otevřít":"Označit jako hotové",()=>{n.done=!n.done;Render();save();});
    AddMenu("Odstranit",()=>{var ids=new HashSet<string>(Branch(n.id).Select(x=>x.id));if(ids.Count>1){Busy=true;try{if(MessageBox.Show("Odstranit tuto bublinu a její potomky?","Bubbl",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;}finally{Busy=false;}}Current.nodes.RemoveAll(x=>ids.Contains(x.id));focus=null;Render();save();});
   }
   AddMenu("Vrátit celý strom na obrazovku",FitTree);if(Preview)AddMenu("Ukončit ukázku",closePreview);
   menu.Placement=System.Windows.Controls.Primitives.PlacementMode.MousePoint;menu.PlacementTarget=board;menu.Closed+=(a,b)=>{Busy=false;};menu.IsOpen=true;
  }
  void AddMenu(string title,Action a){var item=new MenuItem{Header=title};item.Click+=(s,e)=>Dispatcher.BeginInvoke(a,DispatcherPriority.Background);menu.Items.Add(item);}
 }
 internal class Controller {
  readonly Application app; readonly Database db; readonly Overlay overlay; readonly Window manager; readonly ListBox list; readonly Forms.NotifyIcon tray; readonly DispatcherTimer timer; bool preview, exiting; IntPtr lastTarget; uint self=(uint)Process.GetCurrentProcess().Id; uint cachedPid; string cachedPath; DateTime cachedAt;
  internal Controller(Application app){this.app=app;db=Store.Load();overlay=new Overlay(Save,()=>{preview=false;overlayHide();ShowManager();});
   var main=new DockPanel{Margin=new Thickness(25)};var header=new StackPanel{Margin=new Thickness(0,0,0,18)};header.Children.Add(Ui.Text("Bubbl.",32));header.Children.Add(Ui.Text("Poznámky, které patří k tvým aplikacím.",14));DockPanel.SetDock(header,Dock.Top);main.Children.Add(header);
   var footer=new StackPanel();var actions=new WrapPanel();actions.Children.Add(Ui.Btn("Přidat program",Add));actions.Children.Add(Ui.Btn("Spustit",Launch));actions.Children.Add(Ui.Btn("Import JSON",Import));actions.Children.Add(Ui.Btn("Export JSON",Export));actions.Children.Add(Ui.Btn("Nastavení profilu",EditProfile));actions.Children.Add(Ui.Btn("Odstranit",Remove));actions.Children.Add(Ui.Btn("Vyzkoušet bubliny",Demo));actions.Children.Add(Ui.Btn("Skrýt do lišty",()=>manager.Hide()));footer.Children.Add(actions);var startup=new CheckBox{Content="Spouštět Bubbl při přihlášení do Windows",Foreground=Ui.B("#CBD8DD"),Margin=new Thickness(0,10,0,10),IsChecked=StartupEnabled()};startup.Click+=(s,e)=>{try{SetStartup(startup.IsChecked==true);}catch(Exception ex){MessageBox.Show(ex.Message,"Bubbl");startup.IsChecked=StartupEnabled();}};footer.Children.Add(startup);footer.Children.Add(Ui.Text("Kliknutím na ikonu u ovládání okna otevřeš poznámky. Při přepnutí programu nebo fullscreenu se skryjí.",12));DockPanel.SetDock(footer,Dock.Bottom);main.Children.Add(footer);
   list=new ListBox{Background=Ui.B("#10191F"),Foreground=Ui.B("#E3F0F0"),BorderBrush=Ui.B("#344650"),Padding=new Thickness(8),Margin=new Thickness(0,0,0,18)};list.MouseDoubleClick+=(s,e)=>Launch();main.Children.Add(list);
   manager=Ui.Dialog("Bubbl · aplikace",main,680,550);manager.ShowInTaskbar=true;manager.ResizeMode=ResizeMode.CanResize;manager.MinWidth=570;manager.MinHeight=500;manager.Closing+=(s,e)=>{if(!exiting){e.Cancel=true;manager.Hide();}};
   tray=new Forms.NotifyIcon{Icon=System.Drawing.SystemIcons.Application,Text="Bubbl",Visible=true};var menu=new Forms.ContextMenuStrip();menu.Items.Add("Otevřít přehled",null,(s,e)=>ShowManager());menu.Items.Add("Vyzkoušet bubliny",null,(s,e)=>Demo());menu.Items.Add("Skrýt ukázku",null,(s,e)=>{preview=false;overlayHide();});menu.Items.Add("Ukončit Bubbl",null,(s,e)=>Exit());tray.ContextMenuStrip=menu;tray.DoubleClick+=(s,e)=>ShowManager();
   timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(250)};timer.Tick+=(s,e)=>Poll();timer.Start();Refresh();ShowManager();
  }
  void overlayHide(){overlay.Conceal();}
  void Save(){try{if(db.profiles.Any(p=>!Store.Valid(p.nodes)))return;Store.Save(db);Refresh();}catch(Exception e){MessageBox.Show("Uložení selhalo: "+e.Message,"Bubbl");}}
  Profile Selected(){var item=list.SelectedItem as ListBoxItem;return item==null?null:item.Tag as Profile;}
  void Refresh(){var current=Selected();list.Items.Clear();foreach(var p in db.profiles){int count=p.nodes.Count(n=>n.id!="root"&&!n.done);var stack=new StackPanel{Margin=new Thickness(7)};stack.Children.Add(Ui.Text(p.name+"   ·   "+count+" otevřených",16));stack.Children.Add(Ui.Text(String.IsNullOrEmpty(p.exe)?"Ukázkový profil":p.exe,11));var item=new ListBoxItem{Content=stack,Tag=p};list.Items.Add(item);if(current==p)item.IsSelected=true;}if(list.SelectedIndex<0&&list.Items.Count>0)list.SelectedIndex=0;}
  void ShowManager(){if(overlay.Busy)return;preview=false;overlayHide();Refresh();if(!manager.IsVisible)manager.Show();if(manager.WindowState==WindowState.Minimized)manager.WindowState=WindowState.Normal;manager.Activate();}
  void Add(){var dialog=new OpenFileDialog{Title="Vyber spustitelný soubor programu nebo hry",Filter="Programy (*.exe)|*.exe",CheckFileExists=true};if(dialog.ShowDialog(manager)!=true)return;var path=dialog.FileName;if(db.profiles.Any(p=>String.Equals(p.exe,path,StringComparison.OrdinalIgnoreCase))){MessageBox.Show("Tento program už má profil.","Bubbl");return;}var name=Path.GetFileNameWithoutExtension(path);var pnew=new Profile{id=Guid.NewGuid().ToString("N"),name=name,exe=path,args="",nodes=new List<Note>{new Note{id="root",text=name,x=500,y=330}}};db.profiles.Add(pnew);Save();foreach(ListBoxItem i in list.Items)if(i.Tag==pnew)i.IsSelected=true;EditProfile();}
  void EditProfile(){var p=Selected();if(p==null)return;var panel=new StackPanel{Margin=new Thickness(20)};panel.Children.Add(Ui.Text("Název profilu"));var name=Ui.Field(p.name);panel.Children.Add(name);panel.Children.Add(Ui.Text("Cesta k EXE (prázdná pro ukázku)"));var exe=Ui.Field(p.exe);panel.Children.Add(exe);panel.Children.Add(Ui.Text("Argumenty spuštění (volitelné)"));var args=Ui.Field(p.args);panel.Children.Add(args);var w=Ui.Dialog("Bubbl · profil",panel,510,340);w.Owner=manager;var row=new WrapPanel();panel.Children.Add(row);row.Children.Add(Ui.Btn("Uložit",()=>{if(String.IsNullOrWhiteSpace(name.Text))return;string path=exe.Text.Trim();if(path!=""&&!File.Exists(path)){MessageBox.Show("EXE soubor nebyl nalezen.");return;}if(path!=""&&db.profiles.Any(a=>a!=p&&String.Equals(a.exe,path,StringComparison.OrdinalIgnoreCase))){MessageBox.Show("Tento EXE už má profil.");return;}var root=p.nodes.First(n=>n.id=="root");if(root.text==p.name)root.text=name.Text.Trim();p.name=name.Text.Trim();p.exe=path;p.args=args.Text;Save();w.Close();}));row.Children.Add(Ui.Btn("Zrušit",()=>w.Close()));w.ShowDialog();}
  void Launch(){var p=Selected();if(p==null)return;if(String.IsNullOrEmpty(p.exe)){Preview(p);return;}try{Process.Start(new ProcessStartInfo(p.exe,p.args??""){WorkingDirectory=Path.GetDirectoryName(p.exe),UseShellExecute=true});manager.Hide();}catch(Exception e){MessageBox.Show(e.Message,"Bubbl · spuštění");}}
  void Remove(){var p=Selected();if(p==null)return;if(MessageBox.Show("Odstranit profil a všechny jeho poznámky?","Bubbl",MessageBoxButton.YesNo)==MessageBoxResult.Yes){db.profiles.Remove(p);Save();}}
  void Import(){var p=Selected();if(p==null){MessageBox.Show("Nejprve přidej program nebo vytvoř ukázku.","Bubbl");return;}var f=new OpenFileDialog{Filter="JSON (*.json)|*.json"};if(f.ShowDialog(manager)!=true)return;try{var notes=Store.ReadNotes(f.FileName);if(MessageBox.Show("Nahradit strom profilu "+p.name+" importovanými poznámkami?","Bubbl",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;p.nodes=notes;Save();}catch(Exception e){MessageBox.Show(e.Message,"Bubbl · import");}}
  void Export(){var p=Selected();if(p==null)return;var f=new SaveFileDialog{Filter="JSON (*.json)|*.json",FileName="bubbl-notes.json"};if(f.ShowDialog(manager)!=true)return;try{File.WriteAllText(f.FileName,Store.Json.Serialize(new {version=1,nodes=p.nodes}));}catch(Exception e){MessageBox.Show(e.Message,"Bubbl · export");}}
  void Demo(){if(overlay.Busy)return;var p=db.profiles.FirstOrDefault(x=>x.id=="demo");if(p==null){try{var path=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Ukazka.json");p=new Profile{id="demo",name="Ukázka · Saladin",exe="",args="",nodes=Store.ReadNotes(path)};db.profiles.Add(p);Save();}catch(Exception e){MessageBox.Show(e.Message,"Bubbl · ukázka");return;}}Preview(p);}
  void Preview(Profile p){if(overlay.Busy)return;preview=true;IntPtr target=new WindowInteropHelper(manager).Handle;if(target==IntPtr.Zero)target=Native.GetForegroundWindow();manager.Hide();lastTarget=target;overlay.Present(p,target,true);}
  string Exe(uint pid){if(pid==cachedPid&&(DateTime.UtcNow-cachedAt).TotalSeconds<3)return cachedPath;cachedPid=pid;cachedAt=DateTime.UtcNow;cachedPath=null;try{using(var proc=Process.GetProcessById((int)pid))cachedPath=proc.MainModule.FileName;}catch{}return cachedPath;}
  void Poll(){if(exiting||preview||overlay.Busy)return;IntPtr h=Native.GetForegroundWindow();if(h==IntPtr.Zero){overlayHide();return;}uint pid;Native.GetWindowThreadProcessId(h,out pid);if(pid==self){if(manager.IsActive)overlayHide();return;}if(Native.IsIconic(h)||Native.Fullscreen(h)){overlayHide();return;}var path=Exe(pid);var p=path==null?null:db.profiles.FirstOrDefault(a=>!String.IsNullOrEmpty(a.exe)&&String.Equals(a.exe,path,StringComparison.OrdinalIgnoreCase));if(p==null){overlayHide();return;}lastTarget=h;overlay.Present(p,h,false);}
  const string RunKey=@"Software\Microsoft\Windows\CurrentVersion\Run";
  bool StartupEnabled(){using(var k=Registry.CurrentUser.OpenSubKey(RunKey)){return k!=null&&k.GetValue("Bubbl")!=null;}}
  void SetStartup(bool enable){using(var k=Registry.CurrentUser.CreateSubKey(RunKey)){if(enable)k.SetValue("Bubbl","\""+Process.GetCurrentProcess().MainModule.FileName+"\"",RegistryValueKind.String);else k.DeleteValue("Bubbl",false);}}
  void Exit(){exiting=true;timer.Stop();tray.Visible=false;tray.Dispose();app.Shutdown();}
 }
 public static class Program {
  [STAThread] public static void Main(){bool first;using(var mutex=new System.Threading.Mutex(true,"Local\\BubblDesktop01",out first)){if(!first){MessageBox.Show("Bubbl už běží. Najdeš ho v systémové liště.","Bubbl");return;}try{Native.SetProcessDPIAware();var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};app.DispatcherUnhandledException+=(s,e)=>{MessageBox.Show(e.Exception.ToString(),"Bubbl · chyba");e.Handled=true;};var controller=new Controller(app);app.Run();GC.KeepAlive(controller);}catch(Exception e){MessageBox.Show(e.ToString(),"Bubbl · chyba spuštění");}}}
 }
}
