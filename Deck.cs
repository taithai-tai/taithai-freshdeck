using System; using System.Drawing.Drawing2D;
using System.IO;
using System.Net;
using System.Linq;
using System.Drawing;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Windows.Forms;
using System.Threading.Tasks;
using Microsoft.Win32;
[assembly:AssemblyVersion("1.6.0.1")]
[assembly:AssemblyCompany("taithai.app")]
[assembly:AssemblyProduct("FreshDeck by taithai.app")]
class Deck:Form {
 const string home="https://taithai.app/freshdeck/", repo="https://github.com/taithai-tai/taithai-freshdeck";
 const string feed=home;
 const string run=@"Software\Microsoft\Windows\CurrentVersion\Run";
 static string local=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
 static string wing=local+@"\Microsoft\WindowsApps\winget.exe", exe=Application.ExecutablePath;
 static string pref=local+@"\taithai\FreshDeck";
 static string Read(string name){using(var s=new StreamReader(typeof(Deck).Assembly.GetManifestResourceStream(name)))return s.ReadToEnd().Trim();}
 static string Hash(byte[] b){using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(b)).Replace("-","");}
 static Version Verify(string line,byte[] data){
   var a=line.Trim().Split('|');
   using(var rsa=new RSACryptoServiceProvider()){
    rsa.PersistKeyInCsp=false;
    rsa.FromXmlString(Read("key"));
    if(a.Length!=3 || !rsa.VerifyData(Encoding.ASCII.GetBytes(a[0]+"|"+a[1]),"SHA256",Convert.FromBase64String(a[2])) || (data!=null && Hash(data)!=a[1]))throw new InvalidDataException();
   }
   return new Version(a[0]);
 }
 static bool Check(){
   ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
   using(var w=new WebClient()){
    var line=w.DownloadString(feed+"update.txt?check="+DateTime.UtcNow.Ticks);
    if(Verify(line,null)<=typeof(Deck).Assembly.GetName().Version)return false;
    var b=w.DownloadData(feed+"FreshDeck.exe?v="+Verify(line,null));
    Verify(line,b);
    var temp=exe+"."+Guid.NewGuid()+".tmp";
    File.WriteAllBytes(temp,b);
    Verify(line,File.ReadAllBytes(temp));
    File.Move(exe,temp+".old");
    try{File.Move(temp,exe);}catch{File.Move(temp+".old",exe);throw;}
    try{File.Delete(temp+".old");}catch(IOException){}catch(UnauthorizedAccessException){}
    return true;
   }
 }
 [STAThread] static int Main(string[] args){
   try{
    Application.EnableVisualStyles();
#if CI
    if(args.Contains("--ci-package")){
     var result=Package("7zip.7zip");
     if(result.Item1==0){
      if(VersionOf(ListApps(false),"7zip.7zip")==null)return 12;
      if(Maintain("7zip.7zip",false).Item1!=0||File.Exists(@"C:/Program Files/7-Zip/7z.exe"))return 13;
      result=Package("7zip.7zip");
     }
     File.WriteAllText("check.txt",result.Item1.ToString("X8")+" "+result.Item2);
     return result.Item1;
    }
#endif
    if(args.Contains("--tour")){using(var d=new Deck())d.Tour();return 0;}
    if(args.Contains("--test")){
     var b=File.ReadAllBytes(exe);var line=File.ReadAllText(Path.Combine(Application.StartupPath,"update.txt"));
     if(Verify(line,b)!=typeof(Deck).Assembly.GetName().Version)return 4;
     b[0]^=1;try{Verify(line,b);return 5;}catch(InvalidDataException){}
     for(int i=0;i<3;i++)using(var img=Scene(i,3840)){if(img.Height!=2160||img.GetPixel(1,1)==img.GetPixel(1,2100))return 8;} using(var d=new Deck()){
      d.Pick(new[]{0,2,3});d.Pick(new[]{0,3});if(d.selected.Count(x=>x)!=3)return 6;
      d.th=true;d.Translate();if(!d.install.Text.Contains("ตรวจรายการ"))return 7;
     }return 0;
    }
    bool first;
    using(var m=new System.Threading.Mutex(true,@"Local\taithaiFreshDeck",out first)){
     if(!first)return 0;
     try{foreach(var path in Directory.GetFiles(Application.StartupPath,Path.GetFileName(exe)+".*.tmp.old")){
      Guid guid;if(Guid.TryParseExact(path.Substring(exe.Length+1,path.Length-exe.Length-9),"D",out guid))File.Delete(path);
     }}catch(IOException){}catch(UnauthorizedAccessException){}
     if(args.Contains("--update")){Check();return 0;}
     Application.Run(new Deck());
     m.ReleaseMutex();
    }
    if(removeSelf)Process.Start(uninstaller);
    if(relaunch)Process.Start(exe);
    return 0;
   }catch(Exception e){if(args.Length==0)MessageBox.Show(e.Message,"FreshDeck");else if(args.Contains("--update")){try{Directory.CreateDirectory(pref);File.WriteAllText(pref+@"\last-error.txt",DateTime.Now+" "+e.GetType().Name);}catch{}}return 1;}
 }
 bool th=File.Exists(pref+@"\th")&&File.ReadAllText(pref+@"\th")!="en",busy;
 string T(string en,string thai){return th?thai:en;}
 static GraphicsPath Round(Rectangle r,int radius){
  int d=radius*2;var p=new GraphicsPath();
  p.AddArc(r.Left,r.Top,d,d,180,90);p.AddArc(r.Right-d,r.Top,d,d,270,90);
  p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);p.AddArc(r.Left,r.Bottom-d,d,d,90,90);p.CloseFigure();return p;
 }
  Button style,iconsButton,install,back,lang;
 CheckBox auto=new CheckBox();
 int theme,stage;
 bool demo,stop;
 string[][] apps=Read("catalog").Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries).Select(x=>x.Split('|')).ToArray();
 bool[] selected=new bool[12];
 int[][] sets={new[]{0,2,3,8},new[]{8,2,1},new[]{6,4,3},new[]{10,11,2},new[]{7,3,5,4}};
 string[] sites={"https://www.mozilla.org/firefox/new/","https://www.google.com/chrome/","https://www.7-zip.org/download.html","https://www.videolan.org/vlc/","https://discord.com/download","https://www.spotify.com/download/windows/","https://store.steampowered.com/about/","https://obsproject.com/download","https://www.libreoffice.org/download/download-libreoffice/","https://github.com/microsoft/PowerToys/releases","https://code.visualstudio.com/download","https://git-scm.com/download/win"};
 int[] queue=new int[0];
 string[] states=new string[12],errors=new string[12];
 Color mint=Color.FromArgb(140,252,229),ink=Color.FromArgb(9,19,42),slate=Color.FromArgb(33,49,65);
 Color Accent {get{return C(new[]{"#006D62","#8E3868","#465272"}[theme]);}}
 Color Navy {get{return C(new[]{"#102938","#35244D","#142246"}[theme]);}}
 static Color C(string s){return ColorTranslator.FromHtml(s);}
 Color muted=C("#344455"),paper=C("#F6F6F7");
 static void Box(Graphics g,Rectangle r,int radius,Color fill,Color border){
  g.SmoothingMode=SmoothingMode.AntiAlias;
  using(var path=Round(r,radius))using(var b=new SolidBrush(fill))using(var p=new Pen(border)){g.FillPath(b,path);g.DrawPath(p,path);}
 }
 static void Txt(Graphics g,string s,Rectangle r,int px,Color color,bool bold=false,bool center=false,string face="Segoe UI"){
  using(var f=new Font(face,px,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
      using(var br=new SolidBrush(color))
   using(var fmt=new StringFormat{Alignment=center?StringAlignment.Center:StringAlignment.Near,LineAlignment=StringAlignment.Center,FormatFlags=StringFormatFlags.NoWrap,Trimming=StringTrimming.EllipsisCharacter}){
    g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
    g.DrawString(s,f,br,r,fmt);
   }
 }
 float zoom=1;
 int Px(int n){return (int)Math.Round(n*zoom);}
 int Wd{get{return (int)(ClientSize.Width/zoom);}}
 int Ht{get{return (int)(ClientSize.Height/zoom);}}
 Rectangle R(int x,int y,int w,int h){return new Rectangle(Px(x),Px(y),Px(w),Px(h));}
 class Card:Button {
  public Action<Graphics,bool> paint; public float factor;
  bool over;
  public Card(){FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;Cursor=Cursors.Hand;DoubleBuffered=true;}
  protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);over=true;Invalidate();}
  protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);over=false;Invalidate();}
  protected override void OnPaint(PaintEventArgs e){
   e.Graphics.Clear(BackColor);e.Graphics.ScaleTransform(factor,factor);paint(e.Graphics,Enabled&&over);
   e.Graphics.ResetTransform();if(Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(e.Graphics,new Rectangle(4,4,Width-8,Height-8));
  }
 }
 Card Make(int x,int y,int w,int h,string text,Action click,Action<Graphics,bool> draw){
  var b=new Card{factor=zoom,Bounds=R(x,y,w,h),Text=text,AccessibleName=text,paint=draw,BackColor=x<200?Navy:paper};
  b.Click+=(s,e)=>{try{click();}catch(Exception err){MessageBox.Show(this,err.Message,"FreshDeck");}};
  if(h==46)Controls.Add(b);return b;
 }
 Card Btn(int x,int y,int w,string text,Action click,bool primary=false,string glyph=""){
  bool nav=x<200;
  Card b=null;
  b=Make(x,y,w,46,text,click,(g,hover)=>{
   bool active=nav&&(stage==3?y==269:y==110);
   Color bg=nav?(active||hover?C(new[]{"#27505E","#54365D","#2F416C"}[theme]):Navy):primary?(b.Enabled?(hover?Accent:C("#202023")):C("#DDE5EC")):hover?C("#E4EBF1"):paper;
   Box(g,new Rectangle(1,1,w-3,43),11,bg,nav?Navy:primary?bg:C("#CFD7DE"));
   if(nav)Txt(g,glyph,new Rectangle(14,0,25,46),18,active?mint:Color.White,false,false,"Segoe MDL2 Assets");
   Txt(g,b.Text,new Rectangle(nav?46:3,0,w-(nav?48:6),46),16,nav||primary&&b.Enabled?Color.White:primary?muted:Navy,primary||active,!nav);
  });return b;
 }
 Bitmap art;
 int done;
 protected override void OnPaint(PaintEventArgs e){
  var g=e.Graphics;
  g.ScaleTransform(zoom,zoom);
  using(var brush=new SolidBrush(Navy))g.FillRectangle(brush,0,0,202,Ht);
  g.DrawImage(art,new Rectangle(0,Math.Max(420,Ht-255),202,255),new Rectangle(new[]{690,440,200}[theme],0,713,900),GraphicsUnit.Pixel);
  for(int k=2;k>=0;k--)Box(g,new Rectangle(26-k*3,30+k*5,27,21),6,new[]{mint,C("#65ACBD"),C("#50708B")}[k],Navy);
  Txt(g,"FreshDeck",new Rectangle(63,19,135,31),22,Color.White,true);
  Txt(g,"by taithai.app",new Rectangle(64,47,128,21),13,C("#D2DFEC"));
  Txt(g,typeof(Deck).Assembly.GetName().Version.ToString(2)+"   /   PREVIEW",new Rectangle(21,Ht-32,160,25),12,Color.White,true);
  if(stage==3){
   Txt(g,T("Installed apps","แอปที่ติดตั้ง"),new Rectangle(232,18,455,52),31,Navy,true);
   Txt(g,scanNote,new Rectangle(232,77,Wd-256,40),17,slate,true);
   Txt(g,T("Library only","เฉพาะแอปในคลัง"),new Rectangle(232,Ht-62,Wd-620,46),16,Navy,true);return;
  }
  string[] names=th?new[]{"เลือกแอป","ตรวจรายการ","ติดตั้ง"}:new[]{"Choose","Review","Install"};
  for(int i=0;i<3;i++){
   int x=232+i*161;var color=i<=stage?Accent:muted;
   Box(g,new Rectangle(x,26,24,24),12,i<=stage?Accent:paper,color);
   Txt(g,i<stage?"✓":(i+1).ToString(),new Rectangle(x,25,24,25),13,i<=stage?Color.White:muted,true,true);
   Txt(g,names[i],new Rectangle(x+33,20,100,35),14,color,true);
   if(i<2)g.DrawLine(Pens.LightSteelBlue,x+122,38,x+145,38);
  }
  string title=stage==0?T("Discover apps","สำรวจแอป"):stage==1?T("Review your list","ตรวจรายการก่อนติดตั้ง"):busy?T("Installing apps","กำลังติดตั้งแอป"):T("Installation results","ผลการติดตั้ง");
  Txt(g,title,new Rectangle(231,64,790,50),32,Navy,true);
  string note=stage==0?T("Choose a pack or add individual apps. Review before installing.","เพิ่มทั้งชุดหรือเลือกทีละแอป แล้วตรวจรายการก่อนติดตั้ง"):stage==1?T("Remove unwanted apps. Existing apps will not be upgraded.","เอาแอปที่ไม่ต้องการออกได้ แอปที่มีอยู่แล้วจะไม่ถูกอัปเดต"):busy?T("Windows may ask for permission. Keep FreshDeck open.","Windows อาจขอสิทธิ์ระหว่างติดตั้ง กรุณาเปิด FreshDeck ไว้"):T("Select a failed app for details and a link to the publisher.","กดแอปที่ไม่สำเร็จเพื่อดูรายละเอียดและเปิดเว็บผู้พัฒนา");
  int W=Wd,H=Ht;
  if(stage==2&&busy&&current>=0)note=apps[current][0]+"  ·  "+(done+1)+" / "+queue.Length+"    "+watch.Elapsed.ToString(@"mm\:ss")+T("   Check for Windows prompts","   ตรวจคำขอสิทธิ์จาก Windows");
  if(stage==2&&!busy)note=T("Installed ","ติดตั้งแล้ว ")+success+T("    Skipped ","    ข้าม ")+skipped+T("    Failed ","    ไม่สำเร็จ ")+queue.Count(i=>errors[i]!=null)+T("    Pending ","    รอทำต่อ ")+(queue.Length-done);
  Txt(g,note,new Rectangle(232,111,W-254,29),15,muted);
  if(stage==2){
   Box(g,new Rectangle(232,149,W-262,8),4,C("#DCE4EC"),C("#DCE4EC"));
   if(done>0)Box(g,new Rectangle(232,149,(W-262)*done/queue.Length,8),4,Accent,Accent);
  }
  g.DrawLine(Pens.LightGray,232,H-77,W-26,H-77);
  int count=selected.Count(v=>v);
  string summary=stage==2?done+" / "+queue.Length:count==0?T("Select an app","เลือกอย่างน้อย 1 แอป"):T("Selected  ","เลือกแล้ว  ")+count;
  Txt(g,summary,new Rectangle(232,H-62,W-622,46),16,Navy,true);
 }

 static bool removeSelf,relaunch;
 static readonly string uninstaller=Path.Combine(Application.StartupPath,"unins000.exe");
 static readonly Version version=typeof(Deck).Assembly.GetName().Version;
 Version available;
 bool looking,scanning;
 string[] installed=new string[12],updates=new string[12];
 string scanNote="";
 static string VersionOf(string output,string id,bool latest=false){
  var hit=Regex.Match(output,@"(?im)[ \t]+"+Regex.Escape(id)+@"[ \t]+(\S+)"+(latest?@"[ \t]+(\S+)":""));
  return hit.Success?hit.Groups[latest?2:1].Value:null;
 }
 static string ListApps(bool newer){
  var result=Run("list --source winget --disable-interactivity"+(newer?" --upgrade-available":""));
  if(newer&&unchecked((uint)result.Item1)==0x8a150014)return "";
  if(result.Item1!=0)throw new IOException("WinGet 0x"+result.Item1.ToString("X8"));
  return result.Item2;
 }
 static Tuple<int,string> Maintain(string id,bool upgrade){
  if(!Regex.IsMatch(id,@"^[a-zA-Z0-9][a-zA-Z0-9._-]+$"))throw new InvalidDataException();
  return Run((upgrade?"upgrade --accept-package-agreements":"uninstall")+" --id "+id+" --exact --source winget --silent --disable-interactivity");
 }
 async void CheckNew(bool explicitCheck){
  if(demo||looking||busy)return;
  looking=true;
  try{
   var v=await Task.Run(()=>{
    ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
    using(var w=new WebClient())return Verify(w.DownloadString(feed+"update.txt?check="+DateTime.UtcNow.Ticks),null);
   });
   if(IsDisposed)return;
   available=v>version?v:null;
   if(explicitCheck&&available==null)MessageBox.Show(this,T("FreshDeck is up to date.","FreshDeck เป็นรุ่นล่าสุดแล้ว"));
  }catch{if(explicitCheck&&!IsDisposed)MessageBox.Show(this,T("Cannot check FreshDeck updates.","ตรวจรุ่นใหม่ของ FreshDeck ไม่ได้"));}
  finally{
   looking=false;
   if(!IsDisposed){Controls["notice"].Visible=available!=null;if(stage==3&&!busy)Populate();}
  }
 }
 bool Confirm(string msg){
  return MessageBox.Show(this,msg,"FreshDeck",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes;
 }
 async void SelfUpdate(){
  if(busy||demo||available==null||!Confirm(T("Update and restart FreshDeck? Your selection will be cleared.","อัปเดตและเปิด FreshDeck ใหม่หรือไม่ รายการที่เลือกไว้จะถูกล้าง")+"\n"+available))return;
  busy=true;Enabled=false;UseWaitCursor=true;
  try{relaunch=await Task.Run(()=>Check());if(!relaunch)available=null;}
  catch{MessageBox.Show(T("Could not verify or replace the app. Please use the installer.","ตรวจไฟล์หรืออัปเดตไม่ได้ กรุณาใช้ตัวติดตั้ง"));Process.Start(home);}
  finally{busy=false;Enabled=true;UseWaitCursor=false;if(relaunch)Close();else Translate();}
 }
 void RemoveSelf(){
  if(busy||demo)return;
  var registered=Convert.ToString(Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Uninstall\Taithai.FreshDeck_is1","UninstallString","")).Trim('"');
  if(!File.Exists(uninstaller)||!String.Equals(registered,uninstaller,StringComparison.OrdinalIgnoreCase)){
   MessageBox.Show(this,T("No matching FreshDeck installer found. Check Windows Installed apps. Portable copies have no uninstaller.","ไม่พบตัวถอนที่ตรงกัน โปรดตรวจในแอปที่ติดตั้งของ Windows รุ่นพกพาไม่มีตัวถอน"));
   Process.Start("ms-settings:appsfeatures");return;
  }
  if(Confirm(T("Close and uninstall FreshDeck? Other apps will stay installed.","ปิดและถอน FreshDeck หรือไม่ แอปอื่นที่ติดตั้งไว้จะยังอยู่"))){removeSelf=true;Close();}
 }
 async void ScanApps(){
  if(scanning||busy||demo)return;
  scanning=true;stage=3;installed=new string[apps.Length];updates=new string[apps.Length];
  scanNote=T("Checking installed apps…","กำลังตรวจแอปที่ติดตั้ง…");Translate();
  try{
   var all=await Task.Run(()=>ListApps(false));
   if(IsDisposed)return;
   for(int i=0;i<apps.Length;i++)installed[i]=VersionOf(all,apps[i][1]);
   var newer=await Task.Run(()=>ListApps(true));
   if(IsDisposed)return;
   for(int i=0;i<apps.Length;i++)if(installed[i]!=null)updates[i]=VersionOf(newer,apps[i][1],true);
   scanNote=T("Found in library: ","พบในคลัง ")+installed.Count(v=>v!=null)+T("    Updates: "," แอป    มีอัปเดต ")+updates.Count(v=>v!=null);
  }catch{scanNote=T("WinGet check incomplete. Try again or use Windows Settings.","ตรวจไม่ครบ ลองใหม่หรือเปิดการตั้งค่า Windows");}
  finally{scanning=false;if(!IsDisposed&&stage==3)Translate();}
 }
 async void Manage(int i,bool upgrade){
  if(busy||scanning||demo||installed[i]==null||upgrade&&updates[i]==null)return;
  string prompt=upgrade?T("Update and accept the publisher’s license for ","อัปเดตและยอมรับเงื่อนไขของผู้พัฒนาสำหรับ "):T("Uninstall from this computer? Save your work first.\n","ถอนการติดตั้งจากเครื่องนี้หรือไม่ บันทึกงานก่อนดำเนินการ\n");
  if(!Confirm(prompt+apps[i][0]+"\n"+apps[i][1]+(upgrade?"\n"+installed[i]+" → "+updates[i]+"\n"+sites[i]:"")))return;
  busy=true;scanNote=(upgrade?T("Updating ","กำลังอัปเดต "):T("Uninstalling ","กำลังถอนการติดตั้ง "))+apps[i][0]+"…";Translate();
  try{
   var r=await Task.Run(()=>Maintain(apps[i][1],upgrade));
   if(r.Item1==0){selected[i]=false;MessageBox.Show(this,apps[i][0]+(upgrade?T(" updated"," อัปเดตแล้ว"):T(" uninstalled"," ถอนแล้ว")));}
   else MessageBox.Show(this,apps[i][0]+" · WinGet 0x"+r.Item1.ToString("X8")+"\n"+r.Item2);
  }catch(Exception ex){MessageBox.Show(this,ex.Message);}
  finally{busy=false;ScanApps();}
 }
 void Row(int i,int y,int w){
  bool self=i<0,has=self?available!=null:updates[i]!=null;
  string name=self?"FreshDeck":apps[i][0];
  string v=self?version.ToString(2):installed[i];
  if(has)v+="  →  "+(self?available.ToString():updates[i]);
  var head=Make(0,y,w,90,name,()=>{},(g,h)=>{
   Box(g,new Rectangle(1,1,w-3,87),15,Color.White,C("#BCCAD4"));
   if(!self)g.DrawImage(logos[i],16,21,48,48);
   else for(int k=2;k>=0;k--)Box(g,new Rectangle(24-k*3,23+k*6,36,28),8,new[]{mint,C("#65ACBD"),C("#50708B")}[k],Navy);
   Txt(g,name,new Rectangle(80,10,w-370,34),20,Navy,true);
   Txt(g,v,new Rectangle(80,44,w-368,32),16,muted);
  });
  head.TabStop=false;head.Cursor=Cursors.Default;head.BackColor=paper;shelf.Controls.Add(head);
  Action<bool> add=up=>{
   string label=up?T("Update","อัปเดต"):T("Uninstall","ถอนการติดตั้ง");
   var b=Make(w-(up?278:159),y+19,up?111:144,52,label,()=>{
    if(self){if(up)SelfUpdate();else RemoveSelf();}else Manage(i,up);
   },(g,h)=>{
    var c=up?C("#FFB27D"):C("#A72534");
    Box(g,new Rectangle(1,1,(up?111:144)-3,49),13,up?c:h?C("#FFE8EB"):Color.White,c);
    Txt(g,label,new Rectangle(0,0,up?111:144,52),16,up?Navy:c,true,true);
   });
   b.AccessibleName=label+" "+name;b.Enabled=!busy&&!scanning;b.BackColor=Color.White;shelf.Controls.Add(b);b.BringToFront();
  };
  if(has)add(true);add(false);
 }
 Panel shelf;
 TextBox search;
 string query="";
 int current=-1,success,skipped;
 Stopwatch watch=new Stopwatch();
 Timer clock=new Timer{Interval=1000};
 bool building;
 protected override void OnResize(EventArgs e){
  base.OnResize(e);
  if(!building&&shelf!=null&&!shelf.IsDisposed&&WindowState!=FormWindowState.Minimized){Arrange();Invalidate();}
 }
 protected override bool ProcessCmdKey(ref Message m,Keys k){
  if(stage==0&&search!=null){
   if(k==(Keys.Control|Keys.F)){search.Focus();search.SelectAll();return true;}
   if(k==Keys.Escape&&query.Length>0){search.Clear();return true;}
  }
  return base.ProcessCmdKey(ref m,k);
 }
 Deck(){
  Text="FreshDeck by taithai.app";DoubleBuffered=true;AutoScaleMode=AutoScaleMode.None;AutoScroll=false;BackColor=paper;ResizeRedraw=true;
  var area=Screen.PrimaryScreen.WorkingArea;
  using(var g=Graphics.FromHwnd(IntPtr.Zero))zoom=Math.Max(1,Math.Min(g.DpiX/96f,Math.Min((area.Width-32)/790f,(area.Height-65)/490f)));
  MinimumSize=SizeFromClientSize(new Size(Px(790),Px(490)));ClientSize=new Size(Math.Min(Px(1190),area.Width-40),Math.Min(Px(780),area.Height-60));StartPosition=FormStartPosition.CenterScreen;
  clock.Tick+=(s,e)=>Invalidate(R(220,110,Wd-220,32));
  Disposed+=(s,e)=>clock.Dispose();
  int.TryParse(File.Exists(pref+"/theme")?File.ReadAllText(pref+"/theme"):"0",out theme);if(theme<0||theme>2)theme=0;
  auto.Checked=(string)Registry.GetValue(@"HKEY_CURRENT_USER\"+run,"taithaiFreshDeck",null)=="\""+exe+"\" --update";
  Shown+=(s,e)=>CheckNew(false);
  FormClosing+=(s,e)=>{if(busy&&stage==3){e.Cancel=true;MessageBox.Show(T("Wait for the current operation.","กรุณารอให้ทำรายการเสร็จ"));return;}if(busy){stop=true;e.Cancel=true;MessageBox.Show(T("Closing is available after the current app finishes.","ปิดได้เมื่อแอปปัจจุบันติดตั้งเสร็จ ระบบจะหยุดคิวให้"));}};
  Translate();
 }
 protected override void Dispose(bool disposing){if(disposing&&art!=null){art.Dispose();art=null;}base.Dispose(disposing);}
 void ChangeTheme(int n){theme=n;if(!demo){Directory.CreateDirectory(pref);File.WriteAllText(pref+"/theme",n.ToString());}Translate();}
 void Count(){
  int n=selected.Count(v=>v);
  if(stage<2){
   install.Enabled=n>0&&(stage==0||agree.Checked);
   install.Text=(stage==0?T("Review selection","ตรวจรายการ"):T("Install","ติดตั้ง"))+"  ("+n+")   →";
   if(stage==1&&!agree.Checked)install.Text=T("Accept terms first","ติ๊กยอมรับเงื่อนไขก่อน");install.AccessibleName=install.Text;back.Enabled=n>0||stage==1;
  }
  Invalidate(true);
 }
 void Translate(){
  building=true;SuspendLayout();
  while(Controls.Count>0)Controls[0].Dispose();
  if(art!=null)art.Dispose();art=Scene(theme,1600);
  Btn(12,110,178,T("App library","คลังแอป"),()=>{stage=0;Translate();},false,"\uE71D");
  Btn(12,165,178,T("Wallpaper","ภาพพื้นหลัง"),Studio,false,"\uE91B");
  iconsButton=Btn(12,217,178,T("Desktop icons","ไอคอนหน้าจอ"),IconsMenu,false,"\uECAA");
  Btn(12,269,178,T("Installed apps","แอปที่ติดตั้ง"),ScanApps,false,"\uE713");
  style=Btn(12,321,178,T("Settings","การตั้งค่า"),Options,false,"\uE790");
  auto.Text=T("Update at sign-in","อัปเดตเมื่อเข้าสู่ระบบ");
  Btn(12,373,178,T("Help","ช่วยเหลือ"),HelpMenu,false,"\uE897");
  var notice=Btn(12,425,178,T("Update now","อัปเดตเลย"),SelfUpdate,false,"\uE895");notice.Name="notice";notice.Visible=available!=null;
  lang=Btn(906,14,110,T("ไทย","English"),()=>{th=!th;if(!demo){Directory.CreateDirectory(pref);File.WriteAllText(pref+"/th",th?"th":"en");}Translate();});
  shelf=new Panel{AutoScroll=true,BackColor=paper};Controls.Add(shelf);
  if(stage==0){
   search=new TextBox{Font=new Font("Segoe UI",Px(19),GraphicsUnit.Pixel),Text=query,AccessibleName=T("Search apps","ค้นหาแอป")};
   Controls.Add(search);
   search.TextChanged+=(s,e)=>{query=search.Text;Populate();};
   Controls.Add(new Label{Name="find",Text=T("Search • Ctrl+F","ค้นหา • Ctrl+F"),ForeColor=muted,AutoSize=true,Font=new Font("Segoe UI",Px(14),GraphicsUnit.Pixel)});
   Btn(700,65,57,"×",()=>{search.Clear();search.Focus();}).Name="clear";
  }else if(stage==1){
   agree=new CheckBox{Text=T("I accept the WinGet source and selected apps’ license terms.","ฉันยอมรับเงื่อนไขของแหล่งดาวน์โหลด WinGet และแอปที่เลือก"),Font=new Font("Segoe UI",Px(16),GraphicsUnit.Pixel),ForeColor=Navy};
   Controls.Add(agree);agree.CheckedChanged+=(s,e)=>Count();
   Btn(839,508,142,T("License details","ดูเงื่อนไข"),Terms).Name="terms";
  }
  if(stage==3){
   Btn(560,594,160,T("Windows apps","แอปใน Windows"),()=>Process.Start("ms-settings:appsfeatures"));
   Btn(775,594,184,T("Check again","ตรวจอีกครั้ง"),()=>{ScanApps();CheckNew(true);},true).Enabled=!scanning;
   if(busy)foreach(Control c in Controls)c.Enabled=false;
  }else if(stage<2){
   back=Btn(576,594,140,stage==0?T("Clear list","ล้างรายการ"):T("Back","ย้อนกลับ"),()=>{if(stage==0)Array.Clear(selected,0,selected.Length);stage=0;Translate();});
   install=Btn(775,594,212,"",()=>{if(stage==0){stage=1;Translate();}else Install();},true);
  }else if(busy){
   foreach(Control c in Controls)if(c!=shelf)c.Enabled=false;
   back=Btn(745,594,255,T("Stop after this app","หยุดหลังแอปนี้"),()=>{stop=true;back.Text=T("Stopping after this app","จะหยุดหลังจบแอปนี้");back.Enabled=false;},true);
  }else{
   if(selected.Any(v=>v))Btn(560,594,203,queue.Length==done?T("Review failed apps","ตรวจแอปที่ไม่สำเร็จ"):T("Review remaining","ตรวจแอปที่เหลือ"),()=>{stage=1;Translate();});
   Btn(775,594,140,T("Done","เสร็จสิ้น"),()=>{stage=0;Translate();},true);
  }
  foreach(Control c in Controls)if(c.Top==Px(594))c.Name=c.Left==Px(775)?"next":"prev";
  building=false;Arrange();Count();ResumeLayout();Refresh();
 }
 CheckBox agree;
 void Arrange(){
  int w=Wd,h=Ht;
  lang.Left=Px(w-138);
  if(stage==0){
   int sw=Math.Min(330,w-610);
   search.Bounds=R(w-sw-95,78,sw,31);
   Controls["find"].Location=new Point(search.Left-2,Px(56));
   Controls["clear"].Location=new Point(Px(w-84),Px(68));
  }
  if(stage==1){
   agree.Bounds=R(232,h-138,w-410,57);
   Controls["terms"].Location=new Point(Px(w-170),Px(h-132));
  }
  var next=Controls["next"];var prev=Controls["prev"];
  if(next!=null)next.Location=new Point(Px(w-28)-next.Width,Px(h-62));
  if(prev!=null)prev.Location=new Point((next==null?Px(w-28):next.Left-Px(10))-prev.Width,Px(h-62));
  int top=stage==2?171:148;
  shelf.Bounds=R(230,top,w-245,h-top-(stage==1?143:83));
  Populate();
 }
 bool Match(int i){
  string[] alias={"ไฟร์ฟอกซ์ เว็บ web","โครม เว็บ web","แตกไฟล์ zip งาน work","หนัง วิดีโอ media","ดิสคอร์ด เกม games","ฟังเพลง media","สตีม แชต chat","สตรีม creator","ออฟฟิศ พิมพ์งาน work","windows tools","เขียนโปรแกรม coding","โค้ด coding"};
  return (String.Join(" ",apps[i])+" "+alias[i]).IndexOf(query.Trim(),StringComparison.OrdinalIgnoreCase)>=0;
 }
 void Populate(){
  shelf.SuspendLayout();shelf.AutoScrollPosition=Point.Empty;
  while(shelf.Controls.Count>0)shelf.Controls[0].Dispose();
  int width=(int)(shelf.Width/zoom)-22,cols=Math.Min(3,Math.Max(1,width/276)),y=0;
  if(stage==3){
   Row(-1,0,width-6);int row=1;
   foreach(int i in Enumerable.Range(0,apps.Length).Where(k=>installed[k]!=null).OrderByDescending(k=>updates[k]!=null))Row(i,row++*100,width-6);
   shelf.ResumeLayout(true);return;
  }
  int step=width/cols;
  if(stage==0&&query.Trim()==""){
   for(int i=0;i<sets.Length;i++)Pack(i,i%cols*step,i/cols*84,step-10);
   y=((sets.Length+cols-1)/cols)*84+6;
  }
  int[] items=stage==2?queue:Enumerable.Range(0,apps.Length).Where(i=>stage==0?Match(i):selected[i]).ToArray();
  if(stage==0){
   string title=items.Length==0?T("No matches. Try another name or press Esc.","ไม่พบแอป ลองคำอื่นหรือกด Esc"): (query.Trim()==""?T("All apps","แอปทั้งหมด"):T("Results","ผลการค้นหา"))+"   ·   "+items.Length;
   shelf.Controls.Add(new Label{Text=title,Bounds=R(0,y,width,35),Font=new Font("Segoe UI",12,FontStyle.Bold),ForeColor=Navy});
   y+=38;
  }
  for(int p=0;p<items.Length;p++)AppCard(items[p],p%cols*step,y+p/cols*89,step-10);
  shelf.ResumeLayout(true);
 }
 void Pack(int i,int x,int y,int w){
  string name=(th?new[]{"เริ่มต้นกับคอมใหม่","เรียนและงาน","เล่นเกม","เขียนโค้ด","สร้างคอนเทนต์"}:new[]{"New PC","Study & work","Gaming","Developer","Creator"})[i];
  string names=String.Join(" · ",sets[i].Select(j=>apps[j][0].Replace(" Studio","")));
  var b=Make(x,y,w,76,name+" "+names,()=>Pick(sets[i]),(g,h)=>{
   int n=sets[i].Count(j=>!selected[j]);
   var tint=C(new[]{"#FFBC9C","#E9E6FF","#DDF3EC","#DAEAFD","#FFE4EC"}[i]);
   Box(g,new Rectangle(1,1,w-3,73),16,tint,n==0||h?Accent:tint);
   Txt(g,name,new Rectangle(15,7,w-88,30),17,Navy,true);
   Txt(g,n==0?"✓":"+ "+n,new Rectangle(w-68,7,54,30),16,Navy,true,true);
   Txt(g,names,new Rectangle(15,37,w-24,29),15,slate);
  });b.BackColor=paper;shelf.Controls.Add(b);
 }
 void AppCard(int i,int x,int y,int w){
  Card card=Make(x,y,w,80,apps[i][0],()=>{
   if(stage==2){if(!busy&&errors[i]!=null)Details(i);return;}
   selected[i]=!selected[i];if(stage==1)Translate();else Count();
  },(g,h)=>{
   bool on=stage==0&&selected[i];
   Box(g,new Rectangle(1,1,w-3,77),16,on?C("#E1F5EF"):Color.White,on||h?Accent:C("#DEE2E7"));
   g.DrawImage(logos[i],15,18,44,44);
   Txt(g,apps[i][0],new Rectangle(71,12,w-143,27),19,Navy,true);
   Txt(g,stage==2?states[i]:apps[i][th?3:2],new Rectangle(71,39,w-79,26),16,stage==2&&errors[i]!=null?Color.Firebrick:muted);
   if(stage==0){
    Box(g,new Rectangle(w-79,12,67,27),13,on?Accent:C("#EFF2F5"),on?Accent:C("#EFF2F5"));
    Txt(g,on?T("✓ Added","✓ เลือก"):T("+ Add","+ เพิ่ม"),new Rectangle(w-79,12,67,27),14,on?Color.White:Accent,true,true);
   }else Txt(g,stage==1?T("Remove","เอาออก"):errors[i]!=null?"↗":"",new Rectangle(w-86,8,80,30),15,Accent,true,true);
  });
  card.BackColor=paper;shelf.Controls.Add(card);
  if(stage==0)card.AccessibleDescription=apps[i][th?3:2];if(stage==1)card.AccessibleName=T("Remove ","เอาออก ")+apps[i][0];
  if(stage==2&&errors[i]==null)card.Cursor=Cursors.Default;
 }
 void HelpMenu(){
  var m=new ContextMenuStrip();
  m.Items.Add(T("Check WinGet","ตรวจ WinGet"),null,async(s,e)=>{
   try{var r=await Task.Run(()=>Run("--version"));MessageBox.Show("WinGet "+r.Item2);}
   catch{MessageBox.Show(T("Install or update App Installer.","ติดตั้งหรืออัปเดต App Installer"));}
  });
  m.Items.Add("Microsoft App Installer",null,(s,e)=>Process.Start(store));
  m.Items.Add("Quick Assist",null,(s,e)=>{
   if(MessageBox.Show(T("Share only with someone you trust. Open Quick Assist?","แชร์กับคนที่ไว้ใจเท่านั้น เปิด Quick Assist หรือไม่"),"FreshDeck",MessageBoxButtons.OKCancel)==DialogResult.OK)
    Process.Start(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"explorer.exe"),@"shell:AppsFolder\MicrosoftCorporationII.QuickAssist_8wekyb3d8bbwe!App");
  });
  m.Items.Add("Quick Assist · Microsoft Store",null,(s,e)=>Process.Start("https://apps.microsoft.com/detail/9P7BP5VNWKX5"));
  m.Show(this,Px(190),Px(372));
 }
 const string store="https://apps.microsoft.com/detail/9nblggh4nns1";
 void Terms(){
  var m=new ContextMenuStrip();
  m.Items.Add("WinGet",null,(s,e)=>Process.Start("https://github.com/microsoft/winget-cli/tree/master/doc"));
  for(int j=0;j<12;j++){int i=j;if(selected[i])m.Items.Add(apps[i][0],null,(s,e)=>Process.Start(sites[i]));}
  m.Show(Controls["terms"],0,0);
 }
 static Tuple<int,string> Run(string args){
  var info=new ProcessStartInfo(wing,args){UseShellExecute=false,CreateNoWindow=true,WorkingDirectory=Environment.SystemDirectory,
    RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true,StandardOutputEncoding=Encoding.UTF8,StandardErrorEncoding=Encoding.UTF8};
  using(var p=Process.Start(info)){
   p.StandardInput.Close();
   var output=p.StandardOutput.ReadToEndAsync();var error=p.StandardError.ReadToEndAsync();
   if(!p.WaitForExit(args=="--version"?10000:args.StartsWith("list ")?45000:900000)||!Task.WaitAll(new Task[]{output,error},3000))throw new TimeoutException();
   if(args.StartsWith("list "))return Tuple.Create(p.ExitCode,output.Result);
   string msg=Regex.Replace(output.Result+"\n"+error.Result,@"\s+"," ").Trim();
   return Tuple.Create(p.ExitCode,msg.Substring(Math.Max(0,msg.Length-380)));
  }
 }
 static Tuple<int,string> Package(string id){
  if(!Regex.IsMatch(id,@"^[a-zA-Z0-9][a-zA-Z0-9._-]+$"))throw new InvalidDataException();
  return Run("install --id "+id+" --exact --source winget --no-upgrade --silent --disable-interactivity --accept-source-agreements --accept-package-agreements");
 }
 void Details(int i){
  if(MessageBox.Show(this,errors[i]+"\n\n"+T("Open the publisher’s download page?","เปิดหน้าดาวน์โหลดของผู้พัฒนาหรือไม่"),apps[i][0],MessageBoxButtons.YesNo)==DialogResult.Yes)Process.Start(sites[i]);
 }
 async void Install(){
  if(busy||!agree.Checked||!selected.Any(v=>v))return;
  busy=true;stop=false;
  foreach(Control c in Controls)c.Enabled=false;
  install.Text=T("Checking WinGet…","กำลังตรวจ WinGet…");
  try{
   var probe=await Task.Run(()=>Run("--version"));
   if(probe.Item1!=0)throw new IOException();
  }catch{
   busy=false;Translate();
   if(MessageBox.Show(T("WinGet is unavailable. Update App Installer in Microsoft Store?","WinGet ยังไม่พร้อม เปิด Microsoft Store เพื่ออัปเดต App Installer หรือไม่"),"FreshDeck",MessageBoxButtons.YesNo)==DialogResult.Yes)Process.Start(store);
   return;
  }
  if(stop){busy=false;Translate();return;}
  stage=2;done=success=skipped=0;
  queue=Enumerable.Range(0,12).Where(i=>selected[i]).ToArray();
  foreach(int i in queue){states[i]=T("Waiting","รอคิว");errors[i]=null;}
  Translate();
  bool missing=false;
  foreach(int i in queue){
   if(stop){states[i]=T("Stopped","หยุดแล้ว");continue;}
   current=i;watch.Restart();clock.Start();shelf.ScrollControlIntoView(shelf.Controls[done]);states[i]=T("Installing…","กำลังติดตั้ง…");Refresh();
   try{
    var result=await Task.Run(()=>Package(apps[i][1]));
    uint code=unchecked((uint)result.Item1);
    if(code==0||code==0x8a150061||code==0x8a15002b||code==0x8a150109){
     selected[i]=false;
     if(code==0||code==0x8a150109)success++;else skipped++;
     states[i]=code==0?T("Installed","ติดตั้งแล้ว"):code==0x8a150109?T("Restart required","ต้องรีสตาร์ต"):T("Skipped · No changes","ข้าม · ไม่มีการเปลี่ยนแปลง");
    }else errors[i]="WinGet 0x"+code.ToString("X8")+"\n"+result.Item2;
   }catch(TimeoutException){
    stop=true;errors[i]=T("Timed out. Setup may still be running. Check Installed apps before retrying.","หมดเวลารอ ตัวติดตั้งอาจยังทำงานอยู่ ตรวจแอปที่ติดตั้งก่อนลองใหม่");
   }catch(Exception e){stop=true;missing=true;errors[i]="WinGet · "+e.Message;}
   if(errors[i]!=null)states[i]=T("Failed · View options","ไม่สำเร็จ · ดูทางเลือก");
   clock.Stop();current=-1;done++;Refresh();
  }
  busy=false;Translate();
  if(missing&&MessageBox.Show(T("Cannot start WinGet. Open App Installer in Microsoft Store?","เปิด WinGet ไม่ได้ เปิด App Installer ใน Microsoft Store หรือไม่"),"FreshDeck",MessageBoxButtons.YesNo)==DialogResult.Yes)Process.Start(store);
 }
 void Pick(int[] group){foreach(int i in group)selected[i]=true;Count();}
 void Frame(int n){
  Application.DoEvents();Refresh();
  using(var b=new Bitmap(ClientSize.Width,ClientSize.Height)){
   using(var g=Graphics.FromImage(b)){
    g.Clear(paper);OnPaint(new PaintEventArgs(g,ClientRectangle));g.ResetTransform();
    foreach(Control c in Controls)if(c.Visible){
     using(var part=new Bitmap(c.Width,c.Height)){c.DrawToBitmap(part,new Rectangle(Point.Empty,c.Size));g.DrawImageUnscaled(part,c.Left,c.Top);}
    }
   }b.Save("preview/"+n+".png",System.Drawing.Imaging.ImageFormat.Png);
  }
 }
 void Tour(){
  demo=true;th=false;ChangeTheme(0);Show();Frame(0);Pick(sets[0]);Frame(1);lang.PerformClick();Frame(2);install.PerformClick();Frame(3);
  if(stage!=1||install.Enabled||selected.Count(v=>v)!=4)throw new Exception();
  agree.Checked=true;if(!install.Enabled)throw new Exception();
  Frame(4);back.PerformClick();
  search.Text="ไฟร์ฟอกซ์";if(shelf.Controls.Count!=2||!Match(0))throw new Exception();
  search.Text="VLC";if(!Match(3)||selected.Count(v=>v)!=4)throw new Exception();
  ClientSize=new Size(870,540);Frame(7);search.Clear();ClientSize=new Size(1190,780);ChangeTheme(1);Frame(5);ChangeTheme(2);Frame(6);
  stage=3;theme=0;installed[2]="24.09";installed[3]="3.0";updates[2]="25.01";scanNote=T("Example data","ตัวอย่างข้อมูล · ทดสอบปุ่ม");Translate();
  if(shelf.Controls.OfType<Card>().Count(c=>c.Text==T("Update","อัปเดต"))!=1)throw new Exception();
  Frame(8);
  if(VersionOf("7-Zip    7zip.7zip  24.09  25.01","7zip.7zip",true)!="25.01"||VersionOf("Git Git.GitHub 1","Git.Git")!=null)throw new Exception();
  updates[2]=null;available=new Version(1,7,0,0);Translate();
  if(!Controls["notice"].Visible||shelf.Controls.OfType<Card>().Count(c=>c.Text==T("Update","อัปเดต"))!=1)throw new Exception();
  stage=0;available=null;zoom=1.5f;ClientSize=new Size(1476,990);Translate();Frame(9);Close();
 }

static Image[] LoadIcons(){
  return Enumerable.Range(0,12).Select(i=>{
   using(var s=typeof(Deck).Assembly.GetManifestResourceStream("logo"+i))
   using(var im=Image.FromStream(s))return (Image)new Bitmap(im,96,96);
  }).ToArray();
 }
 static readonly Image[] logos=LoadIcons();
 void Options(){
  var m=new ContextMenuStrip{Font=Font};
  string[] names=th?new[]{"มหาสมุทร","แสงสนธยา","กราไฟต์"}:new[]{"Ocean","Dusk","Graphite"};
  for(int i=0;i<3;i++){int n=i;var item=new ToolStripMenuItem(names[i]){Checked=i==theme};item.Click+=(s,e)=>ChangeTheme(n);m.Items.Add(item);}
  m.Items.Add(new ToolStripSeparator());
  m.Items.Add(T("Check FreshDeck updates","ตรวจอัปเดต FreshDeck"),null,(s,e)=>CheckNew(true));
  m.Items.Add(T("Uninstall FreshDeck","ถอนการติดตั้ง FreshDeck"),null,(s,e)=>RemoveSelf());
  m.Items.Add(auto.Text,null,(s,e)=>{auto.Checked=!auto.Checked;SaveAuto();});
  ((ToolStripMenuItem)m.Items[m.Items.Count-1]).Checked=auto.Checked;
  m.Items.Add("Windows Update",null,(s,e)=>Process.Start("ms-settings:windowsupdate"));
  m.Items.Add(T("Windows activation","เปิดใช้งาน Windows"),null,(s,e)=>Process.Start("ms-settings:activation"));
  m.Items.Add("GitHub",null,(s,e)=>Process.Start(repo));
  m.Items.Add("taithai.app",null,(s,e)=>Process.Start(home));
  m.Show(style,0,style.Height);
 }
 void SaveAuto(){
  try{using(var k=Registry.CurrentUser.CreateSubKey(run)){if(auto.Checked)k.SetValue("taithaiFreshDeck","\""+exe+"\" --update");else k.DeleteValue("taithaiFreshDeck",false);}}
  catch(Exception err){auto.Checked=!auto.Checked;MessageBox.Show(err.Message);}
 }
 [System.Runtime.InteropServices.DllImport("user32.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode)]
 static extern IntPtr FindWindowEx(IntPtr parent,IntPtr after,string cls,string title);
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool PostMessage(IntPtr h,int msg,IntPtr w,IntPtr l);
 static IntPtr DesktopView(){
  foreach(string name in new[]{"Progman","WorkerW"}){
   IntPtr win=IntPtr.Zero;
   while((win=FindWindowEx(IntPtr.Zero,win,name,null))!=IntPtr.Zero){
    var view=FindWindowEx(win,IntPtr.Zero,"SHELLDLL_DefView",null);
    if(view!=IntPtr.Zero)return view;
   }
  }return IntPtr.Zero;
 }
 async void Visibility(bool show){
  string fallback=T("Right-click the desktop → View → Show desktop icons.","คลิกขวาที่เดสก์ท็อป → มุมมอง → แสดงไอคอนบนเดสก์ท็อป");
  var view=DesktopView();
  if(view==IntPtr.Zero){MessageBox.Show(fallback);return;}
  var list=FindWindowEx(view,IntPtr.Zero,"SysListView32",null);
  if(list==IntPtr.Zero){MessageBox.Show(fallback);return;}
  if(IsWindowVisible(list)!=show){
   if(!PostMessage(view,0x111,(IntPtr)0x7402,IntPtr.Zero)){MessageBox.Show(fallback);return;}
   await Task.Delay(600);
  }
  MessageBox.Show(IsWindowVisible(list)==show?(show?T("Icons visible","แสดงไอคอนแล้ว"):T("Icons hidden. Files are still on the desktop.","ซ่อนไอคอนแล้ว ไฟล์ยังอยู่ที่เดิม")):fallback);
 }
 void Shortcut(bool undo){
  using(var pick=new OpenFileDialog{InitialDirectory=Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),Filter="Windows shortcuts|*.lnk",DereferenceLinks=false}){
   if(pick.ShowDialog()!=DialogResult.OK)return;
   string path=pick.FileName;
   if(!path.EndsWith(".lnk",StringComparison.OrdinalIgnoreCase)||path.StartsWith(@"\\")||!File.Exists(path))return;
   dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
   dynamic link=shell.CreateShortcut(path);
   string backup=Path.Combine(pref,Hash(Encoding.UTF8.GetBytes(path.ToUpperInvariant()))+".original");
   string next;
   if(undo){
    if(!File.Exists(backup)){MessageBox.Show(T("No saved icon for this shortcut.","ยังไม่มีไอคอนเดิมที่บันทึกไว้"));return;}
    next=File.ReadAllText(backup);
   }else using(var icon=new OpenFileDialog{Filter="Icon or application|*.ico;*.exe;*.dll"}){
    if(icon.ShowDialog()!=DialogResult.OK||icon.FileName.StartsWith(@"\\")||!Regex.IsMatch(icon.FileName,@"\.(ico|exe|dll)$",RegexOptions.IgnoreCase))return;
    next=icon.FileName+",0";
   }
   if(MessageBox.Show(Path.GetFileName(path)+"\n→ "+next,"FreshDeck",MessageBoxButtons.OKCancel)!=DialogResult.OK)return;
   Directory.CreateDirectory(pref);
   if(!File.Exists(backup))File.WriteAllText(backup,(string)link.IconLocation);
   link.IconLocation=next;link.Save();
   MessageBox.Show(T("Shortcut saved. Refresh the desktop if needed.","บันทึกทางลัดแล้ว หากภาพยังไม่เปลี่ยนให้รีเฟรชเดสก์ท็อป"));
  }
 }
 void IconsMenu(){
  var m=new ContextMenuStrip{Font=Font};
  Action<string,Action> item=(label,action)=>m.Items.Add(label,null,(s,e)=>{try{action();}catch(Exception err){MessageBox.Show(err.Message);}});
  item(T("Hide desktop icons (keep files)","ซ่อนไอคอนบนเดสก์ท็อป (ไฟล์ยังอยู่)"),()=>Visibility(false));
  item(T("Show desktop icons","แสดงไอคอนบนเดสก์ท็อป"),()=>Visibility(true));
  m.Items.Add(new ToolStripSeparator());
  item(T("Change shortcut icon…","เปลี่ยนไอคอนทางลัด…"),()=>Shortcut(false));
  item(T("Restore shortcut icon…","คืนไอคอนทางลัดเดิม…"),()=>Shortcut(true));
  item(T("This PC, Recycle Bin and more…","พีซีเครื่องนี้ ถังรีไซเคิล และอื่น ๆ…"),()=>Process.Start(Path.Combine(Environment.SystemDirectory,"rundll32.exe"),"shell32.dll,Control_RunDLL desk.cpl,,0"));
  m.Show(iconsButton,0,iconsButton.Height);
 }
 [System.Runtime.InteropServices.DllImport("user32.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode)]
 static extern bool SystemParametersInfo(int action,int param,string path,int flags);
 static Bitmap Scene(int n,int width){
  var img=new Bitmap(width,width*9/16);
  string[] sky={"#102938","#35244D","#142246"}, glow={"#8DEED0","#FFAE84","#95AAFF"}, baseTone={"#08232B","#261A37","#0C1433"};
  using(var g=Graphics.FromImage(img)){
   g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
   g.ScaleTransform(width/1600f,width/1600f);
   Color a=ColorTranslator.FromHtml(sky[n]),b=ColorTranslator.FromHtml(glow[n]),z=ColorTranslator.FromHtml(baseTone[n]);
   using(var brush=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(0,0,1600,900),a,b,80f))g.FillRectangle(brush,0,0,1600,900);
   int x=1070-250*n;
   for(int r=300;r>=100;r-=10)using(var haze=new SolidBrush(Color.FromArgb(6,b)))g.FillEllipse(haze,x-r,350-r,r*2,r*2);
   using(var sun=new SolidBrush(Color.FromArgb(240,255,245,212)))g.FillEllipse(sun,x-86,264,172,172);
   for(int k=0;k<7;k++){
    var points=new PointF[403];
    for(int j=0;j<=400;j++){
     double t=j/40.0;
     points[j]=new PointF(j*4,(float)(470+63*k+70*Math.Sin(t*.69+n+k*.85)+28*Math.Cos(t*1.4+k)+6*Math.Sin(t*4.2+n)));
    }
    points[401]=new PointF(1600,900);points[402]=new PointF(0,900);
    using(var layer=new SolidBrush(Color.FromArgb(76+k*27,z)))g.FillPolygon(layer,points);
   }
  }return img;
 }
 void Studio(){
  using(var f=new Form{Text="FreshDeck  /  Desktop Studio",BackColor=ink,ForeColor=Color.White,Font=Font,ClientSize=new Size(720,448),StartPosition=FormStartPosition.CenterParent}){
   var preview=new PictureBox{SizeMode=PictureBoxSizeMode.Zoom,Bounds=new Rectangle(18,20,464,261)};
   f.Controls.Add(preview);
   int selected=0;preview.Image=Scene(0,960);
   Action<string,int,int,int,Action> button=(label,x,y,w,act)=>{
    var b=new Button{Text=label,BackColor=slate,FlatStyle=FlatStyle.Flat,Bounds=new Rectangle(x,y,w,42)};
    b.FlatAppearance.BorderSize=0;b.Click+=(s,e)=>{try{act();}catch(Exception err){MessageBox.Show(err.Message);}};f.Controls.Add(b);
   };
   for(int i=0;i<3;i++){int n=i;button(new[]{"Jade · 01","Peach · 02","Indigo · 03"}[i],500,20+50*i,200,()=>{selected=n;preview.Image.Dispose();preview.Image=Scene(n,960);});}
   button(T("Choose image…","เลือกภาพเอง…"),500,190,200,Wallpaper);
   button(T("Apply wallpaper","ใช้เป็นพื้นหลัง"),500,240,200,()=>{
    Directory.CreateDirectory(pref);
    string path=Path.Combine(pref,"Landscape-"+selected+".bmp");
    using(var image=Scene(selected,3840))image.Save(path,System.Drawing.Imaging.ImageFormat.Bmp);
    MessageBox.Show(SystemParametersInfo(20,0,path,3)?T("Wallpaper applied.","ใช้ภาพพื้นหลังแล้ว"):T("Windows declined this change.","Windows ไม่อนุญาตให้เปลี่ยนภาพ"));
   });
   f.Controls.Add(new Label{Text=T("Windows settings   /   Availability varies by device and activation.","การตั้งค่า Windows   /   ตัวเลือกขึ้นกับเครื่องและสถานะการเปิดใช้งาน"),Bounds=new Rectangle(18,310,680,35),ForeColor=mint});
   string[] pages={"themes","colors","taskbar","lockscreen"};
   for(int i=0;i<4;i++){int n=i;button((th?new[]{"ธีม","สีและโหมดมืด","แถบงาน","หน้าจอล็อก"}:new[]{"Themes","Colors & dark mode","Taskbar","Lock screen"})[n],18+173*i,360,163,()=>Process.Start("ms-settings:"+pages[n]));}
   try{f.ShowDialog(this);}finally{preview.Image.Dispose();}
  }
 }
 void Wallpaper(){
  using(var d=new OpenFileDialog{Filter="Images|*.jpg;*.jpeg;*.bmp;*.png"})
  if(d.ShowDialog()==DialogResult.OK&&!SystemParametersInfo(20,0,d.FileName,3))MessageBox.Show(T("Windows could not apply this image.","Windows ไม่สามารถใช้ภาพนี้ได้"));
 }
 }




