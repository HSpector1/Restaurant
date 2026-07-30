namespace RestaurantSim.Core;

/// <summary>
/// The named M0 strategies. Each is an intentional operating plan, named for what it actually does.
/// The harness runs all of these across all scenarios and seeds to check that no single strategy
/// dominates and that poor strategies fail understandably. See M0-BALANCE-HYPOTHESES.md.
/// </summary>
public static class M0Strategies
{
    private static MenuItem Item(M0World w, int recipeId, int priceBp = 10000)
        => new(recipeId, w.Recipe(recipeId).SuggestedPriceCents * priceBp / 10000);

    private static ServicePlan Plan(string name, IReadOnlyList<MenuItem> menu,
        (int emp, Assignment asg)[] staff, int seats, int acceptanceBp = 10000)
        => new(name, menu, staff.ToDictionary(s => s.emp, s => s.asg), seats, acceptanceBp);

    public static IReadOnlyList<ServicePlan> All(M0World w) => new[]
    {
        FocusedValue(w), PremiumCraft(w), BroadMenu(w), Overcapacity(w), Understaffed(w),
        BalancedCompetent(w), OverpricedWeakExecution(w), StationBottleneck(w), IntentionallyBad(w),
    };

    // Regression fixture for the audit's H2 finding: a cheap value chassis with a high-margin Ribeye
    // anchor. Before the menu-coherence fix it dominated ALL three markets; it must now be viable in at
    // most one, never dominant. Preserved so the dominance can never silently return. Not in All().
    public static ServicePlan ValueChassisPremiumAnchor(M0World w) => new("Value Chassis + Premium Anchor",
        new[] { new MenuItem(6, 5200), new MenuItem(9, 1400), new MenuItem(1, 800), new MenuItem(10, 700) },
        new Dictionary<int, Assignment>
        {
            { 3, Assignment.Grill }, { 1, Assignment.Grill }, { 5, Assignment.Grill },
            { 6, Assignment.Cold }, { 4, Assignment.Pastry }, { 8, Assignment.FrontOfHouse },
        },
        58, 10000);

    // Fast, affordable, high-throughput value menu with a full kitchen and lots of seats: wins the value-heavy
    // lunch rush on volume. Cheap fast mains (burger, chicken, fish) kept at/below suggested price so the menu
    // reads clearly as an affordable destination (menu-responsive demand attracts the value majority).
    public static ServicePlan FocusedValue(M0World w) => Plan("Focused Value",
        new[] { Item(w, 4, 10000), Item(w, 8, 9000), Item(w, 9, 10000), Item(w, 10, 10000) },
        new[] { (3, Assignment.Grill), (1, Assignment.Grill), (5, Assignment.Saute), (2, Assignment.Saute),
                (6, Assignment.Cold), (4, Assignment.Pastry), (8, Assignment.FrontOfHouse), (7, Assignment.FrontOfHouse) },
        seats: 52);

    // Small premium menu, high-skill crew, higher prices, balanced station load, patient service.
    // Sauté carries two dishes (scallops + risotto) so it is double-staffed on purpose.
    public static ServicePlan PremiumCraft(M0World w) => Plan("Premium Craft",
        new[] { Item(w, 3, 10800), Item(w, 6, 10800), Item(w, 7, 10800), Item(w, 11, 10800) },
        new[] { (1, Assignment.Saute), (2, Assignment.Saute), (3, Assignment.Grill), (4, Assignment.Pastry), (7, Assignment.FrontOfHouse), (8, Assignment.FrontOfHouse) },
        seats: 34);

    // Everything on the menu: tests the menu-complexity cost. Full crew.
    public static ServicePlan BroadMenu(M0World w) => Plan("Broad Menu",
        Enumerable.Range(1, 12).Select(id => Item(w, id)).ToArray(),
        new[] { (1, Assignment.Saute), (2, Assignment.Saute), (3, Assignment.Grill), (5, Assignment.Grill),
                (4, Assignment.Pastry), (6, Assignment.Cold), (7, Assignment.FrontOfHouse), (8, Assignment.FrontOfHouse) },
        seats: 48);

