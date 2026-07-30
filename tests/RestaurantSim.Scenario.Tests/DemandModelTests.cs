using RestaurantSim.Core;
using Xunit;

namespace RestaurantSim.Scenario.Tests;

/// <summary>
/// Locks the menu-responsive demand rewrite (docs/design/M0-DEMAND-REWRITE-CONTRACT.md,
/// reports/m0/demand-rewrite/candidate-1.md). Consideration (Capture) sets BOTH arrival volume and composition
/// from the DISTRIBUTION of relevant options — depth, positioning focus, occasion variety, and a representative
/// price-position gate — while purchase (PickBest) stays separate. These tests lock: manipulation resistance
/// (§15), composition responsiveness, smoothness/determinism, the per-market strategy regimes (§16/§17), and
/// the HONEST universal-generalist residual (§17, borderline, economic root cause).
/// All consideration checks are name-agnostic and seed-free (Capture is a pure function of world+scenario+plan).
/// </summary>
public class DemandModelTests
{
    private static readonly M0World W = M0Content.World();
    private static readonly ServiceSimulator Sim = new();
    private static int P(int id, double m) => (int)(W.Recipe(id).SuggestedPriceCents * m);
    private static readonly Dictionary<int, Assignment> Full = new()
    {
        { 1, Assignment.Grill }, { 3, Assignment.Grill }, { 6, Assignment.Grill }, { 5, Assignment.Saute },
        { 2, Assignment.Saute }, { 4, Assignment.Pastry }, { 8, Assignment.FrontOfHouse }, { 7, Assignment.FrontOfHouse },
    };
    private static ServicePlan Plan(params (int id, double m)[] items)
        => new("p", items.Select(x => new MenuItem(x.id, P(x.id, x.m))).ToArray(), Full, 45, 10000);

    // consideration is market-independent (pure function of the segments + menu); any scenario yields the same array.
    private static int[] Consider(ServicePlan p) => DemandModel.Capture(W, M0Content.Scenario("enthusiast-evening"), p).ConsiderationBp;
    private const int V = 0, So = 1, E = 2;

    private static readonly ServicePlan PurePremium = Plan((3, 1.3), (6, 1.3), (7, 1.3), (11, 1.3));
    private static readonly ServicePlan PureValue = Plan((1, 1.0), (4, 1.0), (8, 1.0), (9, 1.0));

    // ---- determinism, range, smoothness ----

    [Fact]
    public void Consideration_is_in_range_and_deterministic()
    {
        var a = Consider(PureValue);
        var b = Consider(PureValue);
        for (int s = 0; s < 3; s++)
        {
            Assert.InRange(a[s], Tuning.ConsiderationFloorBp, FixedMath.Bp);
            Assert.Equal(a[s], b[s]); // pure function
        }
    }

    [Fact]
    public void Capture_is_deterministic_end_to_end()
    {
        var r1 = Sim.Run(W, M0Content.Scenario("lunch-rush"), PureValue, 4242);
        var r2 = Sim.Run(W, M0Content.Scenario("lunch-rush"), PureValue, 4242);
        Assert.Equal(r1.Checksum, r2.Checksum);
    }

    [Fact]
    public void Consideration_is_smooth_in_price_no_cliff()
    {
        // sweep one main's price; the largest single-step change in value consideration stays well below a cliff.
        int prev = -1, maxStep = 0;
        for (double m = 0.6; m <= 2.2; m += 0.05)
        {
            int c = Consider(Plan((4, m), (8, 1.0), (9, 1.0)))[V];
            if (prev >= 0) maxStep = Math.Max(maxStep, Math.Abs(c - prev));
            prev = c;
        }
        Assert.True(maxStep < 2500, $"consideration should move smoothly with price, max step was {maxStep}bp");
    }

    // ---- composition responds to the menu (the core rewrite property) ----

    [Fact]
    public void A_value_menu_attracts_a_more_value_heavy_mix_than_a_premium_menu_in_the_same_market()
    {
        var vc = DemandModel.Capture(W, M0Content.Scenario("lunch-rush"), PureValue).CompositionBp;
        var pc = DemandModel.Capture(W, M0Content.Scenario("lunch-rush"), PurePremium).CompositionBp;
        Assert.True(vc[V] > pc[V], "a value menu draws a more value-heavy arrival mix than a premium menu");
        Assert.True(pc[E] > vc[E], "a premium menu draws a more enthusiast-heavy arrival mix than a value menu");
    }

