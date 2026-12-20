# ROTTR Offline Trainer · 古墓丽影：崛起离线助手

[中文](#中文) · [English](#english) · [下载 / Downloads](../../releases/latest)

## 中文

适用于《古墓丽影：崛起》Steam **Build 9575745** 的 Windows x64 单人战役修改器。界面为简体中文，支持死亡或读档后重新识别角色，并在同一游戏进程内恢复已选开关。

### v0.2.1 手枪免换弹修复

修复 Num 6 跳过第二套手枪配置的问题。现在可识别该配置下使用普通弹药的 8 发手枪。模拟测试已验证从 4 发补至 8 发，游戏内只读检查确认能同时识别手枪、AK 和霰弹枪。该手枪配置尚未进行连续射击实测。

### v0.2.0 更新说明

- **Num 2 · 枪械伤害倍率**　可调 0.1～10 倍，默认 2 倍。实测手枪单发从 655 提升到 1310，AK 从 1008 提升到 2016。霰弹枪为实验支持，命中弹丸数会影响总伤害，尚未确认精确倍数。
- 当前仅识别手枪原始参数 1.3、AK 原始参数 1 或 1.2、霰弹枪原始参数 1。按钮显示识别到的枪械。升级前请关闭倍率。关闭、按 F10 或正常退出时会尝试恢复原值。
- **Num 8 · 古代金币**　将已有且容量为 850 的金币记录持续补至 850。关闭后余额保留，可能写入存档。商人界面未刷新时请重新进入。余额变化已在游戏内确认，购买后回补仅通过模拟测试。
- 无限氧气尚未适配。切换版本前请正常关闭旧版助手，避免同时运行。

### 快速开始

1. 退出游戏，等待 Steam 云同步结束。从 Releases 下载 EXE，放进有写入权限的独立文件夹。也可以按下方步骤自行编译。
2. 打开助手，在「设置与备份」核对存档备份。建议另存一个测试存档。助手会在程序旁创建本地配置和备份目录。
3. 进入离线单人战役，确认已备份，等助手识别角色后开启功能。助手无法识别游戏模式，请勿在联机模式使用。
4. 按 F10 关闭所有功能，等待配方恢复后正常退出。若恢复失败，请重启游戏。已经制作的物品、补入的资源和技能点可能保存在存档中。

### 默认快捷键 / Default controls

| 按键 / Key | 功能 | Effect |
| --- | --- | --- |
| Num 1 | 生命上限倍率，保持当前血量比例 | Scale maximum health and preserve the current health percentage |
| Num 2 | 枪械伤害倍率 | Scale weapon damage |
| Num 3 | 持续回血，无法抵挡致命伤 | Regenerate health after nonlethal hits |
| Num 4 | 防御倍率，返还部分非致命伤害 | Recover a fraction of nonlethal damage |
| Num 5 | 回补储备弹药 | Replenish reserve ammunition |
| Num 6 | 免换弹，仍会消耗总弹量 | Refill the primary magazine using available ammunition |
| Num 8 | 古代金币补至 850 | Refill ancient coins to 850 |
| Num 9 | 技能点补至 10 | Top up skill points to 10 |
| Num 0 | 补满已有库存记录的 15 类材料 | Refill up to 15 material types with existing inventory records |
| Ctrl + 1 | 免材料制作与升级，保留工具、图纸和剧情前置 | Waive material costs while retaining tool, blueprint and story requirements |
| Ctrl + 2 | 打开收集地图与攻略入口 | Open the collection guide panel |
| F10 / F11 | 全部关闭 / 隐藏或显示窗口 | Disable all / hide or show the window |

**实测范围**　免换弹已用一把 7 发手枪验证，限默认射击模式。可搭配 Num 5 使用。免材料可用于没有库存记录的材料，请等开关完成切换后再制作。地图页面链接到 Stella 的外部攻略，需要联网，不会在游戏地图上添加图标。

## English

A Windows x64 trainer for the offline single-player campaign of *Rise of the Tomb Raider*, Steam **Build 9575745**. The desktop interface is in Simplified Chinese. Selected features resume after respawning or loading a save within the same game process. The table above lists the default controls.

### v0.2.1 pistol reload fix

Fixed Num 6 skipping the second pistol configuration. The trainer now recognizes its eight-round magazine with standard ammunition. A simulation verified the refill from four rounds to eight. A read-only in-game check detected the pistol, AK and shotgun together. Sustained fire with this pistol configuration has yet to be tested in game.

### v0.2.0 changes

- **Num 2 · Weapon damage**　Adjust from 0.1× to 10×, default 2×. At 2×, tested pistol damage increased from 655 to 1,310 and AK damage from 1,008 to 2,016. Shotgun support is experimental. Pellet hits vary, so the exact multiplier remains unverified.
- Supported base values are 1.3 for the pistol, 1 or 1.2 for the AK and 1 for the shotgun. The button lists detected weapons. Disable scaling before upgrading. Toggling off, pressing F10 or exiting normally attempts to restore the original values.
- **Num 8 · Ancient coins**　Refill an existing coin balance with a capacity of 850 to its limit. The balance remains after disabling and may be saved. Reopen the shop to refresh the display. Balance changes were verified in game. Refilling after a purchase was tested in simulation only.
- Unlimited oxygen remains unavailable. Close the previous trainer normally before launching this version.

### Quick start

1. Close the game and wait for Steam Cloud to finish syncing. Download the EXE from Releases into a separate writable folder or build it locally.
2. Launch the trainer and check your backup under **设置与备份** (Settings and backup). Use a separate test save. Backups and preferences stay beside the executable.
3. Load the offline campaign, confirm the backup and wait for player detection. The trainer cannot detect the game mode. Keep it out of multiplayer.
4. Press F10 and wait for recipe costs to return before closing the trainer. Restart the game if restoration fails. Crafted items, resources and skill points can persist in saves.

**Coverage**　No reload was tested with one seven-round pistol in standard fire mode. Combine Num 6 with Num 5 to replenish reserves. Free crafting also works with missing materials. Wait for the toggle to finish before crafting. The guide opens external links to Stella’s walkthrough and requires internet access. It does not add in-game markers.

## 编译与测试 / Build and test

Windows x64 · .NET Framework 4.x · PowerShell

~~~powershell
.\源代码\Build.ps1
~~~

脚本使用系统自带的 64 位 C# 编译器生成 EXE 并运行自测。可设置环境变量 ROTTR_EXE 来额外核对本机游戏文件哈希。自测不会连接正在运行的游戏。

The script builds the EXE with the 64-bit .NET Framework C# compiler and runs self-tests without attaching to a game. Optionally set ROTTR_EXE to the game executable path to verify its hash.

本项目为非官方工具，会读写游戏进程内存。请自行备份。仓库不含游戏文件或玩家存档。

This unofficial tool reads and writes game memory. Keep an independent backup. No game files or player saves are distributed.
