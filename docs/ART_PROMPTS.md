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

## 7-1. 기사 애니메이션 (스프라이트 시트, 투명)

기사 동작 5가지는 **한 장에 프레임 여러 개를 격자로 그린 시트**로 만듭니다.
`Resources/Art/` 에 아래 파일 이름으로 넣으면 코드가 비율을 보고 자동으로 잘라 재생합니다.
시트가 없으면 지금처럼 정지 이미지(`char_knight_*`)가 대신 나옵니다.

| 파일 | 동작 | 언제 | 격자 | 재생 |
| --- | --- | --- | --- | --- |
| `anim_knight_idle` | 숨 쉬며 대기 | 기본 | 2x2 (1024x1024) | 6fps 반복 |
| `anim_knight_load` | 총알을 집어 실린더에 밀어 넣기 | 약실에 총알을 넣을 **때마다** | 2x2 (1024x1024) | 12fps 1회 후 대기 |
| `anim_knight_aim` | 총을 투구 옆머리에 대고 떨며 긴장 | 방아쇠 버튼을 누르는 동안 | 2x2 (1024x1024) | 8fps 반복 |
| `anim_knight_hit` | 색종이·연기에 튕겨 나감 | 맞았을 때 | 2x2 (1024x1024) | 10fps 1회, 마지막 프레임 유지 |
| `anim_knight_success` | 총을 내리고 크게 한숨 | 빈 격발·회피·불발 | 2x2 (1024x1024) | 8fps 1회, 마지막 프레임 유지 |

**격자 규칙(코드가 자동으로 자르는 방식)**
- 정사각형 이미지 → 2x2 = 4프레임
- 가로 3:2 이미지(1536x1024) → 3x2 = 6프레임 (더 부드럽게 하고 싶을 때)
- 순서: 왼쪽 위 → 오른쪽 → 아랫줄
- 낱장으로 쓰고 싶으면 `anim_knight_load_0.png`, `_1`, `_2` … 처럼 번호를 붙여 넣어도 됩니다(이 방식이 우선).

**작업 팁**
- 같은 대화창에서 `char_knight_idle.png` 를 **참고 이미지로 첨부**하고 시작하세요. 프롬프트에 디자인 묘사도 넣어 두었습니다.
- 프레임끼리 크기·위치가 어긋나면 "keep the stool and the character at exactly the same size and position in every cell" 를 다시 강조해서 재생성하세요.
- 프레임 수가 적어도 괜찮습니다. 게임 쪽에서 4프레임 + 짧은 튕김 효과로 충분히 살아납니다.

### 공통 문장 (모든 기사 애니메이션 프롬프트에 포함)

```
Character (match the attached reference exactly): a knight in dented bronze plate armor, closed visor helmet with a large red feather plume, red-and-yellow striped harlequin tabard with gold tassels, tattered red cape with a green patch, seated on a small wooden stool, facing right, three-quarter view.
Sprite sheet layout: 2 by 2 grid of 4 animation frames, each frame fills exactly one quarter of the image, the character centered in its cell at the same size and the same position in every cell, the stool at the same height in every cell, nothing crossing cell borders, no grid lines, no borders, no numbers, no text. Frames read left to right, top to bottom. Transparent background, PNG.
```

아래 프롬프트의 `[Style]` 에는 0장의 공통 스타일 문구, `[Character + Layout]` 에는 위 문장을 넣으세요.

**anim_knight_idle — 숨 쉬며 대기 (반복)**
```
[Style]. [Character + Layout]. Idle breathing loop: frame 1 neutral, hands resting on knees; frame 2 chest and shoulders rise slightly, plume sways right; frame 3 fully inhaled, plume tip curls; frame 4 shoulders settle back down, plume sways left. Very small movements so the loop is smooth.
```

**anim_knight_load — 총알을 실린더에 밀어 넣기 (총알 1발마다 1회)**
```
[Style]. [Character + Layout]. The knight holds an antique revolver in his left gauntlet with the cylinder swung open toward the viewer. Frame 1: his right hand picks a single brass bullet from a small pouch on his belt; frame 2: he lifts the bullet up to the open cylinder, looking down at it; frame 3: he pushes the bullet into a chamber with his thumb, the bullet half inside; frame 4: the bullet is fully seated, his thumb taps the cylinder with a tiny metallic glint. The revolver stays in the same place in every frame.
```

**anim_knight_aim — 총을 머리에 대고 긴장 (누르는 동안 반복)**
```
[Style]. [Character + Layout]. Russian roulette tension loop: the knight presses the muzzle of the closed revolver against the right side of his helmet, finger on the trigger, his other hand gripping his knee. Frame 1: frozen, shoulders hunched; frame 2: the gun hand trembles slightly, sweat drops fly from the helmet; frame 3: he squeezes his knee harder, plume droops; frame 4: a small shiver, sweat drops again. Comic and theatrical, not gory, no blood.
```
> 이미지 모델이 '머리에 총'을 거절하면 `presses the muzzle against the side of his helmet` 를 `holds the revolver raised right beside his helmet, finger on the trigger` 로 바꿔 보세요.

**anim_knight_hit — 맞았을 때 (1회)**
```
[Style]. [Character + Layout]. Getting hit on stage, theatrical and comic, no blood: frame 1: a burst of confetti and white stage smoke explodes beside his helmet, he flinches; frame 2: he is knocked backward on the stool, legs kicking up, the revolver flying out of his hand; frame 3: he wobbles back down onto the stool, helmet tilted, plume bent; frame 4: he sits dazed with cartoon dizzy stars circling the helmet and confetti settling.
```

**anim_knight_success — 안도의 한숨 (1회)**
```
[Style]. [Character + Layout]. Relief after surviving an empty click: frame 1: the knight slowly lowers the revolver from the side of his helmet; frame 2: he lets out a huge sigh, a big puff of breath bursts from the visor; frame 3: he slumps back on the stool, arms hanging loose, the revolver resting on his knee; frame 4: he wipes the front of his visor with the back of his gauntlet, shoulders relaxed.
```

### 아직 없는 이미지

- `revolver_cylinder` (6장 참고): 지금은 회색 상자로 보입니다. 이 한 장이 있으면 테이블 화면이 훨씬 살아납니다.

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
