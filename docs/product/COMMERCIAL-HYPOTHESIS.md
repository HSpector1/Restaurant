# Commercial Hypothesis — "Mise" (working codename)

**Purpose:** A falsifiable commercial thesis for the Restaurant Empire spiritual successor — who buys it, why it is distinct, how it could reach break-even, and what would prove the thesis wrong.

**Status:** DRAFT / HYPOTHESIS. This is a set of testable claims, not a promise or a commitment to build. Only **M0** is authorized for implementation. Everything here is planning input.

> Labeling convention used throughout: **[VERIFIED]** = web-sourced or in-repo fact; **[ASSUMPTION]** = a working belief we should confirm; **[ASSUMPTION — confirm]** = a market/number we have not grounded; **[OPEN QUESTION]** = unresolved; **[OWNER DECISION]** = Howard/Aaron must decide.

---

## 0. The team we are writing for

This document is written for the **actual team**: one or two non-expert creators (Howard and Aaron) directing AI coding agents. It is **not** written for a funded studio. Every recommendation is filtered through: *can two people sustain this cadence, and does it avoid commitments we cannot keep?* This is a direct response to the accepted review finding that scope was unrealistic and that the plan carried **zero team/human/commercial risk** in its register.

---

## 1. Target audience

**Primary audience:** players of deep, systems-driven **management / tycoon / business simulations** who want *decisions with consequences*, not twitch execution. They read patch notes, they replan between runs, and they enjoy spreadsheets that come alive.

**Concentric segments:**

| Ring | Who | What they want from us |
|---|---|---|
| Core | Fans of Restaurant Empire I/II, Two Point Hospital, Big Ambitions, Chef: A Restaurant Tycoon | A *modern, deeply-simulated* restaurant where the menu is the strategy |
| Adjacent | Colony/economy-sim players (Rimworld-adjacent, tycoon-adjacent) who like emergent operating models | Legible systems that produce stories |
| Cozy-curious | Players who arrived via Dave the Diver / cozy-management who want more depth | An approachable-but-deep single restaurant |

**[ASSUMPTION]** The under-served niche is *depth-forward single-restaurant simulation with a distinctive identity*, sitting between the light/cozy end (Dave the Diver) and the chaotic-execution end (PlateUp!, Cook Serve Delicious).

**[OPEN QUESTION]** Real addressable size of the "management-sim purist" audience in 2026. We do not have a defensible number and must not invent one. The wishlist campaign (see GO-TO-MARKET) is the instrument that *measures* it.

---

## 2. The core player problem / desire

