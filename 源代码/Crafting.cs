using System;
using System.Collections.Generic;
using System.IO;

// Build 9575745. Only the quantity field of known material inputs is writable.
sealed class Crafting {
 readonly Memory mem;
 long root,recipes,types;
 sealed class Input {public long Recipe,Table,Row;public int Index,Key,Cost,Count;}
 readonly List<Input> saved=new List<Input>();
 public int Count {get{return saved.Count;}}
 public Crafting(Memory m){mem=m;}
 bool Current(){
  return root>65535&&mem.Q(mem.B+0x2d57430)==root&&mem.I(root)==176&&mem.Q(root+8)==recipes&&mem.I(root+16)==21&&mem.Q(root+24)==types;
 }
 byte[] Catalog(){
  Memory.Check(Current());
  return mem.Read(types,96*Session.MaterialIds.Length);
 }
 void CheckGroup(Input x){
  Memory.Check(mem.Q(mem.B+0x2d57430)==root);
  var header=mem.Read(x.Recipe+64,16);
  Memory.Check(BitConverter.ToInt32(header,0)==x.Count&&BitConverter.ToInt64(header,8)==x.Table);
 }
 int Cost(Input x,byte[] catalog){
  var data=mem.Read(x.Row,8);
  Memory.Check(BitConverter.ToInt32(data,0)==x.Key&&BitConverter.ToInt32(catalog,96*x.Index)==x.Key);
  return BitConverter.ToInt32(data,4);
 }
 public void Restore(){
  if(saved.Count==0)return;
  bool failed=false;long last=0;
  var catalog=Catalog();
  for(int i=saved.Count-1;i>=0;i--){
   Input x=saved[i];
   try{
    if(x.Recipe!=last){CheckGroup(x);last=x.Recipe;}
    if(Cost(x,catalog)==0)mem.Set(x.Row+4,x.Cost);
    Memory.Check(mem.I(x.Row+4)==x.Cost);
    saved.RemoveAt(i);
   }catch(Exception){failed=true;}
  }
  if(failed)throw new IOException("部分配方无法确认恢复，请重启游戏。");
 }
 public void Enable(){
  if(saved.Count>0){Memory.Check(Current());return;}
  root=mem.Q(mem.B+0x2d57430);recipes=mem.Q(root+8);types=mem.Q(root+24);
  Memory.Check(Current()&&recipes>65535&&types>65535);
  var catalog=Catalog();
  var headers=mem.Read(recipes,192*176);
  var plan=new List<Input>();var seen=new HashSet<long>();
  for(int r=0;r<176;r++){
   long recipe=recipes+192*r,table=BitConverter.ToInt64(headers,r*192+72);int n=BitConverter.ToInt32(headers,r*192+64);
   Memory.Check(n>=0&&n<=64&&(n==0||table>65535));
   if(n==0)continue;
   byte[] rows=mem.Read(table,16*n);
   for(int j=0;j<n;j++){
    int key=BitConverter.ToInt32(rows,j*16),cost=BitConverter.ToInt32(rows,j*16+4);
    int idx=Array.IndexOf(Session.MaterialIds,(uint)key);
    if(key==0||idx<=0||cost<=0)continue;
    Memory.Check(cost<=999&&BitConverter.ToInt32(catalog,96*idx)==key&&BitConverter.ToInt32(catalog,96*idx+8)==1);
    long row=table+j*16;
    if(seen.Add(row))plan.Add(new Input{Recipe=recipe,Table=table,Row=row,Index=idx,Key=key,Cost=cost,Count=n});
   }
  }
  Memory.Check(plan.Count>0);
  try{
   long last=0;
   foreach(Input x in plan){
    if(x.Recipe!=last){CheckGroup(x);last=x.Recipe;}
    Memory.Check(Cost(x,catalog)==x.Cost);
    saved.Add(x);mem.Set(x.Row+4,0);
    Memory.Check(mem.I(x.Row+4)==0);
   }
  }catch{Restore();throw;}
 }
 public void Verify(){
  Memory.Check(Count>0&&Current());
  byte[] catalog=Catalog(),rows=null;long last=0;
  foreach(Input x in saved){
   if(last!=x.Recipe){
    CheckGroup(x);last=x.Recipe;rows=mem.Read(x.Table,16*x.Count);
   }
   int offset=(int)(x.Row-x.Table);
   Memory.Check(BitConverter.ToInt32(catalog,96*x.Index)==x.Key&&BitConverter.ToInt32(rows,offset)==x.Key&&BitConverter.ToInt32(rows,offset+4)==0);
  }
 }
}
