using System.Collections.Generic;
using CircusOfDeath.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CircusOfDeath.UI
{
    public partial class GameController
    {
        private MapNode _selectedNode;
        private RectTransform _mapInfo;

        private static float NodeX(MapNode n) { return 960f + (n.Column - 2) * 200f; }

        private static float NodeY(MapNode n) { return 1000f - (n.Floor - 1) * 92f; }

        private static Color NodeColor(NodeType type)
        {
            switch (type)
            {
                case NodeType.Show: return new Color(0.38f, 0.30f, 0.27f);
                case NodeType.Elite: return Palette.Crimson;
                case NodeType.Shop: return Palette.Teal;
                case NodeType.Rest: return new Color(0.30f, 0.40f, 0.24f);
                case NodeType.Treasure: return Palette.Mustard;
                default: return new Color(0.45f, 0.06f, 0.12f);
            }
        }

        private void ShowMap()
        {
            var s = NewScreen("bg_map", new Color(0.06f, 0.07f, 0.10f));
            BuildHud(s, FloorText(_run.Current));
            BagButton(s, true, false, ShowMap);
            UIKit.Readable(UIKit.LabelAt(s, "떠돌이 서커스 · 다음 천막을 고르세요", 560, 40, 800, 60, 34, Palette.Ink, TextAnchor.MiddleCenter, FontStyle.Bold));

            var available = _run.AvailableNodes();

            // 길(선) 먼저
            var edgeLayer = UIKit.Stretch(UIKit.Rect("Edges", s));
            foreach (var n in _run.Map)
            {
                foreach (var m in n.Next)
                {
                    bool travelled = n.Visited && m.Visited;
                    bool open = n == _run.Current && available.Contains(m);
                    var color = travelled ? Palette.Mustard : (open ? Palette.Ink : new Color(1f, 1f, 1f, 0.18f));
                    UIKit.Line(edgeLayer, new Vector2(NodeX(n), NodeY(n)), new Vector2(NodeX(m), NodeY(m)), travelled ? 6f : 3f, color);
                }
            }

            // 노드
            foreach (var n in _run.Map)
            {
                var node = n;
                bool isBoss = node.Type == NodeType.Boss;
                float w = isBoss ? 230f : 150f, h = isBoss ? 84f : 62f;
                bool canGo = available.Contains(node);
                var btn = UIKit.Button(s, "", () => SelectNode(node), NodeColor(node.Type), MapNode.ArtKey(node.Type), 22);
                UIKit.PlaceCenter((RectTransform)btn.transform, NodeX(node), NodeY(node), w, h);
                var img = (Image)btn.targetGraphic;
                if (img.sprite != null) img.preserveAspect = true;
                // 아이콘 그림이 있으면 글자는 빼고(정보는 오른쪽 패널), 없으면 종류 이름을 쓴다.
                UIKit.SetButtonText(btn, img.sprite != null ? "" : (isBoss ? "대결 공연\n<size=16>슬픈 광대</size>" : MapNode.TypeName(node.Type)));
                btn.interactable = true; // 정보는 어디서나 볼 수 있고, 입장은 갈 수 있는 칸만
                if (node.Visited)
                {
                    img.color = img.sprite != null ? new Color(1f, 1f, 1f, 0.45f) : NodeColor(node.Type) * 0.55f;
                }
                else if (!canGo)
                {
                    var c = img.color; c.a = 0.55f; img.color = c;
                }
                if (canGo)
                {
                    UIKit.AddOutline(img, Palette.Mustard, 4f);
                    btn.gameObject.AddComponent<Pulse>().Amount = 0.05f;
                }
                if (node == _run.Current)
                    UIKit.AddOutline(img, Palette.Ink, 5f);
            }

            // 범례
            // ui_panel 틀은 9-slice 라 모서리 전구가 늘 같은 자리: UIKit.PanelPad 만큼 안쪽에 쓴다.
            const float legendW = 460f, pad = UIKit.PanelPad;
            var legend = UIKit.PanelAt(s, "Legend", 40, 230, legendW, 440, Palette.Panel, "ui_panel");
            legend.raycastTarget = false;
            UIKit.LabelAt(legend.transform, "읽는 법", pad, 32, legendW - pad * 2, 44, 28, Palette.Mustard, TextAnchor.MiddleLeft, FontStyle.Bold);
            string[] lines =
            {
                "아래 1층에서 위 10층으로 오른다",
                "노란 테두리 = 지금 갈 수 있는 칸",
                "공연: 빈 격발 3번이면 성공",
                "위험한 묘기: 4번 + 규칙 카드",
                "5층 보물, 9층 분장실은 고정",
                "칸을 누르면 오른쪽에 정보가 뜬다",
            };
            for (int i = 0; i < lines.Length; i++)
                UIKit.LabelAt(legend.transform, lines[i], pad, 84 + i * 52, legendW - pad * 2, 44, 22, Palette.Ink);

            _mapInfo = UIKit.PanelAt(s, "Info", 1440, 285, MapInfoW, MapInfoH, Palette.Panel, "ui_panel").rectTransform;
            _selectedNode = null;
            if (available.Count > 0) SelectNode(available[0]);
        }

        private const float MapInfoW = 440f, MapInfoH = 560f;

        private void SelectNode(MapNode node)
        {
            const float pad = UIKit.PanelPad, inner = MapInfoW - UIKit.PanelPad * 2;
            _selectedNode = node;
            for (int i = _mapInfo.childCount - 1; i >= 0; i--) Destroy(_mapInfo.GetChild(i).gameObject);

            bool canGo = _run.AvailableNodes().Contains(node);
            // 종류 색을 밝게 섞어 붉은 천 위에서도 읽히게 한다.
            var titleColor = Color.Lerp(NodeColor(node.Type), Palette.Ink, 0.55f);
            UIKit.Readable(UIKit.LabelAt(_mapInfo, MapNode.TypeName(node.Type), pad, 36, inner, 52, 36, titleColor, TextAnchor.MiddleLeft, FontStyle.Bold));
            UIKit.LabelAt(_mapInfo, node.Floor + "층", pad, 88, inner, 34, 24, Palette.Muted);

            string body;
            switch (node.Type)
            {
                case NodeType.Show:
                case NodeType.Elite:
                {
                    var cfg = _run.ConfigFor(node);
                    body = string.Format("피해 {0} (레벨 {1})\n치명타 {2:0}%\n최소 장전 {3}발\n목표: 빈 격발 {4}번",
                        cfg.BaseDamage, cfg.DamageLevel, cfg.CritChance * 100f, cfg.EffectiveMinLoad, cfg.Goal);
                    if (cfg.Rule != RuleCard.None)
                        body += string.Format("\n\n<color=#E0A030>규칙: {0}</color>\n{1}", RuleCards.Name(cfg.Rule), RuleCards.Description(cfg.Rule));
                    if (cfg.IsElite) body += "\n\n보상: 골드 1.5배, 희귀 아이템";
                    break;
                }
                case NodeType.Shop: body = "장비와 회복 토닉을 판다.\n가방의 물건을 25% 값에 팔 수도 있다."; break;
                case NodeType.Rest: body = string.Format("둘 중 하나를 고른다.\n· 휴식: HP {0:0}% 회복\n· 연습: 최대 HP +{1}", Balance.RestHealPercent * 100f, Balance.RestMaxHpBonus); break;
                case NodeType.Treasure: body = "희귀 아이템 3개 중\n1개를 고른다."; break;
                default:
                    body = string.Format("슬픈 광대와 대결 공연\n광대 HP {0}\n\n<color=#E0A030>규칙: 광대가 몰래 장전한다</color>\n한 총을 번갈아 자기에게 쏜다.\n내 차례에 MP {1}로 한 번 다시 돌릴 수 있다.",
                        Balance.ClownHp, Balance.DuelRespinCost);
                    break;
            }
            UIKit.LabelAt(_mapInfo, body, pad, 128, inner, 300, 23, Palette.Ink, TextAnchor.UpperLeft);

            var enter = UIKit.ButtonAt(_mapInfo, canGo ? "입장" : (node.Visited ? "지나온 칸" : "아직 갈 수 없음"), pad, MapInfoH - pad - 66, inner, 66,
                () => EnterNode(node), canGo ? Palette.Crimson : Palette.Wood, "ui_button", 32);
            enter.interactable = canGo;
        }

        private void EnterNode(MapNode node)
        {
            if (!_run.Enter(node)) return;
            switch (node.Type)
            {
                case NodeType.Show:
                case NodeType.Elite:
                    ShowTable(node);
                    break;
                case NodeType.Shop:
                    ShowShop();
                    break;
                case NodeType.Rest:
                    ShowRest();
                    break;
                case NodeType.Treasure:
                    ShowReward("보물 트렁크", "낡은 트렁크 속에서 물건이 나왔다.", Rarity.Rare);
                    break;
                default:
                    ShowDuel();
                    break;
            }
        }
    }
}
