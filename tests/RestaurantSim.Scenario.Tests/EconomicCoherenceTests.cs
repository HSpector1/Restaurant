using RestaurantSim.Core;
using Xunit;

namespace RestaurantSim.Scenario.Tests;

/// <summary>
/// Locks the economic-coherence correction (PR#3 re-review Highs A and B). Per-cover affordability makes the
/// value-lunch market reward a genuinely different regime from enthusiast dining, so no fixed plan is
/// near-optimal everywhere; the forecast reuses the same primitives so its price direction matches the sim.
/// Property-based and name-agnostic (§11.2). See docs/design/PRICING-CONTRACT.md and FORECAST-CONTRACT.md.
/// </summary>
public class EconomicCoherenceTests
{
    private static readonly M0World W = M0Content.World();
    private static readonly ServiceSimulator Sim = new();
    // Final held-out bases, disjoint from tuning seeds.
    private static readonly ulong[] Bases = { 55_555_557UL, 88_888_883UL };

    private static long Med(ServicePlan p, string sc, int n = 120)
    {
        var cs = new List<long>();
        foreach (var b in Bases) for (int i = 0; i < n; i++) cs.Add(Sim.Run(W, M0Content.Scenario(sc), p, b + (ulong)i).Contribution.Cents);
        cs.Sort();
        return cs[cs.Count / 2];
    }

    private static readonly Dictionary<int, Assignment> Full = new()
    {
        { 1, Assignment.Grill }, { 3, Assignment.Grill }, { 6, Assignment.Grill }, { 5, Assignment.Saute },
        { 2, Assignment.Saute }, { 4, Assignment.Pastry }, { 8, Assignment.FrontOfHouse }, { 7, Assignment.FrontOfHouse },
    };
    private static int P(int id, double m) => (int)(W.Recipe(id).SuggestedPriceCents * m);
    // Fair-priced / high-capacity regime: value-appealing mains at suggested price, big room; wins on throughput.
    private static ServicePlan Value => new("value", new[] { new MenuItem(4, P(4, 1.0)), new MenuItem(6, P(6, 1.0)), new MenuItem(8, P(8, 1.0)), new MenuItem(10, P(10, 1.0)) }, Full, 55, 10000);
    private static ServicePlan Premium => new("premium", new[] { new MenuItem(6, P(6, 1.4)), new MenuItem(3, P(3, 1.4)), new MenuItem(11, P(11, 1.4)) }, Full, 40, 10000);
    // The exact fixed premium plan the independent re-review used to beat PR#3 in every market.
    private static ServicePlan ReviewChampion => new("champion",
        new[] { new MenuItem(6, 8496), new MenuItem(4, 2100), new MenuItem(3, 5400), new MenuItem(11, 4100) },
        new Dictionary<int, Assignment> { { 1, Assignment.Saute }, { 3, Assignment.Grill }, { 5, Assignment.Grill }, { 2, Assignment.Grill }, { 4, Assignment.Pastry }, { 7, Assignment.FrontOfHouse } },
        28, 10000);

    [Fact]
    public void Affordability_is_full_within_budget_and_decays_smoothly_above_it()
    {
        int sens = W.Segment(SegmentId.ValueLunch).PriceSensitivityBp;
        Assert.Equal(FixedMath.Bp, PriceModel.AffordBp(2000, 2200, sens));   // at/below budget: full
        Assert.Equal(FixedMath.Bp, PriceModel.AffordBp(2200, 2200, sens));
        int a15 = PriceModel.AffordBp(3300, 2200, sens);                     // 1.5x budget
        int a30 = PriceModel.AffordBp(6600, 2200, sens);                     // 3x budget
        Assert.InRange(a15, 2000, 6000);                                     // real but not zero
        Assert.True(a30 < a15, "affordability decays as price rises further above budget");
        // no cliff: the steepest 1%-of-budget step stays far below a discontinuity
        int maxStep = 0;
        for (long price = 2200; price < 8800; price += 22)
            maxStep = Math.Max(maxStep, Math.Abs(PriceModel.AffordBp(price, 2200, sens) - PriceModel.AffordBp(price + 22, 2200, sens)));
        Assert.True(maxStep < 2500, "affordability is smooth, not a cliff");
    }

