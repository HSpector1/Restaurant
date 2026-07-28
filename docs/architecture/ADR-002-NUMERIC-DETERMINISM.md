# ADR-002: Integer / fixed-point numerics only — no float, double, or decimal in authoritative state

Purpose: record the decision to represent all authoritative quantities as integers (money as minor units, rates as basis points, bounded quantities on a 0..1000 "milli" scale, fractions via fixed-point) and to ban binary/`decimal` floating point from the simulation core.

**Status:** Accepted. Enforced by a reflection test in `RestaurantSim.Determinism.Tests` and implemented in `Numerics.cs`.

---

## Context

`DETERMINISM-CONTRACT.md` opens by naming the single biggest threat to cross-machine, cross-version determinism: **binary floating point.** `float`/`double` results can differ across CPUs, compilers, and optimization settings (fused multiply-add, x87 vs SSE, reordering), so a sim that decides outcomes with them cannot promise "same seed reproduces the same state." `decimal` is deterministic but slow and, worse, silently invites fractional money and accidental rounding drift.

M0 promises exactly that reproducibility — checksums must match on any machine — so the authoritative core must avoid all three. The contract's §1.5 lists the fields this applies to: money, ingredient amounts, preparation progress, satisfaction, quality, skill, demand probability, time, inventory, utilization, productivity, "or any value that feeds a comparison, a branch, or an RNG draw."

## Decision

**All authoritative quantities are integers, with documented, explicit rounding. No `float`, `double`, or `decimal` may appear in any authoritative field of `RestaurantSim.Core`.**

The representations, as built in `Numerics.cs` and used throughout the core:

1. **Money = integer minor units.** The `Money` struct wraps a single `long Cents`. Arithmetic (`+ - *`) and comparisons operate directly on cents; `ToString()` formats to dollars for display only. There is no floating money anywhere. `Money.ApplyBp(int bp)` applies a basis-point rate with explicit integer rounding.
2. **Rates / percentages = basis points (`int`).** `FixedMath.Bp = 10000` (100% = 10,000 bp). Conversion, price-fit, utilization, confidence bands, complexity load, and every ratio in the sim are basis-point integers.
3. **Bounded quality-like quantities = "milli" scale 0..1000 (`int`).** `FixedMath.Scale = 1000`. Quality, satisfaction, appeal, skill, station fit, novelty, and expectations all live on 0..1000. `FixedMath.Milli(int)` clamps into that range.
4. **Fixed-point where a fraction is unavoidable.** `FixedMath.MulDivRound(long value, long num, long den)` computes `value * num / den` with **round-half-away-from-zero** and a **128-bit (`Int128`) intermediate** so the product cannot overflow before the divide. Every scaled multiply in the core goes through this one function, so rounding is defined in exactly one place. (The RNG's Lemire bound uses `UInt128` for the same overflow-safe reason.)

Floats are permitted **only** in a future presentation/rendering layer (animation, camera, particles) where they can never determine a simulation outcome — see `DETERMINISM-CONTRACT.md` §1.5 and `ADR-004`.

## Enforcement

This is not a convention that relies on discipline; it is a build gate:

- **Reflection test** (`NumericStrategyTests.No_authoritative_field_in_Core_uses_float_double_or_decimal`): loads the `RestaurantSim.Core` assembly, walks every field of every type, and fails if any field's type is `System.Single`, `System.Double`, or `System.Decimal`.
- **Rounding tests** (`NumericsTests`): assert `ApplyBp` rounds half away from zero (`75.25%` of `1000` → `753`, and the negative case `−1000 → −500`) and that `MulDivRound` handles values beyond `int` range without overflow (`9,000,000,000 × 5000 / 10000 = 4,500,000,000`) via the 128-bit intermediate.
- **Economy reconciliation tests** confirm the integer ledger closes exactly: `contribution == revenue − ingredient − labor − overhead` and per-dish revenue/ingredient sum to the authoritative totals, in cents, with no residual.

## Consequences

**Positive**

- Cross-machine determinism is *designed for and checkable*, not yet proven (audit M7). With no binary floats deciding outcomes, the FNV-1a checksum is **expected** to be stable across CPUs and OSes, but this is **verified only in the tested environment** so far (macOS/arm64, Debug+Release, repeated and reversed-insertion-order runs). Cross-OS/arch remains an OPEN ITEM until the golden fixtures run on a second platform. See DETERMINISM-CONTRACT.md.
- Money is exact. There is no fractional-cent drift, ever; the ledger reconciles to the cent.
- Rounding is centralized and documented. `MulDivRound` is the single rounding authority, so behaviour cannot silently vary between call sites.

**Negative / costs**

- Every fractional relationship must be re-expressed as a scaled integer with a chosen denominator (bp or milli), which is more verbose than writing `0.75`. Author intent has to be explicit about scale.
- The author must think about rounding and overflow at each scaled multiply. The mitigation is that they don't have to think hard — they call `MulDivRound`, which already handles both.

**Neutral**

- This decision constrains *representation*; it does not by itself make the sim deterministic. It works together with the seeded, named RNG streams (`ADR-003`) and the fixed integer timestep and system order (see `ARCHITECTURE-OVERVIEW.md` §4).
