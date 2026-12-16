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
[assembly:AssemblyVersion("1.3.0.0")]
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
 static void Check(){
   ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
   using(var w=new WebClient()){
    var line=w.DownloadString(feed+"update.txt?check="+DateTime.UtcNow.Ticks);
    if(Verify(line,null)<=typeof(Deck).Assembly.GetName().Version)return;
    var b=w.DownloadData(feed+"FreshDeck.exe?v="+Verify(line,null));
    Verify(line,b);
    var temp=exe+"."+Guid.NewGuid()+".tmp";
    File.WriteAllBytes(temp,b);
    Verify(line,File.ReadAllBytes(temp));
    File.Move(exe,temp+".old");
    try{File.Move(temp,exe);}catch{File.Move(temp+".old",exe);throw;}
    File.Delete(temp+".old");
   }
 }
 [STAThread] static int Main(string[] args){
   try{
    Application.EnableVisualStyles(); if(args.Contains("--tour")){using(var d=new Deck())d.Tour();return 0;}
    if(args.Contains("--test")){
     var b=File.ReadAllBytes(exe);var line=File.ReadAllText(Path.Combine(Application.StartupPath,"update.txt"));
     if(Verify(line,b)!=typeof(Deck).Assembly.GetName().Version)return 4;
     b[0]^=1;try{Verify(line,b);return 5;}catch(InvalidDataException){}
     for(int i=0;i<3;i++)using(var img=Scene(i,3840)){if(img.Height!=2160||img.GetPixel(1,1)==img.GetPixel(1,2100))return 8;} using(var d=new Deck()){
      d.Pick(new[]{0,2,3});if(d.tiles.Count(x=>x.Checked)!=3)return 6;
      d.th=true;d.Translate();if(!d.install.Text.Contains("ตรวจรายการ"))return 7;
     }return 0;
    }
    bool first;
    using(var m=new System.Threading.Mutex(true,@"Local\taithaiFreshDeck",out first)){
     if(!first)return 0;
     if(args.Contains("--update")){Check();return 0;}
     Application.Run(new Deck());
    }return 0;
   }catch(Exception e){if(args.Length==0)MessageBox.Show(e.Message,"FreshDeck");else if(args.Contains("--update")){try{Directory.CreateDirectory(pref);File.WriteAllText(pref+@"\last-error.txt",DateTime.Now+" "+e.GetType().Name);}catch{}}return 1;}
 }
 bool th=File.Exists(pref+@"\th"),busy;
 string T(string en,string thai){return th?thai:en;}
 string[][] apps=Read("catalog").Split('\n').Select(x=>x.Trim().Split('|')).ToArray();
 CheckBox[] tiles;
 Button manage,install,lang,wall,clear;
 Button[] kits=new Button[4];
 CheckBox auto;
 Label title,status;
  Color mint=Color.FromArgb(140,252,229),ink=Color.FromArgb(9,19,42),slate=Color.FromArgb(33,49,65);
 Button support,assist,diagnose,store;
 Label note,hint;
 bool demo;
 static GraphicsPath Round(Rectangle r,int radius){
  int d=radius*2;var p=new GraphicsPath();
  p.AddArc(r.Left,r.Top,d,d,180,90);p.AddArc(r.Right-d,r.Top,d,d,270,90);
  p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);p.AddArc(r.Left,r.Bottom-d,d,d,90,90);p.CloseFigure();return p;
 }
 static void PaintGlass(Graphics g,Rectangle r,int radius,bool active,bool hover){
  g.SmoothingMode=SmoothingMode.AntiAlias;
  using(var path=Round(r,radius))
  using(var fill=new LinearGradientBrush(r,active?Color.FromArgb(160,49,222,209):Color.FromArgb(hover?90:45,220,236,255),Color.FromArgb(active?102:92,14,29,67),75f))
  using(var line=new Pen(active?Color.Aquamarine:Color.FromArgb(115,227,248,255),active?2:1)){
    g.FillPath(fill,path);g.DrawPath(line,path);
  }
 }
 static void Words(Graphics g,string s,int x,int y,int w,int h,float size,Color color,bool bold=false,bool center=false){
  using(var f=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
  using(var b=new SolidBrush(color))
  using(var fmt=new StringFormat{Alignment=center?StringAlignment.Center:StringAlignment.Near,LineAlignment=StringAlignment.Center,FormatFlags=StringFormatFlags.NoWrap})
   g.DrawString(s,f,b,new RectangleF(x,y,w,h),fmt);
 }
 Bitmap backdrop;
 Bitmap Sky(){
  var bg=new Bitmap(1040,730);
  using(var g=Graphics.FromImage(bg)){
   g.Clear(ink);g.SmoothingMode=SmoothingMode.AntiAlias;
   Action<int,int,int,Color> glow=(x,y,r,c)=>{
    using(var path=new GraphicsPath()){
     path.AddEllipse(x-r,y-r,r*2,r*2);
     using(var b=new PathGradientBrush(path){CenterColor=c,SurroundColors=new[]{Color.FromArgb(0,c)}})g.FillPath(b,path);
    }};
   if(theme==1){glow(130,230,600,Color.FromArgb(138,52,85));glow(850,100,610,Color.FromArgb(103,54,137));}else if(theme==2){g.Clear(Color.FromArgb(21,24,31));}else{glow(65,165,530,Color.FromArgb(14,112,146));glow(750,140,520,Color.FromArgb(90,67,170));glow(995,560,385,Color.FromArgb(13,113,143));}
   for(int i=0;i<(theme==2?0:95);i++)using(var p=new Pen(Color.FromArgb(5+i/9,130,207,255),1.5f))
    g.DrawBezier(p,-60,510+i*2,330,20+i*4,710,780-i*6,1100,-100+i*2);
   PaintGlass(g,new Rectangle(34,22,48,48),15,true,false);
   for(int i=0;i<3;i++)using(var pen=new Pen(Color.White,3))g.DrawLines(pen,new[]{new Point(45,37+8*i),new Point(58,43+8*i),new Point(71,37+8*i)});
   Words(g,"FreshDeck",92,19,165,50,29,Color.White,true);
   Words(g,"by taithai.app",249,26,168,42,17,mint);
   PaintGlass(g,new Rectangle(32,638,976,70),23,false,false);
  }return bg;
 }
 void DrawControl(Control c,Graphics g,int i,bool hover){
  g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
  int w=c.Width,h=c.Height; g.DrawImage(backdrop,new Rectangle(0,0,w,h),c.Bounds,GraphicsUnit.Pixel); using(var shade=new SolidBrush(Color.FromArgb(65,7,12,38)))using(var outline=Round(new Rectangle(2,2,w-5,h-5),17))g.FillPath(shade,outline);
  int kit=Array.IndexOf(kits,c as Button);bool on=i>=0?((CheckBox)c).Checked:kit>=0?sets[kit].All(j=>tiles[j].Checked):c==support&&help;
  var r=new Rectangle(2,2,w-5,h-5);
  if(c==install&&c.Enabled){
   using(var b=new LinearGradientBrush(r,mint,Color.FromArgb(136,208,255),10f))
   using(var path=Round(r,19))g.FillPath(b,path);
  }else PaintGlass(g,r,i>=0?20:17,on,hover||c.Focused);
  if(c.Focused)using(var edge=new Pen(Color.White,2))using(var path=Round(new Rectangle(5,5,w-11,h-11),14))g.DrawPath(edge,path);
  if(kit>=0){
   Words(g,(on?"✓ ":"+ ")+c.Text+"  ·  "+sets[kit].Length,0,2,w,29,16,Color.White,true,true);
   Words(g,string.Join("  /  ",sets[kit].Select(j=>apps[j][0])),0,29,w,24,13,Color.AliceBlue,false,true);return;
  }
  if(i<0){Words(g,c.Text,0,0,w,h,15,c==install&&c.Enabled?ink:Color.White,c==install,true);return;}
  g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.DrawImage(logos[i],15,24,45,45);
  Words(g,apps[i][0],67,18,137,30,17,Color.White,true);
  Words(g,apps[i][th?3:2],67,46,146,25,14,Color.FromArgb(211,230,248));
  using(var pen=new Pen(on?mint:Color.FromArgb(108,Color.White),1.5f)){
   g.DrawRectangle(pen,w-32,15,16,16);
   if(on)g.DrawLines(pen,new[]{new Point(w-29,23),new Point(w-25,27),new Point(w-19,19)});
  }
 }
 class GlassButton:Button{
  public Deck Host;bool over;
  public GlassButton(){SetStyle(ControlStyles.SupportsTransparentBackColor|ControlStyles.UserPaint|ControlStyles.OptimizedDoubleBuffer,true);BackColor=Color.Transparent;}
  protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);over=true;Invalidate();}
  protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);over=false;Invalidate();}
  protected override void OnPaint(PaintEventArgs e){Host.DrawControl(this,e.Graphics,-1,over);}
 }
 class Tile:CheckBox{
  public Deck Host;public int Index;bool over;
  public Tile(){SetStyle(ControlStyles.SupportsTransparentBackColor|ControlStyles.UserPaint|ControlStyles.OptimizedDoubleBuffer,true);BackColor=Color.Transparent;}
  protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);over=true;Invalidate();}
  protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);over=false;Invalidate();}
  protected override void OnPaint(PaintEventArgs e){Host.DrawControl(this,e.Graphics,Index,over);}
  public void Tap(){OnClick(EventArgs.Empty);}
 }
 C Add<C>(C c,int x,int y,int w,int h) where C:Control{c.SetBounds(x,y,w,h);Controls.Add(c);return c;}
 Button Btn(int x,int y,int w,Action act){
  var b=Add(new GlassButton{Host=this,FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand},x,y,w,46);
  b.Click+=(s,e)=>{try{act();}catch(Exception err){MessageBox.Show(err.Message);}};return b;
 }
 void Pick(int[] items){for(int i=0;i<tiles.Length;i++)tiles[i].Checked=items.Contains(i);}
 void Count(){
   int n=tiles.Count(c=>c!=null&&c.Checked);
   install.Text=T("Review selection","ตรวจรายการ")+"  ("+n+")";install.Enabled=n>0;
   summary.Text=n==0?T("Select at least one app","เลือกอย่างน้อย 1 แอป"):T("Selected   ·   ","เลือกแล้ว   ·   ")+string.Join(", ",apps.Where((x,i)=>tiles[i].Checked).Select(x=>x[0]));
   clear.Enabled=n>0;foreach(var k in kits)k.Invalidate();
 }
 bool help;
 void ToggleHelp(){
  help=!help;
  foreach(Control c in tiles.Cast<Control>().Concat(kits).Concat(new Control[]{clear,status,install,summary}))c.Visible=!help;
  hint.Visible=help;note.Visible=assist.Visible=store.Visible=diagnose.Visible=help;Translate();
 }
 void Translate(){
  hint.Text=T("Only share with someone you trust. End sharing in Quick Assist.","แชร์หน้าจอกับคนที่ไว้ใจเท่านั้น หยุดแชร์ได้ใน Quick Assist");manage.Text=T("Manage apps","จัดการแอป");lang.Text=T("ไทย","English");style.Text=T("Themes","ธีม")+"  ▾";iconsButton.Text=T("Icons","ไอคอน")+"  ▾";wall.Text=T("Desktop","แต่งหน้าจอ");
  support.Text=help?T("Back to apps","กลับไปที่แอป"):T("Help","ช่วยเหลือ");
  title.Text=help?T("Remote help & tests","รีโมตและทดสอบ"):T("1   Choose apps to install","1   เลือกแอปที่จะติดตั้ง");
  assist.Text=T("Open Quick Assist","เปิด Quick Assist");store.Text=T("Get Quick Assist","ติดตั้ง Quick Assist");diagnose.Text=T("Run local checks","ทดสอบในเครื่อง");
  note.Text=T("Microsoft Quick Assist\n\nOnly connect with a helper you know and trust.\nEnter their code in Quick Assist. Review screen sharing and control separately.\nEnd the session in Quick Assist when finished.\n\nFreshDeck never receives your code. No automatic connection to AI.","Microsoft Quick Assist\n\nใช้กับคนที่คุณรู้จักและไว้ใจเท่านั้น\nป้อนรหัสใน Quick Assist ตรวจคำขอแชร์หน้าจอและคำขอควบคุมแยกกัน\nเมื่อเสร็จแล้วให้จบการเชื่อมต่อใน Quick Assist\n\nFreshDeck ไม่รับรหัสและไม่เชื่อมต่อกับ AI อัตโนมัติ");
  clear.Text=T("Clear selection","ยกเลิกที่เลือก");
  auto.Text=T("Auto-update FreshDeck at sign-in","อัปเดต FreshDeck อัตโนมัติเมื่อเข้าสู่ระบบ");
  for(int i=0;i<4;i++)kits[i].Text=(th?new[]{"พื้นฐาน","เรียน / งาน","เกม","เขียนโค้ด"}:new[]{"Essentials","Study / Work","Gaming","Developer"})[i];
  for(int i=0;i<tiles.Length;i++)tiles[i].Text=apps[i][0]+" "+apps[i][th?3:2];
  status.Text=T("Add a kit or click individual apps. Review your list before installing.","กดเพิ่มทั้งชุดหรือเลือกทีละแอป แล้วตรวจรายการก่อนติดตั้ง");Count();Invalidate(true);
 }
 void LocalTest(){
  using(var img=Scene(0,960)){
   note.Text=T("Local checks","ผลทดสอบในเครื่อง")+"\n\nFreshDeck  1.3   ·   "+apps.Length+T(" apps"," แอป")+"\nWinGet   ·   "+(File.Exists(wing)?T("Found","พบแล้ว"):T("Not found","ไม่พบ"))+"\nDesktop Studio   ·   "+img.Width+" × "+img.Height+"\n\n"+T("No data sent. Only share your screen with someone you trust.","ไม่มีการส่งข้อมูล แชร์หน้าจอกับคนที่ไว้ใจเท่านั้น");
  }
 }
 Deck(){
  Text="FreshDeck by taithai.app   /   1.3";Font=new Font("Segoe UI",11);BackColor=ink;ForeColor=Color.White;
  DoubleBuffered=true;AutoScaleMode=AutoScaleMode.None;ClientSize=new Size(1040,730);AutoScroll=true;StartPosition=FormStartPosition.CenterScreen;
  int.TryParse(File.Exists(pref+ "/theme")?File.ReadAllText(pref+"/theme"):"0",out theme); if(theme<0||theme>2)theme=0; BackgroundImage=backdrop=Sky();BackgroundImageLayout=ImageLayout.None;FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;
  wall=Btn(459,23,123,Studio);iconsButton=Btn(586,23,110,IconsMenu);style=Btn(700,23,106,Options);support=Btn(811,23,103,ToggleHelp);
  lang=Btn(920,23,90,()=>{if(!demo){Directory.CreateDirectory(pref);if(th)File.Delete(pref+@"\th");else File.WriteAllText(pref+@"\th","th");}th=!th;Translate();});
  title=Add(new Label{Font=new Font("Segoe UI",23,FontStyle.Bold),BackColor=Color.Transparent},35,94,950,52);
  status=Add(new Label{BackColor=Color.Transparent,ForeColor=Color.AliceBlue},39,149,950,32);
  for(int i=0;i<4;i++){int j=i;kits[i]=Btn(32+i*247,183,237,()=>{foreach(int a in sets[j])tiles[a].Checked=true;});kits[i].Height=59;}
  clear=Btn(552,649,180,()=>Pick(new int[0]));
  install=Btn(742,649,250,Review);
  tiles=new CheckBox[apps.Length];
  for(int i=0;i<apps.Length;i++){
   if(!Regex.IsMatch(apps[i][1],@"^[a-zA-Z0-9][a-zA-Z0-9._-]+$"))throw new InvalidDataException();
   var c=tiles[i]=Add(new Tile{Host=this,Index=i,Appearance=Appearance.Button,FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand},32+(i%4)*247,249+(i/4)*102,237,94);
   c.CheckedChanged+=(s,e)=>{c.Invalidate();Count();};
  }
  manage=Btn(792,568,217,()=>Process.Start("ms-settings:appsfeatures"));
  summary=Add(new Label{BackColor=Color.Transparent,ForeColor=mint,AutoEllipsis=true,TextAlign=ContentAlignment.MiddleLeft},54,649,485,46);
  auto=new CheckBox();
  hint=Add(new Label{BackColor=Color.Transparent,Visible=false,ForeColor=mint},56,659,910,38); note=Add(new Label{BackColor=Color.Transparent,Font=new Font("Segoe UI",14),Visible=false},45,180,955,288);
  assist=Btn(40,480,235,()=>{
   if(MessageBox.Show(T("Open Quick Assist? Only accept help from a trusted person.","เปิด Quick Assist หรือไม่ รับความช่วยเหลือจากคนที่ไว้ใจเท่านั้น"),"FreshDeck",MessageBoxButtons.OKCancel)!=DialogResult.OK)return;
   Process.Start(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"explorer.exe"),@"shell:AppsFolder\MicrosoftCorporationII.QuickAssist_8wekyb3d8bbwe!App");
  });
  store=Btn(288,480,230,()=>Process.Start("https://apps.microsoft.com/detail/9P7BP5VNWKX5"));
  diagnose=Btn(530,480,220,LocalTest);
  assist.Visible=store.Visible=diagnose.Visible=false;


