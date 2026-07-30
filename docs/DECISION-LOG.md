# Decision Log

Every important decision: date, decision, status (provisional | locked), rationale, alternatives,
consequences, owner, and conditions to revisit. Newest first.

---

### 2026-07-31 · D-031 · M0 human-gate readiness: attraction legibility + course-scaled seat duration
- **Status:** provisional · **Owner:** Builder → owners · Branch `fix/m0-human-gate-readiness` off PR #7 head
  `e5baa54`; focused PR targets the PR #7 branch. Addresses the PR #7 adjudication's H2 (legibility) + M1 (economics).
- **H-LEG-1 (attraction legibility):** per-segment `SegmentAttraction` (pool/consideration/composition/parties) is
  now on `ForecastSnapshot` and `ServiceResult` and rendered pre-service ("Who this plan attracts" table + a
  plain-language note, largest-remainder reconciled) and post-service (ATTRACTION funnel). New causal categories
  **weak-attraction / wrong-mix / purchase-conversion** (renamed from weak-demand/menu-fit) with disjoint-PState
  attribution; wrong-mix is a composition opportunity cost (never double-counted) with a business-consequence line.
- **MED-ECON-1 (course-scaled seat duration):** flat `EatMin=12` replaced by shared `Tuning.SeatEatMin(coursesX10)`
  = clamp(6 + 6·courses, 12, 30) → 1/2/3-course = 12/18/24; sim scales by `DistinctCourseCount`, forecast scales
  `seatCoverCap` by the captured-mix expected courses. Empirically a premium 3-course meal now turns ~1.85× fewer
  tables/seat-hour than a value 1-course meal; per-seat-minute leverage falls ~4× → ~2.5-3×. Only eat time changes
  (ticket/kitchen path untouched).
- **Consequence / gate:** `Verdict: Pass-with-notes / Action: Continue` (request focused independent re-review).
  146 tests green (added 7 ReadinessTests). No over-correction: premium still wins enthusiast, value wins lunch,
  KNOWN_RESIDUAL holds. Favorable side effect: best-generalist regret rose 6%→17% on base 271828182 (reducing
  premium seat-leverage shrank the generalist's edge — as the adjudication predicted; not gate-chasing). Goldens
  re-baselined (D-032). Report: `reports/m0/M0-HUMAN-GATE-READINESS-REPORT.md`. Do not merge / no human tests / no M1.

### 2026-07-31 · D-032 · Goldens re-baselined for course-scaled seat duration
- **Status:** locked · **Owner:** Builder · Course-scaled dining duration changes seat occupancy → turns/covers/
  revenue → checksum. New: Focused Value/lunch `0x53FE6CB73895DFD0`, Premium Craft/enthusiast `0x2DA79E2ACC88CA2F`,
  Balanced Competent/social `0x05E65C6E8AD6AF07`. Prior (D-030): `0xFB04479B19656E6B` / `0x198E44A139793975` /
  `0x6CBD8F76B46A51E1`. Attraction legibility (H-LEG-1) does NOT affect the checksum (attraction fields and cause
  strings are not hashed); the weak-demand→weak-attraction / menu-fit→purchase-conversion renames are cause
  strings only.

### 2026-07-30 · D-029 · Menu-responsive demand rewrite: distinct regimes achieved; universal-generalist gate borderline (economic root cause)
- **Status:** provisional · **Owner:** Builder → owners · **Follows** the PR #5 adjudication (D-028's Fail/Rewrite,
  refined: the fix is a headless demand-model rewrite, not M1). Branch `rewrite/m0-menu-responsive-demand`.
- **Decision/finding:** Replaced menu-independent arrival composition with a **menu-responsive consideration
  model** (`DemandModel.Capture`): per-segment depth + positioning focus + occasion variety + a representative
  price-position gate set BOTH arrival volume and composition; purchase (`PickBest`) stays separate. This makes
  the per-market frontiers **distinct regimes** — value/throughput wins the value lunch, premium wins the
  enthusiast evening, mixed wins social — which the old fixed-composition model could not. Manipulation-resistant
  (filler/never-ordered/anchor bounded), legible, deterministic; forecast reuses the same `Capture`.
