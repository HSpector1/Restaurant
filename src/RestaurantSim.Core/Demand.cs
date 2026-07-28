namespace RestaurantSim.Core;

/// <summary>
/// Pre-service demand model shared by the live simulator and the forecaster, so the forecast is
/// computed from the same assumptions the service will use (only pre-commit information).
/// </summary>
public static class DemandModel
{
    /// <summary>How attempted visits scale with menu fit and pricing for this market (basis points).</summary>
    public static int ConversionBp(M0World world, MarketScenario sc, ServicePlan plan)
    {
        var menu = plan.Menu.ToDictionary(m => m.RecipeId, m => m.PriceCents);
        var mains = plan.Menu.Select(m => world.Recipe(m.RecipeId)).Where(r => r.Course == Course.Main).ToList();
        if (mains.Count == 0) return 300;
        long conv = 0;
        for (int s = 0; s < sc.SegmentMixBp.Length; s++)
        {
            var seg = world.Segment((SegmentId)s);
            int bestAppeal = mains.Max(r => r.Appeal[s]);
            long budgetMain = seg.BudgetPerCoverCents * 6 / 10;
            var top = mains.OrderByDescending(r => r.Appeal[s]).ThenBy(r => r.Id).First();
            long typicalMainPrice = menu[top.Id];
            int appealFactor = FixedMath.Clamp(bestAppeal * 10, 2000, 10000);
            int overBp = (int)Math.Max(0, FixedMath.MulDivRound(typicalMainPrice, FixedMath.Bp, Math.Max(1, budgetMain)) - FixedMath.Bp);
            int priceFactor = FixedMath.Clamp(FixedMath.Bp - overBp * seg.PriceSensitivityBp / FixedMath.Bp, 800, 10000);
            int segConv = (int)FixedMath.MulDivRound(9000L * appealFactor / FixedMath.Bp * priceFactor, 1, FixedMath.Bp);
            conv += (long)sc.SegmentMixBp[s] * segConv;
        }
        return FixedMath.Clamp((int)(conv / FixedMath.Bp), 300, 9800);
    }

    /// <summary>Per-minute arrival intensity in milli-parties (expected parties x1000), triangular.</summary>
    public static int[] ArrivalCurve(MarketScenario sc, int conversionBp)
    {
        int n = sc.ServiceMinutes;
        var w = new int[n];
        int peak = FixedMath.Clamp(n * sc.PeakFractionBp / FixedMath.Bp, 1, n - 1);
        long sum = 0;
        for (int m = 0; m < n; m++)
        {
            int dist = m <= peak ? (m * 1000 / Math.Max(1, peak)) : (1000 - (m - peak) * 1000 / Math.Max(1, n - peak));
            w[m] = Math.Max(50, dist); sum += w[m];
        }
        long totalMilli = (long)sc.ExpectedArrivals * 1000 * conversionBp / FixedMath.Bp;
        var intensity = new int[n];
        for (int m = 0; m < n; m++) intensity[m] = (int)FixedMath.MulDivRound(totalMilli * w[m], 1, sum);
        return intensity;
    }

    public static int ExpectedAttemptedParties(M0World world, MarketScenario sc, ServicePlan plan)
        => (int)FixedMath.MulDivRound(sc.ExpectedArrivals, ConversionBp(world, sc, plan), FixedMath.Bp);
}
