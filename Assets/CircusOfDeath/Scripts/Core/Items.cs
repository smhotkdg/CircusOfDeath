using System;
using System.Collections.Generic;

namespace CircusOfDeath.Core
{
    public enum ItemSlot { Head, Amulet, Gun }

    public enum Rarity { Starter, Common, Rare, Legendary, Cursed }

    /// <summary>Stats recalculated from base values + equipment.</summary>
    public class StatBlock
    {
        public int MaxHp;
        public int MaxMp;
        public float Dodge;          // 회피: 총알이 나가도 피함
        public float Misfire;        // 불발: 총알이 터지지 않음
        public int DamageMod;        // 피해 보정 (음수 = 감소)
        public float DamagePercent;  // 피해 % 보정 (frog helmet)
        public int HpRegenFlat;      // 빈 격발마다
        public float HpRegenPercent; // 빈 격발마다 최대 HP 비율
        public int MpRegenFlat;
        public float MpRegenPercent;
        public float GoldMult;
        public float ExpMult;
        public float DropRate;
        public float PriceMult;
        public int Chambers;
        public bool Pawn;
        public int DominoHp;
        public int DominoMp;
        public int MpLossOnHit;

        public static StatBlock CreateBase()
        {
            return new StatBlock
            {
                MaxHp = Balance.BaseMaxHp,
                MaxMp = Balance.BaseMaxMp,
                HpRegenFlat = Balance.BaseHpRegenPerSafe,
                MpRegenFlat = Balance.BaseMpRegenPerSafe,
                GoldMult = 1f,
                ExpMult = 1f,
                PriceMult = 1f,
                Chambers = 6,
            };
        }
    }

    public class ItemDef
    {
        public int Id;
        public string Name;
        public string EnglishName;
        public ItemSlot Slot;
        public Rarity Rarity;
        public int Price;
        public string Description;
        public Action<StatBlock> Apply;

        /// <summary>Art file name under Resources/Art, e.g. item_06.</summary>
        public string ArtKey { get { return "item_" + Id.ToString("00"); } }
    }

    /// <summary>
    /// Prototype item set: 원작 44종 중 일반·희귀 등급(+시작 리볼버).
    /// 원작에서 설명과 코드가 어긋난 아이템은 설명문 기준으로 고쳐 넣었다.
    /// </summary>
    public static class ItemDatabase
    {
        public const int StarterRevolver = 40;

        private static readonly Dictionary<int, ItemDef> _items = new Dictionary<int, ItemDef>();

        public static IEnumerable<ItemDef> All { get { return _items.Values; } }

