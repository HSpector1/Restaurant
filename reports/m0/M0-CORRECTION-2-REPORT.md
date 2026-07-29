# M0 Second Correction — Strategy Integrity & Forecast — Builder's Report

**Branch:** `fix/m0-price-forecast-integrity` · **Date:** 2026-07-29 · **Scope:** the two findings the first
correction left open (H2/NEW-1 strategy integrity, H3 forecast). Not M0.5, not M1, not a general balance pass.

---

## A. Reviewed baseline

Branched from the first-correction line. The re-review had left two open questions:
- **H2 / NEW-1:** a uniformly-overpriced coherent menu robustly dominated all three markets because demand was
  grossly price-inelastic. The first pass disclosed it and deferred it to M0.5.
- **H3:** the forecast reversed the seat-capacity decision (46→66 seats: forecast +$483, actual −$377).

The re-review's charge: implement credible single-service price elasticity that removes the overpricing
dominance while preserving premium pricing as a viable contextual strategy, and correct the forecast so seats
past the kitchen bind add zero/negative contribution. No arbitrary anti-exploit patch, no hard price cap, no
name/fixture branch, no single-threshold cliff.

## B. Investigation and independent verification

Phase-B investigation was conducted as direct instrumented probing (documented in `PRE-FIX-2-EVIDENCE.md` and
this report), not as four separate read-only sub-agents. **After** the work was implemented and green, three
**independent adversarial verification agents** re-ran the claims from scratch (their own scratch code against
the built Core, no reuse of the harness):
1. **Price-elasticity verifier** — reproduce dominance, WTP anchoring, smoothness, premium viability.
2. **Forecast verifier** — reproduce the seat-direction fix and held-out calibration.
3. **Scope/determinism/accounting verifier** — tests, determinism, no-float, accounting, non-goals, git.

Verifiers 2 and 3 returned clean (all VERIFIED / PASS with honest caveats). **Verifier 1 refuted the original
"0 dominators" claim** — and it was right: see §E. That refutation directly drove the frontier-based
strengthening of the dominance methodology. This is the correction working as intended: an independent check
caught a weak test before the gate, not after.

## C. Price-elasticity model (H2 / NEW-1)

New `RestaurantSim.Core/PriceModel.cs`. Full contract in `docs/design/PRICING-CONTRACT.md`.

- **Willingness-to-pay is anchored to each dish's OWN suggested price** (verified: `Wtp` has no menu
  parameter — it structurally cannot read a median), widened by segment tolerance (low price-sensitivity →
  more room) and dish quality. A uniformly-overpriced menu can no longer hide behind a normal internal median.
- **Resistance above WTP is a smooth hyperbolic decay**, steepness scaled by the segment's price sensitivity,
  floored at 3% (asymptote). No cliff: the steepest 1%-of-WTP step drops resistance ~18 points (a
  discontinuity would be ~90). No hard cap. No branch on recipe id or strategy name (independently verified).
- **`PriceResistScaleBp = 450`** is chosen from an elasticity target (a maximally price-sensitive diner retains
  ~1/3 of demand at ~8% over WTP), not from the dominance outcome — every value in [350, 600] already defeats
  the uniform-overprice menu, so dominance does not pin the constant.
- Retention (fraction of demand kept): at 1.25×/1.5×/2× WTP a value diner keeps 15%/8%/4%, an enthusiast
  37%/23%/13%. Premium dishes at or below WTP face **zero** resistance.

## D. Forecast correction (H3)

`RestaurantSim.Core/Forecast.cs`. Full contract in `docs/design/FORECAST-CONTRACT.md`.

1. **Per-station kitchen bottleneck** — kitchen cover capacity is the minimum over stations of
   `stationWork / workPerCover`, not an average, so two mains on one grill now shows the grill as the wall.
2. **Realization keyed off kitchen throughput only** (not `min(kitchen, seat)`), so seats past the kitchen
   wall cannot raise expected completed covers.
3. **Over-acceptance waste** — seats above the kitchen wall create sunk-ingredient covers, charged in
   proportion to the seat surplus and demand pressure (slack demand wastes nothing).

Effect: seats past the kitchen bind now add zero/negative predicted contribution; the 46→66 reversal is gone
(forecast −$373, tracking the actual down). Independently reproduced by verifier 2 (0/3 past-wall reversals).

## E. Strategy-space evidence (the frontier pivot)

**What the first "0 dominators" claim got wrong.** It compared searched candidates only to the nine **named**
strategies, at 40 seeds. But the named strategies are under-optimized: Focused Value earns ~$450 in the lunch
rush where a fair-priced, fully-staffed Burger+Ribeye+Fish plan earns ~$2350. Verifier 1 found a plan that
beats every named market winner — correctly refuting "0 dominators" **as stated** — but that plan is not near
the true frontier; it merely out-optimizes weak baselines.

**The corrected, honest test (`reports/balance/dominance-search.md`, `DominanceFrontierTests`).** Build a
strong per-market frontier (random search + a principled archetype sweep, 80 seeds/market), then ask whether
any single plan is within $150 of the frontier in ALL three markets.

| Market | Frontier (best found) | Winning regime |
|---|--:|---|
| lunch-rush | ~$2350 | Burger+Ribeye+Fish @ **fair** prices, 55 seats |
| social-dinner | ~$5005 | Ribeye+Fish @ 1.25×, 40 seats |
| enthusiast-evening | ~$4657 | Ribeye+Fish @ 1.5×, 40 seats |

