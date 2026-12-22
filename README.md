# BDTHPlugin

> **本仓库是基于 [LeonBlade/BDTHPlugin](https://github.com/LeonBlade/BDTHPlugin) 修改的版本。**
> 原作者：LeonBlade；修改者：极光。
> 主要改动：适配国服/国际服 Dalamud API 15（15.0.4.3 / net10.0）；全界面汉化。详见 [提交记录](https://github.com/Aphrora12450/BDTHPlugin/commits/main) 与 [Releases](https://github.com/Aphrora12450/BDTHPlugin/releases)。

## What is it?
BDTHPlugin is a Dalamud plugin for FFXIV which gives you more control over placing housing items.

## What do I need to run it?
First, you must use the [FFXIVQuickLauncher](https://github.com/goatcorp/FFXIVQuickLauncher) to run your game. The Quick Launcher allows for custom plugins to be installed to add new functionality to the game. To install, you first need to have the Quick Launcher setup for your game, instructions can be found on the [FFXIVQuickLauncher](https://github.com/goatcorp/FFXIVQuickLauncher) page.

## How do I install it?
在 Dalamud 的「设置 → 实验性功能 → 自定义插件仓库」中添加：

`https://raw.githubusercontent.com/Aphrora12450/BDTHPlugin/main/pluginmaster.json`（国服构建）

国际服请改用：`https://raw.githubusercontent.com/Aphrora12450/BDTHPlugin/main/pluginmaster-global.json`

然后在插件安装器中搜索 `Burning Down the House—Aurora` 安装（国服请使用国服构建，详见下方构建说明）。

### **ONLY ASK FOR HELP FOR THIS PLUGIN FROM ME OR ON MY DISCORD SERVER**

## How do I use it?
`/bdth` brings up the window to move items around. You **MUST** be in rotate mode for it to work.

Enabling the "Place Anywhere" checkbox will remove restrictions on placing items down for most cases.

Enabling the "Gizmo" checkbox will give you access to a movement tool in game to manipulate the selected object on all three axis.

Enabling the "Snap" checkbox will lock your gizmo movements to the interval defined in the "drag" box at the bottom.

Clicking on the image button will change the movement mode to world and local movement.

Click and drag on the boxes to change their values based on the drag input, alternatively, use the + and - buttons on the other inputs to adjust by the drag value as well. You can also enter numbers in here if you like by typing them.

`/bdth list` opens a furnishing list used for indoors. Allows you to sort objects by distance to refine the list of items in item dense house.

## FAQ
Please check out the [FAQ](https://github.com/LeonBlade/BDTHPlugin/wiki/FAQ) page to see if your issue might be listed here.

## Building from source

This fork builds against either the Chinese or the global Dalamud installation from the same source:

```powershell
# China (default): uses %APPDATA%\XIVLauncherCN\addon\Hooks\dev
dotnet build .\BDTHPlugin.sln -c Release

# Global: uses %APPDATA%\XIVLauncher\addon\Hooks\dev
dotnet build .\BDTHPlugin.sln -c Release -p:Use_Dalamud_CN=false
```

Or use the helper script to build both flavors into the `artifacts` directory:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\build.ps1 -Flavor both
```

The China and global clients ship different `FFXIVClientStructs` builds, so run the build made for your client. The packaged plugins are `artifacts\BDTHPlugin-cn.zip` and `artifacts\BDTHPlugin-global.zip`.

## Final message
Thank you for using my tool, I'm very grateful to everyone who uses my tools and I enjoy seeing what people do with them. If you wish to support me, you can do so at any of the links below. You can also join at the Discord to ask questions or share your creations.

**Ko-Fi:** https://ko-fi.com/LeonBlade

**Patreon:** https://patreon.com/LeonBlade

**Discord:** https://discord.gg/H4sSAyb25r
