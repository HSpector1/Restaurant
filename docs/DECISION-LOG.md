# Decision Log

Every important decision: date, decision, status (provisional | locked), rationale, alternatives,
consequences, owner, and conditions to revisit. Newest first.

---

### 2026-07-28 · D-019 · NEW-1 residual dominator (uniform overprice) disclosed, deferred to M0.5
- **Status:** open finding · **Owner:** owners
- **Decision:** The dominance search still finds one cross-market dominator: a uniformly-overpriced coherent
  menu. It stems from M0 having no repeat-visit/reputation teeth on price/quality (same root as [[D-012]]).
  Strengthening price elasticity would change the Focused Value golden, so it is NOT fixed in the bounded
  pass. Disclosed in `reports/balance/dominance-search.md`; recommended for M0.5 calibration.
- **Revisit:** M0.5 (price elasticity) or M1 (reputation/repeat visits).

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
