namespace RestaurantSim.Core;

/// <summary>
/// Computes the immutable pre-service forecast from pre-commit information only. The result is
/// stored and compared against the actual; it is NEVER recomputed with post-service knowledge.
/// It is an analytic approximation, so forecast-vs-actual gaps are expected and informative.
/// </summary>
public static class Forecaster
{
    public static ForecastSnapshot Compute(M0World world, MarketScenario sc, ServicePlan plan)
    {
        var menu = plan.Menu.ToDictionary(m => m.RecipeId, m => m.PriceCents);
        var recipes = plan.Menu.Select(m => world.Recipe(m.RecipeId)).ToList();
        var mains = recipes.Where(r => r.Course == Course.Main).ToList();
        var starters = recipes.Where(r => r.Course == Course.Starter).ToList();
        var desserts = recipes.Where(r => r.Course == Course.Dessert).ToList();

        int conversionBp = DemandModel.ConversionBp(world, sc, plan);
        int attempts = DemandModel.ExpectedAttemptedParties(world, sc, plan);
        int meanSizeX10 = sc.PartySizeMeanX10;
        long attemptedCovers = (long)attempts * meanSizeX10 / 10;

        // expected dishes per cover from segment-mix-weighted course probabilities
        long starterProb = 0, dessertProb = 0;
        for (int s = 0; s < sc.SegmentMixBp.Length; s++)
        {
            var seg = world.Segment((SegmentId)s);
            starterProb += (long)sc.SegmentMixBp[s] * seg.StarterProbBp;
            dessertProb += (long)sc.SegmentMixBp[s] * seg.DessertProbBp;
        }
        starterProb /= FixedMath.Bp; dessertProb /= FixedMath.Bp; // now in bp
        int dishesPerCoverBp = FixedMath.Bp + (starters.Count > 0 ? (int)starterProb : 0) + (desserts.Count > 0 ? (int)dessertProb : 0);

        // menu complexity (mirror simulator)
        int menuSize = recipes.Count;
        int avgPrep = menuSize == 0 ? 0 : (int)(recipes.Sum(r => (long)r.PrepComplexity) / menuSize);
        int complexityBp = Tuning.ComplexityBp(menuSize, avgPrep);

        // kitchen cover capacity
        long kitchenWorkCapacity = 0; // bp-minutes over the service
        for (int i = 0; i < Stations.Count; i++)
        {
            foreach (var e in KitchenCrew(world, plan, (StationId)i))
                kitchenWorkCapacity += (long)sc.ServiceMinutes * e.SpeedBp * e.StationFit[i] / 1000 * Tuning.SlotsPerCook;
        }
        int avgActive = recipes.Count == 0 ? 10 : (int)(recipes.Sum(r => (long)r.ActiveMinutes) / recipes.Count);
        long workPerDish = (long)avgActive * FixedMath.Bp * (FixedMath.Bp + complexityBp) / FixedMath.Bp;
        long dishCapacity = workPerDish == 0 ? 0 : kitchenWorkCapacity / workPerDish;
        long kitchenCoverCap = dishesPerCoverBp == 0 ? 0 : dishCapacity * FixedMath.Bp / dishesPerCoverBp;

        // seat cover capacity
        int avgDwell = Tuning.ForecastAvgDwellMin;
        long seatCoverCap = (long)plan.Seats * sc.ServiceMinutes / avgDwell;

        // "Demand opportunity" is the average-capacity, zero-loss ceiling. It is NOT what completes.
        long demandOpportunity = Math.Max(0, Math.Min(attemptedCovers, Math.Min(kitchenCoverCap, seatCoverCap)));

        // Realization: peaking (arrivals cluster at the peak) plus walkouts/comps mean fewer covers
        // actually complete than the average-capacity ceiling. This de-biases the point estimate.
        int realizationBp = RealizationBp(sc, conversionBp, meanSizeX10, kitchenCoverCap, seatCoverCap);
        long expectedCompleted = FixedMath.MulDivRound(demandOpportunity, realizationBp, FixedMath.Bp);

        // average check per cover
        long AvgPrice(List<RecipeDef> list) => list.Count == 0 ? 0 : list.Sum(r => menu[r.Id]) / list.Count;
        long AvgIng(List<RecipeDef> list) => list.Count == 0 ? 0 : list.Sum(r => r.IngredientCostCents) / list.Count;
        long checkPerCover = AvgPrice(mains)
            + (starters.Count > 0 ? AvgPrice(starters) * (int)starterProb / FixedMath.Bp : 0)
            + (desserts.Count > 0 ? AvgPrice(desserts) * (int)dessertProb / FixedMath.Bp : 0);
        long ingPerCover = AvgIng(mains)
            + (starters.Count > 0 ? AvgIng(starters) * (int)starterProb / FixedMath.Bp : 0)
            + (desserts.Count > 0 ? AvgIng(desserts) * (int)dessertProb / FixedMath.Bp : 0);

        // Expected execution losses (comps) — the biggest un-modeled contribution drain. A comped dish
        // still costs ingredients but earns no revenue, so it hits contribution directly. Estimate a comp
        // rate from crew reliability, menu complexity, and peak overload; keep ingredient on all dishes.
        int dishesPerCoverBpLocal = dishesPerCoverBp;
        long expectedDishes = FixedMath.MulDivRound(expectedCompleted, dishesPerCoverBpLocal, FixedMath.Bp);
        int avgKitchenRelBp = AvgKitchenReliabilityBp(world, plan);
        int overPct = PeakOverPct(sc, conversionBp, meanSizeX10, kitchenCoverCap, seatCoverCap);
        int compRateBp = FixedMath.Clamp((FixedMath.Bp - avgKitchenRelBp) + complexityBp / 2 + overPct * 18, 0, 3200);
        long expectedComps = FixedMath.MulDivRound(expectedDishes, compRateBp, FixedMath.Bp);
        long avgDishPrice = dishesPerCoverBpLocal == 0 ? 0 : FixedMath.MulDivRound(checkPerCover, FixedMath.Bp, dishesPerCoverBpLocal);
        long compLoss = expectedComps * avgDishPrice;

        var revenue = new Money(Math.Max(0, expectedCompleted * checkPerCover - compLoss));
        var ingredient = new Money(expectedCompleted * ingPerCover);
        Money labor = Money.Zero;
        foreach (var (empId, asg) in plan.Assignments) if (asg != Assignment.Off) labor += new Money(world.Employee(empId).WageCents);
        var contribution = revenue - ingredient - labor - world.FixedOverheadPerService;

        // Honest, downward-skewed contribution band. Contribution swings with operating leverage, so the
        // band width scales with expected REVENUE (a more stable base than near-zero contribution), is
        // skewed low, and carries a fixed buffer so near-zero contributions still get a real interval.
        // ConfidenceBp is the MEASURED coverage across strategies/markets, not an aspiration
        // (see reports/balance/forecast-calibration.md).
        long width = revenue.Cents;
        long buffer = world.FixedOverheadPerService.Cents;
        var contribLow = new Money(contribution.Cents - FixedMath.MulDivRound(width, Tuning.ForecastBandDownBp, FixedMath.Bp) - buffer);
        var contribHigh = new Money(contribution.Cents + FixedMath.MulDivRound(width, Tuning.ForecastBandUpBp, FixedMath.Bp) + buffer / 2);
        int confidenceBp = Tuning.ForecastStatedConfidenceBp;

        string binding = demandOpportunity == attemptedCovers ? "attempted demand (market/pricing)"
            : (kitchenCoverCap <= seatCoverCap ? "kitchen throughput" : "seating capacity");

        var assumptions = new List<string>
        {
            $"Conversion of attempted visits: {conversionBp / 100}% (menu fit & pricing vs this market).",
            $"Demand opportunity (best case): ~{demandOpportunity} covers if every seated party completed; binding ceiling = {binding}.",
            $"Realization: ~{realizationBp / 100}% complete after peaking & walkouts -> ~{expectedCompleted} EXPECTED covers (check/cover {new Money(checkPerCover)}).",
            $"Menu complexity load: +{complexityBp / 100}% ticket work.",
            "Confidence is deliberately LOW: pre-service cannot see execution failures, patience walkouts, or peak-minute crowding; the range is wide and skewed low.",
        };

        return new ForecastSnapshot((int)demandOpportunity, (int)expectedCompleted, revenue, contribution,
            contribLow, contribHigh, confidenceBp, assumptions);
    }

