using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CircusOfDeath.UI
{
    /// <summary>
    /// 애니메이션 프레임을 Resources/Art 에서 읽는다. 두 가지 방식을 지원한다.
    ///  1) 낱장: key_0.png, key_1.png, key_2.png ... (번호가 끊기는 곳까지)
    ///  2) 한 장짜리 시트: key.png 를 비율에 따라 자동으로 자른다.
    ///     - 정사각형(1:1)  → 2x2 격자, 4프레임
    ///     - 가로 3:2       → 3x2 격자, 6프레임
    ///     - 가로로 긴 띠   → 4x1, 4프레임
    ///     읽는 순서는 왼쪽 위 → 오른쪽 → 다음 줄.
    /// 없으면 null 을 돌려주고, 호출하는 쪽은 정지 이미지로 대신한다.
    /// </summary>
    public static class AnimLibrary
    {
        private static readonly Dictionary<string, Sprite[]> Cache = new Dictionary<string, Sprite[]>();

        public static Sprite[] Get(string key)
        {
            Sprite[] frames;
            if (Cache.TryGetValue(key, out frames)) return frames;

            var list = new List<Sprite>();
            for (int i = 0; i < 64; i++)
            {
                var s = ArtLibrary.Get(key + "_" + i);
                if (s == null) break;
                list.Add(s);
            }
            if (list.Count == 0)
            {
                var tex = Resources.Load<Texture2D>("Art/" + key);
                if (tex != null) list.AddRange(SliceGrid(tex));
            }
            frames = list.Count > 0 ? list.ToArray() : null;
            Cache[key] = frames;
            return frames;
        }

        public static void ClearCache() { Cache.Clear(); }

        private static List<Sprite> SliceGrid(Texture2D tex)
        {
            float ratio = (float)tex.width / tex.height;
            int cols, rows;
            if (ratio > 2.5f) { cols = 4; rows = 1; }
            else if (ratio > 1.25f) { cols = 3; rows = 2; }
            else { cols = 2; rows = 2; }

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
}
