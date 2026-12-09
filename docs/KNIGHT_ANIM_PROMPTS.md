# 기사 긴장·충격·안도 애니메이션 프롬프트 (GPT용, 무기 없음)

GPT가 만들 수 있는 범위로 정리한 버전입니다. 그림에는 무기가 없고, 방아쇠를 당기는 긴장감은 Unity 연출이 맡습니다.
(심장 박동 비네트, 기사 떨림, "탕!" 섬광·화면 흔들림·색종이, "딸깍!")

- 같은 대화창에서 `char_knight_idle.png` 를 먼저 첨부합니다.
- 시트 2는 같은 동작의 시트 1을 함께 첨부합니다.
- 8프레임만 쓸 거면 시트 1만 만들고 파일 이름 끝의 `_1` 을 빼세요 (예: `anim_knight_aim.png`).
- 모두 1536x1024, 투명, 4열x2행. `Assets/CircusOfDeath/Resources/Art/` 에 넣습니다.
- 세 동작 모두 1프레임이 "무릎을 움켜쥔 긴장 자세"로 같아서, 긴장 → 충격/안도로 끊김 없이 넘어갑니다.

| 동작 | 파일 | 재생 |
| --- | --- | --- |
| 긴장 | `anim_knight_aim_1`, `anim_knight_aim_2` | 1.2초 반복 (방아쇠를 누르는 동안) |
| 충격 | `anim_knight_hit_1`, `anim_knight_hit_2` | 0.9초 1회 (맞았을 때) |
| 안도 | `anim_knight_success_1`, `anim_knight_success_2` | 1.0초 1회 (빈 약실·회피·불발) |

---

## 1. 긴장

### 시트 1 `anim_knight_aim_1`

```
Style: dark whimsical carnival game art, 2D hand-painted illustration with thick ink outlines, muted crimson, mustard yellow and teal, dramatic stage spotlight, slightly grotesque but playful, no weapons, no blood, clean readable shapes for a mobile game.
Character (match the attached reference exactly): a knight in dented bronze plate armor, closed visor helmet with a large red feather plume, red-and-yellow striped harlequin tabard with gold tassels, tattered red cape with a green patch, seated on a small wooden stool, body and helmet facing right in three-quarter view in every frame. His hands are empty.
Sprite sheet: 4 columns by 2 rows = 8 frames on a 1536x1024 landscape canvas, equal portrait cells, the character centered in each cell at exactly the same size and position, the stool on the same baseline, nothing crossing cell borders, no grid lines, no numbers, no text. Frames read left to right, top row first. Smooth in-between motion, small changes from frame to frame. Transparent background, PNG.
Animation: nervous suspense loop, frames 1-8 of 16, comic stage fright. Frame 1 starts from the tense pose: hunched forward on the stool, both gauntlets gripping his knees, shoulders raised. Frame 1: frozen and stiff. Frames 2-3: his whole body trembles slightly. Frame 4: his shoulders hunch even higher, helmet sinking between them. Frames 5-6: cartoon sweat drops pop off the helmet. Frame 7: his fingers squeeze his knees harder. Frame 8: a shiver runs through his body, plume quivering.
```

### 시트 2 `anim_knight_aim_2` (시트 1 첨부)

```
Style: dark whimsical carnival game art, 2D hand-painted illustration with thick ink outlines, muted crimson, mustard yellow and teal, dramatic stage spotlight, slightly grotesque but playful, no weapons, no blood, clean readable shapes for a mobile game.
Same character, same sprite sheet layout as the attached first sheet: 4 columns by 2 rows = 8 frames on 1536x1024, same size, position and baseline, no grid lines, no text, transparent background, PNG.
Animation: nervous suspense loop, frames 9-16 of 16, continuing from the attached first sheet. Both gauntlets stay gripping his knees. Frames 9-10: he gulps, the helmet bobs. Frames 11-12: the plume droops, his knees knock together. Frames 13-14: more sweat drops, he peeks sideways through the visor slit. Frames 15-16: he settles back into exactly the pose of frame 1 of the first sheet so the loop is seamless.
```

---

## 2. 충격 (색종이에 놀람)

### 시트 1 `anim_knight_hit_1`

```
Style: dark whimsical carnival game art, 2D hand-painted illustration with thick ink outlines, muted crimson, mustard yellow and teal, dramatic stage spotlight, slightly grotesque but playful, no weapons, no blood, clean readable shapes for a mobile game.
Character (match the attached reference exactly): a knight in dented bronze plate armor, closed visor helmet with a large red feather plume, red-and-yellow striped harlequin tabard with gold tassels, tattered red cape with a green patch, seated on a small wooden stool, body and helmet facing right in three-quarter view in every frame. His hands are empty.
Sprite sheet: 4 columns by 2 rows = 8 frames on a 1536x1024 landscape canvas, equal portrait cells, the character centered in each cell at exactly the same size and position, the stool on the same baseline, nothing crossing cell borders, no grid lines, no numbers, no text. Frames read left to right, top row first. Smooth in-between motion, small changes from frame to frame. Transparent background, PNG.
Animation: slapstick surprise, frames 1-8 of 16, comic, no injury. Frame 1 starts from the tense pose: hunched forward on the stool, both gauntlets gripping his knees, shoulders raised. Frame 2: a bright burst of confetti and white stage smoke pops right beside his helmet like a giant party popper. Frames 3-4: the burst grows, his helmet jerks back in surprise, hands fly off his knees. Frames 5-6: he flails backward on the stool, legs kicking up, arms flung wide. Frame 7: the stool tips back on two legs. Frame 8: he is at the farthest tilt, arms windmilling, plume bent.
```

