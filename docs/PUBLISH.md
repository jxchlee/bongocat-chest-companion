# GitHub에 올릴 내용

이 폴더의 소스·문서·스크립트만 새 저장소에 올립니다. 상위 rea-test 또는 bongocat 분석 폴더 전체를 올리지 마세요.

저장소: https://github.com/jxchlee/bongocat-chest-companion

1. GitHub에서 새 저장소를 만들고 이 폴더의 소스 파일을 올립니다. `.gitignore`도 포함합니다.
2. `.dependencies`, `src/bin`, `src/obj`, `tests/bin`, `tests/obj`, `release`는 소스에 올리지 않습니다.
3. GitHub Releases에서 태그 `v1.1.2`를 만들고 `release/BongoAutoClaim-1.1.2.zip`을 첨부합니다.
4. 배포 설명에 지원 BuildID 27287284와 별도 Windows corlib 준비 필요를 명시합니다.

Git으로 올리는 경우 새 저장소 경로와 계정에 맞춰 실행합니다.

```powershell
git init -b main
git add .
git commit -m "Release Bongo Auto Claim 1.1.2"
git remote add origin https://github.com/jxchlee/bongocat-chest-companion.git
git push -u origin main
```

이 명령은 유지보수용 참고입니다. 이미 원격 저장소가 설정되어 있으면 remote add를 다시 실행할 필요가 없습니다.

공개 설명 예:

> Windows Steam BongoCat의 양쪽 1,000-count 상자를 게임의 기존 구매 경로로 자동 수령하는 비공식 플러그인입니다. 지원 버전이 고정돼 있으며 BepInEx와 별도 호환 Windows 기본 라이브러리가 필요합니다. 게임 파일이나 라이브러리를 재배포하지 않습니다.