- **Residual (honest):** the strict "no plan within 10% of the frontier in every market" gate is **borderline-
  missed on held-out seeds** — a premium-anchored generalist's worst-market regret is ~6–13% (median ~9%, sweep
  over 4 bases), dominator on 2/3 fresh bases. **Decisive cause (economic, not demand):** consideration is
  market-name-agnostic, so a premium menu serves the same fraction of the premium slice in every market, and
  premium multi-course checks (~5× a value cover) make that profitable everywhere. Regret is fixed by (pool mix)
  × (per-cover economics), both outside the demand model → no composition candidate (C1–C4) can close it. This is
  the concrete answer to §22's "does the product need an economic rebalance / broader redesign": **yes, the
  residual needs an economic rebalance or the excluded systems (reputation/repeat-visits), NOT abandoning the
  demand model** (which is correct and kept).
- **One fixture change:** lunch pool 65→82% value + 120→150 arrivals, to match its stated "value-heavy,
  high-volume" identity (achieves 3 of 4 gates). Pushing further (~95% value) to force the 4th gate is
  gate-chasing and was declined. Flagged for owner scrutiny.
- **Consequence / gate:** `Verdict: Conditional-Pass / Action: Continue` (open PR for independent review + owner
  decision). Supersedes D-028's "needs M1" framing: the demand rewrite (headless, in scope) delivered most of the
  property; the remaining residual is economic. Goldens re-baselined (see D-030). Do not merge / no human tests /
  no M1. Full report: `reports/m0/M0-DEMAND-REWRITE-REPORT.md`; iteration evidence:
  `reports/m0/demand-rewrite/candidate-1.md`.

### 2026-07-30 · D-030 · Goldens re-baselined for the demand rewrite; Focused Value strategy rebuilt
- **Status:** locked · **Owner:** Builder
- **Decision:** The menu-responsive demand changes (arrival volume/composition, MakeParty sampling the captured
  mix, the value-heavy lunch pool) and the rebuilt **Focused Value** strategy (a full-throughput value operation
  so a value plan wins the value-heavy lunch) intentionally change the simulated order stream, so the three
  golden checksums were re-baselined: Focused Value/lunch `0xFB04479B19656E6B`, Premium Craft/enthusiast
  `0x198E44A139793975`, Balanced Competent/social `0x6CBD8F76B46A51E1`. Prior (D-027): `0xC814AFAA4D8752DE` /
  `0x4D834261A7A6813E` / `0x2D2C5DCA4431A5EF`. Also recalibrated the causal report's weak-demand attraction floor
  (70%→35% of pool) for the new demand regime (does not affect the checksum; cause strings are not hashed).

### 2026-07-29 · D-028 · CORRECTION to D-025: High B is NOT resolved — a mixed dominator remains (Fail/Rewrite)
- **Status:** locked · **Owner:** Builder · **Supersedes the "no dominator" result in [[D-025]].**
- **Decision/finding:** After the affordability fix, a **strengthened** harness search (multi-start hill-climb,
  per-dish prices, review-champion seeded) found a fixed **mixed "value-chassis + premium-anchor"** plan (Ribeye
  ~$82, Burger $21, Scallops ~$44, Fondant ~$33, ~48 seats) that is within ~1–2% of the best per-regime plan in
  **all three markets** on held-out seeds (lunch ~$2178 where a pure-value plan gets ~$735; social ~$4879;
  enthusiast ~$4793). It is a cross-market dominator. The earlier D-025 "~33% worst-market regret / no dominator"
  was measured against a **weaker** search that missed this plan — the same class of error the PR#3 review caught.
- **Why it cannot be closed in M0:** the premium skim of the always-present high-budget minority is **additive
  profit in every market**; affordability kills premium-ONLY menus but not a mixed menu whose cheap chassis feeds
  the value majority. Market composition (tested to 80% value) does not close it; lowering premium margins/prices
  destroys premium play; a value-market penalty is a forbidden hack. This is the single-service / fixed
  menu-independent arrival mix / no-repeat-visit boundary — an **M1** redesign, not an M0 tune.
- **Consequence:** the affordability + forecast corrections are **kept** (High A is genuinely fixed; premium-only
  exploits gone; value diners now budget-bound), but the strategy-integrity gate (§11.1) **cannot be met in M0**.
  Gate recommendation **Verdict: Fail / Action: Rewrite** (see `M0-CORRECTION-3-REPORT.md` §I). Locked honestly as
  `EconomicCoherenceTests.KNOWN_RESIDUAL_a_mixed_generalist_still_dominates_every_market`.

