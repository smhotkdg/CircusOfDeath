using System.Collections.Generic;

namespace CircusOfDeath.Core
{
    public enum NodeType { Show, Elite, Shop, Rest, Treasure, Boss }

    public class MapNode
    {
        public int Id;
        public int Floor;   // 1..10
        public int Column;  // 0..4
        public NodeType Type;
        public RuleCard Rule = RuleCard.None;
        public bool Visited;
        public readonly List<MapNode> Next = new List<MapNode>();
        public readonly List<MapNode> Prev = new List<MapNode>();

        public static string TypeName(NodeType type)
        {
            switch (type)
            {
                case NodeType.Show: return "공연";
                case NodeType.Elite: return "위험한 묘기";
                case NodeType.Shop: return "상인 마차";
                case NodeType.Rest: return "분장실";
                case NodeType.Treasure: return "보물 트렁크";
                default: return "대결 공연";
            }
        }

        public static string ArtKey(NodeType type)
        {
            switch (type)
            {
                case NodeType.Show: return "icon_node_show";
                case NodeType.Elite: return "icon_node_elite";
                case NodeType.Shop: return "icon_node_shop";
                case NodeType.Rest: return "icon_node_rest";
                case NodeType.Treasure: return "icon_node_treasure";
                default: return "icon_node_boss";
            }
        }
    }

    /// <summary>
    /// 1막 지도: 10층 x 5열. 1층 공연, 5층 보물, 9층 분장실(휴식), 10층 보스 고정.
    /// 길은 위층의 같은 열 또는 바로 옆 열로만 이어지고, 모두 보스로 모인다.
    /// </summary>
    public static class MapGenerator
    {
        public static List<MapNode> Generate(Rng rng)
        {
            for (int attempt = 0; attempt < 100; attempt++)
            {
                var nodes = TryGenerate(rng);
                if (HasPathWithoutElite(nodes)) return nodes;
            }
            return TryGenerate(rng);
        }

        private static List<MapNode> TryGenerate(Rng rng)
        {
            int floors = Balance.Floors, cols = Balance.Columns;
            var grid = new MapNode[floors + 1, cols];
            var nodes = new List<MapNode>();
            int nextId = 0;

            // 시작 열 3~4개
            var startCols = new List<int>();
            for (int c = 0; c < cols; c++) startCols.Add(c);
            rng.Shuffle(startCols);
            int startCount = rng.Range(3, 5);
            startCols = startCols.GetRange(0, startCount);

            for (int p = 0; p < Balance.MapPaths; p++)
            {
                int col = startCols[p % startCount];
                for (int f = 1; f < floors; f++)
                {
                    MapNode node = GetOrCreate(grid, nodes, f, col, ref nextId);
                    if (f == floors - 1) break;
                    int nextCol = col + rng.Range(-1, 2);
                    if (nextCol < 0) nextCol = 0;
                    if (nextCol >= cols) nextCol = cols - 1;
                    // 길끼리 교차하지 않게: 대각선 이동이 반대 대각선과 겹치면 직진
                    if (nextCol != col && Crosses(grid, f, col, nextCol)) nextCol = col;
                    MapNode next = GetOrCreate(grid, nodes, f + 1, nextCol, ref nextId);
                    Link(node, next);
                    col = nextCol;
                }
            }

            var boss = new MapNode { Id = nextId++, Floor = floors, Column = cols / 2, Type = NodeType.Boss };
            nodes.Add(boss);
            foreach (var n in nodes)
                if (n.Floor == floors - 1) Link(n, boss);

            AssignTypes(nodes, rng);
            return nodes;
        }

        private static MapNode GetOrCreate(MapNode[,] grid, List<MapNode> nodes, int floor, int col, ref int nextId)
        {
            if (grid[floor, col] == null)
            {
                grid[floor, col] = new MapNode { Id = nextId++, Floor = floor, Column = col };
                nodes.Add(grid[floor, col]);
            }
            return grid[floor, col];
        }

        private static bool Crosses(MapNode[,] grid, int floor, int fromCol, int toCol)
        {
            var neighbour = grid[floor, toCol];
            if (neighbour == null) return false;
            foreach (var n in neighbour.Next)
                if (n.Column == fromCol) return true;
            return false;
        }

        private static void Link(MapNode a, MapNode b)
        {
            if (!a.Next.Contains(b)) a.Next.Add(b);
            if (!b.Prev.Contains(a)) b.Prev.Add(a);
        }

        private static bool IsRestricted(NodeType t)
        {
            return t == NodeType.Elite || t == NodeType.Shop || t == NodeType.Rest;
        }

        private static void AssignTypes(List<MapNode> nodes, Rng rng)
        {
            nodes.Sort((a, b) => a.Floor != b.Floor ? a.Floor.CompareTo(b.Floor) : a.Column.CompareTo(b.Column));
            var assigned = new HashSet<MapNode>();
            foreach (var node in nodes)
            {
                assigned.Add(node);
                if (node.Floor == 1) { node.Type = NodeType.Show; continue; }
                if (node.Floor == 5) { node.Type = NodeType.Treasure; continue; }
                if (node.Floor == Balance.Floors - 1) { node.Type = NodeType.Rest; continue; }
                if (node.Floor == Balance.Floors) { node.Type = NodeType.Boss; continue; }

                NodeType chosen = NodeType.Show;
                for (int tries = 0; tries < 30; tries++)
                {
                    NodeType candidate = RollType(node.Floor, rng);
                    if (IsRestricted(candidate))
                    {
                        bool parentRestricted = false;
                        foreach (var p in node.Prev) if (IsRestricted(p.Type)) parentRestricted = true;
                        if (parentRestricted) continue;
                    }
                    // 같은 부모에서 갈라지는 형제와 종류가 다르게
                    bool sameAsSibling = false;
                    foreach (var p in node.Prev)
                        foreach (var sib in p.Next)
                            if (sib != node && assigned.Contains(sib) && sib.Type == candidate)
                                sameAsSibling = true;
                    if (sameAsSibling && tries < 25) continue;
                    chosen = candidate;
                    break;
                }
                node.Type = chosen;
                if (chosen == NodeType.Elite) node.Rule = rng.Pick(RuleCards.ElitePool);
            }
        }

        // 공연 60, 엘리트 15(4층~), 분장실 12(4층~, 8층 제외), 상점 13(3층~)
        private static NodeType RollType(int floor, Rng rng)
        {
            var bag = new List<NodeType>();
            for (int i = 0; i < 60; i++) bag.Add(NodeType.Show);
            if (floor >= 4) for (int i = 0; i < 15; i++) bag.Add(NodeType.Elite);
            if (floor >= 4 && floor != Balance.Floors - 2) for (int i = 0; i < 12; i++) bag.Add(NodeType.Rest);
            if (floor >= 3) for (int i = 0; i < 13; i++) bag.Add(NodeType.Shop);
            return rng.Pick(bag);
        }

        private static bool HasPathWithoutElite(List<MapNode> nodes)
        {
            foreach (var start in nodes)
                if (start.Floor == 1 && Reach(start)) return true;
            return false;
        }

        private static bool Reach(MapNode node)
        {
            if (node.Type == NodeType.Elite) return false;
            if (node.Type == NodeType.Boss) return true;
            foreach (var n in node.Next) if (Reach(n)) return true;
            return false;
        }
    }
}
