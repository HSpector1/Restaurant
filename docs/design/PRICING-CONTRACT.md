# Pricing Contract (single-service price elasticity)

**Status:** Locked for M0. Implemented by `RestaurantSim.Core/PriceModel.cs` and the `Price*` constants in
`Tuning.cs`. Added by the **second bounded correction** (audit finding H2/NEW-1). This contract governs how
a customer decides, *within one service*, whether a dish is worth its price.

> **Scope boundary (authorized behavior).** A customer deciding **not to order** an overpriced dish during
> the current service is in scope. Any *persistent* consequence of that choice (a remembered grudge, a
> reputation hit, fewer visits next time) is **out of M0 scope** and is deliberately not modeled here. Price
> elasticity in M0 changes only *this* service's order mix, nothing durable. See DECISION-LOG D-012 / D-020.

## Why this exists

The independent re-review found that a **uniformly overpriced coherent menu** (every dish ~2.5x its
suggested price) dominated all three markets. The prior menu-*coherence* lever could not catch it: the menu's
internal median was normal, so no dish looked like an outlier. Demand was effectively price-inelastic, so
raising every price was free money. This contract makes overpricing cost real demand *in the current
service*, without a hard cap, a name branch, or a fixture-targeted penalty.

## The model

### 1. Willingness-to-pay (WTP) — anchored to the dish, not the menu

```
premiumRoom = 10000 - segment.PriceSensitivityBp          // value≈0, social=4500, enthusiast=7000
toleranceBp = 10000
            + PriceToleranceBaseBp * premiumRoom / 10000    // low-sensitivity segments tolerate more
            + max(0, QualityCeiling - PriceQualityRefLevel) * premiumRoom / PriceQualityToleranceDiv
WTP(dish, segment) = dish.SuggestedPriceCents * toleranceBp / 10000
```

WTP is anchored to each **dish's calibrated suggested price**, never to the menu median. That is the whole
point: a uniformly overpriced menu has a normal internal median but every dish is far above its own WTP, so
every dish is resisted. A genuinely premium dish (high `QualityCeiling`) earns a higher WTP **for the
segments that value quality** (large `premiumRoom`), which is why premium pricing stays legitimate.

- **Value Lunch** (sensitivity 10000): `premiumRoom = 0` ⇒ tolerance = 1.00 ⇒ **WTP = suggested price
  exactly**. Value diners grant no premium room.
- **Food Enthusiast** (sensitivity 3000): `premiumRoom = 7000` ⇒ large base tolerance **plus** a quality
  bonus ⇒ WTP well above suggested for high-quality dishes.

### 2. Resistance above WTP — smooth, hyperbolic, segment-scaled

```
if price <= WTP:  ResistBp = 10000                          // full demand at or below WTP
else:
  over  = price - WTP
  denom = WTP + over * segment.PriceSensitivityBp / PriceResistScaleBp
  ResistBp = clamp(10000 * WTP / denom, PriceResistanceFloorBp, 10000)
```

`ResistBp` is the fraction of demand (basis points) that still orders at that price. It is continuous and
monotone, steepest just above WTP and flattening toward a small floor — **a smooth curve, never a cliff.**
The steepest single 1%-of-WTP price step drops resistance by ~18 points for the most price-sensitive
segment; a true discontinuity would be ~90. Steepness scales with the segment's own price sensitivity, so
value diners react sharply and enthusiasts gently.

**Retention at a glance (fraction of demand kept, `PriceResistScaleBp = 450`):**

| price / WTP | Value (10000) | Social (5500) | Enthusiast (3000) |
|---|--:|--:|--:|
| ≤ 1.0x | 100% | 100% | 100% |
| 1.25x | 15% | 24% | 37% |
| 1.5x | 8% | 14% | 23% |
| 2.0x | 4% | 7% | 13% |
| 3.0x | 3% (floor) | 3% (floor) | 6% |

## Constants (`Tuning.cs`)

| Constant | Value | Meaning |
|---|--:|---|
| `PriceToleranceBaseBp` | 6000 | premium-room → base WTP tolerance above suggested price |
| `PriceQualityRefLevel` | 650 | dish quality above this widens WTP |
| `PriceQualityToleranceDiv` | 650 | divisor scaling the quality tolerance bonus |
| `PriceResistScaleBp` | 450 | lower ⇒ steeper resistance above WTP |
| `PriceResistanceFloorBp` | 300 | demand asymptote (never quite zero) |

**On `PriceResistScaleBp = 450`.** Every value in `[350, 600]` already defeats the uniform-overprice
dominator, so *dominance does not pin this constant*. It is set from an elasticity target: a maximally
price-sensitive diner retains ~1/3 of demand at ~8% over WTP. At that steepness premium pricing becomes
genuinely **contextual** — it wins the enthusiast evening it fits and correctly loses the value lunch rush.
Softer values (≥ 500) let a premium menu skim the value market's minority and win the lunch rush, which is
premium being non-contextual; steeper values (≤ 400) push the near-WTP step needlessly high. See
DECISION-LOG D-020.

## Per-cover affordability (`AffordBp`) — worth vs can-afford

Added by the **third bounded correction** (economic-coherence review, findings High A / High B).
WTP resistance answers *"is this dish worth its price?"* Affordability answers a **separate** question:
*"can this cover pay for it at all, out of the budget it has left this meal?"* These are distinct axes.
A value diner can judge a $34 burger perfectly fair on the merits (its `ResistBp` is high because the
burger sits near its own WTP) and still be unable to afford it on a $22 budget. Before this correction the
per-cover budget was computed with jitter but never read, so the sim had **no affordability ceiling** at all
— a value cover would order an $85 dish at the resistance floor, and a premium menu skimmed the high-budget
minority in every market. `AffordBp` closes that.

