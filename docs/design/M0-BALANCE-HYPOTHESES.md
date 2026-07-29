# M0 Balance Hypotheses (pre-registered) and Observed Results

**Status:** Hypotheses locked before the distribution runs; results below are from the committed
`reports/balance/distribution.md` (200 seeds/cell). This is the design-truth check for the M0 question.

## The bar M0 must clear
- More than one strategy is rational.
- **Context** changes which strategy is best (no single dominant strategy).
- Deliberately poor strategies fail understandably.
- Premium is not always best; max capacity is not always best; the biggest menu is not always best;
  the highest prices are not automatically best; the cheapest labor is not automatically best.

## Pre-registered hypotheses
| # | Hypothesis |
|---|---|
| H1 | The **value lunch rush** rewards a lean, fast, cheap operation (Focused Value), and punishes premium pricing (the value crowd balks). |
| H2 | The **enthusiast evening** rewards skilled premium execution (Premium Craft) and its high checks; a bare value menu leaves money on the table. |
| H3 | The **social dinner** is contested — a fast value operation, a broad menu, and a balanced mid operation are all in play; no runaway winner. |
| H4 | **Overcapacity** (accept more than the kitchen can serve) fails in high-volume markets via walkouts. |
| H5 | **Understaffed** and **Station Bottleneck** fail via kitchen queues and walkouts, legibly attributed by the autopsy. |
| H6 | **Broad Menu** pays a real complexity tax (slower tickets, more comped failures) and is never the best plan. |
| H7 | **Overpriced Weak Execution** craters on value and satisfaction (high price, low skill → comped failures). |
| H8 | No single strategy is the best across all three markets. |

## Observed results (200 seeds/cell)
Winners by market: **lunch → Focused Value**, **social → Focused Value (median) / Premium Craft (most seeds won)**, **enthusiast → Premium Craft**. Distinct winning strategies across markets: **2 of 3** → *no single dominant strategy* (harness ✅).

Median service contribution (winner **bold**):

| Strategy | lunch | social | enthusiast |
|---|--:|--:|--:|
| Focused Value | **+$304** | **+$520** | +$247 |
| Premium Craft | −$52 | +$362 | **+$1032** |
| Broad Menu | −$394 | −$66 | +$557 |
| Balanced Competent | −$408 | +$42 | +$485 |
| Overcapacity / Understaffed / Overpriced / Station Bottleneck / Intentionally Bad | all negative | all negative | all negative |

Hypothesis verdicts: **H1 ✅** (Focused Value wins lunch; Premium loses it, 21 covers). **H2 ✅** (Premium Craft +$1032 enthusiast vs Focused +$247). **H3 ✅** (social is contested: Focused, Premium, and Balanced all profitable/near-even; Premium wins the most individual seeds while Focused has the best median). **H4–H7 ✅** (all deliberately-bad strategies post negative medians in every market, and the autopsy names the cause — e.g. "Kitchen bottleneck at the Grill station: 91% utilized, peak queue 46"). **H6 ✅** (Broad Menu never wins; it loses the lunch rush outright). **H8 ✅**.

These properties are also enforced as tests in `tests/RestaurantSim.Scenario.Tests` (`BalancePropertyTests`).

