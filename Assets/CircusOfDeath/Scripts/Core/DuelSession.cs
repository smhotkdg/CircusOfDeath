using System;

namespace CircusOfDeath.Core
{
    public enum DuelTurn { Player, Dealer }

    public enum DuelEnd { None, Won, Lost }

    public class DealerShot
    {
        public bool Bullet;
        public int Damage;
        public bool Crit;
        public bool Reloaded;
        public int ReloadCount;
    }

    /// <summary>
    /// 보스 대결 공연 (1막: 슬픈 광대).
    /// 광대가 몰래 장전하고, 기사와 광대가 한 총을 번갈아 자기에게 쏜다.
    /// 기사는 자기 차례에 MP를 써서 실린더를 한 번 다시 돌릴 수 있다.
    /// </summary>
    public class DuelSession
    {
        public readonly Revolver Revolver;
        public readonly int DamageLevel;
        public readonly float CritChance;
        public int DealerHp { get; private set; }
        public readonly int DealerMaxHp;
        public DuelTurn Turn { get; private set; }
        public DuelEnd End { get; private set; }
        public int Combo { get; private set; }
        public bool RespinUsed { get; private set; }
        public bool InsightActive { get; private set; }
        public int LastLoadCount { get; private set; }
        public int EarnedGold { get; private set; }
        /// <summary>광대가 장전한 횟수 (UI가 재장전을 알아채는 데 쓴다).</summary>
        public int LoadsDone { get; private set; }

        private readonly Player _player;
        private readonly Rng _rng;

        public DuelSession(Player player, Rng rng)
        {
            _player = player;
            _rng = rng;
            Revolver = new Revolver(player.Stats.Chambers);
            DamageLevel = Balance.DamageLevelForFloor(Balance.Floors);
            CritChance = Balance.CritForFloor(Balance.Floors);
            DealerMaxHp = Balance.ClownHp;
            DealerHp = DealerMaxHp;
            Turn = DuelTurn.Player;
            DealerLoad();
        }

        public int BaseDamage { get { return Balance.BaseDamage + Balance.DamagePerLevel * DamageLevel; } }

        public bool IsFinished { get { return End != DuelEnd.None; } }

        /// <summary>광대의 속임수: 주사위로 정한 수만큼 몰래 장전한다.</summary>
        private void DealerLoad()
        {
            Revolver.Clear();
            Revolver.Open();
            int max = Math.Min(Balance.ClownMaxLoad, Revolver.ChamberCount - 1);
            int count = _rng.Range(Balance.ClownMinLoad, max + 1);
            var slots = new System.Collections.Generic.List<int>();
            for (int i = 0; i < Revolver.ChamberCount; i++) slots.Add(i);
            _rng.Shuffle(slots);
            for (int i = 0; i < count; i++) Revolver.SetLoaded(slots[i], true);
            Revolver.CloseAndSpin(_rng);
            LastLoadCount = count;
            LoadsDone++;
            InsightActive = false;
        }

        public bool CanPlayerFire { get { return !IsFinished && Turn == DuelTurn.Player; } }

        public bool CanRespin
        {
            get { return CanPlayerFire && !RespinUsed && _player.Mp >= Balance.DuelRespinCost; }
        }

        public bool CanUseInsight
        {
            get { return CanPlayerFire && !InsightActive && _player.Mp >= Balance.InsightCost; }
        }

        public bool Respin()
        {
            if (!CanRespin) return false;
            _player.Mp -= Balance.DuelRespinCost;
            Revolver.Spin(_rng);
            RespinUsed = true;
            InsightActive = false;
            return true;
        }

        public bool UseInsight()
        {
            if (!CanUseInsight) return false;
            _player.Mp -= Balance.InsightCost;
            InsightActive = true;
            return true;
        }

        public ShotResult PlayerFire()
        {
            if (!CanPlayerFire) return null;
            bool bullet = Revolver.Fire();
            InsightActive = false;
            ShotResult r;
            if (!bullet)
            {
                r = new ShotResult { Outcome = ShotOutcome.Safe };
                Combo++;
                r.Gold = (int)Math.Floor(Balance.DuelSafeGold * Combo * _player.Stats.GoldMult);
                _player.Gold += r.Gold;
                EarnedGold += r.Gold;
                ShotRules.ApplySafeRegen(_player, r);
            }
            else
            {
                r = ShotRules.ResolveBullet(_player, BaseDamage, CritChance, false, _rng);
                if (r.Outcome == ShotOutcome.Hit) Combo = 0;
                if (r.Died) End = DuelEnd.Lost;
            }
            r.Combo = Combo;
            if (!IsFinished)
            {
                if (Revolver.LoadedCount == 0) DealerLoad();
                Turn = DuelTurn.Dealer;
            }
            return r;
        }

        public DealerShot DealerFire()
        {
            if (IsFinished || Turn != DuelTurn.Dealer) return null;
            var shot = new DealerShot { Bullet = Revolver.Fire() };
            if (shot.Bullet)
            {
                float dmg = BaseDamage;
                if (_rng.Chance(CritChance)) { shot.Crit = true; dmg += BaseDamage * Balance.CritExtraMultiplier; }
                shot.Damage = (int)Math.Round(dmg);
                DealerHp = Math.Max(0, DealerHp - shot.Damage);
                if (DealerHp <= 0) End = DuelEnd.Won;
            }
            if (!IsFinished)
            {
                if (Revolver.LoadedCount == 0)
                {
                    DealerLoad();
                    shot.Reloaded = true;
                    shot.ReloadCount = LastLoadCount;
                }
                Turn = DuelTurn.Player;
                RespinUsed = false;
            }
            return shot;
        }
    }
}
