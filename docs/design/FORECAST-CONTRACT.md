# Forecast Contract (pre-service prediction)

**Status:** Locked for M0. Implemented by `RestaurantSim.Core/Forecast.cs` and the `Forecast*` constants in
`Tuning.cs`. Materially revised by the **second bounded correction** (audit finding H3, per-station bottleneck
+ over-acceptance waste) and again by the **third bounded correction** (economic-coherence finding High A, the
segment-mix order model below). The forecast is computed from pre-commit information only, stored immutably,
and compared against the actual; it is never recomputed with post-service knowledge.

> The forecast is **advisory** and never feeds the simulation or the checksum. It exists so the player can
> reason about a plan before committing, and so forecast-vs-actual gaps are legible.

## Why this was revised

The audit found the forecast **reversed a real decision**: raising seats from 46 to 66 on a kitchen-bound
plan raised the *forecast* by ~$483 while the *actual* fell by ~$377. The cause was a kitchen capacity
estimate **averaged across stations**, which never saw the true station wall (e.g. two mains sharing one
grill), so it read too high, never bound, and made extra seats look free. This contract makes the forecast
model the binding constraint and the cost of over-seating, so its directionality matches reality.

## What it outputs (`ForecastSnapshot`)

1. **Demand opportunity** — the average-capacity, zero-loss ceiling: `min(attempted covers, kitchen cap,
   seat cap)`. The best case if every seated party completed. *Not* what completes.
2. **Expected covers** — demand opportunity × **realization** (peaking + walkouts + comps). The honest point
   estimate.
3. **Expected contribution** + a **low/high band** — revenue − ingredients − labor − overhead −
   over-acceptance waste, with a wide, downward-skewed interval.

## The three fixes that restored directionality

### 1. Per-station kitchen bottleneck (not an average)

Kitchen cover capacity is the **minimum over stations** of `stationWork / workPerCover`, where each station's
work is its assigned crew's speed × station-fit × service-minutes × `SlotsPerCook`, and `workPerCover` is
that station's expected active-minutes per cover (course-probability weighted, complexity-loaded). An empty
station is not a constraint. This is the same station model the simulator uses, so the two cannot drift.

*Effect:* two mains on one grill now shows the grill as the wall, so the kitchen cap binds at the real
number instead of an inflated average.

### 2. Realization keyed off kitchen throughput only

`RealizationBp` (fraction of the ceiling that completes) is keyed on **peak-minute cover demand vs the
kitchen's per-minute capacity** — *not* `min(kitchen, seat)`. Peaking is a kitchen phenomenon, so adding
seats past the kitchen wall cannot raise realization or expected completed covers.

```
realizationBp = clamp(BaseBp - peakOverPct * PeakPenaltyBp, FloorBp, BaseBp)
```

### 3. Over-acceptance waste

Seats above the kitchen wall create covers that get seated but cannot be served; their ingredients are sunk
for no revenue. Modeled explicitly, and *only when demand actually pressures the kitchen* (slack demand
wastes nothing):

```
overSeats        = max(0, seatCoverCap - kitchenCoverCap)
demandPressureBp = clamp(attemptedCovers / kitchenCoverCap, 0, 10000)
wasteCovers      = overSeats * demandPressureBp / 10000
overAcceptCost   = wasteCovers * ingPerCover * ForecastOverAcceptWasteBp / 10000
```

*Effect:* more seats than the kitchen can serve **reduce** predicted contribution; fewer seats, when
kitchen-bound, **raise** it — the direction the actual moves.

## Order model (price-direction alignment)

Added by the **third bounded correction** (economic-coherence review, finding High A). The audit found the
forecast recommending the **wrong pricing direction** in the value lunch: raising every price 1.0x→1.5x made
the *forecast* rise while the *actual* fell. The cause was an ordering side that had no price resistance — the
forecast assumed 100% of arriving covers order the full inflated check, so higher prices could only raise the
predicted check. The sim does the opposite: per-cover ordering collapses as prices climb past WTP and past the
per-cover budget. The two disagreed on the sign of the decision.

The fix is a **segment-mix-weighted order model** that mirrors the sim's `PickBest` at the segment level,
reusing the **same primitives** the sim uses so the forecast's price response cannot drift from it:
`Wtp`, `ResistBp`, `CoherenceWeightBp`, and `AffordBp`. For each segment, weighted by the scenario's segment
mix, it computes two things:

1. **A utility-weighted realized check.** Each course's price is a utility-weighted average over the menu,
   where each dish's weight folds in WTP resistance, menu coherence, and affordability against the segment's
   remaining budget (spent down across courses). Because raising every price shifts orders **toward the
   cheaper dishes**, the realized check rises **sub-proportionally** to the menu prices — it does not track
   the sticker prices one-for-one the way the old model did.

2. **An affordability/utility-driven order yield.** A smooth step around the sim's shared `MinOrderUtility`
   floor: a segment's covers hold near 100% ordering until that segment's **best main** becomes genuinely
   unaffordable or over-WTP, at which point yield falls (those covers walk without ordering). Yield never
   drops to zero — it is floored at `ForecastOrderYieldFloorBp = 1000`, a smooth asymptote, not a cliff. The
   yield scales **both** expected completed covers **and** revenue, so an unaffordable premium menu on a
   budget-constrained market predicts fewer covers at a lower check — the direction the actual moves.

