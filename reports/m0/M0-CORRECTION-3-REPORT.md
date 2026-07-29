# M0 Third Correction — Economic Coherence — Builder's Report

**Branch:** `fix/m0-economic-coherence` (PR #4, targets PR #3) · **Baseline:** PR #3 head `7fd1fbc` · **2026-07-29**

> **Headline (honest):** One of the two Highs is genuinely fixed; the other is improved but **not resolved**,
> and a strengthened search proved it. Read section E and the gate (section I) before anything else.

## A. Baseline
Branched from PR #3 head `7fd1fbc`. The independent re-review found two blocking Highs: **High A** — the
forecast recommended the wrong pricing direction in the value lunch; **High B** — a fixed premium generalist
was broadly near-optimal in all three markets and won the value lunch (no cross-market dominator / opposed
regimes was not earned). See `PRE-FIX-3-EVIDENCE.md`, `LOCKED-CORRECTION-PLAN.md`.

## B. Sub-agent investigation (5 read-only)
Economics (A), market semantics (B), forecast (C), search (D), labor (E). Consensus root cause: the per-cover
budget (`Party.BudgetPerCover`) was computed but **never read** — the sim had no affordability ceiling, so a
premium menu skimmed the high-budget minority in every market (~95% of a premium plan's value-lunch win).
Labor (E) proved max staffing is never optimal (peak 5–6 cooks; last cook negative marginal; labor 19–22% of
revenue) — dominance is pure revenue-side, so no labor change. Search (D) confirmed the PR#3 search was
under-powered (random-only, straw-man frontier tests) and specified a stronger protocol.

## C. Root-cause decomposition
- **Both Highs** trace to the dead budget primitive.
- **High B, deeper:** the true dominator is not a premium-ONLY menu (affordability defeats those) but a
  **mixed "value-chassis + premium-anchor"** menu — a cheap Burger serves the value majority while premium
  Ribeye/Scallops skim the high-budget minority. Because **every** market's fixed arrival mix contains some
  high-budget diners (lunch 35%, social 85%, enthusiast 95%), the premium skim is **additive profit
  everywhere**, and it is additive on top of serving the value majority. No market makes premium anchors a
  liability. This is the same class as the original H2 exploit, now understood at its root.

## D. Corrections applied (kept in this PR)
- **Simulation-formula — per-cover affordability (`PriceModel.AffordBp`).** Smooth, segment-scaled
  affordability vs each cover's remaining budget (mirrors `ResistBp`; no cap, no cliff, name-agnostic).
  `OrderDishes` tracks remaining budget across courses; `PickBest` folds it in. Value diners can no longer buy
  a premium meal; enthusiasts still can. This **defeats premium-only dominators** and makes value diners
  genuinely cheap — a correct, necessary model improvement. Constants `AffordScaleBp=3000`, `AffordFloorBp=100`.
- **Forecast-approximation — order model (checksum-free).** A segment-mix-weighted order yield + utility-
  weighted realized check reusing the sim's own `Wtp`/`ResistBp`/`CoherenceWeightBp`/`AffordBp`, plus a
  realization-floor de-bias (4200→5600). **Fixes High A.**
- **Goldens** deliberately re-baselined (D-027). **Labor** unchanged (E).
- **Harness search** strengthened (multi-start hill-climb, per-dish prices, review-champion seeded, %-regret) —
  and it is this stronger search that surfaced the residual dominator below. The harness now honestly reports
  "DOMINATOR FOUND."

## E. Strategy results — High B is NOT resolved
The strengthened search found a fixed **mixed generalist** (Ribeye ~$82, Burger $21, Scallops ~$44, Fondant
~$33, ~48 seats) that on **held-out seeds** (55555557 / 88888883 / 32452843) is within ~1–2% of the best
per-regime plan in every market: **lunch ~$2178** (a pure-value plan gets only ~$735 there), **social ~$4879**,
**enthusiast ~$4793** (within ~1% of a pure-premium plan). It is a cross-market dominator.

I tested the obvious in-scope levers and they do **not** close it without violating the constraints:
- **Affordability** (applied): kills premium-only menus, but the mixed plan's cheap chassis is affordable to
  value diners, so it survives.
- **Market composition:** making the value lunch 80% value still leaves the mixed plan winning ($1491 vs a
  value plan's $389) — the 15–20% minority skim still dominates, and value plans get *worse*. Not a fix.
- **Lowering premium margins / prices or a value-market penalty:** would destroy premium play (§ objective 7)
  or is an off-layer / name-branch hack (forbidden).

The affordability fix is real progress (premium-only exploits gone, value diners cheap, forecast fixed), but
the **context-dependence gate (§11.1) cannot be met in single-service M0**: a mixed value-chassis + premium-
anchor plan is near-optimal in every market because premium skim of the always-present high-budget minority is
additive. Locked honestly as `EconomicCoherenceTests.KNOWN_RESIDUAL_a_mixed_generalist_still_dominates_every_market`.

## F. Forecast results — High A resolved
Audited value-lunch 1.0×→1.5× now **agrees** (forecast down, sim down). Seats 46→66 still correctly predicted
**down**. Forecast/sim price-direction agreement **≥85%** across markets (`EconomicCoherenceTests`). Band
coverage ~69% held-out vs stated 55%. Checksum-free (forecaster only).

## G. Labor results
No change needed. Overstaffing penalty exists (idle cooks / redundant server lose money; locked as a test);
rational staffing is market-dependent; labor is material. Dominance is revenue-side, not labor.

## H. Technical regression
125 tests pass (Core 54, Determinism 31, Scenario 40), determinism byte-identical, accounting reconciles to
the cent, scope clean (no M1/persistent-world code, no binaries), Debug=Release. All prior corrections intact.

## I. Gate recommendation
```
Verdict: Fail
Action:  Rewrite
```
Per §18: the locked context-dependence gate cannot be met, so the honest recommendation is Fail/Rewrite **on
the strategy-integrity question** — not a rejection of this PR's code. **Keep** the affordability and forecast
corrections (they are correct and resolve High A). But **High B is structurally unresolvable in M0 scope.**

**Load-bearing model that must be redesigned (for M1):** M0 assumes a **single service with a fixed,
menu-independent segment arrival mix and no repeat-visit / reputation feedback.** Under that model a premium
anchor is never contextually inappropriate — the high-budget minority always shows up and always pays, so
skimming them is free profit in every market. The strategy-integrity property ("context changes the best
strategy; no cross-market dominator") therefore **cannot be honestly established in M0**. It requires an M1
mechanism: a **menu/positioning-dependent arrival mix** (a $82-Ribeye lunch menu should not draw the value
neighborhood crowd, nor conjure expense-account diners) and/or **repeat-visit reputation** so that alienating
the value majority with a premium-anchored menu carries a durable cost.

This is the same boundary flagged since the first audit (D-012) and the second correction, now proven
un-closable by pricing / affordability / composition within a single service.

## J. Required independent recheck
1. Reproduce the mixed generalist (Ribeye~$82 + Burger $21 + Scallops~$44 + Fondant~$33, ~48 seats, full staff)
   on your own held-out seeds; confirm it is within ~10% of the best per-regime plan in all three markets.
2. Confirm affordability defeats the premium-ONLY champion and makes value diners budget-bound (`AffordBp`,
   `OrderDishes`), is smooth / name-agnostic / no-cap.
3. Confirm High A: forecast value-lunch 1.0×→1.5× agrees with the sim; seats 46→66 still down; ≥85% matrix.
4. Confirm 125 tests, determinism, accounting, scope, and that the goldens re-baseline is documented (D-027).
5. Adjudicate the §18 call: is High B genuinely un-closable in M0 scope (agree Rewrite/M1), or is there an
   in-scope, principled lever the builder missed?

Do not merge any PR. Do not run the human gate. Do not begin M1.
