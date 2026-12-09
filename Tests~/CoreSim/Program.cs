using System;
using System.Collections.Generic;
using System.Linq;
using CircusOfDeath.Core;

// Plays thousands of Act 1 runs with a simple bot to catch crashes,
// rule violations and obviously broken balance. Run: dotnet run -c Release
static class Program
{
    static int failures;

    static void Check(bool condition, string message)
    {
        if (!condition)
        {
            failures++;
            if (failures <= 20) Console.WriteLine("FAIL: " + message);
        }
    }

    static int Main(string[] args)
    {
        int runs = args.Length > 0 ? int.Parse(args[0]) : 5000;
        UnitChecks();
        MapChecks(2000);

        int wins = 0;
        var deathFloors = new int[Balance.Floors + 1];
        long totalGold = 0;
        int encoreTaken = 0, encoreLost = 0;
        for (int seed = 1; seed <= runs; seed++)
        {
            var result = PlayRun(seed, ref encoreTaken, ref encoreLost);
            if (result.won) wins++; else deathFloors[result.floor]++;
            totalGold += result.gold;
        }

        Console.WriteLine();
        Console.WriteLine($"Runs: {runs}, wins: {wins} ({100.0 * wins / runs:F1}%)");
        Console.WriteLine("Deaths by floor: " + string.Join(", ",
            Enumerable.Range(1, Balance.Floors).Select(f => $"{f}F {100.0 * deathFloors[f] / runs:F1}%")));
        Console.WriteLine($"Avg gold collected: {totalGold / (double)runs:F0}");
        Console.WriteLine($"Encore taken {encoreTaken}, lost {encoreLost}");
        Console.WriteLine(failures == 0 ? "ALL CHECKS PASSED" : $"FAILURES: {failures}");
        return failures == 0 ? 0 : 1;
    }

    static void UnitChecks()
    {
        // Revolver basics
        var rev = new Revolver(6);
        rev.Toggle(0); rev.Toggle(3);
        Check(rev.LoadedCount == 2, "revolver load count");
        Check(Math.Abs(rev.SurvivalChance - 4f / 6f) < 1e-4, "survival chance");
        var rng = new Rng(1);
        rev.CloseAndSpin(rng);
        Check(!rev.Toggle(1), "cannot load while closed");
        int bullets = 0;
        for (int i = 0; i < 6; i++) if (rev.Fire()) bullets++;
        Check(bullets == 2 && rev.LoadedCount == 0, "six pulls fire every chamber once");

        // Original reward formula: combo 2, 2 bullets, v=3 -> (0.5+1)*10*3*2 = 90 (원작 플레이에서 확인한 +90)
        var p = new Player();
        Check(ShotRules.SafeGold(p, 2, 2, 1f) == 90, "gold formula combo2 b2 = 90, got " + ShotRules.SafeGold(p, 2, 2, 1f));
        Check(ShotRules.SafeGold(p, 3, 2, 1f) == 120, "gold formula combo3 b2");
        Check(p.ExpToNext == 100, "level 0 needs 100 exp");
        Check(p.Stats.MaxHp == 300 && p.Stats.MaxMp == 50, "base stats");

        // Equipment
        p.AddItem(2); p.AddItem(19); p.AddItem(36); p.AddItem(41);
        p.Equip(2); p.Equip(19); p.Equip(36); p.Equip(41);
        Check(p.Stats.DamageMod == -50, "bucket -50");
        Check(Math.Abs(p.Stats.Dodge - 0.1f) < 1e-4, "rat paw dodge");
        Check(p.Stats.MaxHp == 350, "adder stone +50");
        Check(p.Stats.Chambers == 7 && p.Inventory.Contains(40), "gun swap returns starter revolver to bag");
        p.AddItem(23); p.Equip(23);
        Check(p.Amulet1 == 23 && p.Inventory.Contains(19), "third amulet replaces amulet slot 1");
        int goldBefore = p.Gold;
        Check(p.Sell(19) && p.Gold == goldBefore + 27, "sell for 25%");

        // Damage resolution: no dodge/misfire, no crit -> base damage + mods
        var q = new Player();
        var r = ShotRules.ResolveBullet(q, 230, 0f, false, new Rng(5));
        Check(r.Outcome == ShotOutcome.Hit && r.Damage == 230 && q.Hp == 70, "plain hit 230");

        // Table flow
        var run = new RunState(42);
        var start = run.AvailableNodes()[0];
        run.Enter(start);
        var table = run.StartTable(start);
        Check(!table.CanClose, "cannot close empty cylinder");
        table.ToggleChamber(0);
        Check(table.CanClose, "close with 1 bullet on floor 1");
        Check(table.CloseAndSpin() && table.CanFire, "close and spin");
        Check(!table.ToggleChamber(1), "no loading while closed");
    }

