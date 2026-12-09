# 기사 조준·피격·안도 그림 프롬프트 (총 레이어 방식)

총을 머리에 댄 모습은 **그림 두 장을 Unity에서 겹쳐** 만듭니다.

- 몸 그림(`anim_knight_aim` 등): 기사가 오른 주먹을 투구 옆머리 높이에 들고 있는 모습. 손은 비어 있음.
- 손 그림(`prop_gun_hand`): 총을 쥔 건틀릿 손만 따로.
- Unity가 손 그림을 주먹 위에 덮고, 각도·떨림·튕겨 나감·내려감을 코드로 움직입니다. 위치 값은 `Scripts/UI/KnightRig.cs`.

같은 대화창에서 `char_knight_idle.png` 를 참고 이미지로 붙인 뒤 차례로 붙여 넣으세요.
16프레임 시트는 2번째 시트를 만들 때 1번째 시트를 같이 첨부합니다. 8프레임만 쓸 거면 시트 1만 만들고 파일 이름 끝의 `_1` 을 빼세요.

| 파일 | 크기 |
| --- | --- |
| `prop_gun_hand.png` | 1024x1024, 투명 |
| `anim_knight_aim_1.png`, `_2.png` | 1536x1024, 투명, 4x2 |
| `anim_knight_hit_1.png`, `_2.png` | 1536x1024, 투명, 4x2 |
| `anim_knight_success_1.png`, `_2.png` | 1536x1024, 투명, 4x2 |

모두 `Assets/CircusOfDeath/Resources/Art/` 에 넣습니다.

---

## 1. 조준 긴장

### 1-1. 총을 쥔 손 `prop_gun_hand`

```
Style: dark whimsical carnival game art, 2D hand-painted illustration with thick ink outlines, muted crimson, mustard yellow and teal, slightly grotesque but playful, clean readable shapes for a mobile game.
Game sprite part, one isolated prop: a right-hand plate gauntlet in dented bronze armor exactly like the knight in the attached reference, cut off cleanly at the wrist, gripping an antique six-shot revolver with a worn wooden grip. Side view, the revolver barrel points to the LEFT, the gauntlet is on the right side of the image, index finger resting on the trigger. No arm, no body, no other objects, no text. Centered, filling about 80% of the image width. Transparent background, PNG, 1024x1024.
```

### 1-2. 몸 — 시트 1 `anim_knight_aim_1`

```
Style: dark whimsical carnival game art, 2D hand-painted illustration with thick ink outlines, muted crimson, mustard yellow and teal, dramatic stage spotlight, slightly grotesque but playful, no blood, clean readable shapes for a mobile game.
Character (match the attached reference exactly): a knight in dented bronze plate armor, closed visor helmet with a large red feather plume, red-and-yellow striped harlequin tabard with gold tassels, tattered red cape with a green patch, seated on a small wooden stool, body and helmet facing right in three-quarter view in every frame.
Sprite sheet: 4 columns by 2 rows = 8 frames on a 1536x1024 landscape canvas, equal portrait cells, the character centered in each cell at exactly the same size and position, the stool on the same baseline, nothing crossing cell borders, no grid lines, no numbers, no text. Frames read left to right, top row first. Smooth in-between motion. Transparent background, PNG.
Animation: nervous suspense loop, frames 1-8 of 16. In every frame his right arm is raised with the elbow lifted out to the side, and his empty right gauntlet is a closed fist held right beside the right side of his helmet at temple height; the fist stays in exactly the same spot in every frame. His left hand grips his left knee. Frame 1: frozen and stiff. Frames 2-3: his body trembles slightly, the helmet tilts a few degrees away from the fist. Frame 4: shoulders hunch up. Frames 5-6: cartoon sweat drops pop off the helmet. Frame 7: the left hand squeezes the knee harder. Frame 8: a shiver runs through his body, plume quivering.
```

### 1-3. 몸 — 시트 2 `anim_knight_aim_2` (시트 1 첨부)

```
Style: dark whimsical carnival game art, 2D hand-painted illustration with thick ink outlines, muted crimson, mustard yellow and teal, dramatic stage spotlight, slightly grotesque but playful, no blood, clean readable shapes for a mobile game.
Same character, same sprite sheet layout as the attached first sheet: 4 columns by 2 rows = 8 frames on 1536x1024, same size, position and baseline, no grid lines, no text, transparent background, PNG.
Animation: nervous suspense loop, frames 9-16 of 16, continuing from the attached first sheet. His empty right fist stays raised beside the right side of his helmet at temple height in exactly the same spot in every frame, left hand on his knee. Frames 9-10: he gulps, the helmet bobs. Frames 11-12: the plume droops, his knees knock together. Frames 13-14: more sweat drops, he peeks sideways through the visor slit. Frames 15-16: he settles back into exactly the pose of frame 1 of the first sheet so the loop is seamless.
```

