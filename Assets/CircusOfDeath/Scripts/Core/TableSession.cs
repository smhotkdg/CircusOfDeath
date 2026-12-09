using System;
using System.Collections.Generic;

namespace CircusOfDeath.Core
{
    /// <summary>엘리트·보스 테이블에 붙는 변형 규칙.</summary>
    public enum RuleCard
    {
        None,
        FullHouse,    // 만석: 최소 장전 +2
        Blindfold,    // 눈가리개: Insight 사용 불가
        HeavyTrigger, // 무거운 방아쇠: 치명타 피해 2배
        AlwaysSpin,   // 매번 회전: 격발마다 실린더가 다시 돈다
        Usury,        // 고리대금: 빈 격발 골드 2배, 맞으면 소지 골드 20% 잃음
    }

    public static class RuleCards
    {
        public static readonly RuleCard[] ElitePool =
        {
            RuleCard.FullHouse, RuleCard.Blindfold, RuleCard.HeavyTrigger, RuleCard.AlwaysSpin, RuleCard.Usury,
        };

        public static string Name(RuleCard rule)
        {
            switch (rule)
            {
                case RuleCard.FullHouse: return "만석";
                case RuleCard.Blindfold: return "눈가리개";
                case RuleCard.HeavyTrigger: return "무거운 방아쇠";
                case RuleCard.AlwaysSpin: return "매번 회전";
                case RuleCard.Usury: return "고리대금";
                default: return "";
            }
        }

        public static string Description(RuleCard rule)
        {
            switch (rule)
            {
                case RuleCard.FullHouse: return "최소 장전 +2";
                case RuleCard.Blindfold: return "Insight 사용 불가";
                case RuleCard.HeavyTrigger: return "치명타 피해 2배";
                case RuleCard.AlwaysSpin: return "격발마다 실린더가 다시 돈다";
                case RuleCard.Usury: return "빈 격발 골드 2배, 맞으면 소지 골드 20% 잃음";
                default: return "";
            }
        }
    }

    public class TableConfig
    {
        public int Floor;
        public int DamageLevel;
        public float CritChance;
        public int MinLoad;
        public int Goal;
        public bool IsElite;
        public float GoldMultiplier = 1f;
        public RuleCard Rule = RuleCard.None;

        public int BaseDamage { get { return Balance.BaseDamage + Balance.DamagePerLevel * DamageLevel; } }

        public int EffectiveMinLoad { get { return MinLoad + (Rule == RuleCard.FullHouse ? 2 : 0); } }
    }

    public enum ShotOutcome { Safe, Dodge, Misfire, Hit }

    public class ShotResult
    {
        public ShotOutcome Outcome;
        public int Damage;
        public bool Crit;
        public int Gold;
        public int Exp;
        public int HpRegen;
        public int MpRegen;
        public int LevelUps;
        public int DroppedItem = -1;
        public bool GoalReached;
        public bool EncoreLost;
        public bool Died;
        public int GoldLost;
        public int Combo;
    }

    /// <summary>Shared rules for what happens when a bullet goes off (원작 __shoot 순서).</summary>
    public static class ShotRules
    {
        /// <summary>회피 → 불발 → 피해(치명타 포함) 순서로 판정한다.</summary>
        public static ShotResult ResolveBullet(Player player, int baseDamage, float critChance, bool heavyTrigger, Rng rng)
        {
            var r = new ShotResult();
            var s = player.Stats;
            if (rng.Chance(s.Dodge)) { r.Outcome = ShotOutcome.Dodge; return r; }
            if (rng.Chance(s.Misfire)) { r.Outcome = ShotOutcome.Misfire; return r; }

            r.Outcome = ShotOutcome.Hit;
            float dmg = baseDamage;
            if (rng.Chance(critChance))
            {
                r.Crit = true;
                dmg += baseDamage * Balance.CritExtraMultiplier * (heavyTrigger ? 2f : 1f);
            }
            dmg = dmg * (1f + s.DamagePercent) + s.DamageMod;
            r.Damage = Math.Max(0, (int)Math.Round(dmg));
            player.Hp -= r.Damage;
            if (s.MpLossOnHit > 0) player.Mp = Math.Max(0, player.Mp - s.MpLossOnHit);
            r.Died = player.IsDead;
            return r;
        }

