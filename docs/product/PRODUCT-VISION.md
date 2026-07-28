# PRODUCT-VISION

**Purpose:** The concise north-star for the Restaurant successor (working codename "Mise"). What the game *is*, what it is *not*, and the standard a finished build must meet.

**Status:** Pre-production planning. This document is the product's north-star, not a build authorization. **Only M0 is authorized for implementation right now.** Everything past M0 in this document is hypothesis and direction.

**Codename:** "Mise" — working only, NOT final. Never brand the product "Restaurant Empire"; that title names our *lineage*, not our product.

Related source-of-truth docs (relative links):
- [MASTER-PLAN.md](../MASTER-PLAN.md) — milestones M0–M3+, scope, effort, sequencing
- [FIRST-COMMERCIAL-CUT.md](../commercial/FIRST-COMMERCIAL-CUT.md) — the M3 release definition and go-to-market
- [FANTASY-CONTINUITY.md](./FANTASY-CONTINUITY.md) — how the core fantasy survives from M0 to release
- [DEFERRED-FEATURES.md](../design/DEFERRED-FEATURES.md) — the written backlog of everything deliberately not in the cut

---

## 1. The core fantasy (verbatim — LOCKED)

> **"I build one distinctive restaurant whose menu, people, layout, and service work as a coherent machine, and then turn that hard-won operating model into a culinary empire."**

Read that sentence carefully, because it encodes the whole product in order of priority:

1. **One** restaurant first. Depth before breadth. The empire is *earned*, not handed out.
2. **Distinctive.** A place with an identity, not a generic node in a spreadsheet.
3. **A coherent machine.** Menu, people, layout, and service are *interlocking*, not separate menus.
4. **Hard-won operating model.** The player learns *how their restaurant works* by running it.
5. **Then** an empire — as the reward for having built something that actually works.

The near-term product (M0 through the first commercial cut) is almost entirely sentence-clauses 1–4. The "empire" is the promise on the horizon, not the thing we build first.

---

## 2. The design spine

> **The menu is the strategy.**

Every restaurant-management game has a menu screen. In most of them the menu is decoration — a list of dishes with a price and a profit number. In this game the menu is the **single highest-leverage decision the player makes**, and nearly every other system is downstream of it.

When you change the menu, you change the restaurant. A menu is not a list of food. A menu *determines*:

| A menu determines… | …because |
| --- | --- |
| **Demand** | which guests want to eat here, and how many |
| **Expectations** | what "good" means at this restaurant, and what disappoints |
| **Ingredient cost** | the raw inputs each dish consumes |
| **Station load** | how work distributes across grill, sauté, cold, pastry, pass |
| **Prep complexity** | how much mise en place a service requires before doors open |
| **Chef needs** | the skill mix the kitchen must have to execute it |
| **Service speed** | how fast tickets clear, and where they jam |
| **Waste** | what gets thrown away when demand and prep don't match |
| **Pricing power** | how much the guest will pay before value breaks |
| **Identity** | what this restaurant *is*, to a guest and to the owner |
| **Profitability** | whether all of the above nets out to a business that survives |

A player who understands that list understands the game. A design change that breaks that chain of consequence is a design change that breaks the spine.

---

## 3. The career arc

The fantasy is a ladder. You start as the person in the kitchen and end as the person whose name is on the group. Five rungs:

1. **Founder-Chef** — one restaurant, hands on the menu and the pass. You *are* the operation.
2. **Operator** — the restaurant runs as a machine you designed; you tune it rather than push every ticket.
3. **Restaurateur** — a second concept and a portfolio; the operating model becomes transferable.
4. **Group Leader** — multiple venues, delegated management, a corporate layer.
5. **Legacy Architect** — the empire runs itself; you shape identity, culture, and succession.

**Near-term reality:** only **Founder-Chef** and **Operator** are in scope for M0 through the first commercial cut. Rungs 3–5 are the *direction* the design must not foreclose, but they are **not committed and not being built now** (see [DEFERRED-FEATURES.md](../design/DEFERRED-FEATURES.md)). We ship a great single restaurant before we ship an empire.

---

## 4. The M0 product question

Everything M0 does exists to answer one question:

> **"Can menu, pricing, staffing, and capacity decisions create multiple understandable and viable restaurant strategies, with visible consequences that make players want to revise their plan and run another service?"**

Note the four load-bearing words:
- **Multiple** — there is more than one right answer (a tight bistro *and* a high-volume diner can both work).
- **Understandable** — the player can *explain* why an outcome happened; it is not noise.
- **Viable** — the strategies actually survive as businesses; they are not traps.
- **Revise / run another** — the loop is *pullable*; a service ending makes you want to change one thing and go again.

M0 is a **headless service lab**: a deterministic simulation core with no graphics, run and inspected through instrumentation and reports. It is not a demo. It exists to prove the spine is real before a single pixel is drawn.

**[OWNER DECISION]** M0 must additionally demonstrate an early signal of *fun*, not only comprehension and replayability. A prior review found the M0 bar tested "can the player understand it?" and "will they run it again?" but never "is it enjoyable?" — the fun signal is now an explicit M0 acceptance concern. See [MASTER-PLAN.md](../MASTER-PLAN.md) for the current M0 exit bar.