---

## 2. 피격

### 2-1. 시트 1 `anim_knight_hit_1`

```
Style: dark whimsical carnival game art, 2D hand-painted illustration with thick ink outlines, muted crimson, mustard yellow and teal, dramatic stage spotlight, slightly grotesque but playful, no blood, no gore, clean readable shapes for a mobile game.
Character (match the attached reference exactly): a knight in dented bronze plate armor, closed visor helmet with a large red feather plume, red-and-yellow striped harlequin tabard with gold tassels, tattered red cape with a green patch, seated on a small wooden stool, body facing right in three-quarter view.
Sprite sheet: 4 columns by 2 rows = 8 frames on a 1536x1024 landscape canvas, equal portrait cells, the character centered in each cell at the same size, the stool on the same baseline, nothing crossing cell borders, no grid lines, no numbers, no text. Frames read left to right, top row first. Smooth in-between motion. Transparent background, PNG.
Animation: slapstick knockback, frames 1-8 of 16, comic, no injury, no blood. Frame 1: right arm raised, empty right fist beside the right side of his helmet at temple height, left hand on his knee. Frame 2: a bright burst of confetti and white stage smoke pops right at the side of his helmet next to his fist, like a party popper. Frames 3-4: the burst grows, his helmet snaps to the left, his right hand flies open. Frames 5-6: he is knocked backward on the stool, legs kicking up, arms flung wide. Frame 7: the stool tips back on two legs. Frame 8: he is at the farthest tilt, plume bent.
```

### 2-2. 시트 2 `anim_knight_hit_2` (시트 1 첨부)

```
Style: dark whimsical carnival game art, 2D hand-painted illustration with thick ink outlines, muted crimson, mustard yellow and teal, dramatic stage spotlight, slightly grotesque but playful, no blood, no gore, clean readable shapes for a mobile game.
Same character, same sprite sheet layout as the attached first sheet: 4 columns by 2 rows = 8 frames on 1536x1024, same size and baseline, no grid lines, no text, transparent background, PNG.
Animation: slapstick knockback, frames 9-16 of 16, continuing from the attached first sheet, no injury, no blood. Frames 9-11: the stool wobbles back down onto four legs. Frames 12-13: he sits slumped and dazed, helmet tilted, smoke drifting away. Frames 14-16: cartoon dizzy stars circle his helmet while confetti settles on his shoulders.
```

---

## 3. 안도

### 3-1. 시트 1 `anim_knight_success_1`

```
Style: dark whimsical carnival game art, 2D hand-painted illustration with thick ink outlines, muted crimson, mustard yellow and teal, dramatic stage spotlight, slightly grotesque but playful, clean readable shapes for a mobile game.
Character (match the attached reference exactly): a knight in dented bronze plate armor, closed visor helmet with a large red feather plume, red-and-yellow striped harlequin tabard with gold tassels, tattered red cape with a green patch, seated on a small wooden stool, body facing right in three-quarter view.
Sprite sheet: 4 columns by 2 rows = 8 frames on a 1536x1024 landscape canvas, equal portrait cells, the character centered in each cell at the same size, the stool on the same baseline, nothing crossing cell borders, no grid lines, no numbers, no text. Frames read left to right, top row first. Smooth in-between motion. Transparent background, PNG.
Animation: relief, frames 1-8 of 16. Frame 1: right arm raised, empty right fist beside the right side of his helmet at temple height, body stiff, left hand gripping his knee. Frame 2: a tiny white puff near his fist, nothing else happens. Frame 3: he freezes in disbelief. Frame 4: his shoulders drop. Frames 5-6: he slowly lowers his right fist away from his helmet. Frame 7: his right hand comes down to rest on his right knee. Frame 8: he lets out a huge sigh, a big puff of breath bursts from the visor.
```

### 3-2. 시트 2 `anim_knight_success_2` (시트 1 첨부)

```
Style: dark whimsical carnival game art, 2D hand-painted illustration with thick ink outlines, muted crimson, mustard yellow and teal, dramatic stage spotlight, slightly grotesque but playful, clean readable shapes for a mobile game.
Same character, same sprite sheet layout as the attached first sheet: 4 columns by 2 rows = 8 frames on 1536x1024, same size and baseline, no grid lines, no text, transparent background, PNG.
Animation: relief, frames 9-16 of 16, continuing from the attached first sheet. Frames 9-10: he slumps back on the stool, arms loose, the breath puff fading. Frames 11-13: he wipes the front of his visor with the back of his left gauntlet. Frames 14-16: he sits up a little, relaxed, ending close to a calm idle pose.
```
