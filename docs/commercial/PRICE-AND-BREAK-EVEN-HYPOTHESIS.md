# Price & Break-Even Hypothesis — "Mise" (working codename)

**Purpose:** A provisional price band with reasoning against comparables, and a **transparent** break-even model — formula plus a worked example with clearly-labeled placeholder inputs. No invented sales numbers.

**Status:** DRAFT / HYPOTHESIS. Price is **[OWNER DECISION]**, not locked. Only **M0** is authorized for implementation.

> Labeling: **[VERIFIED]** web-sourced/in-repo · **[ASSUMPTION]** / **[ASSUMPTION — confirm]** working belief · **[OPEN QUESTION]** unresolved · **[OWNER DECISION]** owners decide.

---

## 1. Provisional price band

**Target band: $19.99–$24.99 ([ASSUMPTION]).**

Reasoning against **[VERIFIED]** comparable list prices:

| Comparable | List price | Signal for us |
|---|---|---|
| Recipe for Disaster (EA, "Mixed") | $16.99 | Floor. The niche twin sits here; if we launch light or into EA we anchor near this. |
| PlateUp! (~1M owners, 94%) | $19.99 | The proven sweet spot for a well-liked management title. |
| Chef: A Restaurant Tycoon (EA, 72%) | $19.99 | Direct competitor's price — matching it is defensible. |
| Dave the Diver (5M+) | $19.99 | Shows $19.99 is not a ceiling on ambition. |
| Big Ambitions (EA, 92%) | ~$24.99 | Deep business sim can hold $24.99 in EA. |
| Two Point titles | full-price tier | Only reachable with clear content volume + polish. |

**Read:** $19.99 is the *center of gravity* for a liked restaurant-management sim. We list at **$19.99–$24.99** and let the M3 content volume and the EA-vs-premium decision pick the exact number.

- **Lean $19.99** if entering **Early Access** or if launch content is modest — matches Chef/PlateUp!, lowers the "maybe→yes" barrier after a good demo. **[ASSUMPTION]**
- **Lean $24.99** only if the **premium-1.0 through-M3** build has clearly more depth than the field. **[ASSUMPTION]**

**[OWNER DECISION]** Exact price is not set here.

---

## 2. Break-even model (transparent formula)

**Net revenue per unit** (list price adjusted for the real ways money leaks):

```
net_per_unit = price
             × (1 − store_cut)     // Steam base 30% → 0.30  [VERIFIED base rate]
             × (1 − refund_rate)    // fraction of sales refunded
             × (1 − discount_avg)   // blended lifetime discount vs list
```

**Break-even units:**

```
break_even_units = total_cost / net_per_unit
```

Where `total_cost` = the sum of **cash** cost categories (art, audio, legal, QA, marketing, contractors, platform) — engineering is largely covered by owners + AI agents, so it is a *time* cost, not a cash line. See `docs/product/COMMERCIAL-HYPOTHESIS.md` §11.

---

## 3. Worked example — ALL INPUTS ARE PLACEHOLDERS

> These are **not** real figures. They exist to show the arithmetic. Replace every placeholder with a real quote before drawing any conclusion.

| Input | Placeholder | Label |
|---|---|---|
| `price` | $20.00 | [ASSUMPTION — target band midpoint] |
| `store_cut` | 0.30 | [VERIFIED] Steam base rate |
| `refund_rate` | 0.08 | [ASSUMPTION — confirm] rule-of-thumb |
| `discount_avg` | 0.20 | [ASSUMPTION — confirm] blended lifetime |
| `total_cost` | $40,000 | **[OPEN QUESTION]** placeholder — no line is quoted yet |

**Net per unit:**

```
net_per_unit = 20.00 × 0.70 × 0.92 × 0.80
             = 20.00 × 0.5152
             = $10.30   (placeholder-derived)
```

**Break-even units:**

```
break_even_units = 40,000 / 10.30 ≈ 3,884 units   (ILLUSTRATIVE ONLY)
```

**Reading it honestly:** because engineering is owner+agent labor, `total_cost` is dominated by cash categories we have **not quoted**. A different placeholder `total_cost` moves break-even linearly:

| Placeholder `total_cost` | Break-even units @ $10.30 net |
|---|---|
| $10,000 | ~971 |
| $25,000 | ~2,427 |
| $40,000 | ~3,884 |
| $75,000 | ~7,282 |

**[OPEN QUESTION]** Real `total_cost` is unknown until the §11 categories are quoted. Break-even is a **framework**, not a figure, until then.

---

## 4. Net-per-unit sensitivity to price

Holding `store_cut=0.30`, `refund_rate=0.08`, `discount_avg=0.20` (all placeholders):

| List price | net_per_unit (placeholder) |
|---|---|
| $16.99 | ~$8.75 |
| $19.99 | ~$10.30 |
| $24.99 | ~$12.87 |

Higher list price raises net-per-unit and lowers break-even units **if** it does not depress conversion. It usually does depress conversion somewhat — which is the next section.

---

## 5. Sensitivity: price × wishlist-conversion × review-score

Break-even units is only half the picture; whether we *reach* it depends on the funnel. Qualitatively (we do **not** invent the numbers):

- **Price ↑** → net-per-unit ↑ (fewer units to break even) but wishlist→sale conversion typically ↓, and refund risk may ↑ if perceived value lags. **[ASSUMPTION]**
- **Wishlist-conversion ↑** (driven by a good demo + Next Fest + a wishlist-CTA at demo end) → more units per wishlist. **[VERIFIED, directional]** demo-end CTA and Next Fest lift conversion.
- **Review-score ↑** (the "menu is the strategy" legibility payoff) → higher long-tail conversion, lower refund rate, better Steam visibility. The niche twin's "Mixed" (69%) and the competitor's 72% show how much headroom a *well-reviewed* entry has. **[VERIFIED]**

**Interaction that matters most for a two-person team:** review-score is the multiplier that touches *every* other term (conversion up, refunds down, visibility up). **Getting to "Very Positive" is worth more than a few dollars of list price.** This is why the M0 bar must clear **fun**, not just comprehension.

**[OPEN QUESTION]** Our actual wishlist→sale conversion and review distribution — measured via the GO-TO-MARKET gates, never assumed here.

---

## 6. What would change these numbers

- A real cost budget (§11 of the hypothesis) replaces the `total_cost` placeholder.
- The EA-vs-premium decision changes both `price` and the discount/refund profile.
- Steam revenue-share tiers (rate improves above revenue thresholds) would raise net-per-unit at scale — **[VERIFIED]** the tiered structure exists; we model the base 30% conservatively.

---

**Sources:** [PlateUp! on Steam](https://store.steampowered.com/app/1599600/PlateUp/) · [Chef: A Restaurant Tycoon on Steam](https://store.steampowered.com/app/886900/Chef_A_Restaurant_Tycoon_Game/) · [Big Ambitions on Steam](https://store.steampowered.com/app/1331550/Big_Ambitions/) · [Recipe for Disaster on Steam](https://store.steampowered.com/app/1492360/Recipe_for_Disaster/) · [Wishlist-to-buyer conversion — alinea analytics](https://alineaanalytics.substack.com/p/wishlist-to-buyer-conversions-for) · [Next Fest data — Second Stage](https://secondstage.io/2026/04/steam-next-fest-the-data-behind-what-actually-drives-wishlists)
