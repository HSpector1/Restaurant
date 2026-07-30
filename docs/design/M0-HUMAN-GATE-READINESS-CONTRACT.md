# M0 Human-Gate Readiness Contract (design lock)

**Branch** `fix/m0-human-gate-readiness` off PR #7 head `e5baa54`. Focused PR targets the PR #7 branch
(`rewrite/m0-menu-responsive-demand`). Two authorized corrections only; do NOT reopen `DemandModel.Capture`.
This is committed BEFORE code (§6). Design informed by the read-only A–E investigation (recorded in the PR).

## 1. Authorized findings (from the independent adjudication)
- **H-LEG-1 — Attraction legibility.** Per-segment consideration/captured demand are computed but never shown;
  the forecast collapses attraction to one aggregate %, and the autopsy has no "wrong-mix" category.
- **MED-ECON-1 — Course-scaled seat duration.** Flat `EatMin=12` gives premium multi-course covers ~4×
  contribution-per-seat-minute (vs ~1.15× per station-minute) because a 3-course dinner holds a seat the same
  eating window as a 1-course lunch.

Non-goals (§3 of the assignment) unchanged: no reputation/repeat-visits/marketing/reservations/new
recipes-segments-markets/graphics/etc. No premium-specific penalty. No market/segment NAME branch. Integer/
deterministic only.

## 2. Correction A — attraction legibility

### 2a. Forecast (pre-service)
Add to `ForecastSnapshot` (Result.cs) `IReadOnlyList<SegmentAttraction> SegmentAttraction`, record
`SegmentAttraction(SegmentId Id, string Name, int PoolParties, int ConsiderationBp, int CompositionBp, int AttractedParties)`,
and `IReadOnlyList<string> AttractionNotes`. Populated in `Forecaster.Compute` from the existing `captured` local
(no new `Capture` call): `PoolParties = round(ExpectedArrivals·SegmentMixBp[s]/1e4)`, `ConsiderationBp =
captured.ConsiderationBp[s]`, `CompositionBp = captured.CompositionBp[s]`, `AttractedParties =
round(attempts·CompositionBp[s]/1e4)`. **Reconciliation (largest-remainder):** the last segment's PoolParties =
ExpectedArrivals − Σ(others) and AttractedParties = attempts − Σ(others), so the columns sum EXACTLY to
ExpectedArrivals and to attempts (the aggregate funnel figure the autopsy prints as DemandGenerated).

`TextReport.Forecast` renders a compact "Who this plan attracts (pre-service)" table (segment | pool | appeal% |
mix% | attracted, + total row) using the existing `Pct()` helper and column idiom, placed before Key Assumptions.
At most ONE plain-language attraction note fired (priority order), derived from actual data — never generic.

### 2b. Post-service (autopsy)
Thread the whole `CapturedDemand` into `Finalize` (Simulator currently keeps only `AggregateConversionBp` +
`CompositionBp`; also keep `ConsiderationBp`). Add per-segment attraction to `ServiceResult`: extend
`SegmentOutcome` (or add a parallel `SegmentAttractionActual`) with `PoolParties`, `ConsiderationBp`,
`ArrivedParties` so the autopsy shows **potential → consideration → captured(expected) → arrived → purchased →
covers** per segment and the player can compare forecast captured mix vs actual arrival mix.

### 2c. Causal categories (§11)
Extend `DiagnoseBottleneck` vocabulary from {seating, kitchen, menu-fit, weak-demand} to
{seating, kitchen, **purchase-conversion** (was menu-fit), **weak-attraction** (was weak-demand), **wrong-mix**}.
Attribution reads DISJOINT slices (no double-count): weak-attraction = parties never generated (volume shortfall
below the attraction floor, `Tuning.WeakDemandCaptureFloorBp`); seating = `WalkedSeat`; purchase-conversion =
`NoOrder`; kitchen = `WalkedFood` + comp cents; wrong-mix = a COMPOSITION opportunity cost (below). Every party is
in exactly one terminal PState; wrong-mix is an opportunity signal, not a party bucket, so it cannot double-count.

