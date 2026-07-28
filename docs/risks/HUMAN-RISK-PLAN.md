# Human Risk Plan — Sustaining a 1–2 Person Multi-Year Build ("Mise")

*Purpose: the operating discipline that keeps two non-expert creators (Howard and Aaron), directing AI coding agents, still building — and still willing to build — years from now. The most likely cause of death for this project is a person, not a subsystem. This plan defends the people.*

**Status:** Living plan. Paired with the human/commercial rows in `RISK-REGISTER.md` (H1–H5, C1–C5). Reviewed at every quarterly gate. **Only M0 is authorized for implementation** — everything here about M1+ is a durability practice, not a build order.

---

## Why this document exists

An accepted review finding was blunt: the original plan had **zero team/human/commercial risks**, and its scope was **unrealistic for a two-person team** with no total effort estimate and no MVP cut line. A funded studio survives a burned-out founder by hiring around them. We cannot. If one of two people quits, loses interest, runs out of hours, or the two of us deadlock and stop talking, the project ends — no matter how clean the determinism harness is.

So the discipline below treats **energy, agreement, time, and motivation as project resources** to be budgeted and protected as deliberately as we budget engineering effort.

---

## 1. Milestone timeboxes with hard stops

Every milestone gets a **timebox** — a calendar budget agreed before work starts — and a **hard stop** at the end of it.

- The timebox is a decision, not a deadline to beat. Its job is to force a scope conversation, not to induce a crunch.
- At the hard stop we **cut scope, not the stop**. If M0 isn't done when its timebox ends, we ship less of M0 — we do not silently extend and burn a weekend to "just finish."
- Overruns are a *signal*, tracked against the coarse total-effort estimate (see §7). An overrun >30% is an early signal for funding/time exhaustion (Register H3).
- Sequence hard-frozen by the contract: **M0 → M1 → M2 → M3 = first commercial cut.** M4+ (multiple restaurants, delegation, corporate layer, living-city competition, campaign, franchising, acquisitions, international, multiplayer, UGC, delivery empire, food trucks, celebrity-chef) are **deferred, post-release/v1.x candidates only** and are not built now. **Only M0 is authorized today.**

---

## 2. Scheduled breaks (protected, not optional)

Breaks are on the calendar *before* the work is, and they are the first thing defended, not the first thing cut.

- **A break follows every milestone gate.** Shipping a gate earns a real, work-free pause — not "a day off then straight into M1."
- **Breaks are protected.** Skipping a scheduled break, or cutting it short, is an explicit **burnout early signal** (Register H1) and gets raised at the next check-in.
- Between gates, a sustainable weekly cadence beats sprints. **Three consecutive project weekends by one owner** is a signal, not a badge.
- "I'll rest after launch" is a failure mode for a multi-year build — there is no after-launch for years. Rest is scheduled *through* the build.

---

## 3. Shippable / playable at every gate

Every gate must end with something that **runs and can be played or shown** — not a branch of half-wired infrastructure.

- The definition of done for each gate includes a **playable/showable artifact**: a build a friendly outsider could sit down with, even if narrow.
- This does double duty: it de-risks the product (we always have a real thing) *and* protects motivation (effort visibly becomes a game, not a backlog). See §8.
- Infrastructure-only gates are allowed but **must be immediately followed by a visible-payoff gate** (see §8). We never stack two invisible gates.
- Saves, determinism, and the ability to *play the current build* are treated as always-green: a gate that leaves the build unplayable is not done.

---

## 4. Visible scope cuts

When we cut, we cut **out loud and in writing**. A silent cut is a gap nobody can find later (per `CLAUDE.md`).

- Every de-scope is recorded: what was cut, why, and where it went (deferred to a named later milestone, or cancelled outright).
- Cutting is celebrated, not mourned. In a two-person build, **the ability to cut is the primary survival skill.**
- Cuts feed the register: content-explosion (P5), over-simulation (P4), and scope-creep (P9) mitigations all resolve through *visible* cuts.
- The deferred M4+ list is itself the largest standing scope cut. It stays cut until the first commercial cut has shipped and been reviewed.