## Honest finding for the owners (a real M0 design signal)
Within a **single service with no repeat visits** (M0's scope), the dominant profit lever is **throughput**
(covers served), and **quality/satisfaction have limited economic teeth** — they only bite through comped
failures. That is why a fast value menu is broadly strong and quality-led menus win only where checks are
high (enthusiast) or volume is capped. This is expected and correct for M0: satisfaction, reputation, and
**repeat visits** are what should give quality durable economic weight, and those are **M1/M2 systems**, not
M0. The M0 lab proves the decision loop is legible and non-degenerate; it deliberately does not yet reward
identity/quality over time. Flag this for the M1 design: repeat-visit and reputation feedback is the
mechanism that makes "the menu is the strategy" pay off beyond a single night.

## Stop / rewrite triggers (from the contract) — none tripped
No strategy dominates all markets; poor strategies fail; the economy produces both real losses and real
profits; menu complexity creates real pressure; premium/price/capacity/menu-size are each not always best.

---

## Post-correction update (audit bounded correction pass, 2026-07-28)

The independent audit refuted the bare claim "no dominant strategy." Two corrections + one disclosure:

- **H2 fixed (menu incoherence exploit).** A discovered `Value Chassis + Premium Anchor` hybrid used to
  dominate all three markets. A **menu-positioning coherence** lever (master plan §10.6) now makes a dish
  priced far above the menu's own median tier less likely to be ordered, scaled by segment — **exactly zero
  below a 2.0x-median threshold** so the three golden fixtures are byte-identical. After the fix the hybrid
  **loses lunch and social** and is viable only in the enthusiast market (regression-locked in
  `DominanceRegressionTests`). The distribution of the 9 named strategies is unchanged (still 2/3 distinct
  winners).
- **Dominance is now SEARCHED, not asserted.** The harness runs a bounded random search over the decision
  space (`reports/balance/dominance-search.md`), so the claim is tested against the space, not 9 points.
- **NEW-1 disclosed (not hidden).** The search still finds **one** residual dominator: a *uniformly
  overpriced coherent* menu (e.g. Chicken@$52, Scallops@$41). Its prices are near its own median, so the
  coherence lever correctly does not touch it. It dominates because M0 has **no repeat-visit / reputation
  feedback**, so price and quality expectations have no economic teeth within a single service (the same
  boundary as DECISION-LOG D-012). Strengthening price elasticity would change the Focused Value golden
  (its burger is already slightly over the value budget), so it is **deferred to M0.5**, not hacked here.

**Honest scoped claim:** *No single NAMED strategy wins every market (2/3 distinct winners), the menu-
incoherence exploit is fixed, and one price-elasticity exploit remains — a manifestation of the disclosed
no-repeat-visit M0 boundary, deferred to M0.5.* This is a fair basis for the M0 gate; it is not the
unqualified "dominance ruled out."

---

## Second-correction update (strategy-integrity + forecast, 2026-07-29)

The residual **NEW-1** exploit above is now **resolved inside M0**, not deferred, and the forecast that used
to reverse the seat decision is corrected. See `PRICING-CONTRACT.md`, `FORECAST-CONTRACT.md`, DECISION-LOG
D-020..D-023.

- **NEW-1 fixed with credible single-service price elasticity.** Willingness-to-pay is anchored to each
  dish's **own** suggested price (not the menu median, which the uniform-overprice menu hid behind), so
  overpricing every dish now costs real demand in the current service. The uniformly-overpriced coherent menu
  is regression-locked as beaten in `PriceElasticityTests`.
- **No cross-market dominator — tested against a searched FRONTIER, not the named strategies.** An independent
  verifier correctly showed that "beats every named market winner" is a weak signal: the named strategies are
  under-optimized (Focused Value makes ~$450 in the lunch rush where a fair-priced, fully-staffed
  Burger+Ribeye+Fish plan makes ~$2350). The strengthened search builds a strong per-market frontier and asks
  whether any single plan is near-optimal in ALL three markets. It is not: the best generalist is **~$1170
  below the frontier in its worst market**, and the per-market optima are distinct, structurally-opposed
  regimes (lunch → fair-priced/high-capacity; enthusiast → premium/lean). Locked in `DominanceFrontierTests`,
  reported in `reports/balance/dominance-search.md`. See DECISION-LOG D-024.
- **Premium stays viable but becomes CONTEXTUAL.** Premium Craft now wins **only** the enthusiast evening and
  **loses the value lunch rush and the social dinner** to Focused Value. This *restores* pre-registered **H1**
  (the value lunch punishes premium), which the first correction's coarser model had let slip.

Winners by market (200 seeds/cell, `reports/balance/distribution.md`), winner **bold**:

| Strategy | lunch | social | enthusiast |
|---|--:|--:|--:|
| Focused Value | **+$453** | **+$1091** | +$671 |
| Premium Craft | −$151 | +$618 | **+$2149** |
| Balanced Competent | −$108 | +$692 | +$1255 |
| Broad Menu | −$142 | +$384 | +$1392 |
| Overcapacity / Understaffed / Overpriced / Station Bottleneck / Intentionally Bad | all negative | mostly negative | mostly negative |

- **Distinct winners: 2/3** (Focused Value, Premium Craft) — no single dominant strategy, unchanged.
- **Context clearly changes the winner:** value pricing wins the two price-led markets; premium craft wins
  the one quality-led market. "Premium is not always best" and "the highest prices are not automatically
  best" now hold *strictly* — premium wins exactly the one market it fits.
- **The lunch rush is a thin market:** only Focused Value clears the +$150 profitable bar there. That is
  realistic for a high-volume, price-sensitive crowd and is a within-market observation, not a breach of the
  cross-market non-dominance bar.

**Forecast integrity.** The forecast now models the per-station kitchen wall and the waste from seating past
it, so raising seats past the kitchen bind no longer *raises* the prediction. Held-out **seat-direction
agreement is 11/12**; contribution-band coverage is 66% in-harness / 73% held-out against a stated 55%.

**Updated honest claim:** *No single plan is near-optimal across all three markets — the best generalist is
~$1170 below the per-market frontier in its worst market, and the per-market optima are distinct,
structurally-opposed regimes. Premium pricing is viable but contextual (wins only where it fits); value/fair
pricing wins the price-led markets; poor strategies fail legibly; and the forecast is directionally correct
on the capacity decision it used to reverse.* Disclosed caveats (deferred M0 calibration note): the named
strategy set is illustrative and under-optimized versus the frontier, and lean strategies underperform enough
that labor/throughput economics deserve a calibration review (DECISION-LOG D-024).

---

## Third-correction update (economic coherence, 2026-07-29)

The independent re-review of PR #3 refuted the second correction's "no cross-market dominator" as **not yet
earned**: a fixed premium generalist plan was broadly near-optimal in all three markets and **won the value
lunch**, and the forecast recommended the **wrong pricing direction** in that market. Both traced to one dead
primitive — `Party.BudgetPerCover` was computed with jitter but **never read**, so the sim had no per-cover
affordability ceiling. The third correction makes that primitive bind. See `PRICING-CONTRACT.md`,
`FORECAST-CONTRACT.md`, DECISION-LOG D-025..D-027.

- **The per-cover budget now binds.** New `PriceModel.AffordBp` folds a smooth, segment-scaled affordability
  multiplier into ordering (`Simulator.OrderDishes` / `PickBest`), and each cover's remaining budget is spent
  down across courses. WTP resistance still shifts **which** dish a cover picks; affordability decides
  **whether** they can order at the price at all. A value cover on a ~$22 budget can no longer buy an $85 meal
  at the resistance floor, so a premium menu stops skimming the high-budget minority in every market.
- **The value lunch now rewards a fair/high-capacity regime; the enthusiast evening rewards premium.** These
  are structurally-opposed regimes — a plan cannot be simultaneously fair-and-premium, value-main-and-not, and
  high-and-low capacity. Under **bounded search and held-out seeds, no fixed complete plan was within 10% of
  the best discovered result in all three markets** (the best generalist is ~33% below the best discovered
  result in its worst market).
- **The review's fixed premium "champion" loses the value lunch** to a value plan ($2068 vs $1805), while
  premium **stays viable** in the enthusiast market (~$5000). Premium is contextual, not destroyed.
- **The forecast pricing direction now matches the sim.** Its order model reuses the sim's own
  `Wtp`/`ResistBp`/`CoherenceWeightBp`/`AffordBp` primitives, so raising value-lunch prices 1.0x to 1.5x lowers
  both the forecast and the actual (agreement ≥85% across markets).

Named-strategy winners after this correction (locked as tests): **Focused Value wins the value lunch; Premium
Craft wins the social dinner and the enthusiast evening** — premium loses the value lunch (restoring H1).

**Honest scoped claim (§20 discipline).** *Under bounded search and held-out seeds, no fixed complete plan was
within 10% of the best discovered result in all three markets; the per-market optima are distinct,
structurally-opposed regimes; premium pricing is viable but contextual (wins only where it fits); the review's
premium champion loses the value lunch; and the forecast agrees with the sim on pricing direction (≥85%,
audited lunch case agrees).* This is **evidence over a bounded search on the held-out seeds tested**, not a
proof. It deliberately does **not** claim "optimal", "no dominator proven", "complete coverage of the decision
space", "cross-OS determinism", or "perfect calibration". Determinism is verified **same-environment** only;
cross-OS/arch byte-identity is designed-for but unverified. Disclosed for a deferred M0 calibration note: the
named strategy set is illustrative and under-optimized versus the frontier, and a labor/throughput calibration
review is still open (DECISION-LOG D-024, D-027).
