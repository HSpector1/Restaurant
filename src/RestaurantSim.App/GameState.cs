using System.Text.RegularExpressions;
using RestaurantSim.Core;

namespace RestaurantSim.App;

/// <summary>
/// M1A graybox app state. Holds the player's working plan and drives the FROZEN sim core
/// (M0Content / Forecaster / ServiceSimulator). This layer never computes sim truth — it only
/// reads the core's outputs and formats them for the UI. See docs/design/M1A-GRAYBOX-CONTRACT.md.
/// </summary>
public sealed class GameState
{
    public readonly M0World World = M0Content.World();
    public readonly IReadOnlyList<MarketScenario> Scenarios = M0Content.Scenarios();

    public enum Phase { Plan, Service, Report }
    public Phase Current { get; private set; } = Phase.Plan;

    // --- the working plan (presence in MenuPrices == on the menu) ---
    public string ScenarioId { get; private set; }
    public readonly Dictionary<int, long> MenuPrices = new();          // recipeId -> priceCents
    public readonly Dictionary<int, Assignment> Assignments = new();   // employeeId -> station (Off is absent)
    public int Seats { get; private set; } = 40;
    public int AcceptancePct { get; private set; } = 100;
    public ulong Seed { get; private set; } = 20260728UL;             // frozen default; same seed => same night

    // --- computed views (from the frozen core) ---
    public ForecastSnapshot? Forecast { get; private set; }
    public ServiceResult? Result { get; private set; }
    public IReadOnlyList<ServiceFrame> Frames { get; private set; } = Array.Empty<ServiceFrame>();

    public event Action? Changed;
    private void Notify() => Changed?.Invoke();

    public GameState()
    {
        ScenarioId = Scenarios[0].Id;
        Recompute();
    }

    public MarketScenario Scenario => Scenarios.First(s => s.Id == ScenarioId);
    public bool OnMenu(int recipeId) => MenuPrices.ContainsKey(recipeId);
    public bool HasAnyMain => World.Recipes.Any(r => r.Course == Course.Main && OnMenu(r.Id));
    public bool HasFoh => Assignments.Values.Contains(Assignment.FrontOfHouse);
    public bool CanOpen => MenuPrices.Count > 0 && HasAnyMain && HasFoh;

    public IEnumerable<RecipeDef> RecipesInCourse(Course c) => World.Recipes.Where(r => r.Course == c);

    // ---- edits ----
    public void SelectScenario(string id) { ScenarioId = id; Recompute(); }

    public void ToggleDish(int recipeId)
    {
        if (MenuPrices.Remove(recipeId)) { Recompute(); return; }
        MenuPrices[recipeId] = World.Recipe(recipeId).SuggestedPriceCents;   // default to suggested price
        Recompute();
    }

    public void NudgePrice(int recipeId, long deltaCents)
    {
        if (!MenuPrices.TryGetValue(recipeId, out var p)) return;
        MenuPrices[recipeId] = Math.Max(100, p + deltaCents);
        Recompute();
    }

    public void SetPrice(int recipeId, long cents)
    {
        if (!MenuPrices.ContainsKey(recipeId)) return;
        MenuPrices[recipeId] = Math.Max(100, cents);
        Recompute();
    }

    public void SetAssignment(int employeeId, Assignment a)
    {
        if (a == Assignment.Off) Assignments.Remove(employeeId);
        else Assignments[employeeId] = a;
        Recompute();
    }

    public Assignment AssignmentOf(int employeeId) => Assignments.TryGetValue(employeeId, out var a) ? a : Assignment.Off;

    public void SetSeats(int n) { Seats = Math.Clamp(n, 0, 120); Recompute(); }
    public void NudgeSeats(int d) => SetSeats(Seats + d);
    public void SetAcceptance(int pct) { AcceptancePct = Math.Clamp(pct, 0, 100); Recompute(); }
    public void SetSeed(ulong s) { Seed = s; }

