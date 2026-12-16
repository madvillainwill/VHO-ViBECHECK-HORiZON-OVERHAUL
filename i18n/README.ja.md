<p align="center"><img src="../images/header.webp" width="100%" alt="ViBECHECK night cruise"></p>

<h1 align="center">ViBECHECK MOD LOADER LiTE <sup>2.1 alpha</sup></h1>

<p align="center"><b>Forza Horizon 6 のための、フルカスタム HUD、すっきりしたメニュー、リアルなライティング。小さなインストーラー、ワンクリック。</b></p>

<p align="center">
  <a href="https://github.com/madvillainwill/ViBECHECK-MOD-LOADER-VML/releases/download/v2.1-alpha/VML-Lite-2.1-alpha-b188.zip"><img src="https://img.shields.io/badge/DOWNLOAD-VML%20LITE%202.1%20ALPHA-A970FF?style=for-the-badge&logo=windows&logoColor=white" alt="ダウンロード"></a>
</p>
<p align="center"><sub>Xbox アプリ / Game Pass PC · Windows 10/11 · 解像度・アスペクト比を問わず対応 · インストール不要、DLL なし</sub></p>

<p align="center"><a href="../README.md">English</a> · <a href="README.es.md">Español</a> · <a href="README.pt-BR.md">Português</a> · <a href="README.fr.md">Français</a> · <a href="README.de.md">Deutsch</a> · <a href="README.it.md">Italiano</a> · <b>日本語</b> · <a href="README.ko.md">한국어</a> · <a href="README.zh-CN.md">简体中文</a></p>

---

## 機能

| | |
|---|---|
| **HUD** | シェブロン型の車アイコンを使ったシャープなミニマップ、コンパス、ナビ行、コンボイリスト、ドリフトレーダー、細くすっきりしたスピードメーター、XP とドリフトスコアを横に並べたスキルフィード、見やすいネームタグ、読みやすいテレメトリーページ。ミニマップをさらに引いたホットピンク版（GIRLFROMEUROPE）もあります。 |
| **Look** | OLED を意識したすっきりしたメニューと 3 列の車選択、リアルなライティング、リアルな夜、ビネットなし、モーションブラーなし、素早いアニメーション。 |
| **Game** | 固定されるフォトモードの天候、空いた道路、静かな起動、フェスティバル映像のスキップ、素早いホイールスピン。 |
| **Videos** | クラブのスタート画面、ヒント付きのロード動画、回転するロードロゴ。 |

各項目はそれぞれ独立したスイッチです。好きなものにチェックを入れて **APPLY** を押し、チェックを外せば元に戻ります。名前の横の小さな <b>*</b> は、まだゲーム内で試していないことを示します。

## スクリーンショット

すべて HUD を入れた状態のゲーム内で撮影。他のプレイヤーのゲーマータグはぼかしてあります。

<p align="center"><a href="../images/hud/full-hud.jpg"><img src="../images/hud/full-hud.jpg" width="100%" alt="ゲーム内の HUD 全体"></a></p>
<p align="center"><sub><b>HUD 全体</b> · コンパス、コンボイリスト、VIBELINK ナビ行、ミニマップ、ドリフトレーダー、スピードメーター</sub></p>

<table>
<tr>
<td width="50%" align="center"><a href="../images/hud/minimap.jpg"><img src="../images/hud/minimap.jpg" alt="カスタムミニマップ"></a><br><sub><b>カスタムミニマップ</b> · 傾けたカメラ、シェブロンの車、すっきりした道路、シャープなアイコン</sub></td>
<td width="50%" align="center"><a href="../images/hud/name-tags.jpg"><img src="../images/hud/name-tags.jpg" alt="ネームタグ"></a><br><sub><b>ネームタグ</b> · 小さく半透明、フレンドとコンボイにはティールのマーカー</sub></td>
</tr>
<tr>
<td align="center"><a href="../images/hud/gauges.jpg"><img src="../images/hud/gauges.jpg" alt="スピードメーターとドリフトレーダー"></a><br><sub><b>スピードメーターとドリフトレーダー</b> · 細いダイヤル、ギアの横に RPM x 1000、上にレーダー</sub></td>
<td align="center"><a href="../images/hud/telemetry.jpg"><img src="../images/hud/telemetry.jpg" alt="テレメトリーページ"></a><br><sub><b>テレメトリーページ</b> · ハンドル、シフトゲート、9 つのライブ値を 1 枚のパネルに</sub></td>
</tr>
</table>