### The model

```
if remainingBudget <= 0:  AffordBp = AffordFloorBp                 // spent out — a sliver of indulgence remains
if price <= remainingBudget:  AffordBp = 10000                     // fully affordable, no penalty
else:
  over  = price - remainingBudget
  denom = remainingBudget + over * segment.PriceSensitivityBp / AffordScaleBp
  AffordBp = clamp(10000 * remainingBudget / denom, AffordFloorBp, 10000)
```

This deliberately **mirrors `ResistBp`**: the same smooth hyperbolic shape, the same segment-sensitivity
scaling of strictness, the same floor-clamped asymptote. It is **full (10000bp) at or below the remaining
budget**, decays continuously above it, and never cliffs. The strictness is scaled by the segment's own
price sensitivity, so value diners hold the budget line hard while enthusiasts stretch past it easily. The
floor `AffordFloorBp = 100` means a cover never *quite* reaches zero probability — the curve is a smooth
asymptote, not a hard cap.

### How the remaining budget is tracked across courses

`Simulator.OrderDishes` seeds each cover with `rem = party.BudgetPerCover` (the segment budget plus the
party's own jitter) and spends against it course by course:

- the **main** is picked from `PickBest`, keyed to `rem`; on order, `rem -= mainPrice`;
- a **starter** (if rolled) is picked keyed to the *reduced* `rem`; on order, `rem -= starterPrice`;
- a **dessert** (if rolled) is picked keyed to the further-reduced `rem`.

`PickBest` folds `AffordBp(price, rem, sensitivity)` into each dish's order weight, alongside the appeal ×
`ResistBp` term and the menu-coherence factor. A cover whose budget cannot cover an acceptable main finds no
affordable main and simply does not order (returns `null`) — it walks rather than buying a meal it cannot pay
for. Because the budget carries across courses, a value diner who spends near the top of budget on the main
is then priced out of an add-on, exactly as a real budget-constrained diner would be.

### Why this is what makes the value lunch reward a value regime

WTP resistance shifts **which** dish a cover picks (toward the ones nearer their WTP); affordability decides
**whether** they can order at the price at all. On the value lunch, where the segment budget is ~$22, a
premium menu is now mechanically unbuyable for most arriving covers, so a fair-priced/high-capacity operation
out-earns a premium one there. On the enthusiast evening, where the budget is ~$85, affordability barely
binds and premium execution still wins. The per-cover budget primitive is therefore what earns the
*opposed-regimes* result across markets, not any name branch. See DECISION-LOG D-025, `M0-BALANCE-HYPOTHESES.md`.

### What it deliberately does not do

No hard/global price cap (the floor is a soft asymptote, never zero). No branch on dish, recipe, or strategy
name — `AffordBp` reads only `(price, remainingBudget, sensitivity)`. No single-threshold cliff. No
fixture-targeted penalty. No persistent or cross-service state: budget is per-cover, per-meal, and resets
every party. Affordability is a distinct axis from WTP — both are pure, deterministic, integer functions.

### Constants (`Tuning.cs`)

| Constant | Value | Meaning |
|---|--:|---|
| `AffordScaleBp` | 3000 | lower ⇒ stricter budget adherence above the remaining budget |
| `AffordFloorBp` | 100 | affordability asymptote (a sliver of indulgence; never quite zero) |

## Where it is used (and where it is not)

- **`Demand.ConversionBp`** multiplies segment conversion by `ResistBp(typicalMainPrice, Wtp(topDish, seg))`.
- **`Simulator` dish choice** weights each dish by `ResistBp(price, Wtp(dish, seg))` **and** by
  `AffordBp(price, remainingBudget, seg)` so overpriced dishes are ordered less *within* a menu, and dishes a
  cover cannot afford out of its remaining per-cover budget are ordered less (or not at all).
- The **forecast** (`Forecast.cs`, checksum-free) reuses the same `Wtp` / `ResistBp` / `CoherenceWeightBp` /
  `AffordBp` primitives in its segment-mix order model, so its price response cannot drift from the sim's. See
  `FORECAST-CONTRACT.md`.
- It does **not** touch labor, ingredients (beyond the order-mix that follows from choice), satisfaction, or
  any persistent state. WTP and affordability are pure, deterministic, integer functions of
  `(price, WTP, sensitivity)` and `(price, remainingBudget, sensitivity)` respectively.

## Invariants (locked as tests in `PriceElasticityTests`)

1. At or below WTP, resistance is exactly 10000 (premium dishes at suggested price face no penalty).
2. Extreme uniform overpricing (3x) earns **less** than moderate pricing (1.25x) in every market.
3. The profit-maximising markup is **moderate** (≤ 1.75x), not the top of the range.
4. The uniformly overpriced coherent menu **no longer wins all three markets**.
5. Value diners keep **less** demand than enthusiasts at the same relative overprice.
6. Resistance is **smooth** — no 1% step approaches a discontinuity.
7. A cheap filler dish **cannot** rescue an overpriced main (resistance is per-dish, not menu-median).

## What this deliberately does not do

No hard/global price cap. No branching on dish, recipe, or strategy name. No single-threshold cliff. No
fixture-targeted penalty. No reputation, memory, or repeat-visit effect. The menu-median **coherence** lever
from the first correction (`Tuning.CoherenceWeightBp`) is retained for the value-chassis-plus-anchor case it
was built for, but it is no longer the primary defense — per-dish WTP resistance is.
