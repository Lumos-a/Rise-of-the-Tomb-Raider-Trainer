using System;
using System.IO;
using System.Linq;
using System.Globalization;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Collections.Generic;

class MainWindow:Form {
 [DllImport("user32")]static extern bool RegisterHotKey(IntPtr h,int id,uint mods,uint key);
 [DllImport("user32")]static extern bool UnregisterHotKey(IntPtr h,int id);
 static Color bg=Color.FromArgb(20,25,28),card=Color.FromArgb(33,41,44),gold=Color.FromArgb(232,194,131),mint=Color.FromArgb(104,217,186),dim=Color.FromArgb(167,181,184);
 static string root=AppDomain.CurrentDomain.BaseDirectory;
 static string config=Path.Combine(root,"配置文件");
 static string[] names={"生命上限倍率","枪械伤害倍率","持续回血","防御倍率","储备弹药回补","无需换弹","无限氧气","无限货币","技能点补至 10","无限资源","免材料制作与升级","收集地图"};
 static string[] note={"按当前比例调整血量","手枪、AK、霰弹枪（实验）","无法抵挡致命伤","仅回补非致命伤害","保留启用后已有的数量","主弹匣自动补充，仍消耗总弹量","尚未定位氧气","古代金币补至 850，关闭后保留余额","可能写入存档","已获得的制作材料自动补满","免材料，保留工具及剧情前置","浏览分区标注图"};
 static string[] shortcuts={"NumPad1","NumPad2","NumPad3","NumPad4","NumPad5","NumPad6","NumPad7","NumPad8","NumPad9","NumPad0","Control, D1","Control, D2","F10","F11"};
 static string[] tabs={"战斗与生存","资源与成长","探索地图","设置与备份"};
 Button[] buttons=new Button[12],nav=new Button[4]; NumericUpDown[] factors=new NumericUpDown[4];
 Panel body=new Panel();Label status,details;Button search;CheckBox sound,confirm;
 Game game;Session s,previous;bool busy;
 readonly Continuity keep=new Continuity();
 readonly Stopwatch elapsed=Stopwatch.StartNew();
 long nextScan;int failures;
 bool CanToggle(int i){return Available(i)||keep.Wanted[i];}
 string hotError="";
 [DllImport("user32")]static extern IntPtr GetForegroundWindow();
 [DllImport("user32")]static extern uint GetWindowThreadProcessId(IntPtr h,out uint pid);
 bool bound;
 void UpdateKeys(){
  uint pid;GetWindowThreadProcessId(GetForegroundWindow(),out pid);
  bool active=game!=null&&(pid==game.P.Id||pid==Process.GetCurrentProcess().Id);
  if(active==bound)return;
  bound=active;hotError="";
  for(int i=0;i<13;i++)UnregisterHotKey(Handle,100+i);
  if(active)Bind();
 }
 Timer timer=new Timer();int ticks;
 Label L(Control p,string str,int x,int y,int w,int h,float size,Color c){
  var l=new Label{Text=str,Bounds=new Rectangle(x,y,w,h),Font=new Font("Microsoft YaHei UI",size),ForeColor=c,TextAlign=ContentAlignment.MiddleLeft,BackColor=Color.Transparent};p.Controls.Add(l);return l;
 }
 Button Btn(Control p,string str,int x,int y,int w,int h,Action act){
  var b=new ReadableButton{Text=str,Bounds=new Rectangle(x,y,w,h),FlatStyle=FlatStyle.Flat,BackColor=card,ForeColor=gold,Cursor=Cursors.Hand};
  b.FlatAppearance.BorderSize=0;b.Click+=delegate{act();};p.Controls.Add(b);return b;
 }
 void Safe(Action f){try{f();}catch(Exception ex){MessageBox.Show(this,ex.Message,"操作未完成");}}
 public MainWindow(){
  Directory.CreateDirectory(config);
  Text="古墓丽影：崛起  |  离线战役助手 · 枪械伤害版";Font=new Font("Microsoft YaHei UI",10);BackColor=bg;ForeColor=Color.WhiteSmoke;
  ClientSize=new Size(906,644);StartPosition=FormStartPosition.CenterScreen;MaximizeBox=false;FormBorderStyle=FormBorderStyle.FixedSingle;
  L(this,"RISE  /  01     古墓丽影：崛起",24,13,430,42,17,gold);
  status=L(this,"等待 ROTTR.exe",472,17,268,34,10,mint);
  search=Btn(this,"重新识别",750,15,132,38,()=>FindGame());
  details=L(this,"Steam  9575745    ·    单人离线战役    /    实验版",25,58,855,30,10,dim);
  for(int i=0;i<4;i++){int j=i;nav[i]=Btn(this,tabs[i],24,105+55*i,145,46,()=>ShowPage(j));}
  body.Bounds=new Rectangle(188,105,694,475);Controls.Add(body);
  Btn(this,"全部关闭",24,527,145,45,()=>Stop(false));
  Btn(this,"剧情体验",24,353,145,38,()=>Preset(false));
  Btn(this,"探索补给",24,398,145,38,()=>Preset(true));
  confirm=new CheckBox{Text="我已备份存档，允许本次离线战役使用实验功能",Bounds=new Rectangle(24,594,425,34),ForeColor=gold};Controls.Add(confirm);
  confirm.CheckedChanged+=delegate{if(!confirm.Checked)Stop(false);RefreshState();};
  L(this,"F10  全关    ·    F11  隐藏 / 显示    ·    死亡后自动恢复",452,594,450,34,9,dim);
  sound=new CheckBox{Text="开关提示音",ForeColor=mint,Bounds=new Rectangle(20,18,160,32)};
  string settings=Path.Combine(config,"偏好.txt");
  string[] lines=File.Exists(settings)?File.ReadAllLines(settings):new string[0];
  sound.Checked=lines.Contains("sound");
  foreach(int i in new[]{0,1,3}){
   decimal v;
   if(lines.Length<=i||!decimal.TryParse(lines[i],NumberStyles.Number,CultureInfo.InvariantCulture,out v)||v<0.1m||v>(i==1?10:100))v=2;
   factors[i]=new NumericUpDown{Minimum=0.1m,Maximum=i==1?10:100,DecimalPlaces=1,Increment=0.1m,Value=v,Width=82,BackColor=bg,ForeColor=gold};
  }
  string keys=Path.Combine(config,"快捷键.txt");
  if(File.Exists(keys)){var k=File.ReadAllLines(keys);if(k.Length==14)shortcuts=k;}
  else File.WriteAllLines(keys,shortcuts);
  Shown+=delegate{Poll();Bind();Safe(()=>{if(Saves.Automatic())details.Text="当前存档已自动备份至存档备份目录";});};
  FormClosing+=delegate(object sender,FormClosingEventArgs e){
   if(busy||costBusy||costs!=null&&!restoreFailed&&game!=null&&!game.P.HasExited){
    e.Cancel=true;closing=true;keep.Clear();details.Text="正在恢复设置，完成后自动退出…";
    SyncCosts();return;
   }
   if(restoreFailed)MessageBox.Show("配方恢复未确认，请退出并重启游戏。");
   Stop(true);Safe(()=>File.WriteAllLines(settings,new[]{factors[0].Value.ToString(CultureInfo.InvariantCulture),factors[1].Value.ToString(CultureInfo.InvariantCulture),"",factors[3].Value.ToString(CultureInfo.InvariantCulture),sound.Checked?"sound":""}));
   for(int i=0;i<14;i++)UnregisterHotKey(Handle,100+i);
  };
  ShowPage(0);timer.Interval=35;timer.Tick+=delegate{Tick();};timer.Start();
 }
 void Bind(){
  for(int i=bound?0:13;i<14;i++){
   if(i==13)UnregisterHotKey(Handle,113);
   if(i<11&&(!confirm.Checked||!CanToggle(i)))continue;
   Keys k;if(!Enum.TryParse<Keys>(shortcuts[i],true,out k)||!RegisterHotKey(Handle,i+100,0x4000u|((uint)k>>16&7u & 2u)|(((uint)k>>16&1u)<<2)|(((uint)k>>16&4u)>>2),(uint)k&65535u))hotError+=" "+shortcuts[i];
  }
  if(hotError!="")details.Text="快捷键冲突或无效："+hotError;
 }
 protected override void WndProc(ref Message msg){
  if(msg.Msg==0x312){int i=msg.WParam.ToInt32()-100;
   if(i==13){if(Visible&&WindowState!=FormWindowState.Minimized)Hide();else{Show();WindowState=FormWindowState.Normal;Activate();}}
   else if(i==12)Stop(false);
   else if(i==11){Show();WindowState=FormWindowState.Normal;Activate();ShowPage(2);}
   else if(i>=0&&i<11)Toggle(i);
  }base.WndProc(ref msg);
 }
 void ShowPage(int n){
  foreach(var control in new Control[]{sound,factors[0],factors[1],factors[3]})control.Parent=null;
  while(body.Controls.Count>0)body.Controls[0].Dispose();
  Array.Clear(buttons,0,buttons.Length);
  for(int i=0;i<4;i++)nav[i].ForeColor=n==i?mint:dim;
  if(n<2){
   int start=n==0?0:7;
   for(int i=start;i<(n==0?7:11);i++){
    int j=i;var row=new Panel{Bounds=new Rectangle(0,(i-start)*67,694,60),BackColor=card};body.Controls.Add(row);
    L(row,names[i],14,4,210,28,11,Color.WhiteSmoke);L(row,note[i],14,30,245,24,9,dim);
    if(factors.Length>i&&factors[i]!=null){
     var box=factors[i];box.Location=new Point(379,17);row.Controls.Add(box);
     var slider=new TrackBar{Minimum=1,Maximum=(int)(box.Maximum*10),Value=(int)(box.Value*10),TickStyle=TickStyle.None,Bounds=new Rectangle(230,15,145,32)};
     slider.Scroll+=delegate{box.Value=slider.Value/10m;};row.Controls.Add(slider);
     EventHandler sync=delegate{slider.Value=(int)(box.Value*10);};box.ValueChanged+=sync;
     row.ParentChanged+=delegate{if(row.Parent==null)box.ValueChanged-=sync;};
    }
    L(row,shortcuts[i].Replace("NumPad","Num ").Replace("Control, D","Ctrl + "),474,9,115,40,9,dim);
    buttons[i]=Btn(row,"",577,11,104,38,()=>Toggle(j));
   }
   if(n==1)L(body,"Num 0   持续补满已有材料。Ctrl + 1   免材料制作与升级。\n切换配方刷新显示。工具、图纸和剧情要求仍然生效。",10,285,670,65,10,gold);
  }else if(n==2)Maps();
  else{
   body.Controls.Add(sound);
   L(body,"快捷键由配置文件管理，每行一项。修改后重新启动生效。",20,64,655,34,10,dim);
   Btn(body,"编辑快捷键",20,110,150,40,()=>Safe(()=>Process.Start("notepad.exe","\""+Path.Combine(config,"快捷键.txt")+"\"")));
   Btn(body,"使用说明",190,110,150,40,()=>Safe(()=>Process.Start("notepad.exe","\""+Path.Combine(root,"使用说明.md")+"\"")));
   L(body,"存档管理    /    退出游戏并等待 Steam 云同步完成后操作",20,182,660,39,12,gold);
   Btn(body,"备份存档",20,235,150,40,()=>Safe(()=>Saves.Run(false)));
   Btn(body,"恢复备份",190,235,150,40,()=>Safe(()=>Saves.Run(true)));
   L(body,"只处理 Steam userdata 下 391220 的 remote 文件夹。\n恢复前自动备份当前文件。请留意 Steam 云同步可能覆盖本地恢复结果。\n\n快捷键冲突："+(hotError==""?"无":hotError),20,289,660,145,10,dim);
  }RefreshState();
 }
 static void InitChildren(Control c){var h=c.Handle;foreach(Control child in c.Controls)InitChildren(child);}
 public void Preview(string path){
  for(int i=0;i<4;i++){
   ShowPage(i);InitChildren(this);PerformLayout();
   using(var bmp=new Bitmap(Width,Height)){DrawToBitmap(bmp,new Rectangle(0,0,Width,Height));bmp.Save(Path.Combine(path,"page"+i+".png"));}
  }
  ShowPage(0);
 }
 void Maps(){
  L(body,"区域标注图    /    Stella’s Tomb Raider Site",10,0,490,42,14,gold);
  Btn(body,"收集与挑战攻略",516,3,167,36,()=>Safe(()=>Process.Start("https://www.tombraiders.net/stella/walks/TR10walk/collectibles.html")));
  L(body,"点击在浏览器中打开，需联网。包含剧透，勾选仅记录本地手动进度。",10,45,670,35,10,dim);
  var done=Path.Combine(config,"已探索.txt");
  var set=new HashSet<string>(File.Exists(done)?File.ReadAllLines(done):new string[0]);
  int i=0;
  foreach(string line in MapsData.Rows){
   var a=line.Split('|');int x=i%2*347,y=88+i/2*39;i++;
   var c=new CheckBox{Checked=set.Contains(a[0]),Bounds=new Rectangle(x+5,y,23,35)};body.Controls.Add(c);
   c.CheckedChanged+=delegate{if(c.Checked)set.Add(a[0]);else set.Remove(a[0]);Safe(()=>File.WriteAllLines(done,set));};
   Btn(body,a[0],x+31,y,305,34,()=>Safe(()=>Process.Start("https://www.tombraiders.net/stella/walks/TR10walk/"+a[1])));
  }
 }
 bool Available(int i){return s!=null&&(i==0||i==1||i==2||i==3||(i==4||i==5||i==7||i==9)&&s.HasBag||i==8&&s.HasXP||i==10);}
 void RefreshState(){
  for(int i=0;i<11;i++)if(buttons[i]!=null){
   var b=buttons[i];bool on=keep.Wanted[i];bool supported=i==0||i==1||i==2||i==3||i==4||i==5||i==7||i==8||i==9||i==10;
   b.Text=i==7&&on&&Available(i)&&!s.CoinReady?"等待金币":!supported?"未适配":!Available(i)?(on?"等待恢复":"未识别"):on?"已开启":"关闭";
   if(i==10&&costBusy&&(!on||costs==null))b.Text=on?"开启中…":"恢复中…";
   if(i==1&&on&&s!=null)b.Text=s.DamageLabel;
   if(i==5&&on&&s!=null&&s.GunCount==0)b.Text="等待枪械";
   b.Enabled=CanToggle(i)&&confirm.Checked;b.BackColor=on?Color.FromArgb(18,84,72):bg;b.ForeColor=on?mint:gold;
  }
  search.Enabled=!busy&&game!=null;
  if(bound){for(int i=0;i<13;i++)UnregisterHotKey(Handle,100+i);bound=false;}
 }
 Crafting costs;
 bool costBusy,closing,restoreFailed;
 long nextCheck;
 async void SyncCosts(){
  if(costBusy||game==null||game.P.HasExited||restoreFailed)return;
  bool wanted=keep.Wanted[10]&&s!=null&&!closing;
  if(!wanted&&costs==null)return;
  if(wanted&&costs!=null&&elapsed.ElapsedMilliseconds<nextCheck)return;
  bool verify=wanted&&costs!=null;
  var worker=costs??new Crafting(game);
  costBusy=true;
  if(!verify)RefreshState();
  try{
   await Task.Run(delegate{
    try{
     if(!wanted)worker.Restore();
     else if(verify)worker.Verify();
     else worker.Enable();
    }catch{if(!game.P.HasExited)worker.Restore();throw;}
   });
   costs=wanted?worker:null;
   nextCheck=elapsed.ElapsedMilliseconds+6000;
  }catch(Exception){
   keep.Wanted[10]=false;
   if(game.P.HasExited||worker.Count==0){
    costs=null;status.Text="配方校验失败，已停止免材料";
   }else{
    restoreFailed=true;costs=worker;status.Text="请重启游戏，配方恢复未确认";
   }
  }finally{
   costBusy=false;
   if(!verify||!keep.Wanted[10])RefreshState();
   if(!restoreFailed&&!game.P.HasExited&&((keep.Wanted[10]&&s!=null&&!closing)!=(costs!=null)))SyncCosts();
   if(closing&&!busy&&!costBusy)BeginInvoke(new Action(Close));
  }
 }
 void Toggle(int i){
  if(closing||!confirm.Checked||!CanToggle(i)||i==10&&restoreFailed)return;
  keep.Wanted[i]=!keep.Wanted[i];if(i==10)SyncCosts();if(sound.Checked)System.Media.SystemSounds.Asterisk.Play();RefreshState();
 }
 void Preset(bool explore){
  if(s==null||!confirm.Checked){details.Text="请等待识别玩家并确认备份";return;}
  keep.Clear();SyncCosts();
  if(!explore){factors[0].Value=factors[3].Value=2;keep.Wanted[0]=keep.Wanted[3]=true;}
  else{keep.Wanted[2]=true;keep.Wanted[4]=s.HasBag;}RefreshState();
 }
 void Stop(bool detach){
  keep.Clear();SyncCosts();
  var last=s??previous;
  if(last!=null&&game!=null&&!game.P.HasExited)try{last.Stop();}
  catch(Exception){details.Text="角色已切换，属性恢复未确认";s=null;}
  previous=null;
  if(detach){costs=null;restoreFailed=false;s=null;if(game!=null){game.Dispose();game=null;}failures=0;nextScan=0;}
  RefreshState();
 }
 void Poll(){
  if(busy||costBusy)return;
  if(game!=null&&game.P.HasExited){Stop(true);confirm.Checked=false;details.Text="游戏已退出，已清除本次开关";}
  if(game==null){
   var ps=Process.GetProcessesByName("ROTTR");
   status.Text=ps.Length==0?"等待游戏启动":"请仅运行一个游戏实例";
   if(ps.Length==1)try{game=new Game(ps[0]);status.Text="版本匹配  ·  请载入战役";}catch(Exception ex){status.Text=ex.Message;}
   foreach(var p in ps)if(game==null||p!=game.P)p.Dispose();
   RefreshState();
  }
 }
 void PauseForLoad(){
  if(s!=null){Safe(()=>s.RestoreDamage());previous=s;}
  s=null;SyncCosts();nextScan=elapsed.ElapsedMilliseconds+1200;
  status.Text="等待复活  ·  自动识别";
  details.Text=keep.Any?"已暂停写入，复活后自动恢复所选功能。F10 取消恢复。":"等待角色载入，识别将自动重试";
  RefreshState();
 }
 async void FindGame(){
  if(closing||busy||costBusy||game==null||game.P.HasExited)return;
  if(s!=null){Safe(()=>s.RestoreDamage());previous=s;s=null;}
  busy=true;RefreshState();status.Text="正在自动识别玩家…";
  var target=game;
  try{
   var found=await Task.Run(()=>target.Find());
   found.ConfirmAlive();
   await Task.Delay(400);
   if(target.P.HasExited)return;
   found.ConfirmAlive();found.AdoptScale(previous);
   s=found;previous=null;failures=0;nextScan=elapsed.ElapsedMilliseconds+10000;
   status.Text="已连接  ·  死亡后自动恢复";
   details.Text=keep.Any?"已重新识别玩家，正在恢复开关":"已识别玩家";
  }catch(Exception ex){
   failures=Math.Min(4,failures+1);nextScan=elapsed.ElapsedMilliseconds+failures*1500;
   status.Text="等待角色载入  ·  自动重试";
   details.Text=keep.Any?"所选功能已保留，按 F10 取消恢复。 "+ex.Message:ex.Message;
  }finally{busy=false;RefreshState();if(closing&&!costBusy)BeginInvoke(new Action(Close));}
 }
 void Tick(){
  if(closing)return;
  if(++ticks%40==0)Poll();
  if(ticks%4==0)UpdateKeys();
  if(busy||game==null)return;
  if(game.P.HasExited){Poll();return;}
  if(s==null){if(elapsed.ElapsedMilliseconds>=nextScan)FindGame();return;}
  try{
   bool pending=keep.Apply(s);
   s.Factor=(double)factors[0].Value;s.Defense=(double)factors[3].Value;
   s.DamageFactor=(float)factors[1].Value;
   string lastDamage=s.DamageLabel;
   int previousGunCount=s.GunCount;
   s.TickAlive();
   if(lastDamage!=s.DamageLabel||s.On[5]&&previousGunCount!=s.GunCount)RefreshState();
   SyncCosts();
   if((pending||s.On[1]&&!s.DamageReady||s.On[5]&&s.GunCount==0)&&elapsed.ElapsedMilliseconds>=nextScan){FindGame();return;}
   if(ticks%6==0&&!(costs!=null&&!keep.Wanted[10]))details.Text="生命  "+s.Life+" / "+s.Max+"       技能点  "+(s.HasXP?s.Skills.ToString():"未识别")+"       弹药储备  "+(s.On[4]?s.Ammo+" 类":"未启用")+(s.On[9]?"    材料 "+s.Materials+"/15":"")+(s.On[5]?"    弹匣 "+(s.GunCount>0?s.Clip+"/"+s.Capacity:"等待枪械"):pending?"    ·   等待部分组件加载":"    ·    自动恢复");
  }catch(System.IO.InvalidDataException){PauseForLoad();}
  catch(Exception ex){Stop(false);details.Text=ex.Message;status.Text="异常，已关闭功能";}
 }
}

class ReadableButton:Button {
 protected override void OnPaint(PaintEventArgs e){
  if(Enabled){base.OnPaint(e);return;}
  e.Graphics.Clear(BackColor);
  TextRenderer.DrawText(e.Graphics,Text,Font,ClientRectangle,Color.FromArgb(162,174,176),TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
 }
}
