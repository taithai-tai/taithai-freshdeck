using System;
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
[assembly:AssemblyVersion("1.1.0.0")]
[assembly:AssemblyCompany("taithai.app")]
[assembly:AssemblyProduct("FreshDeck by taithai")]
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
    if(args.Contains("--test")){
     var b=File.ReadAllBytes(exe);var line=File.ReadAllText(Path.Combine(Application.StartupPath,"update.txt"));
     if(Verify(line,b)!=typeof(Deck).Assembly.GetName().Version)return 4;
     b[0]^=1;try{Verify(line,b);return 5;}catch(InvalidDataException){}
     for(int i=0;i<3;i++)using(var img=Scene(i,3840)){if(img.Height!=2160||img.GetPixel(1,1)==img.GetPixel(1,2100))return 8;} using(var d=new Deck()){
      d.Pick(new[]{0,2,3});if(d.tiles.Count(x=>x.Checked)!=3)return 6;
      d.th=true;d.Translate();if(!d.install.Text.Contains("ติดตั้ง"))return 7;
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
 Button manage,install,lang,download,wall,clear;
 Button[] kits=new Button[4];
 CheckBox auto;
 Label title,status;
 Color mint=Color.FromArgb(147,245,203),ink=Color.FromArgb(16,25,35),slate=Color.FromArgb(33,49,65);
 C Add<C>(C c,int x,int y,int w,int h) where C:Control{c.SetBounds(x,y,w,h);Controls.Add(c);return c;}
 Button Btn(int x,int y,int w,Action act){
  var b=Add(new Button{FlatStyle=FlatStyle.Flat,BackColor=slate,Cursor=Cursors.Hand},x,y,w,38);
  b.FlatAppearance.BorderSize=0;b.Click+=(s,e)=>{try{act();}catch(Exception err){MessageBox.Show(err.Message);}};return b;
 }
 void Pick(int[] items){for(int i=0;i<tiles.Length;i++)tiles[i].Checked=items.Contains(i);}
 void Count(){int n=tiles.Count(c=>c!=null&&c.Checked);install.Text=T("Install selected","ติดตั้งที่เลือก")+"  ("+n+")";install.Enabled=n>0;}
 void Translate(){
  manage.Text=T("Manage apps","จัดการแอป");lang.Text=T("ไทย","English");download.Text=T("Download","ดาวน์โหลด");wall.Text=T("Desktop","แต่งหน้าจอ");
  title.Text=T("Pick your apps","เลือกแอปสำหรับเครื่องใหม่");
  clear.Text=T("Clear","ล้าง");
  auto.Text=T("Auto-update FreshDeck at sign-in","อัปเดต FreshDeck อัตโนมัติเมื่อเข้าสู่ระบบ");
  for(int i=0;i<4;i++)kits[i].Text=(th?new[]{"พื้นฐาน","เรียน / งาน","เกม","เขียนโค้ด"}:new[]{"Essentials","Study / Work","Gaming","Developer"})[i];
  for(int i=0;i<tiles.Length;i++)tiles[i].Text="  "+apps[i][0]+"\n  "+apps[i][th?3:2];
  status.Text=T("Choose a kit or mix your own. Existing apps are skipped.","เลือกชุดเริ่มต้นหรือจัดเอง ระบบจะข้ามแอปที่มีอยู่แล้ว");Count();
 }
 Deck(){
  Text="FreshDeck by taithai   /   1.1";Font=new Font("Segoe UI",10);BackColor=ink;ForeColor=Color.White;
  AutoScaleMode=AutoScaleMode.None;ClientSize=new Size(840,615);AutoScroll=true;StartPosition=FormStartPosition.CenterScreen;
  Add(new Label{Text="◩   FreshDeck   /   by taithai",Font=new Font("Segoe UI",15,FontStyle.Bold),ForeColor=mint},24,20,330,40);
  Btn(366,16,110,()=>Process.Start(home)).Text="taithai.app";
  wall=Btn(484,16,110,Studio);download=Btn(602,16,112,Page);
  lang=Btn(722,16,94,()=>{Directory.CreateDirectory(pref);if(th)File.Delete(pref+@"\th");else File.WriteAllText(pref+@"\th","th");th=!th;Translate();});
  title=Add(new Label{Font=new Font("Segoe UI",19,FontStyle.Bold)},24,71,650,45);
  int[][] sets={new[]{0,2,3},new[]{0,2,3,8,9},new[]{2,4,6,7},new[]{0,2,9,10,11}};
  for(int i=0;i<4;i++){int j=i;kits[i]=Btn(24+i*163,121,154,()=>Pick(sets[j]));}
  clear=Btn(676,121,140,()=>Pick(new int[0]));
  install=Btn(588,550,228,Install);install.BackColor=mint;install.ForeColor=ink;
  tiles=new CheckBox[apps.Length];
  for(int i=0;i<apps.Length;i++){
   if(!Regex.IsMatch(apps[i][1],@"^[a-zA-Z0-9][a-zA-Z0-9._-]+$"))throw new InvalidDataException();
   var c=tiles[i]=Add(new CheckBox{Appearance=Appearance.Button,FlatStyle=FlatStyle.Flat,BackColor=slate,TextAlign=ContentAlignment.MiddleLeft,Cursor=Cursors.Hand},24+(i%4)*200,178+(i/4)*89,192,80);
   c.FlatAppearance.BorderSize=0;c.FlatAppearance.CheckedBackColor=mint;c.FlatAppearance.MouseOverBackColor=Color.Teal;
   c.CheckedChanged+=(s,e)=>{c.ForeColor=c.Checked?ink:Color.White;Count();};
  }
  status=Add(new Label{ForeColor=mint},24,458,790,48);
  Btn(24,505,155,()=>Process.Start("ms-settings:windowsupdate")).Text="Windows Update";
  Btn(187,505,125,()=>Process.Start("ms-settings:activation")).Text="Activation";
  Btn(320,505,115,()=>Process.Start(repo)).Text="☆ GitHub";
  manage=Btn(443,505,144,()=>Process.Start("ms-settings:appsfeatures"));
  auto=Add(new CheckBox(),24,550,550,38);
  string cmd="\""+exe+"\" --update";
  auto.Checked=(string)Registry.GetValue(@"HKEY_CURRENT_USER\"+run,"taithaiFreshDeck",null)==cmd;
  auto.Click+=(s,e)=>{try{using(var k=Registry.CurrentUser.CreateSubKey(run)){if(auto.Checked)k.SetValue("taithaiFreshDeck",cmd);else k.DeleteValue("taithaiFreshDeck",false);}}catch(Exception err){auto.Checked=!auto.Checked;MessageBox.Show(err.Message);}};
  FormClosing+=(s,e)=>e.Cancel=busy;Translate();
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
  if(MessageBox.Show(T("Install with WinGet? Review any installer prompts.","ติดตั้งผ่าน WinGet หรือไม่ โปรดตรวจคำขอของตัวติดตั้ง")+"\n\n"+string.Join("\n",list.Select(x=>x[1])),"FreshDeck",MessageBoxButtons.OKCancel)!=DialogResult.OK)return;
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


