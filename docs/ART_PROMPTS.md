# 죽음의 서커스 — 아트·UI 리소스 프롬프트 (GPT 이미지용)

프로토타입은 이미지가 없어도 색 상자로 돌아갑니다. 아래 이미지를 만들어
**`Assets/CircusOfDeath/Resources/Art/` 에 표의 파일 이름 그대로 PNG로 넣으면** 다음 실행부터 자동으로 바뀝니다.
(코드 수정 불필요. Import 설정이 Sprite든 Default든 상관없음.)

아직 없는 그림은 게임 화면에 `파일이름.png` 글자가 적힌 색 상자로 보이므로, 화면을 보면서 하나씩 채우면 됩니다.

---

## 0. 작업 규칙

| 항목 | 규칙 |
| --- | --- |
| 형식 | PNG, 파일 이름은 표 그대로(소문자·밑줄) |
| 배경 이미지 | 가로 이미지(1536x1024)로 뽑고 **16:9(1920x1080)로 잘라서** 저장. UI가 올라갈 위 15%·아래 25%는 어둡고 단순하게 |
| 캐릭터·아이콘·소품 | **투명 배경**. 프롬프트 끝에 `transparent background, PNG` 이미 포함 |
| UI 틀(버튼·패널) | **글자 없이** 틀만. 글자는 게임이 그 위에 씀 |
| 크기 | 표의 '권장 크기'로 줄여서 저장(더 커도 동작함). 아이콘은 정사각형 |
| 일관성 | 키 아트(1번 `bg_title`)를 먼저 뽑고, 이후 프롬프트에 그 이미지를 참고로 첨부 + "같은 스타일로" |

### 공통 스타일 문구 (모든 프롬프트 맨 앞에 붙이기)

```
Style: dark whimsical carnival game art, 2D hand-painted illustration with thick ink outlines, muted crimson, mustard yellow and teal on a near-black background, dramatic stage spotlight, slightly grotesque but playful, no blood, no gore, clean readable shapes for a mobile game.
```

아래 프롬프트의 `[Style]` 자리에 위 문구를 넣으세요.
주인공 기사 설정: **움푹 팬 판금 갑옷, 빨간 깃털 장식, 얼굴은 투구에 가려짐**(모든 기사 이미지에 같은 문구 사용).

---

## 1. 배경 (16:9, 투명 아님)

| 파일 | 화면 | 권장 크기 |
| --- | --- | --- |
| `bg_title` | 타이틀 | 1920x1080 |
| `bg_map` | 지도 | 1920x1080 |
| `bg_table` | 공연(테이블) | 1920x1080 |
| `bg_duel` | 대결 공연(보스) | 1920x1080 |
| `bg_reward` | 보상 고르기 | 1920x1080 |
| `bg_shop` | 상인 마차 | 1920x1080 |
| `bg_rest` | 분장실 | 1920x1080 |
| `bg_end_win` | 승리 | 1920x1080 |
| `bg_end_death` | 패배 | 1920x1080 |

**bg_title**
```
[Style]. Title screen background, 16:9. A ragged striped circus big top at night seen from outside, its entrance glowing warm, a single spotlight beam into the sky, a muddy path of scattered tickets leading to the entrance, a few lanterns on poles. Leave the center-top area empty and dark for a title logo. No characters, no text.
```

**bg_map**
```
[Style]. Background for a map screen, 16:9. Top-down view of a traveling circus camp at night drawn as an old parchment and ink map, faint dotted paths, small tents and wagons around the edges only, the center area plain parchment for map nodes. Very low contrast so icons drawn on top stay readable. No text.
```

**bg_table**
```
[Style]. Game background, 16:9, no characters. The center ring of a circus tent seen from the audience at eye level, striped tent walls, hanging lanterns, sawdust floor, shadowy empty stands in the back, one spotlight pointing at the middle of the ring. Keep the top 15% and bottom 25% dark and simple for UI. No table, no text.
```

**bg_duel**
```
[Style]. Game background, 16:9, no characters. Inside a giant big top for the grand finale, packed shadowy audience silhouettes in tall stands, several crossing spotlights, confetti hanging in the air, a red velvet curtain behind the ring. Keep the top 15% and bottom 25% dark and simple for UI. No text.
```

