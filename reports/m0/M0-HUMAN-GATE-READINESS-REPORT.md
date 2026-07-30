# M0 Human-Gate Readiness — Final Builder Report

Two authorized corrections following the PR #7 adjudication (H-LEG-1 attraction legibility, MED-ECON-1
course-scaled seat duration). Contract: `docs/design/M0-HUMAN-GATE-READINESS-CONTRACT.md`. Follows §35 A–J.

## A. Baseline
- **Reviewed PR #7 head:** `e5baa54` · **New branch:** `fix/m0-human-gate-readiness` (off e5baa54).
- **Changed files:** `Tuning.cs`, `Simulator.cs`, `Forecast.cs`, `Result.cs`, `TextReport.cs` (core);
  harness `Program.cs` (diagnostics); `ScenarioTests.cs`, `AttributionTests.cs`, new `ReadinessTests.cs`; the
  contract + this report + regenerated evidence. **No** change to `Demand.cs`/`PriceModel.cs`/fixture economics.
- Env: Darwin arm64, .NET 8.0.423, Release.

## B. Sub-agent work (read-only design investigation, recorded in the PR)
A (forecast legibility) → `SegmentAttraction` fields + table + observation templates + largest-remainder
reconciliation. B (post-service) → causal categories {weak-attraction, wrong-mix, purchase-conversion} + disjoint
attribution + the §14 fixtures. C (duration) → Model A (base + per-distinct-course), params base 6 / per-course 6
/ floor 12 / ceil 30. D (forecast/timing) → shared `SeatEatMin` primitive fed by the existing captured-mix
`dishesPerCoverBp`. E (regression) → equal-compute + over/under-correction signals. Lead verified each against the
code and adopted them; every High finding reproduced.