    static void MapChecks(int count)
    {
        for (int seed = 1; seed <= count; seed++)
        {
            var map = MapGenerator.Generate(new Rng(seed));
            var boss = map.Single(n => n.Type == NodeType.Boss);
            Check(boss.Floor == Balance.Floors, "boss on top floor");
            int starts = map.Count(n => n.Floor == 1);
            Check(starts >= 3 && starts <= 4, $"seed {seed}: 3-4 starts, got {starts}");
            foreach (var n in map)
            {
                if (n.Floor < Balance.Floors) Check(n.Next.Count > 0, $"seed {seed}: node F{n.Floor} has no exit");
                if (n.Floor > 1) Check(n.Prev.Count > 0, $"seed {seed}: node F{n.Floor} unreachable");
                foreach (var m in n.Next)
                {
                    Check(m.Floor == n.Floor + 1, "edges go one floor up");
                    if (m.Type != NodeType.Boss) Check(Math.Abs(m.Column - n.Column) <= 1, "edges go to adjacent columns");
                }
                if (n.Floor == 1) Check(n.Type == NodeType.Show, "floor 1 is show");
                if (n.Floor == 5) Check(n.Type == NodeType.Treasure, "floor 5 is treasure");
                if (n.Floor == 9) Check(n.Type == NodeType.Rest, "floor 9 is rest");
                if (n.Type == NodeType.Elite || n.Type == NodeType.Rest) Check(n.Floor >= 4, "elite/rest from floor 4");
                if (n.Type == NodeType.Shop) Check(n.Floor >= 3, "shop from floor 3");
                if (n.Type == NodeType.Elite) Check(n.Rule != RuleCard.None, "elite has a rule card");
            }
        }
    }

    static (bool won, int floor, int gold) PlayRun(int seed, ref int encoreTaken, ref int encoreLost)
    {
        var run = new RunState(seed);
        var bot = new Rng(seed * 7919);
        var p = run.Player;
        int gold = 0;
        try
        {
            while (true)
            {
                var options = run.AvailableNodes();
                Check(options.Count > 0, "always somewhere to go");
                var node = bot.Pick(options);
                Check(run.Enter(node), "enter node");

                switch (node.Type)
                {
                    case NodeType.Show:
                    case NodeType.Elite:
                    {
                        var t = run.StartTable(node);
                        int guard = 0;
                        while (!t.IsFinished && guard++ < 500)
                        {
                            if (t.AwaitingChoice)
                            {
                                if (bot.Chance(0.3f)) { t.Encore(); encoreTaken++; }
                                else t.BowOut();
                                continue;
                            }
                            if (t.InEncore && t.Revolver.IsClosed && bot.Chance(0.3f)) { t.BowOut(); break; }
                            if (!t.Revolver.IsClosed)
                            {
                                t.Revolver.Clear();
                                int load = Math.Max(t.RequiredLoad, bot.Range(1, 3));
                                for (int i = 0; i < load; i++) t.ToggleChamber(i);
                                Check(t.CloseAndSpin(), "close after loading required bullets");
                                continue;
                            }
                            if (!t.CanFire) { t.Reopen(); continue; }
                            if (p.Hp < p.Stats.MaxHp / 2) run.HealSpell();
                            int before = p.Gold;
                            var r = t.Fire();
                            Check(r != null, "fire returns a result");
                            if (r.Outcome == ShotOutcome.Safe && !t.InEncore) Check(p.Gold - before == r.Gold, "safe gold banked");
                            if (r.EncoreLost) encoreLost++;
                            gold += Math.Max(0, p.Gold - before);
                        }
                        Check(guard < 500, "table terminates");
                        if (t.End == TableEnd.Death) return (false, node.Floor, gold);
                        foreach (int id in run.RollRewards(node.Type == NodeType.Elite ? Rarity.Rare : Rarity.Common, 3).Take(1))
                            if (run.TakeReward(id)) p.Equip(id);
                        break;
                    }
                    case NodeType.Treasure:
                        foreach (int id in run.RollRewards(Rarity.Rare, 3).Take(1))
                            if (run.TakeReward(id)) p.Equip(id);
                        break;
                    case NodeType.Shop:
                        foreach (var offer in run.ShopOffers.ToList())
                            if (run.Buy(offer) && offer.ItemId >= 0) p.Equip(offer.ItemId);
                        break;
                    case NodeType.Rest:
                        run.RestHeal();
                        break;
                    case NodeType.Boss:
                    {
                        var d = run.StartDuel();
                        int guard = 0;
                        while (!d.IsFinished && guard++ < 500)
                        {
                            if (d.Turn == DuelTurn.Player)
                            {
                                if (d.CanUseInsight && bot.Chance(0.5f))
                                {
                                    d.UseInsight();
                                    if (d.Revolver.NextHasBullet && d.CanRespin) d.Respin();
                                }
                                Check(d.PlayerFire() != null, "player fire");
                            }
                            else Check(d.DealerFire() != null, "dealer fire");
                        }
                        Check(guard < 500, "duel terminates");
                        return (d.End == DuelEnd.Won, node.Floor, gold + d.EarnedGold);
                    }
                }
                Check(p.Hp <= p.Stats.MaxHp && p.Mp <= p.Stats.MaxMp, "hp/mp within max");
                Check(p.Inventory.Count <= Balance.MaxInventory, "inventory limit");
            }
        }
        catch (Exception e)
        {
            Check(false, $"seed {seed} exception: {e}");
            return (false, 0, gold);
        }
    }
}
