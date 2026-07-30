namespace RestaurantSim.Core;

/// <summary>
/// Shared M0 tuning constants used by BOTH the live simulator and the forecaster, so the two
/// agree on capacity assumptions. Named on purpose; never inline a number that has a meaning.
/// </summary>
public static class Tuning
{
    /// <summary>
    /// Concurrent dishes a single cook oversees at a station. A cook is not hands-on every second of
    /// a dish's cook time (searing, roasting, resting are largely passive), so one cook advances
    /// several covers at once. This is the M0 abstraction of active-vs-passive cook time.
    /// </summary>
    public const int SlotsPerCook = 4;

    // --- Dining duration (MED-ECON-1): seat occupancy scales with COURSE COUNT, shared by sim and forecast ---
    // A one-course lunch turns the table faster than a three-course dinner, so a premium multi-course meal
    // consumes more seat capacity (it no longer gets its high check for near-free seat time). Model A: a fixed
    // seat-settle/pay overhead plus a flat increment per DISTINCT course present. 1-course = 12 (== the legacy
    // flat EatMin, so all-one-course services are byte-identical), 2-course = 18, 3-course = 24. Integer only.
    public const int EatBaseMin = 6;        // course-independent seat overhead (settle + pay)
    public const int EatPerCourseMin = 6;   // added per distinct course present
    public const int EatMinFloor = 12;      // an ordering party never eats less than the legacy 12
    public const int EatMaxCeil = 30;       // upper guard (3-course = 24 sits below)
    // Forecast-side non-eating dwell (browse + order + cook + deliver slack); the total forecast dwell is this
    // plus the course-scaled eat window, so a higher-course captured mix turns fewer tables. Chosen so a typical
    // (~1.4-course) mix reproduces the prior flat ~34-minute dwell, preserving forecast calibration.
    public const int ForecastNonEatDwellMin = 20;

    /// <summary>
    /// Minutes a party spends eating as a function of its course count (coursesX10 = courses x 10, so a
    /// deterministic integer covers the sim's whole-course parties AND the forecast's fractional expected
    /// courses). Shared by ServiceSimulator and Forecaster so seat dwell can never drift between them.
    /// </summary>
    public static int SeatEatMin(int coursesX10)
        => FixedMath.Clamp(EatBaseMin + (int)FixedMath.MulDivRound(EatPerCourseMin, coursesX10, 10), EatMinFloor, EatMaxCeil);

    /// <summary>
    /// Menu-complexity load (basis points added to ticket work and mistake chance) as a function of
    /// menu breadth and average prep complexity. Shared so the simulator and forecaster never drift.
    /// A tight menu (&lt;=4 items) is free; a broad, prep-heavy menu pays a real throughput tax.
    /// </summary>
    public static int ComplexityBp(int menuSize, int avgPrep)
        => FixedMath.Clamp(Math.Max(0, menuSize - 4) * 300 + avgPrep * 5 / 10, 0, 6500);

    /// <summary>
    /// Menu-positioning coherence (master plan §10.6). A dish priced far above the menu's OWN median
    /// tier reads as an incoherent outlier and diners are more skeptical of ordering it, scaled by the
    /// segment's price sensitivity. Returns 10000bp (no change) at or below the threshold ratio, so a
    /// coherent menu is entirely unaffected; a value-chassis-plus-premium-anchor menu pays a real cost.
    /// This closes the H2 dominance exploit without any global nerf and without name branching.
    /// </summary>
    public const int CoherenceThresholdBp = 20000; // 2.00x the menu median price before skepticism starts

    // --- Forecast calibration (pre-service only; never affects the sim or checksum) ---
    // Realization: the fraction of the average-capacity ceiling that actually COMPLETES, after peaking
    // (triangular arrivals mean peak-minute demand exceeds capacity even when the average fits) and the
    // walkouts/comps that follow. ~0.90 when the peak fits capacity, falling as the peak oversubscribes it.
    public const int ForecastRealizationBaseBp = 9000;
    public const int ForecastRealizationFloorBp = 5600;
    public const int ForecastRealizationPeakPenaltyBp = 42; // bp of realization lost per 1% the peak exceeds capacity
    // Honest, downward-skewed contribution band, expressed as a fraction of expected REVENUE (contribution
    // swings with operating leverage). Wide and skewed low. ForecastStatedConfidenceBp is the MEASURED
    // coverage across strategies/markets, stated truthfully rather than aspirationally.
    public const int ForecastBandDownBp = 5800;
    public const int ForecastBandUpBp = 4800;
    public const int ForecastStatedConfidenceBp = 5500;  // stated below the measured held-out coverage
    public const int ForecastOverAcceptWasteBp = 8000;   // fraction of a wasted cover's ingredient charged when seats exceed the kitchen
    public const int ForecastOrderYieldFloorBp = 1000;   // seated covers never fully stop ordering (smooth floor on order yield)

