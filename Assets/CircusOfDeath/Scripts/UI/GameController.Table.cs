using System.Collections;
using System.Collections.Generic;
using CircusOfDeath.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CircusOfDeath.UI
{
    /// <summary>
    /// 테이블 화면(공연·위험한 묘기)과 대결 공연 화면.
    /// 장전: 실린더가 열린 상태에서 약실을 눌러 총알을 넣는다.
    /// 닫고 돌리기: 실린더가 돌며 첫 약실이 정해진다(닫히면 속이 안 보인다).
    /// 방아쇠: 버튼을 끝까지 눌러야 발사된다. 위쪽 약실이 다음에 발사된다.
    /// </summary>
    public partial class GameController
    {
        /// <summary>Image that shows art if present, otherwise a coloured box with a caption.</summary>
        private class ArtView
        {
            public Image Image;
            public Text Caption;
            public Color Fallback;

            public void Set(string key, string caption)
            {
                UIKit.ApplyArt(Image, key, Fallback, true);
                bool missing = Image.sprite == null;
                Caption.gameObject.SetActive(missing);
                if (missing) Caption.text = caption + "\n<size=18>" + key + ".png</size>";
            }
        }

        private ArtView NewArtView(Transform parent, float x, float y, float w, float h, Color fallback)
        {
            var img = UIKit.PanelAt(parent, "ArtView", x, y, w, h, fallback);
            img.raycastTarget = false;
            var cap = UIKit.Label(img.transform, "", 28, Palette.Ink);
            UIKit.Stretch(cap.rectTransform, 8);
            return new ArtView { Image = img, Caption = cap, Fallback = fallback };
        }

        // ---- table view state ----
        private MapNode _tableNode;
        private TableSession _table;
        private DuelSession _duel;
        private ArtView _knight, _rightSide;
        private SpriteAnimator _knightAnim;
        private KnightPose _knightPose;
        private Text _oddsMain, _oddsSub, _goalText, _message, _insightText, _turnText, _dealerHpText, _tips;
        private readonly List<Image> _heatBulbs = new List<Image>();
        private readonly List<Image> _chambers = new List<Image>();
        private RectTransform _cylinder, _cylinderHolder, _holdFill, _dealerHpFill;
        private Text _loadHint;
        private float _cylinderBaseScale = 1f;
        private Image _vignette;
        private HoldButton _hold;
        private Button _holdButton, _closeBtn, _reopenBtn, _bowOutBtn, _respinBtn, _healBtn, _insightBtn;
        private float _cylinderAngle;

        private Revolver CurrentRevolver { get { return _table != null ? _table.Revolver : (_duel != null ? _duel.Revolver : null); } }

        private float ChamberStep { get { return 360f / CurrentRevolver.ChamberCount; } }

        // ------------------------------------------------------------------ knight animation

        /// <summary>
        /// 기사 동작 5가지. 애니메이션 시트(anim_knight_*)가 있으면 재생하고,
        /// 없으면 정지 이미지(char_knight_*)로 대신한다.
        /// </summary>
        private Tremble _knightTremble;
        private Image _gunHand;          // 기사 그림 위에 겹치는 총을 쥔 손 (prop_gun_hand)
        private Coroutine _gunRoutine;
        private float _gunTension;

        private enum KnightPose { Idle, Load, Aim, Hit, Success }

        /// <summary>동작별 시트 이름, 대체 정지 이미지, 재생 시간(초). 프레임 수가 달라도 재생 시간은 같게 맞춘다.</summary>
        private static void KnightDef(KnightPose pose, out string anim, out string still, out string caption, out float seconds, out bool loop)
        {
            switch (pose)
            {
                case KnightPose.Load:
                    anim = "anim_knight_load"; still = "char_knight_idle"; caption = "기사 (장전)"; seconds = 0.45f; loop = false; return;
                case KnightPose.Aim:
                    anim = "anim_knight_aim"; still = "char_knight_nervous"; caption = "기사 (긴장)"; seconds = 1.2f; loop = true; return;
                case KnightPose.Hit:
                    anim = "anim_knight_hit"; still = "char_knight_hit"; caption = "기사 (충격)"; seconds = 0.9f; loop = false; return;
                case KnightPose.Success:
                    anim = "anim_knight_success"; still = "char_knight_relief"; caption = "기사 (안도)"; seconds = 1.0f; loop = false; return;
                default:
                    anim = "anim_knight_idle"; still = "char_knight_idle"; caption = "기사"; seconds = 1.8f; loop = true; return;
            }
        }

        /// <param name="restart">같은 동작이라도 처음부터 다시 재생 (총알을 넣을 때마다).</param>
        private void SetKnight(KnightPose pose, bool restart = false)
        {
            if (_knight == null) return;
            if (pose == _knightPose && !restart) return;
            var prevPose = _knightPose;
            _knightPose = pose;
            UpdateGunHand(prevPose, pose);

            string anim, still, caption; float seconds; bool loop;
            KnightDef(pose, out anim, out still, out caption, out seconds, out loop);
            var frames = AnimLibrary.Get(anim);
            if (frames != null)
            {
                float fps = frames.Length / seconds;
                _knight.Caption.gameObject.SetActive(false);
                // 장전은 끝나면 기본 자세로, 피격·성공은 마지막 프레임에서 멈춰 있다가 흐름이 Idle로 돌린다.
                System.Action done = null;
                if (pose == KnightPose.Load) done = () => { if (_knightPose == KnightPose.Load) SetKnight(KnightPose.Idle); };
                _knightAnim.Play(frames, fps, loop, done);
            }
            else
            {
                _knightAnim.Stop();
                _knight.Set(still, caption);
                if (pose == KnightPose.Load || pose == KnightPose.Hit || pose == KnightPose.Success)
                    StartCoroutine(Punch(_knight.Image.rectTransform, pose == KnightPose.Hit ? 0.12f : 0.06f));
                if (pose == KnightPose.Load)
                    StartCoroutine(ReturnToIdleAfter(0.35f, KnightPose.Load));
            }
        }

        private IEnumerator ReturnToIdleAfter(float seconds, KnightPose from)
        {
            yield return new WaitForSecondsRealtime(seconds);
            if (_knightPose == from) SetKnight(KnightPose.Idle);
        }

        /// <summary>정지 이미지만 있을 때 움직임을 대신하는 짧은 크기 튕김.</summary>
        private IEnumerator Punch(RectTransform target, float amount)
        {
            float t = 0f;
            while (t < 0.25f && target != null)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Sin(Mathf.Clamp01(t / 0.25f) * Mathf.PI);
                float sc = 1f + amount * k;
                target.localScale = new Vector3(sc, sc, 1f);
                yield return null;
            }
            if (target != null) target.localScale = Vector3.one;
        }

        // ------------------------------------------------------------------ build

        private void ShowTable(MapNode node)
        {
            _tableNode = node;
            _duel = null;
            _table = _run.StartTable(node);
            BuildTableView(false);
            SetMessage(node.Type == NodeType.Elite
                ? "위험한 묘기! 규칙을 확인하고 장전하세요."
                : "약실을 눌러 총알을 넣으세요. 많이 넣을수록 보상이 커집니다.");
            RefreshTable();
        }

        private void ShowDuel()
        {
            _tableNode = _run.Current ?? FirstNode(NodeType.Boss);
            _table = null;
            _duel = _run.StartDuel();
            BuildTableView(true);
            SetMessage(string.Format("광대가 주사위를 던졌다… {0}발을 몰래 장전하고 실린더를 돌렸다.", _duel.LastLoadCount));
            SetCylinderAngle(_duel.Revolver.Current * ChamberStep);
            RefreshTable();
        }

        private void BuildTableView(bool duel)
        {
            var s = NewScreen(duel ? "bg_duel" : "bg_table", duel ? new Color(0.12f, 0.03f, 0.05f) : new Color(0.10f, 0.06f, 0.06f));
            BuildHud(s, FloorText(_tableNode));
            BagButton(s, false, false, null);

            // 생존 확률 (가운데 위)
            // HUD 와 같은 ui_hud 틀: 글자는 위쪽 간판 장식 아래 나무판 안에만 쓴다.
            var odds = HudFrame(s, "Odds", 960f - HudW / 2f, 12, new Color(Palette.Teal.r, Palette.Teal.g, Palette.Teal.b, 0.85f));
            _oddsMain = UIKit.LabelAt(odds, "", 0, -2, 406, 40, 30, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold);
            _oddsSub = UIKit.LabelAt(odds, "", 0, 40, 406, 32, 22, Palette.Ink, TextAnchor.MiddleCenter);

            // 관객 열기 (= 콤보)
            UIKit.Readable(UIKit.LabelAt(s, "관객 열기", 760, 198, 150, 50, 24, Palette.Mustard, TextAnchor.MiddleLeft, FontStyle.Bold));
            _heatBulbs.Clear();
            for (int i = 0; i < 5; i++)
            {
                var bulb = UIKit.PanelAt(s, "Heat", 912 + i * 48, 203, 40, 40, Palette.Dark, "icon_heat_off", true);
                bulb.raycastTarget = false;
                _heatBulbs.Add(bulb);
            }
            // 샹들리에 그림 위라 반투명 띠를 깐다.
            _goalText = UIKit.PlateLabel(s, "", 700, 252, 520, 40, 24, Palette.Ink);

            // 무대: 기사(왼쪽), 관객 또는 광대(오른쪽), 탁자
            _knight = NewArtView(s, 220, 300, 420, 500, new Color(0.25f, 0.25f, 0.3f));
            _knightAnim = _knight.Image.gameObject.AddComponent<SpriteAnimator>();
            _knightTremble = _knight.Image.gameObject.AddComponent<Tremble>();
            BuildGunHand();
            _knightPose = KnightPose.Hit; // 강제로 다시 그리게
            SetKnight(KnightPose.Idle);
            if (duel)
            {
                _rightSide = NewArtView(s, 1260, 300, 420, 500, new Color(0.45f, 0.1f, 0.15f));
                _rightSide.Set("boss_clown", "슬픈 광대");
                _dealerHpText = UIKit.Readable(UIKit.LabelAt(s, "", 1260, 250, 420, 40, 26, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold));
                _dealerHpFill = UIKit.Bar(s, 1260, 292, 420, 14, new Color(0, 0, 0, 0.6f), Palette.Crimson);
                _turnText = UIKit.Readable(UIKit.LabelAt(s, "", 660, 296, 600, 50, 32, Palette.Mustard, TextAnchor.MiddleCenter, FontStyle.Bold), 3f);
            }
            else
            {
                _rightSide = NewArtView(s, 1260, 330, 420, 460, new Color(0.18f, 0.14f, 0.2f));
                _rightSide.Set("char_audience", "관객석");
                _turnText = null;
            }
            UIKit.ArtSlot(s, "ui_table", 560, 640, 800, 110, Palette.Wood, "탁자");

            // 규칙 카드 (기사 그림보다 뒤에 만들어 위에 그려지게)
            RuleCard rule = _table != null ? _table.Config.Rule : RuleCard.None;
            if (duel || rule != RuleCard.None) BuildRuleCard(s, duel, rule);

            // 메시지
            var msgBg = UIKit.PanelAt(s, "Message", 560, 530, 800, 90, new Color(0, 0, 0, 0.65f));
            msgBg.raycastTarget = false;
            _message = UIKit.Label(msgBg.transform, "", 28, Palette.Ink);
            UIKit.Stretch(_message.rectTransform, 10);

            // 긴장 연출용 비네트 (방아쇠를 누르는 동안 어두워진다)
            _vignette = UIKit.Panel(s, "Vignette", new Color(0.15f, 0f, 0f, 0f), "fx_vignette");
            UIKit.Stretch(_vignette.rectTransform);
            _vignette.raycastTarget = false;
            SetVignette(0f);

            // 마법
            _insightText = UIKit.Readable(UIKit.LabelAt(s, "", 40, 816, 460, 44, 24, Palette.Mustard, TextAnchor.MiddleLeft, FontStyle.Bold));
            _healBtn = SpellButton(s, "치유", "MP " + Balance.HealCost + " · HP +" + Balance.HealAmount, 40, OnHealSpell, new Color(0.25f, 0.35f, 0.25f), "icon_spell_heal");
            _insightBtn = SpellButton(s, "통찰", "MP " + Balance.InsightCost + " · 다음 약실 보기", 270, OnInsightSpell, new Color(0.2f, 0.25f, 0.4f), "icon_spell_insight");

            // 실린더
            BuildCylinder(s);

            // 조작 버튼
            _closeBtn = UIKit.ButtonAt(s, "닫고 돌리기", 940, 860, 400, 100, OnCloseAndSpin, Palette.Teal, "ui_button", 34);
            _holdButton = UIKit.ButtonAt(s, "방아쇠\n<size=22>끝까지 길게 누르기</size>", 940, 822, 400, 132, null, Palette.Crimson, "ui_button_danger", 34);
            // 양옆 해골 장식과 아래 게이지를 피해 글자를 안쪽 위에 둔다.
            var holdText = _holdButton.GetComponentInChildren<Text>().rectTransform;
            holdText.offsetMin = new Vector2(72f, 34f);
            holdText.offsetMax = new Vector2(-72f, -20f);
            _hold = _holdButton.gameObject.AddComponent<HoldButton>();
            _hold.OnProgress = OnHoldProgress;
            _hold.OnComplete = OnHoldComplete;
            _holdFill = UIKit.Bar(_holdButton.transform, 80, 108, 240, 8, new Color(0, 0, 0, 0.5f), Palette.Mustard);
            UIKit.SetBar(_holdFill, 0f);
            _reopenBtn = UIKit.ButtonAt(s, "다시 열기", 940, 966, 195, 72, OnReopen, Palette.Wood, "ui_button", 26);
            _bowOutBtn = UIKit.ButtonAt(s, "박수칠 때 퇴장", 1145, 966, 195, 72, OnBowOut, Palette.Teal, "ui_button", 24);
            _respinBtn = UIKit.ButtonAt(s, "다시 돌리기 · MP " + Balance.DuelRespinCost, 940, 966, 400, 72, OnDuelRespin, Palette.Wood, "ui_button", 26);

            _tips = UIKit.LabelAt(s, "", 1370, 820, 520, 230, 22, Palette.Muted, TextAnchor.UpperLeft);
            _tips.text = duel
                ? "· 내 차례와 광대 차례가 번갈아 온다\n· 광대가 총알을 맞으면 광대 HP가 깎인다\n· 통찰로 다음 약실을 보고, 위험하면\n  MP를 써서 다시 돌릴 수 있다"
                : "· 위쪽 약실이 다음에 발사된다\n· 장전한 총알이 많을수록 보상이 커진다\n· 빈 격발이 이어지면 관객 열기가 오른다\n· 총알을 다 쓰면 다시 열어 장전한다";
        }

        /// <summary>마법 버튼: 버튼 바탕(ui_button) 위에 아이콘(있으면)과 이름·비용 글자.</summary>
        // 비용 설명은 버튼 안에 넣으면 넘치므로 버튼 바로 아래 별도 글자로 쓴다.
        private Button SpellButton(Transform s, string name, string cost, float x, System.Action onClick, Color color, string iconKey)
        {
            // 아이콘은 왼쪽, 이름은 오른쪽 (ui_button 위아래 테두리를 피해 한 줄로).
            const float w = 210f, h = 110f, y = 874f;
            var b = UIKit.ButtonAt(s, name, x, y, w, h, onClick, color, "ui_button", 30);
            var text = b.GetComponentInChildren<Text>();
            text.fontStyle = FontStyle.Bold;
            if (ArtLibrary.Has(iconKey))
            {
                var icon = UIKit.PanelAt(b.transform, "Icon", 18, (h - 72f) / 2f, 72, 72, Color.white, iconKey, true);
                icon.raycastTarget = false;
                text.rectTransform.offsetMin = new Vector2(92f, 14f);
                text.rectTransform.offsetMax = new Vector2(-14f, -14f);
            }
            UIKit.Readable(UIKit.LabelAt(s, cost, x - 10f, y + h + 4f, w + 20f, 32, 20, Palette.Ink, TextAnchor.MiddleCenter));
            return b;
        }

        /// <summary>
        /// 규칙 카드: ui_rule_card 는 양옆이 투명하고 위에 사슬이 달린 그림이라
        /// 나무판 부분만 잘라 쓰고, 안쪽 커튼 장식을 피해 가운데에 글자를 쓴다.
        /// </summary>
        private void BuildRuleCard(Transform s, bool duel, RuleCard rule)
        {
            const float w = 440f, h = 190f;
            var card = UIKit.PanelAt(s, "RuleCard", 30, 186, w, h, new Color(0.2f, 0.12f, 0.05f, 0.95f));
            card.raycastTarget = false;
            // 원본 840x220 에서 나무판 부분(x 220~620, y 48~220)
            var crop = ArtLibrary.GetCropped("ui_rule_card", 220f / 840f, 48f / 220f, 400f / 840f, 172f / 220f);
            RectTransform inner;
            if (crop != null)
            {
                card.sprite = crop;
                card.color = Color.white;
                inner = UIKit.Inner(card.transform, w, h, 0.14f, 0.26f, 0.14f, 0.2f);
            }
            else
            {
                UIKit.AddOutline(card, Palette.Mustard, 3f);
                inner = UIKit.Inner(card.transform, w, h, 0.05f, 0.1f, 0.05f, 0.1f);
            }
            float iw = inner.sizeDelta.x;
            string title = duel ? "보스 규칙: 광대의 속임수" : "규칙 카드: " + RuleCards.Name(rule);
            string desc = duel ? "광대가 몰래 장전하고, 한 총을 번갈아 쏜다" : RuleCards.Description(rule);
            UIKit.LabelAt(inner, title, 0, 0, iw, 32, 24, Palette.Mustard, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIKit.LabelAt(inner, desc, 0, 34, iw, inner.sizeDelta.y - 34, 20, Palette.Ink, TextAnchor.UpperCenter);
        }

        /// <summary>
        /// 실린더: 열려 있을 때(장전)는 크게 보이고 약실마다 빈칸/총알이 보인다.
        /// 닫히면 약실 그림을 숨긴다(속이 안 보이는 게 규칙). 통찰을 쓰면 발사 위치(위쪽) 한 칸만 보인다.
        /// </summary>
        private void BuildCylinder(Transform s)
        {
            _cylinderHolder = UIKit.Rect("CylinderHolder", s);
            UIKit.PlaceCenter(_cylinderHolder, 760, 905, 260, 260);
            var holder = _cylinderHolder;

            _loadHint = UIKit.Readable(UIKit.Label(holder, "", 24, Palette.Mustard, TextAnchor.MiddleCenter, FontStyle.Bold));
            var hintRt = _loadHint.rectTransform;
            hintRt.anchorMin = hintRt.anchorMax = new Vector2(0.5f, 1f);
            hintRt.pivot = new Vector2(0.5f, 0f);
            hintRt.anchoredPosition = new Vector2(0f, 34f);
            hintRt.sizeDelta = new Vector2(520f, 34f);

            // 고정된 발사 위치 표시(위쪽)
            var pin = UIKit.PanelAt(holder, "FiringPin", 116, -34, 28, 30, Palette.Mustard, "ui_firing_pin", true);
            pin.raycastTarget = false;

            _cylinder = UIKit.Rect("Cylinder", holder);
            UIKit.Stretch(_cylinder);
            var body = UIKit.Panel(_cylinder, "Body", Color.white);
            UIKit.ApplyArtOrCircle(body, "revolver_cylinder", new Color(0.24f, 0.22f, 0.22f));
            UIKit.Stretch(body.rectTransform);
            body.raycastTarget = false;

            _chambers.Clear();
            var rev = CurrentRevolver;
            float step = 360f / rev.ChamberCount;
            float size = rev.ChamberCount <= 6 ? 74f : (rev.ChamberCount <= 8 ? 62f : 54f);
            for (int i = 0; i < rev.ChamberCount; i++)
            {
                int index = i;
                float angle = (90f - i * step) * Mathf.Deg2Rad;
                var btn = UIKit.Button(_cylinder, "", () => OnChamberClicked(index), Palette.Dark, null, 20);
                var rt = (RectTransform)btn.transform;
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = new Vector2(size, size);
                rt.anchoredPosition = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 86f;
                var img = (Image)btn.targetGraphic;
                UIKit.AddOutline(img, Palette.Good, 6f).enabled = false; // 통찰 표시용
                _chambers.Add(img);
            }
        }

        private void SetCylinderScale(float baseScale)
        {
            _cylinderBaseScale = baseScale;
            if (_cylinderHolder != null) _cylinderHolder.localScale = new Vector3(baseScale, baseScale, 1f);
        }

        // ------------------------------------------------------------------ refresh

        private void SetMessage(string text) { if (_message != null) _message.text = text; }

        private void SetVignette(float strength)
        {
            if (_vignette == null) return;
            if (_vignette.sprite != null) _vignette.color = new Color(1f, 1f, 1f, strength);
            else _vignette.color = new Color(0.12f, 0f, 0f, strength * 0.6f);
        }

        private void SetCylinderAngle(float angle)
        {
            _cylinderAngle = angle;
            if (_cylinder != null) _cylinder.localRotation = Quaternion.Euler(0f, 0f, angle);
        }

        private void RefreshTable()
        {
            RefreshHud();
            var rev = CurrentRevolver;
            if (rev == null) return;
            bool closed = rev.IsClosed;
            bool duel = _duel != null;
            int combo = duel ? _duel.Combo : _table.Combo;

            // 확률
            if (!closed)
            {
                _oddsMain.text = "장전 중";
                _oddsSub.text = string.Format("최소 {0}발 · 지금 {1}발 / {2}칸", _table.RequiredLoad, rev.LoadedCount, rev.ChamberCount);
            }
            else
            {
                _oddsMain.text = string.Format("생존 확률 {0:0}%", rev.SurvivalChance * 100f);
                _oddsSub.text = string.Format("빈 약실 {0} / {1} · 남은 총알 {2}발", rev.EmptyCount, rev.ChamberCount, rev.LoadedCount);
            }

            // 관객 열기
            for (int i = 0; i < _heatBulbs.Count; i++)
            {
                bool on = i < combo;
                UIKit.ApplyArt(_heatBulbs[i], on ? "icon_heat_on" : "icon_heat_off", on ? Palette.Mustard : new Color(0.2f, 0.18f, 0.18f), true);
            }

            // 목표 / 앙코르
            if (duel)
            {
                _goalText.text = string.Format("광대 장전 {0}발 · 콤보 {1}", _duel.LastLoadCount, combo);
                _dealerHpText.text = string.Format("슬픈 광대  {0} / {1}", _duel.DealerHp, _duel.DealerMaxHp);
                UIKit.SetBar(_dealerHpFill, (float)_duel.DealerHp / _duel.DealerMaxHp);
                _turnText.text = _duel.IsFinished ? "" : (_duel.Turn == DuelTurn.Player ? "나의 차례" : "광대의 차례");
            }
            else if (_table.InEncore)
                _goalText.text = string.Format("<color=#E0A030>앙코르 x{0:0.##}</color> · 보류 골드 {1} · EXP {2}", _table.EncoreMultiplier, _table.PendingGold, _table.PendingExp);
            else
                _goalText.text = string.Format("목표: 빈 격발 {0} / {1}", Mathf.Min(_table.SafeShots, _table.Config.Goal), _table.Config.Goal);

            // 약실 그림: 열렸을 때만 보인다. 닫히면 숨기고, 통찰 중이면 발사 위치 한 칸만 보인다.
            bool insight = duel ? _duel.InsightActive : _table.InsightActive;
            for (int i = 0; i < _chambers.Count; i++)
            {
                var img = _chambers[i];
                var outline = img.GetComponent<Outline>();
                outline.enabled = false;
                bool visible = !closed || (insight && i == rev.Current);
                img.gameObject.SetActive(visible);
                if (!visible) continue;
                bool loaded = rev.HasBullet(i);
                UIKit.ApplyArtOrCircle(img, loaded ? "chamber_loaded" : "chamber_empty",
                    loaded ? Palette.Mustard : new Color(0.05f, 0.04f, 0.04f));
                if (closed)
                {
                    outline.effectColor = loaded ? Palette.Crimson : Palette.Good;
                    outline.enabled = true;
                }
            }
            SetCylinderScale(closed ? 1f : 1.25f);
            if (_loadHint != null)
                _loadHint.text = closed ? "" : string.Format("약실을 눌러 총알 넣기 · 최소 {0}발", _table != null ? _table.RequiredLoad : 0);
            if (closed && insight)
            {
                _insightText.text = rev.NextHasBullet ? "통찰: 다음 약실에 총알이 있다!" : "통찰: 다음 약실은 비어 있다";
                _insightText.color = rev.NextHasBullet ? new Color(1f, 0.45f, 0.4f) : new Color(0.6f, 0.95f, 0.6f);
            }
            else _insightText.text = "";

            // 버튼
            bool free = !_busy;
            if (duel)
            {
                bool myTurn = !_duel.IsFinished && _duel.Turn == DuelTurn.Player;
                _closeBtn.gameObject.SetActive(false);
                _reopenBtn.gameObject.SetActive(false);
                _bowOutBtn.gameObject.SetActive(false);
                _holdButton.gameObject.SetActive(true);
                _respinBtn.gameObject.SetActive(true);
                SetHoldInteractable(free && myTurn);
                _respinBtn.interactable = free && _duel.CanRespin;
                _insightBtn.interactable = free && _duel.CanUseInsight;
                _healBtn.interactable = free && myTurn && P.Mp >= Balance.HealCost && P.Hp < P.Stats.MaxHp;
                foreach (var c in _chambers) c.GetComponent<Button>().interactable = false;
            }
            else
            {
                _respinBtn.gameObject.SetActive(false);
                _closeBtn.gameObject.SetActive(!closed);
                _closeBtn.interactable = free && _table.CanClose;
                _holdButton.gameObject.SetActive(closed);
                SetHoldInteractable(free && _table.CanFire);
                _reopenBtn.gameObject.SetActive(closed);
                _reopenBtn.interactable = free && _table.CanReopen;
                _bowOutBtn.gameObject.SetActive(closed && _table.InEncore);
                _bowOutBtn.interactable = free;
                _insightBtn.interactable = free && _table.CanUseInsight;
                _healBtn.interactable = free && !_table.IsFinished && P.Mp >= Balance.HealCost && P.Hp < P.Stats.MaxHp;
                foreach (var c in _chambers) c.GetComponent<Button>().interactable = free && _table.CanToggle;
                if (closed && rev.LoadedCount == 0 && !_table.IsFinished && !_busy)
                    SetMessage("총알을 다 썼다. '다시 열기'로 장전하세요.");
            }
        }

        private void SetHoldInteractable(bool value)
        {
            _hold.Interactable = value;
            _holdButton.interactable = value;
        }

        // ------------------------------------------------------------------ input

        private void OnChamberClicked(int index)
        {
            if (_busy || _table == null) return;
            if (!_table.ToggleChamber(index)) return;
            if (_table.Revolver.HasBullet(index)) SetKnight(KnightPose.Load, true); // 넣을 때마다 장전 모션
            RefreshTable();
        }

        private void OnCloseAndSpin()
        {
            if (_busy || _table == null || !_table.CloseAndSpin()) return;
            SetMessage("실린더가 돈다…");
            StartCoroutine(SpinRoutine(_table.Revolver.Current, 1.0f, () => SetMessage("준비 완료. 방아쇠를 끝까지 누르세요.")));
        }

        private void OnReopen()
        {
            if (_busy || _table == null || !_table.Reopen()) return;
            SetCylinderAngle(0f);
            SetMessage("실린더를 열었다. 장전 상태를 바꿀 수 있다.");
            RefreshTable();
        }

        private void OnBowOut()
        {
            if (_busy || _table == null) return;
            int ups = _table.BowOut();
            if (ups > 0) Toast("레벨 업! 최대 HP +" + (Balance.LevelUpMaxHp * ups), Palette.Mustard);
            FinishTable();
        }

        private void OnDuelRespin()
        {
            if (_busy || _duel == null || !_duel.Respin()) return;
            SetMessage("MP를 써서 실린더를 다시 돌렸다.");
            StartCoroutine(SpinRoutine(_duel.Revolver.Current, 0.8f, null));
        }

        private void OnHealSpell()
        {
            if (_busy) return;
            if (_run.HealSpell())
            {
                SetMessage("치유! HP +" + Balance.HealAmount);
                StartCoroutine(Flash(new Color(0.4f, 1f, 0.5f, 0.25f), 0.3f));
            }
            RefreshTable();
        }

        private void OnInsightSpell()
        {
            if (_busy) return;
            bool ok = _duel != null ? _duel.UseInsight() : _table.UseInsight();
            if (ok) SetMessage("통찰! 다음 약실이 보인다.");
            RefreshTable();
        }

        private void OnHoldProgress(float p)
        {
            // 심장 박동처럼 비네트가 뛰고, 오래 누를수록 기사가 더 떤다. (총을 머리에 대는 장면은 그림이 아니라 연출로 표현)
            float beat = p > 0f ? 0.85f + 0.15f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * (4f + p * 6f))) : 0f;
            SetVignette(p * beat);
            if (_knightTremble != null) _knightTremble.Amount = p;
            _gunTension = p;
            if (p > 0f) SetKnight(KnightPose.Aim);
            else if (!_busy) SetKnight(KnightPose.Idle);
            if (_holdFill != null) UIKit.SetBar(_holdFill, p);
            float s = _cylinderBaseScale * (1f + p * 0.04f);
            if (_cylinderHolder != null) _cylinderHolder.localScale = new Vector3(s, s, 1f);
        }

        private void OnHoldComplete()
        {
            if (_busy) return;
            if (_cylinderHolder != null) _cylinderHolder.localScale = new Vector3(_cylinderBaseScale, _cylinderBaseScale, 1f);
            if (_duel != null) StartCoroutine(DuelPlayerRoutine());
            else StartCoroutine(TableFireRoutine());
        }

        // ------------------------------------------------------------------ animation

        private IEnumerator SpinRoutine(int targetIndex, float seconds, System.Action done)
        {
            _busy = true;
            RefreshTable();
            float start = _cylinderAngle % 360f;
            float end = 720f + targetIndex * ChamberStep;
            float t = 0f;
            while (t < seconds)
            {
                t += Time.unscaledDeltaTime;
                float k = 1f - Mathf.Pow(1f - Mathf.Clamp01(t / seconds), 3f);
                SetCylinderAngle(Mathf.Lerp(start, end, k));
                yield return null;
            }
            SetCylinderAngle(targetIndex * ChamberStep);
            _busy = false;
            if (done != null) done();
            RefreshTable();
        }

        private IEnumerator AdvanceCylinder()
        {
            var rev = CurrentRevolver;
            float start = _cylinderAngle;
            float end = rev.Current * ChamberStep;
            if (end < start) end += 360f;
            float t = 0f;
            while (t < 0.18f)
            {
                t += Time.unscaledDeltaTime;
                SetCylinderAngle(Mathf.Lerp(start, end, t / 0.18f));
                yield return null;
            }
            SetCylinderAngle(rev.Current * ChamberStep);
        }

        // ------------------------------------------------------------------ gun hand layer

        private const string GunHandArt = "prop_gun_hand";

        private void BuildGunHand()
        {
            _gunRoutine = null;
            var img = UIKit.Panel(_knight.Image.transform, "GunHand", Color.white);
            img.raycastTarget = false;
            img.preserveAspect = true;
            UIKit.ApplyArt(img, GunHandArt, Color.clear, true);
            _gunHand = img.sprite != null ? img : null;
            if (_gunHand == null) { Destroy(img.gameObject); return; }
            ResetGunHand();
            _gunHand.gameObject.SetActive(false);
        }

        /// <summary>KnightRig 값으로 손 위치·크기·각도를 처음 상태로.</summary>
        private void ResetGunHand()
        {
            if (_gunHand == null) return;
            var rt = _gunHand.rectTransform;
            var sp = _gunHand.sprite;
            float aspect = sp != null && sp.rect.height > 0 ? sp.rect.width / sp.rect.height : 1f;
            var parent = (RectTransform)_knight.Image.transform;
            float pw = parent.rect.width > 1f ? parent.rect.width : 420f;
            float w = pw * KnightRig.Width;
            rt.anchorMin = rt.anchorMax = new Vector2(KnightRig.HandX, 1f - KnightRig.HandY);
            rt.pivot = KnightRig.Pivot;
            rt.sizeDelta = new Vector2(w, w / aspect);
            rt.anchoredPosition = Vector2.zero;
            rt.localScale = new Vector3(KnightRig.FlipX ? -1f : 1f, 1f, 1f);
            rt.localRotation = Quaternion.Euler(0f, 0f, KnightRig.Angle);
            var c = _gunHand.color; c.a = 1f; _gunHand.color = c;
            _gunHand.transform.SetAsLastSibling();
        }

        private void UpdateGunHand(KnightPose from, KnightPose to)
        {
            if (_gunHand == null) return;
            if (_gunRoutine != null) { StopCoroutine(_gunRoutine); _gunRoutine = null; }
            switch (to)
            {
                case KnightPose.Aim:
                    ResetGunHand();
                    _gunHand.gameObject.SetActive(true);
                    _gunRoutine = StartCoroutine(GunShakeRoutine());
                    break;
                case KnightPose.Hit:
                    if (from == KnightPose.Aim || _gunHand.gameObject.activeSelf)
                        _gunRoutine = StartCoroutine(GunFlyRoutine());
                    else _gunHand.gameObject.SetActive(false);
                    break;
                case KnightPose.Success:
                    if (from == KnightPose.Aim || _gunHand.gameObject.activeSelf)
                        _gunRoutine = StartCoroutine(GunLowerRoutine());
                    else _gunHand.gameObject.SetActive(false);
                    break;
                default:
                    _gunHand.gameObject.SetActive(false);
                    break;
            }
        }

        /// <summary>누르고 있는 동안 손이 떨린다 (_gunTension 0~1).</summary>
        private IEnumerator GunShakeRoutine()
        {
            var rt = _gunHand.rectTransform;
            while (_gunHand != null && _knightPose == KnightPose.Aim)
            {
                float d = KnightRig.ShakeDegrees * (0.3f + _gunTension);
                rt.localRotation = Quaternion.Euler(0f, 0f, KnightRig.Angle + UnityEngine.Random.Range(-d, d));
                rt.anchoredPosition = new Vector2(UnityEngine.Random.Range(-1.5f, 1.5f), UnityEngine.Random.Range(-1.5f, 1.5f)) * (0.5f + _gunTension);
                yield return null;
            }
        }

        /// <summary>맞았을 때: 총이 손에서 튕겨 나가며 돌다가 사라진다.</summary>
        private IEnumerator GunFlyRoutine()
        {
            var rt = _gunHand.rectTransform;
            Vector2 v = new Vector2(420f, 520f);
            float spin = 900f, t = 0f, dur = 0.8f;
            while (_gunHand != null && t < dur)
            {
                float dt = Time.unscaledDeltaTime;
                t += dt;
                v.y -= 1600f * dt;
                rt.anchoredPosition += v * dt;
                rt.Rotate(0f, 0f, -spin * dt);
                var c = _gunHand.color; c.a = Mathf.Clamp01(1f - (t - dur * 0.5f) / (dur * 0.5f)); _gunHand.color = c;
                yield return null;
            }
            if (_gunHand != null) _gunHand.gameObject.SetActive(false);
            _gunRoutine = null;
        }

        /// <summary>빈 약실: 힘이 빠지며 손이 무릎 쪽으로 내려가고 사라진다.</summary>
        private IEnumerator GunLowerRoutine()
        {
            var rt = _gunHand.rectTransform;
            Vector2 start = rt.anchoredPosition;
            float parentH = ((RectTransform)_knight.Image.transform).rect.height;
            Vector2 end = start + new Vector2(30f, -(parentH > 1f ? parentH : 500f) * 0.38f);
            float t = 0f, dur = 0.55f;
            while (_gunHand != null && t < dur)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / dur);
                float e = k * k * (3f - 2f * k);
                rt.anchoredPosition = Vector2.Lerp(start, end, e);
                rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(KnightRig.Angle, KnightRig.Angle + 70f, e));
                var c = _gunHand.color; c.a = 1f - Mathf.Clamp01((k - 0.6f) / 0.4f); _gunHand.color = c;
                yield return null;
            }
            if (_gunHand != null) _gunHand.gameObject.SetActive(false);
            _gunRoutine = null;
        }

        /// <summary>무대 장치가 터진 것처럼 색종이를 흩뿌린다 (stage 좌표, 위가 0).</summary>
        private void ConfettiBurst(float cx, float cy, int count)
        {
            if (_screen == null) return;
            Color[] colors = { Palette.Crimson, Palette.Mustard, Palette.Teal, Palette.Ink, Palette.Good };
            for (int i = 0; i < count; i++)
            {
                var img = UIKit.Panel(_screen, "Confetti", colors[i % colors.Length]);
                img.raycastTarget = false;
                UIKit.PlaceCenter(img.rectTransform, cx, cy, UnityEngine.Random.Range(8f, 16f), UnityEngine.Random.Range(5f, 10f));
                Destroy(img.gameObject, 1.3f);
                StartCoroutine(ConfettiFly(img.rectTransform));
            }
        }

        private IEnumerator ConfettiFly(RectTransform rt)
        {
            float ang = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
            float speed = UnityEngine.Random.Range(250f, 650f);
            Vector2 v = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang) * 0.6f + 0.6f) * speed; // 위로 튀는 쪽이 많게
            float spin = UnityEngine.Random.Range(-720f, 720f);
            float t = 0f;
            while (rt != null && t < 1.25f)
            {
                float dt = Time.unscaledDeltaTime;
                t += dt;
                v.y -= 900f * dt; // 중력 (anchoredPosition은 위가 +)
                v *= 1f - 1.2f * dt;
                rt.anchoredPosition += v * dt;
                rt.Rotate(0f, 0f, spin * dt);
                yield return null;
            }
        }

        private void ShowShot(ShotResult r, bool pendingEncore)
        {
            switch (r.Outcome)
            {
                case ShotOutcome.Safe:
                    SetKnight(KnightPose.Success);
                    if (r.Gold > 0 || r.Exp > 0)
                        SetMessage(string.Format("딸깍! 빈 약실.  {0}골드 +{1} · EXP +{2}", pendingEncore ? "보류 " : "", r.Gold, r.Exp));
                    else SetMessage("딸깍! 빈 약실.");
                    StartCoroutine(Flash(new Color(1f, 0.85f, 0.3f, 0.18f), 0.35f));
                    break;
                case ShotOutcome.Dodge:
                    SetKnight(KnightPose.Success);
                    SetMessage("회피! 총알이 빗나갔다.");
                    break;
                case ShotOutcome.Misfire:
                    SetKnight(KnightPose.Success);
                    SetMessage("불발! 총알이 터지지 않았다.");
                    break;
                default:
                    SetKnight(KnightPose.Hit);
                    string text = (r.Crit ? "치명타! " : "탕! ") + "HP -" + r.Damage;
                    if (r.GoldLost > 0) text += " · 골드 -" + r.GoldLost;
                    SetMessage(text);
                    StartCoroutine(Flash(new Color(1f, 1f, 1f, 0.7f), 0.35f));
                    StartCoroutine(Shake(_screen, 0.35f, 18f));
                    ConfettiBurst(430f, 470f, 36);
                    break;
            }
            if (r.LevelUps > 0) Toast("레벨 업! 최대 HP +" + (Balance.LevelUpMaxHp * r.LevelUps), Palette.Mustard);
            if (r.DroppedItem >= 0) Toast("관객이 던진 선물: " + ItemDatabase.Get(r.DroppedItem).Name, Palette.Ink);
        }

        // ------------------------------------------------------------------ table flow

        private IEnumerator TableFireRoutine()
        {
            _busy = true;
            SetVignette(0f);
            if (_knightTremble != null) _knightTremble.Amount = 0f;
            var r = _table.Fire();
            if (r == null) { _busy = false; RefreshTable(); yield break; }
            _run.ShotsFired++;
            yield return AdvanceCylinder();
            ShowShot(r, _table.InEncore && r.Outcome == ShotOutcome.Safe);
            RefreshTable();
            yield return new WaitForSecondsRealtime(1.0f);

            if (r.Died)
            {
                ShowEnd(false, string.Format("{0}층 {1}에서 쓰러졌다.", _tableNode.Floor, MapNode.TypeName(_tableNode.Type)));
                yield break;
            }
            if (r.EncoreLost)
            {
                SetMessage("앙코르 실패… 앙코르로 번 보상을 잃었다.");
                yield return new WaitForSecondsRealtime(1.4f);
                FinishTable();
                yield break;
            }
            if (_table.Config.Rule == RuleCard.AlwaysSpin && !_table.IsFinished)
            {
                SetMessage("규칙: 매번 회전. 실린더가 다시 돈다…");
                yield return SpinRoutine(_table.Revolver.Current, 0.6f, null);
            }
            SetKnight(KnightPose.Idle);
            _busy = false;
            RefreshTable();
            if (r.GoalReached) OpenGoalChoice();
        }

        private void OpenGoalChoice()
        {
            var m = OpenModal(510, 260, 900, 500);
            const float pad = UIKit.PanelPad;
            UIKit.LabelAt(m, "공연 성공!", pad, 34, 900 - pad * 2, 80, 60, Palette.Mustard, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIKit.LabelAt(m, string.Format("이번 공연 수익: 골드 +{0} · EXP +{1}\n\n앙코르를 하면 빈 격발 보상이 x1.5씩 커진다.\n하지만 한 번이라도 맞으면 앙코르로 번 보상은 모두 잃는다.",
                _table.EarnedGold, _table.EarnedExp), pad + 10, 124, 900 - pad * 2 - 20, 200, 26, Palette.Ink, TextAnchor.UpperCenter);
            UIKit.ButtonAt(m, "박수칠 때 퇴장", 80, 340, 350, 96, () => { ClearOverlay(); OnBowOut(); }, Palette.Teal, "ui_button", 30);
            UIKit.ButtonAt(m, "앙코르 x1.5", 470, 340, 350, 96, () =>
            {
                ClearOverlay();
                _table.Encore();
                SetMessage("앙코르! 관객이 숨을 죽인다.");
                RefreshTable();
            }, Palette.Crimson, "ui_button_danger", 30);
        }

        private void FinishTable()
        {
            if (_table.End != TableEnd.Death) _run.TablesCleared++;
            bool elite = _tableNode.Type == NodeType.Elite;
            string summary = string.Format("이번 공연: 골드 +{0} · EXP +{1}", _table.EarnedGold, _table.EarnedExp);
            if (_table.End == TableEnd.EncoreLost) summary += "  (앙코르 보상은 잃었다)";
            ShowReward(elite ? "위험한 묘기 보상" : "공연 보상", summary, elite ? Rarity.Rare : Rarity.Common);
        }

        // ------------------------------------------------------------------ duel flow

        private IEnumerator DuelPlayerRoutine()
        {
            _busy = true;
            SetVignette(0f);
            int loadsBefore = _duel.LoadsDone;
            var r = _duel.PlayerFire();
            if (r == null) { _busy = false; RefreshTable(); yield break; }
            _run.ShotsFired++;
            yield return AdvanceCylinder();
            ShowShot(r, false);
            RefreshTable();
            yield return new WaitForSecondsRealtime(1.1f);
            if (_duel.End == DuelEnd.Lost)
            {
                ShowEnd(false, "슬픈 광대와의 대결 공연에서 쓰러졌다.");
                yield break;
            }
            if (_duel.LoadsDone != loadsBefore)
            {
                SetMessage(string.Format("총알이 바닥났다. 광대가 다시 {0}발을 몰래 장전했다.", _duel.LastLoadCount));
                yield return SpinRoutine(_duel.Revolver.Current, 0.8f, null);
                _busy = true;
                yield return new WaitForSecondsRealtime(0.6f);
            }
            SetKnight(KnightPose.Idle);
            yield return DealerRoutine();
        }

        private IEnumerator DealerRoutine()
        {
            _busy = true;
            RefreshTable();
            SetMessage("광대가 총을 집어 든다…");
            yield return new WaitForSecondsRealtime(1.1f);
            var shot = _duel.DealerFire();
            yield return AdvanceCylinder();
            if (shot.Bullet)
            {
                SetMessage((shot.Crit ? "치명타! " : "탕! ") + "광대 HP -" + shot.Damage + ".  관객이 환호한다!");
                _rightSide.Set("boss_clown_hit", "슬픈 광대 (피격)");
                StartCoroutine(Shake(_rightSide.Image.rectTransform, 0.4f, 16f));
                StartCoroutine(Flash(new Color(1f, 1f, 1f, 0.5f), 0.3f));
            }
            else SetMessage("딸깍. 광대가 어깨를 으쓱한다.");
            RefreshTable();
            yield return new WaitForSecondsRealtime(1.2f);
            _rightSide.Set("boss_clown", "슬픈 광대");

            if (_duel.End == DuelEnd.Won)
            {
                ShowEnd(true, "슬픈 광대를 무대에서 끌어내렸다! 1막 클리어.");
                yield break;
            }
            if (shot.Reloaded)
            {
                SetMessage(string.Format("광대가 다시 {0}발을 몰래 장전했다.", shot.ReloadCount));
                yield return SpinRoutine(_duel.Revolver.Current, 0.8f, null);
            }
            _busy = false;
            SetMessage("나의 차례. 방아쇠를 끝까지 누르세요.");
            RefreshTable();
        }
    }
}
