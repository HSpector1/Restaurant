namespace RestaurantSim.Core;

/// <summary>
/// Per-segment attraction (H-LEG-1): makes the menu-responsive demand model visible. Pre-service these are
/// EXPECTED values from the forecast; post-service they are the REALIZED pool/consideration/arrival mix.
/// </summary>
public sealed record SegmentAttraction(
    SegmentId Id, string Name,
    int PoolParties,           // the market pool offered for this segment
    int ConsiderationBp,       // capture rate of this segment's pool (0..10000) — how appealing the plan looked
    int CompositionBp,         // this segment's share of the attracted arrival mix (row set sums ~10000)
    int Parties);              // expected (forecast) / actual (autopsy) attracted parties

/// <summary>Immutable pre-service forecast. Computed only from pre-commit information; never recomputed.</summary>
public sealed record ForecastSnapshot(
    int DemandOpportunity,     // best-case covers if every seated party completed (the average-capacity ceiling)
    int ExpectedCovers,        // expected COMPLETED covers after peaking + walkouts (the realistic estimate)
    Money ExpectedRevenue,
    Money ExpectedContribution,
    Money ContributionLow,
    Money ContributionHigh,
    int ConfidenceBp,          // stated confidence the actual falls within [Low, High]
    IReadOnlyList<string> KeyAssumptions,
    IReadOnlyList<SegmentAttraction> SegmentAttraction, // who the plan is expected to attract (per segment)
    IReadOnlyList<string> AttractionNotes);             // plain-language attraction observations

public sealed record DishOutcome(
    int RecipeId, string Name, Course Course,
    int Ordered, int Delivered, int Failed,
    int AvgQuality,            // 0..1000 over delivered dishes
    Money Revenue, Money IngredientCost, Money Contribution);

public sealed record SegmentOutcome(
    SegmentId Id, string Name,
    int Parties, int Covers,
    int AvgSatisfaction,       // 0..1000
    int AvgFood, int AvgWait, int AvgService, int AvgValue);

public sealed record StationOutcome(
    StationId Id, string Name,
    int UtilizationBp,         // 0..10000 fraction of slot-minutes used
    int PeakQueue, int DishesProduced, int Staff);

public sealed record EmployeeUtil(int EmployeeId, string Name, Assignment Assignment, int UtilizationBp);

/// <summary>
/// The authoritative outcome of one service, including the causal report and a determinism checksum.
/// Every number here is derived from authoritative simulation state, not recomputed by a view.
/// </summary>
public sealed record ServiceResult(
    string ScenarioId,
    string PlanName,
    ulong Seed,
    // funnel
    int DemandGenerated,       // attempted arrivals after conversion
    int PartiesServed,
    int CoversServed,
    int LostToCapacity,        // walked from the seat queue (no seat in time)
    int LostToWait,            // seated then walked out waiting for food
    int LostToMenuFit,         // seated but nothing acceptable to order
    // economy (integer cents)
    Money Revenue, Money IngredientCost, Money LaborCost, Money FixedOverhead, Money Contribution,
    // service quality
    int AvgTicketTimeMin,
    int ServiceFailures,
    int ComplexityPenaltyBp,
    // breakdowns
    IReadOnlyList<DishOutcome> Dishes,
    IReadOnlyList<SegmentOutcome> Segments,
    IReadOnlyList<SegmentAttraction> Attraction, // realized per-segment pool/consideration/arrival mix (H-LEG-1)
    IReadOnlyList<StationOutcome> StationsOut,
    IReadOnlyList<EmployeeUtil> Employees,
    // causal summary
    string PrimaryLossCause,   // "seating"|"kitchen"|"purchase-conversion"|"weak-attraction"|"wrong-mix"|"none" — ranked by measured lost/missed contribution
    string BottleneckCause,    // full two-tier human text: primary business loss + secondary operational warning
    int MostProfitableRecipeId,
    int LeastUsefulRecipeId,
    StationId HighestPressureStation,
    int OverallSatisfaction,   // covers-weighted, reported but NOT a single "quality score"
    ulong Checksum,
    IReadOnlyList<string> ServiceLog)
{
    public bool Profitable => Contribution.Cents > 0;
}