### 2026-07-29 · D-027 · Goldens re-baselined for the intentional per-cover affordability change; labor unchanged
- **Status:** locked · **Owner:** Builder
- **Decision:** Because per-cover affordability (D-025) intentionally changes the simulated order mix, the three
  golden checksums were **deliberately re-baselined**: Focused Value/lunch `0xC814AFAA4D8752DE`, Premium
  Craft/enthusiast `0x4D834261A7A6813E`, Balanced Competent/social `0x2D2C5DCA4431A5EF`. Prior values (from the
  second correction): Focused Value/lunch `0x290EB112568926A4`, Premium Craft/enthusiast `0xC9AEF12F9CD876DA`,
  Balanced Competent/social `0x8BC9E9401D27E91B`.
- **Rationale:** This is the golden policy working as intended — a checksum changes when behavior *intentionally*
  changes (affordability now binds), documented here rather than preserved by contorting the model.
- **Labor residual — investigated, NO change.** The review asked whether labor/throughput economics should also
  be retuned. A dedicated read-only investigation found max staffing is **never** optimal (marginal cook value
  peaks at 5–6 cooks; the last cook is negative marginal), the rational staffing level is **market-dependent**,
  and labor runs 19–22% of revenue. The cross-market premium-dominance finding was **pure revenue-side**, so no
  labor change was made. The named-set enrichment and a fuller labor/throughput calibration review remain
  disclosed as a deferred M0 calibration note, not hidden.
- **Revisit:** deferred M0 calibration note (named-set enrichment; labor/throughput review).

### 2026-07-29 · D-026 · Third correction: forecast reuses the sim's order primitives for price-direction consistency (High A)
- **Status:** locked · **Owner:** Builder
- **Decision:** The forecast's ordering side is rebuilt as a **segment-mix-weighted order model** that mirrors
  the sim's `PickBest`, reusing the **same** primitives — `Wtp`, `ResistBp`, `CoherenceWeightBp`, `AffordBp`.
  The realized check is a utility-weighted average (raising all prices shifts orders to cheaper dishes, so the
  check rises sub-proportionally) and an affordability/utility-driven **order yield** drops only when a
  segment's best main is genuinely unaffordable. `MinOrderUtility` was promoted to `Tuning` (shared by sim and
  forecast); new `ForecastOrderYieldFloorBp = 1000`; `ForecastRealizationFloorBp` raised **4200→5600** to
  de-bias the completed-cover under-count the reviewer flagged.
- **Result:** the value-lunch pricing-direction **reversal is fixed** — raising prices 1.0x→1.5x now lowers
  both the forecast and the actual. Pricing-direction agreement (forecast vs sim) is **≥85%** across markets and
  the audited case agrees; the 46→66 seat move stays correctly predicted **down**; band coverage ~69% held-out
  vs a stated 55%. The order model is **checksum-free** (forecaster only; the sim and checksum are untouched).
- **Consequence:** the forecast can no longer recommend the wrong pricing direction in a budget-constrained
  market. Locked in `EconomicCoherenceTests` / `ForecastDirectionTests`. See `FORECAST-CONTRACT.md`.

### 2026-07-29 · D-025 · Third correction: per-cover affordability resolves the cross-market premium generalist (High B)
- **Status:** locked · **Owner:** Builder
- **Decision:** Add `PriceModel.AffordBp(price, remainingBudget, sensitivityBp)` — a smooth hyperbolic
  affordability multiplier that mirrors `ResistBp`: full (10000bp) at or below the cover's remaining per-cover
  budget, decaying above it, strictness scaled by the segment's price sensitivity, floor `AffordFloorBp = 100`
  (constants `AffordScaleBp = 3000`, `AffordFloorBp = 100`). `Simulator.OrderDishes` now tracks each cover's
  remaining budget across courses and `PickBest` folds affordability into the order weight, keyed to the party's
  own jittered `BudgetPerCover`. WTP resistance shifts **which** dish a cover picks; affordability decides
  **whether** they can order at all — distinct axes.
