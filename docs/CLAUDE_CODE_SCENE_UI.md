# 로컬 Claude Code용 프롬프트 — Main 씬 만들기 + 텍스트 정리 (Unity MCP)

아래 블록 전체를 Unity MCP가 연결된 로컬 Claude Code에 붙여 넣으세요.
(Unity 에디터에서 이 프로젝트를 열어 둔 상태여야 합니다.)

```
너는 Unity 6.6 프로젝트 "죽음의 서커스(CircusOfDeath)"를 Unity MCP로 직접 조작해서 다듬는다.
중간에 나에게 확인을 묻지 말고, 아래 순서를 끝까지 한 번에 진행한 뒤 마지막에 결과만 보고해라.
판단이 애매하면 가장 합리적인 쪽을 골라 진행하고, 무엇을 골랐는지 최종 보고에 적어라.

## 프로젝트 구조 (먼저 읽을 것)
- README.md, docs/ART_PROMPTS.md
- UI는 씬에 배치된 오브젝트가 아니라, 플레이할 때 C# 코드가 uGUI를 생성한다.
  - Assets/CircusOfDeath/Scripts/UI/UIKit.cs              : 색(Palette), 글꼴, 생성 도우미
  - Assets/CircusOfDeath/Scripts/UI/GameController.cs     : HUD, 타이틀, 결과 화면
  - Assets/CircusOfDeath/Scripts/UI/GameController.Map.cs : 지도
  - Assets/CircusOfDeath/Scripts/UI/GameController.Table.cs : 테이블·보스 대결, 기사 애니메이션
  - Assets/CircusOfDeath/Scripts/UI/GameController.Screens.cs : 보상·상점·분장실·가방
  - 좌표는 1920x1080 무대 기준, 왼쪽 위가 (0,0), y는 아래로 증가 (UIKit.Place / LabelAt / ButtonAt)
- 그래서 텍스트 위치·크기·색을 고칠 때는 **플레이 중 Hierarchy를 고치지 말고 C# 코드의 숫자를 고친다**
  (플레이 중 수정은 멈추면 사라지고, 화면을 다시 그리면 덮어써진다).
- 게임 규칙(Scripts/Core)과 Resources/Art 이미지는 건드리지 않는다.

## 1단계: 준비
1. git pull 로 최신 상태를 받는다.
2. Unity MCP로 콘솔 오류를 읽는다. 컴파일 오류가 있으면 먼저 고친다.
3. .gitignore 에 Screenshots/ 가 있는지 확인한다(없으면 추가).

## 2단계: Main 씬 만들기
1. 메뉴 "CircusOfDeath/Create Main Scene" 을 MCP의 메뉴 실행 도구로 실행한다.
   (메뉴 실행 도구가 없으면 같은 일을 직접 한다: Assets/CircusOfDeath/Scenes/Main.unity 새 빈 씬,
    Main Camera(Solid Color 검정, Orthographic, 태그 MainCamera) + 빈 GameObject "CircusOfDeath"에 GameController 컴포넌트,
    씬 저장, Build Settings의 씬 목록에 이 씬 하나만 등록)
2. Main 씬이 열려 있고 저장되었는지 확인한다.
3. Game 뷰 해상도를 1920x1080(16:9)으로 맞출 수 있으면 맞춘다.

## 3단계: 전체 화면 캡처 → 텍스트 점검
1. 플레이 모드에 들어간다.
2. 메뉴 "CircusOfDeath/Debug/Capture All Screens" 를 실행하고 약 20초 기다린다.
   프로젝트 폴더의 Screenshots/ 에 01_title.png ~ 13_lose.png, pose_*.png 가 생긴다.
   (특정 화면만 보고 싶으면 "CircusOfDeath/Debug/Screen: ..." 메뉴를 쓴다)
3. 플레이 모드를 멈춘다.
4. Screenshots/ 의 PNG를 모두 열어 보고, 아래 문제를 화면별로 목록으로 만든다.
   - 글자가 틀 밖으로 넘치거나 잘림, 두 줄이 겹침
   - 그림 장식(ui_hud 위쪽 천막 장식, ui_ticket 위 천막·아래 절취선, ui_panel 모서리 전구, ui_rule_card 사슬)과 글자가 겹침
   - 배경·틀과 글자색의 대비가 약해서 읽기 어려움 (밝은 종이 위 밝은 글자 등)
   - 1080p 기준 20px보다 작아 읽기 힘든 본문 (가방의 설명 16px 등)
   - 한글이 네모(□)로 깨짐
   - 버튼 그림(ui_button) 위 글자가 가운데에서 벗어남
   - 지도 노드, 마법 버튼, 보상·상점 카드, 목표 달성 창, 가방 창을 특히 꼼꼼히 본다
5. 목록의 문제를 C# 코드에서 고친다.
   - 위치·크기: 해당 LabelAt / ButtonAt / PanelAt 의 x, y, w, h, fontSize
   - 색: UIKit.cs 의 Palette 에 필요한 색을 추가해서 쓴다 (예: 밝은 틀 위 어두운 글자)
   - 틀 장식을 피해야 하면 틀 크기 대비 비율로 안쪽 여백을 둔다 (Screens.cs의 ItemCard 방식 참고)
   - 한글이 깨지면: Resources/Fonts/MainFont.ttf 가 없는 경우이므로 최종 보고에 "한글 폰트 필요"라고 적는다
6. 다시 플레이 → Capture All Screens → 확인. 문제가 남아 있으면 반복한다(최대 3회).

## 4단계: 기사 애니메이션 확인
- Screenshots/pose_idle, pose_load, pose_aim, pose_hit, pose_success 를 본다.
- anim_knight_* 시트가 아직 없으면 정지 이미지(char_knight_*)가 나오는 것이 정상이다.
- 시트가 있으면 프레임이 잘려 보이거나 크기가 튀는지 확인하고, 문제가 있으면 원인(격자 비율 등)을 보고에 적는다.

## 5단계: 마무리
1. 콘솔에 오류·경고가 새로 생기지 않았는지 확인한다.
2. 바뀐 파일을 커밋한다. 메시지: "UI 텍스트 정리 + Main 씬 추가"
   (Screenshots/ 는 커밋하지 않는다)
3. main 브랜치에 push 한다.
4. 최종 보고 (한국어, 짧게):
   - 만든 씬과 등록 상태
   - 화면별로 고친 텍스트 문제와 고친 방법 (파일:줄)
   - 남은 문제와 이유
   - 마지막 캡처 중 대표 화면 3장의 파일 경로
```

## 참고: Unity MCP가 없을 때

같은 일을 에디터 메뉴로 직접 할 수 있습니다.

1. 메뉴 **CircusOfDeath → Create Main Scene**
2. Play → 메뉴 **CircusOfDeath → Debug → Capture All Screens** → 프로젝트 폴더 `Screenshots/` 확인
3. 스크린샷을 Claude에게 보여 주며 고칠 곳을 요청
