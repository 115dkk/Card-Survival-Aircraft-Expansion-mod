# Card Survival: Tropical Island - Aircraft Expansion Mod

Card Survival: Tropical Island 게임의 관광객 캐릭터용 비행기 거처 확장 모드입니다.

## 기능

추락한 비행기의 개선 탭에 공사 네 가지가 차례로 나옵니다. 앞 공사를 끝내야 다음 공사가 나옵니다.

| 공사 | 단계 | 단계당 시간 | 단계마다 필요한 것 | 결과 |
|------|------|-------------|--------------------|------|
| 비행기 내벽 해체 | 1 | 1시간 30분 | 날카로운 도끼 | 고철 조각 2~3개 |
| 절벽 굴착 | 4 | 1시간 30분 | 삽 | 용량 +10kg, 마른 흙 12~16개 |
| 비행기 확장 | 3 | 1시간 | 긴 막대기 3개와 노끈 2개(두 번), 점토 6개와 섬유 2개 | 용량 +20kg |
| 확장된 방 벽면 마감 | 1 | 1시간 | 생석회 4개, 민물 0.8그릇 | 편안감(백색 벽의 60%) |

비행기의 용량은 40kg에서 70kg으로 늘어납니다.

백색 벽과 가죽 장식 바닥, 바다 트로피도 비행기에 설치할 수 있습니다. 원작의 비행기 개선 목록에 있던 '진흙 오두막 확장'은 효과가 진흙 오두막에만 적용되어 재료만 버리게 되므로 목록에서 뺐습니다.

### 비행기에서 정착 엔딩 보기

오두막으로 이사하지 않아도 비행기에서 정착 엔딩을 볼 수 있습니다. 아래 조건을 모두 채우고 비행기 안에서 행동을 한 번 하면 개선 탭에 '집 표지판'이 나옵니다. 표지판을 완성한 뒤 표지판에서 '새로운 삶을 받아들이다'를 고르면 엔딩이 나옵니다.

- 섬에서 120일 생존
- 결의 최대치(4000)
- 비행기 안의 편안감이 최고 단계인 '최대'(1751 이상)

원작 비행기에서도 표지판은 만들 수 있지만, 편안감을 올릴 공사가 문(150)뿐이라 1751을 넘기기 어렵습니다. 이 모드를 쓰면 문, 백색 벽, 벽면 마감, 가죽 장식 바닥, 바다 트로피로 875를 얻고, 나머지는 가구로 채우면 됩니다.

## 요구 사항

- Card Survival: Tropical Island (Steam)
- BepInEx 5.x

2.0부터 ModCore 없이 동작합니다.

## 프로젝트 구조

```text
AircraftExpansion/
├── reference/                    # 디컴파일된 참조 소스 (읽기 전용)
│   ├── Assembly-CSharp/          # 게임 본체
│   └── ModCore/                  # 모딩 API
├── src/
│   ├── AircraftExpansion/        # 메인 플러그인
│   │   ├── Plugin.cs             # 진입점
│   │   ├── AircraftUpgrades.cs   # 공사 카드 정의
│   │   ├── ModLanguage.cs        # 번역 불러오기
│   │   ├── Images/               # 카드 그림
│   │   └── lang/                 # 번역 (ko, en)
│   └── CardDumper/               # 디버깅용 덤프 도구
├── CLAUDE.md                     # 개발 참조 문서
└── README.md
```

## DLL 참조 목록

빌드에 필요한 DLL 파일들입니다. 게임 설치 경로에서 참조합니다.

### BepInEx (BepInEx/core/)

| DLL | 용도 |
|-----|------|
| BepInEx.dll | BepInEx 플러그인 프레임워크 |
| 0Harmony.dll | Harmony 패칭 라이브러리 |

### Unity/Game (Card Survival - Tropical Island_Data/Managed/)

| DLL | 용도 |
|-----|------|
| UnityEngine.dll | Unity 엔진 기본 |
| UnityEngine.CoreModule.dll | Unity 코어 모듈 |
| Assembly-CSharp.dll | 게임 본체 코드 |

## reference/ 폴더 채우기 (ILSpy)

게임 코드를 분석하려면 DLL을 디컴파일하여 reference/ 폴더에 저장합니다.

### 1. ILSpy 설치

- [ILSpy GitHub Releases](https://github.com/icsharpcode/ILSpy/releases)에서 다운로드
- 또는 Visual Studio 확장으로 설치

### 2. Assembly-CSharp 디컴파일

```bash
# ILSpy 명령줄 도구 사용
ilspycmd "C:\Program Files (x86)\Steam\steamapps\common\Card Survival Tropical Island\Card Survival - Tropical Island_Data\Managed\Assembly-CSharp.dll" -p -o reference/Assembly-CSharp
```

또는 GUI에서:
1. ILSpy 실행
2. File → Open → `Assembly-CSharp.dll` 선택
3. 트리에서 Assembly-CSharp 우클릭 → Save Code
4. `reference/Assembly-CSharp/` 폴더에 저장

### 3. ModCore 디컴파일

```bash
ilspycmd "C:\Program Files (x86)\Steam\steamapps\common\Card Survival Tropical Island\BepInEx\plugins\Pikachu-模组核心-ModCore\ModCore.dll" -p -o reference/ModCore
```

### 4. 프로젝트 파일 생성 (선택)

디컴파일된 폴더에서 빌드하지 않을 것이므로, 간단한 .csproj만 만들어 IDE 지원을 받습니다:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net48</TargetFramework>
    <OutputType>Library</OutputType>
  </PropertyGroup>
</Project>
```

## 빌드

### 1. 게임 경로 확인

`src/AircraftExpansion/AircraftExpansion.csproj`의 `<GamePath>` 값이 게임 설치 경로와 일치하는지 확인합니다:

```xml
<GamePath>C:\Program Files (x86)\Steam\steamapps\common\Card Survival Tropical Island</GamePath>
```

### 2. 빌드 실행

```bash
cd src/AircraftExpansion
dotnet build -c Release
```

`-p:Deploy=true`를 붙이면 빌드한 파일을 게임의 `BepInEx/plugins/AircraftExpansion/`에 바로 설치합니다.

## 테스트

### 1. 로그 확인

`BepInEx/LogOutput.log`에 다음 줄이 있으면 정상입니다.

```text
[Info   :Aircraft Expansion] Plane improvements: Imp_Door, Imp_HomeSign, Imp_AircraftStripWall, Imp_AircraftExcavation, Imp_AircraftExpansion, Imp_AircraftWallFinish, Imp_WhiteWashedWalls, Imp_StitchedHideFloor, Imp_SeaTrophy
```

### 2. 게임 내 확인

비행기 안에서 행동을 한 번 하면 개선 탭에 '비행기 내벽 해체'가 나옵니다.

### 4. 카드 덤프

CardDumper 플러그인이 설치되어 있으면 게임 로드 후 `BepInEx/dumps/card_dump.txt`에 카드 정보가 저장됩니다. 이는 UUID가 게임 속에 저장되어 있지 않으므로, 자동화된 방법으로 UUID를 수집하는 툴을 만든 것입니다.

## 라이선스

MIT License - 자세한 내용은 [LICENSE.md](LICENSE.md)를 참조하세요.

## 참고 자료

- [BepInEx Documentation](https://docs.bepinex.dev/)
- [Harmony Wiki](https://harmony.pardeike.net/)