    [Fact]
    public void The_same_menu_draws_a_different_mix_in_different_markets()
    {
        // identical menu, different market pools -> different captured composition (pool x consideration).
        var lunch = DemandModel.Capture(W, M0Content.Scenario("lunch-rush"), PureValue).CompositionBp;
        var enth = DemandModel.Capture(W, M0Content.Scenario("enthusiast-evening"), PureValue).CompositionBp;
        Assert.True(lunch[V] > enth[V], "the value pool is larger at lunch, so the same menu draws more value there");
    }

    // ---- manipulation suite (§15) ----

    [Fact]
    public void A_lone_premium_anchor_gives_some_but_not_full_enthusiast_draw()
    {
        int pureP = Consider(PurePremium)[E];
        int anchored = Consider(Plan((1, 1.0), (4, 1.0), (8, 1.0), (9, 1.0), (6, 1.0)))[E]; // value menu + one ribeye
        int pureV = Consider(PureValue)[E];
        Assert.True(anchored > pureV, "one premium anchor gives SOME extra enthusiast draw");
        Assert.True(anchored < pureP, "but a lone anchor does NOT equal a genuinely premium menu (§16)");
    }

    [Fact]
    public void Cheap_filler_cannot_disguise_an_expensive_menu_as_a_value_destination()
    {
        int baseV = Consider(PurePremium)[V];
        int f1 = Consider(Plan((3, 1.3), (6, 1.3), (7, 1.3), (11, 1.3), (9, 1.0)))[V];      // +1 cheap filler
        int f3 = Consider(Plan((3, 1.3), (6, 1.3), (7, 1.3), (11, 1.3), (9, 1.0), (1, 1.0), (2, 1.0)))[V]; // +3
        int pureV = Consider(PureValue)[V];
        Assert.True(f3 < pureV / 3, "cheap fillers on an expensive menu cannot make it a value destination (bounded)");
        Assert.True(f3 - baseV < 2000, "filler influence on value consideration is bounded, not a lever");
    }

    [Fact]
    public void A_never_ordered_dish_has_zero_influence_on_consideration()
    {
        // a wildly overpriced, low-appeal DESSERT nobody would order must not move consideration at all.
        var withJunk = Consider(Plan((1, 1.0), (4, 1.0), (8, 1.0), (9, 1.0), (12, 3.0)));
        var without = Consider(PureValue);
        Assert.Equal(without, withJunk);
    }

    [Fact]
    public void A_broad_menu_does_not_capture_every_segment_at_full_strength()
    {
        var broad = Consider(Plan((1, 1.0), (2, 1.0), (3, 1.0), (4, 1.0), (5, 1.0), (6, 1.0), (7, 1.0), (8, 1.0), (9, 1.0), (10, 1.0), (11, 1.0), (12, 1.0)));
        // breadth buys reach (social peaks) but not the full focused-segment draw a specialist gets.
        Assert.True(broad[V] < Consider(PureValue)[V], "a broad menu draws fewer value diners than a focused value menu");
        Assert.True(broad[E] < Consider(PurePremium)[E], "a broad menu draws fewer enthusiasts than a focused premium menu");
    }

    // ---- strategy regimes / gates (§16, §17) on held-out seeds ----

    // Held-out bases disjoint from the harness search base (900000) and the EconomicCoherence bases.
    private static readonly ulong[] Bases = { 424_242_401UL, 314_159_269UL };
    private static long Med(ServicePlan p, string sc)
    {
        var cs = new List<long>();
        foreach (var b in Bases) for (int i = 0; i < 60; i++) cs.Add(Sim.Run(W, M0Content.Scenario(sc), p, b + (ulong)i).Contribution.Cents);
        cs.Sort();
        return cs[cs.Count / 2];
    }

