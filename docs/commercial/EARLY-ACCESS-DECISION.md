# Early Access vs Premium 1.0 — Decision Brief — "Mise" (working codename)

**Purpose:** A structured comparison of Premium-1.0 vs Early-Access as the launch model for the first commercial cut, with a provisional recommendation and a de-locked decision trigger.

**Status:** DRAFT. **This is an [OWNER DECISION]** (Howard + Aaron), kept **de-locked pending platform answers**. Only **M0** is authorized for implementation; nothing here authorizes building the launch build.

> Labeling: **[VERIFIED]** · **[ASSUMPTION]** · **[OPEN QUESTION]** · **[OWNER DECISION]**.
> First commercial cut = **everything through Milestone M3** (one deeply-simulated restaurant with identity, persistent staff/finances, progression, critics, robust saves, enough content for repeat play). M4+ is deferred / not committed.

---

## 1. The two models in one line

- **Premium 1.0:** ship the through-M3 build *finished* at full price; one clean review moment.
- **Early Access:** ship a smaller-but-complete deterministic slice into EA and grow it in public toward the through-M3 target.

---

## 2. Structured comparison

| Axis | Premium 1.0 | Early Access |
|---|---|---|
| **Cash flow** | No revenue until launch; longest runway required. | **Early revenue** during development — real for this genre (Chef, Big Ambitions, Recipe for Disaster all EA). **[VERIFIED]** genre-default. |
| **Community / review flywheel** | One review moment; sentiment set at 1.0 and hard to move. | **Community shapes design**; reviews compound — *if* cadence holds. Risk: premature **"Mixed"** (Recipe for Disaster 69%). **[VERIFIED]** |
| **Scope-forgiveness** | Low — must be "done" and polished on day one. | **High** — EA norms tolerate a growing slice, provided each release is coherent. |
| **Fit with a 1–2 person cadence** | Fits a team that would rather ship *done* once than run a public live cadence. | Demands a **sustained public update rhythm** (dev posts every 2–4 weeks). **Cadence risk is the top human risk** for two people. **[ASSUMPTION]** |
| **First-review risk** | One shot; a weak launch build is punishing. | Spread over time; early adopters are more forgiving, but the EA score still anchors. |
| **Discoverability** | Single spike; must maximize wishlists pre-launch. | Two moments (EA launch + 1.0), each a visibility event. |
| **Refund exposure** | Standard. | Standard, but EA expectations can raise refund risk if the slice feels thin. **[ASSUMPTION]** |

---

## 3. Architecture fit — why EA is technically natural here

The engine is a **C#/.NET engine-agnostic deterministic simulation core**, built as **modular systems** with a pure `(state, actions) => state` shape. That has a direct commercial consequence:

- Systems can ship as **coherent, independently-testable modules** — a menu module, a staffing module, a critics module — each with reproducible behavior thanks to determinism and seeded RNG.
- A **staged EA rollout** maps cleanly onto that modularity: each EA update is "we turned on the next verified module," not "we destabilized the whole game."
- Deterministic saves make EA less scary: player saves and bug repros are reproducible across updates.

**[ASSUMPTION]** This makes EA *lower-risk* for us than for a team with an entangled codebase — the architecture already thinks in stages.

---

## 4. Provisional recommendation

**Provisional lean: enter via Early Access at $19.99, staged by module, ONLY if the pre-launch gates are cleared — otherwise ship Premium 1.0.**

Rationale:
- The genre's successful path is EA. **[VERIFIED]**
- Our architecture suits staged rollout. **[ASSUMPTION]**
- Early cash flow de-risks the *cash* cost categories (art/audio/legal) that dominate our budget.

**But** this lean **flips to Premium 1.0** if either is true:
1. We cannot commit to a sustained public update cadence (honest two-person capacity check), **or**
2. The through-M3 build is close enough to done that EA adds cadence burden without adding runway.

**This is not a decision. It is a lean pending the triggers below.**

---

## 5. Decision trigger & timing (de-locked)

The model choice is made at the **EA-vs-premium decision gate** in `docs/product/GO-TO-MARKET.md` (step 7) — **after** the public demo and Next Fest have produced real wishlist and sentiment data, and **after** platform answers are in.

**Inputs required before the gate can be decided (all currently [OPEN QUESTION]):**

| Input | Why it gates the decision |
|---|---|
| Post-demo / Next Fest wishlist level vs the `[PROVISIONAL — research]` target | Tells us if a Premium spike is even viable. |
| Playtest sentiment: did M0/demo clear the **fun** bar (not just comprehension)? | A weak slice must not enter EA (Recipe-for-Disaster failure mode). |
| Honest two-person **cadence commitment** | The single biggest EA risk. |
| Real cost budget → runway | If runway is short, EA cash flow may be necessary. |
| Steam Deck / controller answer | Affects launch readiness and which model can ship when. |

**Timing:** do **not** lock the model until these are answered. Premature locking is exactly the kind of silently-filled gap the project rules forbid.

**[OWNER DECISION]** Howard + Aaron own this gate. Kept de-locked.

---

## 6. Failure modes to watch either way

- **EA cadence collapse** → "Mixed" score → inverted flywheel. (Watch: can we truly post every 2–4 weeks?)
- **Premium under-delivery** → one bad review moment with no recovery.
- **Discoverability failure** (shared by both) → not enough wishlists for either model to matter; see the named failure condition in GO-TO-MARKET.

---

**Sources:** [Chef: A Restaurant Tycoon on Steam](https://store.steampowered.com/app/886900/Chef_A_Restaurant_Tycoon_Game/) · [Big Ambitions on Steam](https://store.steampowered.com/app/1331550/Big_Ambitions/) · [Recipe for Disaster on Steam](https://store.steampowered.com/app/1492360/Recipe_for_Disaster/) · [PlateUp! on Steam](https://store.steampowered.com/app/1599600/PlateUp/)