**bg_reward**
```
[Style]. Background, 16:9. A velvet-draped backstage corner with an open prop trunk and scattered circus tickets, warm candle light, mostly dark so cards drawn on top stand out. No characters, no text.
```

**bg_shop**
```
[Style]. Background, 16:9. Interior of a cramped fortune-teller merchant wagon, shelves of trinkets and odd hats, hanging charms, a crystal ball on the counter, candle light and incense smoke, the right two-thirds darker and plainer for item cards. No characters, no text.
```

**bg_rest**
```
[Style]. Background, 16:9. A cosy circus dressing room behind the stage, a mirror with light bulbs, a folding screen, a small stove with a kettle, costumes on hooks, warm calm light, the right half plainer for buttons. No characters, no text.
```

**bg_end_win**
```
[Style]. Background, 16:9. Dawn breaking over an empty circus field, the big top behind with its flaps tied open, torn contract papers fluttering away in the wind, hopeful warm light. No characters, no text.
```

**bg_end_death**
```
[Style]. Background, 16:9. A dark empty center ring after the show, the curtain half closed, a single dim spotlight on a fallen red plume and a revolver lying in the sawdust, ghostly audience silhouettes fading in the stands. No blood. No text.
```

---

## 2. 로고

| 파일 | 권장 크기 |
| --- | --- |
| `logo_title` | 1600x600, 투명 |

```
[Style]. Game title logo reading "CIRCUS OF DEATH" in ornate old circus poster lettering, crimson letters with mustard yellow outline, a small revolver cylinder replacing the letter O, marquee light bulbs around the edge. Centered, transparent background, PNG.
```
(글자가 깨지면 몇 번 다시 뽑거나, 로고는 글자 없이 장식만 뽑고 글자는 폰트로 얹어도 됩니다.)

---

## 3. 캐릭터 (투명 배경, 세로)

| 파일 | 용도 | 권장 크기 |
| --- | --- | --- |
| `char_knight_idle` | 기사 기본 | 840x1000 |
| `char_knight_nervous` | 방아쇠를 누르는 동안 | 840x1000 |
| `char_knight_relief` | 빈 격발·회피·불발 직후 | 840x1000 |
| `char_knight_hit` | 맞았을 때 | 840x1000 |
| `char_knight_rest` | 분장실 | 920x1200 |
| `char_audience` | 공연 테이블 오른쪽(관객석) | 840x920 |
| `char_merchant` | 상인 마차 | 760x1120 |
| `boss_clown` | 1막 보스 | 840x1000 |
| `boss_clown_hit` | 보스가 맞았을 때 | 840x1000 |

기사 4장은 **같은 대화창에서 연달아** 뽑고, 첫 장을 참고 이미지로 붙이세요.

**char_knight_idle**
```
[Style]. Full body character, a knight in dented plate armor with a red plume, face hidden by the helmet, seated on a wooden stool facing right, hands on knees, calm and tired posture. Three-quarter view, centered, transparent background, PNG.
```

**char_knight_nervous**
```
[Style]. Same knight in dented plate armor with a red plume, seated on a wooden stool facing right, leaning forward, shoulders tense, sweat drops flying off the helmet, one gauntlet gripping the stool. Same scale and framing as the reference. Transparent background, PNG.
```

**char_knight_relief**
```
[Style]. Same knight in dented plate armor with a red plume, seated on a wooden stool facing right, slumping back with a big sigh, a puff of breath from the visor, arms loose. Same scale and framing as the reference. Transparent background, PNG.
```

**char_knight_hit**
```
[Style]. Same knight in dented plate armor with a red plume, knocked back on the stool by a burst of confetti and stage smoke, helmet tilted, cartoon dizzy stars, plume bent. No blood. Same scale and framing as the reference. Transparent background, PNG.
```

**char_knight_rest**
```
[Style]. Same knight in dented plate armor with a red plume, sitting on a dressing room chair with the helmet off resting on his lap, face shadowed and tired, a cup of tea steaming in one gauntlet. Transparent background, PNG.
```

**char_audience**
```
[Style]. A small crowd of ghostly circus audience silhouettes sitting in two rows of wooden stands, glowing pale eyes, some holding popcorn and tiny flags, leaning forward with excitement. Transparent background, PNG.
```

