# Current State

**As of:** 2026-07-29 · **Branch:** `fix/m0-price-forecast-integrity` (continues the audit-correction line)
**Milestone:** M0 — Headless Service Lab. **Status:** SECOND bounded correction (strategy integrity +
forecast) COMPLETE; awaiting independent re-review + owner-run human playtests.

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

See `../reports/m0/M0-CORRECTION-2-REPORT.md`, `../reports/m0/M0-CORRECTION-REPORT.md`,
`../reports/m0/PRE-FIX-2-EVIDENCE.md`, `../reports/m0/PRE-FIX-AUDIT-EVIDENCE.md`.

## What is complete
- Repository initialized; full structure; license; determinism/architecture/design/product/risk/commercial/
  playtest/asset docs; the original v1 charter preserved immutably in `docs/archive/2026-07-28/`.
- **M0 simulation core** (`src/RestaurantSim.Core`): deterministic, integer-only, seeded streams, no wall
  clock — service simulator, demand/choice model, quality/satisfaction, economy, causal autopsy, forecast,
  FNV-1a state checksum. Fixtures: 3 segments, 12 recipes, 8 employees, 3 market scenarios, 9 named strategies.
- **CLI** (`src/RestaurantSim.Cli`): inspect → plan → forecast → commit → autopsy → revise → run again.
- **Harness** (`src/RestaurantSim.Harness`): distribution/dominance/determinism analysis → `reports/`.
- **Tests:** 117 passing across 3 projects (invariants, determinism, golden scenarios, balance properties).
- **Evidence** (200 seeds/cell) committed under `reports/`.

## Latest test status
`dotnet test` → **117 passed, 0 failed** (Core 54, Determinism 31, Scenario 32) after the second correction.
The second pass adds `PriceElasticityTests` (7: WTP/resistance smoothness, overprice unprofitability,
per-dish anchoring, segment ordering, dominator beaten), `ForecastDirectionTests` (4: seat/cook/pricing
directionality), and `DominanceFrontierTests` (3: opposed regimes, no near-optimal-everywhere plan, the
searched champion is not a dominator), plus updated calibration and re-baselined goldens. Re-run to confirm.

## Latest determinism status
Harness determinism check: **PASS** for the sampled matrix (same seed ⇒ identical checksum). Golden
checksums locked in `tests/RestaurantSim.Scenario.Tests`. Cross-OS CI comparison is an OPEN item.

## Balance status
Among the nine named strategies, distinct winners across 3 markets: **2 of 3** → no single dominant strategy.
The rigorous check is a **frontier search**: the best generalist plan is **~$1170 below the per-market
frontier in its worst market**, and the per-market optima are distinct, structurally-opposed regimes (value
lunch → fair-priced/high-capacity; enthusiast → premium/lean) — so **no cross-market dominator** (the first
pass's residual NEW-1 exploit is resolved, not deferred). Caveat (disclosed): the named strategies are
illustrative and under-optimized versus the frontier; enriching them and reviewing labor/throughput economics
are M0.5 items (DECISION-LOG D-024). See `reports/balance/distribution.md`,
`reports/balance/dominance-search.md`, and `docs/design/M0-BALANCE-HYPOTHESES.md`.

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