    /// <summary>Below this appeal-utility a course is not ordered (shared by the sim's PickBest and the forecast).</summary>
    public const int MinOrderUtility = 110;

    /// <summary>
    /// Attraction floor for the causal report: below this fraction of the market pool actually attempting a
    /// visit, demand is judged ABNORMALLY weak (the menu/pricing is repelling visits). Under menu-responsive
    /// demand a well-fit menu attracts ~40-90% of its pool, so the floor is set low; only a genuinely repellent
    /// offer trips it. (Recalibrated for the demand rewrite; the old 70% assumed near-full conversion.)
    /// </summary>
    public const int WeakDemandCaptureFloorBp = 3500;

    // --- Single-service price elasticity (PriceModel) ---
    // Willingness-to-pay = suggested price x tolerance. Tolerance grows with a segment's premium-room
    // (10000 - price sensitivity) and with dish quality above a reference. Resistance above WTP is a
    // smooth hyperbolic decay whose steepness is the segment's price sensitivity. All name-agnostic.
    public const int PriceToleranceBaseBp = 6000;     // premium-room -> base tolerance above suggested price
    public const int PriceQualityRefLevel = 650;      // quality above this widens tolerance
    public const int PriceQualityToleranceDiv = 650;  // divisor scaling the quality tolerance bonus
    // Anchored so a MAXIMALLY price-sensitive diner (sens 10000) retains ~1/3 of demand at ~8% over WTP,
    // which makes premium pricing genuinely CONTEXTUAL: it wins the enthusiast market it fits and loses the
    // value lunch rush. Every value in [350,600] already defeats the uniform-overprice dominator, so
    // dominance does not pin this constant; the elasticity target does.
    public const int PriceResistScaleBp = 450;        // lower -> steeper resistance above WTP
    public const int PriceResistanceFloorBp = 300;    // demand never quite reaches zero (smooth asymptote)

    // --- Menu-responsive demand consideration (DemandModel.Capture; Candidate 1: relevant-option depth) ---
    // Per-segment consideration = ConsiderGain x depthTerm x occasion, where depthTerm saturates the bp-sum of
    // suitable mains (so one anchor gives partial, several give near-full "destination" pull), and occasion
    // blends positioning FOCUS (poles) with experience VARIETY (variety-seeking occasions) by the segment's
    // BreadthAffinityBp. All name-agnostic; sets arrival volume AND composition. See M0-DEMAND-REWRITE-CONTRACT.
    public const int ConsiderDepthK = 12000;             // suitable-mains bp-sum at which the depth term = 50% (at reference quality expectation)
    public const int ConsiderDepthQRef = 640;            // reference quality expectation; segments above it need more depth to be won
    public const int ConsiderGainBp = 26000;             // fill gain on depth-gated occasion fit (composition is ratio-preserving; this only sets volume)
    public const int ConsiderationFloorBp = 100;         // a sliver always considers (smooth; no zero-arrival degeneracy)
    public const int ConsiderSuitableThresholdBp = 1500; // appeal x acceptance above which a dish is a "suitable option"
    public const int ConsiderTierMidCents = 2500;        // price-tier bands (value / mid / premium) for variety breadth
    public const int ConsiderTierPremiumCents = 4500;
    public const int ConsiderVarietyK = 5200;            // varScore at which the variety term = 50%
    public const int ConsiderVarietyCourseW = 2000;      // varScore per suitable course covered (0..3)
    public const int ConsiderVarietyTierW = 1500;        // varScore per distinct suitable price tier (0..3)
    public const int ConsiderVarietyCountW = 500;        // varScore per suitable option...
    public const int ConsiderVarietyCountCap = 6;        // ...capped so filler cannot inflate variety without bound

    // --- Per-cover affordability (PriceModel.AffordBp) ---
    // A cover spends against its per-cover budget: a dish priced above the budget it has left is decreasingly
    // likely to be ordered, strictness scaled by price sensitivity. This is what makes a budget-constrained
    // market (value lunch) mechanically unable to buy a premium meal, distinct from per-dish WTP.
    public const int AffordScaleBp = 3000;            // lower -> stricter budget adherence above the budget
    public const int AffordFloorBp = 100;             // a sliver of indulgence remains (smooth asymptote)

    public static int CoherenceWeightBp(long dishPriceCents, long menuMedianPriceCents, int segPriceSensitivityBp)
    {
        if (menuMedianPriceCents <= 0) return FixedMath.Bp;
        int ratioBp = (int)FixedMath.MulDivRound(dishPriceCents, FixedMath.Bp, menuMedianPriceCents);
        if (ratioBp <= CoherenceThresholdBp) return FixedMath.Bp; // exactly identity below the threshold
        int excessBp = ratioBp - CoherenceThresholdBp;
        int penalty = (int)FixedMath.MulDivRound(excessBp, segPriceSensitivityBp, FixedMath.Bp);
        return FixedMath.Clamp(FixedMath.Bp - penalty, 1500, FixedMath.Bp);
    }
}
