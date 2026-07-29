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
}
