using System.Collections;
using CircusOfDeath.Core;
using UnityEngine;

namespace CircusOfDeath.UI
{
    /// <summary>
    /// 개발용: 아무 화면으로 바로 이동하고, 모든 화면을 스크린샷으로 남긴다.
    /// 에디터 메뉴 CircusOfDeath/Debug 와 Claude Code(Unity MCP)가 이 함수를 부른다.
    /// </summary>
    public partial class GameController
    {
        public static readonly string[] DebugScreens =
        {
            "title", "map", "table", "table_ready", "elite", "goal", "duel", "reward", "shop", "rest", "bag", "win", "lose",
        };

        private void EnsureDebugRun()
        {
            if (_run == null) _run = new RunState(12345);
        }

        private MapNode FirstNode(NodeType type)
        {
            foreach (var n in _run.Map) if (n.Type == type) return n;
            return null;
        }

        private void GiveDebugItems()
        {
            int[] ids = { 2, 19, 36, 6, 41, 24, 11, 5 };
            foreach (int id in ids)
                if (!P.Owns(id) && !P.InventoryFull) P.AddItem(id);
            if (P.Gold < 500) P.Gold = 500;
        }

        /// <summary>화면 이름(DebugScreens 중 하나)으로 바로 이동.</summary>
        public void DebugGoto(string screen)
        {
            EnsureDebugRun();
            switch (screen)
            {
                case "title": ShowTitle(); break;
                case "map": ShowMap(); break;
                case "table": ShowTable(FirstNode(NodeType.Show)); break;
                case "table_ready":
                    ShowTable(FirstNode(NodeType.Show));
                    _table.ToggleChamber(0);
                    _table.ToggleChamber(3);
                    _table.CloseAndSpin();
                    SetCylinderAngle(_table.Revolver.Current * ChamberStep);
                    SetMessage("준비 완료. 방아쇠를 끝까지 누르세요.");
                    RefreshTable();
                    break;
                case "elite":
                    ShowTable(FirstNode(NodeType.Elite) ?? FirstNode(NodeType.Show));
                    break;
                case "goal":
                    ShowTable(FirstNode(NodeType.Show));
                    OpenGoalChoice();
                    break;
                case "duel": ShowDuel(); break;
                case "reward": ShowReward("공연 보상", "이번 공연: 골드 +120 · EXP +240", Rarity.Common); break;
                case "shop":
                    GiveDebugItems();
                    _run.RollShop();
                    ShowShop();
                    break;
                case "rest": ShowRest(); break;
                case "bag":
                    GiveDebugItems();
                    ShowMap();
                    ShowBag(true, false, ShowMap);
                    break;
                case "win": ShowEnd(true, "슬픈 광대를 무대에서 끌어내렸다! 1막 클리어."); break;
                case "lose": ShowEnd(false, "3층 공연에서 쓰러졌다."); break;
                default: Debug.LogWarning("[CircusOfDeath] 알 수 없는 화면: " + screen); break;
            }
        }

        /// <summary>테이블·대결 화면에서 기사 동작을 바로 확인 (idle, load, aim, hit, success).</summary>
        public void DebugKnightPose(string pose)
        {
            if (_knight == null) { Debug.LogWarning("[CircusOfDeath] 테이블 화면에서만 동작합니다."); return; }
            switch (pose)
            {
                case "load": SetKnight(KnightPose.Load, true); break;
                case "aim": SetKnight(KnightPose.Aim, true); break;
                case "hit": SetKnight(KnightPose.Aim, true); SetKnight(KnightPose.Hit, true); break;   // 총이 날아가는 연출까지 보이게
                case "success": SetKnight(KnightPose.Aim, true); SetKnight(KnightPose.Success, true); break;
                default: SetKnight(KnightPose.Idle, true); break;
            }
        }

        /// <summary>기사 동작만 빠르게 캡처: folder/pose_*.png (총 위치 맞출 때).</summary>
        public void DebugCapturePoses(string folder)
        {
            var runner = new GameObject("CaptureRunner").AddComponent<DebugCaptureRunner>();
            runner.Begin(this, folder, true);
        }

        /// <summary>모든 화면을 차례로 띄우며 folder/NN_name.png 로 저장 (프로젝트 폴더 기준).</summary>
        public void DebugCaptureAll(string folder)
        {
            var runner = new GameObject("CaptureRunner").AddComponent<DebugCaptureRunner>();
            runner.Begin(this, folder);
        }
    }

    /// <summary>
    /// 화면을 바꿀 때 GameController 의 코루틴이 모두 멈추므로,
    /// 캡처 순서는 별도 오브젝트에서 돌린다.
    /// </summary>
    public class DebugCaptureRunner : MonoBehaviour
{
        public void Begin(GameController game, string folder, bool posesOnly = false)
        {
            StartCoroutine(Run(game, folder, posesOnly));
        }

        private IEnumerator Run(GameController game, string folder, bool posesOnly)
        {
            System.IO.Directory.CreateDirectory(folder);
            for (int i = 0; !posesOnly && i < GameController.DebugScreens.Length; i++)
            {
                game.DebugGoto(GameController.DebugScreens[i]);
                yield return new WaitForSecondsRealtime(0.6f);
                string path = System.IO.Path.Combine(folder, string.Format("{0:00}_{1}.png", i + 1, GameController.DebugScreens[i]));
                ScreenCapture.CaptureScreenshot(path);
                yield return new WaitForSecondsRealtime(0.4f);
            }
            string[] poses = { "idle", "load", "aim", "hit", "success" };
            game.DebugGoto("table_ready");
            yield return new WaitForSecondsRealtime(0.5f);
            foreach (var pose in poses)
            {
                game.DebugKnightPose(pose);
                // 피격·안도는 총이 움직이기 시작한 순간을 찍는다
                yield return new WaitForSecondsRealtime(pose == "hit" || pose == "success" ? 0.15f : 0.25f);
                ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(folder, "pose_" + pose + ".png"));
                yield return new WaitForSecondsRealtime(0.4f);
            }
            Debug.Log("[CircusOfDeath] 스크린샷 저장 완료: " + System.IO.Path.GetFullPath(folder));
            Destroy(gameObject);
        }
    }
}
