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
}
