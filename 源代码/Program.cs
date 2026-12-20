using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using System.Threading;
class Program {
 [STAThread] static int Main(string[] args){
  try{
   if(args.Length>0&&args[0]=="--test"){Tests.Run();return 0;}
   if(args.Length>0&&args[0]=="--preview"){
    Application.EnableVisualStyles();
    using(var form=new MainWindow())form.Preview(args[1]);return 0;
   }
   if(args.Length>0&&args[0]=="--check-session"){
    using(var g=new Game(System.Diagnostics.Process.GetProcessesByName("ROTTR")[0])){
     Session old=null;
     for(int i=0;i<2;i++){
      var next=g.Find();next.ConfirmAlive();Thread.Sleep(400);next.ConfirmAlive();next.AdoptScale(old);
      Console.WriteLine("Read-only identification {0} stable",i+1);old=next;
     }
    }return 0;
   }
   if(args.Length>0&&args[0]=="--read-only"){
    using(var g=new Game(System.Diagnostics.Process.GetProcessesByName("ROTTR")[0])){
     var s=g.Find();s.Diagnose();
     try{Console.WriteLine("Map candidate IDs: "+MapIndex.CountLinks(g));}
     catch(InvalidDataException){Console.WriteLine("Map index unavailable");}
    }return 0;
   }
   bool first;
   using(var mutex=new Mutex(true,"Local\\ROTTR_9575745_Assistant",out first)){
    if(!first){MessageBox.Show("助手已运行，按 F11 显示窗口");return 0;}
    Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);Application.Run(new MainWindow());
   }return 0;
  }catch(Exception e){if(args.Length>0)Console.WriteLine(e);else MessageBox.Show(e.Message);return 1;}
 }
}
class Tests:Memory {
 Dictionary<long,byte> data=new Dictionary<long,byte>();
 public override byte[] Read(long a,int n){byte[] b=new byte[n];for(int i=0;i<n;i++)data.TryGetValue(a+i,out b[i]);return b;}
 public override void Put(long a,byte[] b){for(int i=0;i<b.Length;i++)data[a+i]=b[i];}
 void Ptr(long a,long x){Put(a,BitConverter.GetBytes(x));}
 void Component(long p,long vt){Ptr(p,B+vt);Ptr(p+24,B+vt+48);Ptr(p+8,900000);}
 const long hp=200000,ds=300000,p=100000,v=400000;
 void Life(int n){Set(ds+40,n);Put(ds+44,BitConverter.GetBytes((float)n));}
 void Exercise(){
  B=0x140000000;
  Component(p,Session.P);Component(hp,Session.H);Component(v,Session.V);
  Ptr(hp+0x2a8,ds);Ptr(ds,B+0xd28de0);Ptr(ds+8,hp+24);Set(hp+0x2c4,100);Life(80);
  Ptr(p+0x31a8,900000);Ptr(900000+0x68,1L<<32);
  long e=B+0x24eead0;Ptr(e+0x118,1L<<32);Set(e+0xd0,1);Ptr(e+0xd8,910000);
  Ptr(910000,920000);Ptr(920000+0x450,12);Ptr(B+0x2d8bd18,1);Ptr(B+0x2d8bd00,930000);
  Ptr(930000,940000);Ptr(940008,12);Ptr(940016,950000);Ptr(950000+0x6258,990000);Ptr(990000,B+0xd7d538);
  long bank=500000;Ptr(v+0x3a8,bank);Ptr(bank,B+0xd5a938);Ptr(bank+8,v+24);Ptr(bank+40,600000);Ptr(bank+56,1);Ptr(bank+64,1);Ptr(600000,700000);Set(700008,unchecked((int)0x8863BA99));Set(700012,30);
  var s=Session.Select(this,new List<long>{p},new List<long>{hp},new List<long>{v});
  {const long w=3100000,gunOwner=3200000,member=3300000,weaponState=3400000,def=3500000,cfg=3600000,mode=3700000;
  Ptr(w,B+0xd5c700);Ptr(w+24,B+0xd5c730);Ptr(w+8,gunOwner);Ptr(w+0x330,1L<<32);
  Ptr(gunOwner+104,(1L<<32)+1);Ptr(e+288+280,(1L<<32)+1);
  Set(e+288+208,1);Ptr(e+288+216,3250000);Ptr(3250000,member);
  Ptr(member,B+0xd5c320);Ptr(member+24,1L<<32);
  Ptr(w+0x6e0,weaponState);Ptr(weaponState,B+0xd5c660);Ptr(weaponState+8,w+24);
  Ptr(w+0x578,cfg);Ptr(w+0x2b8,def);Ptr(w+0x560,mode);Set(def+0x300,1);Ptr(def+0x2f8,cfg);
  Ptr(cfg+0x30,mode);Set(cfg+0x38,1);Set(def,7);Set(w+0x588,4);
  Set(mode+16,unchecked((int)0xB62B6E6C));Set(700008,I(mode+16));
  s.SetGuns(new[]{w});s.On[5]=true;s.TickAlive();Check(s.Clip==7&&I(w+0x588)==7&&W(700012)==30);
  Put(w+0x488,BitConverter.GetBytes(1.3f));s.On[1]=true;
  s.TickAlive();s.TickAlive();Check(s.DamageReady&&BitConverter.ToSingle(Read(w+0x488,4),0)==2.6f);
  s.DamageFactor=4;s.TickAlive();Check(BitConverter.ToSingle(Read(w+0x488,4),0)==5.2f);
  s.On[1]=false;s.TickAlive();Check(!s.DamageReady&&BitConverter.ToSingle(Read(w+0x488,4),0)==1.3f);
  s.On[1]=true;s.TickAlive();s.Stop();Check(BitConverter.ToSingle(Read(w+0x488,4),0)==1.3f);
  s.On[1]=true;Set(mode+16,unchecked((int)0x8863BA99));s.TickAlive();Check(!s.DamageReady);
  Set(mode+16,unchecked((int)0xB62B6E6C));s.TickAlive();Put(w+0x488,BitConverter.GetBytes(1.5f));s.Stop();
  Check(BitConverter.ToSingle(Read(w+0x488,4),0)==1.5f);
  s.On[5]=true;
  {
   const long ak=3800000,akOwner=3900000,akMode=4000000,akDef=4100000;
   Ptr(ak,B+0xd5c700);Ptr(ak+24,B+0xd5c730);Ptr(ak+8,akOwner);Ptr(ak+0x330,1L<<32);
   Ptr(akOwner+104,(1L<<32)+2);Ptr(e+576+280,(1L<<32)+2);
   Set(e+576+208,1);Ptr(e+576+216,3250000);
   Ptr(ak+0x560,akMode);Ptr(ak+0x2b8,akDef);Set(akMode+16,unchecked((int)0x5C522579));
   Put(ak+0x488,BitConverter.GetBytes(1.2f));Put(w+0x488,BitConverter.GetBytes(1.3f));
   s.SetGuns(new[]{w,ak});s.On[1]=true;s.DamageFactor=2;s.TickAlive();s.TickAlive();
   Func<long,float> damage=addr=>BitConverter.ToSingle(Read(addr+0x488,4),0);
   Check(damage(w)==2.6f&&damage(ak)==2.4f);
   Put(ak+0x488,BitConverter.GetBytes(1.2f));s.TickAlive();Check(damage(ak)==2.4f);
   s.Stop();Check(damage(ak)==1.2f&&damage(w)==1.3f);
   Put(ak+0x488,BitConverter.GetBytes(1f));s.On[1]=true;s.TickAlive();Check(damage(ak)==2f);
   s.On[1]=false;s.TickAlive();Check(damage(ak)==1f);
   Set(akMode+16,unchecked((int)0xA230E397));s.On[1]=true;s.TickAlive();s.TickAlive();
   Check(damage(ak)==2f&&damage(w)==2.6f);s.Stop();Check(damage(ak)==1f&&damage(w)==1.3f);
   Put(ak+0x488,BitConverter.GetBytes(1.2f));s.On[1]=true;s.TickAlive();Check(damage(ak)==1.2f);s.Stop();
   Console.WriteLine("PASS shotgun multiplier, stop and unknown upgrade exclusion");
   s.SetGuns(new[]{w});s.On[5]=true;
   Console.WriteLine("PASS AK and pistol independent baselines, reset, recovery and stop");
  }
  Console.WriteLine("PASS pistol multiplier, no stacking, restore, bow and external change");
  Set(def,8);Set(def+0x300,7);Set(w+0x580,1);Set(w+0x584,1);Set(weaponState+44,1);
  Ptr(w+0x578,cfg+0x358);Ptr(cfg+0x358+0x30,mode);Set(cfg+0x358+0x38,1);
  Set(w+0x588,4);s.TopUpClips(true);Check(s.Capacity==8&&s.Clip==4&&I(w+0x588)==4);
  s.TickAlive();Check(I(w+0x588)==8&&W(700012)==30);
  Set(w+0x588,4);Set(weaponState+44,0);s.TickAlive();Check(I(w+0x588)==4);
  Set(weaponState+44,1);Set(mode+16,unchecked((int)0x5C522579));Set(700008,I(mode+16));
  s.TickAlive();Check(I(w+0x588)==4);
  Set(mode+16,unchecked((int)0xB62B6E6C));Set(700008,I(mode+16));
  Set(def,7);Set(def+0x300,1);Set(w+0x580,0);Set(w+0x584,0);Set(weaponState+44,0);Ptr(w+0x578,cfg);
  Console.WriteLine("PASS second pistol profile 4/8, read-only, mismatched state and rifle exclusion");
  Set(w+0x4b8,2);s.TickAlive();Check(I(w+0x588)==9);
  Set(700012,3);Set(w+0x588,1);s.TickAlive();Check(I(w+0x588)==3&&W(700012)==3);
  Set(w+0x588,1);Set(700012,0);s.TickAlive();Check(I(w+0x588)==1);
  Set(700012,30);Ptr(member+24,2L<<32);s.TickAlive();Check(I(w+0x588)==1);
  Ptr(member+24,1L<<32);Set(mode+16,unchecked((int)0x8863BA99));Set(700008,I(mode+16));s.TickAlive();
  Check(I(w+0x588)==1);s.Stop();
  Console.WriteLine("PASS magazine, upgrades, low and empty ammo, ownership and bow exclusion");}
  s.On[0]=true;s.Tick();Check(s.Max==200&&s.Life==160);
  s.On[3]=true;Life(120);s.Tick();Check(s.Life==140);
  s.On[2]=true;s.Tick();Check(s.Life==200);s.Stop();Check(s.Max==100&&s.Life==100);
  s.On[4]=s.On[8]=true;s.Tick();Set(700012,18);s.Tick();Check(W(700012)==30&&I(990000+0x44)==10);
  s.Stop();Set(700012,17);s.Tick();Check(W(700012)==17);
  // Separate ammo types, a lower carrying limit and an invalid chain.
  s.On[4]=true;s.Tick();
  Set(700008,unchecked((int)0xB62B6E6C));Set(700012,8);s.Tick();Check(W(700012)==8);
  Set(700012,7);s.Tick();Check(W(700012)==8);
  Ptr(v+0x318,610000);Ptr(v+0x328,1);Ptr(v+0x330,1);Ptr(610000,710000);
  Set(710008,unchecked((int)0xB62B6E6C));Set(710012,5);Set(700012,4);s.Tick();Check(W(700012)==5);
  Set(710012,10);Set(700012,3);s.Tick();Check(W(700012)==5);
  Ptr(700000,700000);Set(700012,2);
  try{s.Tick();throw new Exception("cyclic reserve table");}catch(InvalidDataException){}
  Check(W(700012)==2);Ptr(700000,0);s.Stop();
  Console.WriteLine("PASS ammo type isolation, capacity change, invalid chain");
  const long catalog=1700000,defs=1800000;
  Ptr(B+0x2d57430,catalog);Set(catalog,176);Set(catalog+16,21);Ptr(catalog+24,defs);
  s.On[9]=true;
  foreach(uint key in Session.MaterialIds){
   if(key==0)continue;
   int ix=Array.IndexOf(Session.MaterialIds,key);long def=defs+96*ix;
   Set(def,(int)key);Set(def+8,1);Set(700008,(int)key);Set(710008,(int)key);
   Set(710012,30);Set(700012,0);s.TickAlive();Check(W(700012)==30&&s.Materials==1);
   Set(700012,4);Set(710012,45);s.TickAlive();Check(W(700012)==45);
   Set(710008,0);Set(700012,2);s.TickAlive();Check(W(700012)==2);
   Set(710008,(int)key);Set(def,0);s.TickAlive();Check(W(700012)==2);
   Set(def,(int)key);
  }
  foreach(uint skip in new uint[]{0,0xE42682B1,0x8A42A581,0x9CDA8C92,0x8863BA99}){
   Set(710008,(int)skip);Set(700008,(int)skip);Set(700012,3);s.TickAlive();Check(W(700012)==3&&s.Materials==0);
  }
  s.Stop();
  const int coin=unchecked((int)0xE42682B1);
  Set(700008,coin);Set(710008,coin);Set(710012,850);Set(700012,18);
  s.On[7]=true;s.TickAlive();Check(s.CoinReady&&W(700012)==850);
  Set(700012,650);s.TickAlive();Check(W(700012)==850);
  Set(710012,849);Set(700012,18);s.TickAlive();Check(!s.CoinReady&&W(700012)==18);
  Set(710012,850);Set(700012,851);s.TickAlive();Check(W(700012)==851&&!s.CoinReady);
  Set(700008,0x5F28F125);Set(700012,2);s.TickAlive();Check(W(700012)==2&&!s.CoinReady);
  s.Stop();Set(700008,coin);Set(700012,18);s.TickAlive();Check(W(700012)==18);
  Console.WriteLine("PASS coins: refill, purchase simulation, capacity guard, isolation and stop");
  s.Stop();Set(700008,0x5F28F125);Set(710008,0x5F28F125);s.On[4]=true;
  s.TickAlive();Set(700012,1);s.TickAlive();Check(W(700012)==1);
  s.Stop();Set(700008,unchecked((int)0xB62B6E6C));Set(710008,unchecked((int)0xB62B6E6C));Set(710012,10);
  Console.WriteLine("PASS 15 materials, expansion, missing capacity, wrong catalog, exclusions, independent toggles");
  var keep=new Continuity();
  keep.Wanted[0]=keep.Wanted[2]=keep.Wanted[3]=keep.Wanted[4]=keep.Wanted[8]=true;
  keep.Apply(s);s.TickAlive();Check(s.Max==200);
  Life(0);Set(700012,1);Set(990000+68,0);
  try{s.TickAlive();throw new Exception("dead player");}catch(InvalidDataException){}
  Check(W(700012)==1&&I(990000+68)==0&&s.Life==0);
  Life(100);
  var same=Session.Select(this,new List<long>{p},new List<long>{hp},new List<long>{v});
  same.ConfirmAlive();same.AdoptScale(s);keep.Apply(same);same.TickAlive();
  Check(same.Max==200&&I(990000+68)==10&&W(700012)==1&&same.On[3]);
  same.Stop();Check(same.Max==100);
  const long h2=1500000,d2=1600000;
  Component(h2,Session.H);Ptr(h2+0x2a8,d2);Ptr(d2,B+0xd28de0);Ptr(d2+8,h2+24);
  Set(h2+0x2c4,120);Set(d2+40,90);Put(d2+44,BitConverter.GetBytes(90f));
  var fresh=Session.Select(this,new List<long>{p},new List<long>{h2},new List<long>());
  keep.Wanted[7]=keep.Wanted[9]=true;fresh.ConfirmAlive();fresh.AdoptScale(same);Check(keep.Apply(fresh)&&!fresh.On[4]&&keep.Wanted[4]&&!fresh.On[7]&&keep.Wanted[7]&&!fresh.On[9]&&keep.Wanted[9]);
  fresh.TickAlive();Check(fresh.Max==240&&fresh.Life==180);
  keep.Clear();keep.Apply(fresh);fresh.TickAlive();Check(fresh.Max==120&&!keep.Any&&Array.IndexOf(fresh.On,true)==-1);
  keep.Wanted[0]=true;keep.Clear();keep.Apply(same);same.TickAlive();Check(same.Max==100&&!same.On[0]);
  Console.WriteLine("PASS respawn pause, scale deduplication, new actor, delayed bag, cancel and reset");
  Ptr(e+0x118,2L<<32);try{same.ConfirmAlive();throw new Exception("stale generation");}catch(InvalidDataException){}
  Ptr(e+0x118,1L<<32);s=same;Life(0);s.On[2]=true;s.Tick();Check(s.Life==0);
  Ptr(hp+8,111111);try{s.Tick();throw new Exception("stale owner");}catch(InvalidDataException){}
  Console.WriteLine("PASS combat, stop, reserve, skills, death, owner");
  Ptr(B+0x2e1e720,1100000);Ptr(1100000+0x1c8,1200000);Set(1100000+0x1d0,2);
  Ptr(1200000+40+16,1300000);Set(1200000+40+24,2);
  Ptr(1300000+96+80,1400000);Set(1300000+96+88,3);
  Set(1400000,45);Set(1400004,25);Set(1400008,45);
  Check(MapIndex.CountLinks(this)==2);Set(1300000+96+88,-1);
  try{MapIndex.CountLinks(this);throw new Exception("invalid map length");}catch(InvalidDataException){}
  Console.WriteLine("PASS map stride, deduplication, invalid length");
  const long recipes=2000000,rows=2100000;
  Ptr(catalog+8,recipes);Set(recipes+64,3);Ptr(recipes+72,rows);
  Set(rows,0x50B025C6);Set(rows+4,1);Set(rows+16,0x55C9ED57);Set(rows+20,5);
  Set(rows+32,unchecked((int)0xE42682B1));Set(rows+36,18);Set(recipes+80,48);
  var c=new Crafting(this);c.Enable();c.Enable();c.Verify();
  Check(c.Count==2&&I(rows+4)==0&&I(rows+20)==0&&I(rows+36)==18&&I(recipes+80)==48);
  c.Restore();Check(I(rows+4)==1&&I(rows+20)==5&&c.Count==0);
  c.Enable();Set(rows+16,0);try{c.Restore();throw new Exception("stale recipe");}catch(IOException){}
  Check(c.Count==1&&I(rows+4)==1);Set(rows+16,0x55C9ED57);c.Restore();
  Console.WriteLine("PASS crafting zero costs, prerequisites, currency exclusion, stale record and restore");
 }
 public static void Run(){
  new Tests().Exercise();
  string folder=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"源代码","测试数据",Guid.NewGuid().ToString());
  string src=Path.Combine(folder,"remote");Directory.CreateDirectory(src);
  string f=Path.Combine(src,"slot.dat");File.WriteAllText(f,"a");
  string saved=Saves.Backup(src,Path.Combine(folder,"backup"));File.WriteAllText(f,"b");Saves.Copy(saved,src,true);
  Check(File.ReadAllText(f)=="a");Console.WriteLine("PASS save backup and restore");
  string game=Environment.GetEnvironmentVariable("ROTTR_EXE");
  if(File.Exists(game)){Check(Game.Match(game));Console.WriteLine("PASS local game hash");}
  Check(!Game.Match(f));Console.WriteLine("PASS wrong hash");
 }
}