        /// <summary>빈 격발 회복 (원작 __after_shoot).</summary>
        public static void ApplySafeRegen(Player player, ShotResult r)
        {
            var s = player.Stats;
            int hp = s.HpRegenFlat + (int)Math.Floor(s.HpRegenPercent * s.MaxHp) + s.DominoHp;
            int mp = s.MpRegenFlat + (int)Math.Floor(s.MpRegenPercent * s.MaxMp) + s.DominoMp;
            int beforeHp = player.Hp, beforeMp = player.Mp;
            player.Heal(hp);
            player.RestoreMp(mp);
            r.HpRegen = player.Hp - beforeHp;
            r.MpRegen = player.Mp - beforeMp;
        }

        /// <summary>원작 골드 공식: (0.5 + c/2) x 10 x v x b (+ 폰 2c) x 배율</summary>
        public static int SafeGold(Player player, int combo, int bulletsLoaded, float extraMultiplier)
        {
            var s = player.Stats;
            float baseGold = (0.5f + combo / 2f) * Balance.GoldUnit * Balance.RewardValue * bulletsLoaded;
            if (s.Pawn) baseGold += 2f * combo;
            return (int)Math.Floor(baseGold * s.GoldMult * extraMultiplier);
        }

        /// <summary>원작 경험치 공식: (0.5 + c/2) x 20 x v x b x 배율</summary>
        public static int SafeExp(Player player, int combo, int bulletsLoaded, float extraMultiplier)
        {
            float exp = (0.5f + combo / 2f) * Balance.ExpUnit * Balance.RewardValue * bulletsLoaded;
            return (int)Math.Floor(exp * player.Stats.ExpMult * extraMultiplier);
        }

        public static int RollDrop(Player player, Rng rng)
        {
            if (player.InventoryFull || !rng.Chance(player.Stats.DropRate)) return -1;
            var pool = ItemDatabase.Pool(Rarity.Common).FindAll(i => !player.Owns(i.Id));
            if (pool.Count == 0) return -1;
            int id = rng.Pick(pool).Id;
            player.AddItem(id);
            return id;
        }
    }

    public enum TableEnd { None, BowOut, EncoreLost, Death }

    /// <summary>
    /// 일반·엘리트 테이블 한 판. 장전 → 닫고 돌리기 → 방아쇠를 반복하고,
    /// 목표(빈 격발 N번)를 채우면 '박수칠 때 퇴장' 또는 '앙코르'를 고른다.
    /// </summary>
    public class TableSession
    {
        public readonly TableConfig Config;
        public readonly Revolver Revolver;
        private readonly Player _player;
        private readonly Rng _rng;

        public int SafeShots { get; private set; }
        public int Combo { get; private set; }
        public bool InEncore { get; private set; }
        public bool AwaitingChoice { get; private set; }
        public float EncoreMultiplier { get; private set; }
        public int PendingGold { get; private set; }
        public int PendingExp { get; private set; }
        public int EarnedGold { get; private set; }
        public int EarnedExp { get; private set; }
        public bool InsightActive { get; private set; }
        public TableEnd End { get; private set; }
        public readonly List<int> Drops = new List<int>();

        public TableSession(TableConfig config, Player player, Rng rng)
        {
            Config = config;
            _player = player;
            _rng = rng;
            Revolver = new Revolver(player.Stats.Chambers);
        }

        public bool IsFinished { get { return End != TableEnd.None; } }

        public int RequiredLoad { get { return Math.Min(Revolver.ChamberCount - 1, Math.Max(1, Config.EffectiveMinLoad)); } }

        public bool CanToggle { get { return !IsFinished && !AwaitingChoice && !Revolver.IsClosed; } }

        public bool CanClose { get { return CanToggle && Revolver.LoadedCount >= RequiredLoad; } }

        public bool CanFire
        {
            get { return !IsFinished && !AwaitingChoice && Revolver.IsClosed && Revolver.IsSpun && Revolver.LoadedCount > 0; }
        }

        public bool CanReopen { get { return !IsFinished && !AwaitingChoice && Revolver.IsClosed; } }

        public bool ToggleChamber(int index)
        {
            return CanToggle && Revolver.Toggle(index);
        }