    [Fact]
    public void Value_diners_are_more_budget_bound_than_enthusiasts_at_the_same_price()
    {
        long price = 6000;
        int value = PriceModel.AffordBp(price, W.Segment(SegmentId.ValueLunch).BudgetPerCoverCents, W.Segment(SegmentId.ValueLunch).PriceSensitivityBp);
        int enth = PriceModel.AffordBp(price, W.Segment(SegmentId.FoodEnthusiast).BudgetPerCoverCents, W.Segment(SegmentId.FoodEnthusiast).PriceSensitivityBp);
        Assert.True(value < enth, "a $60 dish is far less affordable to a value diner than an enthusiast");
    }

    [Fact]
    public void The_review_champion_no_longer_dominates_the_value_lunch()
    {
        // The fixed premium plan that beat PR#3 in all three markets now LOSES the value lunch to a value plan.
        Assert.True(Med(Value, "lunch-rush") > Med(ReviewChampion, "lunch-rush"),
            "a value plan must beat the former premium generalist in the value lunch");
    }

    [Fact]
    public void Value_and_enthusiast_reward_opposite_regimes()
    {
        Assert.True(Med(Value, "lunch-rush") > Med(Premium, "lunch-rush"), "value/throughput wins the value lunch");
        Assert.True(Med(Premium, "enthusiast-evening") > Med(Value, "enthusiast-evening"), "premium wins the enthusiast evening");
        Assert.True(Med(Premium, "enthusiast-evening") > 0, "premium remains viable, not destroyed");
    }

    // A stronger, mixed "value-chassis + premium-anchor" menu discovered by the strengthened harness search
    // (cheap Burger serves the value majority; premium Ribeye/Scallops skim the high-budget minority present in
    // EVERY market). Affordability defeated the premium-ONLY champion but NOT this mixed generalist.
    private static ServicePlan MixedGeneralist => new("mixed-generalist",
        new[] { new MenuItem(6, 8156), new MenuItem(4, 2100), new MenuItem(3, 4445), new MenuItem(11, 3306) }, Full, 48, 10000);

    [Fact]
    public void KNOWN_RESIDUAL_a_mixed_generalist_still_dominates_every_market()
    {
        // HONEST REGRESSION FIXTURE for the unresolved High B: the per-cover affordability fix does NOT
        // eliminate the cross-market dominator. A mixed value-chassis + premium-anchor plan is within ~10% of
        // the best per-regime plan in ALL THREE markets, because the premium skim of the always-present
        // high-budget minority is additive profit in every market. This cannot be closed within single-service
        // M0 scope (it needs M1 reputation / repeat-visits / menu-dependent arrival mix). See the correction-3
        // report's Fail/Rewrite recommendation. This test documents the limitation; it must NOT be "fixed" by
        // weakening the plan — if a future change genuinely removes the dominator, flip this to assert absence.
        var regimes = new[] { Value, Premium };
        double worstRatio = 1.0;
        foreach (var sc in new[] { "lunch-rush", "social-dinner", "enthusiast-evening" })
        {
            long best = Math.Max(regimes.Max(q => Med(q, sc)), Med(MixedGeneralist, sc));
            if (best > 0) worstRatio = Math.Min(worstRatio, (double)Med(MixedGeneralist, sc) / best);
        }
        Assert.True(worstRatio >= 0.85,
            $"the mixed generalist is still near-optimal everywhere (worst-market ratio {worstRatio:P0}) — High B is NOT resolved in M0 scope");
    }

