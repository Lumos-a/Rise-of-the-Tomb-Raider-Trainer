using System;
using System.Collections.Generic;

// Candidate links in the map reveal path. IDs are not coordinates or completion flags.
static class MapIndex {
 public static int CountLinks(Memory m) {
  var ids=new HashSet<int>();
  long root=m.Q(m.B+0x2e1e720);Memory.Check(root>65535);
  int budget=12000;
  foreach(int offset in new[]{0x1a0,0x1c8,0x1f0,0x218,0x240,0x290,0x358,0x1b0,0x1d8,0x200,0x228}){
   int stride=(offset==0x1c8||offset==0x1d8)?40:32;
   long tab=m.Q(root+offset);int n=m.I(root+offset+8);
   Memory.Check(n>=0&&n<=512&&(n==0||tab>65535));
   for(int i=0;i<n;i++){
    long group=tab+i*stride;
    long rows=m.Q(group+16);int count=m.I(group+24);
    Memory.Check(count>=0&&count<=2048&&(count==0||rows>65535));
    for(int j=0;j<count;j++){
     long row=rows+j*96;
     Memory.Check(--budget>=0);
     int size=m.I(row+88);
     Memory.Check(size>=0&&size<=512);
     if(size==0)continue;
     long ptr=m.Q(row+80);Memory.Check(ptr>65535);
     byte[] data=m.Read(ptr,size*4);
     for(int k=0;k<size;k++)ids.Add(BitConverter.ToInt32(data,k*4));
    }
   }
   Memory.Check(tab==m.Q(root+offset)&&n==m.I(root+offset+8));
  }
  Memory.Check(root==m.Q(m.B+0x2e1e720));
  return ids.Count;
 }
}
