namespace RestaurantSim.Core;

/// <summary>
/// Single-service price elasticity (audit second correction, H2/NEW-1). A customer decides, DURING this
/// service, whether a dish is worth its price. Willingness-to-pay is anchored to the dish's calibrated
/// SUGGESTED price (so a uniformly overpriced menu cannot hide behind its own median), widened by segment
/// tolerance and dish quality (premium dishes justify premium prices for quality-valuing segments). Above
/// WTP, order probability falls SMOOTHLY (hyperbolic), scaled by segment price sensitivity. No hard cap, no
/// name branching, no single-threshold cliff. Integer / deterministic.
/// </summary>
public static class PriceModel
{
    /// <summary>What this segment will pay for this dish before price resistance begins (cents).</summary>
    public static long Wtp(RecipeDef r, SegmentDef seg)
    {
        // Low price-sensitivity segments tolerate higher prices; high-quality dishes widen tolerance,
        // and that quality headroom counts for more to low-sensitivity (quality-valuing) segments.
        int premiumRoom = FixedMath.Bp - seg.PriceSensitivityBp; // enthusiast big, value small
        int toleranceBp = FixedMath.Bp
            + (int)FixedMath.MulDivRound(premiumRoom, Tuning.PriceToleranceBaseBp, FixedMath.Bp)
            + (int)FixedMath.MulDivRound((long)Math.Max(0, r.QualityCeiling - Tuning.PriceQualityRefLevel) * premiumRoom, 1, Tuning.PriceQualityToleranceDiv);
        return FixedMath.MulDivRound(r.SuggestedPriceCents, toleranceBp, FixedMath.Bp);
    }

    /// <summary>
    /// Order-weight multiplier in basis points (10000 = full demand at or below WTP), decaying smoothly
    /// toward the floor as price exceeds WTP. Hyperbolic so overpricing is increasingly punished without a
    /// cliff: at 1.25x WTP a value diner keeps ~15% and a low-sensitivity enthusiast ~37%; by 2x WTP the
    /// value diner is near the floor (~4%) while the enthusiast still keeps ~13% (all via segment sensitivity).
    /// </summary>
    public static int ResistBp(long priceCents, long wtpCents, int sensitivityBp)
    {
        if (wtpCents <= 0) return FixedMath.Bp;
        long over = priceCents - wtpCents;
        if (over <= 0) return FixedMath.Bp;
        long denom = wtpCents + FixedMath.MulDivRound(over, sensitivityBp, Tuning.PriceResistScaleBp);
        return (int)FixedMath.Clamp(FixedMath.MulDivRound(FixedMath.Bp, wtpCents, Math.Max(1, denom)),
            Tuning.PriceResistanceFloorBp, FixedMath.Bp);
    }

    /// <summary>
    /// Affordability multiplier in basis points: can a cover still buy this dish out of the budget it has
    /// left this meal. WTP (ResistBp) asks "is the dish worth its price"; affordability asks "can I pay for
    /// it at all". Distinct axes: a value diner may judge a $34 burger fair yet be unable to afford it on a
    /// $22 budget. Full (10000) at or below remaining budget, decaying smoothly above it, strictness scaled
    /// by the segment's price sensitivity (value diners hold the line, enthusiasts stretch). No cliff.
    /// </summary>
    public static int AffordBp(long priceCents, long remainingBudgetCents, int sensitivityBp)
    {
        if (remainingBudgetCents <= 0) return Tuning.AffordFloorBp;
        if (priceCents <= remainingBudgetCents) return FixedMath.Bp;
        long over = priceCents - remainingBudgetCents;
        long denom = remainingBudgetCents + FixedMath.MulDivRound(over, sensitivityBp, Tuning.AffordScaleBp);
        return (int)FixedMath.Clamp(FixedMath.MulDivRound(FixedMath.Bp, remainingBudgetCents, Math.Max(1, denom)),
            Tuning.AffordFloorBp, FixedMath.Bp);
    }
}
