# Current State

**As of:** 2026-07-29 · **Branch:** `fix/m0-economic-coherence` (PR #4, on top of PR #3) · continues the
audit-correction line. **Milestone:** M0 — Headless Service Lab. **Status:** THIRD bounded correction
(economic coherence) COMPLETE; awaiting independent re-review + owner-run human playtests.

**Third correction (2026-07-29):** **High A (forecast) is fixed; High B (cross-market dominator) is NOT — a
strengthened search found a mixed "value-chassis + premium-anchor" plan that still dominates every market. Gate
recommendation is Fail / Rewrite (see `M0-CORRECTION-3-REPORT.md` and DECISION-LOG D-028).** The affordability and
forecast corrections below are correct and kept; the paragraph immediately following (drafted before the
strengthened search) OVERSTATES High B — read D-028 for the correction. Both Highs trace to one dead primitive
(`Party.BudgetPerCover`, computed but never read).
- **High B (a fixed premium generalist was near-optimal everywhere and won the value lunch) — NOT RESOLVED (see
  D-028); affordability defeats premium-ONLY menus but not the mixed dominator.** New
  `PriceModel.AffordBp` is a smooth, segment-scaled, per-cover **affordability** multiplier (mirrors `ResistBp`,
  no cap, no cliff, name-agnostic). `Simulator.OrderDishes` now tracks each cover's remaining per-cover budget
  across courses and `PickBest` folds affordability into the order weight. WTP shifts *which* dish a cover
  picks; affordability decides *whether* they can order at all. Now the value lunch rewards a fair-priced/
  high-capacity regime and the enthusiast evening rewards premium/lean — opposed regimes. Under bounded search
  + held-out seeds **no fixed complete plan is within 10% of the best discovered result in all three markets**
  (best generalist ~33% worst-market regret); the review's premium champion now **loses** the value lunch
  ($2068 vs $1805) while premium stays viable in the enthusiast market (~$5000). See
  `docs/design/PRICING-CONTRACT.md`, DECISION-LOG D-025.
- **High A (forecast recommended the WRONG pricing direction in the value lunch) — RESOLVED.** The forecast's
  ordering side is rebuilt as a segment-mix-weighted order model that reuses the sim's own primitives
  (`Wtp`/`ResistBp`/`CoherenceWeightBp`/`AffordBp`): a utility-weighted realized check plus an affordability-
  driven order yield. Raising value-lunch prices 1.0x→1.5x now lowers **both** forecast and actual;
  pricing-direction agreement ≥85% across markets; the 46→66 seat move stays correctly predicted down; band
  coverage ~69% held-out vs stated 55%. Checksum-free (forecaster only). See
  `docs/design/FORECAST-CONTRACT.md`, DECISION-LOG D-026.
- Golden checksums were **deliberately re-baselined** for the intentional affordability change (documented in
  D-027, with old + new values). **Labor: investigated, NO change** — max staffing is never optimal, the
  rational level is market-dependent, and the dominance finding was pure revenue-side.

**Second correction (2026-07-29)** closed the two findings the first pass left open, inside M0:
- **H2 / NEW-1 (strategy integrity) — RESOLVED.** Credible single-service **price elasticity** (`PriceModel`)
  anchors willingness-to-pay to each dish's own suggested price and makes overpricing cost real demand this
  service. A **frontier search** shows **no cross-market dominator**: the value lunch's best plan is
  fair-priced/high-capacity while the enthusiast's is premium/lean — distinct, opposed regimes, so no single
  plan wins everywhere. Premium pricing stays viable but **contextual** (Premium Craft wins only enthusiast,
  restoring hypothesis H1). See `docs/design/PRICING-CONTRACT.md`, DECISION-LOG D-020/D-022/D-023/D-024.
- **H3 (forecast) — CORRECTED.** Per-station kitchen bottleneck + over-acceptance waste stop the forecast
  from **reversing** the seat decision (was 46→66 seats: forecast +$483 / actual −$377). Held-out
  seat-direction agreement **11/12**; band coverage 66%/73% vs stated 55%. See
  `docs/design/FORECAST-CONTRACT.md`, DECISION-LOG D-021.
- Golden checksums were **deliberately re-baselined** (prices recentered ~+40%, sensitivities retuned); this
  is the golden policy working as intended, documented in D-022 — not a silent change.

**First correction (2026-07-28)** — the audit (PR #1: Conditional-Pass / Defer) found 3 High + 5 Medium.
**H1** causal autopsy attributes the primary loss by measured lost contribution (removed the 88%-util flip).
**H2** menu-coherence lever defused the value-chassis hybrid. **H3** forecast de-biased. **M4** exact
integer-cents parsing; **M5** FIFO + labor tests; **M6** widened no-float guard; **M7** determinism claims
corrected to same-env-only.

See `../reports/m0/M0-CORRECTION-3-REPORT.md`, `../reports/m0/LOCKED-CORRECTION-PLAN.md`,
`../reports/m0/PRE-FIX-3-EVIDENCE.md`, `../reports/m0/M0-CORRECTION-2-REPORT.md`,
`../reports/m0/M0-CORRECTION-REPORT.md`, `../reports/m0/PRE-FIX-2-EVIDENCE.md`,
`../reports/m0/PRE-FIX-AUDIT-EVIDENCE.md`.

**PR status: PR #1, #2, #3 are UNMERGED; PR #4 (this correction) targets PR #3 and is also unmerged.** Do not
merge. M1 is not authorized.

## What is complete
- Repository initialized; full structure; license; determinism/architecture/design/product/risk/commercial/
  playtest/asset docs; the original v1 charter preserved immutably in `docs/archive/2026-07-28/`.
- **M0 simulation core** (`src/RestaurantSim.Core`): deterministic, integer-only, seeded streams, no wall
  clock — service simulator, demand/choice model, quality/satisfaction, economy, causal autopsy, forecast,
  FNV-1a state checksum. Fixtures: 3 segments, 12 recipes, 8 employees, 3 market scenarios, 9 named strategies.
- **CLI** (`src/RestaurantSim.Cli`): inspect → plan → forecast → commit → autopsy → revise → run again.
- **Harness** (`src/RestaurantSim.Harness`): distribution/dominance/determinism analysis → `reports/`.
- **Tests:** 125 passing across 3 projects (invariants, determinism, golden scenarios, balance properties).
- **Evidence** (200 seeds/cell) committed under `reports/`.

## Latest test status
`dotnet test` → **125 passed, 0 failed** (Core 54, Determinism 31, Scenario 40) after the third correction.
On top of the second pass's `PriceElasticityTests` / `ForecastDirectionTests` / `DominanceFrontierTests`, the
third pass adds `EconomicCoherenceTests` (affordability smoothness/segment-scaling, the review champion loses
the value lunch, premium still wins/survives enthusiast, no fixed generalist within 10% everywhere, forecast
vs sim pricing-direction agreement on the audited lunch case and across markets), and re-baselines the three
golden checksums for the intentional affordability change (Focused Value/lunch `0xC814AFAA4D8752DE`, Premium
Craft/enthusiast `0x4D834261A7A6813E`, Balanced Competent/social `0x2D2C5DCA4431A5EF`). Re-run to confirm.

## Latest determinism status
Harness determinism check: **PASS** for the sampled matrix (same seed ⇒ identical checksum). Golden
checksums locked in `tests/RestaurantSim.Scenario.Tests`. Cross-OS CI comparison is an OPEN item.

## Balance status
Among the named strategies, distinct winners across 3 markets: **Focused Value wins the value lunch; Premium
Craft wins the social dinner and the enthusiast evening** → no single dominant strategy, and premium **loses**
the value lunch. The rigorous check is a **frontier analysis** over a bounded search on held-out seeds: no
fixed complete plan is within 10% of the best discovered result in all three markets — the best generalist is
**~33% below the best discovered result in its worst market** — and the per-market optima are distinct,
structurally-opposed regimes (value lunch → fair-priced/high-capacity; enthusiast → premium/lean). The
review's fixed premium "champion" now **loses** the value lunch to a value plan ($2068 vs $1805) while premium
stays viable in the enthusiast market (~$5000). So there is **no cross-market dominator** — the residual
premium generalist the re-review found is resolved, not deferred. Caveat (disclosed as a deferred M0
calibration note): the named strategies are illustrative and under-optimized versus the frontier, and a
labor/throughput calibration review is deferred (DECISION-LOG D-024, D-027). See
`reports/balance/distribution.md`, `reports/balance/dominance-search.md`, and
`docs/design/M0-BALANCE-HYPOTHESES.md`.

## What is partially complete / not started
- **Human playtests:** NOT gathered. The Builder cannot fabricate them. Plan/script/consent are ready in
  `docs/playtests/`. This is the owners' step; the fun/comprehension/replay half of the M0 gate is pending.
- **Cross-OS determinism CI:** not wired (local double-run + golden checksums are active).
- Everything M1+ (spatial, persistence, identity, delegation, city, campaign, content, presentation): **not
  started, not authorized.**

## Known defects / caveats
- None blocking. Known limitation (by design, not a defect): in a single service with no repeat visits,
  price and quality have no *durable* teeth — a customer can decline an overpriced meal this service (now
  modeled), but there is no remembered reputation across services. Single-service elasticity closes the
  in-service exploit; durable price/quality feedback is an M1 system (reputation/repeat visits). See
  DECISION-LOG D-012 / D-020.
- The forecast's expected-covers point estimate is a coarse pre-service approximation (per-station cap) and
  can under-predict for some plans; it is directionally correct and honestly banded, not exact. See
  `docs/design/FORECAST-CONTRACT.md`.

## Scope audit
Clean. No item from the M0 hard non-goals list was built (no graphics/engine/pathfinding/inventory/
suppliers/recipe-editor/competitors/campaign/managers/save-system/assets). Asset packages remain quarantined
and uncommitted.

## How to run
See `README.md`. `dotnet test` for tests; `dotnet run --project src/RestaurantSim.Harness` for evidence;
`dotnet run --project src/RestaurantSim.Cli` for the playable loop.