---

## 5. What this game is NOT

Naming the boundary is a design decision, not an omission. This game is **not**:

- **Not a clicker or an idle game.** Decisions have to be considered, and consequences have to be legible. Optimal play is not "buy the next upgrade."
- **Not a twitch/action cooking game.** It is not PlateUp!, Cook Serve Delicious, or the arcade half of Dave the Diver. The player is a *restaurateur*, not a line cook under a timer. (Those games are respected lineage, not the target.)
- **Not a city-builder or a logistics puzzle first.** Supply chains, pathfinding, and city simulation are secondary at most, and mostly deferred.
- **Not a story/character romance game.** Staff are a *team you build*, not a dating roster or a narrative-first cast.
- **Not a generic tycoon reskin.** "Same tycoon loop, but restaurants" is exactly the game we are not making. The menu-as-strategy spine is the differentiator.
- **Not a mobile / free-to-play / live-service product.** It is single-player, desktop-first, premium, and finished-at-release. No storefronts, no energy timers, no season pass.
- **Not an empire-management game *first*.** The empire is the late-game reward. A game that opens with spreadsheets of ten restaurants has skipped the entire fantasy.

---

## 6. The final product standard

We are done when the player, unprompted, can truthfully say each of these:

- **"I built this restaurant on purpose."** The identity was chosen, not defaulted into.
- **"I understand why tonight succeeded or failed."** The outcome is explicable, not random.
- **"My menu changes how the kitchen works."** The spine is felt, not asserted.
- **"My staff became a team."** People have continuity and grow into a working unit.
- **"This place has an identity."** It is a *specific* restaurant, distinguishable from any other.
- **"The disaster was my fault — but I know how to recover."** Failure is fair, readable, and survivable.
- **"It created a story I want to tell."** The run generated a narrative the player carries out of the game.

If a build passes its tests but a player cannot honestly say those things, the build is not done. That is the bar the whole project is measured against.

---

## 7. Team and market reality (context for every decision)

- **Team:** Howard and Aaron — **one or two non-expert creators directing AI coding agents.** Every scope, effort, and go-to-market decision must be sized for that team, not a funded studio. A feature we cannot realistically finish and support is a feature we do not start.
- **Positioning:** single-player, **desktop-first**, **premium** (paid, finished-at-release), spiritual successor to Restaurant Empire (2003/2004).
- **Tech:** a deterministic, engine-agnostic simulation core in **C#/.NET**; presentation engine (Godot is the candidate) chosen later. The core must run headless and reproducibly. [ASSUMPTION — confirm at engine-selection gate.]
- **Go-to-market lineage (grounded):** the genre-default successful path in 2026 is a Steam **"Coming Soon"** page + wishlist campaign → a public **demo** → **Steam Next Fest** → **Early Access**. Next Fest is the single largest free marketing beat most indie devs get, and store-page conversion (not demo play) drives the majority of wishlists — reported figures suggest the large majority of Next Fest wishlists come from browsers who never launch the demo. [VERIFIED — see sources.] Steam Deck verification and controller support materially affect sales for this genre. [ASSUMPTION — confirm.]
- **Pricing anchor:** comparable premium management sims cluster around the low-$20s to mid-$30s (e.g., Big Ambitions ~\$22.99; Two Point Hospital editions ~\$12–\$35). Treat our own price as **[OWNER DECISION]** to be set against the first-commercial-cut content, not fixed here. [VERIFIED comparables — see sources; our price is not set.]

**[OPEN QUESTION]** Which Next Fest and which Early Access window do we target? This depends on when the first commercial cut is credibly demo-able and is owed a decision in [FIRST-COMMERCIAL-CUT.md](../commercial/FIRST-COMMERCIAL-CUT.md).

---

## 8. Labeling key

Throughout the docs cluster:
- **[VERIFIED]** — grounded in cited evidence.
- **[ASSUMPTION]** — a working belief we are proceeding on; confirm before it becomes load-bearing.
- **[OPEN QUESTION]** — unresolved; needs research or a decision.
- **[OWNER DECISION]** — reserved for Howard and Aaron; do not resolve unilaterally.

Never fabricate a precise sales, wishlist, or revenue number. Rules of thumb are allowed *if labeled as such*.

---

**Sources (market/go-to-market grounding):**
- [Steam Next Fest 2026 & beyond — GamesRadar+](https://www.gamesradar.com/games/steam-next-fest-guide/)
- [Steam Next Fest Complete Prep Guide — presskit.gg](https://presskit.gg/field-guides/steam-next-fest-guide)
- [Steam Early Access Strategy (2026) — Steam Page Analyzer](https://www.steampageanalyzer.com/blog/steam-early-access-strategy)
- [Big Ambitions on Steam](https://store.steampowered.com/app/1331550/Big_Ambitions/)
- [Two Point Hospital on Steam](https://store.steampowered.com/app/535930/Two_Point_Hospital/)
- [Deep dive: how Big Ambitions hit it big on Steam — GameDiscoverCo](https://newsletter.gamediscover.co/p/deep-dive-how-big-ambitions-hit-it)