        static ItemDatabase()
        {
            // ---- Head ----
            Add(1, "맥주통 투구", "beer keg", ItemSlot.Head, Rarity.Common, 100, "피해 -25", s => s.DamageMod -= 25);
            Add(2, "양동이 투구", "bucket", ItemSlot.Head, Rarity.Common, 175, "피해 -50", s => s.DamageMod -= 50);
            Add(3, "캠프 냄비", "camp pot", ItemSlot.Head, Rarity.Rare, 250, "피해 -75", s => s.DamageMod -= 75);
            Add(4, "성당 종", "cathedral bell", ItemSlot.Head, Rarity.Rare, 275, "피해 -90, 맞으면 MP -10", s => { s.DamageMod -= 90; s.MpLossOnHit += 10; });
            Add(5, "어항", "fish tank", ItemSlot.Head, Rarity.Rare, 155, "피해 -1, 회피 +15%", s => { s.DamageMod -= 1; s.Dodge += 0.15f; });
            Add(6, "우샨카", "ushanka", ItemSlot.Head, Rarity.Common, 110, "최대 HP +75", s => s.MaxHp += 75);
            Add(7, "사제 모자", "priest hat", ItemSlot.Head, Rarity.Rare, 125, "빈 격발마다 최대 HP 5% 회복", s => s.HpRegenPercent += 0.05f);
            Add(8, "점성술사 모자", "astrologist hat", ItemSlot.Head, Rarity.Common, 160, "최대 MP +15", s => s.MaxMp += 15);
            Add(9, "월계관", "crown of laurel", ItemSlot.Head, Rarity.Common, 200, "빈 격발마다 최대 MP 8% 회복", s => s.MpRegenPercent += 0.08f);
            Add(10, "광대 모자", "fool hat", ItemSlot.Head, Rarity.Rare, 300, "회피 +25%", s => s.Dodge += 0.25f);
            Add(11, "주교 모자", "bishop hat", ItemSlot.Head, Rarity.Rare, 333, "골드 +25%", s => s.GoldMult += 0.25f);
            Add(12, "학생 모자", "students hat", ItemSlot.Head, Rarity.Rare, 350, "경험치 +30%", s => s.ExpMult += 0.3f);
            Add(14, "사무라이 투구", "samurai helm", ItemSlot.Head, Rarity.Rare, 290, "피해 -80, 회피 +10%", s => { s.DamageMod -= 80; s.Dodge += 0.1f; });
            Add(15, "정복자 투구", "conquistador helm", ItemSlot.Head, Rarity.Rare, 220, "피해 -60, 최대 HP +100", s => { s.DamageMod -= 60; s.MaxHp += 100; });
            Add(16, "모노마흐 모자", "monomacha cap", ItemSlot.Head, Rarity.Rare, 240, "최대 HP +150", s => s.MaxHp += 150);
            Add(18, "호박", "pumpkin", ItemSlot.Head, Rarity.Rare, 140, "빈 격발마다 최대 HP 9% 회복, 회피 +10%", s => { s.HpRegenPercent += 0.09f; s.Dodge += 0.1f; });

            // ---- Amulet ----
            Add(19, "쥐 발", "rat paw", ItemSlot.Amulet, Rarity.Common, 110, "회피 +10%", s => s.Dodge += 0.1f);
            Add(20, "여섯 잎 클로버", "6-leaf clover", ItemSlot.Amulet, Rarity.Rare, 200, "불발 +15%", s => s.Misfire += 0.15f);
            Add(22, "최악의 손가락", "finger of the worst hand", ItemSlot.Amulet, Rarity.Rare, 205, "불발 +25%", s => s.Misfire += 0.25f);
            Add(23, "조개 목걸이", "necklace of shells", ItemSlot.Amulet, Rarity.Rare, 165, "최대 HP +50, 불발 +5%, 회피 +5%", s => { s.MaxHp += 50; s.Misfire += 0.05f; s.Dodge += 0.05f; });
            Add(24, "성서", "holy book", ItemSlot.Amulet, Rarity.Rare, 230, "빈 격발마다 최대 HP 12% 회복, 최대 MP +20", s => { s.HpRegenPercent += 0.12f; s.MaxMp += 20; });
            Add(28, "돼지 저금통", "piggy bank", ItemSlot.Amulet, Rarity.Rare, 170, "상점 가격 -20%, 최대 HP +30, 회피 -10%", s => { s.PriceMult -= 0.2f; s.MaxHp += 30; s.Dodge -= 0.1f; });
            Add(31, "자석 안경", "magnet glasses", ItemSlot.Amulet, Rarity.Common, 60, "빈 격발마다 아이템 드롭 +10%", s => s.DropRate += 0.1f);
            Add(34, "폰", "pawn", ItemSlot.Amulet, Rarity.Common, 100, "빈 격발 골드 +2 x 관객 열기", s => s.Pawn = true);
            Add(36, "아더 스톤", "adder stone", ItemSlot.Amulet, Rarity.Common, 60, "최대 HP +50", s => s.MaxHp += 50);
            Add(37, "오마모리", "omamori", ItemSlot.Amulet, Rarity.Common, 80, "최대 MP +10", s => s.MaxMp += 10);
            Add(38, "도미노 두 개", "two dominoes", ItemSlot.Amulet, Rarity.Rare, 245, "빈 격발마다 HP +66, MP +11", s => { s.DominoHp += 66; s.DominoMp += 11; });
            Add(39, "스카랍 골무", "scarab thimble", ItemSlot.Amulet, Rarity.Common, 130, "피해 -30", s => s.DamageMod -= 30);

            // ---- Gun ----
            Add(40, "리볼버", "revolver", ItemSlot.Gun, Rarity.Starter, 100, "약실 6칸", s => s.Chambers = 6);
            Add(41, "큰 리볼버", "bigger revolver", ItemSlot.Gun, Rarity.Common, 200, "약실 7칸", s => s.Chambers = 7);
            Add(42, "긴 리볼버", "long revolver", ItemSlot.Gun, Rarity.Rare, 300, "약실 8칸", s => s.Chambers = 8);
            Add(43, "거대 리볼버", "large revolver", ItemSlot.Gun, Rarity.Rare, 400, "약실 9칸", s => s.Chambers = 9);
        }

        private static void Add(int id, string name, string english, ItemSlot slot, Rarity rarity, int price, string desc, Action<StatBlock> apply)
        {
            _items[id] = new ItemDef
            {
                Id = id, Name = name, EnglishName = english, Slot = slot, Rarity = rarity,
                Price = price, Description = desc, Apply = apply,
            };
        }

        public static ItemDef Get(int id)
        {
            ItemDef def;
            return _items.TryGetValue(id, out def) ? def : null;
        }

        public static List<ItemDef> Pool(Rarity rarity)
        {
            var list = new List<ItemDef>();
            foreach (var item in _items.Values)
                if (item.Rarity == rarity) list.Add(item);
            return list;
        }

        public static string RarityName(Rarity rarity)
        {
            switch (rarity)
            {
                case Rarity.Starter: return "시작";
                case Rarity.Common: return "일반";
                case Rarity.Rare: return "희귀";
                case Rarity.Legendary: return "전설";
                default: return "저주";
            }
        }

        public static string SlotName(ItemSlot slot)
        {
            switch (slot)
            {
                case ItemSlot.Head: return "머리";
                case ItemSlot.Amulet: return "장신구";
                default: return "총";
            }
        }
    }
}
