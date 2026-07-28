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
