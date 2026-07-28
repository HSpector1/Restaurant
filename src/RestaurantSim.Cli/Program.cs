using RestaurantSim.Core;

// M0 Headless Service Lab — CLI. Lets a player inspect, plan, forecast, commit, read the autopsy,
// revise, and run again. No graphics; the loop is the point. See docs/design/M0-PROTOTYPE-CONTRACT.md.

var world = M0Content.World();
var scenarios = M0Content.Scenarios();

if (args.Length > 0)
{
    return RunNonInteractive(args);
}

RunInteractive();
return 0;

int RunNonInteractive(string[] a)
{
    switch (a[0].ToLowerInvariant())
    {
        case "list":
            PrintRecipes(); PrintStaff(); PrintScenarios();
            return 0;
        case "strategy":
        {
            if (a.Length < 3) { Console.WriteLine("usage: strategy \"<name>\" <scenarioId> [seed]"); return 2; }
            var plan = FindStrategy(a[1]);
            if (plan == null) { Console.WriteLine($"unknown strategy '{a[1]}'"); return 2; }
            var sc = scenarios.FirstOrDefault(s => s.Id == a[2]);
            if (sc == null) { Console.WriteLine($"unknown scenario '{a[2]}'"); return 2; }
            ulong seed = a.Length > 3 && ulong.TryParse(a[3], out var s) ? s : 20260728UL;
            RunAndShow(plan, sc, seed, captureLog: true);
            return 0;
        }
        default:
            Console.WriteLine("commands: list | strategy \"<name>\" <scenarioId> [seed] | (no args) interactive");
            return 2;
    }
}

void RunInteractive()
{
    string scenarioId = scenarios[0].Id;
    var menu = new List<MenuItem>();
    var assign = new Dictionary<int, Assignment>();
    int seats = 40, acceptance = 10000;
    bool captureLog = false;

    Console.WriteLine("=== M0 Headless Service Lab ===");
    Console.WriteLine("Type 'help' for commands, 'preset \"Balanced Competent\"' for a starting plan, then 'forecast' and 'run'.");
    Console.WriteLine($"Market: {Scenario().Name}\n");

    MarketScenario Scenario() => scenarios.First(s => s.Id == scenarioId);
    ServicePlan Draft() => new("Custom", menu.ToList(), new Dictionary<int, Assignment>(assign), seats, acceptance);

    while (true)
    {
        Console.Write("> ");
        var line = Console.ReadLine();
        if (line == null) break;
        var t = line.Trim();
        if (t.Length == 0) continue;
        var p = t.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var cmd = p[0].ToLowerInvariant();
        try
        {
            switch (cmd)
            {
                case "help": PrintHelp(); break;
                case "recipes": PrintRecipes(); break;
                case "staff": PrintStaff(); break;
                case "scenarios": PrintScenarios(); break;
                case "quit": case "exit": return;
                case "scenario":
                    if (scenarios.Any(s => s.Id == p[1])) { scenarioId = p[1]; Console.WriteLine($"Market: {Scenario().Name}"); }
                    else Console.WriteLine("unknown scenario id");
                    break;
                case "seats": seats = Math.Max(0, int.Parse(p[1])); Console.WriteLine($"seats = {seats}"); break;
                case "accept": acceptance = Math.Clamp(int.Parse(p[1]) * 100, 0, 10000); Console.WriteLine($"acceptance = {acceptance / 100}%"); break;
                case "menu":
                    HandleMenu(p, menu);
                    break;
                case "assign":
                {
                    int emp = int.Parse(p[1]);
                    var asg = ParseAssignment(p[2]);
                    if (asg == Assignment.Off) assign.Remove(emp); else assign[emp] = asg;
                    Console.WriteLine($"{world.Employee(emp).Name} -> {p[2]}");
                    break;
                }
                case "preset":
                {
                    var name = t.Substring(cmd.Length).Trim().Trim('"');
                    var plan = FindStrategy(name);
                    if (plan == null) { Console.WriteLine("unknown preset; try: " + string.Join(", ", M0Strategies.All(world).Select(s => '"' + s.Name + '"'))); break; }
                    menu = plan.Menu.ToList(); assign = new Dictionary<int, Assignment>(plan.Assignments); seats = plan.Seats; acceptance = plan.WalkInAcceptanceBp;
                    Console.WriteLine($"loaded preset '{plan.Name}'. Type 'plan' to view, 'forecast', then 'run'.");
                    break;
                }
                case "plan": Console.Write(TextReport.PlanSummary(world, Draft())); break;
                case "log": captureLog = p.Length > 1 && p[1] == "on"; Console.WriteLine($"service log {(captureLog ? "on" : "off")}"); break;
                case "forecast":
                    if (menu.Count == 0) { Console.WriteLine("empty menu; add dishes or load a preset"); break; }
                    Console.Write(TextReport.Forecast(Forecaster.Compute(world, Scenario(), Draft())));
                    break;
                case "run":
                {
                    if (menu.Count == 0) { Console.WriteLine("empty menu; add dishes or load a preset"); break; }
                    ulong seed = p.Length > 1 && ulong.TryParse(p[1], out var s) ? s : 20260728UL;
                    RunAndShow(Draft(), Scenario(), seed, captureLog);
                    break;
                }
                default: Console.WriteLine("unknown command; type 'help'"); break;
            }
        }
        catch (Exception ex) { Console.WriteLine("input error: " + ex.Message); }
    }
}