<p align="center"><a href="../images/hud/skill-feed-night.jpg"><img src="../images/hud/skill-feed-night.jpg" width="100%" alt="スキルフィードとリアルな夜"></a></p>
<p align="center"><sub><b>スキルフィードとリアルな夜</b> · ヘッドライトだけが頼り、スコアは左上</sub></p>

## 仕組み

- **ゲーム自身のファイルの中で動作。** 各 MOD はゲームに元からある UI と設定ファイルを編集し、ゲーム自身のアセットを再利用します。DLL なし、インジェクションなし、メモリアクセスなし。
- **何も失われません。** 置き換えるファイルはすべて事前にバックアップします。MOD のチェックを外すか *Remove everything* を押せば、ゲームは元どおりです。
- **どんな解像度・画面比率にも対応。** HUD はゲーム自身の UI 単位で作られ、画面の四隅に固定されているので、1080p から 4K 以上まで解像度に合わせて拡大縮小します。テレメトリーページ、車選択、コンパスはインストール時にモニターの比率に合わせて調整されます：16:9、16:10、21:9、32:9、その中間のどれでも。
- **PC に軽い。** ローダーのアニメーションヘッダーはハードウェアデコードの動画なので、控えめな PC でも滑らかです。

## 今後のビルドで追加予定

パックのすべての色、サイズ、位置、タイミングは、動作するコードとは切り離されたシンプルな値です。今後のビルドでは、これらの値を自分で選べる設定としてローダーに追加します：

- **ミニマップの固定ズーム。** ミニマップを常に近め、または遠めに固定するスライダー。これまでで最も要望の多い変更です。
- **さらなるユーザー設定。** 同じ値をもとに、HUD パーツやメニューの色、サイズ、位置をファイル編集なしで調整できるようにします。

## インストール

1. Forza Horizon 6 を閉じます。
2. **[VML-Lite-2.1-alpha-b188.zip](https://github.com/madvillainwill/ViBECHECK-MOD-LOADER-VML/releases/download/v2.1-alpha/VML-Lite-2.1-alpha-b188.zip)** をダウンロードして展開し、`VML-Lite-2.1-alpha-b188.exe` を実行します。Windows の警告が出たら：*詳細情報 → 実行*。
3. 好きなものにチェックを入れて **APPLY** を押します。
4. ゲームの設定で：**HUD スケール 66%**、セーフゾーンは**一番外側**まで。

> [!WARNING]
> **フォトモードの天候：** 天候の設定を左端の **Default** まで動かさないでください。ゲームがクラッシュします。ほかの天候を選んでそのままにしてください。

## ドキュメント

詳しいドキュメントは英語です。パックによるすべての変更を、ファイルごとに元の値と新しい値を並べて記載しています：

| | |
|---|---|
| [マップとナビゲーション](../docs/map-and-navigation.md) | ミニマップ、シェブロン、道路、コンパス、コンボイリスト、ドリフトレーダー · 255 件の変更 |
| [メーターとフィード](../docs/gauges-and-feeds.md) | スピードメーター、タコメーター、テレメトリー、スキルフィード、ネームタグ · 165 件の変更 |
| [メニューと起動](../docs/menus-and-boot.md) | メニュー、車選択、スプラッシュ、起動、天候、動画 · 185 件の変更 |

制作の途中で作ったツールと、ゲームが UI をどう保存しているかについて分かったこと：

| | |
|---|---|
| [tools/](../tools/) | ゲーム ZIP の再パッカー、BC7/BC1 テクスチャコーデック、FMOD バンク用ツール、すべての純正ファイルで検証したバリデーター、HUD グリッド |
| [notes/](../notes/) | ゲームが HUD、マップ、メニューをどうパックし、拡大縮小し、描画しているか、ファイルごとに記録 |

---

<p align="center"><sub><b>アルファ版：</b>自分の環境では毎日動いていますが、粗い部分があるかもしれません。バグやアイデアは：<a href="mailto:will@vibecheckcarclub.net">will@vibecheckcarclub.net</a><br>
非公式のファンプロジェクトです。Playground Games、Xbox Game Studios、Microsoft とは関係ありません。自己責任でご利用ください。<br>
<a href="https://www.vibecheckcarclub.net">vibecheckcarclub.net</a></sub></p>
