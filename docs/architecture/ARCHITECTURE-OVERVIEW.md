# Architecture Overview — M0 Headless Service Lab

Purpose: describe the authoritative-state pipeline of the M0 build as it actually exists in code — how a committed plan plus a seed becomes a single authoritative `ServiceResult`, and how everything else (text report, harness) is a pure read of that result.

**Status:** Describes the built and tested M0 code in `src/RestaurantSim.Core`, `src/RestaurantSim.Cli`, `src/RestaurantSim.Harness`, and the three test projects. This document is descriptive, not aspirational: it names real types and methods.

---

## 1. The pipeline

M0 has exactly one source of truth per service: the `ServiceResult` produced by the simulator. The flow is one-directional.

```
world fixtures (M0World)         ┐
committed plan (ServicePlan)     ├──►  ServiceSimulator.Run(...)  ──►  ServiceResult  ──►  TextReport / Harness
seed (ulong)                     ┘        (authoritative sim)          (read model)         (views only)
                                                                          │
Forecaster.Compute(...)  ──►  ForecastSnapshot  ─────────────────────────┘
   (pre-commit only)            (immutable)        shown alongside, never fed back in
```

- **Inputs are the whole truth.** `ServiceSimulator.Run(M0World world, MarketScenario scenario, ServicePlan plan, ulong seed, SimOptions? options)` is a pure function of `(world, scenario, plan, seed)`. It reads no wall clock, no `System.Random`, no ambient state, and performs no I/O.
- **The simulator owns all outcomes.** Every number a player sees is a field of `ServiceResult`, computed inside the sim from authoritative state.
- **Renderer owns no truth.** `TextReport` and the harness only *read* an already-computed `ServiceResult` (and `ForecastSnapshot`). They compute no simulation outcome. See `ADR-001-AUTHORITATIVE-SIMULATION.md` and `ADR-004-PRESENTATION-BOUNDARY.md`.

---

## 2. The projects

| Project | Role | Depends on |
|---|---|---|
| **`RestaurantSim.Core`** | The pure simulation core. No I/O, no `Console`, no renderer, no engine. Contains the numeric primitives, RNG, model, demand/forecast, the simulator, tuning, fixtures (`M0Content`), named strategies (`M0Strategies`), and the read-model formatter (`TextReport`). | nothing (net8.0, zero `ProjectReference`) |
| **`RestaurantSim.Cli`** | The player loop. Interactive REPL (`inspect → plan → forecast → commit → autopsy → revise → run again`) plus a non-interactive `list` / `strategy` mode. All output goes through `TextReport`. | Core |
| **`RestaurantSim.Harness`** | Distribution / balance / determinism evidence generator. Runs every named strategy across every scenario over many seeds, writes Markdown/txt reports under `reports/`, and asserts the balance and determinism properties. | Core |
| **`RestaurantSim.Core.Tests`** | Invariant unit tests: money arithmetic, `MulDivRound` 128-bit path, RNG stream isolation, economy reconciliation, forecast immutability. | Core, xUnit |
| **`RestaurantSim.Determinism.Tests`** | Same-seed checksum reproduction across the full strategy × scenario matrix; the reflection test banning `float`/`double`/`decimal` in Core; the source-scan test banning wall-clock and `System.Random` in Core. | Core, xUnit |
| **`RestaurantSim.Scenario.Tests`** | Golden-checksum scenarios (locked expected checksums) and the balance property tests (no dominant strategy; deliberately-bad strategies never win; premium is not always best). | Core, xUnit |

The one architectural fact these dependencies encode: **Core references nothing.** That is what lets the same engine run headless in the CLI, batch in the harness, and (later) under a rendering engine, all producing byte-identical results.

---

## 3. Authoritative types