    [Fact]
    public void Forecast_and_sim_agree_on_the_audited_lunch_price_direction()
    {
        // High A: the audited value-lunch 1.0x -> 1.5x case must agree in direction.
        ServicePlan Menu(double m) => new("m",
            new[] { new MenuItem(1, P(1, m)), new MenuItem(4, P(4, m)), new MenuItem(5, P(5, m)), new MenuItem(8, P(8, m)), new MenuItem(10, P(10, m)), new MenuItem(12, P(12, m)) },
            new Dictionary<int, Assignment> { { 3, Assignment.Grill }, { 5, Assignment.Grill }, { 2, Assignment.Saute }, { 4, Assignment.Pastry }, { 6, Assignment.Cold }, { 7, Assignment.FrontOfHouse }, { 8, Assignment.FrontOfHouse } }, 44, 10000);
        long f10 = Forecaster.Compute(W, M0Content.Scenario("lunch-rush"), Menu(1.0)).ExpectedContribution.Cents;
        long f15 = Forecaster.Compute(W, M0Content.Scenario("lunch-rush"), Menu(1.5)).ExpectedContribution.Cents;
        long a10 = Med(Menu(1.0), "lunch-rush"), a15 = Med(Menu(1.5), "lunch-rush");
        // High A invariant is AGREEMENT, not a fixed direction: the forecast must move the SAME way the sim does
        // when lunch prices go 1.0x -> 1.5x (whichever way that is). Under menu-responsive demand + the value-heavy
        // lunch, the 1.0x menu is underpriced so both rise; the forecast tracks the sim rather than contradicting it.
        Assert.Equal(Math.Sign(f15 - f10), Math.Sign(a15 - a10));
    }

    [Fact]
    public void Forecast_pricing_direction_matches_the_sim_across_markets()
    {
        // §9/§13 pairwise directionality: >=85% agreement across price pairs x markets.
        ServicePlan Menu(string _, double m) => new("m",
            new[] { new MenuItem(1, P(1, m)), new MenuItem(4, P(4, m)), new MenuItem(5, P(5, m)), new MenuItem(8, P(8, m)), new MenuItem(10, P(10, m)), new MenuItem(12, P(12, m)) },
            new Dictionary<int, Assignment> { { 3, Assignment.Grill }, { 5, Assignment.Grill }, { 2, Assignment.Saute }, { 4, Assignment.Pastry }, { 6, Assignment.Cold }, { 7, Assignment.FrontOfHouse }, { 8, Assignment.FrontOfHouse } }, 44, 10000);
        var pairs = new[] { (0.75, 1.0), (1.0, 1.25), (1.0, 1.5), (1.5, 2.0) };
        int agree = 0, total = 0; const long negl = 15000; // $150 negligible band
        foreach (var sc in new[] { "lunch-rush", "social-dinner", "enthusiast-evening" })
            foreach (var (a, b) in pairs)
            {
                long fD = Forecaster.Compute(W, M0Content.Scenario(sc), Menu(sc, b)).ExpectedContribution.Cents
                        - Forecaster.Compute(W, M0Content.Scenario(sc), Menu(sc, a)).ExpectedContribution.Cents;
                long aD = Med(Menu(sc, b), sc) - Med(Menu(sc, a), sc);
                total++;
                bool bothNegligible = Math.Abs(fD) < negl && Math.Abs(aD) < negl;
                if (bothNegligible || Math.Sign(fD) == Math.Sign(aD)) agree++;
            }
        Assert.True(agree * 100 >= total * 85, $"forecast/sim price-direction agreement {agree}/{total} must be >=85%");
    }

    [Fact]
    public void Overstaffing_can_reduce_contribution()
    {
        // §12: staffing is a real decision — piling on cooks past the bottleneck loses money.
        var menu = new[] { new MenuItem(4, P(4, 1.1)), new MenuItem(8, P(8, 1.1)), new MenuItem(10, P(10, 1.0)) }; // grill+saute+pastry, no cold dish
        ServicePlan Staffed(params (int e, Assignment a)[] asg) => new("s", menu, asg.ToDictionary(x => x.e, x => x.a), 45, 10000);
        var balanced = Staffed((3, Assignment.Grill), (1, Assignment.Grill), (5, Assignment.Saute), (4, Assignment.Pastry), (8, Assignment.FrontOfHouse));
        // pile on two cooks at an unused Cold station + a redundant second front-of-house: pure wasted wage.
        var overstaffed = Staffed((3, Assignment.Grill), (1, Assignment.Grill), (5, Assignment.Saute), (4, Assignment.Pastry), (8, Assignment.FrontOfHouse), (6, Assignment.Cold), (2, Assignment.Cold), (7, Assignment.FrontOfHouse));
        Assert.True(Med(balanced, "lunch-rush") > Med(overstaffed, "lunch-rush"),
            "over-staffing with idle cooks and a redundant server must reduce contribution (labor is material)");
    }
}
