using System;
using System.Collections;
using CircusOfDeath.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CircusOfDeath.UI
{
    /// <summary>
    /// 프로토타입 전체 흐름: 타이틀 → 지도 → (공연/위험한 묘기/상점/분장실/보물) → 대결 공연 → 결과.
    /// 모든 화면은 코드로 만든 uGUI이고, Resources/Art 의 이미지가 있으면 자동으로 쓴다.
    /// 화면별 코드는 GameController.*.cs partial 파일에 나뉘어 있다.
    /// </summary>
    public partial class GameController : MonoBehaviour
    {
        private RunState _run;
        private RectTransform _stage;
        private RectTransform _screen;
        private RectTransform _overlay;
        private RectTransform _toastLayer;
        private Hud _hud;
        private bool _busy;

        private Player P { get { return _run.Player; } }

        private void Awake()
        {
            EnsureEventSystem();
            BuildCanvas();
            ShowTitle();
        }

        // ------------------------------------------------------------------ setup

        private static void EnsureEventSystem()
        {
#if UNITY_2023_1_OR_NEWER
            if (FindAnyObjectByType<EventSystem>() != null) return;
#else
            if (FindObjectOfType<EventSystem>() != null) return;
#endif
            var es = new GameObject("EventSystem", typeof(EventSystem));
            // 새 Input System 패키지가 있으면 그 모듈을, 없으면 기본 모듈을 쓴다.
            var inputSystemModule = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (inputSystemModule != null) es.AddComponent(inputSystemModule);
            else es.AddComponent<StandaloneInputModule>();
        }

        private void BuildCanvas()
        {
            var canvasGo = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            var letterbox = UIKit.Panel(canvasGo.transform, "Letterbox", Color.black);
            UIKit.Stretch(letterbox.rectTransform);

            _stage = UIKit.Rect("Stage", canvasGo.transform);
            _stage.anchorMin = _stage.anchorMax = new Vector2(0.5f, 0.5f);
            _stage.pivot = new Vector2(0.5f, 0.5f);
            _stage.sizeDelta = new Vector2(1920f, 1080f);
            _stage.gameObject.AddComponent<RectMask2D>();
            _stage.gameObject.AddComponent<StageFitter>();

            _overlay = UIKit.Stretch(UIKit.Rect("Overlay", _stage));
            _toastLayer = UIKit.Stretch(UIKit.Rect("Toasts", _stage));
        }

        // ------------------------------------------------------------------ screen helpers

        private RectTransform NewScreen(string backgroundArt, Color fallback)
        {
            StopAllCoroutines();
            _busy = false;
            _hud = null;
            if (_screen != null) Destroy(_screen.gameObject);
            ClearOverlay();
            _screen = UIKit.Stretch(UIKit.Rect("Screen", _stage));
            _screen.SetSiblingIndex(0);
            var bg = UIKit.Panel(_screen, "Background " + backgroundArt, fallback, backgroundArt);
            UIKit.Stretch(bg.rectTransform);
            bg.raycastTarget = false;
            return _screen;
        }

        private void ClearOverlay()
        {
            for (int i = _overlay.childCount - 1; i >= 0; i--) Destroy(_overlay.GetChild(i).gameObject);
        }

        /// <summary>Dim layer + panel used by modals (choice, bag).</summary>
        private RectTransform OpenModal(float x, float y, float w, float h)
        {
            ClearOverlay();
            var dim = UIKit.Panel(_overlay, "Dim", Palette.Shadow);
            UIKit.Stretch(dim.rectTransform); // dim also blocks clicks behind it
            var panel = UIKit.PanelAt(_overlay, "Modal", x, y, w, h, Palette.Panel, "ui_panel");
            return panel.rectTransform;
        }

        /// <summary>Short message near the top. Removes itself (Destroy with delay), so screen changes never leave it stuck.</summary>
        private void Toast(string message, Color color, float seconds = 1.8f)
        {
            int index = 0;
            for (int i = 0; i < _toastLayer.childCount; i++)
                if (_toastLayer.GetChild(i).name == "Toast") index++;
            var bg = UIKit.PanelAt(_toastLayer, "Toast", 560, 190 + (index % 4) * 76, 800, 66, new Color(0, 0, 0, 0.8f));
            bg.raycastTarget = false;
            var t = UIKit.Label(bg.transform, message, 30, color);
            UIKit.Stretch(t.rectTransform, 6);
            Destroy(bg.gameObject, seconds);
        }

        private IEnumerator Shake(RectTransform target, float seconds, float strength)
        {
            if (target == null) yield break;
            Vector2 origin = target.anchoredPosition;
            float t = 0f;
            while (t < seconds && target != null)
            {
                t += Time.unscaledDeltaTime;
                target.anchoredPosition = origin + UnityEngine.Random.insideUnitCircle * strength * (1f - t / seconds);
                yield return null;
            }
            if (target != null) target.anchoredPosition = origin;
        }

        private IEnumerator Flash(Color color, float seconds)
        {
            var img = UIKit.Panel(_toastLayer, "Flash", color);
            UIKit.Stretch(img.rectTransform);
            img.raycastTarget = false;
            Destroy(img.gameObject, seconds + 0.05f);
            float t = 0f;
            while (t < seconds && img != null)
            {
                t += Time.unscaledDeltaTime;
                var c = color;
                c.a = color.a * (1f - t / seconds);
                img.color = c;
                yield return null;
            }
            if (img != null) Destroy(img.gameObject);
        }

        // ------------------------------------------------------------------ HUD

        private class Hud
        {
            public Text Hp, Mp, Gold, Floor, Level;
            public RectTransform HpFill, MpFill, ExpFill;
        }

        // ui_hud(920x280) 그림에서 글자를 둘 수 있는 나무판 영역 (위쪽 천막·간판 장식 아래).
        private const float HudW = 520f, HudH = 180f;
        private const float HudInL = 0.11f, HudInT = 0.45f, HudInR = 0.12f, HudInB = 0.14f;

        /// <summary>ui_hud 틀을 깔고, 글자를 둘 나무판 안쪽 영역을 돌려준다.</summary>
        private RectTransform HudFrame(Transform parent, string name, float x, float y, Color fallback)
        {
            var frame = UIKit.PanelAt(parent, name, x, y, HudW, HudH, fallback, "ui_hud");
            frame.raycastTarget = false;
            if (frame.sprite == null) return UIKit.Inner(frame.transform, HudW, HudH, 0.05f, 0.1f, 0.05f, 0.1f);
            return UIKit.Inner(frame.transform, HudW, HudH, HudInL, HudInT, HudInR, HudInB);
        }

        private void BuildHud(Transform parent, string floorText)
        {
            _hud = new Hud();
            // 왼쪽: HP / MP (글자 왼쪽, 막대 오른쪽)
            var left = HudFrame(parent, "HUD Left", 30, 12, Palette.Panel);
            _hud.Hp = UIKit.LabelAt(left, "", 0, 0, 200, 36, 26, Palette.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
            _hud.HpFill = UIKit.Bar(left, 200, 12, 204, 14, new Color(0, 0, 0, 0.6f), Palette.Crimson);
            _hud.Mp = UIKit.LabelAt(left, "", 0, 40, 200, 32, 22, Palette.Ink);
            _hud.MpFill = UIKit.Bar(left, 200, 51, 204, 10, new Color(0, 0, 0, 0.6f), Palette.Teal);

            // 오른쪽: 골드·층 / 레벨·EXP
            var right = HudFrame(parent, "HUD Right", 1370, 12, Palette.Panel);
            _hud.Gold = UIKit.LabelAt(right, "", 0, 0, 190, 36, 26, Palette.Mustard, TextAnchor.MiddleLeft, FontStyle.Bold);
            _hud.Floor = UIKit.LabelAt(right, floorText, 190, 0, 210, 36, 22, Palette.Ink, TextAnchor.MiddleRight);
            _hud.Level = UIKit.LabelAt(right, "", 0, 40, 200, 32, 20, Palette.Ink);
            _hud.ExpFill = UIKit.Bar(right, 204, 52, 196, 8, new Color(0, 0, 0, 0.6f), Palette.Mustard);
            RefreshHud();
        }

        private void RefreshHud()
        {
            if (_hud == null || _run == null) return;
            var s = P.Stats;
            _hud.Hp.text = string.Format("HP {0} / {1}", Mathf.Max(0, P.Hp), s.MaxHp);
            _hud.Mp.text = string.Format("MP {0} / {1}", P.Mp, s.MaxMp);
            _hud.Gold.text = string.Format("골드 {0}", P.Gold);
            _hud.Level.text = string.Format("Lv {0} · EXP {1} / {2}", P.Level, P.Exp, P.ExpToNext);
            UIKit.SetBar(_hud.HpFill, (float)P.Hp / s.MaxHp);
            UIKit.SetBar(_hud.MpFill, (float)P.Mp / s.MaxMp);
            UIKit.SetBar(_hud.ExpFill, (float)P.Exp / P.ExpToNext);
        }

        private string FloorText(MapNode node)
        {
            if (node == null) return "1막 · 출발 전";
            return string.Format("1막 · {0}층 / {1}", node.Floor, Balance.Floors);
        }

        private void BagButton(Transform parent, bool canEquip, bool canSell, Action onClose)
        {
            UIKit.ButtonAt(parent, "가방", 1700, 204, 180, 64, () => ShowBag(canEquip, canSell, onClose), Palette.Wood, "ui_button", 28);
        }

        // ------------------------------------------------------------------ title / end

        private void ShowTitle()
        {
            var s = NewScreen("bg_title", Palette.Dark);
            if (ArtLibrary.Has("logo_title"))
                UIKit.PanelAt(s, "Logo", 360, 100, 1200, 460, Color.white, "logo_title", true).raycastTarget = false;
            else
            {
                UIKit.LabelAt(s, "죽음의 서커스", 360, 200, 1200, 180, 120, Palette.Mustard, TextAnchor.MiddleCenter, FontStyle.Bold);
                UIKit.LabelAt(s, "CIRCUS OF DEATH", 360, 370, 1200, 70, 44, Palette.Crimson, TextAnchor.MiddleCenter, FontStyle.Bold);
            }
            UIKit.PlateLabel(s, "빚에 팔려 온 기사, 오늘 밤도 무대에 오른다.", 570, 562, 780, 52, 30, Palette.Ink);
            UIKit.ButtonAt(s, "공연 시작", 760, 660, 400, 110, StartRun, Palette.Crimson, "ui_button", 40);
            UIKit.LabelAt(s, "프로토타입 v0.1 · 1막", 360, 980, 1200, 40, 22, Palette.Muted, TextAnchor.MiddleCenter);
        }

        private void StartRun()
        {
            _run = new RunState(Environment.TickCount);
            Toast("1막: 떠돌이 서커스. 맨 위 대결 공연까지 올라가자.", Palette.Ink, 2.6f);
            ShowMap();
        }

        private void ShowEnd(bool won, string reason)
        {
            var s = NewScreen(won ? "bg_end_win" : "bg_end_death", won ? new Color(0.12f, 0.1f, 0.05f) : new Color(0.1f, 0.02f, 0.03f));
            UIKit.Readable(UIKit.LabelAt(s, won ? "앙코르 없는 피날레" : "막이 내렸다", 360, 200, 1200, 140, 96,
                won ? Palette.Mustard : Palette.Crimson, TextAnchor.MiddleCenter, FontStyle.Bold), 3f);
            UIKit.PlateLabel(s, reason, 460, 362, 1000, 60, 34, Palette.Ink);
            int floor = _run.Current == null ? 0 : _run.Current.Floor;
            UIKit.PlateLabel(s, string.Format("도달: {0}층   ·   레벨 {1}   ·   소지 골드 {2}   ·   공연 성공 {3}회",
                floor, P.Level, P.Gold, _run.TablesCleared), 460, 446, 1000, 56, 28, Palette.Ink);
            UIKit.ButtonAt(s, "다시 공연하기", 760, 620, 400, 110, StartRun, Palette.Crimson, "ui_button", 36);
            UIKit.ButtonAt(s, "타이틀로", 810, 760, 300, 80, ShowTitle, Palette.Wood, "ui_button", 28);
        }
    }
}
