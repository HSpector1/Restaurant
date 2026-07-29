# Forecast Contract (pre-service prediction)

**Status:** Locked for M0. Implemented by `RestaurantSim.Core/Forecast.cs` and the `Forecast*` constants in
`Tuning.cs`. Materially revised by the **second bounded correction** (audit finding H3). The forecast is
computed from pre-commit information only, stored immutably, and compared against the actual; it is never
recomputed with post-service knowledge.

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
| `ForecastRealizationFloorBp` | 4200 | realization floor under heavy oversubscription |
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

## Measured calibration (held-out seeds, separate from tuning)

- **Seat-direction agreement (forecast vs actual): 11/12** across markets and seat levels — the forecast now
  moves the same direction as reality on the capacity decision it used to reverse.
- **Band coverage: 66%** in-harness / **73%** held-out overall (Value/named 64%, adversarial 71%, capacity
  82%, price 87%) against a **stated 55%** — the band is honestly conservative in every plan class.
- **Expected-covers error** on the auditor's headline case (Focused Value / lunch) is within ~40% of the
  actual mean, versus the old ~135-vs-98 ceiling; the per-station cap is a coarse pre-service approximation,
  so the point estimate can under-predict but no longer over-predicts the ceiling. See
  `reports/balance/forecast-calibration.md`.

## Out of scope (deliberately)

No multi-service learning, no Bayesian update from prior actuals, no confidence that narrows with experience,
no per-station queue simulation in the forecast. The forecast stays a single-shot analytic approximation; its
job is to be **directionally correct and honestly bounded**, not exact.
