# M0 Cross-Market Dominance Search

Question: does a SINGLE plan sit near the best-achievable contribution in ALL three markets
(a cross-market dominator), or are the per-market optima DISTINCT plans (healthy context-dependence)?

Searched **3321** configurations (4x800 random + archetype sweep + review champion) x 80 seeds each (fixed; not affected by --seeds), held-out base **271828182**, then multi-start hill-climbed each market frontier and the best generalist (per-dish price/seat/staff moves).

> NOTE: the best-generalist worst-market regret is seed-base-dependent and straddles the 10% threshold (measured ~6-17% across held-out bases; median ~9%). Read the DISTRIBUTION across bases, not this single run's binary verdict. See reports/m0/M0-DEMAND-REWRITE-REPORT.md §C.

## Per-market frontier (best contribution found) — the plans are DISTINCT

| Market | Best contribution | Winning plan |
|---|--:|---|
| lunch-rush | $1390.77 | menu[Classic Burger@$20.97, Roast Chicken@$27.90, Fish & Chips@$22.50, Ice Cream@$10.50] seats 57, 8 staff |
| social-dinner | $5861.80 | menu[Roast Chicken@$46.50, Ribeye Steak@$79.02, Mushroom Risotto@$50.19, Ice Cream@$14.76] seats 47, 7 staff |
| enthusiast-evening | $5634.38 | menu[Roast Chicken@$46.50, Ribeye Steak@$84.96, Mushroom Risotto@$54.27, Ice Cream@$14.99] seats 42, 8 staff |

## Best generalist (the single plan closest to winning everywhere)

Plan: menu[Roast Chicken@$44.64, Ribeye Steak@$82.18, Mushroom Risotto@$49.67, Ice Cream@$14.90] seats 47, 7 staff
- lunch-rush: $1279.86 (frontier $1390.77)
- social-dinner: $5938.97 (frontier $5861.80)
- enthusiast-evening: $5348.25 (frontier $5634.38)
- **worst-market regret vs frontier: 6%** (deficit -$286.13 in enthusiast-evening)

> **A cross-market dominator EXISTS** — a single fixed plan is within 10% of the frontier in ALL three markets. Report to owners, do not proceed to the human gate.

## Note on the NAMED strategies
The nine named strategies are illustrative archetypes, not frontier-optimal. A searched plan can
beat every named market winner without being a cross-market dominator (it merely out-optimizes the
hand-authored baselines). That is why this report tests against the searched frontier, not the named set.

Named-best medians (for reference): lunch-rush $1682.50, social-dinner $1816.50, enthusiast-evening $2313.06.
