using System;
using System.Linq;
sealed class Continuity {
 public readonly bool[] Wanted=new bool[12];
 public bool Any {get{return Wanted.Any(x=>x);}}
 public void Clear(){Array.Clear(Wanted,0,Wanted.Length);}
 public bool Apply(Session player){
  Array.Copy(Wanted,player.On,Wanted.Length);
  if(!player.HasBag)player.On[4]=player.On[5]=player.On[7]=player.On[9]=false;
  if(!player.HasXP)player.On[8]=false;
  return player.On[7]!=Wanted[7]||player.On[5]!=Wanted[5]||player.On[4]!=Wanted[4]||player.On[8]!=Wanted[8]||player.On[9]!=Wanted[9];
 }
}
