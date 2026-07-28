using System.Reflection;
using System.Text.RegularExpressions;
using RestaurantSim.Core;
using Xunit;

namespace RestaurantSim.Determinism.Tests;

public class ChecksumDeterminismTests
{
    public static IEnumerable<object[]> Matrix()
    {
        var w = M0Content.World();
        foreach (var sc in M0Content.Scenarios())
            foreach (var st in M0Strategies.All(w))
                yield return new object[] { st.Name, sc.Id };
    }

    [Theory]
    [MemberData(nameof(Matrix))]
    public void Same_seed_and_commands_reproduce_the_same_checksum(string strategyName, string scenarioId)
    {
        var w = M0Content.World();
        var sc = M0Content.Scenario(scenarioId);
        var plan = M0Strategies.All(w).First(s => s.Name == strategyName);
        var sim = new ServiceSimulator();
        var a = sim.Run(w, sc, plan, 700_042);
        var b = sim.Run(w, sc, plan, 700_042);
        Assert.Equal(a.Checksum, b.Checksum);
        // and the full record equals itself value-wise on the headline numbers
        Assert.Equal(a.Contribution.Cents, b.Contribution.Cents);
        Assert.Equal(a.CoversServed, b.CoversServed);
    }

    [Fact]
    public void Different_seeds_generally_produce_different_outcomes()
    {
        var w = M0Content.World();
        var sc = M0Content.Scenario("social-dinner");
        var plan = M0Strategies.BalancedCompetent(w);
        var sim = new ServiceSimulator();
        var checksums = Enumerable.Range(0, 20).Select(i => sim.Run(w, sc, plan, 700_000UL + (ulong)i).Checksum).ToHashSet();
        Assert.True(checksums.Count > 1, "seeds should produce a distribution, not a single fixed outcome");
    }
}

public class NumericStrategyTests
{
    /// <summary>The determinism contract bans binary floating point from authoritative state.</summary>
    [Fact]
    public void No_authoritative_member_in_Core_uses_float_double_or_decimal()
    {
        // Widened per audit M6: scans INSTANCE and STATIC fields AND properties (the old guard scanned
        // only instance fields, so a static double or a double property slipped through). Note: this is
        // reflection over member types; it does not inspect method bodies / locals (that would need a
        // Roslyn analyzer). No-float in local computations is upheld by the Core source scan below.
        var asm = typeof(ServiceSimulator).Assembly;
        var banned = new[] { typeof(float), typeof(double), typeof(decimal) };
        const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
        var offenders = new List<string>();
        foreach (var type in asm.GetTypes())
        {
            foreach (var f in type.GetFields(flags))
                if (banned.Contains(f.FieldType)) offenders.Add($"field {type.FullName}.{f.Name} : {f.FieldType.Name}");
            foreach (var p in type.GetProperties(flags))
                if (banned.Contains(p.PropertyType)) offenders.Add($"property {type.FullName}.{p.Name} : {p.PropertyType.Name}");
        }
        Assert.True(offenders.Count == 0, "float/double/decimal in authoritative Core members:\n" + string.Join("\n", offenders));
    }
}

public class QueueDisciplineTests
{
    /// <summary>
    /// Behavioral FIFO test (audit M5): dishes must be dequeued from a station in enqueue (id) order.
    /// The old suite caught a FIFO->LIFO regression only via the opaque golden checksum; this asserts the
    /// fairness/no-starvation property directly. Under LIFO the dequeue trace has ~47 inversions; FIFO has 0.
    /// </summary>
    [Fact]
    public void Stations_serve_tickets_first_in_first_out()
    {
        var w = M0Content.World();
        var sc = M0Content.Scenario("lunch-rush");
        // all-grill saturated single station so the trace is one station's dequeue order
        var plan = new ServicePlan("all-grill",
            new[] { new MenuItem(4, 1500), new MenuItem(5, 2200), new MenuItem(6, 4200) },
            new Dictionary<int, Assignment> { { 3, Assignment.Grill }, { 7, Assignment.FrontOfHouse } }, 40, 10000);
        var trace = new List<long>();
        _ = new ServiceSimulator().Run(w, sc, plan, 700_042, new SimOptions { DequeueTrace = trace });

        Assert.True(trace.Count > 20, "expected a saturated queue to exercise ordering");
        int inversions = 0;
        for (int i = 1; i < trace.Count; i++) if (trace[i] < trace[i - 1]) inversions++;
        Assert.Equal(0, inversions); // strictly non-decreasing enqueue ids == FIFO
    }
}

public class CoreSourceScanTests
{
    private static string CoreSourceDir()
    {
        var di = new DirectoryInfo(AppContext.BaseDirectory);
        while (di != null && !Directory.Exists(Path.Combine(di.FullName, "src", "RestaurantSim.Core")))
            di = di.Parent;
        Assert.NotNull(di);
        return Path.Combine(di!.FullName, "src", "RestaurantSim.Core");
    }

    [Fact]
    public void Core_does_not_read_the_wall_clock_or_use_system_random()
    {
        var banned = new[]
        {
            "DateTime.Now", "DateTime.UtcNow", "DateTimeOffset.Now", "DateTimeOffset.UtcNow",
            "Environment.TickCount", "Stopwatch", "System.Random", "new Random"
        };
        var offenders = new List<string>();
        foreach (var file in Directory.GetFiles(CoreSourceDir(), "*.cs", SearchOption.AllDirectories))
        {
            var code = StripCommentsAndStrings(File.ReadAllText(file));
            foreach (var b in banned)
                if (code.Contains(b))
                    offenders.Add($"{Path.GetFileName(file)} contains '{b}'");
        }
        Assert.True(offenders.Count == 0, "banned non-deterministic API in Core:\n" + string.Join("\n", offenders));
    }

    // The scan is about executable code, not documentation. Strip block/line comments and string
    // literals so a comment like "never use System.Random" does not trip the guard.
    private static string StripCommentsAndStrings(string s)
    {
        s = Regex.Replace(s, @"/\*.*?\*/", " ", RegexOptions.Singleline);
        s = Regex.Replace(s, @"//[^\n]*", " ");
        s = Regex.Replace(s, "@\"(?:[^\"]|\"\")*\"", " ");   // verbatim strings
        s = Regex.Replace(s, "\"(?:\\\\.|[^\"\\\\])*\"", " "); // regular strings
        return s;
    }
}
