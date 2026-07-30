using RestaurantSim.Core;
using Xunit;

namespace RestaurantSim.Scenario.Tests;

/// <summary>
/// Locks the H1 correction: the causal autopsy attributes the PRIMARY loss by measured harm, not by an
/// arbitrary utilization threshold. The old code flipped "seating" -> "kitchen" the instant a station
/// crossed 88% util even when the door-loss was unchanged; these tests forbid that and check the
/// attribution tracks the true binding constraint.
/// </summary>
public class AttributionTests
{
    // A high-converting all-grill value menu (burger + roast chicken, both on the grill) so the room fills and
    // seating/kitchen — not weak demand — is the binding constraint. Recalibrated for the menu-responsive demand
    // rewrite (the old {burger,chicken,ribeye} menu now converts too low to fill the room; ribeye repels value).
    private static ServicePlan AllGrill(int seats, params int[] grillCooks)
    {
        var a = new Dictionary<int, Assignment> { { 7, Assignment.FrontOfHouse } };
        foreach (var c in grillCooks) a[c] = Assignment.Grill;
        return new ServicePlan("all-grill", new[] { new MenuItem(4, 2100), new MenuItem(5, 2790) }, a, seats, 10000);
    }

    private static ServiceResult Run(ServicePlan p, string scenario = "lunch-rush", ulong seed = 12345)
        => new ServiceSimulator().Run(M0Content.World(), M0Content.Scenario(scenario), p, seed);

    [Fact]
    public void Utilization_level_does_not_flip_attribution_while_the_door_loss_dominates()
    {
        // seats 14 and 16 (one grill cook, grill ~77-79%) both have door-loss >> wait-loss. The old H1 bug
        // flipped "seating" -> "kitchen" the instant a station crossed a utilization threshold; attribution
        // must instead track the true binding constraint (the door), so both stay "seating".
        Assert.Equal("seating", Run(AllGrill(14, 3)).PrimaryLossCause);
        Assert.Equal("seating", Run(AllGrill(16, 3)).PrimaryLossCause);
        // and adding a second grill cook (util ~79% -> ~50%) at the same seats does not change the cause either.
        Assert.Equal("seating", Run(AllGrill(16, 3, 5)).PrimaryLossCause);
    }

    [Fact]
    public void Seating_bound_service_with_kitchen_headroom_attributes_to_seating()
    {
        // two grill cooks -> grill has ~50% headroom; the door queue is the real limit.
        var r = Run(AllGrill(16, 3, 5));
        Assert.True(r.StationsOut.First(s => s.Id == StationId.Grill).UtilizationBp < 8800);
        Assert.Equal("seating", r.PrimaryLossCause);
    }

    [Fact]
    public void Kitchen_saturated_service_attributes_to_kitchen_not_seating()
    {
        // one grill cook, many seats: grill is pinned ~89% and covers-served is flat; adding seats
        // would not help, so the kitchen is the binding constraint.
        var r = Run(AllGrill(40, 3));
        Assert.True(r.StationsOut.First(s => s.Id == StationId.Grill).UtilizationBp >= 8800);
        Assert.Equal("kitchen", r.PrimaryLossCause);
    }

    [Fact]
    public void Overpriced_menu_with_spare_capacity_attributes_to_weak_attraction()
    {
        var overpriced = new ServicePlan("overpriced",
            new[] { new MenuItem(1, 4000), new MenuItem(4, 6000) },
            new Dictionary<int, Assignment> { { 3, Assignment.Grill }, { 6, Assignment.Cold }, { 7, Assignment.FrontOfHouse } },
            60, 10000);
        var r = Run(overpriced, "enthusiast-evening");
        Assert.Equal("weak-attraction", r.PrimaryLossCause);
    }

    [Fact]
    public void Busiest_station_is_the_max_utilization_station_regardless_of_primary_cause()
    {
        var r = Run(AllGrill(16, 3, 5)); // primary is seating; busiest station is still reported
        var maxUtil = r.StationsOut.OrderByDescending(s => s.UtilizationBp).First().Id;
        Assert.Equal(maxUtil, r.HighestPressureStation);
    }
}