void HandleMenu(string[] p, List<MenuItem> menu)
{
    if (p.Length < 2) { Console.WriteLine("menu add|remove|price ..."); return; }
    switch (p[1])
    {
        case "add":
        {
            int id = int.Parse(p[2]);
            long price;
            if (p.Length > 3)
            {
                if (!Money.TryParse(p[3], out var m)) { Console.WriteLine($"invalid price '{p[3]}' (use e.g. 12.50)"); break; }
                price = m.Cents;
            }
            else price = world.Recipe(id).SuggestedPriceCents;
            menu.RemoveAll(m => m.RecipeId == id);
            menu.Add(new MenuItem(id, price));
            Console.WriteLine($"added {world.Recipe(id).Name} @ {new Money(price)}");
            break;
        }
        case "remove": menu.RemoveAll(m => m.RecipeId == int.Parse(p[2])); Console.WriteLine("removed"); break;
        case "price":
        {
            int id = int.Parse(p[2]);
            if (!Money.TryParse(p[3], out var m)) { Console.WriteLine($"invalid price '{p[3]}' (use e.g. 12.50)"); break; }
            menu.RemoveAll(x => x.RecipeId == id); menu.Add(new MenuItem(id, m.Cents));
            Console.WriteLine($"{world.Recipe(id).Name} price -> {m}");
            break;
        }
        default: Console.WriteLine("menu add|remove|price ..."); break;
    }
}

Assignment ParseAssignment(string s) => s.ToLowerInvariant() switch
{
    "cold" => Assignment.Cold, "saute" => Assignment.Saute, "grill" => Assignment.Grill,
    "pastry" => Assignment.Pastry, "foh" => Assignment.FrontOfHouse, _ => Assignment.Off
};

ServicePlan? FindStrategy(string name)
    => M0Strategies.All(world).FirstOrDefault(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
       ?? M0Strategies.All(world).FirstOrDefault(s => s.Name.Contains(name, StringComparison.OrdinalIgnoreCase));

void RunAndShow(ServicePlan plan, MarketScenario sc, ulong seed, bool captureLog)
{
    Console.WriteLine();
    Console.Write(TextReport.PlanSummary(world, plan));
    var forecast = Forecaster.Compute(world, sc, plan);
    Console.WriteLine();
    Console.Write(TextReport.Forecast(forecast));
    var result = new ServiceSimulator().Run(world, sc, plan, seed, new SimOptions(captureLog));
    if (captureLog)
    {
        Console.WriteLine("\nSERVICE LOG (sampled):");
        foreach (var l in result.ServiceLog) Console.WriteLine("  " + l);
    }
    Console.WriteLine();
    Console.Write(TextReport.Autopsy(world, result, forecast));
    Console.WriteLine();
}

void PrintHelp()
{
    Console.WriteLine(@"commands:
  recipes | staff | scenarios      show fixtures
  scenario <id>                    choose market (lunch-rush | social-dinner | enthusiast-evening)
  preset ""<name>""                  load a named strategy as your draft
  menu add <recipeId> [price$]     add a dish (default suggested price)
  menu price <recipeId> <price$>   change a price
  menu remove <recipeId>           remove a dish
  assign <empId> <cold|saute|grill|pastry|foh|off>   assign an employee
  seats <n> | accept <pct>         capacity posture
  plan                             show your current draft
  forecast                         show the pre-service forecast (immutable at commit)
  log on|off                       capture a sampled minute-by-minute service log on run
  run [seed]                       commit, simulate, and show the causal autopsy
  quit");
}

void PrintRecipes()
{
    Console.WriteLine("RECIPES (id | course | station | cost | qCeil | difficulty | active-min | suggested price | appeal VL/SD/FE):");
    foreach (var r in world.Recipes)
        Console.WriteLine($"  {r.Id,2} {r.Name,-18} {r.Course,-7} {r.Station,-6} cost {new Money(r.IngredientCostCents),7}  q{r.QualityCeiling} diff{r.Difficulty} {r.ActiveMinutes}m  sug {new Money(r.SuggestedPriceCents),7}  appeal {r.Appeal[0]}/{r.Appeal[1]}/{r.Appeal[2]}");
}

void PrintStaff()
{
    Console.WriteLine("STAFF (id | wage/service | speed | skill | reliability | fit Cold/Saute/Grill/Pastry | FOH):");
    foreach (var e in world.Employees)
        Console.WriteLine($"  {e.Id} {e.Name,-7} {new Money(e.WageCents),7}  spd {e.SpeedBp / 100}%  skill {e.QualitySkill}  rel {e.ReliabilityBp / 100}%  fit {e.StationFit[0]}/{e.StationFit[1]}/{e.StationFit[2]}/{e.StationFit[3]}  foh {e.FohSkill}");
}

void PrintScenarios()
{
    Console.WriteLine("MARKET SCENARIOS:");
    foreach (var s in scenarios)
        Console.WriteLine($"  {s.Id,-18} {s.Name} — {s.Notes}");
}