    public void LoadPreset(ServicePlan plan)
    {
        MenuPrices.Clear();
        foreach (var m in plan.Menu) MenuPrices[m.RecipeId] = m.PriceCents;
        Assignments.Clear();
        foreach (var kv in plan.Assignments) if (kv.Value != Assignment.Off) Assignments[kv.Key] = kv.Value;
        Seats = plan.Seats;
        AcceptancePct = plan.WalkInAcceptanceBp / 100;
        Recompute();
    }

    public IReadOnlyList<ServicePlan> Presets => M0Strategies.All(World);

    // ---- build the plan the frozen core consumes ----
    public ServicePlan BuildPlan()
    {
        var menu = MenuPrices.OrderBy(kv => World.Recipe(kv.Key).Course).ThenBy(kv => kv.Key)
                             .Select(kv => new MenuItem(kv.Key, kv.Value)).ToList();
        return new ServicePlan("My Restaurant", menu, new Dictionary<int, Assignment>(Assignments), Seats, AcceptancePct * 100);
    }

    // ---- forecast recompute (analytic, cheap; run on every edit) ----
    public void Recompute()
    {
        Forecast = MenuPrices.Count > 0 ? Forecaster.Compute(World, Scenario, BuildPlan()) : null;
        Notify();
    }

    // ---- run the service (the frozen sim) ----
    public void OpenRestaurant()
    {
        if (!CanOpen) return;
        var result = new ServiceSimulator().Run(World, Scenario, BuildPlan(), Seed, new SimOptions(CaptureLog: true));
        Result = result;
        Frames = ServiceFrame.Parse(result.ServiceLog);
        Current = Phase.Service;
        Notify();
    }

    public void ShowReport() { Current = Phase.Report; Notify(); }
    public void Revise() { Current = Phase.Plan; Notify(); }
    public void PlayAgainSameNight() => OpenRestaurant();

    // ---- formatting helpers (UI-only) ----
    public static string Money(long cents)
    {
        var neg = cents < 0;
        var abs = Math.Abs(cents);
        return (neg ? "-$" : "$") + (abs / 100).ToString("N0") + "." + (abs % 100).ToString("00");
    }
    public static string Money(Money m) => Money(m.Cents);
    public static string Pct(int bp) => (bp / 100) + "%";
    public static string CauseLabel(string cause) => cause switch
    {
        "seating" => "Seating",
        "kitchen" => "Kitchen",
        "purchase-conversion" => "Menu / prices",
        "weak-attraction" => "Weak attraction",
        "wrong-mix" => "Wrong crowd",
        _ => "Balanced",
    };
    public static string StationLabel(Assignment a) => a switch
    {
        Assignment.FrontOfHouse => "FOH",
        Assignment.Saute => "Sauté",
        _ => a.ToString(),
    };
    public static string StationLabel(StationId s) => s == StationId.Saute ? "Sauté" : s.ToString();
}

/// <summary>A parsed frame of the sim's sampled service log — read-only, for the "watch it unfold" animation.</summary>
public sealed record ServiceFrame(int TimeMin, int Seated, int Queue, int Cooking, long RevenueCents)
{
    private static readonly Regex Rx = new(
        @"t=\s*(\d+)\s+seated=\s*(\d+)\s+queue=\s*(\d+)\s+cooking=\s*(\d+).*rev=\$([\d,]+)\.(\d\d)");

    public static IReadOnlyList<ServiceFrame> Parse(IReadOnlyList<string> log)
    {
        var frames = new List<ServiceFrame>();
        foreach (var line in log)
        {
            var m = Rx.Match(line);
            if (!m.Success) continue;
            long cents = long.Parse(m.Groups[5].Value.Replace(",", "")) * 100 + long.Parse(m.Groups[6].Value);
            frames.Add(new ServiceFrame(
                int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value),
                int.Parse(m.Groups[3].Value), int.Parse(m.Groups[4].Value), cents));
        }
        return frames;
    }
}
