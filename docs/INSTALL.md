# 설치 상세

게임 폴더는 Steam 라이브러리 → BongoCat → 관리 → 로컬 파일 보기에서 확인합니다. 경로는 PC마다 다를 수 있습니다.

배포 ZIP을 푼 폴더에서 PowerShell로 실행하는 예:

```powershell
.\Install.ps1 -GameDir 'D:\SteamLibrary\steamapps\common\BongoCat' -CorlibDir 'D:\Dependencies\BongocatManaged'
```

실행 정책이 막는 경우 정책을 영구 변경할 필요 없이 이번 프로세스에만 적용할 수 있습니다. 조직 관리 PC에서는 조직 정책을 따르세요.

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Install.ps1 -GameDir 'D:\SteamLibrary\steamapps\common\BongoCat' -CorlibDir 'D:\Dependencies\BongocatManaged'
```

공식 BepInEx ZIP을 직접 준비한 경우 다운로드를 생략할 수 있습니다.

```powershell
.\Install.ps1 -GameDir 'D:\SteamLibrary\steamapps\common\BongoCat' -CorlibDir 'D:\Dependencies\BongocatManaged' -BepInExZip 'D:\Downloads\BepInEx_win_x64_5.4.23.6.zip'
```

`-CheckOnly`를 추가하면 사전 조건만 검사하고 다운로드·설치는 하지 않습니다. 이 모드도 Release DLL과 corlib 파일이 필요합니다.

Program Files 아래 파일 쓰기 권한이 없으면 권한 오류가 날 수 있습니다. 가능한 한 기본 사용자 권한으로 사용하고, 필요한 파일 작업만 해당 PC의 정상 관리 절차로 수행하세요.

설치기는 게임의 원본 파일을 변경하지 않으며 자체 설치 파일 명세를 저장합니다. 설치 중 실패하면 복사한 파일을 되돌립니다. 진단용 임시 파일과 빈 디렉터리는 남을 수 있습니다. 게임 업데이트나 기존 모드와의 병합은 자동 처리하지 않습니다.