The best **generalist** plan is **~$1170 below the frontier in its worst market** — far outside the $150
near-optimal band. The per-market optima are distinct, **structurally-opposed** regimes (fair-priced /
high-capacity for the value lunch vs premium / lean for the enthusiast evening): a plan cannot be
simultaneously fair-and-premium, value-main-and-not, 55-and-40 seats. **There is no cross-market dominator.**
This is the property the M0 question actually asks for, now shown by a strong test rather than a weak one.

Among the named strategies, distinct winners across the three markets stay at **2/3** (Focused Value wins
lunch and social; Premium Craft wins only the enthusiast evening — restoring pre-registered hypothesis H1).

**Disclosed residuals (M0.5, not hidden):** (a) the named strategy set is illustrative and should be enriched
with frontier-competitive archetypes; (b) lean strategies underperform heavily, so labor/throughput economics
may over-reward staffing up and deserve a calibration review.

## F. Forecast calibration evidence

Measured on **held-out seeds** (base separate from tuning), across all named strategies and adversarial /
capacity / price plan classes:
- **Contribution-band coverage: 66% in-harness / 73% held-out** overall (named 64%, adversarial 71%, capacity
  82%, price 87%) against a **stated 55%** — honestly conservative in every plan class. (Per-strategy coverage
  is uneven — legibly-failing strategies under-cover — so 55% is stated as an aggregate, and labeled as such.)
- **Seat-direction agreement (forecast vs actual): 11/12** held-out; an independent 84-pair sweep found 92.9%,
  with every disagreement at the low-seat *seat-bound* transition, not past the kitchen wall.

## G. Golden re-baseline (deliberate, documented)

To give the WTP model credible absolute anchors, all 12 suggested prices were recentered (~+40%) and segment
sensitivities retuned (Value 8000→10000, Social 5000→5500, Enthusiast 3500→3000). Because the simulated order
mix changes, the three golden checksums were **deliberately re-baselined** (Focused Value/lunch
`0x290EB112568926A4`, Premium Craft/enthusiast `0xC9AEF12F9CD876DA`, Balanced Competent/social
`0x8BC9E9401D27E91B`). This is the golden policy working as intended (DECISION-LOG D-022). The elasticity
constant itself changes no golden (no golden plan prices above its segment's WTP), verified by holding the
checksums fixed while sweeping the constant.

## H. Technical verification

- **Tests: 117 pass, 0 fail** (Core 54, Determinism 31, Scenario 32), identical across two runs. New:
  `PriceElasticityTests` (7), `ForecastDirectionTests` (4), `DominanceFrontierTests` (3), plus updated
  calibration and re-baselined goldens.
- **Determinism:** harness double-run byte-identical (example checksum `8BC9E9401D27E91B`); golden checksum
  test passes.
- **No float / wall-clock / System.Random in Core:** guard tests pass; `PriceModel` is integer-only. Verified.
- **Accounting:** `contribution = revenue − ingredients − labor − overhead (− over-accept waste)`; hand-checked
  to the cent by verifier 3.

## I. Scope audit

Clean. Nothing from the M0 non-goals list was built (no renderer/engine, pathfinding, inventory/suppliers,
recipe-editor, competitors, campaign, save-system, reputation/repeat-visits, multi-service state). `PriceModel`
is single-service by design (its docstring disclaims persistent state). No binary assets committed. This is a
correction pass on the existing M0 core; no M1 work.

## J. Pass conditions (§17) — self-assessment

| # | Condition (as understood) | Verdict |
|---|---|---|
| 1 | Uniform overpricing no longer dominates any market | PASS |
| 2 | No cross-market dominator (tested against a strong searched frontier) | PASS |
| 3 | Premium pricing remains viable contextually (wins the market it fits) | PASS |
| 4 | Elasticity is principled (WTP anchored to per-dish suggested price, quality/segment-adjusted) | PASS |
| 5 | Resistance is smooth — no cliff | PASS |
| 6 | Name-agnostic — no branch on recipe/strategy name | PASS (independently verified) |
| 7 | No hard global price cap | PASS |
| 8 | No fixture-targeted penalty | PASS |
| 9 | WTP does not rely only on the menu median | PASS (per-dish) |
| 10 | Seats past the kitchen bind add zero/negative forecast contribution | PASS |
| 11 | Forecast models capacity constraints (per-station bottleneck) | PASS |
| 12 | Forecast recalibrated on competent AND failure-mode plans, held-out | PASS |
| 13 | Forecast directionality validated across basic decisions (seats/cook/pricing) | PASS |
| 14 | Determinism preserved; golden changes documented, not silent | PASS |

## K. Gate recommendation and required reviewer action

**Builder recommendation: technical Conditional-Pass, pending the owner-run human playtests.** Both audit
findings are resolved: single-service price elasticity removes the overpricing dominance and makes pricing
genuinely context-dependent; the forecast no longer reverses the seat decision. The central strategy property
— no cross-market dominator, context changes the best plan — now holds under a rigorous frontier test rather
than a weak named-strategy comparison. Two calibration residuals (named-set enrichment; labor/throughput
economics) are disclosed for M0.5, not hidden.

**Required reviewer action** (branch `fix/m0-price-forecast-integrity`, do not merge): reproduce the frontier
result with your own search (confirm no single plan is near-optimal in all three markets), confirm the
elasticity is principled and cliff-free, re-run the forecast seat-direction and held-out calibration, and
confirm the golden re-baseline is the documented consequence of the price recentering. Then the owners run the
human playtests (`docs/playtests/`). The Builder does not declare M1 readiness and has not begun M1.