- **`M0World`** (`Model.cs`) — the immutable fixture set: `SegmentDef[]`, `RecipeDef[]`, `EmployeeDef[]`, `StartingCash`, `FixedOverheadPerService`. Populated by `M0Content.World()`.
- **`MarketScenario`** — a daypart/market context: service length, expected attempted arrivals, arrival-peak position, per-segment mix (bp), mean party size.
- **`ServicePlan`** — the committed command that drives a service: chosen `MenuItem[]` (recipe + price), `Assignments` (employeeId → `Assignment`), `Seats`, and `WalkInAcceptanceBp`. This is the "player's decision" the sim consumes.
- **`ServiceResult`** (`Result.cs`) — the authoritative read model: the demand funnel, the integer-cents ledger, service-quality aggregates, per-dish / per-segment / per-station / per-employee breakdowns, the causal summary (bottleneck cause, most-profitable dish, least-useful dish, highest-pressure station), the covers-weighted `OverallSatisfaction`, a `Checksum`, and an optional sampled `ServiceLog`.
- **`ForecastSnapshot`** (`Result.cs`) — the immutable pre-service forecast (expected covers, expected revenue/contribution, a confidence band, key assumptions). Computed by `Forecaster.Compute` from pre-commit information only; never recomputed with post-service knowledge.

---

## 4. The fixed-timestep service tick

`ServiceSimulator.Run` advances the world in **fixed one-minute integer steps** — no wall clock, no variable dt, no sub-minute state. It runs for `scenario.ServiceMinutes + TailMinutes` (`TailMinutes = 90`), where the tail lets already-seated parties finish after arrivals stop. The loop terminates early once arrivals have ended and no party is waiting or active.

Within each minute `t`, the simulator applies its systems in **one documented order**. Iteration over collections that affect authoritative results is done in a stable order (parties in arrival order; assignments ordered by `employeeId` via `OrderBy(kv => kv.Key)`), never in hash/dictionary enumeration order.

### Exact per-minute system order (as coded in `Run`)

1. **Arrivals** — only while `t < scenario.ServiceMinutes`. The per-minute arrival intensity comes from `DemandModel.ArrivalCurve` (a triangular curve in milli-parties, scaled by the demand `conversionBp`). The whole part is emitted directly; the fractional part becomes one extra party with probability `frac/1000` via the **`Arrivals`** stream keyed by the minute `t`. Each candidate party is then subjected to the plan's `WalkInAcceptanceBp` door posture (same `Arrivals` sub-generator). Accepted parties are built by `MakeParty` and added to `waiting`.
2. **Seating** — walk the `waiting` list in arrival order. A party whose seat wait exceeds its `PatienceSeat` becomes `WalkedSeat` (lost to capacity). Otherwise, if `seatsFree >= party.Size`, it is seated: seats are decremented, state becomes `Browsing`, and its `BrowseReady` minute is set (`BrowseMin` plus a front-of-house-driven order delay).
3. **Advance active parties** — walk `active` and step each party's state machine: `Browsing → Cooking → Eating → Paid`, with `NoOrder` and `WalkedFood` exits. On `Browsing→` completion, `OrderDishes` runs (weighted dish choice per cover) and enqueues dish tickets to stations; a party that can order nothing becomes `NoOrder`. In `Cooking`, a per-minute service-quality sample is taken, a food-patience walkout (`WalkedFood`) is possible, and delivery happens once all dishes are `Done` (plus an FOH delivery delay), which stamps ticket time and applies holding loss. In `Eating`, once `EatUntil` is reached the party pays for delivered non-failed dishes (revenue accrues) and becomes `Paid`.
4. **Station production** — for each of the 4 stations with crew, map `Slots` (= `crew.Count × Tuning.SlotsPerCook`) round-robin to cooks, pull tickets off the station queue into free slots, and advance each in-progress dish by the cook's effective speed (`SpeedBp × StationFit / 1000`) measured in bp-minutes. When a dish reaches `WorkNeeded`, `FinishDish` computes its quality (skill-vs-difficulty), rolls jitter on the **`Execution`** stream and a mistake on the **`Incident`** stream (unreliability + complexity/2 + station overload), accrues ingredient cost, and frees the slot. Station busy-minutes, slot-minutes, peak queue, and produced count are tracked here for utilization.
5. **FOH sampling** — front-of-house is modelled as a capacity ratio, not a queue. `fohCapacity` is computed once from assigned FOH staff and their `FohSkill`; each minute a `fohRatioBp` (`fohCapacity / active parties`) drives order delay, delivery delay, and the per-minute `ServiceScore` samples accumulated onto each cooking/eating party. (This is the "FOH tasks / service quality" step; there is no separate ticket queue for it.)
6. **Snapshot** — if `SimOptions.CaptureLog` is on, a sampled one-line snapshot (`SnapshotLine`) is appended every 15 minutes and at end-of-service. This is diagnostic output only; it reads state, it does not change it.