**wrong-mix** is PRIMARY only when ALL hold: (1) volume adequate (captured ≥ attraction floor — not weak);
(2) seated covers largely ordered (`LostToMenuFit` small — not purchase); (3) kitchen kept pace (`LostToWait`
small, comps modest — not kitchen); (4) the market offered a materially higher-value segment (by pool × budget)
that the plan under-attracted (its `CompositionBp` well below its pool share) while a lower-value segment
dominates arrivals. Business-consequence sentence required (e.g. "you filled the room with value diners in a
market whose enthusiasts would have paid far more"). This uses pool + composition + segment budgets only — no
per-segment contribution accounting, no name branch. Two-tier report preserved: TIER-1 the single largest
measured channel (incl. the new attraction ones); TIER-2 0–2 secondary operational warnings.

## 3. Correction B — course-scaled dining duration
**Model A (base + uniform per DISTINCT course).** Shared primitive in `Tuning`:
`SeatEatMin(int coursesX10) = clamp(EatBaseMin + MulDivRound(EatPerCourseMin, coursesX10, 10), EatMinFloor, EatMaxCeil)`.
Params: **EatBaseMin=6, EatPerCourseMin=6, EatMinFloor=12, EatMaxCeil=30** → 1-course=12 (preserves legacy dwell,
byte-identity for all-1-course services), 2-course=18, 3-course=24 (≈2× the legacy 12, the D4 target). No floats,
no rounding beyond MulDivRound.

- **Sim** (`Simulator.cs`, Cooking→Eating transition, replacing `p.EatUntil = t + EatMin`): `courses =
  DistinctCourseCount(p)` = count of distinct `Recipe.Course` among `p.Dishes` (0..3, deterministic, size- and
  RNG-independent); `p.EatUntil = t + Tuning.SeatEatMin(courses·10)`. Only the EAT window changes — browse, cook,
  ticket, delivery are untouched (`AvgTicketTimeMin` must NOT move).
- **Forecast** (`Forecast.cs`): replace flat `ForecastAvgDwellMin=34` in `seatCoverCap` with
  `ForecastNonEatDwellMin + SeatEatMin(expectedCoursesX10)`, where `expectedCoursesX10 = dishesPerCoverBp·10/1e4`
  (the existing captured-mix-weighted 1 + P(starter) + P(dessert)). Pick `ForecastNonEatDwellMin` so the
  composition-weighted dwell reproduces ~34 at the current markets (calibration preserved); premium/high-course
  menus get a longer dwell → fewer seat turns → lower `seatCoverCap` (directional).

Timing separation preserved (§20): kitchen prep / food wait / eating are distinct causes; only eating is scaled.

## 4. Numeric units & rounding (§18)
All timing integer minutes. `SeatEatMin` bounded to [12, 30]. `coursesX10` integer (sim: 10/20/30; forecast:
10 + fractional). `MulDivRound` for the per-course scaling and all bp math. No floating-point authoritative time.

## 5. Authorized files
`Tuning.cs`, `Simulator.cs`, `Forecast.cs`, `Result.cs`, `TextReport.cs`, `M0Content.cs` (only if a Name lookup is
needed — no fixture-economics change), harness `Program.cs` (diagnostics/regression only), and the test files +
new fixtures + reports/docs. **Not** `Demand.cs`/`PriceModel.cs` (no consideration redesign). No new recipes/
segments/markets; no fixture-economics change to prices/costs/appeal.

## 6. Non-goals
Repeat visits, reputation, reviews, loyalty, marketing, reservations, table-turn controls, bussing, course-by-
course service/inter-course stagger (delivery-together stays), per-dish eat animations, new content, graphics,
save, M1. No premium-specific tax; no market/segment-name branch; do not tune to move the generalist past 10%.

## 7. Pass criteria (§28,29,31)
- **Attraction legibility:** per-segment pool/consideration/captured/arrival-mix visible pre- AND post-service;
  ≥1 plain-language attraction reason; totals reconcile; a wrong-mix/weak-attraction/purchase case each attributes
  to the correct stage (controlled fixtures).
- **Directionality:** ≥85% overall / ≥75% per-market & per-family forecast/sim agreement retained; audited price &
  seat directions still correct; adding expected courses lowers forecast table turns; more seats help when
  seat-bound, neutral/harmful when kitchen-bound.
- **Economics:** premium contribution-per-seat-minute leverage reduced from ~4× toward ~3×; premium still wins
  enthusiast; value still wins lunch; a mixed plan still viable in social; multi-course still net-positive.
- **Technical:** 139 prior tests preserved (+ new); determinism; accounting; RNG isolation; forecast immutability;
  scope; goldens deliberately re-baselined & documented.

## 8. Fail criteria (§24,27 over-correction)
Premium stops winning enthusiast / goes loss-making; desserts+starters become universally unprofitable;
KNOWN_RESIDUAL flips (generalist destroyed) as a side effect; `AvgTicketTimeMin` moves (change leaked into the
kitchen path); or the duration change is economically inert everywhere (surface honestly, don't force it).

## 9. Timebox & review (§32,35)
12–22 focused hours, ≤2 refinement cycles. If it cannot complete honestly in the box: stop, preserve evidence,
report, request an owner decision — do not auto-start another correction. Deliver the §35 report + open the
focused PR (do not merge; no human tests; no M1). Gate recommendation uses Verdict/Action; `Continue` = request a
focused independent re-review (does not authorize human tests, M1, or merge).
