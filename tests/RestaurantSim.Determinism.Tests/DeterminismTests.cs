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
    public void No_authoritative_field_in_Core_uses_float_double_or_decimal()
    {
        var asm = typeof(ServiceSimulator).Assembly;
        var banned = new[] { typeof(float), typeof(double), typeof(decimal) };
        var offenders = new List<string>();
        foreach (var type in asm.GetTypes())
        {
            foreach (var f in type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                if (banned.Contains(f.FieldType))
                    offenders.Add($"{type.FullName}.{f.Name} : {f.FieldType.Name}");
        }
        Assert.True(offenders.Count == 0, "float/double/decimal in authoritative Core fields:\n" + string.Join("\n", offenders));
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
