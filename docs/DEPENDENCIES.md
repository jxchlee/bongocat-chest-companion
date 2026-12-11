# 기본 라이브러리를 별도로 준비하는 이유

이 게임의 관리 코드 배포에는 사용하지 않는 .NET/Unity API가 제거돼 있습니다. 기본 BepInEx ZIP만 복사하면 시작 충돌이나 로그 콜백 오류가 발생할 수 있습니다. BepInEx 5.4.23.6과 호환 Windows 기본 라이브러리 조합이 필요합니다.

- BepInEx 공식 릴리스: https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.6
- 해당 BongoCat 호환성 논의: https://github.com/BepInEx/BepInEx/issues/1144
- 논의에 공유된 후보: https://github.com/user-attachments/files/23295785/BongocatManaged.zip

마지막 링크는 커뮤니티 첨부 파일입니다. 공식 Unity 배포본 또는 사용 허가를 보증하지 않습니다. 사용할 권한과 출처를 확인한 경우에만 직접 준비하세요. 이 프로젝트는 첨부 파일을 포함하거나 자동 다운로드하지 않습니다. 직접 확보한 동일 파일도 corlibs-manifest.json과 해시가 일치하면 설치할 수 있습니다.

검증에 사용한 첨부 ZIP SHA-256:
`90c337eae84389e387fe3c6d9bbb42be9afc99ae85650561e6d1e1316b619e82`

ZIP을 풀고 mscorlib.dll, System.dll, System.Core.dll 등이 들어 있는 폴더를 Install.ps1에 지정합니다. 설치기는 정확한 파일 목록과 해시를 모두 확인합니다. 추가 UnityEngine DLL이나 게임 DLL은 복사하지 않습니다.

더 넓은 공개 배포를 위해서는 정확한 Unity Windows Mono 버전에서 직접 확보한 라이브러리의 재배포 조건을 확인하거나, 게임 개발자가 지원하는 모딩 경로를 확보해야 합니다. 현재 패키지를 외부 의존성까지 포함한 완전 독립 설치본으로 소개하면 안 됩니다.
