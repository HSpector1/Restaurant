# Pre-Fix Evidence — Economic-Coherence Correction (baseline `7fd1fbc`)

Captured before the fix, from the independently reviewed PR #3 head `7fd1fbc652fe1660781b6cd514fb229771a28b69`.
Preserved so the two High findings and the baseline economics cannot be silently re-written. All numbers are
median service contribution over held-out seed bases the builder did not use (55555557 / 88888883, 400 sims/cell),
reproduced by the independent reviewer.

## High A — forecast recommends the wrong pricing direction (value lunch)
Balanced 6-item menu, uniform price multiplier, lunch-rush:

| transition | forecast Δ | actual Δ | agree? |
|---|--:|--:|:--:|
| 1.0× → 1.25× | +$885 (up) | +$808 (up) | yes |
| **1.0× → 1.5×** | **+$491 (UP)** | **−$133 (DOWN)** | **SIGN REVERSAL** |

Social and enthusiast agree at 1.5× (premium helps there). Root cause: `DemandModel.ConversionBp` (Demand.cs)
samples only the single top-appeal main's `ResistBp`, while forecast revenue (`Forecast.cs` checkPerCover) scales
with all menu prices, so it under-penalizes moderate overpricing in the price-sensitive market.

## High B — a premium generalist is broadly near-optimal and wins the value lunch
Fixed premium plan `genB` = Ribeye@$84.96, Burger@$21, Scallops@$54, Fondant@$41, 28 seats, full staff.

| plan | lunch | social | enthusiast |
|---|--:|--:|--:|
| genB (fixed premium) | **$4019** | **$8203** | **$7824** |
| ValueVolume (fair-priced, 55 seats) | $2387 | $3564 | $2626 |
| Builder reported frontier (dominance-search.md) | $2350 | $5005 | $4657 |

genB beats the builder's reported frontier in **all three** markets and beats the value plan in the value lunch by
**+68%**. Against a stronger independent (hill-climb) frontier ($4500 / $9060 / $10310), genB's regret is lunch 11%,
social 9%, enthusiast 24% — a single premium plan within ~10–24% of every market optimum. "No cross-market dominator /
structurally-opposed regimes" is not earned; the true per-market optima at baseline are all premium plans.

## Root cause (confirmed by the builder before fix)
`Party.BudgetPerCover` is computed with jitter (Simulator.cs:285–288) but **never read** — ordering
(`OrderDishes`/`PickBest`) is driven only by appeal × per-dish WTP resistance, with **no affordability ceiling**. So a
value cover (budget ~$22) will still buy an $85 dish at floor probability, and a premium menu skims the high-budget
minority in every market. The value-lunch identity ("throughput matters; diners are budget-constrained") is not
mechanically expressed, so per-cover margin always beats volume. This single missing primitive underlies **both** Highs
(it is also why the forecast, which ignores budgets, over-predicts the value of raising prices).

## Baseline technical state (to be preserved)
- 117 tests pass (Core 54, Determinism 31, Scenario 32), determinism byte-identical, accounting reconciles.
- The uniform 2.5× overprice exploit is closed; the H3 seat-direction reversal is fixed. Both must remain fixed.
- Golden checksums at baseline: Focused Value/lunch `0x290EB112568926A4`, Premium Craft/enthusiast
  `0xC9AEF12F9CD876DA`, Balanced Competent/social `0x8BC9E9401D27E91B` (will re-baseline for the intentional
  economic change; recorded here per the golden policy).
