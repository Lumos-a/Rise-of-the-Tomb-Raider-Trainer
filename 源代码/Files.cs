using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Diagnostics;
using System.Collections.Generic;
static class MapsData {
 public static readonly string[] Rows={
 "叙利亚 · 先知之墓|screenshots/prophets-tomb-map.png","西伯利亚荒野|screenshots/siberian-wilderness-map.png",
 "冰河洞穴|screenshots/glacial-cavern-map.png","苏联设施 · 总览|screenshots/soviet-installation-map.png",
 "苏联设施 · 火车站|screenshots/vista-train-yard-map.png","苏联设施 · 伐木场|screenshots/logging-camp-map.png",
 "苏联设施 · 古拉格|screenshots/gulag-map.png","苏联设施 · 铜矿|screenshots/copper-mill-map.png",
 "苏联设施 · 铜矿大桥|screenshots/copper-mill-bridge-map.png","废弃矿坑|screenshots/abandoned-mines-map.png",
 "地热山谷 · 总览|screenshots/geothermal-valley-map-main.png","地热山谷 · 第一阶段|screenshots/geothermal-valley-map-1.png",
 "地热山谷 · 第二阶段|screenshots/geothermal-valley-map-2.png","地热山谷 · 第三阶段|screenshots/geothermal-valley-map-3.png",
 "卫城|screenshots/acropolis-map.png","被淹没的档案室|screenshots/flooded-archives-map.png",
 "研究基地|screenshots/research-base-map.png","天象仪|screenshots/orrery-map.png",
 "不死军团之路|screenshots/path-deathless-map.png","失落之城|screenshots/lost-city-map.png"};
}
static class Saves {
 static string SteamUsers(){
  string root=Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam","SteamPath",null) as string;
  if(string.IsNullOrWhiteSpace(root))root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),"Steam");
  return Path.Combine(Path.GetFullPath(root),"userdata");
 }
 static string store=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"存档备份");
 static void CheckFolder(string path){
  for(var d=new DirectoryInfo(path);d!=null;d=d.Parent)
   if(d.Exists&&(d.Attributes&FileAttributes.ReparsePoint)!=0)throw new IOException("暂不支持链接目录");
 }
 public static void Copy(string src,string dest,bool replace){
  CheckFolder(src);CheckFolder(dest);Directory.CreateDirectory(dest);
  foreach(var f in new DirectoryInfo(src).GetFileSystemInfos()){
   string to=Path.Combine(dest,f.Name);
   if((f.Attributes&FileAttributes.ReparsePoint)!=0||(File.Exists(to)&&(File.GetAttributes(to)&FileAttributes.ReparsePoint)!=0))throw new IOException("检测到链接，操作中止");
   if(f is DirectoryInfo)Copy(f.FullName,to,replace);else File.Copy(f.FullName,to,replace);
  }
 }
 static string Pick(string title,string folder){
  using(var dlg=new FolderBrowserDialog{Description=title,SelectedPath=folder,ShowNewFolderButton=false}){
   return dlg.ShowDialog()==DialogResult.OK?dlg.SelectedPath:null;
  }
 }
 public static string Backup(string path,string dest){
  string to=Path.Combine(dest,DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"));
  if(!Directory.EnumerateFileSystemEntries(path).Any())throw new IOException("目录为空");
  Copy(path,to,false);return to;
 }
 public static bool Automatic(){
  string users=SteamUsers();
  if(Process.GetProcessesByName("ROTTR").Length!=0||!Directory.Exists(users))return false;
  var paths=Directory.GetDirectories(users).Select(x=>Path.Combine(x,@"391220\remote")).Where(Directory.Exists).ToArray();
  if(paths.Length!=1||Directory.GetFiles(paths[0]).Length==0)return false;
  string account=new DirectoryInfo(paths[0]).Parent.Parent.Name;uint id;
  if(!uint.TryParse(account,out id))return false;
  string dest=Path.Combine(store,account);
  if(Directory.Exists(dest)&&Directory.GetDirectories(dest,DateTime.Now.ToString("yyyyMMdd")+"-*").Length>0)return false;
  Backup(paths[0],dest);return true;
 }
 public static void Run(bool restore){
  if(Process.GetProcessesByName("ROTTR").Length>0)throw new IOException("请先退出游戏");
  string users=SteamUsers();
  var found=Directory.Exists(users)?Directory.GetDirectories(users).Select(x=>Path.Combine(x,@"391220\remote")).Where(Directory.Exists).ToArray():new string[0];
  string path=found.Length==1?found[0]:Pick("选择游戏存档目录 391220\\remote",users);
  if(path==null)return;
  if(!path.EndsWith(@"\391220\remote",StringComparison.OrdinalIgnoreCase))throw new IOException("目录与游戏编号不符");
  string account=new DirectoryInfo(path).Parent.Parent.Name;uint id;
  if(!uint.TryParse(account,out id))throw new IOException("无法确认 Steam 账号");
  string dest=Path.Combine(store,account);string src=null;
  if(restore){
   if(!Directory.Exists(dest))throw new IOException("该账号尚无备份");
   src=Pick("选择该账号的备份时间目录",dest);if(src==null)return;
   if(!String.Equals(Path.GetDirectoryName(src),dest,StringComparison.OrdinalIgnoreCase)||!Directory.EnumerateFileSystemEntries(src).Any())throw new IOException("无效备份");
   if(MessageBox.Show("将覆盖同名存档，额外文件保留。先备份当前版本。\n"+path,"确认恢复",MessageBoxButtons.OKCancel)!=DialogResult.OK)return;
  }
  string saved=Backup(path,dest);
  if(restore)Copy(src,path,true);
  MessageBox.Show((restore?"已恢复。原存档已备份到":"已备份到")+"\n"+saved);
 }
}

