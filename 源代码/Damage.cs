using System;
using System.IO;

partial class Session {
 sealed class DamageSlot {
  public readonly uint Ammo;
  public long Gun,Id,Definition;
  public float Original,Written;
  public DamageSlot(uint ammo){Ammo=ammo;}
 }
 readonly DamageSlot pistol=new DamageSlot(0xB62B6E6C), rifle=new DamageSlot(0x5C522579), shotgun=new DamageSlot(0xA230E397);
 public float DamageFactor=2;
 public bool DamageReady {get{return pistol.Gun!=0||rifle.Gun!=0||shotgun.Gun!=0;}}
 public string DamageLabel {get{if(!DamageReady)return "等待枪械";
  return (pistol.Gun!=0?"手枪 ":"")+(rifle.Gun!=0?"AK ":"")+(shotgun.Gun!=0?"霰弹":"");}}
 float GunValue(long w){return BitConverter.ToSingle(m.Read(w+0x488,4),0);}
 bool MatchesGun(long w,DamageSlot slot){
  return Owned(w)&&(uint)m.I(m.Q(w+0x560)+16)==slot.Ammo;
 }
 bool SameWeapon(DamageSlot slot){
  return Owned(slot.Gun)&&m.Q(m.Q(slot.Gun+8)+104)==slot.Id
   &&m.Q(slot.Gun+0x2b8)==slot.Definition;
 }
 void RestoreSlot(DamageSlot slot){
  if(slot.Gun==0)return;
  try{
   if(SameWeapon(slot)&&GunValue(slot.Gun)==slot.Written){
    m.Put(slot.Gun+0x488,BitConverter.GetBytes(slot.Original));
    Memory.Check(GunValue(slot.Gun)==slot.Original);
   }
  }finally{slot.Gun=0;}
 }
 public void RestoreDamage(){
  try{RestoreSlot(pistol);}finally{try{RestoreSlot(rifle);}finally{RestoreSlot(shotgun);}}
 }
 void UpdateDamage(){
  if(!On[1]){RestoreDamage();return;}
  Memory.Check(DamageFactor>=0.1f&&DamageFactor<=10);
  UpdateSlot(pistol);
  UpdateSlot(rifle);
  UpdateSlot(shotgun);
 }
 void UpdateSlot(DamageSlot slot){
  if(slot.Gun!=0){
   if(!SameWeapon(slot)||GunValue(slot.Gun)!=slot.Written)slot.Gun=0;
   else if(!MatchesGun(slot.Gun,slot)){RestoreSlot(slot);return;}
  }
  if(slot.Gun==0){
   long candidate=0;
   foreach(long w in weapons){
    try{
     if(!MatchesGun(w,slot))continue;
     if(candidate!=0)return;
     candidate=w;
    }catch(InvalidDataException){}
   }
   if(candidate==0)return;
   float value=GunValue(candidate);
   // Only accept known stock values. Never compound a previously applied factor.
   if(slot==rifle&&value!=1f&&value!=1.2f)return;
   if(slot==pistol&&value!=1.3f)return;
   if(slot==shotgun&&value!=1f)return;
   slot.Id=m.Q(m.Q(candidate+8)+104);
   slot.Definition=m.Q(candidate+0x2b8);
   slot.Original=slot.Written=value;
   slot.Gun=candidate;
  }
  float target=slot.Original*DamageFactor;
  if(target==slot.Written)return;
  Memory.Check(SameWeapon(slot)&&MatchesGun(slot.Gun,slot)&&GunValue(slot.Gun)==slot.Written);
  slot.Written=target;
  m.Put(slot.Gun+0x488,BitConverter.GetBytes(target));
  Memory.Check(GunValue(slot.Gun)==target);
 }
}
