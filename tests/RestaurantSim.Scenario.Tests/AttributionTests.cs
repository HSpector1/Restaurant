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
    private static ServicePlan AllGrill(int seats, params int[] grillCooks)
    {
        var a = new Dictionary<int, Assignment> { { 7, Assignment.FrontOfHouse } };
        foreach (var c in grillCooks) a[c] = Assignment.Grill;
        return new ServicePlan("all-grill", new[] { new MenuItem(4, 1500), new MenuItem(5, 2200), new MenuItem(6, 4200) }, a, seats, 10000);
    }

    private static ServiceResult Run(ServicePlan p, string scenario = "lunch-rush", ulong seed = 12345)
        => new ServiceSimulator().Run(M0Content.World(), M0Content.Scenario(scenario), p, seed);

    [Fact]
    public void No_arbitrary_flip_when_a_station_crosses_88pct_but_the_door_loss_is_unchanged()
    {
        // seats 19 (grill ~85%) and seats 20 (grill ~90%) both have door-loss >> wait-loss.
        // The old code flipped to "kitchen" at 20 purely on the util crossing; it must not.
        Assert.Equal("seating", Run(AllGrill(19, 3)).PrimaryLossCause);
        Assert.Equal("seating", Run(AllGrill(20, 3)).PrimaryLossCause);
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
        // one grill cook, many seats: grill is pinned ~91% and covers-served is flat; adding seats
        // would not help, so the kitchen is the binding constraint.
        var r = Run(AllGrill(40, 3));
        Assert.True(r.StationsOut.First(s => s.Id == StationId.Grill).UtilizationBp >= 8800);
        Assert.Equal("kitchen", r.PrimaryLossCause);
    }

    [Fact]
    public void Overpriced_menu_with_spare_capacity_attributes_to_weak_demand()
    {
        var overpriced = new ServicePlan("overpriced",
            new[] { new MenuItem(1, 4000), new MenuItem(4, 6000) },
            new Dictionary<int, Assignment> { { 3, Assignment.Grill }, { 6, Assignment.Cold }, { 7, Assignment.FrontOfHouse } },
            60, 10000);
        var r = Run(overpriced, "enthusiast-evening");
        Assert.Equal("weak-demand", r.PrimaryLossCause);
    }

    [Fact]
    public void Busiest_station_is_the_max_utilization_station_regardless_of_primary_cause()
    {
        var r = Run(AllGrill(16, 3, 5)); // primary is seating; busiest station is still reported
        var maxUtil = r.StationsOut.OrderByDescending(s => s.UtilizationBp).First().Id;
        Assert.Equal(maxUtil, r.HighestPressureStation);
    }
}
