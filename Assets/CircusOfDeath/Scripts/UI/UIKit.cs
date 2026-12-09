using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CircusOfDeath.UI
{
    /// <summary>죽음의 서커스 기본 색. 아트가 없을 때 대신 칠하는 색이기도 하다.</summary>
    public static class Palette
    {
        public static readonly Color Crimson = new Color(0.62f, 0.13f, 0.16f);
        public static readonly Color Mustard = new Color(0.85f, 0.65f, 0.20f);
        public static readonly Color Teal = new Color(0.16f, 0.42f, 0.42f);
        public static readonly Color Ink = new Color(0.96f, 0.92f, 0.84f);
        public static readonly Color Muted = new Color(0.70f, 0.64f, 0.58f);
        public static readonly Color Dark = new Color(0.07f, 0.05f, 0.06f);
        public static readonly Color Panel = new Color(0.16f, 0.11f, 0.12f, 0.92f);
        public static readonly Color Wood = new Color(0.36f, 0.22f, 0.14f);
        public static readonly Color Good = new Color(0.36f, 0.62f, 0.34f);
        public static readonly Color Shadow = new Color(0f, 0f, 0f, 0.72f);
        /// <summary>크림색 종이(ui_ticket) 위에 쓰는 글자색.</summary>
        public static readonly Color PaperInk = new Color(0.2f, 0.11f, 0.08f);
        public static readonly Color PaperMuted = new Color(0.36f, 0.25f, 0.19f);
        /// <summary>밝은 배경 그림 위 글자에 두르는 외곽선 색.</summary>
        public static readonly Color TextOutline = new Color(0f, 0f, 0f, 0.85f);
        /// <summary>복잡한 배경 위 글자 밑에 까는 반투명 띠.</summary>
        public static readonly Color TextPlate = new Color(0f, 0f, 0f, 0.55f);
    }

    /// <summary>
    /// Loads art from Resources/Art by file name (no extension).
    /// Works whether the PNG is imported as Sprite or as Texture.
    /// Missing art returns null so the caller can draw a coloured placeholder.
    /// </summary>
    public static class ArtLibrary
    {
        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        public static Sprite Get(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;
            Sprite sprite;
            if (Cache.TryGetValue(key, out sprite)) return sprite;
            sprite = Resources.Load<Sprite>("Art/" + key);
            if (sprite == null)
            {
                var tex = Resources.Load<Texture2D>("Art/" + key);
                if (tex != null)
                    sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
            }
            Cache[key] = sprite;
            return sprite;
        }

        public static bool Has(string key) { return Get(key) != null; }

        private static readonly Dictionary<string, Sprite> Derived = new Dictionary<string, Sprite>();

        /// <summary>
        /// 9-slice 용 스프라이트. border 는 그림 크기에 대한 비율(0~0.5).
        /// (가져올 때 2의 거듭제곱으로 늘어난 텍스처여도 같은 자리를 자르도록 비율로 받는다.)
        /// Image.type = Sliced 로 쓰면 틀 크기가 패널 크기와 상관없이 일정하다.
        /// </summary>
        public static Sprite GetSliced(string key, float borderFraction)
        {
            string id = key + "#sliced" + borderFraction;
            Sprite sprite;
            if (Derived.TryGetValue(id, out sprite)) return sprite;
            var src = Get(key);
            if (src != null)
            {
                float bx = Mathf.Round(src.rect.width * borderFraction), by = Mathf.Round(src.rect.height * borderFraction);
                sprite = Sprite.Create(src.texture, src.rect, new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(bx, by, bx, by));
            }
            Derived[id] = sprite;
            return sprite;
        }

        /// <summary>그림의 일부만 쓰는 스프라이트. 좌표는 그림 크기에 대한 비율(0~1), 왼쪽 위 기준.</summary>
        public static Sprite GetCropped(string key, float x, float yTop, float w, float h)
        {
            string id = string.Format("{0}#crop{1},{2},{3},{4}", key, x, yTop, w, h);
            Sprite sprite;
            if (Derived.TryGetValue(id, out sprite)) return sprite;
            var src = Get(key);
            if (src != null)
            {
                var r = src.rect;
                // 정수 픽셀로 맞추고 FullRect 로 만든다 (소수 rect + Tight 메시는 비어 보일 수 있다).
                var rect = new UnityEngine.Rect(
                    Mathf.Round(r.x + r.width * x), Mathf.Round(r.y + r.height * (1f - yTop - h)),
                    Mathf.Round(r.width * w), Mathf.Round(r.height * h));
                sprite = Sprite.Create(src.texture, rect, new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
            }
            Derived[id] = sprite;
            return sprite;
        }

        public static void ClearCache() { Cache.Clear(); Derived.Clear(); }
    }

    /// <summary>Small helpers to build uGUI from code on a 1920x1080 stage (top-left origin, y down).</summary>
    public static class UIKit
    {
        private static Font _font;

        /// <summary>
        /// Resources/Fonts/MainFont(.ttf/.otf) 가 있으면 그것을 쓰고,
        /// 없으면 OS의 한글 폰트, 그래도 없으면 Unity 기본 폰트를 쓴다.
        /// </summary>
        public static Font Font
        {
            get
            {
                if (_font == null) _font = LoadFont();
                return _font;
            }
        }

        private static Font LoadFont()
        {
            var f = Resources.Load<Font>("Fonts/MainFont");
            if (f != null) return f;
            try
            {
                f = Font.CreateDynamicFontFromOSFont(new[] { "Malgun Gothic", "Apple SD Gothic Neo", "AppleGothic", "Noto Sans CJK KR", "NanumGothic", "Arial" }, 32);
                if (f != null) return f;
            }
            catch (Exception) { }
            foreach (var name in new[] { "LegacyRuntime.ttf", "Arial.ttf" })
            {
                try
                {
                    f = Resources.GetBuiltinResource<Font>(name);
                    if (f != null) return f;
                }
                catch (Exception) { }
            }
            return null;
        }

        public static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        /// <summary>Place by top-left corner in stage pixels.</summary>
        public static RectTransform Place(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = new Vector2(w, h);
            return rt;
        }

        /// <summary>Place by centre point in stage pixels.</summary>
        public static RectTransform PlaceCenter(RectTransform rt, float cx, float cy, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(cx, -cy);
            rt.sizeDelta = new Vector2(w, h);
            return rt;
        }

        public static RectTransform Stretch(RectTransform rt, float inset = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(inset, inset);
            rt.offsetMax = new Vector2(-inset, -inset);
            return rt;
        }

        /// <summary>Uses the art if it exists, otherwise a flat colour.</summary>
        /// <summary>ui_panel 의 틀(모서리 전구 포함) 두께: 그림 크기의 14%.</summary>
        public const float PanelBorder = 0.14f;
        /// <summary>ui_panel 틀을 화면에 그릴 두께(무대 px). 원본 800px 그림의 절반 크기.</summary>
        public const float PanelBorderOnStage = 56f;
        /// <summary>ui_panel 안쪽에 글자를 둘 때 지켜야 할 여백(무대 px). 모서리 전구를 피한다.</summary>
        public const float PanelPad = 58f;

        public static void ApplyArt(Image img, string artKey, Color fallback, bool preserveAspect = false)
        {
            var sprite = ArtLibrary.Get(artKey);
            if (sprite != null && artKey == "ui_panel")
            {
                // 틀이 패널 크기에 따라 늘어나지 않도록 9-slice 로 그린다.
                img.sprite = ArtLibrary.GetSliced(artKey, PanelBorder);
                img.type = Image.Type.Sliced;
                // 텍스처 크기와 상관없이 틀 두께가 PanelBorderOnStage 가 되도록
                img.pixelsPerUnitMultiplier = sprite.rect.width * PanelBorder / PanelBorderOnStage;
                img.color = Color.white;
                img.preserveAspect = false;
            }
            else if (sprite != null)
            {
                img.sprite = sprite;
                img.type = Image.Type.Simple;
                img.color = Color.white;
                img.preserveAspect = preserveAspect;
            }
            else
            {
                img.sprite = null;
                img.color = fallback;
            }
        }

        public static Image Panel(Transform parent, string name, Color color, string artKey = null, bool preserveAspect = false)
        {
            var rt = Rect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            ApplyArt(img, artKey, color, preserveAspect);
            return img;
        }

        public static Image PanelAt(Transform parent, string name, float x, float y, float w, float h, Color color, string artKey = null, bool preserveAspect = false)
        {
            var img = Panel(parent, name, color, artKey, preserveAspect);
            Place(img.rectTransform, x, y, w, h);
            return img;
        }

        /// <summary>
        /// A picture slot: shows the art, or a coloured box with a caption
        /// (the art file name) so it is obvious which image is still missing.
        /// </summary>
        public static Image ArtSlot(Transform parent, string artKey, float x, float y, float w, float h, Color fallback, string caption)
        {
            var img = PanelAt(parent, artKey, x, y, w, h, fallback, artKey, true);
            if (!ArtLibrary.Has(artKey))
            {
                var t = Label(img.transform, caption + "\n<size=18>" + artKey + ".png</size>", 28, Palette.Ink);
                Stretch(t.rectTransform, 8);
            }
            img.raycastTarget = false;
            return img;
        }

        public static Text Label(Transform parent, string text, int size, Color color,
            TextAnchor anchor = TextAnchor.MiddleCenter, FontStyle style = FontStyle.Normal)
        {
            var rt = Rect("Label", parent);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = Font;
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = anchor;
            t.fontStyle = style;
            t.supportRichText = true;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return t;
        }

        public static Text LabelAt(Transform parent, string text, float x, float y, float w, float h, int size, Color color,
            TextAnchor anchor = TextAnchor.MiddleLeft, FontStyle style = FontStyle.Normal)
        {
            var t = Label(parent, text, size, color, anchor, style);
            Place(t.rectTransform, x, y, w, h);
            return t;
        }

        public static Button Button(Transform parent, string label, Action onClick, Color color,
            string artKey = "ui_button", int fontSize = 30)
        {
            var img = Panel(parent, "Button " + label, color, artKey);
            var btn = img.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            var colors = btn.colors;
            colors.highlightedColor = new Color(1f, 0.95f, 0.85f);
            colors.pressedColor = new Color(0.8f, 0.75f, 0.7f);
            colors.disabledColor = new Color(0.45f, 0.45f, 0.45f, 0.6f);
            btn.colors = colors;
            if (onClick != null) btn.onClick.AddListener(() => onClick());
            var txt = Label(img.transform, label, fontSize, Palette.Ink);
            Stretch(txt.rectTransform, 6);
            return btn;
        }

        public static Button ButtonAt(Transform parent, string label, float x, float y, float w, float h, Action onClick,
            Color color, string artKey = "ui_button", int fontSize = 30)
        {
            var b = Button(parent, label, onClick, color, artKey, fontSize);
            Place((RectTransform)b.transform, x, y, w, h);
            return b;
        }

        public static void SetButtonText(Button b, string text)
        {
            var t = b.GetComponentInChildren<Text>();
            if (t != null) t.text = text;
        }

        /// <summary>Horizontal bar. Returns the fill rect; set its value with SetBar.</summary>
        public static RectTransform Bar(Transform parent, float x, float y, float w, float h, Color back, Color fill)
        {
            var bg = PanelAt(parent, "Bar", x, y, w, h, back);
            bg.raycastTarget = false;
            var f = Panel(bg.transform, "Fill", fill);
            f.raycastTarget = false;
            var rt = f.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = new Vector2(1f, 1f);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            return rt;
        }

        public static void SetBar(RectTransform fill, float value)
        {
            fill.anchorMax = new Vector2(Mathf.Clamp01(value), 1f);
        }

        /// <summary>A straight line between two stage points.</summary>
        public static Image Line(Transform parent, Vector2 a, Vector2 b, float thickness, Color color)
        {
            var img = Panel(parent, "Line", color);
            img.raycastTarget = false;
            var rt = img.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 0.5f);
            rt.anchoredPosition = new Vector2(a.x, -a.y);
            var dir = new Vector2(b.x - a.x, -(b.y - a.y));
            rt.sizeDelta = new Vector2(dir.magnitude, thickness);
            rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
            return img;
        }

        private static Sprite _circle;

        /// <summary>코드로 만든 둥근 스프라이트 (그림이 없을 때 실린더·약실 대신 쓴다).</summary>
        public static Sprite Circle
        {
            get
            {
                if (_circle != null) return _circle;
                const int n = 128;
                var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
                var px = new Color32[n * n];
                float r = n / 2f - 1f;
                for (int y = 0; y < n; y++)
                    for (int x = 0; x < n; x++)
                    {
                        float dx = x + 0.5f - n / 2f, dy = y + 0.5f - n / 2f;
                        float a = Mathf.Clamp01(r - Mathf.Sqrt(dx * dx + dy * dy));
                        px[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255f));
                    }
                tex.SetPixels32(px);
                tex.Apply();
                _circle = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f);
                return _circle;
            }
        }

        /// <summary>그림이 있으면 그림, 없으면 지정한 색의 원.</summary>
        public static void ApplyArtOrCircle(Image img, string artKey, Color fallback)
        {
            ApplyArt(img, artKey, fallback, true);
            if (img.sprite == null)
            {
                img.sprite = Circle;
                img.color = fallback;
                img.preserveAspect = true;
            }
        }

        public static Outline AddOutline(Graphic g, Color color, float size = 3f)
        {
            var o = g.gameObject.AddComponent<Outline>();
            o.effectColor = color;
            o.effectDistance = new Vector2(size, -size);
            return o;
        }

        /// <summary>밝거나 복잡한 배경 그림 위에서도 읽히도록 글자에 검은 외곽선을 두른다.</summary>
        public static Text Readable(Text t, float size = 2f)
        {
            var o = t.gameObject.AddComponent<Outline>();
            o.effectColor = Palette.TextOutline;
            o.effectDistance = new Vector2(size, -size);
            return t;
        }

        /// <summary>반투명 띠 위에 글자를 얹는다 (복잡한 배경 그림 위 짧은 안내문).</summary>
        public static Text PlateLabel(Transform parent, string text, float x, float y, float w, float h, int size, Color color,
            TextAnchor anchor = TextAnchor.MiddleCenter, FontStyle style = FontStyle.Normal)
        {
            var plate = PanelAt(parent, "Plate", x, y, w, h, Palette.TextPlate);
            plate.raycastTarget = false;
            var t = Label(plate.transform, text, size, color, anchor, style);
            Stretch(t.rectTransform, 4);
            return t;
        }

        /// <summary>
        /// 틀 그림 안쪽의 글자 영역. 비율(0~1)로 왼·위·오른·아래 여백을 주면
        /// 그 안을 (0,0) 기준으로 쓰는 빈 RectTransform 을 만든다.
        /// </summary>
        public static RectTransform Inner(Transform frame, float frameW, float frameH, float left, float top, float right, float bottom)
        {
            var rt = Rect("Inner", frame);
            Place(rt, frameW * left, frameH * top, frameW * (1f - left - right), frameH * (1f - top - bottom));
            return rt;
        }
    }

    /// <summary>Scales the 1920x1080 stage to fit the screen (letterbox).</summary>
    public class StageFitter : MonoBehaviour
    {
        public Vector2 DesignSize = new Vector2(1920f, 1080f);

        private void LateUpdate()
        {
            var parent = transform.parent as RectTransform;
            if (parent == null) return;
            var size = parent.rect.size;
            float s = Mathf.Min(size.x / DesignSize.x, size.y / DesignSize.y);
            transform.localScale = new Vector3(s, s, 1f);
        }
    }

    /// <summary>Gentle scale pulse for things the player can act on.</summary>
    public class Pulse : MonoBehaviour
    {
        public float Amount = 0.06f;
        public float Speed = 3f;

        private void Update()
        {
            float s = 1f + Mathf.Sin(Time.unscaledTime * Speed) * Amount;
            transform.localScale = new Vector3(s, s, 1f);
        }
    }

    /// <summary>
    /// 방아쇠 버튼: 끝까지 누르고 있어야 발사된다. 중간에 손을 떼면 취소.
    /// </summary>
    public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public float HoldSeconds = 0.9f;
        public bool Interactable = true;
        public Action OnComplete;
        public Action<float> OnProgress;

        private bool _holding;
        private float _time;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!Interactable) return;
            _holding = true;
            _time = 0f;
        }

        public void OnPointerUp(PointerEventData eventData) { Cancel(); }

        public void OnPointerExit(PointerEventData eventData) { Cancel(); }

        private void Cancel()
        {
            if (!_holding) return;
            _holding = false;
            _time = 0f;
            if (OnProgress != null) OnProgress(0f);
        }

        private void Update()
        {
            if (!_holding) return;
            if (!Interactable) { Cancel(); return; }
            _time += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(_time / HoldSeconds);
            if (OnProgress != null) OnProgress(p);
            if (p >= 1f)
            {
                _holding = false;
                _time = 0f;
                // 발사를 먼저 알리고 게이지를 비운다 (조준 자세가 결과까지 이어지도록).
                if (OnComplete != null) OnComplete();
                if (OnProgress != null) OnProgress(0f);
            }
        }
    }
}
