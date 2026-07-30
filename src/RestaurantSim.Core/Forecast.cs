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

        // Menu-responsive demand: the SAME authoritative Capture the simulator uses, so the forecast's volume
        // AND its attracted composition match the service (no second economic model). Course probabilities and
        // the order model below weight by the CAPTURED composition (who is attracted), not the raw market pool.
        var captured = DemandModel.Capture(world, sc, plan);
        int conversionBp = captured.AggregateConversionBp;
        int[] compBp = captured.CompositionBp;
        int attempts = (int)FixedMath.MulDivRound(sc.ExpectedArrivals, conversionBp, FixedMath.Bp);
        int meanSizeX10 = sc.PartySizeMeanX10;
        long attemptedCovers = (long)attempts * meanSizeX10 / 10;

        // expected dishes per cover from CAPTURED-composition-weighted course probabilities
        long starterProb = 0, dessertProb = 0;
        for (int s = 0; s < compBp.Length; s++)
        {
            var seg = world.Segment((SegmentId)s);
            starterProb += (long)compBp[s] * seg.StarterProbBp;
            dessertProb += (long)compBp[s] * seg.DessertProbBp;
        }
        starterProb /= FixedMath.Bp; dessertProb /= FixedMath.Bp; // now in bp
        int dishesPerCoverBp = FixedMath.Bp + (starters.Count > 0 ? (int)starterProb : 0) + (desserts.Count > 0 ? (int)dessertProb : 0);

        // menu complexity (mirror simulator)
        int menuSize = recipes.Count;
        int avgPrep = menuSize == 0 ? 0 : (int)(recipes.Sum(r => (long)r.PrepComplexity) / menuSize);
        int complexityBp = Tuning.ComplexityBp(menuSize, avgPrep);

        // Kitchen cover capacity = the PER-STATION bottleneck, not an average over all stations. The
        // previous averaged cap never saw the true station wall (e.g. two mains on the grill), so it read
        // too high and never bound, which let extra seats look free. (audit H3 forecast capacity fix)
        int numMains = mains.Count, numStarters = starters.Count, numDesserts = desserts.Count;
        long kitchenCoverCap = long.MaxValue;
        for (int i = 0; i < Stations.Count; i++)
        {
            long stationWork = 0; // bp-minutes available at this station over the service
            foreach (var e in KitchenCrew(world, plan, (StationId)i))
                stationWork += (long)sc.ServiceMinutes * e.SpeedBp * e.StationFit[i] / 1000 * Tuning.SlotsPerCook;
            long workPerCover = 0; // expected bp-minutes of THIS station's work per cover
            foreach (var r in recipes.Where(r => r.Station == (StationId)i))
            {
                int probBp = r.Course == Course.Main ? FixedMath.Bp / Math.Max(1, numMains)
                    : r.Course == Course.Starter ? (int)starterProb / Math.Max(1, numStarters)
                    : (int)dessertProb / Math.Max(1, numDesserts);
                long dishWork = (long)r.ActiveMinutes * FixedMath.Bp * (FixedMath.Bp + complexityBp) / FixedMath.Bp;
                workPerCover += FixedMath.MulDivRound(dishWork, probBp, FixedMath.Bp);
            }
            if (workPerCover > 0) // an empty station is not a constraint
            {
                long stationCoverCap = stationWork / workPerCover;
                if (stationCoverCap < kitchenCoverCap) kitchenCoverCap = stationCoverCap;
            }
        }
        if (kitchenCoverCap == long.MaxValue) kitchenCoverCap = 0; // no staffed station with dishes

        // seat cover capacity — dwell scales with the captured mix's expected course count (MED-ECON-1), using
        // the SAME Tuning.SeatEatMin the simulator uses, so a premium/high-course menu turns fewer tables.
        // expectedCoursesX10 = expected courses per cover x 10 (dishesPerCoverBp is 1 main + P(starter) + P(dessert)).
        int expectedCoursesX10 = (int)((long)dishesPerCoverBp * 10 / FixedMath.Bp);
        int avgDwell = Tuning.ForecastNonEatDwellMin + Tuning.SeatEatMin(expectedCoursesX10);
        long seatCoverCap = (long)plan.Seats * sc.ServiceMinutes / avgDwell;

        // "Demand opportunity" is the average-capacity, zero-loss ceiling. It is NOT what completes.
        long demandOpportunity = Math.Max(0, Math.Min(attemptedCovers, Math.Min(kitchenCoverCap, seatCoverCap)));

        // Realization: peaking + walkouts/comps mean fewer covers complete than the ceiling. It is keyed
        // off KITCHEN throughput ONLY (not min(kitchen,seat)), so adding seats past the kitchen wall cannot
        // raise realization or expected completed covers. (audit H3 seat-direction fix)
        int realizationBp = RealizationBp(sc, conversionBp, meanSizeX10, kitchenCoverCap);
        long expectedCompleted = FixedMath.MulDivRound(demandOpportunity, realizationBp, FixedMath.Bp);

        // Order model: mirror PickBest at the segment level so the forecast's price response matches the sim.
        // For each segment we reuse the SAME primitives — WTP resistance (which shifts a cover toward cheaper
        // dishes), menu coherence, and per-cover affordability vs the segment budget (which decides whether a
        // cover can order at all). Two distinct effects: (1) the realized CHECK is a utility-weighted average, so
        // raising every price shifts orders to cheaper dishes and the check rises sub-proportionally; (2) an
        // affordability/utility ORDER YIELD drops only when a segment's best main is genuinely unaffordable
        // (value diners on a premium menu), so covers fall. A well-priced menu yields ~100% at full check.
        long menuMedianPrice = MenuMedian(plan.Menu);
        long AvgIng(List<RecipeDef> list) => list.Count == 0 ? 0 : list.Sum(r => r.IngredientCostCents) / list.Count;
        // course realized (utility-weighted) price + best-main utility, per segment
        (long price, int bestU) CourseModel(List<RecipeDef> list, SegmentDef seg, long remaining)
        {
            long wSum = 0, wpSum = 0; int bestU = 0;
            foreach (var r in list)
            {
                long price = menu[r.Id];
                int resist = PriceModel.ResistBp(price, PriceModel.Wtp(r, seg), seg.PriceSensitivityBp);
                int coh = Tuning.CoherenceWeightBp(price, menuMedianPrice, seg.PriceSensitivityBp);
                int afford = PriceModel.AffordBp(price, remaining, seg.PriceSensitivityBp);
                long acc = (long)resist * coh / FixedMath.Bp * afford / FixedMath.Bp;      // combined acceptance (bp)
                long u = (long)r.Appeal[(int)seg.Id] * acc / FixedMath.Bp;                 // appeal-weighted utility
                if (u > bestU) bestU = (int)u;
                long w = u * u;                                                            // matches PickBest weighting
                wSum += w; wpSum += w * price;
            }
            long p = wSum > 0 ? wpSum / wSum : (list.Count > 0 ? menu[list[0].Id] : 0);
            return (p, bestU);
        }
        long checkAcc = 0, ingAcc = 0, yieldAcc = 0;
        for (int s = 0; s < compBp.Length; s++)
        {
            var seg = world.Segment((SegmentId)s);
            var (mainP, mainU) = CourseModel(mains, seg, seg.BudgetPerCoverCents);
            long remaining = Math.Max(0, seg.BudgetPerCoverCents - mainP);
            long check = mainP;
            if (starters.Count > 0) { var (sp, _) = CourseModel(starters, seg, remaining); check += sp * seg.StarterProbBp / FixedMath.Bp; remaining = Math.Max(0, remaining - sp * seg.StarterProbBp / FixedMath.Bp); }
            if (desserts.Count > 0) { var (dp, _) = CourseModel(desserts, seg, remaining); check += dp * seg.DessertProbBp / FixedMath.Bp; }
            // order yield: a smooth step around the sim's MinOrderUtility floor — covers hold near 100% until the
            // best main becomes unaffordable/over-WTP (then they walk without ordering).
            int orderProb = (int)FixedMath.Clamp(FixedMath.MulDivRound(FixedMath.Bp, mainU - Tuning.MinOrderUtility / 2, Tuning.MinOrderUtility),
                Tuning.ForecastOrderYieldFloorBp, FixedMath.Bp);
            checkAcc += (long)compBp[s] * orderProb / FixedMath.Bp * check;
            ingAcc += (long)compBp[s] * orderProb / FixedMath.Bp
                * (AvgIng(mains) + (starters.Count > 0 ? AvgIng(starters) * (int)starterProb / FixedMath.Bp : 0)
                    + (desserts.Count > 0 ? AvgIng(desserts) * (int)dessertProb / FixedMath.Bp : 0));
            yieldAcc += (long)compBp[s] * orderProb;
        }
        int orderYieldBp = (int)FixedMath.Clamp(yieldAcc / FixedMath.Bp, Tuning.ForecastOrderYieldFloorBp, FixedMath.Bp);
        // check/ing already fold order yield in (per SEATED cover); divide out to express per ORDERING cover
        long checkPerCover = orderYieldBp > 0 ? FixedMath.MulDivRound(checkAcc / FixedMath.Bp, FixedMath.Bp, orderYieldBp) : 0;
        long ingPerCover = orderYieldBp > 0 ? FixedMath.MulDivRound(ingAcc / FixedMath.Bp, FixedMath.Bp, orderYieldBp) : 0;
        expectedCompleted = FixedMath.MulDivRound(expectedCompleted, orderYieldBp, FixedMath.Bp);

        // Expected execution losses (comps) — the biggest un-modeled contribution drain. A comped dish
        // still costs ingredients but earns no revenue, so it hits contribution directly. Estimate a comp
        // rate from crew reliability, menu complexity, and peak overload; keep ingredient on all dishes.
        int dishesPerCoverBpLocal = dishesPerCoverBp;
        long expectedDishes = FixedMath.MulDivRound(expectedCompleted, dishesPerCoverBpLocal, FixedMath.Bp);
        int avgKitchenRelBp = AvgKitchenReliabilityBp(world, plan);
        int overPct = PeakOverPct(sc, conversionBp, meanSizeX10, kitchenCoverCap);
        int compRateBp = FixedMath.Clamp((FixedMath.Bp - avgKitchenRelBp) + complexityBp / 2 + overPct * 18, 0, 3200);
        long expectedComps = FixedMath.MulDivRound(expectedDishes, compRateBp, FixedMath.Bp);
        long avgDishPrice = dishesPerCoverBpLocal == 0 ? 0 : FixedMath.MulDivRound(checkPerCover, FixedMath.Bp, dishesPerCoverBpLocal);
        long compLoss = expectedComps * avgDishPrice;

        var revenue = new Money(Math.Max(0, expectedCompleted * checkPerCover - compLoss));
        var ingredient = new Money(expectedCompleted * ingPerCover);
        Money labor = Money.Zero;
        foreach (var (empId, asg) in plan.Assignments) if (asg != Assignment.Off) labor += new Money(world.Employee(empId).WageCents);

        // Over-acceptance waste: covers that get SEATED but exceed what the kitchen can serve walk out after
        // their dishes are started, so their ingredients are sunk for no revenue. This makes MORE seats than
        // the kitchen can serve REDUCE contribution (and fewer seats, when kitchen-bound, raise it). (audit H3)
        // Seats above the kitchen wall create peak crowding proportional to the seat surplus, but only when
        // demand actually pressures the kitchen (slack demand wastes nothing). So more seats -> more waste,
        // fewer seats -> less, even when total attempted demand is unchanged.
        long overSeats = Math.Max(0, seatCoverCap - kitchenCoverCap);
        int demandPressureBp = (int)FixedMath.Clamp(FixedMath.MulDivRound(attemptedCovers, FixedMath.Bp, Math.Max(1, kitchenCoverCap)), 0, FixedMath.Bp);
        long wasteCovers = FixedMath.MulDivRound(overSeats, demandPressureBp, FixedMath.Bp);
        var overAcceptCost = new Money(FixedMath.MulDivRound(wasteCovers * ingPerCover, Tuning.ForecastOverAcceptWasteBp, FixedMath.Bp));
        var contribution = revenue - ingredient - labor - world.FixedOverheadPerService - overAcceptCost;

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

        // Per-segment attraction (H-LEG-1): expose WHO the plan attracts. Largest-remainder reconciliation so the
        // pool column sums exactly to ExpectedArrivals and the attracted column exactly to attempts.
        int S = sc.SegmentMixBp.Length;
        var segAttr = new List<SegmentAttraction>(S);
        int poolAcc = 0, partyAcc = 0;
        for (int s = 0; s < S; s++)
        {
            var seg = world.Segment((SegmentId)s);
            int pool = s < S - 1 ? (int)FixedMath.MulDivRound(sc.ExpectedArrivals, sc.SegmentMixBp[s], FixedMath.Bp) : sc.ExpectedArrivals - poolAcc;
            int party = s < S - 1 ? (int)FixedMath.MulDivRound(attempts, compBp[s], FixedMath.Bp) : attempts - partyAcc;
            poolAcc += pool; partyAcc += party;
            segAttr.Add(new SegmentAttraction((SegmentId)s, seg.Name, pool, captured.ConsiderationBp[s], compBp[s], party));
        }
        var attractionNotes = AttractionNotes(sc, segAttr, kitchenCoverCap, meanSizeX10);

        return new ForecastSnapshot((int)demandOpportunity, (int)expectedCompleted, revenue, contribution,
            contribLow, contribHigh, confidenceBp, assumptions, segAttr, attractionNotes);
    }

    /// <summary>One or two plain-language attraction observations derived from the actual per-segment forecast
    /// (never generic-to-every-plan). H-LEG-1.</summary>
    private static List<string> AttractionNotes(MarketScenario sc, List<SegmentAttraction> a, long kitchenCoverCap, int meanSizeX10)
    {
        var notes = new List<string>();
        int MarketPct(int poolParties) => (int)((long)poolParties * 100 / Math.Max(1, sc.ExpectedArrivals));
        var top = a.OrderByDescending(x => x.ConsiderationBp).ThenBy(x => (int)x.Id).First();
        var dominant = a.OrderByDescending(x => x.CompositionBp).ThenBy(x => (int)x.Id).First();
        var ignored = a.Where(x => x.ConsiderationBp <= Tuning.ConsiderationFloorBp * 3 && x.PoolParties > 0)
                       .OrderByDescending(x => x.PoolParties).ThenBy(x => (int)x.Id).FirstOrDefault();
        if (ignored != null && ignored.Id != top.Id)
            notes.Add($"This plan barely registers with {ignored.Name.ToLowerInvariant()}: only {ignored.ConsiderationBp / 100}% considered it, so they are just {ignored.CompositionBp / 100}% of arrivals despite being {MarketPct(ignored.PoolParties)}% of this market.");
        else if (dominant.CompositionBp >= 5000)
            notes.Add($"Your attracted crowd is mostly {dominant.Name.ToLowerInvariant()} ({dominant.CompositionBp / 100}% of arrivals); service will be tuned to their budget and patience, not the market average.");
        else
            notes.Add($"Your strongest pull is {top.Name.ToLowerInvariant()} ({top.ConsiderationBp / 100}% of that crowd considered you); they are {top.CompositionBp / 100}% of who walks in.");
        long attractedCovers = a.Sum(x => (long)x.Parties) * meanSizeX10 / 10;
        if (kitchenCoverCap > 0 && attractedCovers > kitchenCoverCap * 12 / 10)
            notes.Add("You are likely to attract more customers than the kitchen can serve — expect walkouts unless you add capacity or narrow the menu's appeal.");
        return notes;
    }

    /// <summary>
    /// Fraction (bp) of the average-capacity ceiling that actually completes. Keyed on peaking: the ratio
    /// of peak-minute cover demand to the binding per-minute capacity. Pure function of numeric inputs;
    /// no branching on scenario or strategy names.
    /// </summary>
    public static int RealizationBp(MarketScenario sc, int conversionBp, int meanSizeX10, long kitchenCoverCap)
    {
        int overPct = PeakOverPct(sc, conversionBp, meanSizeX10, kitchenCoverCap);
        return FixedMath.Clamp(Tuning.ForecastRealizationBaseBp - overPct * Tuning.ForecastRealizationPeakPenaltyBp,
            Tuning.ForecastRealizationFloorBp, Tuning.ForecastRealizationBaseBp);
    }

    /// <summary>Median menu price (upper-middle for even counts), matching the simulator's coherence anchor.</summary>
    private static long MenuMedian(IReadOnlyList<MenuItem> items)
    {
        if (items.Count == 0) return 0;
        var p = items.Select(m => m.PriceCents).OrderBy(x => x).ToList();
        return p[p.Count / 2];
    }

    /// <summary>How many percent the peak-minute cover demand exceeds the binding per-minute capacity (0 if it fits).</summary>
    private static int PeakOverPct(MarketScenario sc, int conversionBp, int meanSizeX10, long kitchenCoverCap)
    {
        var curve = DemandModel.ArrivalCurve(sc, conversionBp);
        int peakIntensityMilli = 0;
        foreach (var v in curve) if (v > peakIntensityMilli) peakIntensityMilli = v;
        long peakCoversPerMinX1000 = (long)peakIntensityMilli * meanSizeX10 / 10;
        long bindingPerMinX1000 = kitchenCoverCap * 1000 / Math.Max(1, sc.ServiceMinutes);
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
