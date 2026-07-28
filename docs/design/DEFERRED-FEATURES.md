# DEFERRED-FEATURES

**Purpose:** The written backlog of everything we have **deliberately chosen not to build** in M0, and not to build for the first commercial cut (through M3). Each entry records the decision so it can be found later.

**Status:** Planning artifact. **Only M0 is authorized for implementation.** Nothing in this document is a build order. This is the opposite of a build order — it is a list of things *not* to build now.

---

## Why this document exists

> **A deferred idea written down is a decision anyone can find. A silently-built one is a gap nobody can find.**

The failure mode for a two-person team directing AI coding agents is *quiet scope creep*: an agent, trying to be helpful, scaffolds inventory, or stubs a supplier market, or leaves a TODO for franchising — and now the codebase carries weight nobody chose to carry. Six weeks later no one can find where the scope grew or why the build slipped.

This document is the antidote. If you find yourself wanting a feature that is listed here, that is the **signal to stop** — the decision has already been made, and the place to reopen it is a milestone review, not a commit. If you want a feature that is *not* listed here, add it here first (feature, why deferred, earliest reconsideration, architectural seam), and only then discuss building it.

**The architectural rule:** deferring a feature does **not** license us to actively foreclose it. Where a deferred feature has a natural seam in the core, we note the seam and require only that it **not be foreclosed** — no active work, no stubs, no abstractions built "for later." A seam left open is a door; a stub is furniture in the doorway.

**Labeling key:** **[VERIFIED]** cited evidence · **[ASSUMPTION]** working belief, confirm · **[OPEN QUESTION]** unresolved · **[OWNER DECISION]** reserved for Howard and Aaron.

---

## How to read the tables

- **Earliest reconsideration** is the *soonest* milestone the feature could be *discussed*, not a commitment to build it then. Many entries are "post-M3 / v1.x candidate," meaning after the first commercial cut ships.
- **Architectural seam** names what the core must merely **not foreclose**. "None required" means the feature is purely additive and can be bolted on with no early accommodation. Building the seam early is itself scope creep unless it costs nothing.

---

## Part A — M0 non-goals

M0 is a **deterministic, headless service lab**. It has no presentation layer and no world systems. Everything below is out of M0 by definition. Most are also out of the first commercial cut; the "earliest reconsideration" column says when each could return.

