using UnityEngine;

namespace CircusOfDeath.UI
{
    /// <summary>
    /// 아무 씬에서나 Play를 누르면 게임이 뜨도록 자동으로 GameController를 만든다.
    /// 씬에 GameController가 이미 있으면 아무것도 하지 않는다.
    /// 자동 시작을 끄려면 AutoBoot를 false로 바꾼다.
    /// </summary>
    public static class GameBootstrap
    {
        public static bool AutoBoot = true;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (!AutoBoot) return;
#if UNITY_2023_1_OR_NEWER
            if (Object.FindFirstObjectByType<GameController>() != null) return;
#else
            if (Object.FindObjectOfType<GameController>() != null) return;
#endif
            var go = new GameObject("CircusOfDeath");
            go.AddComponent<GameController>();
        }
    }
}
