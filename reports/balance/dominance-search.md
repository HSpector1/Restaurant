# M0 Cross-Market Dominance Search

Question: does a SINGLE plan sit near the best-achievable contribution in ALL three markets
(a cross-market dominator), or are the per-market optima DISTINCT plans (healthy context-dependence)?

Searched **3321** configurations (4x800 random + archetype sweep + review champion) x 80 seeds each (fixed; not affected by --seeds), held-out base **271828182**, then multi-start hill-climbed each market frontier and the best generalist (per-dish price/seat/staff moves).

> NOTE: the best-generalist worst-market regret is seed-base-dependent and straddles the 10% threshold (measured ~6-17% across held-out bases; median ~9%). Read the DISTRIBUTION across bases, not this single run's binary verdict. See reports/m0/M0-DEMAND-REWRITE-REPORT.md §C.

## Per-market frontier (best contribution found) — the plans are DISTINCT

| Market | Best contribution | Winning plan |
|---|--:|---|
| lunch-rush | $1378.43 | menu[Classic Burger@$20.97, Roast Chicken@$27.90, Fish & Chips@$20.70, Ice Cream@$10.00] seats 59, 8 staff |
| social-dinner | $5853.79 | menu[Roast Chicken@$46.50, Ribeye Steak@$79.02, Mushroom Risotto@$51.75, Ice Cream@$14.76] seats 45, 8 staff |
| enthusiast-evening | $5531.27 | menu[Roast Chicken@$53.29, Ribeye Steak@$88.50, Mushroom Risotto@$58.29, Ice Cream@$11.66] seats 40, 8 staff |

## Best generalist (the single plan closest to winning everywhere)

Plan: menu[Roast Chicken@$42.31, Ribeye Steak@$76.70, Mushroom Risotto@$45.24, Ice Cream@$14.36] seats 43, 8 staff
- lunch-rush: $1216.30 (frontier $1378.43)
- social-dinner: $5192.40 (frontier $5853.79)
- enthusiast-evening: $4639.91 (frontier $5531.27)
- **worst-market regret vs frontier: 17%** (deficit -$891.36 in enthusiast-evening)

> **No cross-market dominator found.** The best generalist is **17% below the frontier in its worst market** (enthusiast-evening) — far outside the 10% near-optimal band. The per-market optima are distinct regimes (fair-priced / high-capacity for the value lunch vs premium for the enthusiast evening), so context changes the best strategy. This is under a bounded two-method search on held-out seeds, not a proof.

## Note on the NAMED strategies
The nine named strategies are illustrative archetypes, not frontier-optimal. A searched plan can
beat every named market winner without being a cross-market dominator (it merely out-optimizes the
hand-authored baselines). That is why this report tests against the searched frontier, not the named set.

Named-best medians (for reference): lunch-rush $1667.50, social-dinner $2623.06, enthusiast-evening $3051.48.