string cmd="\""+exe+"\" --update";
  auto.Checked=(string)Registry.GetValue(@"HKEY_CURRENT_USER\"+run,"taithaiFreshDeck",null)==cmd;
  FormClosing+=(s,e)=>e.Cancel=busy;Translate();
 }
 void SaveFrame(int index){
  Refresh();Application.DoEvents();
  using(var b=new Bitmap(1040,730)){
   using(var g=Graphics.FromImage(b)){
    g.DrawImageUnscaled(backdrop,0,0);
    foreach(Control c in Controls)if(c.Visible){
     using(var part=new Bitmap(c.Width,c.Height)){
      c.DrawToBitmap(part,new Rectangle(Point.Empty,c.Size));
      g.DrawImageUnscaled(part,c.Left,c.Top);
     }
    }
   }b.Save("preview/"+index+".png",System.Drawing.Imaging.ImageFormat.Png);
  }
 }
 void Tour(){
  Directory.CreateDirectory("preview");demo=true;th=false;Translate();Show();
  SaveFrame(0);((Tile)tiles[3]).Tap();if(tiles.Count(t=>t.Checked)!=1||!tiles[3].Checked)throw new Exception();SaveFrame(9);clear.PerformClick();kits[0].PerformClick();SaveFrame(1);((Tile)tiles[4]).Tap();SaveFrame(2);
  if(tiles.Count(c=>c.Checked)!=4)throw new Exception();
  lang.PerformClick();SaveFrame(3);ChangeTheme(1);kits[3].PerformClick();SaveFrame(4);if(tiles.Count(t=>t.Checked)!=6)throw new Exception();support.PerformClick();SaveFrame(5);
  diagnose.PerformClick();SaveFrame(6);support.PerformClick();ChangeTheme(2);SaveFrame(7);lang.PerformClick();SaveFrame(8);Close();
 }

 int theme;
 Label summary;
 Button style,iconsButton;
 int[][] sets={new[]{0,2,3},new[]{8,9},new[]{6,4},new[]{10,11}};
 static Image[] LoadIcons(){
  return Enumerable.Range(0,12).Select(i=>{
   using(var s=typeof(Deck).Assembly.GetManifestResourceStream("logo"+i))
   using(var im=Image.FromStream(s))return (Image)new Bitmap(im,96,96);
  }).ToArray();
 }
 static readonly Image[] logos=LoadIcons();
 void ChangeTheme(int n){
  theme=n;
  if(!demo){Directory.CreateDirectory(pref);File.WriteAllText(Path.Combine(pref,"theme"),n.ToString());}
  var old=backdrop;BackgroundImage=backdrop=Sky();old.Dispose();Translate();
 }
 void Options(){
  var m=new ContextMenuStrip{Font=Font};
  string[] names=th?new[]{"มหาสมุทร","แสงสนธยา","กราไฟต์"}:new[]{"Ocean","Dusk","Graphite"};
  for(int i=0;i<3;i++){int n=i;var item=new ToolStripMenuItem(names[i]){Checked=i==theme};item.Click+=(s,e)=>ChangeTheme(n);m.Items.Add(item);}
  m.Items.Add(new ToolStripSeparator());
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
 void Review(){
  using(var f=new Form{Text=T("2 / Review selection","2 / ตรวจรายการ"),ClientSize=new Size(500,490),Font=Font,StartPosition=FormStartPosition.CenterParent,BackColor=ink,ForeColor=Color.White}){
   var list=new CheckedListBox{Bounds=new Rectangle(24,66,452,315),CheckOnClick=true,BackColor=ink,ForeColor=Color.White,BorderStyle=BorderStyle.None};
   var ids=Enumerable.Range(0,12).Where(i=>tiles[i].Checked).ToArray();
   foreach(var i in ids)list.Items.Add(apps[i][0]+"   ·   "+apps[i][1],true);
   var ok=new Button{Bounds=new Rectangle(241,410,235,50),BackColor=mint,ForeColor=ink,FlatStyle=FlatStyle.Flat,DialogResult=DialogResult.OK};
   Action<int> update=n=>{ok.Enabled=n>0;ok.Text=th?"ติดตั้ง "+n+" แอป":"Install "+n+" app"+(n==1?"":"s");};
   update(ids.Length);list.ItemCheck+=(s,e)=>update(list.CheckedItems.Count+(e.NewValue==CheckState.Checked?1:-1));
   f.Controls.AddRange(new Control[]{new Label{Text=T("Uncheck to remove. WinGet may request approval.","เอาเครื่องหมายออกเพื่อตัดรายการ อาจมีหน้าต่างขอสิทธิ์"),Bounds=new Rectangle(24,21,450,40)},list,ok,new Button{Text=T("Back","ย้อนกลับ"),Bounds=new Rectangle(24,410,180,50),FlatStyle=FlatStyle.Flat,DialogResult=DialogResult.Cancel}});
   if(f.ShowDialog(this)!=DialogResult.OK)return;
   Pick(list.CheckedIndices.Cast<int>().Select(n=>ids[n]).ToArray());
  }Install();
 }


 void Page(){
  using(var f=new Form{Text="FreshDeck • taithai.app",ClientSize=new Size(750,610),StartPosition=FormStartPosition.CenterParent})
  using(var w=new WebBrowser{Dock=DockStyle.Fill,AllowWebBrowserDrop=false,IsWebBrowserContextMenuEnabled=false}){
   f.Controls.Add(w);w.Navigating+=(s,e)=>{if(e.Url.AbsoluteUri=="about:blank")return;e.Cancel=true;string u=e.Url.AbsoluteUri;if(u==repo||u=="https://taithai.app/"||u==feed+"FreshDeck.exe")Process.Start(u);};
   w.NewWindow+=(s,e)=>e.Cancel=true;
   string html=Regex.Replace(Read("page"),@"<script>.*?</script>|<button.*?</button>","");
   w.DocumentText=Regex.Replace(html,"<div id=\""+(th?"en":"th")+"\".*?</div>","").Replace(" hidden>",">");
   f.ShowDialog(this);
  }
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
 async void Install(){
  var list=apps.Where((x,i)=>tiles[i].Checked).ToArray();
  if(!File.Exists(wing)){MessageBox.Show(T("Get App Installer from Microsoft Store first.","กรุณาติดตั้ง App Installer จาก Microsoft Store ก่อน"));Process.Start("https://apps.microsoft.com/detail/9nblggh4nns1");return;}
  busy=true;foreach(Control c in Controls)if(c!=status)c.Enabled=false;
  string result="";
  foreach(var app in list){
   status.Text=T("Installing   /   ","กำลังติดตั้ง   /   ")+app[0];
   try{
    var code=await Task.Run(()=>{using(var p=Process.Start(new ProcessStartInfo(wing,"install --exact --source winget --no-upgrade --id "+app[1]){UseShellExecute=false,WorkingDirectory=Environment.SystemDirectory})){p.WaitForExit();return p.ExitCode;}});
    result+=app[0]+"   "+(code==0?T("Done","สำเร็จ"):T("Skipped or failed","ข้ามหรือไม่สำเร็จ")+" 0x"+code.ToString("X8"))+"\n";
    if(code==0)tiles[Array.IndexOf(apps,app)].Checked=false;
   }catch(Exception e){result+=app[0]+"  "+e.Message+"\n";}
  }
  busy=false;foreach(Control c in Controls)c.Enabled=true;Count();status.Text=T("Queue finished. Review the results.","จบคิวแล้ว โปรดตรวจผล");MessageBox.Show(result,"FreshDeck");
 }
}