**char_merchant**
```
[Style]. Half-body character behind a wooden counter, an old fortune-teller merchant with many rings, a patterned headscarf and one glass eye, hands spread over a crystal ball, sly smile. Transparent background, PNG.
```

**boss_clown**
```
[Style]. Full body boss character, a tall sad-faced clown in a faded harlequin suit, cracked white makeup with a painted smile, juggling three bone dice, seated on a stool facing left. Menacing but theatrical. Transparent background, PNG.
```

**boss_clown_hit**
```
[Style]. Same sad-faced clown in a faded harlequin suit, knocked back by a burst of confetti and smoke, dice flying out of his hands, makeup smeared, cartoon dizzy stars. No blood. Same framing as the reference. Transparent background, PNG.
```

---

## 4. UI 틀 (글자 없음)

| 파일 | 용도 | 권장 크기 |
| --- | --- | --- |
| `ui_button` | 기본 버튼 | 600x180 |
| `ui_button_danger` | 방아쇠·앙코르 버튼 | 600x180 |
| `ui_panel` | 정보창·모달 바탕 | 800x800 |
| `ui_hud` | 위쪽 HP·골드 상자 | 920x280 |
| `ui_ticket` | 아이템 카드 | 680x960 |
| `ui_rule_card` | 규칙 카드 | 840x220 |
| `ui_slot` | 가방 칸 | 720x200 |
| `ui_table` | 무대 앞 탁자 | 1600x220, 투명 |
| `ui_firing_pin` | 실린더 위 발사 위치 표시 | 64x64, 투명 |

**ui_button**
```
[Style]. A blank horizontal game UI button made of a worn wooden board with brass corner studs and a thin mustard yellow trim, flat front view, empty center for text, no text. Transparent background, PNG.
```

**ui_button_danger**
```
[Style]. A blank horizontal game UI button made of a crimson lacquered board with brass corner studs and small skull engravings at both ends, flat front view, empty center for text, no text. Transparent background, PNG.
```

**ui_panel**
```
[Style]. A blank square game UI panel, dark velvet fabric stretched inside a thin brass frame with small marquee light bulbs at the four corners, flat front view, empty inside, no text. Transparent background, PNG.
```

**ui_hud**
```
[Style]. A blank wide game HUD frame, dark wood plaque with a brass border and two small rivets on each side, flat front view, empty inside, no text. Transparent background, PNG.
```

**ui_ticket**
```
[Style]. A blank vertical circus admission ticket used as a game item card, aged cream paper with a torn perforated edge at the bottom, ornate crimson border, empty middle area, no text, no numbers. Transparent background, PNG.
```

**ui_rule_card**
```
[Style]. A blank wide warning sign used as a game rule card, a small hanging circus placard of black wood with a mustard yellow painted border and two chains at the top, empty center, no text. Transparent background, PNG.
```

**ui_slot**
```
[Style]. A blank wide inventory slot, a shallow dark wooden tray with a thin brass rim, flat front view, empty, no text. Transparent background, PNG.
```

**ui_table**
```
[Style]. The front edge of a round wooden card table covered with worn green felt, seen straight from the front at eye level, long and thin, brass trim along the edge, a few poker chips on the felt. Transparent background, PNG.
```

**ui_firing_pin**
```
[Style]. A small downward-pointing brass arrow marker like a revolver firing pin indicator, simple bold shape. Centered, transparent background, PNG.
```

---

## 5. 지도 아이콘 (정사각형, 투명)

| 파일 | 노드 | 권장 크기 |
| --- | --- | --- |
| `icon_node_show` | 공연 | 256x256 |
| `icon_node_elite` | 위험한 묘기 | 256x256 |
| `icon_node_shop` | 상인 마차 | 256x256 |
| `icon_node_rest` | 분장실 | 256x256 |
| `icon_node_treasure` | 보물 트렁크 | 256x256 |
| `icon_node_boss` | 대결 공연 | 512x256 (가로) |

아이콘 그림이 들어가면 지도 칸의 글자는 자동으로 숨겨집니다. **한 장에 7개를 뽑아 잘라 쓰는 방식**을 추천합니다.

