<h2 align="center">ViBECHECK HORiZON OVERHAUL</h2>

<p align="center"><b>PC版 Forza Horizon 6 に新しいHUD、手描きのマップ、すっきりしたポーズメニューを追加します。</b><br>車の外観やロード画面も選べます。インジェクションやDLLは使いません。プレイ中はVHOを終了できます。</p>

<p align="center"><sub>アプリは7言語、このページは9言語に対応：<br><a href="../README.md">English</a> · <a href="README.es.md">Español</a> · <a href="README.pt-BR.md">Português</a> · <a href="README.fr.md">Français</a> · <a href="README.de.md">Deutsch</a> · <a href="README.it.md">Italiano</a> · <b>日本語</b> · <a href="README.ko.md">한국어</a> · <a href="README.zh-CN.md">简体中文</a></sub></p>

**Light** と **Full** のどちらかを選んでください。どちらにも看板の刷新用ファイル145個が含まれます。

| ダウンロード · VHO 5.4.1 Beta | 容量 | 内容 |
| --- | ---: | --- |
| [**Light**](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4.1-beta/VHO-5.4.1-Light.zip) | 85 MB | 標準のGen2マップを収録したインストーラー。 |
| [**Full**](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4.1-beta/VHO-5.4.1-Full.zip) | 557 MB | Gen4マップ付き。**HUD → HD マップ** にチェックを入れるだけで、ファイル選択は不要です。 |
| [**Gen4 · HD-Map.zip**](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4.1-beta/HD-Map.zip) | 471 MB | Light用のGen4マップのみ。ZIPは展開せずに保存してください。 |

<p align="center">
  <sub>Windows 10/11 &nbsp;·&nbsp; Xbox app / PC Game Pass</sub><br>
  <sub>vibecheck, LLC によるデジタル署名付き。確認方法：EXE を右クリック → プロパティ → デジタル署名。</sub>
</p>

<p align="center"><a href="https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/"><img src="../images/set/hud.jpg" width="100%" alt="走行HUD、ゲーム内スクリーンショット"></a><br><sub>ゲーム内スクリーンショット（VHO 5.2）。ほかの人の名前は変えています。 <a href="https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/">HUDを見てみる ↗</a></sub></p>

<a id="quick-start"></a>

1. FH6を終了します。旧HDマップを単体で導入している場合は、先に付属の復元ツールで削除してください。
2. **Light** または **Full** のZIPを一度だけ展開します。`VHO.exe` と `Custom/World.zip` はそのまま一緒に保存し、内側のZIPは展開しないでください。
3. `VHO.exe` を開きます。Gen4を使う場合は **HUD → VHO（おすすめ）** を選びます。**Full** では **HD マップ** にチェックを入れます。**Light** では **HD マップ → 参照…** で `HD-Map.zip` を指定します。**適用** を押してから FH6 を起動します。

**更新するとき：** 新しいZIPをダウンロードして、同じ3つの手順を行ってください。古いVHOフォルダーは消さないでください。バックアップが入っています。

<sub>FH6で、ユーザーインターフェイスの大きさを66%にし、セーフゾーンのスライダーを2つとも左端まで動かしてください。</sub>

**注意：** MODの使用でアカウントやPCがBANされることがあります。私もテスト中にBANされました。自己責任で使ってください。

**元に戻すには？** **ツール → 導入済みの Mod を削除** で元のファイルに戻ります。

---

<details>
<summary><b>VHO 5.4.1 Beta の新機能</b></summary>

- **HUD → 参照…** でZIPを直接選べます。既存の `Custom/HD Map.zip` もそのまま使えます。
  Windows の `tar` が RAR に対応していれば、検証済みのZIPまたは検証済みの地図タイル全340枚を収めた、暗号化や分割をしていないRARも使えます。
- 車両カードだけに光を加えるテスト機能は初期設定でオフです。
- **カスタム → 車の外観を強化** のチェックひとつで、26台のスモークテール、6台のダークインテリア、1995年式 Corvette ZR-1 の白い液晶をまとめて設定できます。
  同じ設定でタイヤのツヤ（Wet Look）、ホイールのブラー除去、バックファイア（50–200）も適用されます。
  5.2で一部だけ選んでいた場合、チェックを切り替えるまでその設定が残ります。
  サムネイルを選ぶと拡大できます。**カスタムメーター** に対象のメーターが一覧表示されます。
- **メディア** で大小2種類の起動画面、Bulmaの読み込みアイコン、最大3枚の読み込み画像、手持ちのメニュー用・読み込み用動画を設定できます。
- **ゲーム → 看板の刷新** で145個のファイルをまとめて導入・削除できます。HDマップは別に設定できます。背景のテクスチャはテスト中のため、元の画像が表示される場合があります。
- **ツール** では設定や操作履歴の確認、MODの削除ができます。
- **注意。**「天候を固定」がオンのとき、フォトモードで天候をデフォルトに戻すとFH6がクラッシュすることがあります。

![Gen4 マップのプレビュー。東京の四季](../images/set/gen4-seasons.jpg)

![ポーズメニューは左側のリスト。](../images/set/pause-menu.jpg)

<sub>VHO 5.2</sub>

[すべての変更点（英語）↗](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/tag/v5.4.1-beta)

</details>

<details>
<summary><b>削除と困ったとき</b></summary>

- **削除：** ツール → 導入済みの Mod を削除。
- **WindowsがEXEに警告を出す：** vibecheck, LLC のデジタル署名がありますが、新しいビルドのうちは警告が出ることがあります。
- **管理者権限を求められる：** Windowsがゲームフォルダーへの書き込みを止めています。
- **メーターやレーダーが出ない：** FH6でスピードメーターとドリフトレーダーをオンにしてください。
- **メニューの動きがおかしい：** ゲームのタブで元のメニューを選び、**適用** を押してください。
- **一般車がいない：** ゲームのタブにある「一般車なし」のスイッチです。

</details>

<details>
<summary><b>ほかのページ（英語）</b></summary>

- [HUD Maker](../hud-maker.md)
- [メニュー](../menus-and-boot.md)
- [自分の画面、アイコン、動画](../custom.md)
- [変更履歴](../CHANGELOG.md)
- [README](../README.md)

</details>

---


<p align="center"><sub><a href="ROADMAP.ja.md">今後の予定</a> &nbsp;·&nbsp; <a href="mailto:will@vibecheckcarclub.net">不具合を報告</a> &nbsp;·&nbsp; <a href="https://www.vibecheckcarclub.net">vibecheckcarclub.net</a><br>非公式のファンプロジェクトです。Playground Games、Xbox Game Studios、Microsoftとは関係ありません。</sub></p>
