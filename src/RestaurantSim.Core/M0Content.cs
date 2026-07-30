namespace RestaurantSim.Core;

/// <summary>
/// The hand-authored M0 fixtures. Round numbers on purpose. 3 segments, 12 recipes (deliberate
/// archetypes, no single dominant dish), 8 employees, 3 market scenarios. See M0-BALANCE-HYPOTHESES.md.
/// Appeal arrays are indexed by (int)SegmentId: [ValueLunch, SocialDinner, FoodEnthusiast].
/// </summary>
public static class M0Content
{
    public static M0World World() => new()
    {
        Segments = Segments(),
        Recipes = Recipes(),
        Employees = Employees(),
        StartingCash = Money.FromDollars(8000),
        FixedOverheadPerService = Money.FromDollars(150),
    };

    public static IReadOnlyList<SegmentDef> Segments() => new[]
    {
        //                          budget  seatPat foodPat qExp  priceSens atmos startBp destBp failSens novelty  WFood WWait WSvc WVal  breadthAff
        // BreadthAffinityBp: only the SOCIAL occasion values a varied offer; both poles want a FOCUSED offer
        // (value = a clear quick-cheap choice; enthusiast = depth/excellence in a specialty, not a broad bistro).
        new SegmentDef(SegmentId.ValueLunch,    "Value Lunch",    2200, 12, 24, 520, 10000, 300, 1500, 1000, 500, 300,  25, 35, 15, 25,  2000),
        new SegmentDef(SegmentId.SocialDinner,  "Social Dinner",  5500, 20, 34, 640, 5500, 700, 5500, 5000, 700, 550,  28, 18, 30, 24,  8500),
        new SegmentDef(SegmentId.FoodEnthusiast,"Food Enthusiast",8500, 25, 42, 820, 3000, 600, 6500, 5500, 850, 750,  45, 12, 18, 25,  1500),
    };

    public static IReadOnlyList<RecipeDef> Recipes() => new[]
    {
        // id name                 course           station          ing  qCeil diff act prep hold  price   appeal[VL,SD,FE]
        // Suggested prices recalibrated so a menu priced at ~suggested is genuinely profitable (they were
        // ~40% too low, which the new price elasticity exposed). Willingness-to-pay scales with these.
        new RecipeDef(1,  "House Salad",       Course.Starter, StationId.Cold,   250, 620, 200,  4, 150, 15, 1100, new[]{600,520,400}),
        new RecipeDef(2,  "Soup of the Day",   Course.Starter, StationId.Cold,   200, 640, 260,  5, 200, 20, 1250, new[]{520,560,480}),
        new RecipeDef(3,  "Seared Scallops",   Course.Starter, StationId.Saute,  750, 900, 720,  9, 500,  6, 2500, new[]{200,620,880}),
        new RecipeDef(4,  "Classic Burger",    Course.Main,    StationId.Grill,  450, 680, 260,  7, 200, 12, 2100, new[]{820,600,360}),
        new RecipeDef(5,  "Roast Chicken",     Course.Main,    StationId.Grill,  550, 760, 420, 12, 300, 18, 3100, new[]{560,720,560}),
        new RecipeDef(6,  "Ribeye Steak",      Course.Main,    StationId.Grill, 1200, 900, 620, 11, 250, 10, 5900, new[]{240,760,820}),
        new RecipeDef(7,  "Mushroom Risotto",  Course.Main,    StationId.Saute,  400, 820, 640, 14, 650,  8, 3350, new[]{360,640,720}),
        new RecipeDef(8,  "Fish & Chips",      Course.Main,    StationId.Saute,  500, 700, 360,  8, 250, 10, 2500, new[]{700,560,420}),
        new RecipeDef(9,  "Veggie Bowl",       Course.Main,    StationId.Cold,   300, 640, 220,  5, 200, 20, 2000, new[]{480,460,360}),
        new RecipeDef(10, "Ice Cream",         Course.Dessert, StationId.Pastry, 150, 600, 150,  3, 100, 25, 1000, new[]{520,520,360}),
        new RecipeDef(11, "Chocolate Fondant", Course.Dessert, StationId.Pastry, 350, 900, 760, 10, 600,  6, 2000, new[]{300,640,820}),
        new RecipeDef(12, "Cheese Plate",      Course.Dessert, StationId.Cold,   600, 780, 200,  4, 300, 30, 2250, new[]{220,560,700}),
    };

    public static IReadOnlyList<EmployeeDef> Employees() => new[]
    {
        // id name    wage   speed skill reliab   fit[Cold,Saute,Grill,Pastry] foh
        new EmployeeDef(1, "Marco",  18000, 12000, 880, 9600, new[]{700,900,850,600}, 300),
        new EmployeeDef(2, "Nina",   13000, 11000, 760, 9400, new[]{750,800,780,650}, 350),
        new EmployeeDef(3, "Owen",    9500, 11500, 700, 9200, new[]{500,600,900,400}, 250),
        new EmployeeDef(4, "Priya",  10500, 10500, 820, 9500, new[]{650,500,450,950}, 300),
        new EmployeeDef(5, "Diego",   7000, 10000, 520, 8600, new[]{700,650,650,600}, 400),
        new EmployeeDef(6, "Sam",     6500, 10500, 560, 9000, new[]{900,600,500,600}, 450),
        new EmployeeDef(7, "Lena",    8000,  9000, 400, 9000, new[]{400,400,400,400}, 900),
        new EmployeeDef(8, "Tom",     6000,  9000, 380, 8800, new[]{400,400,400,400}, 780),
    };

    public static IReadOnlyList<MarketScenario> Scenarios() => new[]
    {
        new MarketScenario("lunch-rush", "Neighborhood Lunch Rush", 120, 150, 4000,
            new[]{8200, 1200, 600}, 18,
            "Value-heavy, high-volume, price-sensitive, small parties, early peak. Rewards fast throughput and lean value menus. " +
            "Pool is strongly value-dominated to match its stated identity: under menu-responsive demand a market's winner is set by " +
            "its customer pool, so a genuine value-lunch occasion must be mostly value diners (few premium diners to skim)."),
        new MarketScenario("social-dinner", "Weekend Social Dinner", 180, 95, 5500,
            new[]{1500, 6000, 2500}, 24,
            "Mid-budget social diners in groups, multi-course, moderate patience. Rewards a balanced, coherent menu and solid service."),
        new MarketScenario("enthusiast-evening", "Destination Enthusiast Evening", 180, 62, 6000,
            new[]{500, 3000, 6500}, 22,
            "High-budget enthusiasts, lower volume, high quality expectations, patient. Rewards premium craft and skilled execution."),
    };

    public static MarketScenario Scenario(string id) => Scenarios().First(s => s.Id == id);
}