- **Root cause it fixes:** `Party.BudgetPerCover` was computed with jitter but **never read** — the sim had no
  per-cover affordability ceiling, so a premium menu skimmed the high-budget social/enthusiast minority in every
  market (~95% of a premium plan's value-lunch win). One dead primitive underlay **both** review Highs.
- **Result:** the value lunch now rewards a fair-priced/high-capacity regime and the enthusiast evening rewards
  premium/lean — structurally-opposed regimes. Under bounded search and held-out seeds the best fixed generalist
  is **~33% below the best discovered result in its worst market** (not within 10% anywhere), so **no single
  fixed complete plan is near-optimal in all three markets**. The review's fixed premium "champion" now **loses**
  the value lunch to a value plan ($2068 vs $1805) while premium stays viable in the enthusiast market (~$5000).
- **Constraints honored:** name-agnostic (reads only `(price, remainingBudget, sensitivity)`), integer,
  deterministic, **no hard cap** (the floor is a soft asymptote), **no cliff**, no fixture-targeted penalty, no
  labor change, no name/recipe branch, single-service only. Locked in `EconomicCoherenceTests` /
  `DominanceFrontierTests`. See `PRICING-CONTRACT.md`, `M0-BALANCE-HYPOTHESES.md`, D-026, D-027.
- **Revisit:** M1 adds reputation/repeat-visits, which give price/budget *durable* teeth beyond one service.

### 2026-07-29 · D-024 · Dominance is tested against a searched FRONTIER, not the named strategies
- **Status:** locked · **Owner:** Builder
- **Decision:** The dominance search now builds a strong per-market **frontier** (random search + a principled
  archetype sweep, 80 seeds/market) and asks whether any single plan is within $150 of the frontier in ALL
  three markets. It no longer merely checks whether a candidate beats the nine **named** strategies.
- **Why:** an independent adversarial verifier showed the old test was low-power and used a weak bar — the
  named strategies are under-optimized (e.g. Focused Value makes ~$450 in the lunch rush where a fair-priced,
  fully-staffed Burger+Ribeye+Fish plan makes ~$2350). A plan can beat every named winner without being a
  cross-market optimum, so "beats all named winners" is the wrong dominance signal.
- **Result:** No cross-market dominator. The best generalist plan is **~$1170 below the frontier in its worst
  market**; the per-market optima are distinct regimes (lunch: fair/high-capacity; enthusiast: premium/lean).
  Locked in `DominanceFrontierTests`; reported in `reports/balance/dominance-search.md`.
- **Follow-ups (M0.5, disclosed not hidden):** (a) the named strategy set should be enriched with
  frontier-competitive archetypes so the distribution reflects skilled play; (b) lean strategies underperform
  heavily — labor/throughput economics may over-reward staffing up and deserve a calibration review.

### 2026-07-29 · D-023 · Premium is now genuinely contextual: it wins only the enthusiast market
- **Status:** locked · **Owner:** Builder
- **Decision:** After single-service price elasticity, Premium Craft wins **only** the enthusiast evening and
  loses both the value lunch rush (−$151 median) and the social dinner to Focused Value. This restores the
  pre-registered hypothesis H1 (a value lunch rush rewards a lean value operation and punishes premium
  pricing). Distinct winners across the three markets stay at **2/3**; no single strategy dominates.
- **Consequence:** The lunch rush is a **thin market** where only one strategy (Focused Value) clears the
  +$150 "profitable" bar. That is realistic for a price-led, high-volume market, and is a within-market
  observation, not a violation of the cross-market non-dominance bar. Locked as `Premium_is_not_always_best`
  and the lunch-winner assertion in `ScenarioTests`. See [[D-020]], `M0-BALANCE-HYPOTHESES.md`.

### 2026-07-29 · D-022 · Suggested prices recentered and segment sensitivities retuned; goldens re-baselined
- **Status:** locked · **Owner:** Builder
- **Decision:** All 12 recipe suggested prices were recentered (~+40%) to give the WTP model credible absolute
  anchors, and segment price sensitivities were retuned (Value 8000→10000, Social 5000→5500, Enthusiast
  3500→3000) so the three segments span a clear elasticity range. Because the simulated order mix changes,
  the three **golden checksums were deliberately re-baselined** (Focused Value/lunch `0x290EB112568926A4`,
  Premium Craft/enthusiast `0xC9AEF12F9CD876DA`, Balanced Competent/social `0x8BC9E9401D27E91B`).
- **Rationale:** This is the golden policy working as intended — a checksum changes when behavior
  intentionally changes, documented here rather than preserved by contorting the model. The elasticity
  constant `PriceResistScaleBp` itself does **not** change any golden (no golden plan prices above its
  segment's WTP), so the re-baseline is attributable solely to the price/sensitivity recentering.
- **Revisit:** M0.5 economic calibration.

### 2026-07-29 · D-021 · Second correction: forecast per-station bottleneck + over-acceptance waste (H3)
- **Status:** locked · **Owner:** Builder
- **Decision:** The forecast's kitchen capacity is now the **per-station** bottleneck (min over stations),
  realization is keyed off **kitchen** throughput only, and covers seated past the kitchen wall incur an
  **over-acceptance waste** cost. Together these make seats past the kitchen bind add zero/negative predicted
  contribution, so the forecast no longer **reverses** the seat decision (was: 46→66 seats forecast +$483 /
  actual −$377). Held-out seat-direction agreement **11/12**; band coverage 66% in-harness / 73% held-out vs
  a stated 55%. Forecaster stays pre-service only; the sim and checksum are untouched. See
  `FORECAST-CONTRACT.md`, `reports/balance/forecast-calibration.md`.

### 2026-07-29 · D-020 · Second correction: single-service price elasticity resolves NEW-1 (H2)
- **Status:** locked · **Owner:** Builder · **Supersedes:** [[D-019]] deferral
- **Decision:** Willingness-to-pay is anchored to each dish's **own** calibrated suggested price (not the menu
  median), widened by segment tolerance and dish quality; above WTP, order probability decays **smoothly**
  (hyperbolic), scaled by segment price sensitivity. No hard cap, no name branch, no single-threshold cliff,
  no fixture-targeted penalty. `PriceResistScaleBp = 450` is chosen from an elasticity target (a maximally
  price-sensitive diner retains ~1/3 of demand at ~8% over WTP), not from the dominance result — every value
  in [350,600] already defeats the dominator.
- **Result:** The uniformly-overpriced coherent menu is defeated, and pricing becomes context-dependent:
  a **frontier search** (see [[D-024]]) finds the value lunch's best plan is FAIR-priced/high-capacity while
  the enthusiast's best plan is premium/lean — distinct, structurally-opposed regimes, so **no single plan
  is near-optimal in all three markets**. Premium pricing stays viable **contextually** (wins the enthusiast
  market). Goldens byte-identical to before this constant. See `PRICING-CONTRACT.md`, `PriceModel.cs`.
- **Revisit:** M1 adds reputation/repeat-visits, which give price/quality *durable* teeth beyond one service.

### 2026-07-28 · D-019 · NEW-1 residual dominator (uniform overprice) disclosed, deferred to M0.5
- **Status:** RESOLVED by [[D-020]] (fixed in-M0, not deferred) · **Owner:** owners
- **Decision:** The dominance search found one cross-market dominator: a uniformly-overpriced coherent
  menu. It stems from M0 having no repeat-visit/reputation teeth on price/quality (same root as [[D-012]]).
  The first bounded pass judged that strengthening price elasticity would change the Focused Value golden, so
  it deferred the fix. The **second** correction (D-020) implemented credible single-service elasticity and
  resolved it inside M0. Disclosed in `reports/balance/dominance-search.md`.
- **Revisit:** M1 (reputation/repeat visits) for *durable* price/quality teeth beyond one service.

### 2026-07-28 · D-018 · Audit correction: docs corrected to "same-environment determinism verified"
- **Status:** locked · **Decision:** DETERMINISM-CONTRACT and ADR-002 no longer assert cross-OS byte-identity
  as fact; cross-OS/arch is designed-for but unverified (matches CURRENT-STATE). (audit M7)

### 2026-07-28 · D-017 · Audit correction: forecast recalibrated + honestly labeled (H3)
- **Status:** locked · **Decision:** Forecast reports demand-opportunity ceiling, expected COMPLETED covers
  (de-biased via a peaking realization factor + comp haircut), and a downward-skewed low-confidence
  contribution range whose stated confidence (55%) is met by measured coverage (~61%). Forecaster is
  pre-service only; the sim/checksum are unchanged.

### 2026-07-28 · D-016 · Audit correction: menu-coherence lever defuses the H2 dominant hybrid
- **Status:** locked · **Decision:** A dish priced far above the menu's own median tier is ordered less
  (skepticism), scaled by segment, exactly zero below 2.0x median so the three golden fixtures are
  byte-identical (master plan §10.6 coherence). No name branching, no global nerf.

### 2026-07-28 · D-015 · Audit correction: causal autopsy attributes by measured lost contribution (H1)
- **Status:** locked · **Decision:** Two-tier report — primary loss ranked by lost contribution per channel
  (seating/kitchen/menu-fit/weak-demand, count-based fallback when loss-making); busiest station is a
  secondary operational warning. Removes the arbitrary 88%-util flip. Checksum-excluded, so goldens hold.

### 2026-07-28 · D-014 · Audit correction: exact integer-cents CLI price parsing (M4)
- **Status:** locked · **Decision:** `Money.TryParse` (no `double`, InvariantCulture, rejects fractional
  cents/NaN/scientific/negatives). Removes the last float from an authoritative-value path.

### 2026-07-28 · D-013 · Audit correction: stronger test guards (M5/M6)
- **Status:** locked · **Decision:** Direct FIFO behavioral test (dequeue-order inversions) + labor-value
  test; no-float reflection guard widened to static fields + properties.

### 2026-07-28 · D-012 · Balance signal: throughput dominates a single service (honest M0 finding)
- **Status:** locked (as a finding, not a change)
- **Decision:** Record that, in M0's single-service scope, covers-served is the dominant profit lever and
  quality/satisfaction have limited economic teeth (only via comped failures). Do NOT fix this by building
  repeat-visit/reputation systems (M1/M2 scope).
- **Rationale:** Faithful to M0 non-goals; the gap is itself a useful design signal for M1.
- **Owner:** Builder → owners. **Revisit:** at M1 design (repeat visits/reviews give quality teeth).

### 2026-07-28 · D-011 · Failed dishes are comped (no revenue, ingredient still paid)
- **Status:** locked · **Owner:** Builder
- **Decision:** A botched dish earns no revenue but consumes ingredients, giving execution economic weight
  in a single service. **Alternatives:** remake loops (unbounded), pay-in-full (no teeth). **Revisit:** if
  M1 repeat-visit feedback makes this redundant.

### 2026-07-28 · D-010 · Kitchen concurrency = 4 dishes per cook (`Tuning.SlotsPerCook`)
- **Status:** provisional · **Decision:** one cook oversees several covers at once (active-vs-passive cook
  time abstraction) so throughput matches demand. **Revisit:** replace with an explicit active/passive
  time model at M1 if needed.

### 2026-07-28 · D-009 · M0 fixtures: 3 segments, 12 recipes, 8 employees, 3 market scenarios
- **Status:** locked for M0 · **Rationale:** smallest set that produces context-dependent, non-dominant
  strategies (proven in `reports/balance/distribution.md`). **Revisit:** M0.5 calibration.

### 2026-07-28 · D-008 · Numeric determinism: integer cents, basis points, milli, fixed-point; no float
- **Status:** locked · **Owner:** Builder · **Rationale:** floating point is the top threat to
  cross-machine reproducibility (accepted review finding). Enforced by a reflection test. See ADR-002.

### 2026-07-28 · D-007 · Seeded, named, per-entity RNG streams (SplitMix64); never System.Random
- **Status:** locked · See ADR-003. **Consequence:** adding a roll to one entity cannot perturb another.

### 2026-07-28 · D-006 · Authoritative engine-agnostic C# core; presentation is a read model
- **Status:** locked · See ADR-001/ADR-004. **Consequence:** the renderer owns no truth; the sim runs
  headless. **Revisit:** never for M0; the boundary is the whole point.

### 2026-07-28 · D-005 · First-commercial cut = through M3
- **Status:** provisional (planning boundary) · **Owner:** owners · See FIRST-COMMERCIAL-CUT. **Revisit:**
  if M0–M3 evidence changes the viable scope.

### 2026-07-28 · D-004 · Fantasy continuity: flagship stays hand-authored; chains are delegated
- **Status:** provisional (assumption with a deferred proof gate) · See FANTASY-CONTINUITY.

### 2026-07-28 · D-003 · Launch model (premium vs Early Access) left OPEN pending platform answers
- **Status:** open · **Owner:** owners · **Rationale:** premium was locked before the platform question in
  v1; de-locked here. See EARLY-ACCESS-DECISION. **Revisit:** before the store page goes up.

### 2026-07-28 · D-002 · Owner-supplied asset packages quarantined; none in M0; none committed
- **Status:** locked · See ASSET-QUARANTINE / ASSET-PROVENANCE. Downtown MegaKit is CC0 (cleared for later);
  the rest are unclear/legacy → do not use.

### 2026-07-28 · D-001 · Ship on a branch as a PR the owners review/merge; never direct to main
- **Status:** locked · **Owner:** owners · **Rationale:** independent review before M1; the PR is the review
  surface. The Builder does not declare M1 ready.

### 2026-07-28 · D-000 · Design spine preserved: "the menu is the strategy"; core fantasy unchanged
- **Status:** locked · The v1 charter is archived immutably; the active plan is a change record over it.