After the loop, any still-unfinished active party at the tail is counted as `WalkedFood`, then `Finalize` derives all aggregates, the causal report (`DiagnoseBottleneck`), the covers-weighted satisfaction, and the checksum.

> Relationship to `DETERMINISM-CONTRACT.md` §4: that section lists an idealized 9-step tick. The built code collapses several of those into the six phases above — e.g. "release dish tickets" happens inside step 3 (`OrderDishes`), "FOH tasks" and "update satisfaction/walkaways" are folded into steps 3 and 5, and "post minute metrics" is the optional snapshot in step 6. The *ordering guarantees* (arrivals before seating before production, stable id-ordered iteration, integer-only, single-threaded) hold exactly as the contract requires.

---

## 5. Named RNG streams

Randomness is organized into named, per-entity streams so that adding a roll to one entity can never perturb another. `RngStreams` (`Rng.cs`) is constructed from the root `seed` and derives an independent `SplitMix64` per `(stream, entityKey)`:

```
RngStreams.For(RngStream stream, long entityKey)
    = SplitMix64( mix64( mix64(rootSeed, streamSalt[stream]), entityKey ) )
```

where `streamSalt` is an FNV-1a-64 hash of the stream name. The five M0 streams and their entity keys:

| Stream | Keyed by | Used for |
|---|---|---|
| `Arrivals` | minute `t` | arrival count fractional roll; door acceptance |
| `Party` | party id | segment pick, party size, budget/patience jitter |
| `Choice` | party id | per-cover weighted dish selection, starter/dessert rolls |
| `Execution` | dish id | quality jitter |
| `Incident` | dish id | mistake/failure roll |

Because each generator is re-derived from `(root, stream, key)`, the number of draws taken by one party or dish does not shift any other party or dish. This is proven by the isolation test in `RestaurantSim.Core.Tests` (party 1's sequence is unchanged after party 2 and the arrivals stream consume 50 draws each). See `ADR-003-RNG-STREAMS.md`.

---

## 6. The checksum

`Finalize` calls `ComputeChecksum`, a 64-bit FNV-1a hash folded over all authoritative integer fields in a canonical, id-ordered serialization: the ledger (`revenue`, `ingredient`, `labor`, `overhead`, `contribution` in cents), the funnel counts, service failures, ticket time, satisfaction, then each dish / segment / station / employee outcome in ascending id order. The checksum is a field of `ServiceResult`.

Its job is to make determinism cheaply testable: the same `(world, scenario, plan, seed)` must yield the same checksum on any machine. This is asserted three ways:

- **Same-seed reproduction** across the full strategy × scenario matrix (`RestaurantSim.Determinism.Tests`), running each cell twice and comparing checksums.
- **Golden checksums** — three `(strategy, scenario, seed)` triples with hard-coded expected checksum values (`RestaurantSim.Scenario.Tests`), which lock the numeric behaviour against silent drift.
- **The harness** re-runs a sampled matrix twice and writes `reports/determinism/checksums.md`, returning a non-zero exit code on any mismatch.

Because the core uses only integer/`Int128`/`UInt128` math, a portable PRNG, and no platform RNG or wall clock, these checksums are expected to be identical cross-OS (cross-OS CI is an open item in the determinism contract; the local double-run check is active).

---

## 7. Why this shape

The pipeline is deliberately one-way: `(inputs) → sim → result → view`. Nothing downstream of the simulator can invent or recompute an outcome. That is the property that lets M0 answer its product question honestly (the numbers the player reacts to are the numbers the sim actually produced), and it is the property a future save/replay system and a future rendering engine will both depend on. See `SAVE-AND-HISTORY-CONTRACT.md` and `ADR-004-PRESENTATION-BOUNDARY.md`.
