<p align="center"><img src="../images/header.webp" width="100%" alt="ViBECHECK night cruise"></p>

<h1 align="center">ViBECHECK MOD LOADER LiTE <sup>2.1 alpha</sup></h1>

<p align="center"><b>为 Forza Horizon 6 打造的完整自定义 HUD、更简洁的菜单和真实的光照。一个小巧的安装程序，一键完成。</b></p>

<p align="center">
  <a href="https://github.com/madvillainwill/ViBECHECK-MOD-LOADER-VML/releases/download/v2.1-alpha/VML-Lite-2.1-alpha-b188.zip"><img src="https://img.shields.io/badge/DOWNLOAD-VML%20LITE%202.1%20ALPHA-A970FF?style=for-the-badge&logo=windows&logoColor=white" alt="下载"></a>
</p>
<p align="center"><sub>Xbox 应用 / Game Pass PC · Windows 10/11 · 支持任意分辨率和宽高比 · 无需安装，没有 DLL</sub></p>

<p align="center"><a href="../README.md">English</a> · <a href="README.es.md">Español</a> · <a href="README.pt-BR.md">Português</a> · <a href="README.fr.md">Français</a> · <a href="README.de.md">Deutsch</a> · <a href="README.it.md">Italiano</a> · <a href="README.ja.md">日本語</a> · <a href="README.ko.md">한국어</a> · <b>简体中文</b></p>

---

## 功能

| | |
|---|---|
| **HUD** | 使用 V 形车辆图标的清晰小地图、指南针、导航栏、车队列表、漂移雷达、纤细简洁的速度表、旁边显示 XP 和漂移分数的技能栏、干净的名字标签，以及清晰易读的遥测页面。另有热粉色版本（GIRLFROMEUROPE），小地图视角更远。 |
| **Look** | 受 OLED 启发的简洁菜单和 3 行选车界面、真实光照、真实夜晚、无暗角、无动态模糊、快速动画。 |
| **Game** | 拍照模式天气保持不变、空旷的道路、安静的启动、跳过嘉年华片段、快速转盘抽奖。 |
| **Videos** | 车队开始画面、带提示的加载视频、旋转的加载标志。 |

每一项都有独立开关。勾选想要的内容，按 **APPLY**，取消勾选即可恢复原版。名称旁的小 <b>*</b> 表示尚未在游戏中测试。

## 截图

全部在安装 HUD 后于游戏内拍摄。其他玩家的玩家代号已模糊处理。

<p align="center"><a href="../images/hud/full-hud.jpg"><img src="../images/hud/full-hud.jpg" width="100%" alt="游戏中的完整 HUD"></a></p>
<p align="center"><sub><b>完整 HUD</b> · 指南针、车队列表、VIBELINK 导航栏、小地图、漂移雷达和速度表</sub></p>

<table>
<tr>
<td width="50%" align="center"><a href="../images/hud/minimap.jpg"><img src="../images/hud/minimap.jpg" alt="自定义小地图"></a><br><sub><b>自定义小地图</b> · 倾斜视角、V 形车辆、更干净的道路、清晰的图标</sub></td>
<td width="50%" align="center"><a href="../images/hud/name-tags.jpg"><img src="../images/hud/name-tags.jpg" alt="名字标签"></a><br><sub><b>名字标签</b> · 小巧半透明，好友和车队成员用青色标记</sub></td>
</tr>
<tr>
<td align="center"><a href="../images/hud/gauges.jpg"><img src="../images/hud/gauges.jpg" alt="速度表和漂移雷达"></a><br><sub><b>速度表和漂移雷达</b> · 纤细表盘，挡位旁显示 RPM x 1000，上方是雷达</sub></td>
<td align="center"><a href="../images/hud/telemetry.jpg"><img src="../images/hud/telemetry.jpg" alt="遥测页面"></a><br><sub><b>遥测页面</b> · 方向盘、挡位图和九项实时数据集中在一个面板</sub></td>
</tr>
</table>

