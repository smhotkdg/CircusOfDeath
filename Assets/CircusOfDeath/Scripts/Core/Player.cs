using System;
using System.Collections.Generic;

namespace CircusOfDeath.Core
{
    /// <summary>The knight: health, money, level, inventory and equipment.</summary>
    public class Player
    {
        public int Hp;
        public int Mp;
        public int Gold;
        public int Exp;
        public int Level;
        public int BonusMaxHp; // 레벨업·휴식으로 오른 최대 HP

        public int Head = -1;
        public int Amulet1 = -1;
        public int Amulet2 = -1;
        public int Gun = ItemDatabase.StarterRevolver;

        public readonly List<int> Inventory = new List<int>();

        public StatBlock Stats { get; private set; }

        public Player()
        {
            Gold = Balance.StartGold;
            Recalculate();
            Hp = Stats.MaxHp;
            Mp = Stats.MaxMp;
        }

        public bool IsDead { get { return Hp <= 0; } }

        /// <summary>원작: 필요 EXP = (10 + 레벨)^2</summary>
        public int ExpToNext { get { return (10 + Level) * (10 + Level); } }

        public void Recalculate()
        {
            var s = StatBlock.CreateBase();
            s.MaxHp += BonusMaxHp;
            foreach (int id in Equipped())
            {
                var def = ItemDatabase.Get(id);
                if (def != null && def.Apply != null) def.Apply(s);
            }
            s.Dodge = Clamp01(s.Dodge);
            s.Misfire = Clamp01(s.Misfire);
            s.PriceMult = Math.Max(0.2f, s.PriceMult);
            Stats = s;
            if (Hp > s.MaxHp) Hp = s.MaxHp;
            if (Mp > s.MaxMp) Mp = s.MaxMp;
        }

        private static float Clamp01(float v)
        {
            return v < 0f ? 0f : (v > 0.95f ? 0.95f : v);
        }

        public IEnumerable<int> Equipped()
        {
            if (Head >= 0) yield return Head;
            if (Amulet1 >= 0) yield return Amulet1;
            if (Amulet2 >= 0) yield return Amulet2;
            if (Gun >= 0) yield return Gun;
        }

        public bool Owns(int id)
        {
            if (Inventory.Contains(id)) return true;
            foreach (int e in Equipped()) if (e == id) return true;
            return false;
        }

        public bool InventoryFull { get { return Inventory.Count >= Balance.MaxInventory; } }

        /// <summary>Adds to inventory; returns false when the bag is full.</summary>
        public bool AddItem(int id)
        {
            if (InventoryFull) return false;
            Inventory.Add(id);
            return true;
        }

        public void Heal(int amount)
        {
            Hp = Math.Min(Stats.MaxHp, Hp + Math.Max(0, amount));
        }

        public void RestoreMp(int amount)
        {
            Mp = Math.Min(Stats.MaxMp, Mp + Math.Max(0, amount));
        }

        /// <summary>Returns the number of level-ups gained.</summary>
        public int AddExp(int amount)
        {
            Exp += Math.Max(0, amount);
            int gained = 0;
            while (Exp >= ExpToNext)
            {
                Exp -= ExpToNext;
                Level++;
                gained++;
                BonusMaxHp += Balance.LevelUpMaxHp;
                Recalculate();
                Heal(Balance.LevelUpMaxHp);
            }
            return gained;
        }

        /// <summary>Equip from inventory. The replaced item goes back to the bag.</summary>
        public bool Equip(int id)
        {
            var def = ItemDatabase.Get(id);
            if (def == null || !Inventory.Contains(id)) return false;
            Inventory.Remove(id);
            int replaced = -1;
            switch (def.Slot)
            {
                case ItemSlot.Head:
                    replaced = Head; Head = id; break;
                case ItemSlot.Gun:
                    replaced = Gun; Gun = id; break;
                default:
                    if (Amulet1 < 0) Amulet1 = id;
                    else if (Amulet2 < 0) Amulet2 = id;
                    else { replaced = Amulet1; Amulet1 = id; }
                    break;
            }
            if (replaced >= 0) Inventory.Add(replaced);
            Recalculate();
            return true;
        }

        /// <summary>Unequip into the bag. The gun cannot be removed in the prototype.</summary>
        public bool Unequip(ItemSlot slot, int amuletIndex = 0)
        {
            if (InventoryFull) return false;
            int id = -1;
            if (slot == ItemSlot.Head) { id = Head; Head = -1; }
            else if (slot == ItemSlot.Amulet && amuletIndex == 0) { id = Amulet1; Amulet1 = -1; }
            else if (slot == ItemSlot.Amulet) { id = Amulet2; Amulet2 = -1; }
            else return false;
            if (id < 0) return false;
            Inventory.Add(id);
            Recalculate();
            return true;
        }

        public int SellPrice(int id)
        {
            var def = ItemDatabase.Get(id);
            return def == null ? 0 : (int)Math.Floor(def.Price * Balance.SellRate);
        }

        public bool Sell(int id)
        {
            if (!Inventory.Contains(id)) return false;
            int price = SellPrice(id);
            if (price <= 0) return false;
            Inventory.Remove(id);
            Gold += price;
            return true;
        }
    }
}