## C. Attraction legibility (H-LEG-1)
**Previous limitation:** `DemandModel.Capture` computed per-segment consideration/composition but they were
discarded before the player saw them; the forecast showed one aggregate %, the autopsy had no wrong-mix category.
**Now:** `ForecastSnapshot` and `ServiceResult` carry `SegmentAttraction(pool, considerationBp, compositionBp,
parties)`. `TextReport` renders a pre-service "Who this plan attracts" table (pool / appeal% / mix% / attracted,
totals reconciled by largest-remainder) with one plain-language note, and a post-service ATTRACTION funnel, so
the player can compare expected vs actual arrival mix. New causal categories with disjoint-PState attribution
(no double-count): **weak-attraction** (too few captured), **wrong-mix** (a composition opportunity cost — the
market's higher-spending crowd was under-attracted while the operation ran fine), **purchase-conversion**
(arrived but didn't order), alongside seating/kitchen. **Controlled cases (verified, seed 700042 rendering):** a
value chassis in the enthusiast market → *"wrong mix — the plan under-attracted food enthusiast, the market's
higher-spending crowd (~$204 of missed contribution), while filling the room with a lower-value crowd"*; an
overpriced repellent menu → weak-attraction; a tiny room → seating; an under-staffed premium menu → kitchen.

## D. Dining-duration correction (MED-ECON-1)
**Prior model:** flat `EatMin = 12` for every party. **New model (Model A, shared `Tuning.SeatEatMin(coursesX10)`):**
`clamp(EatBaseMin + MulDivRound(EatPerCourseMin, coursesX10, 10), EatMinFloor, EatMaxCeil)` with **6 / 6 / 12 /
30** → 1-course = 12 (legacy dwell preserved; all-1-course services byte-identical), 2-course = 18, 3-course = 24.
The sim scales a party's eat window by `DistinctCourseCount(p.Dishes)` (0..3, deterministic, size-independent);
the forecast scales `seatCoverCap` by `ForecastNonEatDwellMin(20) + SeatEatMin(expectedCoursesX10)` using the same
primitive, so a higher-course captured mix turns fewer tables. Integer/deterministic; **only the eat window
changes** — `AvgTicketTimeMin` (kitchen) is untouched (locked by a test).

## E. Economic effects
Empirical (24-seat seat-bound rooms, 120 held-out seeds): a **value 1-course** service turns **3.67 covers/seat**
(~33-min dwell); a **premium 3-course** service turns **2.96 covers/seat** over a longer service (~61-min dwell) —
the premium meal now ties up a table **~1.85× longer per seat-hour**, so its high check no longer comes with
near-free seat time. Analytically the premium contribution-per-seat-minute leverage falls from ~4× toward ~2.5–3×
(eat 12→24 on the modal 3-course basket), matching the reviewer's D4 sensitivity. **No over-correction:** premium
still wins the enthusiast evening and stays profitable; value still wins the lunch; a mixed plan stays viable in
social; starters/desserts remain net-positive; `KNOWN_RESIDUAL` still passes (the generalist is not destroyed).
**Favorable side effect (not gate-chasing):** on held-out base 271828182 the best-generalist worst-market regret
rose **6% → 17%** — reducing premium seat-leverage shrank the premium-anchored generalist's cross-market edge,
exactly the economic mechanism the adjudication predicted. (Still seed-dependent; the demand-rewrite gate itself
is out of this pass's scope.)

## F. Forecast and causal evidence
Forecast reuses the same `SeatEatMin`; directionality preserved — all `ForecastDirectionTests` /
`EconomicCoherenceTests` price & seat directions pass; adding expected courses lowers `seatCoverCap` by
construction (SeatEatMin monotonic, asserted). Contribution-band coverage **75%** (stated 55%) — calibration
preserved. Causal attribution distinguishes attraction (weak / wrong-mix) from conversion (purchase) from service
(seating / kitchen), each reading a disjoint slice; wrong-mix is reachable for a value chassis in the premium
market and never fires for a well-matched premium plan (locked by tests).

## G. Strategy regression
Named winners: **lunch = Focused Value (value/throughput), social = Premium Craft, enthusiast = Premium Craft**;
2/3 distinct → no single dominant strategy. Frontiers remain distinct regimes (value-lunch vs premium-dinner).
The premium-anchored generalist remains a viable-but-not-winning all-rounder (KNOWN_RESIDUAL ≥ 0.85 holds), and
its regret improved on the measured base after the duration correction. No structural regime was destroyed.

## H. Technical integrity
- **Tests: 146 pass, 0 fail**, stable across two runs (Core 54, Determinism 31, Scenario 61 incl. 7 new
  ReadinessTests). Build Release clean, 0 warnings.
- Determinism holds; accounting reconciles; RNG isolated; forecast immutable; scope confined (no non-goal
  systems; no fixture-economics change; no name branch). Goldens deliberately re-baselined (course-scaled
  duration changes seat occupancy): Focused Value/lunch `0x53FE6CB73895DFD0`, Premium Craft/enthusiast
  `0x2DA79E2ACC88CA2F`, Balanced Competent/social `0x05E65C6E8AD6AF07` (H-LEG-1 does not affect the checksum).

## I. Gate recommendation
```
Verdict: Pass-with-notes
Action:  Continue   (request a focused independent re-review)
```
Both authorized corrections are implemented, verified, in scope, and free of over-correction. The positioning
mechanism is now visible pre- and post-service and the causal report distinguishes attraction / conversion /
service; multi-course premium meals now consume credible table time. `Continue` requests a focused independent
re-review of these two corrections; it does NOT authorize human tests, M1, or merging. Notes: wrong-mix as the
*dominant* cause is a narrow (clean-operation) regime by nature; the demand-rewrite generalist residual is
unchanged in scope here (only nudged favorably).

## J. Required reviewer experiments
1. `dotnet test` — confirm 146/146 (esp. ReadinessTests, goldens, EconomicCoherenceTests, DominanceFrontierTests).
2. `--report` — inspect the pre-service attraction table + the post-service ATTRACTION funnel + causal category
   on the value-in-lunch, value-chassis-in-enthusiast (wrong-mix), and premium-in-enthusiast cases.
3. Duration: verify `SeatEatMin` monotonic/bounded; a 3-course service turns fewer covers/seat than a 1-course
   one (24-seat seat-bound rooms); `AvgTicketTimeMin` unchanged in character.
4. Economics: reproduce the per-seat-minute vs per-station-minute decomposition for 1/2/3-course covers; confirm
   premium leverage fell toward ~3× and premium still wins enthusiast / value still wins lunch.
5. Forecast: confirm ≥85% directionality retained; adding expected courses lowers `seatCoverCap`; band coverage
   ≥ stated.
6. Causal: confirm the §14 fixtures attribute to the correct stage and that wrong-mix never fires for a
   well-matched premium plan.

Stop after opening the focused PR. Do not merge. Do not run human tests. Do not begin M1.
