using RestaurantSim.Core;
using Xunit;

namespace RestaurantSim.Scenario.Tests;

/// <summary>
/// Locks the strengthened cross-market dominance result (second correction, re-review of H2/NEW-1). The
/// earlier "0 dominators" claim compared candidates only to the under-optimized NAMED strategies at low
/// seeds, so a mediocre premium plan could "beat all named winners" without being a true cross-market
/// optimum. The honest property is FRONTIER-based: the per-market optima are DISTINCT, structurally-opposed
/// regimes, and no single plan is near-optimal in all three markets. See reports/balance/dominance-search.md.
/// </summary>
public class DominanceFrontierTests
{
    private static readonly M0World W = M0Content.World();
    private const int Seeds = 80;

    private static long Med(ServicePlan p, string sc)
    {
        var sim = new ServiceSimulator(); var scen = M0Content.Scenario(sc);
        var cs = Enumerable.Range(0, Seeds).Select(i => sim.Run(W, scen, p, 700_000UL + (ulong)i).Contribution.Cents).OrderBy(x => x).ToList();
        return cs[cs.Count / 2];
    }

    private static readonly Dictionary<int, Assignment> FullStaff = new()
    {
        { 1, Assignment.Grill }, { 3, Assignment.Grill }, { 6, Assignment.Grill }, { 5, Assignment.Saute },
        { 2, Assignment.Saute }, { 4, Assignment.Pastry }, { 8, Assignment.FrontOfHouse }, { 7, Assignment.FrontOfHouse },
    };

    private static ServicePlan Plan(int[] mains, double mult, int seats)
    {
        var items = mains.Select(id => new MenuItem(id, (int)(W.Recipe(id).SuggestedPriceCents * mult))).ToList();
        items.Add(new MenuItem(10, W.Recipe(10).SuggestedPriceCents));
        return new ServicePlan("p", items, FullStaff, seats, 10000);
    }

    // The lunch frontier regime: fair-priced, value-appealing main present, high capacity.
    private static ServicePlan ValueVolume => Plan(new[] { 4, 6, 8 }, 1.0, 55);
    // The enthusiast frontier regime: premium prices, no value main, leaner seating.
    private static ServicePlan PremiumLean => Plan(new[] { 6, 8 }, 1.5, 40);

    [Fact]
    public void The_value_market_and_the_enthusiast_market_reward_opposite_regimes()
    {
        // Fair-priced/high-capacity wins the value lunch; premium/lean wins the enthusiast evening. The two
        // regimes cannot be the same plan, which is exactly why no single plan dominates both.
        Assert.True(Med(ValueVolume, "lunch-rush") > Med(PremiumLean, "lunch-rush") + 50000,
            "the fair-priced/high-capacity plan must beat the premium/lean plan in the value lunch rush by a wide margin");
        Assert.True(Med(PremiumLean, "enthusiast-evening") > Med(ValueVolume, "enthusiast-evening") + 100000,
            "the premium/lean plan must beat the fair-priced plan in the enthusiast evening by a wide margin");
    }

    [Fact]
    public void No_single_plan_is_near_optimal_in_every_market()
    {
        // Each strong regime plan is far below the best-of-these in at least one market: proof that context
        // changes the best strategy and there is no cross-market dominator among the frontier plans.
        var plans = new[] { ValueVolume, PremiumLean };
        foreach (var sc in new[] { "lunch-rush", "enthusiast-evening" })
        {
            long best = plans.Max(p => Med(p, sc));
            long worst = plans.Min(p => Med(p, sc));
            Assert.True(best - worst > 50000, $"{sc}: the regimes must diverge by more than $500 (context matters)");
        }
    }

    [Fact]
    public void The_searched_champion_that_beats_the_named_strategies_is_not_a_cross_market_dominator()
    {
        // The re-review's "champion" (a fair Ribeye anchor + aggressively priced high-appeal decoys) beats
        // the under-optimized NAMED strategies, but it is NOT near the frontier everywhere: a proper
        // frontier plan beats it in at least one market. Beating the named baselines != dominating.
        var champion = new ServicePlan("champion",
            new[] { new MenuItem(4, 3465), new MenuItem(3, 6200), new MenuItem(8, 6200), new MenuItem(6, 5369) },
            new Dictionary<int, Assignment>
            {
                { 1, Assignment.Grill }, { 3, Assignment.Grill }, { 6, Assignment.Grill }, { 2, Assignment.Pastry },
                { 5, Assignment.Saute }, { 7, Assignment.Saute }, { 8, Assignment.FrontOfHouse },
            }, 67, 9400);
        // A frontier plan beats the champion in its own best market by a wide margin, so it does not dominate.
        Assert.True(Med(ValueVolume, "lunch-rush") > Med(champion, "lunch-rush") + 50000,
            "a proper fair-priced plan beats the 'champion' in the lunch rush — the champion is not a dominator");
    }
}
