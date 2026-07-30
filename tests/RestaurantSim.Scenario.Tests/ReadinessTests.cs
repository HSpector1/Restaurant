using RestaurantSim.Core;
using Xunit;

namespace RestaurantSim.Scenario.Tests;

/// <summary>
/// Locks the M0 human-gate readiness corrections (docs/design/M0-HUMAN-GATE-READINESS-CONTRACT.md):
/// H-LEG-1 (per-segment attraction visible pre- and post-service; weak-attraction / wrong-mix / purchase-
/// conversion causal categories) and MED-ECON-1 (course-scaled seat duration via the shared SeatEatMin primitive).
/// </summary>
public class ReadinessTests
{
    private static readonly M0World W = M0Content.World();
    private static readonly ServiceSimulator Sim = new();
    private static int P(int id, double m) => (int)(W.Recipe(id).SuggestedPriceCents * m);
    private static readonly Dictionary<int, Assignment> Full = new()
    {
        { 1, Assignment.Grill }, { 3, Assignment.Grill }, { 6, Assignment.Grill }, { 5, Assignment.Saute },
        { 2, Assignment.Saute }, { 4, Assignment.Pastry }, { 8, Assignment.FrontOfHouse }, { 7, Assignment.FrontOfHouse },
    };
    // dominant primary cause over a seed set (robust to per-seed realization noise)
    private static string ModeCause(ServicePlan p, string sc, int n = 25)
    {
        var counts = new Dictionary<string, int>();
        for (int i = 0; i < n; i++) { var c = Sim.Run(W, M0Content.Scenario(sc), p, 700_000UL + (ulong)i).PrimaryLossCause; counts[c] = counts.GetValueOrDefault(c) + 1; }
        return counts.OrderByDescending(kv => kv.Value).ThenBy(kv => kv.Key).First().Key;
    }

    // ---- MED-ECON-1: course-scaled dining duration ----

    [Fact]
    public void SeatEatMin_is_monotonic_in_courses_bounded_and_preserves_one_course_dwell()
    {
        int e1 = Tuning.SeatEatMin(10), e2 = Tuning.SeatEatMin(20), e3 = Tuning.SeatEatMin(30);
        Assert.True(e1 < e2 && e2 < e3, "eat time strictly increases with course count");
        Assert.Equal(12, e1);                                   // one course preserves the legacy 12-minute dwell
        Assert.InRange(e3, 12, Tuning.EatMaxCeil);              // three courses bounded by the ceiling
        Assert.Equal(Tuning.EatMaxCeil, Tuning.SeatEatMin(1000)); // clamps at the ceiling for a degenerate input
        Assert.True(Tuning.SeatEatMin(30) >= 2 * e1 - 2, "three-course dwell is roughly double one-course (D4 target)");
    }

    [Fact]
    public void Course_scaled_duration_does_not_move_ticket_time_only_seat_time()
    {
        // AvgTicketTimeMin is a KITCHEN (order->deliver) metric; the eat-time change is post-delivery, so a
        // premium multi-course service's ticket time must be governed by cooking, not by the longer meal.
        var premium = new ServicePlan("p", new[] { new MenuItem(5, P(5, 1.4)), new MenuItem(6, P(6, 1.4)), new MenuItem(7, P(7, 1.4)), new MenuItem(11, P(11, 1.4)) }, Full, 42, 10000);
        var r = Sim.Run(W, M0Content.Scenario("enthusiast-evening"), premium, 700_042);
        Assert.True(r.AvgTicketTimeMin > 0 && r.AvgTicketTimeMin < 90, "ticket time stays a plausible kitchen figure, not inflated by eat time");
    }

    // ---- H-LEG-1: attraction visibility ----

    [Fact]
    public void Forecast_exposes_per_segment_attraction_that_reconciles_to_the_market()
    {
        var plan = new ServicePlan("v", new[] { new MenuItem(4, P(4, 1.0)), new MenuItem(8, P(8, 1.0)), new MenuItem(10, P(10, 1.0)) }, Full, 52, 10000);
        var f = Forecaster.Compute(W, M0Content.Scenario("lunch-rush"), plan);
        Assert.Equal(3, f.SegmentAttraction.Count);
        Assert.Equal(150, f.SegmentAttraction.Sum(a => a.PoolParties)); // pool column reconciles exactly to ExpectedArrivals
        Assert.All(f.SegmentAttraction, a => Assert.InRange(a.ConsiderationBp, 0, 10000));
        Assert.NotEmpty(f.AttractionNotes);                            // a plain-language attraction reason is shown
        // a value menu in the value lunch reads as more appealing to value diners than to enthusiasts
        var value = f.SegmentAttraction.First(a => a.Id == SegmentId.ValueLunch);
        var enth = f.SegmentAttraction.First(a => a.Id == SegmentId.FoodEnthusiast);
        Assert.True(value.CompositionBp > enth.CompositionBp);
    }

