using RestaurantSim.Core;
using Xunit;

namespace RestaurantSim.Scenario.Tests;

/// <summary>Golden scenarios: fixed restaurant, fixed seed, fixed commands, locked expected checksum.</summary>
public class GoldenScenarioTests
{
    [Theory]
    [InlineData("Focused Value", "lunch-rush", 0xF07AA46F729A0A8FUL)]
    [InlineData("Premium Craft", "enthusiast-evening", 0x24EE4A83E7436797UL)]
    [InlineData("Balanced Competent", "social-dinner", 0x7C4703D4A5375AF5UL)]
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
    public void Premium_is_not_always_best_it_loses_the_value_lunch()
    {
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
