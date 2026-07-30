namespace RestaurantSim.Core;

/// <summary>
/// The result of the menu-responsive demand model: how much of each segment's market pool is attracted to
/// the restaurant (consideration), the resulting arrival MIX (composition), and the aggregate conversion
/// that drives arrival VOLUME. Computed from pre-commit information only, so the forecaster and the live
/// simulator share it. See docs/design/M0-DEMAND-REWRITE-CONTRACT.md.
/// </summary>
public readonly record struct CapturedDemand(
    int[] ConsiderationBp,     // per segment: capture rate of that segment's market pool (bp, 0..10000)
    int[] CompositionBp,       // per segment: share of the CAPTURED arrival mix (sums ~10000)
    int AggregateConversionBp  // captured parties / market-pool parties (bp); drives the arrival-curve volume
);

/// <summary>
/// Menu-responsive pre-service demand model shared by the live simulator and the forecaster. A restaurant's
/// menu, prices and (implied) operation shape WHO chooses to visit and HOW MANY — not just how many. Purchase
/// (whether a seated cover orders a given dish) stays separate and unchanged in the simulator's PickBest;
/// a customer may choose the restaurant and still reject an overpriced dish.
/// </summary>
public static class DemandModel
{
    /// <summary>
    /// Suitability of one dish to one segment: appeal x price-acceptance (WTP resistance x affordability),
    /// in basis points 0..10000. This is the same acceptance the purchase model uses, so consideration and
    /// ordering agree on what a segment finds attractive and affordable.
    /// </summary>
    private static int SuitBp(RecipeDef r, SegmentDef seg, long price)
    {
        int appealBp = r.Appeal[(int)seg.Id] * 10;                    // 0..10000
        int resist = PriceModel.ResistBp(price, PriceModel.Wtp(r, seg), seg.PriceSensitivityBp);
        int afford = PriceModel.AffordBp(price, seg.BudgetPerCoverCents, seg.PriceSensitivityBp);
        int accept = (int)FixedMath.MulDivRound(resist, afford, FixedMath.Bp);
        return (int)FixedMath.MulDivRound(appealBp, accept, FixedMath.Bp);
    }

    /// <summary>x/(x+k) in basis points: smooth diminishing returns, no cliff. 0 at x=0, ->10000 as x grows.</summary>
    private static int Saturate(long x, int k) => x <= 0 ? 0 : (int)FixedMath.MulDivRound(FixedMath.Bp, x, x + k);

    private static int PriceTier(long price)
        => price >= Tuning.ConsiderTierPremiumCents ? 2 : price >= Tuning.ConsiderTierMidCents ? 1 : 0;

