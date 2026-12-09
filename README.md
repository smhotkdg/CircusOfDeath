# 죽음의 서커스 (Circus of Death) — 프로토타입 v0.1

러시안룰렛 + 로그라이크. 빚에 팔려 온 기사가 떠돌이 서커스의 천막을 돌며 목숨을 건 공연을 한다.
원작 [Roulette Knight (Ludum Dare 41)](https://fourquarters.itch.io/roulette-knight-ludum-dare-41)의 규칙을 바탕으로
분기형 지도, 관객 열기, 앙코르, 보스 대결을 더한 리메이크입니다.

이 프로토타입은 **1막(10층) 하나를 처음부터 보스까지** 플레이할 수 있습니다.

## 여는 법

1. Unity Hub → **Add → Add project from disk** → 이 폴더 선택
2. **Unity 6 (6000.0 LTS 이상)** 으로 엽니다. 설치된 다른 6.x 버전으로 열어도 됩니다.
   - Unity 2022.3을 쓰려면 `Packages/manifest.json` 의 `"com.unity.ugui": "2.0.0"` 을 `"1.0.0"` 으로 바꾸세요.
3. 아무 씬(기본 SampleScene이나 새 빈 씬)을 열고 **Play**.
   씬에 아무것도 놓을 필요가 없습니다. `GameBootstrap` 이 자동으로 게임을 띄웁니다.
4. Game 뷰 해상도는 16:9(1920x1080 등)를 추천합니다. 다른 비율이면 위아래·좌우에 검은 띠가 생깁니다.

> 씬을 직접 꾸미고 싶으면 빈 GameObject에 `GameController` 를 붙이면 됩니다(그때는 자동 시작이 꺼짐).

## 플레이 방법

| 단계 | 조작 |
| --- | --- |
| 지도 | 노란 테두리 칸 중 하나를 눌러 정보를 보고 **입장** |
| 장전 | 실린더의 약실을 눌러 총알을 넣고 빼기. 최소 장전 수 이상이어야 닫힘 |
| 닫고 돌리기 | 실린더가 돌며 첫 약실이 정해짐. 닫히면 속이 안 보임 |
| 방아쇠 | 버튼을 **끝까지 길게** 누르면 발사. 위쪽 약실이 다음에 발사됨 |
| 다시 열기 | 장전 상태를 바꾸거나 총알을 다 썼을 때 |
| 목표 달성 | 빈 격발 3번(위험한 묘기는 4번) → **박수칠 때 퇴장** 또는 **앙코르(x1.5)** |
| 마법 | 치유(MP 15, HP +100), 통찰(MP 15, 다음 약실에 총알이 있는지 보기) |
| 보스 | 슬픈 광대가 몰래 장전하고 한 총을 번갈아 쏜다. 내 차례에 MP 10으로 한 번 다시 돌리기 가능 |

보상 공식은 원작 그대로입니다: 빈 격발 골드 = (0.5 + 관객열기/2) x 10 x 3 x 남은 총알 수.
**많이 장전할수록, 연속으로 버틸수록** 크게 법니다.

## 아트 넣기

이미지는 하나도 없어도 동작합니다(색 상자 + 파일 이름 표시).
[`docs/ART_PROMPTS.md`](docs/ART_PROMPTS.md) 의 프롬프트로 GPT에서 이미지를 만든 뒤,
`Assets/CircusOfDeath/Resources/Art/<파일이름>.png` 로 넣으면 다음 Play부터 자동으로 바뀝니다.

한글 폰트를 바꾸려면 `Assets/CircusOfDeath/Resources/Fonts/MainFont.ttf` 를 넣으세요.

## 기사 애니메이션

기사는 상황에 따라 5가지 동작을 합니다. 기본 대기, 약실에 총알을 넣을 때마다 장전, 방아쇠를 누르는 동안 총을 머리에 대고 긴장, 맞았을 때, 빈 격발·회피·불발 후 안도의 한숨입니다.
`Resources/Art/anim_knight_idle|load|aim|hit|success.png` 스프라이트 시트를 넣으면 자동으로 잘라 재생합니다.
16프레임은 `_1.png`(1~8), `_2.png`(9~16) 두 장으로 나눠 넣으면 이어 붙입니다 (최대 `_16`까지).
가로 3:2(1536x1024)면 4x2=8프레임, 정사각형이면 2x2, 세로 이미지는 낱장 1프레임으로 봅니다.
프레임 수가 달라도 동작 시간은 같고 속도만 자동 조절됩니다. 시트가 없으면 정지 이미지가 대신 나옵니다.
프롬프트는 `docs/ART_PROMPTS.md` 의 7-1장에 있습니다.

## 에디터 메뉴 (CircusOfDeath)

| 메뉴 | 하는 일 |
| --- | --- |
| Create Main Scene | `Assets/CircusOfDeath/Scenes/Main.unity` 생성 + 빌드 설정 등록 |
| Open Main Scene | Main 씬 열기 |
| Reload Art Cache | 플레이 중 이미지를 바꿨을 때 다시 읽기 |
| Debug / Capture All Screens | (플레이 중) 모든 화면과 기사 동작을 `Screenshots/` 에 저장 |
| Debug / Screen: … | (플레이 중) 특정 화면으로 바로 이동 |
| Debug / Knight: … | (플레이 중) 기사 동작 바로 재생 |

로컬 Claude Code + Unity MCP로 씬을 만들고 텍스트를 정리하는 프롬프트는 `docs/CLAUDE_CODE_SCENE_UI.md` 에 있습니다.

## 폴더 구조

```
Assets/CircusOfDeath/
  Scripts/Core/      게임 규칙 (Unity 의존 없음, 순수 C#)
    Balance.cs         모든 수치 (튜닝은 여기서)
    Revolver.cs        실린더
    TableSession.cs    공연 한 판: 장전·격발·판정·보상·앙코르, 규칙 카드
    DuelSession.cs     보스 대결 (슬픈 광대)
    MapGenerator.cs    1막 지도 생성 (10층 x 5열)
    Items.cs           아이템 32종, 스탯 계산
    Player.cs          기사: HP/MP/골드/레벨/장비/가방
    RunState.cs        한 판 전체: 지도 이동, 보상, 상점, 분장실
  Scripts/UI/        uGUI 화면 (전부 코드로 생성)
    GameBootstrap.cs   Play 시 자동 시작
    UIKit.cs           UI 생성 도우미, 아트 로더, 길게 누르기 버튼
    GameController*.cs 화면별 코드 (지도 / 테이블·보스 / 보상·상점·분장실·가방 / 디버그)
    SpriteAnim.cs      스프라이트 시트 애니메이션 (자동 자르기)
  Scripts/Editor/    에디터 메뉴 (씬 생성, 디버그 이동, 전체 캡처)
  Resources/Art/     GPT로 만든 이미지를 넣는 곳
  Resources/Fonts/   MainFont.ttf (선택)
docs/ART_PROMPTS.md  필요한 이미지 목록과 프롬프트
Tests~/              Unity 밖에서 돌리는 검사 도구 (Unity는 ~ 폴더를 무시함)
  CoreSim/           게임 규칙 자동 플레이 시뮬레이션
  UnityCompileCheck/ Unity API 스텁으로 UI 코드 컴파일 확인
```

## 규칙 검사 (선택, .NET 8 SDK 필요)

```
cd Tests~/CoreSim
dotnet run -c Release -- 5000
```

봇이 1막을 5,000판 플레이하며 지도 규칙, 장전·격발, 보상 공식(원작 플레이에서 확인한 +90골드), 장비 계산을 검사하고
층별 사망률을 출력합니다. 현재 수치에서 무작위 봇의 1막 클리어율은 약 28%입니다.

## 원작과 다른 점 (프로토타입 기준)

- 지도: 6x4 격자 → 10층 분기형 지도(공연, 위험한 묘기, 상인 마차, 분장실, 보물, 대결 공연)
- 피해 기본값 200 → 120 (스킬 트리가 아직 없어서). `Balance.BaseDamage` 에서 조정
- 칸 가치 감소 대신 '목표 빈 격발 수 + 앙코르'
- 원작 버그성 아이템(pumpkin, crown of laurel, cathedral bell, piggy bank)은 설명문대로 수정
- 불발 때도 약실이 다음으로 넘어감 (원작은 그대로 남음)
- 아직 없음: 스킬 트리, 이벤트 노드, 특수 탄환, 2·3막, 메타 진행 (v0.2 예정)
