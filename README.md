# ROTTR Offline Trainer · 古墓丽影：崛起离线助手

[中文](#中文) · [English](#english) · [下载 / Downloads](../../releases/latest)

## 中文

适用于《古墓丽影：崛起》Steam **Build 9575745** 的 Windows x64 单人战役修改器。界面为简体中文，支持死亡或读档后重新识别角色，并在同一游戏进程内恢复已选开关。

### 快速开始

1. 退出游戏，等待 Steam 云同步结束。从 Releases 下载 EXE，放进有写入权限的独立文件夹。也可以按下方步骤自行编译。
2. 打开助手，在「设置与备份」核对存档备份。建议另存一个测试存档。助手会在程序旁创建本地配置和备份目录。
3. 进入离线单人战役，确认已备份，等助手识别角色后开启功能。助手无法识别游戏模式，请勿在联机模式使用。
4. 按 F10 关闭所有功能，等待配方恢复后正常退出。若恢复失败，请重启游戏。已经制作的物品、补入的资源和技能点可能保存在存档中。

### 默认快捷键 / Default controls

| 按键 / Key | 功能 | Effect |
| --- | --- | --- |
| Num 1 | 生命上限倍率，保持当前血量比例 | Scale maximum health and preserve the current health percentage |
| Num 3 | 持续回血，无法抵挡致命伤 | Regenerate health after nonlethal hits |
| Num 4 | 防御倍率，返还部分非致命伤害 | Recover a fraction of nonlethal damage |
| Num 5 | 回补储备弹药 | Replenish reserve ammunition |
| Num 6 | 免换弹，仍会消耗总弹量 | Refill the primary magazine using available ammunition |
| Num 9 | 技能点补至 10 | Top up skill points to 10 |
| Num 0 | 补满已有库存记录的 15 类材料 | Refill up to 15 material types with existing inventory records |
| Ctrl + 1 | 免材料制作与升级，保留工具、图纸和剧情前置 | Waive material costs while retaining tool, blueprint and story requirements |
| Ctrl + 2 | 打开收集地图与攻略入口 | Open the collection guide panel |
| F10 / F11 | 全部关闭 / 隐藏或显示窗口 | Disable all / hide or show the window |

**实测范围**　免换弹已用一把 7 发手枪验证，限默认射击模式。可搭配 Num 5 使用。免材料可用于没有库存记录的材料，请等开关完成切换后再制作。地图页面链接到 Stella 的外部攻略，需要联网，不会在游戏地图上添加图标。伤害倍率、无限氧气和无限货币尚未适配。

## English

A Windows x64 trainer for the offline single-player campaign of *Rise of the Tomb Raider*, Steam **Build 9575745**. The desktop interface is in Simplified Chinese. Selected features resume after respawning or loading a save within the same game process. The table above lists the default controls.

### Quick start

1. Close the game and wait for Steam Cloud to finish syncing. Download the EXE from Releases into a separate writable folder or build it locally.
2. Launch the trainer and check your backup under **设置与备份** (Settings and backup). Use a separate test save. Backups and preferences stay beside the executable.
3. Load the offline campaign, confirm the backup and wait for player detection. The trainer cannot detect the game mode. Keep it out of multiplayer.
4. Press F10 and wait for recipe costs to return before closing the trainer. Restart the game if restoration fails. Crafted items, resources and skill points can persist in saves.

**Coverage**　No reload was tested with one seven-round pistol in standard fire mode. Combine Num 6 with Num 5 to replenish reserves. Free crafting also works with missing materials. Wait for the toggle to finish before crafting. The guide opens external links to Stella’s walkthrough and requires internet access. It does not add in-game markers. Damage scaling, unlimited oxygen and unlimited currency are unavailable.

## 编译与测试 / Build and test

Windows x64 · .NET Framework 4.x · PowerShell

~~~powershell
.\源代码\Build.ps1
~~~

脚本使用系统自带的 64 位 C# 编译器生成 EXE 并运行自测。可设置环境变量 ROTTR_EXE 来额外核对本机游戏文件哈希。自测不会连接正在运行的游戏。

The script builds the EXE with the 64-bit .NET Framework C# compiler and runs self-tests without attaching to a game. Optionally set ROTTR_EXE to the game executable path to verify its hash.

本项目为非官方工具，会读写游戏进程内存。请自行备份。仓库不含游戏文件或玩家存档。

This unofficial tool reads and writes game memory. Keep an independent backup. No game files or player saves are distributed.
