<h2 align="center">ViBECHECK HORiZON OVERHAUL</h2>

<p align="center"><b>PC版 Forza Horizon 6 に新しいHUD、手描きのマップ、すっきりしたポーズメニューを追加します。</b><br>車の外観やロード画面も選べます。インジェクションやDLLは使いません。プレイ中はVHOを終了できます。</p>

<p align="center"><sub>アプリは7言語、このページは9言語に対応：<br><a href="../README.md">English</a> · <a href="README.es.md">Español</a> · <a href="README.pt-BR.md">Português</a> · <a href="README.fr.md">Français</a> · <a href="README.de.md">Deutsch</a> · <a href="README.it.md">Italiano</a> · <b>日本語</b> · <a href="README.ko.md">한국어</a> · <a href="README.zh-CN.md">简体中文</a></sub></p>

<p align="center">
  <a href="https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4-beta/VHO-5.4.zip"><img src="https://img.shields.io/badge/DOWNLOAD-VHO%205.4%20BETA-A970FF?style=for-the-badge&logo=windows&logoColor=white" alt="VHO 5.4 Beta をダウンロード"></a><br>
  <sub>Windows 10/11 &nbsp;·&nbsp; Xbox app / PC Game Pass</sub><br>
  <sub>vibecheck, LLC によるデジタル署名付き。確認方法：EXE を右クリック → プロパティ → デジタル署名。</sub>
</p>

<p align="center"><a href="https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/"><img src="../images/set/hud.jpg" width="100%" alt="走行HUD、ゲーム内スクリーンショット"></a><br><sub>ゲーム内スクリーンショット（VHO 5.2）。ほかの人の名前は変えています。 <a href="https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/">HUDを見てみる ↗</a></sub></p>

<a id="quick-start"></a>

1. FH6を終了します。旧HDマップを単体で導入している場合は、先に付属の復元ツールで削除してください。
2. **VHO-5.4.zip** を一度だけ展開します。`VHO.exe` と `Custom/World.zip` はそのまま一緒に保存し、内側のZIPは展開しないでください。
   **Gen4 HDマップは任意です。** [HD-Map.zip](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4-beta/HD-Map.zip) を `VHO.exe` と同じフォルダーに一度だけ展開します。`Custom/HD Map.zip` は圧縮したままにします。
3. `VHO.exe` を開き、設定を確認して **適用** を押してからゲームを起動します。

**更新するとき：** 新しいZIPをダウンロードして、同じ3つの手順を行ってください。古いVHOフォルダーは消さないでください。バックアップが入っています。

<sub>FH6で、ユーザーインターフェイスの大きさを66%にし、セーフゾーンのスライダーを2つとも左端まで動かしてください。</sub>

**注意：** MODの使用でアカウントやPCがBANされることがあります。私もテスト中にBANされました。自己責任で使ってください。

**元に戻すには？** **ツール → 導入済みの Mod を削除** で元のファイルに戻ります。

---

<details>
<summary><b>VHO 5.4 Beta の新機能</b></summary>

- **HUD** で地形表示付きのレイアウトを選び、**HD マップ** にチェックを入れると、別途ダウンロードした四季のマップを自動で認識します。車両カードだけに光を加えるテスト機能は初期設定でオフです。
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

[すべての変更点（英語）↗](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/tag/v5.4-beta)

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
