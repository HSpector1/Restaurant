# ADR-004: Presentation reads immutable results only and computes no simulation truth

Purpose: record the decision that every presentation surface (the CLI text today, a rendering engine later) reads only immutable `ServiceResult` / `ForecastSnapshot` values and derives no simulation outcome of its own, and that forecasts are immutable snapshots never recomputed with post-service information.

**Status:** Accepted. Embodied by `TextReport`, `ForecastSnapshot`, and `Forecaster` in the M0 build.

---

## Context

`ADR-001` establishes that the simulation core owns all truth. This ADR fixes the other side of that boundary: what presentation is *allowed to do*. Two failure modes must be ruled out.

1. **A view that recalculates.** The master plan's anti-pillars reject "UI screens that independently recalculate engine truth." If a report re-derives contribution, or a UI recomputes a satisfaction score from raw dish data, the displayed number can drift from the authoritative one — two truths again. `M0-SYSTEM-CONTRACTS.md` makes this an invariant of `ServiceResult`: *"every reported number is derived from authoritative state, not recomputed by a separate formula in the view."*

2. **A forecast contaminated by hindsight.** A forecast is only meaningful as a *prediction* if it is locked before the service and never touched afterward. If it were recomputed with post-service knowledge (or with today's formulas after the formulas changed), the "forecast vs actual" gap — which is the whole point, it teaches the player where their plan was wrong — would be fake. `M0-SYSTEM-CONTRACTS.md` gives the Forecast object the invariant: *"once results exist, the stored forecast is byte-identical to what was shown at commit time."*

## Decision

**Presentation reads immutable authoritative values and computes no simulation truth. The forecast is an immutable pre-commit snapshot that is never recomputed with post-service information.**

As built:

1. **`TextReport` is a pure formatter.** Its doc comment: *"This is a read-model view: it only reads ServiceResult / ForecastSnapshot and computes no new simulation truth."* Its three methods — `PlanSummary`, `Forecast`, `Autopsy` — take already-computed records and render them. The autopsy prints fields the simulator produced (the funnel, the integer-cents ledger, per-dish/segment/station breakdowns, the `BottleneckCause`, most/least-useful dishes, the checksum). It does no arithmetic that produces a simulation outcome; the only computation it does is display formatting (e.g. `Pct(bp)` divides basis points by 100 for the label, and it subtracts two already-authoritative contribution figures to show the forecast-vs-actual *diff*). The CLI (`RestaurantSim.Cli`) routes **all** player-facing output through `TextReport`; it never formats a result itself.

2. **`ServiceResult` and `ForecastSnapshot` are immutable records.** They are C# `record` types passed by reference to views; a view cannot mutate them, and there is nothing to mutate — they are the finished truth.

3. **The forecast is computed once, before commit, from pre-commit information only.** `Forecaster.Compute(world, scenario, plan)` uses only the world fixtures, the market scenario, and the committed plan — no service results, no RNG outcomes. Its doc comment states it is *"computed from pre-commit information only ... it is NEVER recomputed with post-service knowledge"* and that it is *"an analytic approximation, so forecast-vs-actual gaps are expected and informative."* The live simulator and the forecaster share the same `DemandModel` and `Tuning` constants precisely so the forecast is built from the same assumptions the service will use — the gap is due to queue nonlinearity and luck, not two unrelated formulas.

4. **The forecast does not move when the service runs.** The immutability test (`ForecastTests.Forecast_is_computed_from_pre_service_info_and_is_stable_across_a_run`) computes the forecast, runs the service, computes the forecast again, and asserts the expected covers / contribution / revenue are unchanged — running the service cannot change what the forecast says.

## Consequences

**Positive**

- No divergent truths. The player, the autopsy, and any future UI show exactly the simulator's numbers.
- Honest forecasting. The forecast-vs-actual comparison in the autopsy is a real prediction error, which is what makes it instructive ("you expected 90 covers, the kitchen delivered 61 — here's the bottleneck").
- The presentation layer is swappable. Because a view only reads immutable results, replacing the CLI with a rendering engine changes nothing about the truth; it just renders it differently. This is the presentation half of the portability that `ADR-001` set up.

**Negative / costs**

- Anything the player needs to see must already be a field of `ServiceResult` or `ForecastSnapshot`. A view cannot "just compute" a missing quantity; the quantity has to be added to the authoritative result first. (This is the intended constraint, not a bug.)
- The forecaster duplicates some capacity/complexity logic that the simulator also does. That duplication is deliberate and bounded — the shared pieces live in `DemandModel` and `Tuning` — but the analytic forecast and the discrete-event sim are, and must remain, two different computations, so some drift between them is inherent (and is exactly the signal the player learns from).

**Neutral**

- This ADR governs the read side of the boundary; `ADR-001` governs the write side. Together they make the core authoritative and the presentation strictly downstream.
