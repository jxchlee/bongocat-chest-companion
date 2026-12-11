# BongoCat Chest Companion

[English](README.md) | **한국어**

BongoCat의 **왼쪽 일반 아이템·오른쪽 감정표현 상자**를 자동 수령하는 비공식 Windows 플러그인입니다.

게임이 정한 대기 시간이 끝나고 카운트가 충분할 때 기존 구매 함수를 호출합니다. 버튼 하나당 1,000을 사용하며, 둘 다 준비되면 순서대로 처리합니다. 마우스 위치나 화면 해상도 설정은 필요 없습니다. 카운트와 대기 시간을 변경하지 않습니다.

## 다운로드와 설치

[Releases](https://github.com/jxchlee/bongocat-chest-companion/releases)에서 **BongoAutoClaim-1.1.2.zip**을 받으세요. `Code → Download ZIP`은 개발용 소스이며 실행 DLL이 없습니다.

이 배포본은 **플러그인만 포함**합니다. 게임, BepInEx, Unity 기본 라이브러리는 포함하지 않습니다. 설치 전에 [필수 구성요소](docs/DEPENDENCIES.md)를 읽고 호환되는 Windows corlib 폴더를 준비해야 합니다. 현재 완전한 단일 클릭 설치는 아닙니다.

1. BongoCat을 정상 종료합니다.
2. 배포 ZIP을 새 폴더에 풉니다.
3. `Install.cmd`를 실행하고 게임 폴더와 호환 corlib 폴더를 입력합니다. BepInEx는 공식 배포본을 내려받아 고정 SHA-256을 확인합니다.
4. Steam에서 BongoCat을 실행합니다. 양쪽 자동 수령은 기본으로 켜집니다.

Windows 정책이 PowerShell 실행을 막으면 [설치 상세](docs/INSTALL.md)를 참고하세요. 기존 모드 로더가 설치돼 있으면 자동 설치를 중단합니다. 설치 스크립트는 기존 모드 파일을 덮어쓰지 않습니다.

설치 후에는 BongoCat과 함께 로드되므로 별도 자동 클릭 프로그램을 실행할 필요가 없습니다. PC 자동 시작으로 BongoCat을 켜도 같은 방식으로 로드됩니다. 게임 재설치로 추가 파일이 없어지면 플러그인도 다시 설치해야 합니다.

## 지원 범위

| 항목 | 검증한 값 |
| --- | --- |
| OS | Windows x64 |
| BongoCat | Steam BuildID 27287284 |
| Unity | 6000.2.8f1 Mono |
| BepInEx | 5.4.23.6 Windows x64 |
| 플러그인 | 1.1.2 |
| Assembly-CSharp.dll SHA-256 | `9050f3d5be155ac99996b1f4509a090bfbb019555416bf074b409addd2cc4bbd` |

다른 버전에서는 자동 수령을 중단합니다. 게임 업데이트 후에는 코드 검토와 재빌드가 필요합니다. 모든 PC와 향후 버전에서의 동작을 보장하지 않습니다. 공개 시점의 게임 버전이 위와 같다는 의미도 아닙니다.

## 사용 중 켜기 / 끄기

PowerShell에서 배포 폴더로 이동한 뒤 실행합니다.

```powershell
.\Set-AutoClaim.ps1 -State Off -GameDir 'D:\SteamLibrary\steamapps\common\BongoCat'
.\Set-AutoClaim.ps1 -State On -GameDir 'D:\SteamLibrary\steamapps\common\BongoCat'
```

또는 게임 폴더의 `BepInEx/config/local.bongocat.autoclaim.cfg`를 편집하세요.

```ini
[General]
Enabled = true
ClaimEmoteChest = true
```

`Enabled`는 전체 자동화, `ClaimEmoteChest`는 오른쪽 상자 포함 여부입니다. 5초 이내 반영되며 이미 시작된 구매는 완료될 수 있습니다.

## 확인 / 문제 해결

게임 폴더의 `BepInEx/LogOutput.log`에서 확인합니다.

- `Loaded. Normal chest enabled=True; emote=True`: 양쪽 켜짐.
- `Game reported purchase success`, `spentDelta=1000`: 게임이 구매 성공과 1,000 차감을 보고.
- `secondsLeft`: 게임의 남은 대기 시간. 0이어도 Steam 토큰이나 카운트 조건을 기다릴 수 있습니다.
- `Unsupported game build`: 게임 버전 불일치. 버전 검사를 삭제해서 사용하지 마세요.
- 시작 충돌 / 검은 창: 게임을 종료하고 `doorstop_config.ini`의 `[General] enabled = false`로 로더를 끄면 기본 게임 실행으로 되돌릴 수 있습니다.

지원 요청에 전체 로그를 공개하지 마세요. 사용자 이름·경로·Steam 관련 정보가 들어갈 수 있습니다. 필요한 오류 부분에서 개인 정보를 지우고 공유하세요.

## 삭제

BongoCat을 종료한 뒤 다음을 실행합니다.

```powershell
.\Uninstall.ps1 -GameDir 'D:\SteamLibrary\steamapps\common\BongoCat'
```

설치 명세와 해시가 일치하는 추가 파일만 제거합니다. 수정된 설정과 로그, 빈 폴더는 남습니다.

## 소스 빌드와 검증

Windows, .NET 10 SDK, 지원 버전의 본인 게임 설치, 별도 BepInEx가 필요합니다.

```powershell
.\scripts\Build-Release.ps1 -GameDir 'D:\SteamLibrary\steamapps\common\BongoCat' -BepInExDir 'D:\Dependencies\BepInEx'
```

`release/BongoAutoClaim-1.1.2.zip`이 생성됩니다. 게임 DLL과 외부 라이브러리는 빌드 출력과 ZIP에 복사하지 않습니다. 구매 조건과 두 버튼 순차 처리에 관한 22개 모의 검사가 포함돼 있습니다. 이는 Unity와 Steam의 실제 실행 검사를 대신하지 않습니다.

로컬 검증 기록: 이전 검토 빌드에서 양쪽 실제 수령을 확인했고, 현재 지원 빌드에서는 네 구매 관련 타입이 동일한 것을 검토한 뒤 실제 Emote 수령·1,000 차감을 확인했습니다. 현재 빌드의 Cosmetic은 당시 정상 대기 중이었으므로 별도 새 수령 증거를 주장하지 않습니다. 공개용 설치기는 복사본 폴더로 설치·제거 검사를 했으며 다른 PC에서는 미검증입니다.

## 프로젝트 이름

표시 이름은 **BongoCat Chest Companion**입니다. 기존 설치와 호환되도록 DLL 이름(`BongoAutoClaim.dll`)과 설정 ID(`local.bongocat.autoclaim`)는 유지합니다.

## 라이선스

이 플러그인과 원본 스크립트는 MIT입니다. 외부 구성요소와 게임의 권리는 별개입니다. [외부 구성요소 고지](THIRD-PARTY-NOTICES.md)를 읽어주세요.
