# Claude Code + Unity MCP 프롬프트: 기사 총 레이어 맞추기

아래 블록을 로컬 Claude Code에 그대로 붙여 넣으세요.

```
CircusOfDeath Unity 프로젝트에서 기사 "총을 쥔 손" 레이어 위치를 맞춰 줘. Unity MCP로 에디터를 직접 조작해.
중간에 나에게 확인을 묻지 말고 끝까지 진행한 뒤, 마지막에 한국어로 결과만 보고해.

배경
- 기사 몸 그림(anim_knight_aim / hit / success 시트)은 오른 주먹을 투구 오른쪽 옆머리 높이에 들고 있다. 손은 비어 있다.
- 총을 쥔 손 그림 prop_gun_hand.png 를 코드가 그 주먹 위에 덮는다. 위치 값은 Assets/CircusOfDeath/Scripts/UI/KnightRig.cs 에만 있다.
  HandX, HandY: 기사 그림 영역(0~1, 왼쪽 위 기준)에서 손 중심 위치
  Width: 손+총 그림의 가로 크기(기사 영역 가로 대비)
  Angle: 회전(도, +는 반시계)
  Pivot: 손+총 그림 안에서 손(회전 중심) 위치(0~1, 왼쪽 아래 기준)
  FlipX: 그림의 총구가 오른쪽을 보면 true
- 방아쇠를 누르는 동안 손이 떨리고, 맞으면 총이 튕겨 나가고, 빈 약실이면 손이 내려가며 사라지는 건 이미 코드에 있다.

순서
1. git pull --rebase origin main.
2. Assets/CircusOfDeath/Resources/Art/ 에 prop_gun_hand.png, anim_knight_aim(_1,_2), anim_knight_hit(_1,_2), anim_knight_success(_1,_2) 가 있는지 확인해. 없는 파일은 보고에 적고, 있는 것만으로 계속해. 그림 파일은 수정하지 마.
3. 에셋을 새로고침하고 콘솔에 컴파일 오류가 있으면 고쳐.
4. 메뉴 CircusOfDeath/Open Main Scene → 플레이 모드 진입 → CircusOfDeath/Debug/Screen: Table (Ready) → CircusOfDeath/Debug/Capture Knight Poses.
   콘솔에 "스크린샷 저장 완료"가 뜨면 Screenshots/pose_aim.png, pose_hit.png, pose_success.png 를 열어 봐.
5. pose_aim.png 기준으로 아래가 모두 맞을 때까지 KnightRig.cs 값만 고친다.
   - 총을 쥔 건틀릿이 몸 그림의 주먹을 덮어서 주먹이 두 개로 보이지 않는다.
   - 총구 끝이 투구 오른쪽 옆머리(관자놀이 높이)에 닿아 있다. 허공에 떠 있거나 얼굴 앞·투구 안쪽으로 파고들지 않는다.
   - 총 크기가 기사 몸과 어울린다 (투구 폭보다 조금 큰 정도).
   - 손목 방향이 팔꿈치 쪽(아래/왼쪽)으로 자연스럽게 이어진다.
   고칠 때마다 플레이 모드를 끄고 → 저장 → 다시 4번을 반복해. 최대 6번.
6. pose_hit.png, pose_success.png 에서 총이 손 위치에서 출발하는지 확인해. 이상하면 KnightRig.cs 로 맞춰.
7. 실제 흐름도 한 번 확인: Debug/Screen: Table (Ready) 에서 방아쇠 버튼을 MCP로 길게 눌러 결과가 나오는지 (가능하면) 확인.
8. 게임 로직·다른 UI 코드는 컴파일 오류 수정 외에는 건드리지 마. Screenshots/ 폴더는 커밋하지 마.
9. git add -A → 커밋 메시지 "Tune knight gun rig" → git pull --rebase origin main → git push origin main.

보고 (한국어)
- 최종 KnightRig 값
- 없던 그림 파일
- 남은 문제 (예: 몸 그림의 주먹 위치가 프레임마다 많이 움직여서 겹침이 어긋남 등)
```
