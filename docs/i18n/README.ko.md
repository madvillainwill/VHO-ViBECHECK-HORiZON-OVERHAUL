<h2 align="center">ViBECHECK HORiZON OVERHAUL</h2>

<p align="center"><b>PC용 Forza Horizon 6에 새 HUD, 손으로 그린 지도, 깔끔한 일시 정지 메뉴를 추가합니다.</b><br>차량 외관과 로딩 화면도 고를 수 있습니다. 인젝션이나 DLL을 사용하지 않으며 플레이 중에는 VHO를 꺼도 됩니다.</p>

<p align="center"><sub>앱은 7개 언어(한국어는 아직 없음), 이 페이지는 9개 언어:<br><a href="../README.md">English</a> · <a href="README.es.md">Español</a> · <a href="README.pt-BR.md">Português</a> · <a href="README.fr.md">Français</a> · <a href="README.de.md">Deutsch</a> · <a href="README.it.md">Italiano</a> · <a href="README.ja.md">日本語</a> · <b>한국어</b> · <a href="README.zh-CN.md">简体中文</a></sub></p>

**Light**와 **Full** 중 하나를 선택하세요. 두 버전 모두 표지판 관련 파일 145개를 포함합니다.

| 다운로드 · VHO 5.4.1 Beta | 크기 | 내용 |
| --- | ---: | --- |
| [**Light**](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4.1-beta/VHO-5.4.1-Light.zip) | 85 MB | 기본 Gen2 지도가 포함된 설치 프로그램입니다. |
| [**Full**](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4.1-beta/VHO-5.4.1-Full.zip) | 557 MB | Gen4 지도 포함. 파일을 찾을 필요 없이 **HUD → HD map**을 체크하세요. |
| [**Gen4 · HD-Map.zip**](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4.1-beta/HD-Map.zip) | 471 MB | Light용 Gen4 지도만 제공합니다. ZIP은 압축을 풀지 마세요. |

<p align="center">
  <sub>Windows 10/11 &nbsp;·&nbsp; Xbox app / PC Game Pass</sub><br>
  <sub>vibecheck, LLC의 디지털 서명이 있습니다. 확인 방법: EXE 우클릭 → 속성 → 디지털 서명.</sub>
</p>

<p align="center"><a href="https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/"><img src="../images/set/hud.jpg" width="100%" alt="주행 HUD, 게임 스크린샷"></a><br><sub>게임 내 스크린샷, VHO 5.2. 다른 이름은 바꿨습니다. <a href="https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/">HUD 살펴보기 ↗</a></sub></p>

<a id="quick-start"></a>

1. FH6를 종료하세요. 구버전 HD 지도를 따로 설치했다면 함께 제공된 복원 도구로 먼저 제거하세요.
2. **Light** 또는 **Full** ZIP의 압축을 한 번만 푸세요. `VHO.exe`와 `Custom/World.zip`은 함께 보관하고 내부 ZIP은 그대로 두세요.
3. `VHO.exe`를 여세요. Gen4를 사용하려면 **HUD → VHO (suggested)**를 고르세요. **Full**은 **HD map**을 체크하고, **Light**는 **HD map → Browse…**에서 `HD-Map.zip`을 선택하세요. **APPLY**를 누르고 FH6를 시작하세요.

**업데이트하려면:** 새 ZIP을 받아 같은 3단계를 하세요. 이전 VHO 폴더는 지우지 마세요. 백업이 들어 있습니다.

<sub>FH6에서 사용자 인터페이스 크기를 66%로 맞추고, 안전 영역 슬라이더 두 개를 왼쪽 끝까지 옮기세요.</sub>

**주의:** 모드를 쓰면 계정이나 PC가 차단될 수 있습니다. 저도 테스트 중에 차단된 적이 있으니 직접 판단하고 사용하세요.

**지우고 싶다면?** **TOOLS → Remove installed mods**를 누르면 원래 파일로 돌아갑니다.