<p align="center"><a href="../images/hud/skill-feed-night.jpg"><img src="../images/hud/skill-feed-night.jpg" width="100%" alt="技能栏和真实夜晚"></a></p>
<p align="center"><sub><b>技能栏和真实夜晚</b> · 只靠车灯照明，分数在左上角</sub></p>

## 工作原理

- **直接使用游戏自己的文件。** 每个模组都只修改游戏现有的界面和配置文件，并复用游戏自身的素材。没有 DLL，不注入任何东西，不访问内存。
- **不会丢失任何东西。** 每个被替换的文件都会先备份。取消勾选某个模组，或按 *Remove everything*，游戏就会完全恢复原样。
- **任意分辨率，任意屏幕比例。** HUD 使用游戏自己的界面单位构建，并锚定在屏幕四角，因此会随分辨率缩放，从 1080p 到 4K 及以上。遥测页面、选车界面和指南针会在安装时按显示器的确切比例调整：16:9、16:10、21:9、32:9 以及介于其间的任何比例。
- **对电脑负担小。** 加载器的动画标题是硬件解码的视频，在配置一般的电脑上也很流畅。

## 后续版本计划

整套模组中的每个颜色、尺寸、位置和时间都是一个简单的数值，与实现它的代码分开存放。后续版本会把这些数值做成加载器里可以自己选择的设置：

- **固定小地图缩放。** 用一个滑块让小地图始终更近或更远。这是目前呼声最高的改动。
- **更多用户选项。** 基于同样的数值，无需修改文件即可调整 HUD 部件和菜单的颜色、尺寸和位置。

## 安装

1. 关闭 Forza Horizon 6。
2. 下载 **[VML-Lite-2.1-alpha-b188.zip](https://github.com/madvillainwill/ViBECHECK-MOD-LOADER-VML/releases/download/v2.1-alpha/VML-Lite-2.1-alpha-b188.zip)**，解压后运行 `VML-Lite-2.1-alpha-b188.exe`。如果 Windows 弹出警告：*更多信息 → 仍要运行*。
3. 勾选想要的内容，按 **APPLY**。
4. 在游戏设置中：**HUD 缩放 66%**，安全区域**调到最外侧**。

> [!WARNING]
> **拍照模式天气：** 不要把天气控件向左移到 **Default**，否则游戏会崩溃。选择其他任何天气并保持不动即可。

## 文档

详细文档为英文。按文件逐项列出模组做出的每一处改动，原始值与新值并排对照：

| | |
|---|---|
| [地图与导航](../docs/map-and-navigation.md) | 小地图、V 形图标、道路、指南针、车队列表、漂移雷达 · 255 处改动 |
| [仪表与信息栏](../docs/gauges-and-feeds.md) | 速度表、转速表、遥测、技能栏、名字标签 · 165 处改动 |
| [菜单与启动](../docs/menus-and-boot.md) | 菜单、选车界面、启动画面、启动流程、天气、视频 · 185 处改动 |

我在制作过程中编写的工具，以及对游戏如何存储界面的研究：

| | |
|---|---|
| [tools/](../tools/) | 游戏 ZIP 重新打包工具、BC7/BC1 纹理编解码器、FMOD 音频库工具、针对每个原版文件验证过的校验器、HUD 网格 |
| [notes/](../notes/) | 游戏如何打包、缩放和绘制 HUD、地图与菜单，逐个文件整理 |

---

<p align="center"><sub><b>Alpha 版：</b>在我的电脑上每天都在用，但仍可能有粗糙之处。问题或建议：<a href="mailto:will@vibecheckcarclub.net">will@vibecheckcarclub.net</a><br>
非官方粉丝项目，与 Playground Games、Xbox Game Studios 或 Microsoft 无关。使用风险自负。<br>
<a href="https://www.vibecheckcarclub.net">vibecheckcarclub.net</a></sub></p>
