# ADR-003: SplitMix64 with named, per-entity RNG streams

Purpose: record the decision to derive all randomness from a single deterministic PRNG (SplitMix64) organized into named, per-entity streams, so that adding a random roll to one entity cannot perturb any other entity or stream, and `System.Random` is never used.

**Status:** Accepted. Implemented in `Rng.cs` and enforced by unit tests in `RestaurantSim.Core.Tests` and a source-scan test in `RestaurantSim.Determinism.Tests`.

---

## Context

`DETERMINISM-CONTRACT.md` §3 states two requirements that ordinary RNG usage violates:

1. **No platform RNG.** `System.Random` is not guaranteed stable across .NET versions or platforms, so it cannot back a "same seed reproduces the same state" promise.
2. **Position-independence across entities.** If randomness is one shared sequence, the *number of draws* an earlier entity happens to take shifts every later entity's rolls. Then adding a new random roll anywhere — a design change during development — silently changes unrelated outcomes and breaks every locked checksum for reasons that have nothing to do with the change. The contract's exact requirement: *"adding a new random roll must not silently change unrelated RNG sequences."*

A management sim under active development needs to add and remove rolls freely (a new mistake check, a new jitter) without invalidating the determinism guarantees for parts of the sim it didn't touch.

## Decision

**Use one deterministic PRNG — SplitMix64 — and organize all randomness into named streams, each of which derives an independent sub-generator per entity key. Never use `System.Random`.**

As built in `Rng.cs`:

1. **The PRNG is `SplitMix64`** — a portable, integer-only, well-known generator. It exposes `NextU64`, `NextInt(boundExclusive)` (Lemire multiply-high with a `UInt128` intermediate, so it is unbiased and overflow-safe), `NextRange(lo, hi)`, `Chance(num, den)`, and `Jitter(range)`. All integer, all deterministic.
2. **Streams are named.** `enum RngStream { Arrivals, Party, Choice, Execution, Incident }` — the five M0 domains. (The contract reserves `Reviews`, `MarketEvents`, `Competitors` for later; they are deliberately not present yet.) Each stream name is hashed once at type-init with FNV-1a-64 into a per-stream salt.
3. **Randomness is per-entity, not a shared sequence.** `RngStreams.For(RngStream stream, long entityKey)` returns a fresh `SplitMix64` seeded by mixing the root seed, the stream salt, and the entity key:

   ```
   For(stream, key) = SplitMix64( Mix( Mix(rootSeed, streamSalt[stream]), key ) )
   ```

   The entity key is the party id, the dish id, or the minute — whatever makes the roll attributable. Because each `(stream, key)` gets its own generator, the number of draws taken for one key cannot influence any other key. Every random decision is traceable to `(rootSeed, streamName, entityKey, drawIndex)`.

The M0 usage (see `ARCHITECTURE-OVERVIEW.md` §5): `Arrivals` keyed by minute (arrival counts, door acceptance); `Party` keyed by party id (segment, size, budget/patience jitter); `Choice` keyed by party id (per-cover dish selection); `Execution` keyed by dish id (quality jitter); `Incident` keyed by dish id (mistake/failure).

## Enforcement

- **Stream-isolation unit test** (`RngIsolationTests.Entity_streams_are_independent_...`): captures party 1's first three `NextU64` values, then consumes 50 draws from party 2 and 50 from the `Arrivals` stream, then re-derives party 1 and asserts its sequence is **identical**. This is the direct proof that adding rolls to one entity cannot shift another.
- **Distinctness unit test** (`Different_streams_and_keys_produce_different_sequences`): asserts different streams and different keys produce different first draws (the streams really are separated, not accidentally aliased).
- **Source-scan test** (`CoreSourceScanTests.Core_does_not_read_the_wall_clock_or_use_system_random`): scans all `RestaurantSim.Core` `.cs` files (with comments and string literals stripped so documentation mentioning the banned APIs doesn't trip it) and fails if `System.Random` / `new Random` appears in executable code.

## Consequences

**Positive**

- Rolls can be added or removed during development without perturbing unrelated entities — the property that lets the golden checksums stay meaningful as the sim evolves.
- Every random outcome is attributable to a named stream and a specific entity, which supports the "causal, legible" reporting goal (a failure is traceable, not a black box).
- Fully portable determinism: the generator and all mixing are integer-only, so seeds reproduce across machines.

**Negative / costs**

- Deriving a sub-generator per `(stream, key)` is slightly more work than pulling from one shared sequence, and the author must pick a stable, meaningful entity key for each roll. Choosing a bad key (e.g. a loop index that isn't stable) would undermine attribution — so the key choice is a real design decision, not an afterthought.
- Correlations that a single shared stream would give "for free" must be modelled explicitly if wanted.

**Neutral**

- This ADR governs randomness. It relies on the integer numerics of `ADR-002` (the mixing and bounding are integer/`UInt128`) and supports the authoritative-core decision of `ADR-001`.
