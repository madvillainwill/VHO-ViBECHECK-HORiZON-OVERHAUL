<h2 align="center">ViBECHECK HORiZON OVERHAUL</h2>

<p align="center"><b>为 PC 版《极限竞速：地平线 6》带来全新 HUD、手绘地图和更清爽的暂停菜单。</b><br>还可以自定义车辆外观和加载画面。无需注入或 DLL，游玩时可以关闭 VHO。</p>

<p align="center"><sub>应用支持 7 种语言，本页面有 9 种语言：<br><a href="../README.md">English</a> · <a href="README.es.md">Español</a> · <a href="README.pt-BR.md">Português</a> · <a href="README.fr.md">Français</a> · <a href="README.de.md">Deutsch</a> · <a href="README.it.md">Italiano</a> · <a href="README.ja.md">日本語</a> · <a href="README.ko.md">한국어</a> · <b>简体中文</b></sub></p>

选择 **Light** 或 **Full** 其中一个版本。两者都包含 145 个标识焕新文件。

| 下载 · VHO 5.4.1 Beta | 大小 | 内容 |
| --- | ---: | --- |
| [**Light**](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4.1-beta/VHO-5.4.1-Light.zip) | 85 MB | 安装程序，含标准 Gen2 地图。 |
| [**Full**](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4.1-beta/VHO-5.4.1-Full.zip) | 557 MB | 安装程序，含 Gen4 地图。勾选 **HUD → 高清地图** 即可，无需浏览文件。 |
| [**Gen4 · HD-Map.zip**](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4.1-beta/HD-Map.zip) | 471 MB | 仅含供 Light 升级的 Gen4 地图。保留 ZIP 的压缩状态。 |

<p align="center">
  <sub>Windows 10/11 &nbsp;·&nbsp; Xbox app / PC Game Pass</sub><br>
  <sub>由 vibecheck, LLC 数字签名。查看方法：右键点击 EXE → 属性 → 数字签名。</sub>
</p>

<p align="center"><a href="https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/"><img src="../images/set/hud.jpg" width="100%" alt="驾驶 HUD，游戏内截图"></a><br><sub>游戏内截图，VHO 5.2。其他玩家的名字已更改。 <a href="https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/">逐项查看 HUD ↗</a></sub></p>

<a id="quick-start"></a>

1. 关闭 FH6。如果之前单独安装过旧版高清地图，请先用随附的还原工具将其移除。
2. 将 **Light** 或 **Full** 的 ZIP 解压一次，保持 `VHO.exe` 和 `Custom/World.zip` 的目录结构，保留内层 ZIP 的压缩状态。
3. 打开 `VHO.exe`。如需 Gen4，先选择 **HUD → VHO（推荐）**。使用 **Full** 时，勾选 **高清地图**。使用 **Light** 时，通过 **高清地图 → 浏览…** 选中 `HD-Map.zip`。点击 **应用**，然后启动 FH6。

**要更新？** 下载新的 ZIP，重复同样的 3 个步骤。不要删除旧的 VHO 文件夹，里面有你的备份。

<sub>在 FH6 中把用户界面缩放设为 66%，并把两个安全区滑块都拉到最左边。</sub>

**注意：** 使用模组可能导致账号或电脑被封禁。我在测试时就遇到过，请自行承担风险。

**想卸载？** **工具 → 移除已安装的模组** 会恢复你的原始文件。

---

<details>
<summary><b>VHO 5.4.1 Beta 的新内容</b></summary>

- **HUD → 浏览…** 可直接选择 ZIP。原有的 `Custom/HD Map.zip` 仍可使用。
  如果 Windows 的 `tar` 支持 RAR，也可以选择未加密且未分卷的 RAR 文件，其中须包含通过验证的 ZIP 或全部 340 张通过验证的地图瓦片。
- 夜间灯光测试仅影响车辆卡片，默认关闭。
- **自定义 → 车辆外观增强** 用一个复选框统一控制 26 辆车的熏黑尾灯、6 辆车的深色内饰和 1995 款 Corvette ZR-1 的白色液晶屏。
  同一个选项还会增添轮胎光泽（Wet Look）、移除车轮动态模糊，并启用排气回火（50–200）。
  如果你在 5.2 中只选了其中几项，原来的选择会保留到你勾选或取消勾选该选项为止。
  点击缩略图可放大查看。**自定义仪表盘** 列出了包含的仪表盘。
- 在 **媒体** 中，可以设置大、中两种启动画面、Bulma 加载图标、最多三张加载图片，以及本地菜单视频和加载视频。
- **游戏 → 标识焕新** 可以一次安装或移除全部 145 个文件。高清地图单独设置。场景纹理仍在测试中，FH6 可能继续显示原图。
- 在 **工具** 中，可以查看配置和操作记录，也可以移除模组。
- **注意。** 启用“固定天气”后，在照片模式下将天气切回默认值可能导致 FH6 崩溃。

![Gen4 地图预览：东京四季](../images/set/gen4-seasons.jpg)

![暂停菜单是左侧的列表。](../images/set/pause-menu.jpg)

<sub>VHO 5.2</sub>

[全部改动（英文）↗](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/tag/v5.4.1-beta)

</details>

<details>
<summary><b>卸载或遇到问题</b></summary>

- **卸载：** 工具 → 移除已安装的模组。
- **Windows 对 EXE 发出警告：** 它有 vibecheck, LLC 的数字签名，但新版本刚发布时仍可能出现警告。
- **VHO 请求管理员权限：** Windows 不允许它写入游戏文件夹。
- **没有仪表或雷达：** 在 FH6 中打开车速表和漂移雷达。
- **菜单不正常：** 在游戏标签中选择原版菜单，然后点击 **应用**。
- **路上没有车流：** 这是游戏标签里的“关闭交通车辆”开关。

</details>

<details>
<summary><b>更多页面（英文）</b></summary>

- [HUD Maker](../hud-maker.md)
- [菜单](../menus-and-boot.md)
- [自己的画面、图标和视频](../custom.md)
- [更新日志](../CHANGELOG.md)
- [README](../README.md)

</details>

---


<p align="center"><sub><a href="ROADMAP.zh-CN.md">计划</a> &nbsp;·&nbsp; <a href="mailto:will@vibecheckcarclub.net">报告问题</a> &nbsp;·&nbsp; <a href="https://www.vibecheckcarclub.net">vibecheckcarclub.net</a><br>非官方粉丝项目，与 Playground Games、Xbox Game Studios 和 Microsoft 无关。</sub></p>
