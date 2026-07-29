# M0 Demand-Model Rewrite Contract (design lock)

**Status:** Design-locked, implementation NOT complete. Branch `rewrite/m0-menu-responsive-demand` off PR #5 head
`7bd8060`. This replaces one failed load-bearing M0 assumption. It is not M0.5, M1, visual, reputation,
repeat-visit, or a scope expansion.

## 1. Product question
Can menu, pricing, staffing, and capacity decisions create multiple understandable and viable restaurant
strategies **by influencing both customer attraction and service outcomes**, with visible consequences that
make players want to revise their plan and run another service?

## 2. Failed prior assumption (preserved, not euphemized)
> Customer arrival composition can remain fixed independently of the restaurant's menu and prices while still
> producing meaningful market-specific strategies.

Independently adjudicated **Fail/Rewrite** (PR #5): a fixed mixed value-chassis + premium-anchor plan is
near-optimal in all three markets because `MakeParty` samples each party's segment from the fixed
`SegmentMixBp` and the per-segment `ConversionBp` signal (`segConv`) is computed then discarded. The premium
anchor skims the always-present high-budget minority at no attraction cost. See `M0-CORRECTION-3-REPORT.md`
and the PR #5 adjudication comment.

## 3. New assumption under test (must be able to fail)
A deterministic, single-service, headless model of **restaurant consideration** can create credible
positioning tradeoffs **without** repeat visits, reputation, marketing, or a living city.

## 4-8. Model sequence (conceptually distinct stages)
```
Potential market pool (SegmentMixBp = pool, NOT arrivals)
 → RestaurantOffer derived from menu/prices/expected operation
 → per-segment Consideration (offer vs segment budget/occasion/quality/pace)
 → Captured demand (pool × consideration) — sets arrival volume AND composition
 → seeded Arrival realization
 → in-restaurant purchase (order/substitute/decline — UNCHANGED: WTP + affordability)
 → service → outcome
```
`RestaurantOffer` is a small explicit vector (e.g. ExpectedMealCost, ValueAvailability, PremiumAvailability,
ExpectedQuality, ExpectedPace, MenuBreadth) derived from actual choices — never a player-picked label, never
inferred from max price alone (must resist filler-dish manipulation; weight by likely orders). Purchase stays
separate: a customer may choose the restaurant and still reject an overpriced dish.

## 9-10. Forecast & causal relationships
Forecast exposes the funnel: potential → captured → arrivals → completed covers → revenue → contribution, and
names attraction risks (weak value appeal, premium demand too small, high expected meal cost, poor occasion
fit, capacity shortfalls) in plain language (no raw utility formulas). Causal report distinguishes
**attraction** failures (never considered / wrong segment / price-position deterrence) from **conversion**
failures (rejected prices, no suitable dish) from **service** failures (seating/kitchen/FOH/execution). It
must not blame operations for customers who never intended to visit.

## 11-13. Numerics / RNG / scope
Integer & fixed-point only, `FixedMath.MulDivRound`; named seeded RNG streams (no wall-clock, no
`Math.random`); smooth consideration (no cliffs), permits low and high consideration, segment-varying,
name-agnostic (no market-name / strategy-fixture branch). Preserve all existing invariants (accounting,
determinism, immutable forecast, affordability, WTP, capacity, patience, execution, attribution, FIFO, labor,
guards). Replace only: fixed arrival composition, demand generation that ignores the offer, forecast demand
assumptions, exogenous-demand reports, search evaluation that conflates attraction with conversion.

## 14-15. Non-goals (hard)
Repeat visits, reputation, reviews, critics, marketing, loyalty, word-of-mouth, CLV, neighborhood/city,
competitors, travel, reservations, delivery, inventory/suppliers/spoilage, new recipes/markets/segments,
hiring, graphics/Godot/pathfinding/save/multi-restaurant/managers/campaign/audio/assets/multiplayer/mod.
No content-volume increase.

## 16-17. Strategy-integrity & positioning gates (pass criteria)
- **No fixed complete plan** within **10%** of the best discovered held-out result in all three markets
  (report 5/10/15/20% sensitivity). Value/throughput plan within 5% of best lunch; premium plan within 5% of
  best enthusiast; lunch vs enthusiast optima differ on ≥2 of {menu, price regime, staffing, capacity,
  captured mix, bottleneck}. **Mixed menus remain viable** (esp. social) — the deterrent must be occasion-fit
  opportunity cost, NOT a mixed-menu penalty, breadth tax, cuisine-purity score, name branch, or hard ban.
- Demand gates: menu/prices materially shift arrival composition; a premium anchor changes attraction not
  only order mix; a broad menu does not capture every segment at full strength; filler/never-ordered dishes
  have bounded influence.
- Forecast gates: ≥85% overall / ≥75% per-market & per-family directional agreement (price, positioning, menu,
  seat, kitchen, FOH); audited price & seat directions correct; positive ranking correlation each market.

## 18. Required owner decision
After the build: does the menu-responsive demand model establish the strategy-integrity property (Continue to
independent technical re-review), or does it hit a §7 fail condition (Rewrite/Abandon the demand approach)?

---

## Implementation status & the load-bearing risk (honest)
**IMPLEMENTED (Candidate 1, "relevant-option depth"). Verdict: Conditional-Pass / Continue.** See
`reports/m0/M0-DEMAND-REWRITE-REPORT.md` (§A–H) and `reports/m0/demand-rewrite/candidate-1.md` (iteration log).
`DemandModel.Capture` now sets arrival volume AND composition from per-segment depth + positioning focus +
occasion variety + a representative price-position gate; purchase stays separate. The per-market frontiers are
now **distinct regimes** (value wins lunch, premium wins enthusiast, mixed wins social); manipulation-resistant,
legible, deterministic; 139 tests green. **The strict universal-generalist gate (§16 below) is borderline-missed
on held-out seeds** (premium-anchored generalist worst-market regret ~6–13%, median ~9%; dominator on 2/3 fresh
bases). Decisive cause is ECONOMIC (market-agnostic consideration ⟹ a premium menu serves the same fraction of
every market's premium slice, and premium multi-course checks earn ~5× a value cover), so no composition
candidate can close it; it needs an economic rebalance or the excluded systems. One principled fixture change was
made (lunch pool 65→82% value, matching its "value-heavy" identity); pushing to ~95% to force the gate was
declined as gate-chasing. **Owner decision (§18) required.**

The failed v1 prototype (below) is preserved as evidence:
**v1 (reverted):** `RestaurantOffer` = average main price; consideration = price-level fit × identity fit;
captured mix + a mix-weighted `drawBp` volume scalar. Measured on held-out seeds it **FAILED both ways**: the
mixed dominator still won all three markets (0% regret), and focused value/premium plans got *weaker* (the
mix-weighted `drawBp` penalized focused menus, and price-level fit alone does not deter the minority skim). The
surviving Candidate 1 fixes this by (a) driving composition from undistorted per-segment ratios, not a
mix-weighted scalar, and (b) using a mean-price position gate + occasion-specific depth rather than price alone.

**Lesson / critical uncertainty (per §33):** consideration based on price-fit + best-dish-fit is *necessary
but insufficient* — a mixed menu genuinely fits everyone somewhat, so a naive model lets it attract everyone
(reproducing the exploit) OR, if volume is mix-weighted, it wrongly punishes focused menus. The load-bearing
design is the **coupled second piece**: an occasion/positioning-coherence term where a market's *occasion*
(derived from the pool's own parameters — budget distribution, patience, not the market name) rewards a
restaurant that is a *clear fit* for that occasion and gives a muddled cheap+premium offer only a partial draw
from each pole, so a **focused** restaurant captures more of its pool than the mixed one — while a mixed
restaurant still wins the market whose occasion *is* "moderate/varied" (social). Calibrating this to (a) drop
the mixed generalist below the 10% band, (b) keep mixed viable in social, (c) not punish mixed arbitrarily, is
the crux and the likely stop point if the model cannot be made to work.

**Estimate:** ~24-40 focused hours across the six workstreams (offer, consideration/arrival, forecast funnel,
causal attraction layer, search, docs). Critical path = consideration/arrival model + calibration (highest
uncertainty). This exceeds a single builder session; the branch, contract, and v1 evidence are the handoff.