        public bool CloseAndSpin()
        {
            if (!CanClose) return false;
            Revolver.CloseAndSpin(_rng);
            InsightActive = false;
            return true;
        }

        public bool Reopen()
        {
            if (!CanReopen) return false;
            Revolver.Open();
            InsightActive = false;
            return true;
        }

        public bool CanUseInsight
        {
            get
            {
                return Config.Rule != RuleCard.Blindfold && CanFire && !InsightActive
                       && _player.Mp >= Balance.InsightCost;
            }
        }

        public bool UseInsight()
        {
            if (!CanUseInsight) return false;
            _player.Mp -= Balance.InsightCost;
            InsightActive = true;
            return true;
        }

        public ShotResult Fire()
        {
            if (!CanFire) return null;
            bool bullet = Revolver.Fire();
            InsightActive = false;
            ShotResult r;

            if (!bullet)
            {
                r = new ShotResult { Outcome = ShotOutcome.Safe };
                Combo++;
                SafeShots++;
                float mult = Config.GoldMultiplier * (Config.Rule == RuleCard.Usury ? 2f : 1f);
                int b = Revolver.LoadedCount;
                r.Gold = ShotRules.SafeGold(_player, Combo, b, mult);
                r.Exp = ShotRules.SafeExp(_player, Combo, b, 1f);
                if (InEncore)
                {
                    r.Gold = (int)Math.Floor(r.Gold * EncoreMultiplier);
                    r.Exp = (int)Math.Floor(r.Exp * EncoreMultiplier);
                    PendingGold += r.Gold;
                    PendingExp += r.Exp;
                    EncoreMultiplier *= Balance.EncoreStep;
                }
                else
                {
                    Bank(r.Gold, r.Exp, r);
                }
                ShotRules.ApplySafeRegen(_player, r);
                r.DroppedItem = ShotRules.RollDrop(_player, _rng);
                if (r.DroppedItem >= 0) Drops.Add(r.DroppedItem);
                if (!InEncore && SafeShots >= Config.Goal)
                {
                    r.GoalReached = true;
                    AwaitingChoice = true;
                }
            }
            else
            {
                r = ShotRules.ResolveBullet(_player, Config.BaseDamage, Config.CritChance,
                    Config.Rule == RuleCard.HeavyTrigger, _rng);
                if (r.Outcome == ShotOutcome.Hit)
                {
                    Combo = 0;
                    if (Config.Rule == RuleCard.Usury)
                    {
                        r.GoldLost = (int)Math.Floor(_player.Gold * 0.2f);
                        _player.Gold -= r.GoldLost;
                    }
                    if (r.Died)
                    {
                        End = TableEnd.Death;
                    }
                    else if (InEncore)
                    {
                        r.EncoreLost = true;
                        PendingGold = 0;
                        PendingExp = 0;
                        End = TableEnd.EncoreLost;
                    }
                }
            }

            if (Config.Rule == RuleCard.AlwaysSpin && !IsFinished) Revolver.Spin(_rng);
            r.Combo = Combo;
            return r;
        }

        private void Bank(int gold, int exp, ShotResult r)
        {
            _player.Gold += gold;
            EarnedGold += gold;
            EarnedExp += exp;
            int ups = _player.AddExp(exp);
            if (r != null) r.LevelUps += ups;
        }

        /// <summary>박수칠 때 퇴장: 앙코르로 모은 보상까지 받고 끝낸다.</summary>
        public int BowOut()
        {
            if (IsFinished) return 0;
            int levelUps = 0;
            if (PendingGold > 0 || PendingExp > 0)
            {
                _player.Gold += PendingGold;
                EarnedGold += PendingGold;
                EarnedExp += PendingExp;
                levelUps = _player.AddExp(PendingExp);
                PendingGold = 0;
                PendingExp = 0;
            }
            AwaitingChoice = false;
            End = TableEnd.BowOut;
            return levelUps;
        }

        /// <summary>앙코르: 계속 쏜다. 빈 격발 보상이 1.5배씩 오르지만 맞으면 앙코르 보상을 잃는다.</summary>
        public void Encore()
        {
            if (!AwaitingChoice) return;
            AwaitingChoice = false;
            InEncore = true;
            EncoreMultiplier = Balance.EncoreFirstMultiplier;
        }
    }
}