    /// <summary>
    /// Menu-responsive consideration. For each segment: depth (the bp-sum of SUITABLE MAINS — a meal needs a
    /// main, and one anchor gives only partial pull), positioning FOCUS (the share of the menu's total suitable
    /// draw that is this segment's — a menu centred on the segment reads as its destination), and experience
    /// VARIETY (breadth of suitable options across courses and price tiers). The segment's BreadthAffinityBp
    /// blends focus and variety: pole occasions reward focus, variety-seeking occasions reward variety. The
    /// result sets both arrival volume and composition. All smooth, integer, name-agnostic.
    /// </summary>
    public static CapturedDemand Capture(M0World world, MarketScenario sc, ServicePlan plan)
    {
        int S = sc.SegmentMixBp.Length;
        var menu = plan.Menu.ToDictionary(m => m.RecipeId, m => m.PriceCents);
        var recipes = plan.Menu.Select(m => world.Recipe(m.RecipeId)).ToList();
        var mains = recipes.Where(r => r.Course == Course.Main).ToList();
        var consideration = new int[S];
        long[] considerRaw;

        if (mains.Count > 0)
        {
            var depth = new long[S];
            var varScore = new long[S];
            for (int s = 0; s < S; s++)
            {
                var seg = world.Segment((SegmentId)s);
                foreach (var r in mains) depth[s] += SuitBp(r, seg, menu[r.Id]);        // destination pull
                int coursesCovered = 0, tierMask = 0, suitableCount = 0;                // varied-experience breadth
                for (int c = 0; c < 3; c++)
                {
                    bool courseHasSuitable = false;
                    foreach (var r in recipes)
                    {
                        if ((int)r.Course != c) continue;
                        if (SuitBp(r, seg, menu[r.Id]) >= Tuning.ConsiderSuitableThresholdBp)
                        { courseHasSuitable = true; suitableCount++; tierMask |= 1 << PriceTier(menu[r.Id]); }
                    }
                    if (courseHasSuitable) coursesCovered++;
                }
                int tiers = ((tierMask >> 0) & 1) + ((tierMask >> 1) & 1) + ((tierMask >> 2) & 1);
                varScore[s] = (long)coursesCovered * Tuning.ConsiderVarietyCourseW
                            + (long)tiers * Tuning.ConsiderVarietyTierW
                            + (long)Math.Min(suitableCount, Tuning.ConsiderVarietyCountCap) * Tuning.ConsiderVarietyCountW;
            }
            long totalDepth = 0; for (int s = 0; s < S; s++) totalDepth += depth[s];
            // Representative price position: the menu's TYPICAL main price (mean, so a single cheap filler
            // cannot disguise a mostly-expensive menu). A segment scanning a menu whose typical main is above
            // its budget perceives "not my kind of place" even if one affordable dish exists (§7 expected basket).
            long meanMainPrice = 0; foreach (var r in mains) meanMainPrice += menu[r.Id]; meanMainPrice /= mains.Count;
            considerRaw = new long[S];
            for (int s = 0; s < S; s++)
            {
                var seg = world.Segment((SegmentId)s);
                // Depth saturation scaled by the segment's quality expectation: a discerning segment (high
                // qExp) needs MORE suitable depth to treat the restaurant as its destination — a lone premium
                // anchor does not make a shallow menu an enthusiast destination (§6, §16). Value diners, who are
                // undemanding on quality, saturate on fewer options.
                int kDepthS = (int)FixedMath.MulDivRound(Tuning.ConsiderDepthK, seg.QualityExpectation, Tuning.ConsiderDepthQRef);
                int depthTerm = Saturate(depth[s], kDepthS);
                // Positioning: the share of the menu's total suitable draw that is this segment's — a menu
                // centred on the segment reads as its destination; a menu split across poles draws each weakly.
                int focus = totalDepth > 0 ? (int)FixedMath.MulDivRound(FixedMath.Bp, depth[s], totalDepth) : 0;
                int variety = Saturate(varScore[s], Tuning.ConsiderVarietyK);
                int bAff = seg.BreadthAffinityBp;
                int occasion = (int)(((long)(FixedMath.Bp - bAff) * focus + (long)bAff * variety) / FixedMath.Bp);
                int posFit = PriceModel.AffordBp(meanMainPrice, seg.BudgetPerCoverCents, seg.PriceSensitivityBp);
                long c = (long)depthTerm * occasion / FixedMath.Bp;                     // depth-gated occasion fit (0..Bp)
                c = c * posFit / FixedMath.Bp;                                          // gated by representative price position
                // RAW consideration (may exceed Bp) drives arrival COMPOSITION as pure ratios, so the fill gain
                // never distorts the attracted mix via clamping. The clamped value is only for display/tests.
                considerRaw[s] = Math.Max(Tuning.ConsiderationFloorBp, c * Tuning.ConsiderGainBp / FixedMath.Bp);
                consideration[s] = (int)FixedMath.Clamp(considerRaw[s], Tuning.ConsiderationFloorBp, FixedMath.Bp);
            }
        }
        else
        {
            considerRaw = new long[S];
            for (int s = 0; s < S; s++) { consideration[s] = Tuning.ConsiderationFloorBp; considerRaw[s] = Tuning.ConsiderationFloorBp; }
        }

        // Captured weight per segment = pool share x RAW consideration. Volume (aggregate conversion) clamps to
        // [floor, Bp]; composition is the undistorted ratio of captured weights.
        var w = new long[S]; long wsum = 0;
        for (int s = 0; s < S; s++) { w[s] = (long)sc.SegmentMixBp[s] * considerRaw[s]; wsum += w[s]; }
        int aggConv = (int)FixedMath.Clamp(wsum / FixedMath.Bp, Tuning.ConsiderationFloorBp, FixedMath.Bp);
        var comp = new int[S];
        if (wsum > 0) for (int s = 0; s < S; s++) comp[s] = (int)FixedMath.MulDivRound(FixedMath.Bp, w[s], wsum);
        else for (int s = 0; s < S; s++) comp[s] = sc.SegmentMixBp[s];
        return new CapturedDemand(consideration, comp, aggConv);
    }

    /// <summary>Aggregate attempted-visit conversion for this market and plan (drives arrival volume).</summary>
    public static int ConversionBp(M0World world, MarketScenario sc, ServicePlan plan)
        => Capture(world, sc, plan).AggregateConversionBp;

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