```
[Style]. Game map icon set, 6 icons in a single row on a plain background, same size, bold silhouettes readable at small size, each on a round ticket-stub badge: 1) a small striped tent with a revolver (show), 2) a red-and-black tent with a revolver and a skull (dangerous act), 3) a merchant wagon (shop), 4) a dressing room mirror with light bulbs (rest), 5) an old travel trunk with gold glow (treasure), 6) a wide banner badge with a clown face and a top hat (boss). No text. Transparent background, PNG.
```

---

## 6. 테이블 소품 (투명)

| 파일 | 용도 | 권장 크기 |
| --- | --- | --- |
| `revolver_cylinder` | 실린더 몸통(앞에서 본 모습) | 520x520 |
| `chamber_empty` | 열린 실린더의 빈 약실 | 128x128 |
| `chamber_loaded` | 열린 실린더의 장전된 약실 | 128x128 |
| `chamber_hidden` | 닫힌 실린더의 약실(속이 안 보임) | 128x128 |
| `icon_heat_on` | 관객 열기 켜진 전구 | 128x128 |
| `icon_heat_off` | 관객 열기 꺼진 전구 | 128x128 |
| `icon_spell_heal` | 치유 마법 | 256x256 |
| `icon_spell_insight` | 통찰 마법 | 256x256 |
| `fx_vignette` | 방아쇠를 누를 때 화면 가장자리 어둠 | 1920x1080 |

**revolver_cylinder**
```
[Style]. A revolver cylinder seen straight from the back, engraved dark steel with brass details, a round shape with empty space where six chamber holes would be (the holes are drawn separately), centered, front orthographic view. Transparent background, PNG.
```

**chamber_empty / chamber_loaded / chamber_hidden** (한 장에 3개)
```
[Style]. Three small round icons in a row, same size, front view: 1) an empty dark revolver chamber hole with a steel rim, 2) the same chamber with a shiny brass bullet base inside, 3) the same chamber covered by a smoky grey cap with a small swirl pattern. No text. Transparent background, PNG.
```

**icon_heat_on / icon_heat_off** (한 장에 2개)
```
[Style]. Two round marquee light bulbs side by side, same size: left one glowing warm yellow with light rays, right one off, dark glass. Transparent background, PNG.
```

**icon_spell_heal / icon_spell_insight** (한 장에 2개)
```
[Style]. Two square magic spell icons side by side, same size, bold: 1) a steaming cup of tea with a small green glow (heal), 2) a fortune teller's eye inside a crystal ball with a blue glow (insight). No text. Transparent background, PNG.
```

**fx_vignette**
```
A full-frame 16:9 vignette overlay, pure black fading to fully transparent toward the center, slightly reddish at the edges, soft and smooth, no objects. Transparent center, PNG.
```

---

## 7. 아이템 아이콘 (정사각형 256x256, 투명)

파일 이름은 `item_` + 원작 아이템 번호 두 자리입니다. **4x2 격자로 8개씩 뽑아 잘라 쓰세요.**
모든 아이템 프롬프트 공통 문장: `Game item icon sheet, 4 by 2 grid on a plain background, same size, each icon centered, consistent outline and lighting, no text. Transparent background, PNG.`