`MinOrderUtility` was promoted to `Tuning` so the sim's `PickBest` and the forecast's order model share one
constant and cannot diverge on the ordering threshold. The whole order model lives in `Forecast.cs` and is
**checksum-free**: it changes only the forecaster's advisory output, never the sim or the FNV-1a checksum.

*Effect:* the audited value-lunch case now agrees on sign — forecast down and sim down at 1.5x — and the
pricing-direction agreement rises to ≥85% across markets (locked in `EconomicCoherenceTests` /
`ForecastDirectionTests`). See DECISION-LOG D-026.

**Realization-floor de-bias.** The reviewer separately flagged that the completed-cover point estimate was
biased *low* (the per-station ceiling under-counts). `ForecastRealizationFloorBp` was raised **4200 → 5600** to
lift the floor of the realization factor, reducing that systematic under-count without over-predicting the
ceiling. This is a calibration change to the point estimate, not to the directional logic.

## The contribution band

Contribution swings with operating leverage, so the band width scales with expected **revenue** (a stabler
base than near-zero contribution), is skewed low (`ForecastBandDownBp` > `ForecastBandUpBp`), and carries a
fixed buffer (fixed overhead) so near-zero contributions still get a real interval. The stated confidence is
the **measured** held-out coverage, deliberately quoted *below* what the band actually achieves — honest, not
aspirational.

## Constants (`Tuning.cs`)

| Constant | Value | Meaning |
|---|--:|---|
| `ForecastRealizationBaseBp` | 9000 | realization when the peak fits capacity |
| `ForecastRealizationFloorBp` | 5600 | realization floor under heavy oversubscription (raised 4200→5600 by the third correction to de-bias the completed-cover under-count) |
| `ForecastOrderYieldFloorBp` | 1000 | seated covers never fully stop ordering (smooth floor on the order yield) |
| `MinOrderUtility` | 110 | below this appeal-utility a course is not ordered (shared by the sim's `PickBest` and the forecast order model) |
| `ForecastRealizationPeakPenaltyBp` | 42 | realization lost per 1% the peak exceeds capacity |
| `ForecastOverAcceptWasteBp` | 8000 | fraction of a wasted cover's ingredient charged when seats exceed the kitchen |
| `ForecastBandDownBp` | 5800 | downside band as a fraction of revenue |
| `ForecastBandUpBp` | 4800 | upside band as a fraction of revenue |
| `ForecastStatedConfidenceBp` | 5500 | stated confidence (below measured held-out coverage) |
| `ForecastAvgDwellMin` | 34 | assumed party dwell for the seat-turn estimate |
| `SlotsPerCook` | 4 | concurrent covers a cook advances (shared with the sim) |

## Directional guarantees (locked as `ForecastDirectionTests`)

1. Adding seats **past the kitchen wall** does not raise predicted contribution.
2. Adding a **needed cook** at the bottleneck station raises predicted contribution.
3. Adding seats **when seating is the bind** does not lower predicted contribution.
4. **Extreme overpricing** lowers predicted completed covers (the forecast shares `PriceModel`).
5. **Pricing direction now matches the sim.** Raising every value-lunch price 1.0x→1.5x lowers *both* the
   forecast and the actual — the sign reversal the audit found is gone. Across markets the forecast agrees
   with the sim on the direction of a price move **≥85%** of the time; the audited value-lunch case agrees.
   Locked in `EconomicCoherenceTests` (`Forecast_and_sim_agree_on_value_lunch_pricing_direction`,
   `Forecast_and_sim_pricing_direction_agree_across_markets`).

## Measured calibration (held-out seeds, separate from tuning)

Measured on the held-out large-prime seed bases (55555557 / 88888883) the builder did not tune on:

- **Pricing-direction agreement (forecast vs actual): ≥85%** across markets, with the audited value-lunch
  1.0x→1.5x case now agreeing (forecast down, sim down). This is the third correction's headline fix.
- **Seat-direction agreement (forecast vs actual):** the 46→66 seat move is still correctly predicted **down**
  (forecast down, actual down) — the capacity decision the second correction fixed stays fixed.
- **Band coverage: ~69% held-out** against a **stated 55%** — the band remains honestly conservative
  (stated confidence deliberately quoted below the measured coverage).
- **Expected-covers error** on the headline case is a coarse pre-service approximation; the realization-floor
  de-bias (4200→5600) reduces the completed-cover under-count the reviewer flagged. The per-station cap can
  under-predict but no longer over-predicts the ceiling. See `reports/balance/forecast-calibration.md`.

## Out of scope (deliberately)

No multi-service learning, no Bayesian update from prior actuals, no confidence that narrows with experience,
no per-station queue simulation in the forecast. The forecast stays a single-shot analytic approximation; its
job is to be **directionally correct and honestly bounded**, not exact.
