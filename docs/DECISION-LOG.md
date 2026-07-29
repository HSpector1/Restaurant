# Decision Log

Every important decision: date, decision, status (provisional | locked), rationale, alternatives,
consequences, owner, and conditions to revisit. Newest first.

---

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
