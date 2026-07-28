# Determinism Contract

**Status:** Locked for M0. Enforced by tests in `tests/RestaurantSim.Determinism.Tests`.
**Owner:** Builder / Technical Lead. Changing this contract requires a DECISION-LOG entry.

This contract closes the accepted review finding that the plan asserted "same seed reproduces
the same state" 20+ times but never named the mechanisms that make cross-machine, cross-version
determinism actually hard. The single biggest threat is binary floating-point. This contract
removes it from the authoritative core.

> **Rule:** The authoritative simulation is a pure function of `(initial state, seed, commands)`.
> Given the same three, it produces byte-identical end state on **repeated runs in the same environment**.
>
> **Verification status (audit M7):** repeated-run, insertion-order, and Debug/Release determinism are
> **verified** in the tested environment (macOS / arm64 / .NET 8.0.423) via the golden checksums and the
> determinism tests. Cross-operating-system and cross-architecture determinism are **designed for** (the
> core is integer-only, uses no platform RNG and no wall clock) but remain **unverified** until the golden
> fixtures are run on a second OS/arch. Do not state cross-OS reproducibility as an established fact.

---

## 1. Numeric representation

### 1.1 Money — integer minor units
All authoritative money is `long` **cents**. Never `float`/`double`/`decimal` for authoritative money.

```
$12.34  ==  1234 cents
```

`decimal` is banned in the core too: it is deterministic but slow and invites accidental
fractional money. Rounding is explicit and integer-only, at documented points.

### 1.2 Percentages, rates, probabilities — integer basis points / per-million
- Rates and percentages: **basis points** (`int`), 10,000 bp = 100%.
- Probabilities that need finer resolution: **per-million** (`int`), 1,000,000 = certainty.

```
75.25%      == 7525 bp
appeal 0.812 == 812000 per-million  (or 812 on the 0..1000 "milli" scale, see 1.3)
```

### 1.3 Bounded quality-like quantities — integer "milli" scale (0..1000)
Quality, satisfaction, appeal, skill, freshness-like 0..1 quantities are integers on a
**0..1000** scale ("milli"). 1000 = maximum. This keeps them legible and exact.

### 1.4 Fixed-point where a fraction is unavoidable
Where a genuine fractional quantity is needed (e.g. fractional portions), use a documented
fixed-point integer at **scale 1000**:

```
1.125 portions == 1125 fixed units at scale 1000
```

Multiplication of two scaled integers divides by the scale with explicit integer rounding
(round half up, documented in `FixedMath`).

### 1.5 Forbidden in authoritative fields
No `float` or `double` (and no `decimal`) may appear in any authoritative model field:
money, ingredient amounts, preparation progress, satisfaction, quality, skill, demand
probability, time, inventory, waste, pricing elasticity, station utilization, employee
productivity, or any value that feeds a comparison, a branch, or an RNG draw.

Floats are permitted **only** in a future presentation/rendering layer (animation
interpolation, camera, cosmetic transforms, particles). They may never determine a
simulation outcome. This is enforced by a reflection test that scans all `RestaurantSim.Core`
model types for `System.Single`/`System.Double`/`System.Decimal` fields and fails the build.

---

## 2. Time

- The simulation advances in **fixed integer steps** ("operational minutes"). M0 ticks one
  simulated minute at a time over a fixed-length service.
- No authoritative system may read the wall clock: `DateTime.Now`, `DateTime.UtcNow`,
  `DateTimeOffset.Now`, `Environment.TickCount`, `Stopwatch`, or any ambient time source is
  banned in `RestaurantSim.Core`. Enforced by a source-scan test.
- Simulation speed (1x/2x/…) is a **presentation** concern only. It never changes results.

---

## 3. Randomness — named, seeded, attributable streams

- The core uses one deterministic PRNG (SplitMix64) and **never** `System.Random`. Enforced by
  a source-scan test.
- Randomness is organized into **named streams** so that adding a new roll in one stream cannot
  perturb an unrelated stream. M0 streams: `Arrivals`, `Party`, `Choice`, `Execution`,
  `Incident`. (Reserved for later: `Reviews`, `MarketEvents`, `Competitors`.)
