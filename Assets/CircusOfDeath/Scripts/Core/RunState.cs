using System.Collections.Generic;

namespace CircusOfDeath.Core
{
    public class ShopOffer
    {
        public int ItemId; // -1 = 회복 토닉
        public int Price;
        public bool Sold;
    }

    /// <summary>한 판(런)의 전체 상태: 기사, 지도, 현재 위치, 상점.</summary>
    public class RunState
    {
        public readonly Rng Rng;
        public readonly Player Player = new Player();
        public readonly List<MapNode> Map;
        public MapNode Current { get; private set; }
        public readonly List<ShopOffer> ShopOffers = new List<ShopOffer>();
        public int TablesCleared;
        public int ShotsFired;

        public RunState(int seed)
        {
            Rng = new Rng(seed);
            Map = MapGenerator.Generate(Rng);
        }

        public List<MapNode> AvailableNodes()
        {
            if (Current == null) return Map.FindAll(n => n.Floor == 1);
            return new List<MapNode>(Current.Next);
        }

        public bool Enter(MapNode node)
        {
            if (!AvailableNodes().Contains(node)) return false;
            Current = node;
            node.Visited = true;
            if (node.Type == NodeType.Shop) RollShop();
            return true;
        }

        public TableConfig ConfigFor(MapNode node)
        {
            var cfg = new TableConfig
            {
                Floor = node.Floor,
                DamageLevel = Balance.DamageLevelForFloor(node.Floor),
                CritChance = Balance.CritForFloor(node.Floor),
                MinLoad = Balance.MinLoadForFloor(node.Floor),
                Goal = Balance.ShowGoal,
            };
            if (node.Type == NodeType.Elite)
            {
                cfg.IsElite = true;
                cfg.DamageLevel += 1;
                cfg.CritChance += 0.1f;
                cfg.Goal = Balance.EliteGoal;
                cfg.GoldMultiplier = Balance.EliteGoldMultiplier;
                cfg.Rule = node.Rule;
            }
            return cfg;
        }

        public TableSession StartTable(MapNode node)
        {
            return new TableSession(ConfigFor(node), Player, Rng);
        }

        public DuelSession StartDuel()
        {
            return new DuelSession(Player, Rng);
        }

        /// <summary>보상 3개 중 1개: 가지지 않은 아이템에서 뽑는다.</summary>
        public List<int> RollRewards(Rarity rarity, int count)
        {
            var pool = ItemDatabase.Pool(rarity).FindAll(i => !Player.Owns(i.Id));
            if (pool.Count < count)
            {
                var other = ItemDatabase.Pool(rarity == Rarity.Rare ? Rarity.Common : Rarity.Rare)
                    .FindAll(i => !Player.Owns(i.Id));
                pool.AddRange(other);
            }
            Rng.Shuffle(pool);
            var result = new List<int>();
            for (int i = 0; i < pool.Count && result.Count < count; i++) result.Add(pool[i].Id);
            return result;
        }

        public bool TakeReward(int itemId)
        {
            return Player.AddItem(itemId);
        }

        public void RollShop()
        {
            ShopOffers.Clear();
            var pool = new List<ItemDef>();
            pool.AddRange(ItemDatabase.Pool(Rarity.Common).FindAll(i => !Player.Owns(i.Id)));
            pool.AddRange(ItemDatabase.Pool(Rarity.Rare).FindAll(i => !Player.Owns(i.Id)));
            Rng.Shuffle(pool);
            for (int i = 0; i < pool.Count && ShopOffers.Count < 4; i++)
                ShopOffers.Add(new ShopOffer { ItemId = pool[i].Id, Price = PriceOf(pool[i].Price) });
            ShopOffers.Add(new ShopOffer { ItemId = -1, Price = PriceOf(Balance.TonicPrice) });
        }

        public int PriceOf(int basePrice)
        {
            return (int)System.Math.Ceiling(basePrice * Player.Stats.PriceMult);
        }

        public bool CanBuy(ShopOffer offer)
        {
            if (offer.Sold || Player.Gold < offer.Price) return false;
            if (offer.ItemId >= 0 && Player.InventoryFull) return false;
            if (offer.ItemId < 0 && Player.Hp >= Player.Stats.MaxHp) return false;
            return true;
        }

        public bool Buy(ShopOffer offer)
        {
            if (!CanBuy(offer)) return false;
            Player.Gold -= offer.Price;
            if (offer.ItemId >= 0) Player.AddItem(offer.ItemId);
            else Player.Heal(Balance.TonicHeal);
            offer.Sold = offer.ItemId >= 0;
            return true;
        }

        public bool Reroll()
        {
            if (Player.Gold < Balance.ShopRerollCost) return false;
            Player.Gold -= Balance.ShopRerollCost;
            RollShop();
            return true;
        }

        public void RestHeal()
        {
            Player.Heal((int)(Player.Stats.MaxHp * Balance.RestHealPercent));
        }

        public void RestTrain()
        {
            Player.BonusMaxHp += Balance.RestMaxHpBonus;
            Player.Recalculate();
            Player.Heal(Balance.RestMaxHpBonus);
        }

        public bool HealSpell()
        {
            if (Player.Mp < Balance.HealCost || Player.Hp >= Player.Stats.MaxHp) return false;
            Player.Mp -= Balance.HealCost;
            Player.Heal(Balance.HealAmount);
            return true;
        }
    }
}