    // Accept far more demand than the kitchen can serve: walkouts.
    public static ServicePlan Overcapacity(M0World w) => Plan("Overcapacity",
        new[] { Item(w, 1), Item(w, 4), Item(w, 5), Item(w, 8), Item(w, 10) },
        new[] { (3, Assignment.Grill), (5, Assignment.Saute), (6, Assignment.Cold), (4, Assignment.Pastry), (8, Assignment.FrontOfHouse) },
        seats: 80);

    // Too few cooks for the seats and menu: kitchen falls behind.
    public static ServicePlan Understaffed(M0World w) => Plan("Understaffed",
        new[] { Item(w, 4), Item(w, 5), Item(w, 7), Item(w, 8) },
        new[] { (5, Assignment.Grill), (6, Assignment.Saute), (8, Assignment.FrontOfHouse) },
        seats: 50);

    // A mid-scale full-service dinner operation: a broader, coherent menu with a social-favourite
    // main (roast chicken) and desserts, a double-staffed grill so two grill mains don't choke, and
    // full front-of-house. Heavier labour than Focused Value, so it needs dinner check sizes to pay off.
    public static ServicePlan BalancedCompetent(M0World w) => Plan("Balanced Competent",
        new[] { Item(w, 1), Item(w, 4), Item(w, 5), Item(w, 8), Item(w, 10), Item(w, 12) },
        new[] { (3, Assignment.Grill), (5, Assignment.Grill), (2, Assignment.Saute), (4, Assignment.Pastry),
                (6, Assignment.Cold), (7, Assignment.FrontOfHouse), (8, Assignment.FrontOfHouse) },
        seats: 46);

    // Premium prices the execution cannot back up: cheap low-skill crew on hard dishes.
    public static ServicePlan OverpricedWeakExecution(M0World w) => Plan("Overpriced Weak Execution",
        new[] { Item(w, 3, 12000), Item(w, 6, 12000), Item(w, 7, 12000), Item(w, 11, 12000) },
        new[] { (5, Assignment.Grill), (6, Assignment.Saute), (8, Assignment.Pastry), (7, Assignment.FrontOfHouse) },
        seats: 30);

    // Menu concentrated on one station: that station saturates while others idle.
    public static ServicePlan StationBottleneck(M0World w) => Plan("Station Bottleneck",
        new[] { Item(w, 4), Item(w, 5), Item(w, 6), Item(w, 1) },
        new[] { (3, Assignment.Grill), (6, Assignment.Cold), (7, Assignment.FrontOfHouse) },
        seats: 50);

    // Regression fixture for the SECOND correction (H2/NEW-1): a coherent menu with every dish uniformly
    // overpriced (~2.5x suggested). Before single-service price elasticity it dominated all three markets;
    // it must now lose at least one market (its overpricing is punished by willingness-to-pay resistance).
    public static ServicePlan UniformlyOverpricedCoherentMenu(M0World w) => new("Uniformly Overpriced Coherent Menu",
        new[] { Item(w, 1, 25000), Item(w, 4, 25000), Item(w, 5, 25000), Item(w, 8, 25000), Item(w, 10, 25000), Item(w, 12, 25000) },
        new Dictionary<int, Assignment>
        {
            { 3, Assignment.Grill }, { 5, Assignment.Grill }, { 2, Assignment.Saute }, { 4, Assignment.Pastry },
            { 6, Assignment.Cold }, { 7, Assignment.FrontOfHouse }, { 8, Assignment.FrontOfHouse },
        },
        44, 10000);

    // Poor menu fit, poor assignments, overpriced: confirms failure is possible and legible.
    public static ServicePlan IntentionallyBad(M0World w) => Plan("Intentionally Bad",
        new[] { Item(w, 9, 14000), Item(w, 12, 14000) },
        new[] { (5, Assignment.Pastry), (8, Assignment.Cold), (7, Assignment.FrontOfHouse) },
        seats: 60);
}
