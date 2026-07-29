# M0 Cross-Market Dominance Search

Question: does a SINGLE plan sit near the best-achievable contribution in ALL three markets
(a cross-market dominator), or are the per-market optima DISTINCT plans (healthy context-dependence)?

Searched **3290** configurations (4x800 random + archetype sweep) x 80 seeds each, held-out base 900000.

## Per-market frontier (best contribution found) — the plans are DISTINCT

| Market | Best contribution | Winning plan |
|---|--:|---|
| lunch-rush | $2349.50 | menu[Classic Burger@$21.00, Ribeye Steak@$59.00, Fish & Chips@$25.00, Ice Cream@$10.00] seats 55, 8 staff |
| social-dinner | $5005.00 | menu[Ribeye Steak@$73.75, Fish & Chips@$31.25, Ice Cream@$10.00] seats 40, 8 staff |
| enthusiast-evening | $4657.00 | menu[Ribeye Steak@$88.50, Fish & Chips@$37.50, Ice Cream@$10.00] seats 40, 8 staff |

## Best generalist (the single plan closest to winning everywhere)

Plan: menu[Classic Burger@$26.25, Ribeye Steak@$73.75, Fish & Chips@$31.25, Ice Cream@$10.00] seats 40, 8 staff
- lunch-rush: $1180.00 (frontier $2349.50)
- social-dinner: $4280.25 (frontier $5005.00)
- enthusiast-evening: $3549.25 (frontier $4657.00)
- **worst-market deficit to frontier: -$1169.50**

> **No cross-market dominator found.** The best generalist is -$1169.50 below the frontier in its worst market — far outside the $150.00 near-optimal band. The per-market optima are distinct, structurally-opposed regimes (fair-priced / high-capacity for the value lunch vs premium / lean for the enthusiast evening), so context genuinely changes the best strategy.

## Note on the NAMED strategies
The nine named strategies are illustrative archetypes, not frontier-optimal. A searched plan can
beat every named market winner without being a cross-market dominator (it merely out-optimizes the
hand-authored baselines). That is why this report tests against the searched frontier, not the named set.

Named-best medians (for reference): lunch-rush $452.55, social-dinner $1091.35, enthusiast-evening $2149.38.