---

<details>
<summary><b>VHO 5.4.1 Beta의 새로운 점</b></summary>

- **HUD → Browse…**에서 ZIP을 바로 선택할 수 있습니다. 기존 `Custom/HD Map.zip`도 그대로 사용할 수 있습니다.
  Windows `tar`가 RAR을 지원하면 검증된 ZIP이나 검증된 지도 타일 340개가 모두 들어 있는 단일 RAR 파일도 사용할 수 있습니다. 암호화된 파일과 분할 압축 파일은 지원하지 않습니다.
- 차량 카드에만 적용되는 야간 조명 테스트는 기본적으로 꺼져 있습니다.
- **CUSTOM → Enhanced cars**에서 체크박스 하나로 차량 26종의 스모크 테일램프, 6종의 어두운 실내, 1995년형 Corvette ZR-1의 흰색 LCD를 한꺼번에 설정합니다.
  같은 체크박스로 타이어 광택(Wet Look), 휠 모션 블러 제거, 백파이어(50–200)도 함께 적용합니다.
  5.2에서 일부만 선택했다면 체크 상태를 바꾸기 전까지 기존 선택이 유지됩니다.
  썸네일을 선택하면 확대됩니다. **Custom dashboards**에서 포함된 계기판 목록을 볼 수 있습니다.
- **MEDIA**에서 두 가지 크기의 시작 이미지, Bulma 로딩 아이콘, 로딩 사진 최대 3장과 직접 준비한 메뉴 및 로딩 동영상을 설정하세요.
- **GAME → Overhauled signage**에서 파일 145개를 한 번에 설치하거나 제거할 수 있습니다. HD 지도는 별도로 설정합니다. 배경 텍스처는 실험 단계라 FH6에서 원래 이미지가 표시될 수도 있습니다.
- **TOOLS**에서 설정과 작업 기록을 확인하고 모드를 제거할 수 있습니다.
- **주의.** **Weather fix**를 켠 상태에서 사진 모드의 날씨를 기본값으로 되돌리면 FH6가 종료될 수 있습니다.

![Gen4 지도 미리보기 · 도쿄의 사계절](../images/set/gen4-seasons.jpg)

![일시정지 메뉴는 왼쪽 목록입니다.](../images/set/pause-menu.jpg)

<sub>VHO 5.2</sub>

[모든 변경 사항(영어) ↗](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/tag/v5.4.1-beta)

</details>

<details>
<summary><b>지우기, 문제 해결</b></summary>

- **지우기:** TOOLS → Remove installed mods.
- **Windows가 EXE를 경고함:** vibecheck, LLC의 디지털 서명이 있지만, 새 빌드일 때는 경고가 나올 수 있습니다.
- **관리자 권한을 요청함:** Windows가 게임 폴더에 쓰지 못하게 막고 있습니다.
- **계기판이나 레이더가 없음:** FH6에서 속도계와 드리프트 레이더를 켜세요.
- **메뉴가 이상함:** GAME 탭에서 **Stock menus**를 고르고 **APPLY**를 누르세요.
- **교통 차량이 없음:** GAME 탭의 No Traffic 스위치입니다.

</details>

<details>
<summary><b>다른 페이지(영어)</b></summary>

- [HUD Maker](../hud-maker.md)
- [메뉴](../menus-and-boot.md)
- [내 화면, 아이콘, 영상](../custom.md)
- [변경 기록](../CHANGELOG.md)
- [README](../README.md)

</details>

---


<p align="center"><sub><a href="ROADMAP.ko.md">계획</a> &nbsp;·&nbsp; <a href="mailto:will@vibecheckcarclub.net">버그 신고</a> &nbsp;·&nbsp; <a href="https://www.vibecheckcarclub.net">vibecheckcarclub.net</a><br>비공식 팬 프로젝트입니다. Playground Games, Xbox Game Studios, Microsoft와 관계가 없습니다.</sub></p>