| 파일 | 이름 | 그림 묘사(영문) |
| --- | --- | --- |
| `item_01` | 맥주통 투구 | a small beer keg worn as a helmet |
| `item_02` | 양동이 투구 | a dented tin bucket helmet |
| `item_03` | 캠프 냄비 | a blackened camp cooking pot helmet |
| `item_04` | 성당 종 | a bronze church bell worn as a helmet |
| `item_05` | 어항 | a round glass fish bowl helmet with a tiny fish |
| `item_06` | 우샨카 | a fur ushanka hat |
| `item_07` | 사제 모자 | a black priest hat with a small cross |
| `item_08` | 점성술사 모자 | a tall starry astrologer hat |
| `item_09` | 월계관 | a golden laurel wreath |
| `item_10` | 광대 모자 | a jester hat with bells |
| `item_11` | 주교 모자 | a tall bishop mitre |
| `item_12` | 학생 모자 | a square graduation cap |
| `item_14` | 사무라이 투구 | a samurai kabuto helmet |
| `item_15` | 정복자 투구 | a conquistador morion helmet |
| `item_16` | 모노마흐 모자 | a fur-trimmed golden crown cap |
| `item_18` | 호박 | a carved pumpkin worn as a helmet |
| `item_19` | 쥐 발 | a lucky rat paw charm on a string |
| `item_20` | 여섯 잎 클로버 | a six-leaf clover pendant |
| `item_22` | 최악의 손가락 | a skeletal finger charm pointing down |
| `item_23` | 조개 목걸이 | a necklace of sea shells |
| `item_24` | 성서 | a small holy book with a ribbon |
| `item_28` | 돼지 저금통 | a ceramic piggy bank charm |
| `item_31` | 자석 안경 | round glasses with a horseshoe magnet |
| `item_34` | 폰 | a chess pawn charm |
| `item_36` | 아더 스톤 | a stone with a natural hole on a cord |
| `item_37` | 오마모리 | a small Japanese omamori amulet bag |
| `item_38` | 도미노 두 개 | two domino tiles tied together |
| `item_39` | 스카랍 골무 | a scarab-shaped golden thimble |
| `item_40` | 리볼버 | an antique six-shot revolver |
| `item_41` | 큰 리볼버 | a bigger revolver with a 7-round cylinder |
| `item_42` | 긴 리볼버 | a long-barrel revolver |
| `item_43` | 거대 리볼버 | a huge oversized revolver |
| `item_tonic` | 회복 토닉 | a small glass bottle of glowing red tonic with a cork |

**예시: 모자 1~8번 시트**
```
[Style]. Game item icon sheet, 4 by 2 grid on a plain background, same size, each icon centered, consistent outline and lighting, no text: a small beer keg worn as a helmet, a dented tin bucket helmet, a blackened camp cooking pot helmet, a bronze church bell worn as a helmet, a round glass fish bowl helmet with a tiny fish, a fur ushanka hat, a black priest hat with a small cross, a tall starry astrologer hat. Transparent background, PNG.
```
나머지도 표 순서대로 8개씩 묘사를 바꿔 넣으면 됩니다.

---

## 7-1. 기사 애니메이션 (최대 16프레임, 스프라이트 시트)

기사 동작 5가지를 **8프레임 시트(4열 x 2행, 1536x1024)** 로 만듭니다. 더 부드럽게 하려면 시트를 2장(1~8, 9~16프레임) 만듭니다.
코드가 `파일이름.png` 또는 `파일이름_1.png`, `_2.png` 순서로 읽어 이어 붙이고, 프레임 수에 맞춰 재생 속도를 자동 조절합니다
(8프레임이든 16프레임이든 동작 시간은 같음). 시트가 없으면 정지 이미지(`char_knight_*`)가 대신 나옵니다.

| 동작 | 파일 (16프레임) | 8프레임만 할 때 | 재생 시간 | 언제 |
| --- | --- | --- | --- | --- |
| 대기 | `anim_knight_idle_1`, `_2` | `anim_knight_idle` | 1.8초 반복 | 기본 |
| 장전 | `anim_knight_load_1`, `_2` | `anim_knight_load` (8프레임 권장) | 0.45초 1회 | 약실에 총알을 넣을 때마다 |
| 조준·긴장 | `anim_knight_aim_1`, `_2` | `anim_knight_aim` | 1.2초 반복 | 방아쇠 버튼을 누르는 동안 |
| 피격 | `anim_knight_hit_1`, `_2` | `anim_knight_hit` | 0.9초 1회 | 맞았을 때 |
| 안도 | `anim_knight_success_1`, `_2` | `anim_knight_success` | 1.0초 1회 | 빈 격발·회피·불발 |

### 꼭 지킬 것

- **총은 항상 기사 자신의 머리(투구 오른쪽 옆머리)를 겨눈다.** 앞(상대·관객)이나 화면 쪽을 겨누면 안 됩니다. 러시안룰렛은 자기 자신에게 쏘는 게임입니다.
- 기사는 모든 프레임에서 **오른쪽을 보고 의자에 앉아 있고**, 의자 위치·크기가 같아야 합니다. 그래야 프레임이 튀지 않습니다.
- 같은 대화창에서 `char_knight_idle.png` 를 참고 이미지로 붙이고 시작합니다. 2번째 시트를 만들 때는 **1번째 시트를 참고로 붙이고** "continue from frame 8" 로 이어 그립니다.
- 반복 동작(대기, 조준)은 16번째 프레임이 1번째로 자연스럽게 이어져야 합니다.