---

## 5. No guilt-driven scope expansion

Scope grows only from a decision, never from guilt, comparison, or "it's cheap to add because the AI can do it."

- **Guilt is not a spec.** "We should probably also…", "a real game would have…", "since we're already in there…" are banned as reasons to add scope. New scope requires an explicit decision against the contract and the cut line.
- Because AI agents make adding code *cheap*, this rule is load-bearing: cheap-to-add is not the same as cheap-to-own. Every added system must be one an owner can explain and review (Register P9). If neither owner can explain it, it doesn't ship.
- Comparison to bigger, funded games is not a scope input. We are building *one distinctive restaurant done deeply*, not feature-parity with a studio.

---

## 6. Named product-owner-per-domain + founder-deadlock tiebreak

Two founders with equal say and no tiebreak is a deadlock generator (Register H2). We resolve it structurally, and we resolve it *before* the first hard fight.

**Domains** — each domain has **one named owner with final say in that domain.** The other founder advises, argues, and is heard, but does not hold a veto inside the other's domain.

| Domain | Proposed owner | Notes |
|--------|----------------|-------|
| Design / core fantasy / "the menu is the strategy" / player-facing feel | `[OWNER DECISION]` (proposed: Howard) | Product-fun, legibility, content identity. |
| Engineering / determinism / saves / architecture / agent direction | `[OWNER DECISION]` (proposed: Aaron) | Technical soundness, build/release, scope-vs-effort reality. |
| Commercial / go-to-market / store page / pricing / wishlist | `[OWNER DECISION]` (proposed: Howard) | Steam page, Next Fest, EA plan, pricing (see `docs/commercial/`). |

> The domain owners above are **proposed defaults, not locked.** The owners confirm or reassign them at the first governance review.

**Tiebreak procedure for founder deadlock** — when the founders disagree and cannot converge:

1. **Locate the domain.** The decision belongs to whichever domain it most affects. **That domain's named owner has final design authority for that decision.** The disagreement and the ruling are recorded out loud (per `CLAUDE.md`), so the choice is findable later.
2. **Cross-domain / genuinely ambiguous decisions** (it spans design *and* engineering *and* commercial) escalate to a single, pre-agreed **project tiebreaker**:

   > ### [OWNER DECISION] — Who has final design authority when the owners disagree?
   >
   > This must be answered *now, while calm*, not during the fight. Pick one and write the name in:
   >
   > - **Option A — Single project tiebreaker.** One named founder (e.g. Howard, as design/product lead for a game whose spine is "the menu is the strategy") holds the final call on any cross-domain deadlock. Fast, unambiguous; concentrates authority.
   > - **Option B — Domain-owner-wins, always.** There is no project-level tiebreaker; every decision is forced into a domain and the domain owner rules. Requires that domains are drawn cleanly enough that nothing is truly cross-domain.
   > - **Option C — Cool-off then coin.** 48-hour cool-off; if still deadlocked, the contested feature is **deferred/cut** rather than forced (deadlock defaults to *less* scope, which is usually the safe direction for a two-person team).
   >
   > **Chosen rule: ______________________  Decided by: Howard & Aaron on: __________**

3. **Deadlock defaults to defer.** Until the rule above is chosen and written, any deadlock that blocks work for a full gate resolves by **deferring the contested feature** and shipping without it (Register H2 trigger). A shipped smaller thing beats a stalled bigger one.
4. **Chronic deadlock is a stop-level signal.** If deadlocks recur across multiple reviews despite the procedure, that is a governance failure — we pause and renegotiate roles rather than grind against each other.

---

## 7. Total effort estimate & the MVP cut line

The original plan had **no total effort estimate and no MVP cut line** — both are now required standing artifacts.

