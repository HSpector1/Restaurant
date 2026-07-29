# Pre-Fix Evidence — Second M0 Correction (price elasticity + forecast capacity)

Reproductions of the two remaining High findings from the focused independent re-review of PR #2
(comment 5110095931), captured **before** this correction so the defects stay reproducible and the fix
is checkable. Baseline commit: `88c1c0b`. Held-out seeds (not used to tune anything): 3,000,000 / 3,500,000.

## Baseline technical state (to preserve)
- **Tests:** 103 passing (Core 54, Determinism 31, Scenario 18).
- **Golden checksums:** Focused Value/lunch `F07AA46F729A0A8F`, Premium Craft/enthusiast `24EE4A83E7436797`,
  Balanced Competent/social `7C4703D4A5375AF5`.
- **Committed dominance search:** reports 1 all-3-market dominator (500 configs × 40 seeds, acceptance fixed).

## H2 / NEW-1 — price inelasticity (the residual dominator)
**Price sweep** — scale ALL prices of a coherent balanced menu; median contribution (150 held-out seeds).
The defect: contribution keeps rising to ~2.5–3× before finally falling at 4×, i.e. overpricing is optimal.

| market | ×0.5 | ×1.0 | ×1.5 | ×2.0 | ×2.5 | ×3.0 | ×4.0 |
|---|--:|--:|--:|--:|--:|--:|--:|
| lunch-rush | −$1096 | −$434 | **+$92** | −$20 | +$58 | +$30 | −$226 |
| social-dinner | −$1000 | −$2 | +$1100 | +$2485 | **+$2981** | +$2930 | +$1477 |
| enthusiast-evening | −$501 | +$475 | +$1401 | +$2097 | +$2585 | **+$2772** | +$2344 |

**Residual dominator** (single fixed complete plan: `Burger@$26.55, Chicken@$52.14, Scallops@$41.04,
Veggie@$29.54`, seats 36, 8 staff) vs the best NAMED strategy per market (200 held-out seeds):

| market | dominator | named-best | edge |
|---|--:|--:|--:|
| lunch-rush | $530.32 | $321.95 | **+$208 (+65%)** |
| social-dinner | $2090.80 | $495.65 | **+$1595 (+322%)** |
| enthusiast-evening | $1769.19 | $1094.42 | **+$675 (+62%)** |

Root cause: `DemandModel.ConversionBp` and `ServiceSimulator.PickBest` both use
`priceFit = clamp(Bp − overBp·sensitivity/Bp, floor, Bp)` with `overBp = price/budgetShare − 1`. A $52
main for social (57% over budget) still keeps ~71% order weight — far too inelastic. There is no
absolute willingness-to-pay ceiling and no competing "decline to order" outcome, so raising all prices
increases contribution.

## H3 — forecast reverses the seat-capacity decision
Balanced plan, seats 46→66, forecast vs actual mean contribution delta (300 held-out seeds):

| market | forecast Δ | actual Δ | |
|---|--:|--:|--|
| lunch-rush | +$482.96 | −$376.69 | **SIGN REVERSED** |
| social-dinner | +$87.14 | −$164.57 | **SIGN REVERSED** |

Root cause: `Forecaster.Compute` uses `demandOpportunity = min(attempted, kitchenCoverCap, seatCoverCap)`;
adding seats raises `seatCoverCap`, so expected contribution rises even when the kitchen is the binding
constraint and the extra seated covers actually walk out / get comped.
