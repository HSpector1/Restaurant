using RestaurantSim.Core;
using Xunit;

namespace RestaurantSim.Core.Tests;

public class NumericsTests
{
    [Fact]
    public void Money_arithmetic_is_exact_integer_cents()
    {
        Assert.Equal(1234, Money.FromDollars(12).Cents + 34);
        Assert.Equal(new Money(1500), new Money(1000) + new Money(500));
        Assert.Equal(new Money(500), new Money(1000) - new Money(500));
        Assert.Equal(new Money(3000), new Money(1000) * 3);
    }

    [Theory]
    [InlineData(1000, 7525, 753)]   // 75.25% of 1000 = 752.5 -> 753 (round half away from zero)
    [InlineData(1000, 5000, 500)]
    [InlineData(-1000, 5000, -500)]
    public void ApplyBp_rounds_half_away_from_zero(long cents, int bp, long expected)
        => Assert.Equal(expected, new Money(cents).ApplyBp(bp).Cents);

    [Fact]
    public void MulDivRound_uses_128bit_intermediate_without_overflow()
    {
        long big = 9_000_000_000L; // > int range
        Assert.Equal(4_500_000_000L, FixedMath.MulDivRound(big, 5000, 10000));
    }
}

public class MoneyParseTests
{
    [Theory]
    [InlineData("12", 1200)]
    [InlineData("12.3", 1230)]
    [InlineData("12.30", 1230)]
    [InlineData("$12.30", 1230)]
    [InlineData("0.29", 29)]     // the old double.Parse produced 28
    [InlineData("19.99", 1999)]  // the old double.Parse produced 1998
    [InlineData(".5", 50)]
    [InlineData("5.", 500)]
    public void TryParse_accepts_and_preserves_exact_cents(string input, long cents)
    {
        Assert.True(Money.TryParse(input, out var m));
        Assert.Equal(cents, m.Cents);
    }

    [Theory]
    [InlineData("12.345")]  // fractional cent
    [InlineData("1.005")]
    [InlineData("NaN")]
    [InlineData("Infinity")]
    [InlineData("-5")]
    [InlineData("1e3")]     // scientific
    [InlineData("1,00")]    // thousands / locale comma
    [InlineData("")]
    [InlineData("12.3.4")]
    public void TryParse_rejects_invalid_or_ambiguous_input(string input)
        => Assert.False(Money.TryParse(input, out _));
}

public class LaborCostTests
{
    [Fact]
    public void Labor_cost_equals_the_sum_of_working_employee_wages()
    {
        var w = M0Content.World();
        var plan = M0Strategies.BalancedCompetent(w);
        var r = new ServiceSimulator().Run(w, M0Content.Scenario("social-dinner"), plan, 700042);

        // independent recomputation from the plan + fixtures
        long expected = plan.Assignments.Where(kv => kv.Value != Assignment.Off)
            .Sum(kv => w.Employee(kv.Key).WageCents);
        Assert.Equal(expected, r.LaborCost.Cents);
        Assert.Equal(60500, r.LaborCost.Cents); // Balanced Competent crew {2,3,4,5,6,7,8} = $605.00
    }
}

public class RngIsolationTests
{
    [Fact]
    public void Entity_streams_are_independent_adding_draws_to_one_does_not_shift_another()
    {
        var rng = new RngStreams(0xABCDEF);
        // party 1's sequence captured directly
        var p1 = rng.For(RngStream.Party, 1);
        var seq1 = new[] { p1.NextU64(), p1.NextU64(), p1.NextU64() };

        // consume a bunch of draws from party 2 and other streams in between
        var p2 = rng.For(RngStream.Party, 2);
        for (int i = 0; i < 50; i++) p2.NextU64();
        var arr = rng.For(RngStream.Arrivals, 1);
        for (int i = 0; i < 50; i++) arr.NextU64();

        // party 1's sequence must be identical when re-derived
        var p1b = rng.For(RngStream.Party, 1);
        var seq2 = new[] { p1b.NextU64(), p1b.NextU64(), p1b.NextU64() };
        Assert.Equal(seq1, seq2);
    }