| Feature | Why deferred | Earliest reconsideration | Architectural seam (must NOT be foreclosed) |
| --- | --- | --- | --- |
| **Graphics / rendering** | M0 proves the sim spine headlessly; pixels can't validate the menu-as-strategy chain and would burn most of the effort. | M1 (first playable presentation) | Core is engine-agnostic and headless; sim state is fully observable via instrumentation so any renderer can read it. Keep core free of any rendering/DOM/engine reference. |
| **Pathfinding / floor navigation** | Spatial movement is a presentation and later-sim concern; M0 models service as flow/capacity, not walked paths. | M1–M2 | Represent layout as abstract capacity/adjacency, not hardcoded geometry, so a spatial layer can later resolve to real paths. Do not build a nav mesh now. |
| **Inventory / suppliers / spoilage** | A full supply system is a second game; M0 models ingredient cost and waste as menu-derived aggregates, not tracked stock. | M2 (economy depth) | Ingredient cost and waste already flow *from the menu* (see design spine). Keep those as computed aggregates with a clear boundary so a real stock model can later sit behind the same interface. |
| **Recipe / dish creation (custom recipes)** | Player-authored recipes are a huge content and balance surface; M0 uses a curated dish set to test menu *composition*, not dish invention. | M3 or v1.x | Dishes are data records with declared cost/station/complexity fields; a recipe editor would produce the same record type. Do not hardcode the dish list into logic. |
| **Reviews as a world system** | Critics/press modeled as living entities is an M3 feature; M0 needs outcome *legibility*, not a review ecosystem. | M3 (critics) | Service outcomes emit legible quality/satisfaction signals; a review system later consumes those signals. Keep outcome data structured, not just printed. |
| **Hiring / firing labor market** | A staffing *market* (candidates, offers, poaching) is Operator/Restaurateur-tier depth; M0 tests staffing as a capacity/skill decision with a fixed roster. | M2–M3 | Staff are records with skill/role/cost; a market later supplies those records. Do not couple sim logic to how staff were acquired. |
| **Managers / delegation** | Delegation is the Operator→Restaurateur hinge and only matters with more than one venue's worth of work; premature now. | M4+ (post-cut) | None required; delegation is an additive control layer over an already-observable sim. |
| **Competitors / rival restaurants** | Rivals modeled as agents are a living-city feature; they add balance and AI cost with no payoff to the M0 question. | M4+ (post-cut) | Demand is modeled as a market the restaurant draws from; a competitor could later subtract from the same market. Do not assume a single-restaurant-only demand model in a way that blocks this. |
| **City / district simulation** | Location, neighborhoods, foot traffic as a simulated world is post-cut scope. | M4+ (post-cut) | Location can be a parameter set on the restaurant (demand profile, rent); keep those as inputs, not constants baked into sim math. |
| **Narrative / campaign** | A structured campaign is M3+/post-cut content; M0 is a sandbox lab, not a story. | M3 or v1.x | Sim exposes events/milestones as data; a campaign layer later scripts against them. Do not embed story branching in the core. |
| **Tutorials / onboarding** | Onboarding teaches an interface that does not exist yet; wasted until there is UI to teach. | M1–M2 (with UI) | None required; onboarding sits entirely in the presentation layer. |
| **Localization / i18n** | Premature before content and copy stabilize; no strings worth translating in a headless lab. | Pre-release hardening (M3) | Keep user-facing strings out of the sim core (core deals in data/enums, not display text) so a later i18n layer has one place to work. |
| **Multiplayer / co-op** | Fundamentally reshapes state ownership and determinism; a different product. Single-player is locked. | v2+ only, if ever | **[OWNER DECISION]** Determinism and single-owner state are being preserved for *reproducibility*, not for netcode. Do not add multiplayer scaffolding. A deterministic core does not owe multiplayer anything. |
| **Mods / UGC platform** | A modding surface is a support and security commitment a two-person team cannot carry at launch. | v1.x+ | Data-driven content (dishes, staff as records) keeps a *future* mod path open at zero cost today. Do not build a mod API, loader, or sandbox now. |
| **Steam integration** | Storefront/SDK work belongs with the commercial cut, not the sim lab. | M3 (commercial cut) | Core has no platform dependencies; Steam SDK lives in the shell/presentation layer only. |
| **Achievements** | Depend on Steam integration and stable milestones; nothing to award in M0. | M3 (with Steam) | Sim already emits milestone/event data an achievement layer can read. No early work. |
| **Cloud saves** | A platform feature layered on the save format; premature before saves are robust. | M3 (robust saves) | Save format is versioned and self-contained; cloud sync is a transport concern layered on top. Keep saves serializable and versioned. |
| **Audio (incl. audio-as-legibility)** | No presentation layer to carry it in M0. **But flagged, not forgotten:** a prior review noted audio can be a *legibility* channel (a service going wrong should be *hearable*), so audio is a design concern for M1, not just polish. | M1 (presentation) | None required in core; the review-flagged "audio as legibility" idea is recorded here so it is not lost. **[OWNER DECISION]** how far to invest. |
| **Procedural / AI-generated content** | Generated dishes/venues/text add unpredictability, tone risk, and support cost with no help to the M0 question; determinism is a core value. | v1.x+, if ever | Data-driven content authoring keeps content curated and reproducible. **[OWNER DECISION]** — do not introduce any LLM/generative dependency into the core without an explicit owner decision. |

---

## Part B — Post-M3 systems (the empire layer)

