using RestaurantSim.Core;
using Xunit;

namespace RestaurantSim.Scenario.Tests;

/// <summary>
/// Locks the second-correction H3 fix: the forecast no longer reverses the seat-capacity decision. Seats
/// past the kitchen wall do not raise predicted contribution; fewer seats (when kitchen-bound) do not lower
/// it; a needed cook raises it; extreme overpricing lowers forecast completed covers. See FORECAST-CONTRACT.md.
/// </summary>
public class ForecastDirectionTests
{
    private static readonly M0World W = M0Content.World();

    // Balanced-style plan, kitchen-bound (two grill mains on one grill cook path) at 46 seats.
    private static ServicePlan Plan(int seats, bool extraGrillCook = false)
    {
        var asg = new Dictionary<int, Assignment> { { 3, Assignment.Grill }, { 5, Assignment.Grill }, { 2, Assignment.Saute }, { 4, Assignment.Pastry }, { 6, Assignment.Cold }, { 7, Assignment.FrontOfHouse }, { 8, Assignment.FrontOfHouse } };
        if (extraGrillCook) asg[1] = Assignment.Grill; // add Marco to the grill (a needed cook)
        return new ServicePlan("p", new[] { new MenuItem(1, 1100), new MenuItem(4, 2100), new MenuItem(5, 3100), new MenuItem(8, 2500), new MenuItem(10, 1000), new MenuItem(12, 2250) }, asg, seats, 10000);
    }
    private static long Fc(ServicePlan p, string sc) => Forecaster.Compute(W, M0Content.Scenario(sc), p).ExpectedContribution.Cents;

    [Fact]
    public void Adding_seats_past_the_kitchen_wall_does_not_raise_predicted_contribution()
    {
        foreach (var sc in new[] { "lunch-rush", "social-dinner" })
        {
            Assert.True(Fc(Plan(66), sc) <= Fc(Plan(46), sc), $"{sc}: more seats past the kitchen must not raise the forecast");
            Assert.True(Fc(Plan(80), sc) <= Fc(Plan(46), sc), $"{sc}: even more seats must not raise the forecast");
        }
    }

    [Fact]
    public void Adding_a_needed_cook_raises_predicted_contribution()
    {
        // the grill is the bottleneck (two grill mains); adding a grill cook must raise the forecast.
        Assert.True(Fc(Plan(66, extraGrillCook: true), "lunch-rush") > Fc(Plan(66), "lunch-rush"),
            "adding a needed grill cook should raise expected contribution");
    }

    [Fact]
    public void Adding_seats_when_seating_is_the_bind_does_not_lower_predicted_contribution()
    {
        // few seats + ample kitchen (single fast main, extra cooks) => seating is the bind; more seats help or hold.
        ServicePlan Seat(int seats) => new("s", new[] { new MenuItem(4, 2100), new MenuItem(10, 1000) },
            new Dictionary<int, Assignment> { { 3, Assignment.Grill }, { 1, Assignment.Grill }, { 2, Assignment.Grill }, { 4, Assignment.Pastry }, { 7, Assignment.FrontOfHouse }, { 8, Assignment.FrontOfHouse } }, seats, 10000);
        Assert.True(Fc2(Seat(30), "enthusiast-evening") <= Fc2(Seat(50), "enthusiast-evening") + 1000,
            "when seating is the bind, more seats should not reduce the forecast");
    }
    private static long Fc2(ServicePlan p, string sc) => Forecaster.Compute(W, M0Content.Scenario(sc), p).ExpectedContribution.Cents;

    [Fact]
    public void Extreme_overpricing_reduces_forecast_completed_covers()
    {
        var sc = M0Content.Scenario("social-dinner");
        int P(int id, double m) => (int)(W.Recipe(id).SuggestedPriceCents * m);
        ServicePlan Menu(double m) => new("m", new[] { new MenuItem(1, P(1, m)), new MenuItem(4, P(4, m)), new MenuItem(5, P(5, m)), new MenuItem(8, P(8, m)), new MenuItem(10, P(10, m)), new MenuItem(12, P(12, m)) },
            new Dictionary<int, Assignment> { { 3, Assignment.Grill }, { 5, Assignment.Grill }, { 2, Assignment.Saute }, { 4, Assignment.Pastry }, { 6, Assignment.Cold }, { 7, Assignment.FrontOfHouse }, { 8, Assignment.FrontOfHouse } }, 46, 10000);
        Assert.True(Forecaster.Compute(W, sc, Menu(3.0)).ExpectedCovers < Forecaster.Compute(W, sc, Menu(1.0)).ExpectedCovers,
            "the forecast must predict fewer completed covers when the menu is grossly overpriced");
    }
}