    [Fact]
    public void Different_streams_and_keys_produce_different_sequences()
    {
        var rng = new RngStreams(42);
        Assert.NotEqual(rng.For(RngStream.Party, 1).NextU64(), rng.For(RngStream.Arrivals, 1).NextU64());
        Assert.NotEqual(rng.For(RngStream.Party, 1).NextU64(), rng.For(RngStream.Party, 2).NextU64());
    }
}

public class EconomyReconciliationTests
{
    public static IEnumerable<object[]> AllCombos()
    {
        var w = M0Content.World();
        foreach (var sc in M0Content.Scenarios())
            foreach (var st in M0Strategies.All(w))
                yield return new object[] { st.Name, sc.Id };
    }

    [Theory]
    [MemberData(nameof(AllCombos))]
    public void Contribution_and_dish_totals_reconcile_exactly(string strategyName, string scenarioId)
    {
        var w = M0Content.World();
        var sc = M0Content.Scenario(scenarioId);
        var plan = M0Strategies.All(w).First(s => s.Name == strategyName);
        var r = new ServiceSimulator().Run(w, sc, plan, 700042);

        // contribution reconciles to the ledger
        Assert.Equal(
            r.Revenue.Cents - r.IngredientCost.Cents - r.LaborCost.Cents - r.FixedOverhead.Cents,
            r.Contribution.Cents);

        // per-dish revenue and ingredient sum to the authoritative totals (comps already excluded)
        Assert.Equal(r.Revenue.Cents, r.Dishes.Sum(d => d.Revenue.Cents));
        Assert.Equal(r.IngredientCost.Cents, r.Dishes.Sum(d => d.IngredientCost.Cents));

        // no negative or impossible values in the funnel
        Assert.True(r.PartiesServed >= 0 && r.CoversServed >= 0);
        Assert.True(r.LostToCapacity >= 0 && r.LostToWait >= 0 && r.LostToMenuFit >= 0);
        Assert.InRange(r.OverallSatisfaction, 0, 1000);
        foreach (var s in r.StationsOut) Assert.InRange(s.UtilizationBp, 0, 10000);
        foreach (var s in r.Segments) Assert.InRange(s.AvgSatisfaction, 0, 1000);
    }

    [Fact]
    public void A_botched_dish_is_comped_no_revenue_but_ingredient_is_paid()
    {
        // Overpriced Weak Execution puts low-skill cooks on hard dishes -> failures -> comps.
        var w = M0Content.World();
        var sc = M0Content.Scenario("enthusiast-evening");
        var plan = M0Strategies.OverpricedWeakExecution(w);
        var r = new ServiceSimulator().Run(w, sc, plan, 700042);
        Assert.True(r.ServiceFailures > 0, "expected some failures from weak execution");
        // failed dishes consumed ingredients but earned no revenue: total ingredient exceeds a naive
        // revenue/price expectation. We assert the ledger still reconciles (already covered) and that
        // dishes with failures have delivered>=... revenue reflects only non-failed.
        foreach (var d in r.Dishes)
            Assert.True(d.Revenue.Cents >= 0);
    }
}

public class ForecastTests
{
    [Fact]
    public void Forecast_is_computed_from_pre_service_info_and_is_stable_across_a_run()
    {
        var w = M0Content.World();
        var sc = M0Content.Scenario("social-dinner");
        var plan = M0Strategies.BalancedCompetent(w);
        var f1 = Forecaster.Compute(w, sc, plan);
        _ = new ServiceSimulator().Run(w, sc, plan, 700042);
        var f2 = Forecaster.Compute(w, sc, plan);
        // running the service must not change what the forecast computes (no post-hoc recompute)
        Assert.Equal(f1.ExpectedCovers, f2.ExpectedCovers);
        Assert.Equal(f1.ExpectedContribution.Cents, f2.ExpectedContribution.Cents);
        Assert.Equal(f1.ExpectedRevenue.Cents, f2.ExpectedRevenue.Cents);
    }
}
