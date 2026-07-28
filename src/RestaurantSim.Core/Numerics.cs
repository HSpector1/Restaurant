namespace RestaurantSim.Core;

/// <summary>
/// Authoritative money as integer minor units (cents). No binary floating point, ever.
/// See docs/architecture/DETERMINISM-CONTRACT.md §1.1.
/// </summary>
public readonly struct Money : IEquatable<Money>, IComparable<Money>
{
    public readonly long Cents;
    public Money(long cents) { Cents = cents; }

    public static readonly Money Zero = new(0);
    public static Money FromDollars(long dollars) => new(dollars * 100);

    public static Money operator +(Money a, Money b) => new(a.Cents + b.Cents);
    public static Money operator -(Money a, Money b) => new(a.Cents - b.Cents);
    public static Money operator -(Money a) => new(-a.Cents);
    public static Money operator *(Money a, long n) => new(a.Cents * n);

    public static bool operator >(Money a, Money b) => a.Cents > b.Cents;
    public static bool operator <(Money a, Money b) => a.Cents < b.Cents;
    public static bool operator >=(Money a, Money b) => a.Cents >= b.Cents;
    public static bool operator <=(Money a, Money b) => a.Cents <= b.Cents;
    public static bool operator ==(Money a, Money b) => a.Cents == b.Cents;
    public static bool operator !=(Money a, Money b) => a.Cents != b.Cents;

    /// <summary>Apply basis points (10,000 = 100%) with explicit integer rounding.</summary>
    public Money ApplyBp(int bp) => new(FixedMath.MulDivRound(Cents, bp, FixedMath.Bp));

    public bool Equals(Money other) => Cents == other.Cents;
    public override bool Equals(object? o) => o is Money m && Equals(m);
    public override int GetHashCode() => Cents.GetHashCode();
    public int CompareTo(Money other) => Cents.CompareTo(other.Cents);

    public override string ToString()
    {
        long abs = Cents < 0 ? -Cents : Cents;
        return (Cents < 0 ? "-$" : "$") + (abs / 100).ToString() + "." + (abs % 100).ToString("D2");
    }
}

/// <summary>
/// Integer-only math helpers. All rounding is explicit and documented.
/// See docs/architecture/DETERMINISM-CONTRACT.md §1.
/// </summary>
public static class FixedMath
{
    public const int Scale = 1000;   // "milli" scale for quality/appeal/satisfaction (0..1000)
    public const int Bp = 10000;     // basis-points denominator (100% = 10000)

    /// <summary>(value * num) / den, round half away from zero, 128-bit intermediate (no overflow).</summary>
    public static long MulDivRound(long value, long num, long den)
    {
        if (den == 0) throw new DivideByZeroException();
        Int128 prod = (Int128)value * num;
        Int128 d = den;
        Int128 q = prod / d;
        Int128 r = prod - q * d;
        Int128 absR = r < 0 ? -r : r;
        Int128 absD = d < 0 ? -d : d;
        if (absR * 2 >= absD) q += (prod < 0) ? -1 : 1;
        return (long)q;
    }

    public static int ApplyBp(int value, int bp) => (int)MulDivRound(value, bp, Bp);
    public static long ApplyBp(long value, int bp) => MulDivRound(value, bp, Bp);

    public static int Clamp(int v, int lo, int hi) => v < lo ? lo : (v > hi ? hi : v);
    public static long Clamp(long v, long lo, long hi) => v < lo ? lo : (v > hi ? hi : v);
    public static int Milli(int v) => Clamp(v, 0, Scale);

    /// <summary>Weighted average of values by weights (weights need not sum to a constant). Integer.</summary>
    public static int WeightedAvg(ReadOnlySpan<int> values, ReadOnlySpan<int> weights)
    {
        long num = 0, den = 0;
        for (int i = 0; i < values.Length; i++) { num += (long)values[i] * weights[i]; den += weights[i]; }
        return den == 0 ? 0 : (int)MulDivRound(num, 1, den);
    }
}
