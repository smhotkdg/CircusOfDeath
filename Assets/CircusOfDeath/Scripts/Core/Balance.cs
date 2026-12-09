namespace CircusOfDeath.Core
{
    /// <summary>
    /// All tuning numbers in one place. Values marked "원작" come from the original
    /// Roulette Knight (Ludum Dare 41) code; the rest are prototype starting values.
    /// </summary>
    public static class Balance
    {
        // ---- Player base (원작) ----
        public const int BaseMaxHp = 300;
        public const int BaseMaxMp = 50;
        public const int StartGold = 0;
        public const int MaxInventory = 12;

        // ---- Damage (원작: 200 + 10 x 피해 레벨, 치명타 +200%) ----
        public const int BaseDamage = 120; // 원작 200, 스킬 트리가 없는 프로토타입이라 낮춤
        public const int DamagePerLevel = 10;
        public const float CritExtraMultiplier = 2f;

        // ---- Rewards (원작 공식, v = 칸 가치 대신 고정값) ----
        public const float RewardValue = 3f;
        public const float GoldUnit = 10f;
        public const float ExpUnit = 20f;

        // ---- Regen per safe shot (원작은 0, 프로토타입은 MP만 기본 재생) ----
        public const int BaseHpRegenPerSafe = 0;
        public const int BaseMpRegenPerSafe = 3;

        // ---- Level (원작: 필요 EXP = (10 + 레벨)^2) ----
        public const int LevelUpMaxHp = 25;

        // ---- Encore (박수칠 때 퇴장 / 앙코르) ----
        public const float EncoreFirstMultiplier = 1.5f;
        public const float EncoreStep = 1.5f;

        // ---- Spells ----
        public const int HealCost = 15;
        public const int HealAmount = 100;
        public const int InsightCost = 15;
        public const int DuelRespinCost = 10;

        // ---- Nodes ----
        public const int ShowGoal = 3;
        public const int EliteGoal = 4;
        public const float RestHealPercent = 0.3f;
        public const int RestMaxHpBonus = 15;
        public const float EliteGoldMultiplier = 1.5f;

        // ---- Shop ----
        public const int ShopRerollCost = 30;
        public const int TonicPrice = 50;
        public const int TonicHeal = 100;
        public const float SellRate = 0.25f;

        // ---- Boss (1막: 슬픈 광대) ----
        public const int ClownHp = 500;
        public const int ClownMinLoad = 2;
        public const int ClownMaxLoad = 3;
        public const int DuelSafeGold = 15;

        // ---- Map ----
        public const int Floors = 10;
        public const int Columns = 5;
        public const int MapPaths = 6;

        // ---- Act 1 difficulty by floor (원작 Lv0~3, 치명타 0~20%) ----
        public static int DamageLevelForFloor(int floor)
        {
            if (floor >= Floors) return 3;
            return (floor - 1) * 3 / 8; // 1층 0 ... 9층 3
        }

        public static float CritForFloor(int floor)
        {
            if (floor >= Floors) return 0.2f;
            return 0.2f * (floor - 1) / 8f;
        }

        public static int MinLoadForFloor(int floor)
        {
            return floor <= 5 ? 1 : 2;
        }
    }
}
