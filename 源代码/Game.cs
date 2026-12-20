using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

abstract class Memory {
 public long B;
 public abstract byte[] Read(long a,int n);
 public abstract void Put(long a,byte[] data);
 public long Q(long a){return BitConverter.ToInt64(Read(a,8),0);}
 public int I(long a){return BitConverter.ToInt32(Read(a,4),0);}
 public int W(long a){return BitConverter.ToUInt16(Read(a,2),0);}
 public void Set(long a,int n){Put(a,BitConverter.GetBytes(n));}
 public static void Check(bool ok){if(!ok)throw new InvalidDataException("数据不匹配或场景已切换");}
}
sealed class Game:Memory,IDisposable {
 public const string Hash="4DAAD0E31A0B64BF5CC079881BA254C5F5392CE506444A7F8B38C28076437C7F";
 public static bool Match(string path){
  using(var s=File.OpenRead(path))using(var h=SHA256.Create())
   return BitConverter.ToString(h.ComputeHash(s)).Replace("-","")==Hash;
 }
 [StructLayout(LayoutKind.Sequential)] struct Region {public long addr,alloc;public uint prot,pad;public long size;public uint state,access,type,pad2;}
 [DllImport("kernel32")] static extern IntPtr OpenProcess(int rights,bool inherit,int pid);
 [DllImport("kernel32")] static extern bool CloseHandle(IntPtr h);
 [DllImport("kernel32")] static extern bool ReadProcessMemory(IntPtr h,long a,byte[] b,long n,out long done);
 [DllImport("kernel32")] static extern bool WriteProcessMemory(IntPtr h,long a,byte[] b,long n,out long done);
 [DllImport("kernel32")] static extern long VirtualQueryEx(IntPtr h,long a,out Region r,long n);
 IntPtr handle,writer;
 public readonly Process P;
 public Game(Process p){
  P=p;var mod=p.MainModule; B=mod.BaseAddress.ToInt64();
  if(p.ProcessName!="ROTTR"||!Match(mod.FileName))throw new Exception("游戏版本不匹配");
  handle=OpenProcess(0x410,false,p.Id);Check(handle!=IntPtr.Zero);
 }
 public override byte[] Read(long a,int n){
  var b=new byte[n];long done;Check(a>65535&&ReadProcessMemory(handle,a,b,n,out done)&&done==n);return b;
 }
 readonly object writeLock=new object();
 public override void Put(long a,byte[] b){
  lock(writeLock)WriteChecked(a,b);
 }
 void WriteChecked(long a,byte[] b){
  Check(!P.HasExited&&a>65535);
  if(writer==IntPtr.Zero)writer=OpenProcess(0x438,false,P.Id);
  Region r;long done;
  Check(writer!=IntPtr.Zero&&!P.HasExited&&VirtualQueryEx(writer,a,out r,48)>0&&r.type==0x20000&&r.access==4&&r.addr+r.size>=a+b.Length);
  Check(WriteProcessMemory(writer,a,b,b.Length,out done)&&done==b.Length);
 }
 public Session Find(){
  var players=new List<long>();var hp=new List<long>();var inv=new List<long>();var guns=new List<long>();
  var buf=new byte[1048576];Region r;
  for(long a=65536;VirtualQueryEx(handle,a,out r,48)>0&&r.addr+r.size>a;a=r.addr+r.size){
   if(r.state!=4096||r.type!=0x20000||r.access!=4)continue;
   for(long j=0;j<r.size;j+=buf.Length){
    long n=Math.Min(buf.Length,r.size-j),done,start=r.addr+j;
    if(!ReadProcessMemory(handle,start,buf,n,out done))continue;
    for(int k=0;k+8<=done;k+=8){
     if(buf[k]==0&&buf[k+1]==0xc7&&BitConverter.ToInt64(buf,k)==B+0xd5c700)guns.Add(start+k);
     if(buf[k]!=0x40&&buf[k]!=0x58)continue;
     long vt=BitConverter.ToInt64(buf,k)-B;
     if(vt==Session.H)hp.Add(start+k);
     if(vt==Session.P)players.Add(start+k);
     if(vt==Session.V)inv.Add(start+k);
    }
   }
  }
  var session=Session.Select(this,players,hp,inv);
  session.SetGuns(guns);
  return session;
 }
 public void Dispose(){if(writer!=IntPtr.Zero)CloseHandle(writer);CloseHandle(handle);P.Dispose();}
}

