using System;
using System.IO;
using System.Collections.Generic;
partial class Session {
 readonly List<long> weapons=new List<long>();
 public int GunCount,Clip,Capacity,TopUps;
 public void SetGuns(IEnumerable<long> candidates){
  weapons.Clear();
  foreach(long w in candidates)try{
   if(Owned(w))weapons.Add(w);
  }catch(InvalidDataException){}
 }
 bool Owned(long w){
  if(m.Q(w)!=m.B+0xd5c700||m.Q(w+24)!=m.B+0xd5c730||m.Q(w+0x330)!=entityId)return false;
  long id=m.Q(m.Q(w+8)+104);
  if((uint)id>=30000||id>>32==0)return false;
  long e=m.B+0x24eead0+288L*(uint)id;
  int k=m.I(m.B+0x1101d04);
  if(m.Q(e+280)!=id||k<0||k>=m.I(e+208)||k>=4096)return false;
  long member=m.Q(m.Q(e+216)+8*k);
  return member>65535&&m.Q(member)==m.B+0xd5c320&&m.Q(member+24)==entityId;
 }
 int ClipLimit(long w){
  if(!Owned(w)||m.I(w+0x56c)!=0)return 0;
  int index=m.W(w+0x580);
  if(index>1||m.W(w+0x584)!=index)return 0;
  long ds=m.Q(w+0x6e0);
  if(m.Q(ds)!=m.B+0xd5c660||m.Q(ds+8)!=w+24||m.I(ds+44)!=index||m.I(ds+40)!=0)return 0;
  long cfg=m.Q(w+0x578),def=m.Q(w+0x2b8),mode=m.Q(w+0x560);
  long first=m.Q(def+0x2f8);
  if(first<=65535||m.I(def+0x300)<=index||first+0x358L*index!=cfg||m.Q(cfg+0x30)!=mode||m.I(cfg+0x38)<1||m.I(mode+4)!=0)return 0;
  uint ammo=(uint)m.I(mode+16);
  // Build 9575745: secondary profile confirmed for regular pistol rounds only.
  if(index==1&&ammo!=0xB62B6E6C)return 0;
  if(ammo!=0xB62B6E6C&&ammo!=0xAA96C1D1&&ammo!=0x5C522579&&ammo!=0xA230E397)return 0;
  int max=m.I(m.Read(cfg+0xac,1)[0]==0?def:cfg+0xb0)+m.I(w+0x4b8);
  if(max<2||max>250)return 0;
  long bank=m.Q(inv+0x3a8);
  if(m.Q(bank)!=m.B+0xd5a938||m.Q(bank+8)!=inv+24)return 0;
  long buckets=m.Q(bank+64);
  if(buckets<1||buckets>4096)return 0;
  long a=m.Q(m.Q(bank+40)+8*(ammo%buckets));
  for(int i=0;a!=0&&i<128;i++,a=m.Q(a))
   if((uint)m.I(a+8)==ammo)return Math.Min(max,m.W(a+12));
  return 0;
 }
 public void TopUpClips(bool readOnly=false){
  GunCount=Clip=Capacity=0;
  if(!HasBag||!Is(m,inv,V,owner))return;
  foreach(long w in weapons){
   int target,n;
   try{
    target=ClipLimit(w);if(target<1)continue;
    n=m.I(w+0x588);if(n<0||n>target)continue;
   }catch(InvalidDataException){continue;}
   GunCount++;Clip=n;Capacity=target;
   if(readOnly||n>=target)continue;
   if(Validate()<1||ClipLimit(w)!=target||m.I(w+0x588)!=n)continue;
   m.Set(w+0x588,target);Clip=target;TopUps++;
  }
 }
}