### 공통 문장 (모든 프롬프트에 포함)

```
Character (match the attached reference exactly): a knight in dented bronze plate armor, closed visor helmet with a large red feather plume, red-and-yellow striped harlequin tabard with gold tassels, tattered red cape with a green patch, seated on a small wooden stool, his body and helmet facing right in three-quarter view in every frame.
Revolver rule: whenever he aims, he holds the revolver in his right hand and presses the muzzle against the right side of his OWN helmet, at his temple, the barrel pointing into his own head. The gun never points forward, never at the viewer, never at anyone else.
Sprite sheet layout: 4 columns by 2 rows = 8 animation frames on a 1536x1024 landscape canvas, every frame is one equal portrait cell, the character centered in each cell at exactly the same size and position, the stool on the same baseline in every cell, nothing crossing cell borders, no grid lines, no borders, no numbers, no text. Frames read left to right, top row first. Smooth in-between motion, small changes from frame to frame. Transparent background, PNG.
```

`[Style]` 에는 0장의 공통 스타일 문구, `[Common]` 에는 위 문장을 넣으세요.

---

**① 대기 `anim_knight_idle` — 숨 쉬기 (반복)**

시트 1 (`anim_knight_idle_1`)
```
[Style]. [Common]. Idle breathing loop, frames 1-8 of 16. The revolver rests on his right thigh, hands relaxed on his knees. Frame 1 neutral; frames 2-4 he slowly inhales, chest and shoulders rise a little, the plume sways to the right; frame 5 fully inhaled; frames 6-8 he slowly exhales and settles back down, the plume swinging back to center.
```
시트 2 (`anim_knight_idle_2`)
```
[Style]. [Common]. Idle breathing loop, frames 9-16 of 16, continuing from the attached first sheet. Frames 9-11 he tilts his helmet slightly toward the audience on the right, fingers tapping his knee; frames 12-13 a short pause, plume sways left; frames 14-16 he returns to exactly the neutral pose of frame 1 so the loop is seamless.
```

**② 장전 `anim_knight_load` — 총알 한 발을 실린더에 넣기 (총알마다 1회, 8프레임 권장)**

```
[Style]. [Common]. Loading one bullet, 8 frames. He holds the revolver in his left gauntlet in front of his chest, the cylinder swung out and turned toward the viewer so the chambers are visible; the gun stays in the same place in every frame and points down at the floor. Frame 1: he looks down at the open cylinder; frame 2: his right hand reaches to a small leather pouch on his belt; frame 3: he pinches a single shiny brass bullet; frame 4: he lifts the bullet up; frame 5: he lines the bullet tip up with an empty chamber; frame 6: the bullet slides halfway in; frame 7: his thumb pushes it fully in; frame 8: his thumb taps the cylinder, a tiny metallic glint.
```
(16프레임으로 하려면 같은 동작을 둘로 나눠 시트 1은 프레임 1~4 동작을, 시트 2는 5~8 동작을 각각 8프레임으로 더 잘게 그리게 하세요. 장전은 총알마다 반복되니 8프레임이 보통 더 좋습니다.)

**③ 조준·긴장 `anim_knight_aim` — 자기 머리에 총을 대고 떨기 (누르는 동안 반복)**

