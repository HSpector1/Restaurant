# Locked Correction Plan — M0 Economic Coherence (§6)

Reconciled from the independent review and the 5-agent read-only investigation (economics, market semantics,
forecast alignment, search protocol, labor). Locked before implementation.

1. **Reviewed baseline:** PR #3 head `7fd1fbc`. Branch `fix/m0-economic-coherence` → PR #4 (targets PR #3).
2. **Both High findings reproduced** (see `PRE-FIX-3-EVIDENCE.md`): forecast pricing-direction reversal in the
   value lunch (forecast +$491 up / actual −$133 down at 1.5×); a fixed premium generalist within ~10% of every
   market and winning the value lunch (+68%).
3. **Root-cause decomposition:**
   - **Shared cause (both Highs):** `Party.BudgetPerCover` is computed but never read — the sim has **no per-cover
     affordability ceiling**. 95.4% of the premium plan's value-lunch contribution is uncapped skim of the
     high-budget social/enthusiast minority (on pure value diners the fair plan wins ~4×). The value-lunch
     identity ("budget-constrained, throughput matters") is not mechanically expressed.
   - **Forecast-specific:** the forecast has no ordering-side resistance — it assumes 100% of arriving covers order
     the full inflated check (`Forecast.cs` checkPerCover), so raising prices only raises the check. The sim
     instead collapses per-cover ordering yield via `ResistBp` (+ now affordability).
   - **Search-specific:** the harness search is random-only (no local optimization) and the frontier tests compare
     against a 2-item straw-man, so "no dominator" was an under-powered-search artifact.
   - **Labor:** NOT a cause. Max staffing is never optimal (peak 5–6 cooks, last cook negative marginal); rational
     level is market-dependent; labor is 19–22% of revenue. No labor change.
4. **Chosen corrections (by layer):**
   - **(a) Simulation-formula — per-cover affordability.** New `PriceModel.AffordBp(price, remainingBudget,
     sensitivityBp)`: smooth hyperbolic decay (mirrors `ResistBp`), full at/below remaining budget, segment-scaled
     strictness, floor `AffordFloorBp`. `Simulator.OrderDishes` tracks each cover's remaining budget across courses
     and `PickBest` folds affordability into the order weight. Keyed to the party's **jittered** `BudgetPerCover`.
     Constants `AffordScaleBp=3000`, `AffordFloorBp=100`. No name/recipe branch; smooth (no cliff).
   - **(b) Forecast-approximation — order yield.** New `Forecaster` helper computes a segment-mix-weighted
     `OrderYieldBp` from the ordered course mix reusing `Wtp`/`ResistBp`/`CoherenceWeightBp`/`AffordBp`, and scales
     expected completed covers **and** revenue by it. Checksum-free (forecaster only). Calibrated against held-out
     sim contribution to keep it directional without a systematic downward bias.
   - **(c) Search protocol.** Rewrite the harness search: complete fixed plan with **per-dish** prices, all-8
     assignments, seats, acceptance; **two** methods (multi-start hill-climb + broad random) at equal compute;
     three-way held-out seed split (development / tuning / final large primes); frontier = top-K distinct near-optima;
     generalist regret reported as **percent** of frontier. Rewrite `DominanceFrontierTests` to test against a
     searched frontier, not a straw-man. Compute capped for CI.
   - **(d) Labor:** unchanged.
5. **Rejected alternatives:** raising wages / an overstaffing tax to fix dominance (E proved it cannot flip the
   relative ranking, ~5.16× wage hike needed, would just make low-volume markets unprofitable for everyone);
   lowering premium suggested prices / a hard price cap / a value-market name branch (all forbidden or off-layer);
   retract-and-re-scope only (owner chose the fix path).
6. **Units/rounding:** integer cents, basis points (Bp=10000), `FixedMath.MulDivRound`. No floats in Core.
7. **Files allowed to change:** `PriceModel.cs`, `Tuning.cs`, `Simulator.cs`, `Forecast.cs` (+ `Demand.cs` only if
   the forecast reuse requires it); `Harness/Program.cs`; the scenario/forecast/frontier test files; docs; reports.
   Possibly `M0Content.cs` **only** if a locked gate cannot be met at current fixtures (minimal, documented).
8. **Locked context-dependence gate (§11):** no fixed complete plan within **10%** of best in all 3 markets (report
   5/15/20%); a value/throughput config within 5% of best lunch; a premium config within 5% of best enthusiast;
   lunch vs enthusiast winners differ on ≥2 of {menu, price regime, staffing, capacity, bottleneck}. Current
   prototype: worst generalist regret **33%**, value wins lunch, premium wins enthusiast, structural diff — PASS.
9. **Locked forecast gate (§13):** audited lunch 1.0→1.5× and seats 46→66 correct; pairwise ≥85% overall / ≥75%
   per market / per core family; positive ranking correlation each market; coverage meets stated, no near-zero class.
10. **Locked validation seeds:** development/tuning on their own bases; **final held-out** large-prime bases never
    used for tuning (e.g. 55555557, 88888883, 32452843, 1000000007) — disjoint from the builder's tuning seeds.
11. **Locked acceptance thresholds:** as in §8/§9 above.
12. **Implementation ownership:** lead-driven inline (changes are tightly coupled through the shared budget
    primitive → sim → forecast → goldens); adversarial re-verification by independent agents before the report.
13. **Estimated effort:** ~16–24 focused builder hours (within the §18 timebox).
14. **Highest uncertainty:** (a) calibrating `AffordScaleBp` so premium stays viable in enthusiast without a mirror
    "cheap main wins everywhere" dominator; (b) calibrating the forecast `OrderYield` level to fix direction without
    a downward bias; (c) whether enthusiast/social budget tiers need a minimal nudge if the enthusiast premium frontier
    reads too thin. Resolve each with held-out sweeps, not single seeds.