These are the **M4+ / post-release / v1.x candidate** systems named in the LOCKED facts. They are the *promise* of the core fantasy's "…and then turn that hard-won operating model into a culinary empire," and the top rungs of the career arc (Restaurateur → Group Leader → Legacy Architect). **None is committed.** They are here so the first commercial cut can be built *without foreclosing* them — and without building any of them.

| Feature | Why deferred | Earliest reconsideration | Architectural seam (must NOT be foreclosed) |
| --- | --- | --- | --- |
| **Multi-restaurant (portfolio)** | The whole design bet is *depth before breadth*: one deeply-simulated restaurant must be great before a second exists. Shipping the empire first skips the fantasy. | M4+ (post-cut) | A restaurant is a self-contained sim entity with its own state; the core should treat "the restaurant" as an instance, not a global singleton, so a portfolio can later hold several. Do NOT build portfolio management now — just avoid singletons that assume exactly one. |
| **Corporate layer** | Group-level finance, HR, and brand only have meaning across multiple venues; nothing to manage yet. | M4+ (post-cut) | Per-restaurant finances roll up cleanly; keep financial records attributable to a restaurant instance so a corporate aggregate is a sum, not a rewrite. |
| **Franchising** | Licensing your operating model to others is Legacy-Architect scope; requires the operating model to first be a *transferable object*, which the cut does not yet produce. | Post-release / v1.x | The "operating model" (menu + staffing template + layout) is data; if it stays data, it can later be packaged as a franchise template. No early franchise system. |
| **Acquisitions** | Buying existing venues presupposes competitors and a market of restaurants — both deferred. | Post-release / v1.x | Depends on the multi-restaurant and competitor seams above; nothing additional needed now. |
| **International expansion** | New regions imply new markets, cuisines, regulations, currencies, and localization — a large content and systems surface for post-release. | Post-release / v1.x | Location/market parameters (demand profile, cost basis) are already inputs on a restaurant; a region is just a parameter set. Do not hardcode a single locale's economics into sim math. |
| **Delivery** | Delivery reshapes demand, service, and kitchen load; a distinct mode better added once the dine-in machine is proven. | Post-release / v1.x | Demand and service are modeled as channels the kitchen serves; keep "the guest experience" abstract enough that a delivery channel could later draw on the same kitchen. No delivery code now. |
| **Food trucks** | A different venue archetype with different constraints (mobility, tiny footprint); additive content, not foundational. | Post-release / v1.x | A food truck is another restaurant-instance archetype with different capacity/layout parameters. The restaurant-as-instance seam covers it. No early work. |
| **Celebrity chef** | A late-fantasy fame/persona system (your name as brand, reputation across venues) belonging to Legacy-Architect scope. | Post-release / v1.x | Reputation/identity signals already emitted per restaurant; a personal-brand layer later aggregates them. Keep reputation data structured. |

---

## The seam discipline, restated

For every row above, "architectural seam (must NOT be foreclosed)" means exactly this and nothing more:

- **Do** keep the core data-driven, instance-based, headless, and free of platform/engine/display coupling. That costs us nothing today and keeps every door open.
- **Do NOT** build the deferred feature, stub it, add a flag for it, abstract "for" it, or leave a TODO for it. Those are furniture in the doorway. They are the exact scope creep this document exists to stop.

If honoring a seam would require real work *now*, it is no longer a free seam — stop and raise it as an **[OWNER DECISION]**, because you have found a place where a deferral and the architecture genuinely trade off, and that tradeoff is the owners' call, not an agent's.

---

**Cross-references:**
- [PRODUCT-VISION.md](../product/PRODUCT-VISION.md) — the core fantasy, spine, career arc, and "what this is NOT"
- [MASTER-PLAN.md](../MASTER-PLAN.md) — milestone definitions M0–M3+
- [FIRST-COMMERCIAL-CUT.md](../commercial/FIRST-COMMERCIAL-CUT.md) — the M3 release line these deferrals sit outside of
