namespace RestaurantSim.Core;

/// <summary>Deterministic PRNG (SplitMix64). Never System.Random. Portable, integer-only.</summary>
public struct SplitMix64
{
    private ulong _state;
    public SplitMix64(ulong seed) { _state = seed; }

    public ulong NextU64()
    {
        _state += 0x9E3779B97F4A7C15UL;
        ulong z = _state;
        z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
        z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
        return z ^ (z >> 31);
    }

    /// <summary>Uniform int in [0, boundExclusive). Lemire multiply-high, deterministic.</summary>
    public int NextInt(int boundExclusive)
    {
        if (boundExclusive <= 1) return 0;
        ulong r = NextU64();
        UInt128 m = (UInt128)r * (ulong)boundExclusive;
        return (int)(m >> 64);
    }

    /// <summary>Uniform int in [lo, hi] inclusive.</summary>
    public int NextRange(int lo, int hi) => hi <= lo ? lo : lo + NextInt(hi - lo + 1);

    /// <summary>True with probability num/den.</summary>
    public bool Chance(int num, int den)
    {
        if (num <= 0) return false;
        if (num >= den) return true;
        return NextInt(den) < num;
    }

    /// <summary>Small symmetric jitter in [-range, +range].</summary>
    public int Jitter(int range) => range <= 0 ? 0 : NextRange(-range, range);
}

/// <summary>The five M0 RNG stream domains. Reserved-for-later streams are not present yet.</summary>
public enum RngStream { Arrivals = 0, Party = 1, Choice = 2, Execution = 3, Incident = 4 }

/// <summary>
/// Named, seeded, attributable RNG. A per-(stream, entityKey) sub-generator is derived so that
/// adding a roll to one entity never perturbs an unrelated entity or stream.
/// See docs/architecture/DETERMINISM-CONTRACT.md §3.
/// </summary>
public sealed class RngStreams
{
    private readonly ulong _root;
    private static readonly ulong[] StreamSalt;

    static RngStreams()
    {
        var vals = Enum.GetValues<RngStream>();
        StreamSalt = new ulong[vals.Length];
        foreach (var v in vals) StreamSalt[(int)v] = Fnv1a64("stream:" + v);
    }

    public RngStreams(ulong rootSeed) { _root = rootSeed; }

    public static ulong Fnv1a64(string s)
    {
        ulong h = 1469598103934665603UL;
        foreach (char c in s) { h ^= (byte)(c & 0xFF); h ^= (byte)(c >> 8); h *= 1099511628211UL; }
        return h;
    }

    private static ulong Mix(ulong a, ulong b)
    {
        ulong z = a ^ (b + 0x9E3779B97F4A7C15UL + (a << 6) + (a >> 2));
        z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
        z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
        return z ^ (z >> 31);
    }

    /// <summary>An independent generator for a stream and entity key (party id, minute, dish id, ...).</summary>
    public SplitMix64 For(RngStream stream, long entityKey)
        => new SplitMix64(Mix(Mix(_root, StreamSalt[(int)stream]), unchecked((ulong)entityKey)));
}
