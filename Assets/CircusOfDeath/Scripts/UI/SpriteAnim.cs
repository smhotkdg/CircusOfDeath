using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CircusOfDeath.UI
{
    /// <summary>
    /// 애니메이션 프레임을 Resources/Art 에서 읽어 이어 붙인다.
    ///  - key.png, key_1.png, key_2.png ... 순서로 있는 만큼 읽는다 (예: 8프레임 시트 2장 = 16프레임).
    ///  - 각 이미지는 비율로 격자를 판단해 자른다. 읽는 순서는 왼쪽 위 → 오른쪽 → 다음 줄.
    ///      가로 3:2 (1536x1024)   → 4열 x 2행 = 8프레임  (권장)
    ///      정사각형 (1024x1024)   → 2열 x 2행 = 4프레임
    ///      아주 긴 가로 띠 (4:1+) → 4열 x 1행 = 4프레임
    ///      세로 이미지            → 낱장 1프레임 (key_1.png, key_2.png ... 낱장도 됨)
    /// 없으면 null 을 돌려주고, 호출하는 쪽은 정지 이미지로 대신한다.
    /// </summary>
    public static class AnimLibrary
    {
        public const int MaxParts = 16;

        private static readonly Dictionary<string, Sprite[]> Cache = new Dictionary<string, Sprite[]>();

        public static Sprite[] Get(string key)
        {
            Sprite[] frames;
            if (Cache.TryGetValue(key, out frames)) return frames;

            var list = new List<Sprite>();
            var first = Resources.Load<Texture2D>("Art/" + key);
            if (first != null) list.AddRange(Slice(first));
            for (int i = 0; i <= MaxParts; i++)
            {
                var tex = Resources.Load<Texture2D>("Art/" + key + "_" + i);
                if (tex == null)
                {
                    if (i == 0) continue; // _0 은 없어도 된다 (_1부터 시작)
                    break;
                }
                list.AddRange(Slice(tex));
            }
            frames = list.Count > 0 ? list.ToArray() : null;
            Cache[key] = frames;
            return frames;
        }

        public static void ClearCache() { Cache.Clear(); }

        private static List<Sprite> Slice(Texture2D tex)
        {
            float ratio = (float)tex.width / tex.height;
            int cols, rows;
            if (ratio > 2.5f) { cols = 4; rows = 1; }
            else if (ratio > 1.25f) { cols = 4; rows = 2; }
            else if (ratio >= 0.95f) { cols = 2; rows = 2; }
            else { cols = 1; rows = 1; }

            int w = tex.width / cols, h = tex.height / rows;
            var result = new List<Sprite>();
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    result.Add(Sprite.Create(tex, new Rect(c * w, (rows - 1 - r) * h, w, h), new Vector2(0.5f, 0.5f), 100f));
            return result;
        }
    }

    /// <summary>Image 위에서 프레임을 넘기는 아주 단순한 애니메이터 (Time.timeScale 무시).</summary>
    public class SpriteAnimator : MonoBehaviour
    {
        private Image _image;
        private Sprite[] _frames;
        private float _fps;
        private bool _loop;
        private float _time;
        private bool _playing;
        private Action _onDone;

        public bool IsPlaying { get { return _playing; } }

        public void Play(Sprite[] frames, float fps, bool loop, Action onDone = null)
        {
            if (_image == null) _image = GetComponent<Image>();
            _frames = frames;
            _fps = Mathf.Max(1f, fps);
            _loop = loop;
            _onDone = onDone;
            _time = 0f;
            _playing = frames != null && frames.Length > 0;
            if (!_playing) return;
            _image.sprite = frames[0];
            _image.color = Color.white;
            _image.preserveAspect = true;
        }

        public void Stop()
        {
            _playing = false;
            _onDone = null;
        }

        private void Update()
        {
            if (!_playing) return;
            _time += Time.unscaledDeltaTime;
            int index = (int)(_time * _fps);
            if (index >= _frames.Length)
            {
                if (_loop)
                {
                    index %= _frames.Length;
                }
                else
                {
                    _image.sprite = _frames[_frames.Length - 1];
                    _playing = false;
                    var done = _onDone;
                    _onDone = null;
                    if (done != null) done();
                    return;
                }
            }
            _image.sprite = _frames[index];
        }
    }

    /// <summary>긴장 연출: Amount(0~1)만큼 이미지를 미세하게 떨리게 한다. 원래 위치는 처음 켜질 때 기억.</summary>
    public class Tremble : MonoBehaviour
    {
        public float Amount;
        public float MaxPixels = 6f;
        private RectTransform _rt;
        private Vector2 _origin;
        private bool _hasOrigin;

        private void LateUpdate()
        {
            if (_rt == null) _rt = transform as RectTransform;
            if (_rt == null) return;
            if (!_hasOrigin) { _origin = _rt.anchoredPosition; _hasOrigin = true; }
            if (Amount <= 0.001f) { _rt.anchoredPosition = _origin; return; }
            float px = MaxPixels * Amount;
            _rt.anchoredPosition = _origin + new Vector2(UnityEngine.Random.Range(-px, px), UnityEngine.Random.Range(-px * 0.5f, px * 0.5f));
        }
    }
}
