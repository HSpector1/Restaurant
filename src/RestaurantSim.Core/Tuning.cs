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

    /// <summary>Approximate minutes a party occupies its seats, used only by the forecaster's turn estimate.</summary>
    public const int ForecastAvgDwellMin = 34;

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