- Maintain a **coarse total-effort estimate** for M0 → M3 (the first commercial cut), in owner-hours, updated each gate with actuals. It is allowed to be rough; it is not allowed to be absent.
- The estimate is checked against each owner's *actually available* weekly hours. If real life reduces those hours, we **re-plan the calendar, not the sleep schedule.**
- The **MVP cut line is fixed: everything through M3.** Anything past M3 is deferred by default. The cut line is what the effort estimate is measured against.
- Effort overrun >30% with no cut, or available hours dropping for a month with no re-plan, are the funding/time-exhaustion signals (Register H3).

---

## 8. Motivation is protected by visible player-facing proofs

**Motivation is defended with things you can play, not only with infrastructure that works.** This is a rule, not a nicety (Register H4).

- Every gate must produce a **player-facing proof**: something an owner (or a friendly outsider) can *play for fun*, not just test. Two consecutive gates with no player-facing proof triggers a rewrite of the next gate's definition of done (Register H4 trigger).
- **Alternate the rhythm:** a hard-systems/infrastructure gate is always followed by a visible-payoff gate. We never let the project become months of plumbing with no game to look at.
- Owners should periodically **play their own build for the fun of it.** If neither owner has done so in a month, that's a motivation early signal.
- Show the build to a friendly outsider on a regular cadence. Watching someone enjoy (or not enjoy) it is worth more motivation than any green test suite. It also doubles as the fun/desire check the M0 bar was missing (Register C2).
- "We'll make it fun later" is a banned phrase in planning. Fun is proven continuously or it isn't real.

---

## 9. Quarterly continue / rewrite / stop review

Every quarter, the owners hold an explicit **continue / rewrite / stop** review. Three honest outcomes are all legitimate — including stop.

**Agenda:**

1. **Walk `RISK-REGISTER.md`.** For each row, mark the early signal *not observed / watch / triggered.* Any triggered row gets its pre-agreed action executed — no fresh debate.
2. **Human check first.** Burnout (H1), deadlock (H2), time/funding (H3), motivation (H4), bus-factor (H5). Ask out loud: *Are we still enjoying this? Are we still rested? Are we still agreeing? Do we still have the hours?*
3. **Effort reality (§7).** Actuals vs. estimate vs. available hours. Re-plan if reality moved.
4. **Player-facing proof (§8).** What can we actually play this quarter that we couldn't last quarter? If nothing — that's a finding.
5. **Verdict, written down:**
   - **Continue** — signals green, keep the plan.
   - **Rewrite** — a signal triggered; change scope, sequence, roles, or the plan. Cut visibly (§4).
   - **Stop** — the honest answer is that the project should pause or end. **Choosing to stop a project that is hurting its makers is a success of this plan, not a failure.** A clean stop with the makers intact beats a death march.

The review is short, honest, and outcome-first. Its output is a dated decision recorded alongside the register.

---

## 10. The short version (pin this)

- **Timebox every milestone; cut scope, never the hard stop.**
- **Breaks are scheduled and protected. Skipping one is a red flag.**
- **Every gate ships something playable. Two invisible gates in a row is not allowed.**
- **Cut out loud, in writing. Never expand scope out of guilt or because the AI made it cheap.**
- **Each domain has one owner with final say. The cross-domain tiebreak rule is [OWNER DECISION] — answer it while calm.**
- **Keep a rough total-effort estimate against a fixed MVP cut line (through M3).**
- **Protect motivation with things you can play, not just infrastructure that works.**
- **Review continue/rewrite/stop every quarter. Stopping intact is a win.**
- **Only M0 is authorized to build. Everything M4+ stays deferred until the first commercial cut ships.**

---

*Related: `RISK-REGISTER.md` (rows H1–H5 human, C1–C5 commercial), `docs/commercial/` (go-to-market, wishlist, pricing), and the build contract as source of truth per `CLAUDE.md`.*