partial class Session {
 public const long H=0xd28e40,P=0xd7d658,V=0xd5a958;
 readonly Memory m;readonly long player,owner,h,ds,inv,xp;
 readonly long entityId;
 int original,applied;float last;
 public int Life,Max,Skills=-1,Ammo;
 public bool HasBag {get{return inv!=0;}}
 public bool HasXP {get{return xp!=0;}}
 public bool[] On=new bool[12];
 public double Factor=2,Defense=2;
 static bool Is(Memory m,long p,long v,long owner){
  return p>65535&&m.Q(p)==m.B+v&&m.Q(p+24)==m.B+v+48&&owner>65535&&m.Q(p+8)==owner;
 }
 public static Session Select(Memory m,List<long> pp,List<long> hh,List<long> vv){
  var result=new List<Session>();
  foreach(long p in pp)try{
   long o=m.Q(p+8);if(!Is(m,p,P,o))continue;
   var health=hh.Where(a=>Is(m,a,H,o)).ToArray();
   var bags=vv.Where(a=>Is(m,a,V,o)).ToArray();
   if(health.Length==1)result.Add(new Session(m,p,o,health[0],bags.Length==1?bags[0]:0));
  }catch(InvalidDataException){}
  if(result.Count!=1)throw new Exception("未找到唯一玩家，请进入主线后重新识别");
  return result[0];
 }
 Session(Memory mem,long p,long o,long health,long bag){
  m=mem;player=p;owner=o;h=health;inv=bag;ds=m.Q(h+0x2a8);
  entityId=m.Q(owner+0x68);
  original=applied=m.I(h+0x2c4);last=Validate();
  try{xp=Experience();Skills=m.I(xp+0x44);Memory.Check(Skills>=0&&Skills<=999);}
  catch(InvalidDataException){xp=0;Skills=-1;}
 }
 long Experience(){
  long id=m.Q(owner+0x68);uint index=(uint)id;
  Memory.Check(index<30000&&(id>>32)!=0);
  long e=m.B+0x24eead0+index*0x120L;
  Memory.Check(m.Q(e+0x118)==id);
  int k=m.I(m.B+0x10faa90);Memory.Check(k>=0&&k<m.I(e+0xd0)&&k<4096);
  long key=m.Q(m.Q(m.Q(e+0xd8)+8*k)+0x450);
  long count=m.Q(m.B+0x2d8bd18);Memory.Check(key!=0&&count>0&&count<65536);
  long node=m.Q(m.Q(m.B+0x2d8bd00)+8*(long)((ulong)key%(ulong)count));
  for(int i=0;i<64&&node!=0;i++,node=m.Q(node)){
   if(m.Q(node+8)!=key)continue;
   long ptr=m.Q(m.Q(node+16)+0x6258);Memory.Check(m.Q(ptr)==m.B+0xd7d538);return ptr;
  }
  throw new InvalidDataException();
 }
 float Validate(){
  Memory.Check((uint)entityId<30000&&(entityId>>32)!=0&&m.Q(owner+0x68)==entityId&&m.Q(m.B+0x24eead0+(uint)entityId*0x120L+0x118)==entityId);
  Memory.Check(Is(m,player,P,owner)&&Is(m,h,H,owner)&&m.Q(h+0x2a8)==ds&&m.Q(ds)==m.B+0xd28de0&&m.Q(ds+8)==h+24);
  Max=m.I(h+0x2c4);var data=m.Read(ds+40,8);
  Life=BitConverter.ToInt32(data,0);float f=BitConverter.ToSingle(data,4);
  Memory.Check(Max==applied&&Max>=1&&Max<=10000000&&Life>=0&&f>=0&&f<=Max+1&&Math.Abs(Life-f)<1.01);return f;
 }
 void Health(float n){
  var b=new byte[8];BitConverter.GetBytes((int)n).CopyTo(b,0);BitConverter.GetBytes(n).CopyTo(b,4);m.Put(ds+40,b);Life=(int)n;
 }
 void Scale(int target,float current){
  float next=current>=1?Math.Max(1,Math.Min(target,current*target/applied)):0;
  bool decreasing=target<applied;
  if(decreasing)Health(next);
  m.Set(h+0x2c4,target);applied=Max=target;
  if(!decreasing)Health(next);
  last=next;
 }
 readonly Dictionary<long,int> reserves=new Dictionary<long,int>();
 // ROTTR 9575745: inventory quantity setter checks this table before the ammo bank.
 // Only these crafting inputs are eligible. Never classify by quantity alone.
 public static readonly uint[] MaterialIds={0,0x4D826A39,0x5F2885E7,0x5F28F125,0x045EC57E,0x6EE65E59,0x1EC99446,0x90F8019C,0xFA60F478,0xC50146F2,0xEF21C8DA,0x50B025C6,0x50F3E958,0x104D7CDF,0x55C9ED57,0,0x97C8C7FB};
 static bool Ammunition(uint id){
  return id==0x8863BA99||id==0xAA96C1D1||id==0x5C522579||id==0xB62B6E6C||id==0xA230E397;
 }
 public int Materials;
 public bool CoinReady;
 const uint AncientCoin=0xE42682B1;
 int Limit(int type,int fallback=100){
  long count=m.Q(inv+0x328);
  if(count==0)return fallback;
  long cap=m.Q(inv+0x330),tab=m.Q(inv+0x318);
  Memory.Check(count>0&&count<=4096&&cap>0&&cap<=65536&&tab>65535);
  long node=m.Q(tab+8*(long)((uint)type%(ulong)cap));
  for(int i=0;node!=0;i++,node=m.Q(node)){
   Memory.Check(i<count&&node>65535);
   if(m.I(node+8)==type)return m.W(node+12);
  }
  return fallback;
 }
 void Refill(){
  Memory.Check(Is(m,inv,V,owner));long bank=m.Q(inv+0x3a8);
  Memory.Check(m.Q(bank)==m.B+0xd5a938&&m.Q(bank+8)==inv+24);
  long size=m.Q(bank+0x38),cap=m.Q(bank+0x40),tab=m.Q(bank+40);
  Memory.Check(size>=0&&size<=512&&cap>0&&cap<=4096);
  var items=new Dictionary<long,int>();
  for(int i=0;i<cap;i++)for(long a=m.Q(tab+8*i);a!=0;a=m.Q(a)){
   Memory.Check(items.Count<size&&!items.ContainsKey(a)&&(uint)m.I(a+8)%(ulong)cap==(ulong)i);
   items.Add(a,m.I(a+8));
  }
  Memory.Check(items.Count==size&&items.Values.Distinct().Count()==size);Ammo=0;Materials=0;CoinReady=false;
  long table=0;
  if(On[9]){
   long root=m.Q(m.B+0x2d57430);
   Memory.Check(m.I(root)==176&&m.I(root+16)==21);
   table=m.Q(root+24);
  }
  foreach(var entry in items){
   long a=entry.Key;int n=m.W(a+12),peak;
   uint key=(uint)entry.Value;
   int index=Array.IndexOf(MaterialIds,key);
   if(On[7]&&key==AncientCoin){
    peak=Limit(entry.Value,0);
    if(peak!=850||n>peak)continue;
    CoinReady=true;
   }else if(On[9]&&key!=0&&index>0){
    long def=table+96*index;
    if((uint)m.I(def)!=key||m.I(def+8)!=1)continue;
    peak=Limit(entry.Value,0);
    if(peak<=0||peak>999||n>peak)continue;
    Materials++;
   }else if(On[4]&&Ammunition(key)){
    Ammo++;
    if(n>9999)continue;
    reserves.TryGetValue(entry.Value,out peak);
    peak=Math.Min(Limit(entry.Value),Math.Max(peak,n));
    reserves[entry.Value]=peak;
   }else continue;
   if(n>=peak)continue;
   Memory.Check(Validate()>=1&&Is(m,inv,V,owner));
   if(index>0||key==AncientCoin)Memory.Check(Limit(entry.Value,0)==peak);
   Memory.Check(m.Q(inv+0x3a8)==bank&&m.Q(bank+40)==tab&&m.Q(bank+56)==size&&m.Q(bank+64)==cap&&m.I(a+8)==entry.Value&&m.W(a+12)==n);
   m.Put(a+12,BitConverter.GetBytes((ushort)peak));
  }
 }
 public void Diagnose(){
  Console.WriteLine("HP {0}/{1}, inventory {2}, skill {3}",Life,Max,HasBag,Skills);
  try{
   long bank=m.Q(inv+0x3a8);
   Console.WriteLine("bank type {0:X}, owner {1}, count {2}, buckets {3}",m.Q(bank)-m.B,m.Q(bank+8)==inv+24,m.Q(bank+56),m.Q(bank+64));
   long cap=m.Q(bank+64),tab=m.Q(bank+40);
   Memory.Check(cap>0&&cap<=4096);
   int total=0;
   for(int i=0;i<cap;i++)for(long a=m.Q(tab+8*i);a!=0;a=m.Q(a)){
    Memory.Check(++total<=128);
    Console.WriteLine("inventory {0:X8} = {1}/{2}",m.I(a+8),m.W(a+12),Limit(m.I(a+8),0));
   }
  }catch(Exception){Console.WriteLine("bank unavailable");}
  try{
   long root=owner;
   long slots=m.Q(m.B+0x2d8bd18);
   Console.WriteLine("global slots {0}, entries {1}",slots,m.Q(m.B+0x2d8bd10));
   if(slots>0&&slots<4096)for(int j=0;j<slots;j++){
    long nd=m.Q(m.Q(m.B+0x2d8bd00)+j*8);
    if(nd==0)continue;
    try{long pt=m.Q(m.Q(nd+16)+0x6258);
     Console.WriteLine("entry type {0:X}, skill {1}",m.Q(pt)-m.B,m.I(pt+68));}catch(InvalidDataException){}
   }
   long id=m.Q(root+0x68);uint index=(uint)id;
   long e=m.B+0x24eead0+index*0x120L;
   int k=m.I(m.B+0x10faa90);
   Console.WriteLine("entity {0}, k {1}, matches {2}, slots {3}",index,k,id==m.Q(e+0x118),m.I(e+0xd0));
   long obj=m.Q(m.Q(e+0xd8)+8*k),key=m.Q(obj+0x450);
   long count=m.Q(m.B+0x2d8bd18);
   Console.WriteLine("key nonzero {0}, buckets {1}",key!=0,count);
   Memory.Check(count>0&&count<65536);
   long node=m.Q(m.Q(m.B+0x2d8bd00)+8*(long)((ulong)key%(ulong)count));
   for(int i=0;i<64&&node!=0;i++,node=m.Q(node)){
    if(m.Q(node+8)!=key)continue;
    long ptr=m.Q(m.Q(node+16)+0x6258);
    Console.WriteLine("XP type {0:X}, points {1}",m.Q(ptr)-m.B,m.I(ptr+68));
   }
  }catch(Exception){Console.WriteLine("exp unavailable");}
 }
 // Carry intent across respawns, never carry player pointers or reserve quantities.
 public void ConfirmAlive(){
  last=Validate();
  Memory.Check(Life>0);
 }
 public void AdoptScale(Session previous){
  if(previous!=null&&previous.m==m&&previous.h==h&&previous.applied==applied)
   original=previous.original;
 }
 public void Tick(){TickCore(false);}
 public void TickAlive(){TickCore(true);}
 void TickCore(bool requireAlive){
  float current=Validate();
  if(requireAlive)Memory.Check(Life>0);
  int target=On[0]?Math.Max(1,(int)Math.Round(original*Factor)):original;
  Memory.Check(target<=10000000);
  if(target!=applied)Scale(target,current);
  else if(current>=1&&(On[2]||(On[3]&&current<last))){
   float n=On[2]?Max:Math.Max(1,(float)(last-(last-current)/Defense));
   if(n!=current)Health(n);last=n;
  }else last=current;
  if(!On[4])reserves.Clear();
  if(On[4]||On[7]||On[9])Refill();
  UpdateDamage();
  if(On[5])TopUpClips();
  if(xp!=0&&!On[8]){
   try{Skills=m.I(xp+0x44);}catch(InvalidDataException){Skills=-1;}
  }
  if(On[8]){
   Memory.Check(xp!=0&&Experience()==xp);Skills=m.I(xp+0x44);Memory.Check(Skills>=0&&Skills<=999);
   if(Skills<10){m.Set(xp+0x44,10);Skills=10;}
  }
 }
 public void Stop(){
  Array.Clear(On,0,On.Length);reserves.Clear();
  RestoreDamage();
  if(applied!=original)Scale(original,Validate());
 }
}