- Every draw is **attributable** and **position-independent across entities**. A stream is not a
  single shared sequence; a per-entity sub-generator is derived by mixing:

```
seed(stream, entityKey) = mix64(rootSeed, fnv1a64(streamName), entityKey)
```

  So the 4th party's rolls do not shift the 5th party's rolls, and adding a roll to party A
  never changes party B. This satisfies the contract requirement: "adding a new random roll must
  not silently change unrelated RNG sequences."
- Each random decision is traceable to `(rootSeed, streamName, entityKey, drawIndex)`.

---

## 4. Deterministic system order

The service tick applies systems in a single documented order; there is no reliance on
collection-iteration order for authoritative results. Where a system iterates a collection, the
collection is ordered by a stable integer key (entity id), never by hash-set/dictionary
enumeration order. Parallelism is not used in the M0 core. If ever introduced, it is permitted
only where reduction order is fixed and cannot change results.

M0 tick order as implemented in `ServiceSimulator.Run` (see `ARCHITECTURE-OVERVIEW.md` for detail).
The committed plan and menu-complexity load are applied once before the loop. Then, each minute:
1. Generate arrivals for the minute (`Arrivals` stream, keyed by minute), apply door acceptance.
2. Seat or queue waiting parties in arrival order; expire seat-queue walk-aways.
3. Advance seated parties through the state machine — Browsing (dish tickets are released here via
   `OrderDishes`, `Choice` stream) → Cooking (walkout check, delivery when all dishes done) → Eating →
   Paid. Front-of-house is a per-minute capacity **ratio** (`fohRatioBp`) that gates order/delivery
   delays and samples a service-quality score; it is not a separate task queue in M0.
4. Station production: each station advances its occupied slots (`Execution`/`Incident` streams for
   quality and mistakes) under capacity, pulling from its queue.
5. Optional sampled service-log snapshot.
Final (once, in `Finalize`): compute each party's satisfaction, settle the economy, build the causal
report, and compute the state checksum.

Collections are iterated in stable id order (stations 0..3, menu by recipe id, segments by id,
employees by id). No authoritative result depends on hash-set/dictionary enumeration order.

---

## 5. State checksum

- `ServiceResult` and the authoritative end state expose a **64-bit FNV-1a checksum** computed
  over all authoritative integer fields in a canonical, id-ordered serialization.
- **CI runs the same fixture at least twice and compares checksums.** A mismatch is a blocking
  failure.
- Where practical, the determinism fixture is run on at least two OS environments (e.g. macOS and
  Linux in CI) and the end-state checksum compared. Because the core uses only integer math, no
  RNG from the platform, and no wall clock, these must match exactly. (Cross-OS CI is an
  [OPEN ITEM] until a CI provider is wired up; the local double-run check is active now.)

---

## 6. Save / replay determinism (forward reference)

M0 has no production save system (a non-goal). But the contract already guarantees the property
a save system will later depend on: persisting `(initial state, seed, command log, RNG stream
positions)` and replaying yields an identical checksum. See `SAVE-AND-HISTORY-CONTRACT.md`.

---

## 7. Future pathfinding / engine boundary (forward reference, not built in M0)

When spatial movement arrives (M1+), Godot's `NavigationServer`/`PhysicsServer` or any engine
navigation may **propose or display** movement, but may never become the sole owner of an
authoritative restaurant outcome. Authoritative movement/timing must run in the C# core on a
deterministic grid with integer coordinates and deterministic tie-breaking. Engine navigation is
cosmetic/interpolated only. This is on the hard do-not list for M1 agents.

---

## 8. What the tests enforce (summary)

| Guarantee | Test |
|---|---|
| No float/double/decimal in authoritative fields | reflection scan of Core model types |
| No wall-clock use in Core | source-scan for banned time APIs |
| No `System.Random` in Core | source-scan |
| Same seed+commands ⇒ same checksum | run fixture twice, compare |
| Adding a roll to one entity doesn't shift another | stream-isolation unit test |
| Money reconciles exactly | economy invariant test |
| Historical forecast immutable after results | forecast-immutability test |