Players who love this genre have a recurring frustration: most restaurant games are either **execution games** (cook fast, don't drop the plate) or **shallow tycoons** (place tables, watch money go up). Few let you *design an operating model* — a coherent machine of menu, pricing, staffing, and layout — and then *watch it succeed or fail for legible reasons*.

**Core fantasy (locked):** *"I build one distinctive restaurant whose menu, people, layout, and service work as a coherent machine, and then turn that hard-won operating model into a culinary empire."*

**Design spine (locked):** **The menu is the strategy.**

The desire we serve: *"Let me make consequential decisions, see why they worked or didn't, and want to revise my plan and run another service."* That is also the **M0 core product question**.

---

## 3. Why this is distinct in the 2026 management-sim market

| Distinctive claim | How it differs from the field |
|---|---|
| **Menu-as-strategy** | Competitors treat the menu as decoration or a recipe minigame. Here it is the primary strategic surface — the thing that determines viability. |
| **One deeply-simulated restaurant first** | Not a sprawling empire on day one. Depth over breadth. The empire is the *earned* payoff (post-M3, deferred). |
| **Multiple viable strategies** | The M0 bar is that menu/pricing/staffing/capacity produce *several understandable, viable strategies* — not one dominant build. |
| **Legibility as a feature** | Consequences are visible and explainable, so players learn and replan. Audio-as-legibility is a first-class concern, not an afterthought. |
| **Deterministic simulation core** | C#/.NET engine-agnostic deterministic core supports reproducible "stories," robust saves, and clean staged rollout. |

**[ASSUMPTION]** Restaurant Empire fans are an active, under-served nostalgia base with no modern equal that nails the *business-of-a-restaurant* fantasy. We must **never** market under the "Restaurant Empire" brand — codename only.

---

## 4. Likely Steam tags

**[ASSUMPTION]** Provisional tag set (Steam tags are player-driven; we can seed but not dictate):

- Management, Simulation, Economy, Tycoon, Building
- Singleplayer, Strategy, Resource Management
- Cooking, Restaurant (thematic discovery)
- Character Customization / Base Building (secondary)

Deliberately **not** targeting: Co-op, Multiplayer, Action (these describe PlateUp!/Cook Serve Delicious, not us).

---

## 5. Comparable titles — what each proves about demand

Full table lives in `docs/commercial/COMPARABLES.md`. Summary of what the field proves:

| Title | Proves about the audience |
|---|---|
| **Restaurant Empire I/II** (2003/2004) | A dedicated fanbase exists for *business-of-a-restaurant* depth with no modern successor. **[ASSUMPTION]** |
| **Two Point Hospital** (2018) | Charming, legible management sims sell 1–2M+. **[VERIFIED]** SteamSpy band 1–2M owners; 93% positive. |
| **Dave the Diver** (2023) | Restaurant-adjacent management + emergent loop can go massively viral: 5M+ copies by late 2024. **[VERIFIED]** |
| **PlateUp!** (2022) | Roguelite-management with *shareable runs* reaches ~1M owners at $19.99, 94% positive. **[VERIFIED]** |
| **Chef: A Restaurant Tycoon** (EA) | Direct-competitor demand exists but is under-satisfied: $19.99, "Mostly Positive" 72%. **[VERIFIED]** — a quality gap we can beat. |
| **Big Ambitions** (EA, 2023) | Deep business-sim EA can hold 92% positive across 5k+ reviews. **[VERIFIED]** — EA is viable for this genre. |
| **Recipe for Disaster** (EA) | The *exact* restaurant-management niche is real but easy to leave "Mixed" (69%) if legibility/polish slip. **[VERIFIED]** — a cautionary tale. |

**Takeaway:** demand is proven up and down the price ladder; the open question is *execution quality and legibility*, which is exactly where the M0 bar is aimed.

---

## 6. Provisional price bands

Reasoning and the break-even model live in `docs/commercial/PRICE-AND-BREAK-EVEN-HYPOTHESIS.md`. Bands here are **[ASSUMPTION]** anchored to **[VERIFIED]** comparable prices:

| Band | Range | Anchor comparables | When it fits |
|---|---|---|---|
| Value | $14.99–$16.99 | Recipe for Disaster ($16.99) | If content depth at launch is modest |
| **Standard (target)** | **$19.99–$24.99** | PlateUp! ($19.99), Chef ($19.99) | The likely premium-1.0 landing zone |
| Premium-depth | $24.99–$29.99 | Two Point titles' full-price tier | Only if M3 content clearly justifies it |

**[OWNER DECISION]** Final price band is not locked and depends on the actual M3 content volume and the EA-vs-premium decision.

---

## 7. The premium-launch (1.0) case

- **What it is:** ship a finished, well-reviewed **first-commercial cut = everything through M3** at full price.
- **Pros:** one clean review moment; strong "1.0" launch spike; no promise-management burden; matches a small team that would rather ship *done* than run a live-service cadence.
- **Cons:** no early revenue; no community-shaped design; one shot at first-review sentiment; higher risk if the launch build under-delivers.

## 8. The Early-Access case

- **What it is:** ship a smaller-but-complete deterministic slice into EA and grow it in public.
- **Pros:** **EA is the genre-default successful path** (Chef, Big Ambitions, Recipe for Disaster all EA). Early cash flow; community-driven design; scope-forgiveness; the **modular deterministic architecture suits a staged rollout** (systems ship as coherent, testable modules).
- **Cons:** demands sustained public cadence (hard for two people); "Mixed" is a real failure mode (Recipe for Disaster); review score is set early and sticks.

## 9. Risks of each model

| Model | Primary risk | Mitigation |
|---|---|---|
| Premium 1.0 | One-shot review risk; no runway | Heavy pre-launch demo + Next Fest to de-risk sentiment before charging |
| Early Access | Cadence risk for a 2-person team; premature "Mixed" | Enter EA only with a *legible, fun* slice; stage by module; keep scope honest |
| **Both** | **Discoverability failure** (see §17) | Treat "we can be discovered" as an explicit proof gate, not an assumption |

Full structured comparison and provisional recommendation: `docs/commercial/EARLY-ACCESS-DECISION.md`. **This is an [OWNER DECISION]**, kept de-locked pending platform answers.

---

## 10. Units-to-break-even FRAMEWORK

> No invented sales numbers. This is a **formula plus a worked example with clearly-labeled placeholder inputs.** Replace placeholders with real quotes/costs before trusting any output.

**Net revenue per unit:**

```
net_per_unit = price
             × (1 − store_cut)      // Steam standard is 30% until revenue tiers; use 0.30
             × (1 − refund_rate)     // fraction refunded
             × (1 − discount_avg)    // blended lifetime discount vs list price
```

**Break-even units:**

```
break_even_units = total_cost / net_per_unit
```

**Worked example (ALL INPUTS ARE PLACEHOLDERS — not real figures):**

| Input | Placeholder value | Label |
|---|---|---|
| `price` | $20.00 | [ASSUMPTION — target band] |
| `store_cut` | 0.30 | [VERIFIED] Steam standard base rate |
| `refund_rate` | 0.08 | [ASSUMPTION — confirm] rule-of-thumb |
| `discount_avg` | 0.20 | [ASSUMPTION — confirm] blended lifetime |
| `total_cost` | $PLACEHOLDER | [OPEN QUESTION] must be summed from §11 |

```
net_per_unit = 20.00 × 0.70 × 0.92 × 0.80 = $10.30   (placeholder-derived)
break_even_units = total_cost / 10.30
```

So if `total_cost` were a placeholder **$40,000** of out-of-pocket spend, `break_even_units ≈ 3,884`. **This number is illustrative only** — engineering labor is largely covered by owners+agents (see §11), so `total_cost` is dominated by *cash* categories (art, audio, legal, QA, marketing, contractors), which we have not yet quoted.

**[OPEN QUESTION]** What is the real `total_cost`? Until §11 categories are quoted, break-even is a framework, not a figure.

---

## 11. Cost categories

| Category | Status for this team |
|---|---|
| **Engineering** | **Largely covered by owners + AI agents** — near-zero cash, real *time* cost |
| Art (2D/3D, UI) | **Cash / contractor** — likely the biggest out-of-pocket line |
| Audio (music, SFX, audio-as-legibility) | **Cash / contractor** — legibility makes this load-bearing, not cosmetic |
| Legal (entity, trademark clearance vs "Restaurant Empire", contracts, privacy/consent) | **Cash** — trademark clearance is mandatory given the codename constraint |
| QA / playtesting (sourcing testers, devices) | **Cash + time** — review flagged playtester sourcing as an edge gap |
| Marketing (capsule art, trailer, Next Fest, key distribution) | **Cash + time** |
| Contractors (specialists filling non-expert gaps) | **Cash, variable** |
| Platform / tooling (Steam $100 fee, build infra) | **Cash, minor** — [VERIFIED] Steam Direct fee is $100 per app |

**[OPEN QUESTION]** No line here has a real quote yet. A costed budget is a prerequisite to trusting §10.

---

## 12. Wishlist-funnel assumptions

**[ASSUMPTION — confirm / PROVISIONAL — research]** Rules of thumb, not our numbers:

- Wishlists are the primary pre-launch health metric; **launch-day conversion of wishlists to sales is commonly cited in the low tens of percent**, rising over the first year. We will **measure, not assume**, our own rate.
- **[VERIFIED, directional]** Next Fest is the single strongest organic wishlist-acceleration event for a pre-launch PC game; demos that end on a wishlist CTA convert materially better than those that don't. (Second Stage / StraySpark analyses.)
- **[ASSUMPTION]** For a two-person team, a *healthy* pre-launch wishlist target is a **research task**, not a guess in this doc. GO-TO-MARKET carries the provisional targets, all marked `[PROVISIONAL — research]`.

---

## 13. Demo strategy

- Ship a **short, immediately-engaging** demo built from the M0 slice once it is *legible and fun* (not just comprehensible — the review found M0 tested comprehension/replay but never fun).
- The demo must **exhibit the core loop fast** (menu → pricing → staffing → run a service → visible consequence → want to replan) with **no long tutorial**.
- The demo **ends on a wishlist CTA**, not a black screen. **[VERIFIED, directional]** this alone can move conversion meaningfully.
- Keep the demo scope inside authorized work: it is a *presentation* of the M0/M1 slice, not new features.

## 14. Steam Next Fest strategy

- Enter Next Fest **once**, with the demo already tested privately — you get the strongest wishlist bump only if the demo is good on arrival. **[VERIFIED, directional]**
- **Stream during the fest** — authenticity beats production value; multiple sessions correlate with higher conversion. **[VERIFIED, directional]** Fits a founder-led two-person team.
- Post dev updates every 2–4 weeks around the fest to re-engage wishlisters. **[VERIFIED, directional]**

## 15. Creator / streamer discoverability

- **[ASSUMPTION]** This genre is streamer-friendly when runs produce *stories and legible failure*. PlateUp! and Dave the Diver prove that a shareable moment drives discovery.
- We should design the demo so a streamer hits a **"look what my restaurant did"** moment within minutes.
- **[OPEN QUESTION]** Do we have any creator relationships? If zero, that is a named risk (see §17), not a plan.

## 16. Session / replay characteristics that produce shareable stories

- A **service** is a natural short, self-contained session with a clear outcome — good clip length.
- **Multiple viable strategies** (the M0 bar) means players compare builds — natural "here's my weird menu that somehow works" content.
- Deterministic core → **reproducible/seed-shareable** situations. **[ASSUMPTION]** seed-sharing could be a low-cost virality lever (design input, not a committed feature).

## 16b. Steam Deck & controller relevance

- **[VERIFIED, directional]** Steam Deck Verified status and controller support **materially affect sales** for management/tycoon/colony sims in 2026.
- **[ASSUMPTION]** A menu-and-tables management sim is *plausibly* Deck-friendly but is UI-dense; controller/Deck support is a real design cost, flagged by the review as an edge gap.
- **[OWNER DECISION]** Whether to target Deck Verified for the first commercial cut, or treat it as a fast-follow. Not committed. Note: **only M0 is authorized**; this is a downstream decision.

---

## 17. Conditions that would INVALIDATE the commercial thesis

The thesis is falsifiable. It is **refuted** if:

1. **Fun fails.** M0/demo playtesters understand and can replay but *do not want to* — no pull to run another service. (Directly the review's accepted finding about the M0 bar.)
2. **No differentiation lands.** Playtesters cannot articulate why this beats Chef / Recipe for Disaster; "menu is the strategy" doesn't read in play.
3. **Discoverability fails.** The Coming-Soon + demo + Next Fest sequence does not clear the wishlist gate defined in GO-TO-MARKET (named failure condition there). **This is the single most likely killer for a two-person team.**
4. **One dominant strategy.** M0 shows a single optimal build, collapsing the "multiple viable strategies" premise.
5. **Cadence collapse.** If EA is chosen and the two-person team cannot sustain the public update cadence, the review flywheel inverts to "Mixed."
6. **Break-even is unreachable** once §11 is really costed against a realistic wishlist-derived sales range.

Any one of these firing is a **stop-and-report** event, not something to paper over.

---

## Verified / Assumptions / Open questions / Owner decisions

### [VERIFIED] (web-sourced or in-repo)
- PlateUp! ~1M owners, $19.99, 94% positive. (SteamSpy / Steam)
- Dave the Diver 5M+ copies by late 2024. (Game World Observer / Steam)
- Two Point Hospital 1–2M owners, 93% positive. (SteamSpy)
- Chef: A Restaurant Tycoon $19.99, EA, 72% "Mostly Positive". (Steam)
- Big Ambitions 92% positive across 5k+ reviews, EA. (Steam)
- Recipe for Disaster $16.99, EA, 69% "Mixed". (Steam)
- Steam standard store cut base rate 30%; Steam Direct fee $100/app.
- Next Fest is the strongest single organic wishlist event; demo-end wishlist CTA lifts conversion; streaming during the fest correlates with higher conversion. (Second Stage, StraySpark, alinea analytics — directional.)
- EA is the genre-default successful path for restaurant/business sims.

### [ASSUMPTION] (confirm before relying)
- Restaurant Empire fanbase is active and under-served.
- Target price band $19.99–$24.99.
- Our niche = depth-forward single-restaurant sim between cozy and chaotic-execution.
- Refund rate ~8%, blended lifetime discount ~20% (placeholders in the break-even model).
- This genre is streamer-friendly given legible failure.

### [OPEN QUESTION]
- Real addressable audience size (measured by the wishlist campaign, not guessed).
- Real `total_cost` — no cost line is quoted yet.
- Our own wishlist→sale conversion rate.
- Do we have any creator/streamer relationships? (If none, that is a risk.)
- Deck-friendliness of a UI-dense management sim.

### [OWNER DECISION]
- Final price band.
- Premium-1.0 vs Early-Access (de-locked pending platform answers — see EARLY-ACCESS-DECISION.md).
- Steam Deck Verified now vs fast-follow.
- Whether/when to authorize any work beyond M0.

**Sources:** [PlateUp! SteamSpy](https://steamspy.com/app/1599600) · [PlateUp! on Steam](https://store.steampowered.com/app/1599600/PlateUp/) · [Dave the Diver 4M — Game World Observer](https://gameworldobserver.com/2024/06/27/dave-the-diver-4-million-copies-sold-anniversary) · [Two Point Hospital SteamSpy](https://www.steamspy.com/app/535930) · [Chef: A Restaurant Tycoon on Steam](https://store.steampowered.com/app/886900/Chef_A_Restaurant_Tycoon_Game/) · [Big Ambitions on Steam](https://store.steampowered.com/app/1331550/Big_Ambitions/) · [Recipe for Disaster on Steam](https://store.steampowered.com/app/1492360/Recipe_for_Disaster/) · [Next Fest data — Second Stage](https://secondstage.io/2026/04/steam-next-fest-the-data-behind-what-actually-drives-wishlists) · [Demo optimization — StraySpark](https://www.strayspark.studio/blog/steam-next-fest-demo-optimization-wishlists)
