using RestaurantSim.Core;
using Xunit;

namespace RestaurantSim.Scenario.Tests;

/// <summary>Golden scenarios: fixed restaurant, fixed seed, fixed commands, locked expected checksum.</summary>
public class GoldenScenarioTests
{
    // Re-baselined after the menu-responsive demand rewrite (arrival volume & composition now respond to the
    // menu, MakeParty samples the captured mix, the lunch pool was aligned to its value-heavy identity, and the
    // Focused Value strategy was rebuilt as a full-throughput value operation; see M0-DEMAND-REWRITE-CONTRACT.md
    // and reports/m0/demand-rewrite/candidate-1.md). Prior baseline (economic-coherence correction):
    // Focused Value 0xC814AFAA4D8752DE, Premium Craft 0x4D834261A7A6813E, Balanced Competent 0x2D2C5DCA4431A5EF.
    [Theory]
    [InlineData("Focused Value", "lunch-rush", 0xFB04479B19656E6BUL)]
    [InlineData("Premium Craft", "enthusiast-evening", 0x198E44A139793975UL)]
    [InlineData("Balanced Competent", "social-dinner", 0x6CBD8F76B46A51E1UL)]
    public void Golden_checksums_are_stable(string strategyName, string scenarioId, ulong expected)
    {
        var w = M0Content.World();
        var sc = M0Content.Scenario(scenarioId);
        var plan = M0Strategies.All(w).First(s => s.Name == strategyName);
        var r = new ServiceSimulator().Run(w, sc, plan, 700_042);
        Assert.Equal(expected, r.Checksum);
    }
}

/// <summary>
/// Encodes the M0 balance bar as tests: no single strategy dominates every market, deliberately-bad
/// strategies never win, and premium is not always best. See docs/design/M0-BALANCE-HYPOTHESES.md.
/// </summary>
public class BalancePropertyTests
{
    private const int Seeds = 40;
    private static readonly string[] Reasonable =
        { "Focused Value", "Premium Craft", "Balanced Competent", "Broad Menu" };
    private static readonly string[] DeliberatelyBad =
        { "Understaffed", "Intentionally Bad", "Overpriced Weak Execution", "Overcapacity", "Station Bottleneck" };

    private static Dictionary<string, long> MedianContribByStrategy(string scenarioId)
    {
        var w = M0Content.World();
        var sc = M0Content.Scenario(scenarioId);
        var sim = new ServiceSimulator();
        var result = new Dictionary<string, long>();
        foreach (var st in M0Strategies.All(w))
        {
            var contribs = Enumerable.Range(0, Seeds)
                .Select(i => sim.Run(w, sc, st, 700_000UL + (ulong)i).Contribution.Cents)
                .OrderBy(x => x).ToList();
            result[st.Name] = contribs[contribs.Count / 2];
        }
        return result;
    }

    private static string Winner(string scenarioId)
        => MedianContribByStrategy(scenarioId).OrderByDescending(kv => kv.Value).First().Key;

    [Fact]
    public void No_single_strategy_wins_every_market()
    {
        var winners = M0Content.Scenarios().Select(s => Winner(s.Id)).Distinct().ToList();
        Assert.True(winners.Count >= 2, "one strategy dominates every scenario: " + string.Join(",", winners));
    }

    [Fact]
    public void Winners_are_always_reasonable_strategies_never_the_deliberately_bad_ones()
    {
        foreach (var sc in M0Content.Scenarios())
        {
            var winner = Winner(sc.Id);
            Assert.Contains(winner, Reasonable);
            Assert.DoesNotContain(winner, DeliberatelyBad);
        }
    }

    [Fact]
    public void Premium_is_not_always_best_it_loses_at_least_one_market()
    {
        // Property, not a hard-coded winner: premium does not win every market, and the price-led value lunch
        // is won by a NON-premium (value/throughput) strategy. Which named plan wins is not asserted (§11.2).
        var winners = M0Content.Scenarios().Select(s => Winner(s.Id)).ToList();
        Assert.Contains(winners, wname => wname != "Premium Craft");
        Assert.NotEqual("Premium Craft", Winner("lunch-rush"));
    }

    [Fact]
    public void Deliberately_bad_strategies_lose_money_in_the_high_volume_lunch()
    {
        var med = MedianContribByStrategy("lunch-rush");
        foreach (var bad in new[] { "Understaffed", "Intentionally Bad", "Overpriced Weak Execution" })
            Assert.True(med[bad] < 0, $"{bad} should lose money at the lunch rush but median was {med[bad]}");
    }

    [Fact]
    public void At_least_one_market_supports_multiple_profitable_strategies()
    {
        bool any = M0Content.Scenarios()
            .Any(sc => MedianContribByStrategy(sc.Id).Values.Count(v => v >= 15000) >= 2);
        Assert.True(any, "expected at least one scenario with >=2 clearly profitable strategies");
    }
}

/// <summary>
/// Locks the H2 correction: the audit's discovered value-chassis-plus-premium-anchor hybrid, which used
/// to dominate ALL three markets, must now lose at least the value lunch and social dinner (viable in at
/// most one market, never dominant). See docs/design/M0-BALANCE-HYPOTHESES.md and the menu-coherence lever.
/// </summary>
public class DominanceRegressionTests
{
    private static long Median(ServicePlan plan, string scenarioId, int seeds = 40)
    {
        var w = M0Content.World();
        var sim = new ServiceSimulator();
        var sc = M0Content.Scenario(scenarioId);
        var cs = Enumerable.Range(0, seeds).Select(i => sim.Run(w, sc, plan, 700_000UL + (ulong)i).Contribution.Cents).OrderBy(x => x).ToList();
        return cs[cs.Count / 2];
    }

    [Fact]
    public void The_discovered_hybrid_is_no_longer_a_cross_market_dominator()
    {
        // Property: the value-chassis-plus-premium-anchor hybrid loses the value lunch to a fair value plan and
        // does NOT win all three markets. With per-cover affordability it can no longer skim the value crowd.
        var w = M0Content.World();
        var hybrid = M0Strategies.ValueChassisPremiumAnchor(w);
        var focused = M0Strategies.FocusedValue(w);
        Assert.True(Median(hybrid, "lunch-rush") < Median(focused, "lunch-rush"),
            "a fair value plan must beat the value-chassis-premium-anchor hybrid in the value lunch");
        int marketsWon = 0;
        foreach (var sc in M0Content.Scenarios())
        {
            long best = M0Strategies.All(w).Max(s => Median(s, sc.Id));
            if (Median(hybrid, sc.Id) >= best) marketsWon++;
        }
        Assert.True(marketsWon < 3, "the hybrid must not win every market");
    }

    [Fact]
    public void Coherence_penalty_is_exactly_zero_for_the_three_golden_menus()
    {
        // guards that a future price retune cannot silently push a golden menu across the 2.0x-median
        // coherence threshold (which would change its locked checksum).
        var w = M0Content.World();
        foreach (var plan in new[] { M0Strategies.FocusedValue(w), M0Strategies.PremiumCraft(w), M0Strategies.BalancedCompetent(w) })
        {
            var prices = plan.Menu.Select(m => m.PriceCents).OrderBy(x => x).ToList();
            long median = prices[prices.Count / 2];
            long max = prices[^1];
            Assert.True(max * 10000 / median <= Tuning.CoherenceThresholdBp,
                $"{plan.Name}: max/median ratio must stay <= 2.0x so the coherence penalty is zero and the golden checksum holds");
        }
    }
}
