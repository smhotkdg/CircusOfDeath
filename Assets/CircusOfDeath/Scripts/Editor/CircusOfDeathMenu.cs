using CircusOfDeath.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace CircusOfDeath.EditorTools
{
    /// <summary>
    /// 에디터 메뉴 "CircusOfDeath".
    /// - Create Main Scene: Main 씬을 만들고 빌드 설정에 등록
    /// - Debug/*: 플레이 중 특정 화면으로 이동, 기사 동작 확인, 전체 스크린샷
    /// Claude Code는 Unity MCP의 메뉴 실행 도구로 이 항목들을 부를 수 있다.
    /// </summary>
    public static class CircusOfDeathMenu
    {
        public const string ScenePath = "Assets/CircusOfDeath/Scenes/Main.unity";
        public const string ScreenshotFolder = "Screenshots";

        [MenuItem("CircusOfDeath/Create Main Scene", false, 0)]
        public static void CreateMainScene()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("[CircusOfDeath] 플레이를 멈춘 뒤 실행하세요.");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (!AssetDatabase.IsValidFolder("Assets/CircusOfDeath/Scenes"))
                AssetDatabase.CreateFolder("Assets/CircusOfDeath", "Scenes");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera");
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.orthographic = true;
            camGo.tag = "MainCamera";

            new GameObject("CircusOfDeath").AddComponent<GameController>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.Refresh();
            Debug.Log("[CircusOfDeath] Main 씬을 만들고 빌드 설정에 등록했습니다: " + ScenePath);
        }

        [MenuItem("CircusOfDeath/Open Main Scene", false, 1)]
        public static void OpenMainScene()
        {
            if (EditorApplication.isPlaying) return;
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(ScenePath);
        }

        [MenuItem("CircusOfDeath/Reload Art Cache", false, 2)]
        public static void ReloadArt()
        {
            ArtLibrary.ClearCache();
            AnimLibrary.ClearCache();
            Debug.Log("[CircusOfDeath] 아트 캐시를 비웠습니다. 다음에 그리는 화면부터 새 이미지를 씁니다.");
        }

        // ---------------------------------------------------------------- debug (play mode)

        private static GameController Game()
        {
            if (!EditorApplication.isPlaying)
            {
                Debug.LogWarning("[CircusOfDeath] 플레이 중에만 동작합니다.");
                return null;
            }
#if UNITY_2023_1_OR_NEWER
            var game = Object.FindAnyObjectByType<GameController>();
#else
            var game = Object.FindObjectOfType<GameController>();
#endif
            if (game == null) Debug.LogWarning("[CircusOfDeath] GameController를 찾지 못했습니다.");
            return game;
        }

        private static void Go(string screen)
        {
            var game = Game();
            if (game != null) game.DebugGoto(screen);
        }

        private static void Pose(string pose)
        {
            var game = Game();
            if (game != null) game.DebugKnightPose(pose);
        }

        [MenuItem("CircusOfDeath/Debug/Capture All Screens", false, 100)]
        public static void CaptureAll()
        {
            var game = Game();
            if (game != null) game.DebugCaptureAll(ScreenshotFolder);
        }

        [MenuItem("CircusOfDeath/Debug/Capture Knight Poses", false, 101)]
        public static void CapturePoses()
        {
            var game = Game();
            if (game != null) game.DebugCapturePoses(ScreenshotFolder);
        }

        [MenuItem("CircusOfDeath/Debug/Screen: Title", false, 200)] public static void GoTitle() { Go("title"); }
        [MenuItem("CircusOfDeath/Debug/Screen: Map", false, 201)] public static void GoMap() { Go("map"); }
        [MenuItem("CircusOfDeath/Debug/Screen: Table (Loading)", false, 202)] public static void GoTable() { Go("table"); }
        [MenuItem("CircusOfDeath/Debug/Screen: Table (Ready)", false, 203)] public static void GoTableReady() { Go("table_ready"); }
        [MenuItem("CircusOfDeath/Debug/Screen: Elite", false, 204)] public static void GoElite() { Go("elite"); }
        [MenuItem("CircusOfDeath/Debug/Screen: Goal Choice", false, 205)] public static void GoGoal() { Go("goal"); }
        [MenuItem("CircusOfDeath/Debug/Screen: Duel", false, 206)] public static void GoDuel() { Go("duel"); }
        [MenuItem("CircusOfDeath/Debug/Screen: Reward", false, 207)] public static void GoReward() { Go("reward"); }
        [MenuItem("CircusOfDeath/Debug/Screen: Shop", false, 208)] public static void GoShop() { Go("shop"); }
        [MenuItem("CircusOfDeath/Debug/Screen: Rest", false, 209)] public static void GoRest() { Go("rest"); }
        [MenuItem("CircusOfDeath/Debug/Screen: Bag", false, 210)] public static void GoBag() { Go("bag"); }
        [MenuItem("CircusOfDeath/Debug/Screen: Win", false, 211)] public static void GoWin() { Go("win"); }
        [MenuItem("CircusOfDeath/Debug/Screen: Lose", false, 212)] public static void GoLose() { Go("lose"); }

        [MenuItem("CircusOfDeath/Debug/Knight: Idle", false, 300)] public static void PoseIdle() { Pose("idle"); }
        [MenuItem("CircusOfDeath/Debug/Knight: Load", false, 301)] public static void PoseLoad() { Pose("load"); }
        [MenuItem("CircusOfDeath/Debug/Knight: Aim", false, 302)] public static void PoseAim() { Pose("aim"); }
        [MenuItem("CircusOfDeath/Debug/Knight: Hit", false, 303)] public static void PoseHit() { Pose("hit"); }
        [MenuItem("CircusOfDeath/Debug/Knight: Success", false, 304)] public static void PoseSuccess() { Pose("success"); }
    }
}
