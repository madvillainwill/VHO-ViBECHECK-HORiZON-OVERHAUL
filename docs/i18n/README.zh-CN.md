<h1 align="center"><picture><source media="(prefers-reduced-motion: reduce)" srcset="../images/intro/vho.png"><img src="../images/intro/vho.gif" alt="ViBECHECK HORiZON OVERHAUL" width="100%"></picture></h1>

<p align="center"><a href="../README.md">English</a> · <a href="README.es.md">Español</a> · <a href="README.pt-BR.md">Português</a> · <a href="README.fr.md">Français</a> · <a href="README.de.md">Deutsch</a> · <a href="README.it.md">Italiano</a> · <a href="README.ja.md">日本語</a> · <a href="README.ko.md">한국어</a> · <b>简体中文</b></p>

## 下载

**[VHO Full Suite · 1.0 Beta · Build 1134](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v1.0-beta.1134/VHO-1.0-Beta-Build-1134-Full-Suite.7z)** · 7z · [查看最新版本](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/latest)

Forza Horizon 6 · Windows 10/11 · Xbox app / PC Game Pass. VHO 可独立运行。我们只测试了它与部分热门模组和附加组件的兼容性。

1. 关闭 FH6。将 VHO 解压到单独的文件夹中，运行 `VHO.exe`。如果 Windows 请求权限，请先确认发布者为 **vibecheck, LLC**，再允许操作。
2. 首次运行时，点击 **应用** 即可使用我推荐的设置，也可以先自行选择选项。
3. 保持 VHO 打开，等待操作完成。你可以在完成提示中启动 FH6，也可以关闭 VHO 后自行启动游戏。
4. 想改设置？退出 FH6，重新打开 VHO，勾选或取消勾选相应选项，再次点击 **应用**。

请保留之前的 VHO 文件夹，以便 VHO 找到已保存的预设并还原原始文件。

<details>
<summary><b>Light、可选 Gen 5 Redraw (Gen 5) 地图和 Full Suite 1136 实验版</b></summary>

- [VHO Light](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v1.0-beta.1134/VHO-1.0-Beta-Build-1134-Light.7z) 内含 HUD、HUD Maker 和深色菜单。切换到 Light 并应用设置后，Full Suite 独有的功能会被移除。
- [Gen 5](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v1.0-beta.1134/VHO-1.0-Beta-Build-1134-GEN5-Map.7z) 让四季的小地图和暂停菜单中的完整地图都能更清晰地显示道路与地形。Full Suite 已包含该地图包。 Light 默认使用 GEN2。如需 Gen 5，请将地图包解压到 `VHO.exe` 所在文件夹，合并 `maps` 文件夹并确认存在 `maps/GEN5`。在 **HUD** 中选择 **VHO+** 或 **VHO+ Mono** 等带地形的预设，勾选 **GEN5 Map** 后点击 **应用**。
- Full Suite 默认开启 **GEN5 Map**、**HD scenery** 和 **Vehicle customization**，三项均可单独开关。
- [Full Suite 1136 实验版](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/tag/v1.0-beta.1136-experimental.1) 提供极简 HUD、更多贴花编辑器行数，以及大黑地区道具和轮胎烟雾的可选测试。这些改动仍需在游戏中验证。

<img src="../images/1134/hud-light.png" width="47%" alt="VHO Light · Build 1134">&nbsp;&nbsp;<img src="../images/1134/hud-full.png" width="47%" alt="VHO Full Suite · Build 1134">

</details>

<p align="center"><img src="../images/shots/01-wrx-drift.jpg" width="49%" alt="装有熏黑尾灯的 WRX STI 正在漂移"> <img src="../images/shots/03-mazda.jpg" width="49%" alt="白色车身上的黑色马自达车标"></p>
<p align="center"><a href="../images/shots/README.md">查看全部九张游戏截图</a></p>

在 Full Suite 中开启 **Vehicle customization** 即可显示 **CARS** 选项卡。图片和视频在 **MEDIA** 中设置。开启 **HD scenery** 后可使用 **TOOLS → Drive Lab**。

可在 **QOL** 中找到 Fast Startup 和 Improved audio。这两个可选组件需要单独下载，各自在游戏文件夹中安装一个 DLL。使用模组可能会给账号带来风险。

启用 **Weather fix** 时，请勿在照片模式中对时间或天气使用 **Default** 或 **Reset**，否则 FH6 可能会崩溃。

将界面缩放设为 66%，两个安全区滑块都移到最左端。

## 恢复

关闭 FH6。要撤销 VHO 的常规更改，请选择 **工具 → 移除已安装的模组**。要移除 Fast Startup，请选择 **QOL → Fast Startup → 移除**。

1136 的实验功能需要单独移除。关闭 FH6，打开 **工具 → Local experiments**。如果操作中断，请先使用 **Recover tests**。切换版本或卸载前，请点击 **Restore tests**。

如果缺少安装记录，请先核对文件列表再确认。VHO 可能会将修改过的界面文件保存在 **Set aside** 中。请保留原来的 `mediapc` 文件夹（例如 `C:\XboxGames\Forza Horizon 6\Content\mediapc`），其中可能包含其他模组和指向备份位置的文件。

如果仍有原始文件缺失，请先备份其他模组，再通过 Xbox 应用验证并修复游戏文件。

Fast Startup 更新失败后可以重试。安装记录丢失时，VHO 也会检查观众和喇叭音效的修改。

## 驾驶界面与车身饰条

<img src="../images/shots/02-cockpit.jpg" width="100%" alt="从科尔维特驾驶舱看右上角的车辆卡片">

<img src="../images/shots/07-fairlady.jpg" width="100%" alt="Fairlady Z 432 后保险杠对比，左侧为黑色，右侧为原厂镀铬">
<p align="center"><em>Fairlady Z 432 · 改装后（黑色）／改装前（镀铬）</em></p>

[小地图与世界地图](../hud-maker.md#hd-map)

## 指南和资料

[FH6 模组制作手册 (PDF, 英文)](../VHO-Handbook.pdf) · [HUD](../hud-maker.md) · [菜单](../menus-and-boot.md) · [车辆](../custom.md) · [研究笔记](../notes/README.md) · [后续计划](ROADMAP.zh-CN.md) · [发行说明（英文）](../CHANGELOG.md#build-1134) · [提交反馈](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/issues)
