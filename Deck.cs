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
[assembly:AssemblyVersion("1.4.0.1")]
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
    Application.EnableVisualStyles();
#if CI
    if(args.Contains("--ci-package")){
     var result=Package("7zip.7zip");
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
      d.Pick(new[]{0,2,3});if(d.selected.Count(x=>x)!=3)return 6;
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
 int[][] sets={new[]{0,2,3},new[]{8,9},new[]{6,4},new[]{10,11}};
 string[] sites={"https://www.mozilla.org/firefox/new/","https://www.google.com/chrome/","https://www.7-zip.org/download.html","https://www.videolan.org/vlc/","https://discord.com/download","https://www.spotify.com/download/windows/","https://store.steampowered.com/about/","https://obsproject.com/download","https://www.libreoffice.org/download/download-libreoffice/","https://github.com/microsoft/PowerToys/releases","https://code.visualstudio.com/download","https://git-scm.com/download/win"};
 int[] queue=new int[0];
 string[] states=new string[12],errors=new string[12];
 Color mint=Color.FromArgb(140,252,229),ink=Color.FromArgb(9,19,42),slate=Color.FromArgb(33,49,65);
 Color Accent {get{return C(new[]{"#006D62","#8E3868","#465272"}[theme]);}}
 Color Navy {get{return C(new[]{"#102938","#35244D","#142246"}[theme]);}}
 static Color C(string s){return ColorTranslator.FromHtml(s);}
 Color muted=C("#506175"),paper=C("#F4F7FA");
 static void Box(Graphics g,Rectangle r,int radius,Color fill,Color border){
  g.SmoothingMode=SmoothingMode.AntiAlias;
  using(var path=Round(r,radius))using(var b=new SolidBrush(fill))using(var p=new Pen(border)){g.FillPath(b,path);g.DrawPath(p,path);}
 }
 static void Txt(Graphics g,string s,Rectangle r,int px,Color color,bool bold=false,bool center=false,string face="Segoe UI"){
  using(var f=new Font(face,px,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
      using(var br=new SolidBrush(color))
   using(var fmt=new StringFormat{Alignment=center?StringAlignment.Center:StringAlignment.Near,LineAlignment=StringAlignment.Center,FormatFlags=StringFormatFlags.NoWrap,Trimming=StringTrimming.EllipsisCharacter}){
    g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
    g.DrawString(s,f,br,r,fmt);
   }
 }
 class Card:Button {
  public Action<Graphics,bool> paint;
  bool over;
  public Card(){FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;Cursor=Cursors.Hand;DoubleBuffered=true;}
  protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);over=true;Invalidate();}
  protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);over=false;Invalidate();}
  protected override void OnPaint(PaintEventArgs e){
   e.Graphics.Clear(BackColor);paint(e.Graphics,Enabled&&over);
   if(Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(e.Graphics,new Rectangle(4,4,Width-8,Height-8));
  }
 }
 Card Make(int x,int y,int w,int h,string text,Action click,Action<Graphics,bool> draw){
  var b=new Card{Bounds=new Rectangle(x,y,w,h),Text=text,AccessibleName=text,paint=draw,BackColor=x<200?Navy:paper};
  b.Click+=(s,e)=>{try{click();}catch(Exception err){MessageBox.Show(this,err.Message,"FreshDeck");}};
  Controls.Add(b);return b;
 }
 Card Btn(int x,int y,int w,string text,Action click,bool primary=false,string glyph=""){
  bool nav=x<200;
  Card b=null;
  b=Make(x,y,w,46,text,click,(g,hover)=>{
   bool active=nav&&y==110;
   Color bg=nav?(active||hover?C(new[]{"#27505E","#54365D","#2F416C"}[theme]):Navy):primary?(b.Enabled?(hover?Navy:Accent):C("#DDE5EC")):hover?C("#E4EBF1"):paper;
   Box(g,new Rectangle(1,1,w-3,43),11,bg,nav?Navy:bg);
   if(nav)Txt(g,glyph,new Rectangle(14,0,25,46),18,active?mint:Color.White,false,false,"Segoe MDL2 Assets");
   Txt(g,b.Text,new Rectangle(nav?46:3,0,w-(nav?48:6),46),15,nav||primary&&b.Enabled?Color.White:primary?muted:Navy,primary||active,!nav);
  });return b;
 }
 Bitmap art;
 int done;
 protected override void OnPaint(PaintEventArgs e){
  var g=e.Graphics;
  g.TranslateTransform(AutoScrollPosition.X,AutoScrollPosition.Y);
  using(var brush=new SolidBrush(Navy))g.FillRectangle(brush,0,0,202,664);
  g.DrawImage(art,new Rectangle(0,409,202,255),new Rectangle(new[]{690,440,200}[theme],0,713,900),GraphicsUnit.Pixel);
  for(int k=2;k>=0;k--)Box(g,new Rectangle(26-k*3,30+k*5,27,21),6,new[]{mint,C("#65ACBD"),C("#50708B")}[k],Navy);
  Txt(g,"FreshDeck",new Rectangle(63,19,135,31),22,Color.White,true);
  Txt(g,"by taithai.app",new Rectangle(64,47,128,21),13,C("#D2DFEC"));
  Txt(g,"1.4   /   PREVIEW",new Rectangle(21,620,160,25),12,Color.White,true);
  string[] names=th?new[]{"เลือกแอป","ตรวจรายการ","ติดตั้ง"}:new[]{"Choose","Review","Install"};
  for(int i=0;i<3;i++){
   int x=232+i*161;var color=i<=stage?Accent:muted;
   Box(g,new Rectangle(x,26,24,24),12,i<=stage?Accent:paper,color);
   Txt(g,i<stage?"✓":(i+1).ToString(),new Rectangle(x,25,24,25),13,i<=stage?Color.White:muted,true,true);
   Txt(g,names[i],new Rectangle(x+33,20,100,35),14,color,true);
   if(i<2)g.DrawLine(Pens.LightSteelBlue,x+122,38,x+145,38);
  }
  string title=stage==0?T("Choose your apps","เลือกแอปที่ต้องการ"):stage==1?T("Review your list","ตรวจรายการก่อนติดตั้ง"):busy?T("Installing apps","กำลังติดตั้งแอป"):T("Installation results","ผลการติดตั้ง");
  Txt(g,title,new Rectangle(231,64,790,50),32,Navy,true);
  string note=stage==0?T("Add a starter pack or pick apps below. You can change your list before installing.","เพิ่มทั้งชุดหรือเลือกทีละแอปด้านล่าง คุณแก้ไขรายการได้ก่อนติดตั้ง"):stage==1?T("Remove any apps you don’t want. Already installed apps will be skipped.","กดเอาออกถ้าไม่ต้องการติดตั้ง แอปที่มีอยู่แล้วจะถูกข้าม"):busy?T("Windows may ask for permission. Keep FreshDeck open.","Windows อาจขอสิทธิ์ระหว่างติดตั้ง กรุณาเปิด FreshDeck ไว้"):T("Select a failed app for details and a link to the publisher.","กดแอปที่ไม่สำเร็จเพื่อดูรายละเอียดและเปิดเว็บผู้พัฒนา");
  Txt(g,note,new Rectangle(232,111,785,29),16,muted);
  if(stage==0)Txt(g,T("All apps   ·   12","แอปทั้งหมด   ·   12"),new Rectangle(232,227,510,36),17,Navy,true);
  else if(stage==2){
   Box(g,new Rectangle(232,162,780,8),4,C("#DCE4EC"),C("#DCE4EC"));
   if(done>0)Box(g,new Rectangle(232,162,780*done/queue.Length,8),4,Accent,Accent);
  }
  g.DrawLine(Pens.LightGray,232,582,1012,582);
  int count=selected.Count(v=>v);
  string summary=stage==2?done+" / "+queue.Length+T(" processed"," รายการที่ตรวจแล้ว"):count==0?T("Select at least one app","เลือกอย่างน้อย 1 แอป"):count+T(count==1?" app selected":" apps selected"," แอปที่เลือก");
  Txt(g,summary,new Rectangle(232,594,343,46),17,Navy,true);
 }
 Deck(){
  Text="FreshDeck by taithai.app";DoubleBuffered=true;AutoScaleMode=AutoScaleMode.None;AutoScroll=true;BackColor=paper;
  ClientSize=new Size(1044,664);StartPosition=FormStartPosition.CenterScreen;FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;
  int.TryParse(File.Exists(pref+"/theme")?File.ReadAllText(pref+"/theme"):"0",out theme);if(theme<0||theme>2)theme=0;
  auto.Checked=(string)Registry.GetValue(@"HKEY_CURRENT_USER\"+run,"taithaiFreshDeck",null)=="\""+exe+"\" --update";
  FormClosing+=(s,e)=>{if(busy){stop=true;e.Cancel=true;MessageBox.Show(T("Closing is available after the current app finishes.","ปิดได้เมื่อแอปปัจจุบันติดตั้งเสร็จ ระบบจะหยุดคิวให้"));}};
  Translate();
 }
 protected override void Dispose(bool disposing){if(disposing&&art!=null){art.Dispose();art=null;}base.Dispose(disposing);}
 void ChangeTheme(int n){theme=n;if(!demo){Directory.CreateDirectory(pref);File.WriteAllText(pref+"/theme",n.ToString());}Translate();}
 void Count(){
  int n=selected.Count(v=>v);
  if(stage<2){
   install.Enabled=n>0&&(stage==0||agree.Checked);
   install.Text=(stage==0?T("Review selection","ตรวจรายการ"):T("Install","ติดตั้ง"))+"  ("+n+")   →";
   install.AccessibleName=install.Text;back.Enabled=n>0||stage==1;
  }
  Invalidate(true);
 }
 void Translate(){
  SuspendLayout();AutoScrollPosition=Point.Empty;
  while(Controls.Count>0)Controls[0].Dispose();
  if(art!=null)art.Dispose();art=Scene(theme,1600);
  Btn(12,110,178,T("App library","คลังแอป"),()=>{stage=0;Translate();},false,"\uE71D");
  Btn(12,165,178,T("Wallpaper","ภาพพื้นหลัง"),Studio,false,"\uE91B");
  iconsButton=Btn(12,217,178,T("Desktop icons","ไอคอนหน้าจอ"),IconsMenu,false,"\uECAA");
  Btn(12,269,178,T("Installed apps","แอปที่ติดตั้ง"),()=>Process.Start("ms-settings:appsfeatures"),false,"\uE713");
  style=Btn(12,321,178,T("Settings","การตั้งค่า"),Options,false,"\uE790");
  auto.Text=T("Update at sign-in","อัปเดตเมื่อเข้าสู่ระบบ");
  Btn(12,373,178,T("Help","ช่วยเหลือ"),HelpMenu,false,"\uE897");
  lang=Btn(906,14,110,T("ไทย","English"),()=>{th=!th;if(!demo){Directory.CreateDirectory(pref);File.WriteAllText(pref+"/th",th?"th":"en");}Translate();});
  if(stage==0){
   for(int i=0;i<4;i++)Pack(i);
   for(int i=0;i<12;i++)AppCard(i,i);
  }else{
   int pos=0;foreach(int i in stage==1?Enumerable.Range(0,12).Where(i=>selected[i]).ToArray():queue)AppCard(i,pos++);
   if(stage==1){
    agree=new CheckBox{Text=T("I accept the WinGet source and selected apps’ license terms.","ฉันยอมรับเงื่อนไขของแหล่งดาวน์โหลด WinGet และแอปที่เลือก"),Font=new Font("Segoe UI",10),ForeColor=Navy,Bounds=new Rectangle(234,507,600,48)};
    Controls.Add(agree);agree.CheckedChanged+=(s,e)=>Count();
    Btn(839,508,173,T("License details","ดูเงื่อนไข"),Terms);
   }
  }
  if(stage<2){
   back=Btn(576,594,190,stage==0?T("Clear selection","ล้างรายการ"):T("Back","ย้อนกลับ"),()=>{if(stage==0)Array.Clear(selected,0,12);stage=0;Translate();});
   install=Btn(775,594,237,"",()=>{if(stage==0){stage=1;Translate();}else Install();},true);
  }else if(busy){
   foreach(Control c in Controls)c.Enabled=false;
   back=Btn(745,594,267,T("Stop after current app","หยุดหลังจบแอปนี้"),()=>{stop=true;back.Text=T("Stopping after this app","จะหยุดหลังจบแอปนี้");back.Enabled=false;},true);
  }else{
   if(selected.Any(v=>v))Btn(560,594,190,T("Review remaining","ตรวจแอปที่เหลือ"),()=>{stage=1;Translate();});
   Btn(775,594,237,T("Done","เสร็จสิ้น"),()=>{stage=0;Translate();},true);
  }
  Count();ResumeLayout();Refresh();
 }
 CheckBox agree;
 void Pack(int i){
  string name=(th?new[]{"พื้นฐาน","เรียนและงาน","เล่นเกม","เขียนโค้ด"}:new[]{"Essentials","Study & work","Gaming","Developer"})[i];
  string names=new[]{"Firefox, 7-Zip, VLC","LibreOffice, PowerToys","Steam, Discord","VS Code, Git"}[i];
  Make(232+i*198,154,188,68,name+" "+names,()=>{foreach(int j in sets[i])selected[j]=true;Count();},(g,h)=>{
   bool full=sets[i].All(j=>selected[j]);
   var tint=C(new[]{"#D5F1E8","#E4E5FF","#FCE5D7","#D8EBFC"}[i]);
   Box(g,new Rectangle(1,1,185,65),13,tint,full||h?Accent:tint);
   Txt(g,name,new Rectangle(13,6,144,28),16,Navy,true);
   Txt(g,full?"✓":"+",new Rectangle(155,5,25,27),20,Accent,true,true);
   Txt(g,names,new Rectangle(13,32,166,27),13,slate);
  });
 }
 void AppCard(int i,int pos){
  Card card=null;int y=stage==0?267:184;
  card=Make(232+pos%3*264,y+pos/3*77,253,68,apps[i][0],()=>{
   if(stage==2){if(errors[i]!=null)Details(i);return;}
   selected[i]=!selected[i];if(stage==1)Translate();else Count();
  },(g,h)=>{
   bool on=stage==0&&selected[i];
   Box(g,new Rectangle(1,1,250,65),12,on?C(new[]{"#E1F5EF","#FCEAF4","#EAF0FC"}[theme]):Color.White,on||h?Accent:C("#DBE2EA"));
   g.DrawImage(logos[i],15,16,36,36);
   Txt(g,apps[i][0],new Rectangle(63,8,150,26),16,Navy,true);
   Txt(g,stage==2?states[i]:apps[i][th?3:2],new Rectangle(63,33,179,25),14,stage==2&&errors[i]!=null?Color.Firebrick:muted);
   if(stage==0){
    Box(g,new Rectangle(216,23,21,21),6,on?Accent:Color.White,on?Accent:C("#9CAABE"));
    if(on)Txt(g,"✓",new Rectangle(215,22,23,22),16,Color.White,true,true);
   }else Txt(g,stage==1?"×":errors[i]!=null?"↗":"",new Rectangle(214,9,26,25),20,Accent,true,true);
  });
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
  m.Show(this,190,372);
 }
 const string store="https://apps.microsoft.com/detail/9nblggh4nns1";
 void Terms(){
  var m=new ContextMenuStrip();
  m.Items.Add("WinGet",null,(s,e)=>Process.Start("https://github.com/microsoft/winget-cli/tree/master/doc"));
  for(int j=0;j<12;j++){int i=j;if(selected[i])m.Items.Add(apps[i][0],null,(s,e)=>Process.Start(sites[i]));}
  m.Show(this,826,478);
 }
 static Tuple<int,string> Run(string args){
  var info=new ProcessStartInfo(wing,args){UseShellExecute=false,CreateNoWindow=true,WorkingDirectory=Environment.SystemDirectory,
    RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true,StandardOutputEncoding=Encoding.UTF8,StandardErrorEncoding=Encoding.UTF8};
  using(var p=Process.Start(info)){
   p.StandardInput.Close();
   var output=p.StandardOutput.ReadToEndAsync();var error=p.StandardError.ReadToEndAsync();
   p.WaitForExit();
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
  busy=true;stop=false;stage=2;done=0;
  queue=Enumerable.Range(0,12).Where(i=>selected[i]).ToArray();
  foreach(int i in queue){states[i]=T("Waiting","รอคิว");errors[i]=null;}
  Translate();
  bool missing=false;
  foreach(int i in queue){
   if(stop){states[i]=T("Stopped","หยุดแล้ว");continue;}
   states[i]=T("Installing…","กำลังติดตั้ง…");Refresh();
   try{
    var result=await Task.Run(()=>Package(apps[i][1]));
    uint code=unchecked((uint)result.Item1);
    if(code==0||code==0x8a150061||code==0x8a15002b){
     selected[i]=false;states[i]=code==0?T("Installed","ติดตั้งแล้ว"):T("No changes needed","ไม่มีการเปลี่ยนแปลง");
    }else errors[i]="WinGet 0x"+code.ToString("X8")+"\n"+result.Item2;
   }catch(Exception e){missing=true;errors[i]="WinGet · "+e.Message;}
   if(errors[i]!=null)states[i]=T("Failed · View options","ไม่สำเร็จ · ดูทางเลือก");
   done++;Refresh();
  }
  busy=false;Translate();
  if(missing&&MessageBox.Show(T("Cannot start WinGet. Open App Installer in Microsoft Store?","เปิด WinGet ไม่ได้ เปิด App Installer ใน Microsoft Store หรือไม่"),"FreshDeck",MessageBoxButtons.YesNo)==DialogResult.Yes)Process.Start(store);
 }
 void Pick(int[] group){foreach(int i in group)selected[i]=true;Count();}
 void Frame(int n){
  Application.DoEvents();Refresh();
  using(var b=new Bitmap(ClientSize.Width,ClientSize.Height)){
   using(var g=Graphics.FromImage(b)){
    g.Clear(paper);OnPaint(new PaintEventArgs(g,ClientRectangle));
    foreach(Control c in Controls)if(c.Visible){
     using(var part=new Bitmap(c.Width,c.Height)){c.DrawToBitmap(part,new Rectangle(Point.Empty,c.Size));g.DrawImageUnscaled(part,c.Left,c.Top);}
    }
   }b.Save("preview/"+n+".png",System.Drawing.Imaging.ImageFormat.Png);
  }
 }
 void Tour(){
  demo=true;th=false;ChangeTheme(0);Show();Frame(0);Pick(sets[0]);Frame(1);lang.PerformClick();Frame(2);install.PerformClick();Frame(3);
  if(stage!=1||install.Enabled)throw new Exception();
  agree.Checked=true;if(!install.Enabled)throw new Exception();
  Frame(4);back.PerformClick();ChangeTheme(1);Frame(5);ChangeTheme(2);Frame(6);Close();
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