### 시트 2 `anim_knight_hit_2` (시트 1 첨부)

```
Style: dark whimsical carnival game art, 2D hand-painted illustration with thick ink outlines, muted crimson, mustard yellow and teal, dramatic stage spotlight, slightly grotesque but playful, no weapons, no blood, clean readable shapes for a mobile game.
Same character, same sprite sheet layout as the attached first sheet: 4 columns by 2 rows = 8 frames on 1536x1024, same size, position and baseline, no grid lines, no text, transparent background, PNG.
Animation: slapstick surprise, frames 9-16 of 16, continuing from the attached first sheet, no injury. Frames 9-11: the stool wobbles back down onto four legs. Frames 12-13: he sits slumped and dazed, helmet tilted, smoke drifting away. Frames 14-16: cartoon dizzy stars circle his helmet while confetti settles on his shoulders.
```

---

## 3. 안도

### 시트 1 `anim_knight_success_1`

```
Style: dark whimsical carnival game art, 2D hand-painted illustration with thick ink outlines, muted crimson, mustard yellow and teal, dramatic stage spotlight, slightly grotesque but playful, no weapons, no blood, clean readable shapes for a mobile game.
Character (match the attached reference exactly): a knight in dented bronze plate armor, closed visor helmet with a large red feather plume, red-and-yellow striped harlequin tabard with gold tassels, tattered red cape with a green patch, seated on a small wooden stool, body and helmet facing right in three-quarter view in every frame. His hands are empty.
Sprite sheet: 4 columns by 2 rows = 8 frames on a 1536x1024 landscape canvas, equal portrait cells, the character centered in each cell at exactly the same size and position, the stool on the same baseline, nothing crossing cell borders, no grid lines, no numbers, no text. Frames read left to right, top row first. Smooth in-between motion, small changes from frame to frame. Transparent background, PNG.
Animation: relief, frames 1-8 of 16. Frame 1 starts from the tense pose: hunched forward on the stool, both gauntlets gripping his knees, shoulders raised. Frame 2: a tiny sparkle of surprise above his helmet. Frame 3: he freezes, peeking up. Frame 4: his shoulders drop. Frames 5-6: his grip loosens and his right gauntlet moves up to press flat against his chest. Frame 7: hand on his chest, he leans back a little. Frame 8: he lets out a huge sigh, a big puff of breath bursts from the visor.
```

### 시트 2 `anim_knight_success_2` (시트 1 첨부)

```
Style: dark whimsical carnival game art, 2D hand-painted illustration with thick ink outlines, muted crimson, mustard yellow and teal, dramatic stage spotlight, slightly grotesque but playful, no weapons, no blood, clean readable shapes for a mobile game.
Same character, same sprite sheet layout as the attached first sheet: 4 columns by 2 rows = 8 frames on 1536x1024, same size, position and baseline, no grid lines, no text, transparent background, PNG.
Animation: relief, frames 9-16 of 16, continuing from the attached first sheet. Frames 9-10: he slumps back on the stool, arms loose, the breath puff fading. Frames 11-13: he wipes the front of his visor with the back of his left gauntlet. Frames 14-16: he sits up a little, relaxed, ending close to a calm idle pose.
```

---

## 나중에: 총을 쥔 손 레이어 (직접 그리기·외주용 사양)

코드에는 몸 그림 위에 `prop_gun_hand.png` 를 겹치는 레이어가 이미 있습니다 (`Scripts/UI/KnightRig.cs`). 파일이 없으면 숨겨집니다.
이 레이어를 쓰려면 위 무기 없는 긴장 그림이 아니라, 아래 사양의 그림이 필요합니다. 직접 그리거나 외주로 맡기세요.

- `anim_knight_aim` 몸 그림: 오른팔을 들어 팔꿈치를 옆으로, 오른 주먹을 투구 오른쪽 옆머리 높이에 고정. 왼손은 무릎. 위의 긴장 동작(떨림·땀·침 삼킴)은 그대로.
- `anim_knight_hit`, `anim_knight_success` 1프레임: 위와 같은 자세에서 시작.
- `prop_gun_hand.png`: 기사와 같은 건틀릿 오른손이 리볼버를 쥔 모습, 손목에서 자름, 옆모습, 총구가 왼쪽, 1024x1024 투명.
- 넣은 뒤 `docs/CLAUDE_CODE_GUN_RIG.md` 프롬프트로 위치를 맞춥니다.
