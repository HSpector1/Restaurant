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

        long expectedCovers = Math.Max(0, Math.Min(attemptedCovers, Math.Min(kitchenCoverCap, seatCoverCap)));

        // average check per cover
        long AvgPrice(List<RecipeDef> list) => list.Count == 0 ? 0 : list.Sum(r => menu[r.Id]) / list.Count;
        long AvgIng(List<RecipeDef> list) => list.Count == 0 ? 0 : list.Sum(r => r.IngredientCostCents) / list.Count;
        long checkPerCover = AvgPrice(mains)
            + (starters.Count > 0 ? AvgPrice(starters) * (int)starterProb / FixedMath.Bp : 0)
            + (desserts.Count > 0 ? AvgPrice(desserts) * (int)dessertProb / FixedMath.Bp : 0);
        long ingPerCover = AvgIng(mains)
            + (starters.Count > 0 ? AvgIng(starters) * (int)starterProb / FixedMath.Bp : 0)
            + (desserts.Count > 0 ? AvgIng(desserts) * (int)dessertProb / FixedMath.Bp : 0);

        var revenue = new Money(expectedCovers * checkPerCover);
        var ingredient = new Money(expectedCovers * ingPerCover);
        Money labor = Money.Zero;
        foreach (var (empId, asg) in plan.Assignments) if (asg != Assignment.Off) labor += new Money(world.Employee(empId).WageCents);
        var contribution = revenue - ingredient - labor - world.FixedOverheadPerService;

        // confidence band: wider if demand ~ capacity (queue nonlinearity) or if there is no FOH
        bool capacityBound = expectedCovers < attemptedCovers;
        int fohCount = plan.Assignments.Count(kv => kv.Value == Assignment.FrontOfHouse);
        int bandBp = 2200 + (capacityBound ? 900 : 0) + (fohCount == 0 ? 1500 : 0) + complexityBp / 4;
        bandBp = FixedMath.Clamp(bandBp, 1500, 6000);

        var revLow = revenue.ApplyBp(FixedMath.Bp - bandBp);
        var revHigh = revenue.ApplyBp(FixedMath.Bp + bandBp);
        var contribLow = revLow - ingredient.ApplyBp(FixedMath.Bp - bandBp) - labor - world.FixedOverheadPerService;
        var contribHigh = revHigh - ingredient.ApplyBp(FixedMath.Bp + bandBp) - labor - world.FixedOverheadPerService;

        string binding = expectedCovers == attemptedCovers ? "attempted demand (market/pricing)"
            : (kitchenCoverCap <= seatCoverCap ? "kitchen throughput" : "seating capacity");

        var assumptions = new List<string>
        {
            $"Conversion of attempted visits: {conversionBp / 100}% (menu fit & pricing vs this market).",
            $"Expected attempted parties: {attempts} (~{attemptedCovers} covers at mean size {meanSizeX10 / 10}.{meanSizeX10 % 10}).",
            $"Binding constraint at commit: {binding}.",
            $"Expected served covers: {expectedCovers}; expected check/cover: {new Money(checkPerCover)}.",
            $"Menu complexity load: +{complexityBp / 100}% ticket work.",
        };

        return new ForecastSnapshot((int)expectedCovers, revenue, contribution, contribLow, contribHigh,
            FixedMath.Bp - bandBp, assumptions);
    }

    private static IEnumerable<EmployeeDef> KitchenCrew(M0World world, ServicePlan plan, StationId station)
    {
        foreach (var (empId, asg) in plan.Assignments)
            if (Stations.ToStation(asg) == station) yield return world.Employee(empId);
    }
}
