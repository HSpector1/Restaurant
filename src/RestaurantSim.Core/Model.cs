namespace RestaurantSim.Core;

public enum StationId { Cold = 0, Saute = 1, Grill = 2, Pastry = 3 }
public enum Course { Starter = 0, Main = 1, Dessert = 2 }
public enum SegmentId { ValueLunch = 0, SocialDinner = 1, FoodEnthusiast = 2 }

/// <summary>Where an employee is assigned for the service.</summary>
public enum Assignment { Off = 0, Cold = 1, Saute = 2, Grill = 3, Pastry = 4, FrontOfHouse = 5 }

public static class Stations
{
    public const int Count = 4;
    public static StationId? ToStation(Assignment a) => a switch
    {
        Assignment.Cold => StationId.Cold,
        Assignment.Saute => StationId.Saute,
        Assignment.Grill => StationId.Grill,
        Assignment.Pastry => StationId.Pastry,
        _ => null
    };
}

/// <summary>A customer segment (fixture). All fields integer. See M0-SYSTEM-CONTRACTS.md.</summary>
public sealed record SegmentDef(
    SegmentId Id,
    string Name,
    long BudgetPerCoverCents,   // typical total spend a cover is comfortable with
    int PatienceSeatingMin,     // minutes willing to wait for a seat before leaving
    int PatienceFoodMin,        // minutes willing to wait for food after ordering before walking out
    int QualityExpectation,     // 0..1000
    int PriceSensitivityBp,     // higher = punishes over-budget prices harder
    int AtmosphereWeight,       // 0..1000 (folded into service dimension in M0)
    int StarterProbBp,          // chance a cover adds a starter
    int DessertProbBp,          // chance a cover adds a dessert
    int ServiceFailureSensitivity, // 0..1000
    int NoveltyPreference,      // 0..1000
    // satisfaction dimension weights (relative; need not sum to a constant)
    int WFood, int WWait, int WService, int WValue,
    // occasion parameter (menu-responsive demand, M0-DEMAND-REWRITE-CONTRACT): how much this segment's
    // occasion rewards a broad/varied offer vs a focused one. High = a varied night out (social); low = a
    // clear focused choice (value lunch / premium destination). Drives the consideration model, not a name branch.
    int BreadthAffinityBp);

/// <summary>A recipe (fixture). Execution modifies a dish ticket, never this definition.</summary>
public sealed record RecipeDef(
    int Id,
    string Name,
    Course Course,
    StationId Station,
    long IngredientCostCents,
    int QualityCeiling,     // 0..1000 best achievable
    int Difficulty,         // 0..1000 skill needed to reach the ceiling
    int ActiveMinutes,      // station-minutes per dish at speed 1.0
    int PrepComplexity,     // 0..1000 contribution to menu complexity
    int HoldingToleranceMin,// minutes it can sit plated before quality decays
    long SuggestedPriceCents,
    int[] Appeal);          // per SegmentId (index by (int)SegmentId), 0..1000

/// <summary>An employee (fixture).</summary>
public sealed record EmployeeDef(
    int Id,
    string Name,
    long WageCents,         // wage for the whole service if working; Off costs nothing
    int SpeedBp,            // 10000 = 1.0 min of work per minute at a kitchen slot
    int QualitySkill,       // 0..1000 cooking skill
    int ReliabilityBp,      // chance per dish of NOT making a mistake
    int[] StationFit,       // per StationId 0..1000 (multiplies effective skill at that station)
    int FohSkill);          // 0..1000 front-of-house service skill

/// <summary>A market context / daypart the service runs in (fixture).</summary>
public sealed record MarketScenario(
    string Id,
    string Name,
    int ServiceMinutes,
    int ExpectedArrivals,   // target number of ATTEMPTED parties across the service, pre-conversion
    int PeakFractionBp,     // where the arrival peak sits in the service (e.g. 5000 = middle)
    int[] SegmentMixBp,     // per SegmentId, sums to 10000
    int PartySizeMeanX10,   // e.g. 22 => mean party size 2.2
    string Notes);

/// <summary>One menu line: a recipe offered at a price.</summary>
public sealed record MenuItem(int RecipeId, long PriceCents);

/// <summary>The player's committed plan for a service. This is the command that drives the sim.</summary>
public sealed record ServicePlan(
    string Name,
    IReadOnlyList<MenuItem> Menu,
    IReadOnlyDictionary<int, Assignment> Assignments, // employeeId -> assignment
    int Seats,                 // capacity posture: number of covers seatable at once
    int WalkInAcceptanceBp);   // 10000 = accept all attempted arrivals; lower = decline some at the door

/// <summary>The immutable world of fixtures for an M0 run.</summary>
public sealed class M0World
{
    public required IReadOnlyList<SegmentDef> Segments { get; init; }
    public required IReadOnlyList<RecipeDef> Recipes { get; init; }
    public required IReadOnlyList<EmployeeDef> Employees { get; init; }
    public required Money StartingCash { get; init; }
    public required Money FixedOverheadPerService { get; init; }

    public RecipeDef Recipe(int id) => Recipes.First(r => r.Id == id);
    public SegmentDef Segment(SegmentId id) => Segments[(int)id];
    public EmployeeDef Employee(int id) => Employees.First(e => e.Id == id);
}
