# M0 Cross-Market Dominance Search

Question: does a SINGLE plan sit near the best-achievable contribution in ALL three markets
(a cross-market dominator), or are the per-market optima DISTINCT plans (healthy context-dependence)?

Searched **3290** configurations (4x800 random + archetype sweep) x 80 seeds each, held-out base 900000.

## Per-market frontier (best contribution found) — the plans are DISTINCT

| Market | Best contribution | Winning plan |
|---|--:|---|
| lunch-rush | $2078.00 | menu[Classic Burger@$21.00, Ribeye Steak@$59.00, Fish & Chips@$25.00, Ice Cream@$10.00] seats 55, 8 staff |
| social-dinner | $4094.28 | menu[Fish & Chips@$65.25, Seared Scallops@$17.25, Ribeye Steak@$90.27] seats 47, 7 staff |
| enthusiast-evening | $4289.34 | menu[Fish & Chips@$65.25, Seared Scallops@$17.25, Ribeye Steak@$90.27] seats 47, 7 staff |

## Best generalist (the single plan closest to winning everywhere)

Plan: menu[Ribeye Steak@$59.00, Fish & Chips@$25.00, Ice Cream@$10.00] seats 40, 8 staff
- lunch-rush: $572.00 (frontier $2078.00)
- social-dinner: $3656.50 (frontier $4094.28)
- enthusiast-evening: $2910.50 (frontier $4289.34)
- **worst-market deficit to frontier: -$1506.00**

> **No cross-market dominator found.** The best generalist is -$1506.00 below the frontier in its worst market — far outside the $150.00 near-optimal band. The per-market optima are distinct, structurally-opposed regimes (fair-priced / high-capacity for the value lunch vs premium / lean for the enthusiast evening), so context genuinely changes the best strategy.

## Note on the NAMED strategies
The nine named strategies are illustrative archetypes, not frontier-optimal. A searched plan can
beat every named market winner without being a cross-market dominator (it merely out-optimizes the
hand-authored baselines). That is why this report tests against the searched frontier, not the named set.

Named-best medians (for reference): lunch-rush $838.65, social-dinner $1963.26, enthusiast-evening $2471.16.