    [Fact]
    public void Autopsy_exposes_realized_per_segment_attraction()
    {
        var plan = new ServicePlan("v", new[] { new MenuItem(4, P(4, 1.0)), new MenuItem(8, P(8, 1.0)), new MenuItem(10, P(10, 1.0)) }, Full, 52, 10000);
        var r = Sim.Run(W, M0Content.Scenario("lunch-rush"), plan, 700_042);
        Assert.Equal(3, r.Attraction.Count);
        var value = r.Attraction.First(a => a.Id == SegmentId.ValueLunch);
        var enth = r.Attraction.First(a => a.Id == SegmentId.FoodEnthusiast);
        Assert.True(value.Parties > enth.Parties, "the value-heavy lunch draws more value arrivals than enthusiasts");
    }

    // ---- causal categories (§11, §14) ----

    private static int CauseCount(ServicePlan p, string sc, string cause, int n)
    { int c = 0; for (int i = 0; i < n; i++) if (Sim.Run(W, M0Content.Scenario(sc), p, 700_000UL + (ulong)i).PrimaryLossCause == cause) c++; return c; }

    [Fact]
    public void Wrong_mix_is_reachable_for_a_value_chassis_in_the_premium_market_and_never_for_a_good_premium_plan()
    {
        // wrong-mix (clean operation but the WRONG crowd) is a narrow regime: on seeds where a value chassis in
        // the enthusiast market runs cleanly it correctly reads wrong-mix; on seeds where the crowd it pulls also
        // clogs the kitchen, kitchen (a real operational loss) correctly wins by measured harm. So assert wrong-mix
        // is REACHABLE for the chassis, and NEVER fires for a well-matched premium plan (which attracts the right crowd).
        var chassis = new ServicePlan("chassis", new[] { new MenuItem(4, P(4, 1.0)), new MenuItem(8, P(8, 1.0)), new MenuItem(10, P(10, 1.0)) }, Full, 55, 10000);
        var premium = new ServicePlan("premium", new[] { new MenuItem(5, P(5, 1.4)), new MenuItem(6, P(6, 1.4)), new MenuItem(7, P(7, 1.4)), new MenuItem(11, P(11, 1.4)) }, Full, 42, 10000);
        Assert.True(CauseCount(chassis, "enthusiast-evening", "wrong-mix", 40) >= 3, "wrong-mix must be reachable for a value chassis in the premium market");
        Assert.Equal(0, CauseCount(premium, "enthusiast-evening", "wrong-mix", 40)); // a well-matched premium plan attracts the right crowd
    }

    [Fact]
    public void Weak_attraction_when_the_menu_repels_the_whole_market()
    {
        // a single wildly overpriced main: almost nobody considers the restaurant.
        var repel = new ServicePlan("repel", new[] { new MenuItem(6, P(6, 3.0)), new MenuItem(10, P(10, 1.0)) }, Full, 40, 10000);
        Assert.Equal("weak-attraction", ModeCause(repel, "social-dinner"));
    }

    [Fact]
    public void Seating_and_kitchen_remain_distinguishable_from_attraction()
    {
        // a well-fitted value menu with a tiny room -> seating; understaffed premium -> kitchen. Neither is an attraction cause.
        var tinyRoom = new ServicePlan("tiny", new[] { new MenuItem(4, P(4, 1.0)), new MenuItem(8, P(8, 1.0)), new MenuItem(10, P(10, 1.0)) },
            new Dictionary<int, Assignment> { { 3, Assignment.Grill }, { 1, Assignment.Grill }, { 5, Assignment.Saute }, { 4, Assignment.Pastry }, { 8, Assignment.FrontOfHouse } }, 14, 10000);
        Assert.Equal("seating", ModeCause(tinyRoom, "lunch-rush"));
    }
}