시트 1 (`anim_knight_aim_1`)
```
[Style]. [Common]. Russian roulette tension loop, frames 1-8 of 16. In every frame his right hand presses the revolver muzzle firmly against the right side of his own helmet at the temple, elbow raised, finger on the trigger; his left hand grips his left knee. Frame 1 frozen and stiff; frames 2-3 the gun hand trembles slightly, the helmet tilts away from the barrel a few degrees; frame 4 his shoulders hunch up; frames 5-6 sweat drops appear and fly off the helmet; frame 7 his left hand squeezes the knee harder; frame 8 a small shiver runs through his body. Comic and theatrical, no blood.
```
시트 2 (`anim_knight_aim_2`)
```
[Style]. [Common]. Russian roulette tension loop, frames 9-16 of 16, continuing from the attached first sheet. The muzzle stays pressed against the right side of his own helmet at the temple in every frame. Frames 9-10 he swallows hard, the helmet bobs; frames 11-12 the plume droops, his knees knock together slightly; frames 13-14 more sweat drops, the trigger finger twitches but does not pull; frames 15-16 he settles back into exactly the pose of frame 1 so the loop is seamless.
```
> 이미지 모델이 거절하면 `presses the revolver muzzle firmly against the right side of his own helmet at the temple` 를 `holds the revolver against the side of his own helmet, barrel touching the helmet` 로 바꿔 보세요. 그래도 거절하면 `holds the revolver up beside his own helmet, barrel pointing at his helmet` 로.

**④ 피격 `anim_knight_hit` — 맞았을 때 (1회)**

시트 1 (`anim_knight_hit_1`)
```
[Style]. [Common]. Getting hit, frames 1-8 of 16, theatrical and comic, no blood, no wounds. Frame 1: the aim pose, muzzle against the right side of his own helmet; frame 2: a bright flash and a burst of confetti and white stage smoke explode at the side of his helmet; frames 3-4: the burst grows, his helmet snaps to the left; frames 5-6: he is knocked backward on the stool, legs kicking up; frame 7: the revolver flies out of his hand; frame 8: he is tipped back at the farthest point, plume bent.
```
시트 2 (`anim_knight_hit_2`)
```
[Style]. [Common]. Getting hit, frames 9-16 of 16, continuing from the attached first sheet, no blood. Frames 9-11: he wobbles back down onto the stool; frames 12-13: he sits slumped, helmet tilted, smoke drifting away; frames 14-16: cartoon dizzy stars circle his helmet while confetti settles around him.
```

**⑤ 안도 `anim_knight_success` — 빈 약실 '딸깍' 후 한숨 (1회)**

시트 1 (`anim_knight_success_1`)
```
[Style]. [Common]. Relief after an empty click, frames 1-8 of 16. Frame 1: the aim pose, muzzle against the right side of his own helmet, body stiff; frame 2: a tiny "click" puff at the hammer, nothing else happens; frame 3: he freezes in disbelief; frame 4: his shoulders drop; frames 5-6: he slowly lowers the revolver away from his helmet; frame 7: the revolver comes down to rest on his knee; frame 8: he lets out a huge sigh, a big puff of breath bursts from the visor.
```
시트 2 (`anim_knight_success_2`)
```
[Style]. [Common]. Relief, frames 9-16 of 16, continuing from the attached first sheet. Frames 9-10: he slumps back on the stool, arms loose, the breath puff fading; frames 11-13: he wipes the front of his visor with the back of his left gauntlet; frames 14-16: he sits up a little, relaxed, ending close to a calm idle pose.
```

### 넣고 확인하는 법

1. PNG를 `Assets/CircusOfDeath/Resources/Art/` 에 표의 이름으로 넣습니다 (`_1`, `_2` 또는 이름만).
2. 플레이 중이면 메뉴 **CircusOfDeath → Reload Art Cache**.
3. 메뉴 **CircusOfDeath → Debug → Screen: Table (Ready)** → **Debug → Knight: Load / Aim / Hit / Success** 로 하나씩 확인합니다.

---

## 8. 폰트 (선택)

한글이 깨지거나 밋밋하면 한글 TTF/OTF 하나를 `Assets/CircusOfDeath/Resources/Fonts/MainFont.ttf` 이름으로 넣으세요.
상업 사용이 가능한 무료 폰트(OFL 라이선스 등)를 권장합니다. 없으면 OS의 한글 폰트(맑은 고딕, Apple SD 고딕 Neo)를 씁니다.

---

## 9. 우선순위 (이 순서로 채우면 체감이 빠름)

1. `bg_table`, `char_knight_idle` ~ `char_knight_hit`, `revolver_cylinder`, `chamber_*`
2. `boss_clown`, `boss_clown_hit`, `bg_duel`
3. `bg_map`, `icon_node_*`
4. `ui_button`, `ui_button_danger`, `ui_ticket`, `ui_panel`, `ui_hud`
5. 아이템 아이콘, 나머지 배경