    /// <summary>
    /// Fraction (bp) of the average-capacity ceiling that actually completes. Keyed on peaking: the ratio
    /// of peak-minute cover demand to the binding per-minute capacity. Pure function of numeric inputs;
    /// no branching on scenario or strategy names.
    /// </summary>
    public static int RealizationBp(MarketScenario sc, int conversionBp, int meanSizeX10, long kitchenCoverCap, long seatCoverCap)
    {
        int overPct = PeakOverPct(sc, conversionBp, meanSizeX10, kitchenCoverCap, seatCoverCap);
        return FixedMath.Clamp(Tuning.ForecastRealizationBaseBp - overPct * Tuning.ForecastRealizationPeakPenaltyBp,
            Tuning.ForecastRealizationFloorBp, Tuning.ForecastRealizationBaseBp);
    }

    /// <summary>How many percent the peak-minute cover demand exceeds the binding per-minute capacity (0 if it fits).</summary>
    private static int PeakOverPct(MarketScenario sc, int conversionBp, int meanSizeX10, long kitchenCoverCap, long seatCoverCap)
    {
        var curve = DemandModel.ArrivalCurve(sc, conversionBp);
        int peakIntensityMilli = 0;
        foreach (var v in curve) if (v > peakIntensityMilli) peakIntensityMilli = v;
        long peakCoversPerMinX1000 = (long)peakIntensityMilli * meanSizeX10 / 10;
        long bindingPerMinX1000 = Math.Min(kitchenCoverCap, seatCoverCap) * 1000 / Math.Max(1, sc.ServiceMinutes);
        if (bindingPerMinX1000 <= 0) return 100;
        int rhoBp = (int)FixedMath.MulDivRound(peakCoversPerMinX1000, FixedMath.Bp, bindingPerMinX1000);
        return Math.Max(0, (rhoBp - FixedMath.Bp) / 100);
    }

    private static int AvgKitchenReliabilityBp(M0World world, ServicePlan plan)
    {
        long sum = 0; int n = 0;
        foreach (var (empId, asg) in plan.Assignments)
            if (Stations.ToStation(asg) != null) { sum += world.Employee(empId).ReliabilityBp; n++; }
        return n == 0 ? FixedMath.Bp : (int)(sum / n);
    }

    private static IEnumerable<EmployeeDef> KitchenCrew(M0World world, ServicePlan plan, StationId station)
    {
        foreach (var (empId, asg) in plan.Assignments)
            if (Stations.ToStation(asg) == station) yield return world.Employee(empId);
    }
}