    // representative regime plans (name-agnostic structure): a value/throughput op, a premium op, a mixed op.
    private static ServicePlan ValueOp => new("value", new[] { new MenuItem(4, P(4, 1.0)), new MenuItem(8, P(8, 0.9)), new MenuItem(9, P(9, 1.0)), new MenuItem(10, P(10, 1.0)) },
        new Dictionary<int, Assignment> { { 3, Assignment.Grill }, { 1, Assignment.Grill }, { 5, Assignment.Saute }, { 2, Assignment.Saute }, { 6, Assignment.Cold }, { 4, Assignment.Pastry }, { 8, Assignment.FrontOfHouse }, { 7, Assignment.FrontOfHouse } }, 52, 10000);
    private static ServicePlan PremiumOp => new("premium", new[] { new MenuItem(5, P(5, 1.4)), new MenuItem(6, P(6, 1.4)), new MenuItem(7, P(7, 1.4)), new MenuItem(11, P(11, 1.4)) }, Full, 42, 10000);
    private static ServicePlan MixedOp => new("mixed", new[] { new MenuItem(4, P(4, 1.4)), new MenuItem(6, P(6, 1.34)), new MenuItem(8, P(8, 1.4)), new MenuItem(11, P(11, 1.2)) }, Full, 44, 10000);

    [Fact]
    public void The_value_lunch_rewards_a_value_throughput_operation_over_a_premium_one()
    {
        Assert.True(Med(ValueOp, "lunch-rush") > Med(PremiumOp, "lunch-rush"),
            "a value/throughput plan must beat a premium plan in the value-heavy lunch");
        Assert.True(Med(ValueOp, "lunch-rush") > 0, "and it is genuinely profitable there");
    }

    [Fact]
    public void The_enthusiast_evening_rewards_a_premium_operation_over_a_value_one()
    {
        Assert.True(Med(PremiumOp, "enthusiast-evening") > Med(ValueOp, "enthusiast-evening"),
            "a premium plan must beat a value plan in the enthusiast evening");
    }

    [Fact]
    public void A_value_operation_does_not_win_the_enthusiast_evening()
    {
        // the same value plan that wins lunch must NOT be a cross-market winner (it loses the enthusiast pole).
        Assert.True(Med(ValueOp, "enthusiast-evening") < Med(PremiumOp, "enthusiast-evening"),
            "the value winner of lunch is not also the enthusiast winner — regimes are distinct");
    }

    [Fact]
    public void A_mixed_menu_remains_viable_in_the_social_market()
    {
        // §16: mixed menus stay viable for the social occasion (positive, and out-earning a focused value op there).
        Assert.True(Med(MixedOp, "social-dinner") > 0, "a mixed menu is a viable social operation");
        Assert.True(Med(MixedOp, "social-dinner") > Med(ValueOp, "social-dinner"),
            "a varied/mixed offer beats a bare value op for the social occasion");
    }

    [Fact]
    public void KNOWN_RESIDUAL_a_premium_anchored_generalist_is_a_competitive_all_rounder()
    {
        // HONEST, LOCKED residual (§17 universal-generalist gate is borderline-MISSED on held-out seeds).
        // A premium-anchored generalist ({roast chicken, ribeye, risotto} at moderate-premium prices) is a
        // competitive all-rounder — PROFITABLE in every market — because premium multi-course checks (~5x a
        // value cover) let it serve the premium slice present in every pool. Menu-responsive demand shrinks this
        // (frontiers are distinct regimes; a specialist wins each pole) but does NOT robustly push it outside the
        // 10% band: the held-out worst-market regret straddles the threshold (~6-20% across seed bases, median
        // ~9%), so its exact magnitude is seed-dependent and NOT asserted here (see
        // reports/m0/demand-rewrite/candidate-1.md for the quantified sweep). Root cause is economic (per-cover
        // margin asymmetry), not a demand defect. What IS robust and locked: the generalist is PROFITABLE in
        // every market (a competitive all-rounder — the residual), yet the one pole that resists it is the VALUE
        // lunch, where a value/throughput specialist beats it (the value-heavy pool has too little premium slice
        // for the generalist's skim to out-earn value volume). It remains strong in social/enthusiast. Do NOT
        // "fix" this by weakening the generalist; if a future economic rebalance resolves the residual, this
        // narrative changes.
        var generalist = new ServicePlan("generalist",
            new[] { new MenuItem(5, P(5, 1.45)), new MenuItem(6, P(6, 1.38)), new MenuItem(7, P(7, 1.45)), new MenuItem(10, P(10, 1.3)) }, Full, 42, 10000);
        Assert.True(Med(generalist, "lunch-rush") > 0 && Med(generalist, "social-dinner") > 0 && Med(generalist, "enthusiast-evening") > 0,
            "the premium-anchored generalist remains a viable all-rounder (profitable in every market) — the residual");
        Assert.True(Med(ValueOp, "lunch-rush") > Med(generalist, "lunch-rush"),
            "the value lunch is the pole that resists it: a value/throughput specialist beats it there");
    }
}
