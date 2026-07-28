# M0 Moderator Test Script

**Purpose:** The exact protocol a moderator follows for an M0 playtest session — how to introduce the build (without coaching), what to observe, what to ask afterward, and how to score whether M0 is actually *fun*.

**Status:** DRAFT — planning/protocol only. Only **M0** is authorized for implementation. This script governs how we test M0; it does not authorize building anything beyond it.

---

## 0. The one rule of this session: do not coach

The M0 core product question is:

> *Can menu, pricing, staffing, and capacity decisions create multiple understandable and viable restaurant strategies, with visible consequences that make players want to revise their plan and run another service?*

You cannot answer that question if you tell the player the answer. **The design spine is "the menu is the strategy" — the player must discover that (or fail to), never be told it.**

Therefore:

- **Do NOT** explain the intended strategy, the intended build order, what the menu "should" do, or what a good outcome looks like.
- **Do NOT** rescue the player when they head toward a "wrong" decision. A player walking into a bottleneck is *data*, not a mistake to prevent.
- **Do NOT** answer "am I doing this right?" Deflect: *"There's no right — do what makes sense to you and keep talking."*
- **Only** answer questions about the *interface/mechanics of the terminal* ("how do I enter a number?") — never about *strategy*.

If you catch yourself about to teach, stop. The session is contaminated the moment you coach.

---

## 1. Session setup (moderator checklist)

- [ ] Confirm the tester is **uncoached** (has not read design docs / heard the pitch). If unsure, they are not an M0 core-read tester. See `PLAYTEST-SOURCING.md` §2-3.
- [ ] Confirm **consent** for any recording/telemetry per `CONSENT-AND-DATA.md`. Read the consent blurb aloud; get an explicit yes. **No recording without it.**
- [ ] Build ready: moderated screen-share or hosted terminal (M0 is a CLI build — see sourcing §4). Verify it launches *before* the tester joins.
- [ ] Have the **report template** (§7) open and ready to fill live.
- [ ] Set expectations for time: **[ASSUMPTION]** ~45-60 minutes total.

---

## 2. The only introduction you give

Say this, and essentially nothing more:

> **"Play this and think out loud."**

You may add the minimum logistics only:

> "It's a text/terminal program about running a restaurant. There's no right or wrong way. Say whatever's going through your head as you go — what you're looking at, what you're deciding, what you expected. I'll mostly stay quiet. If something breaks or you can't figure out how to type an answer, ask me — but for anything about *what to do*, just go with your gut."

Then **be quiet and observe.** Prompt to keep them talking only when they go silent: *"What are you thinking right now?"* / *"What did you expect to happen there?"* Never *"why don't you try X?"*

---

## 3. What to record WHILE they play — OBSERVED BEHAVIOR

**Record OBSERVED BEHAVIOR separately from STATED OPINION.** This separation is mandatory. What a player *does* is stronger evidence than what a player *says*, and the two often disagree (accepted finding #4: comprehension is not fun; a player can succeed and still be bored).

Log behavior with rough timestamps. Capture:

- **First decisions** — what do they touch first (menu? pricing? staff? capacity?) and in what order, before any coaching could have happened.
- **Comprehension moments** — where they clearly understood a consequence ("oh, so if I price this high, fewer people order it").
- **Confusion moments** — where they misread a number, couldn't find an action, or drew a wrong causal conclusion.
- **Bottleneck contact** — do they *notice* when their plan hits a wall (e.g., kitchen can't keep up, staffing too thin)? Do they *diagnose* it?
- **Revision** — after seeing results, do they *change their plan* and run another service? (This is the M0 question in behavioral form.)
- **Unprompted reactions** — leaning in, laughing, groaning, "ooh," "ugh," going quiet-and-focused vs. quiet-and-checked-out.

---

## 4. Fun and affect observation rubric

**This is the part of M0 the old plan missed (accepted finding #4).** M0's bar was comprehension + replay, but never *fun*. A build can be fully understandable and fully replayable and still be a **chore**. We are watching for genuine affect. Score each signal as **Present / Weak / Absent** from *observed behavior*, not from the exit survey.

| Signal | What it looks like | Present / Weak / Absent |
|---|---|---|
| **Leaning in** | Body/voice engages; posture forward; faster, focused input | |
| **Unprompted reaction to results** | Spontaneous "ooh / ugh / yes / no" when a service resolves — not solicited | |
| **Satisfaction after diagnosing a bottleneck** | Visible "aha" + pleasure when they figure out *why* the plan stalled | |
| **Frustration aimed at their own plan, not the interface** | "*I* under-staffed," not "this UI is broken" — frustration at the *problem*, which is good; frustration at the *tool*, which is a defect | |
| **Desire to retry** | Wants to run another service / start over with a new plan *before* we ask | |
| **Experimentation** | Deliberately varies a lever to see what happens; tests a hypothesis | |
| **Ownership language** | "*my* menu," "*my* mistake," "I should try…," "next time *I'll*…" — they've adopted the restaurant as theirs | |

**Interpretation:**

- Multiple signals **Present**, and frustration aimed at *their own plan* → M0 is doing its job: the systems are legible enough to own and interesting enough to want to beat.
- Signals **Absent** or frustration aimed at the **interface** → the fun is not landing, or legibility is failing.

**Hard rule — the M0 fail signal:**

> **A player who completes the loop competently but calls it a chore is an M0 FAIL / REWRITE signal, not a pass.**

Comprehension + replay-capability with *no fun* does **not** clear M0. If we see competent, joyless completion, we do not ship the systems as-is — we rewrite. Record this verdict explicitly in the report; do not soften it.

---

## 5. The 12 post-play questions

Ask these *after* play. Keep asking them open — do not lead. Capture answers as **STATED OPINION** (kept separate from the behavior log in §3).

1. **In your own words, what is this game about?** (Did the core fantasy — building one distinctive restaurant as a coherent machine — come through, unprompted?)
2. **What were you trying to do?** (What did they perceive as the goal / win condition?)
3. **What decisions did you feel you were making?** (Do menu / pricing / staffing / capacity register as *decisions*?)
4. **Which of your decisions mattered most, and how could you tell?** (Are consequences *visible* and attributable to a lever?)
5. **When something went wrong or underperformed, did you understand *why*?** (Legibility of failure — the bottleneck read.)
6. **Did you feel like there was more than one viable way to play?** (The "multiple understandable and viable strategies" clause — directly.)
7. **What would you do differently if you ran it again?** (Do they have a *revised plan*? Do they even want a next run?)
8. **Was there a moment you wanted to stop, or a moment you didn't want to stop? When?** (Locates engagement and drop-off in time.)
9. **What was the most satisfying moment? The most frustrating?** (And — was the frustration at *their plan* or at the *tool*?)
10. **Was any number, screen, or result confusing or hard to trust?** (Comprehension defects; audio/legibility gaps.)
11. **Did it feel like *your* restaurant?** (Ownership — pairs with the §4 ownership-language signal.)
12. **Would you play another service right now if I let you? Would you play this again next week?** (Pull-to-replay — immediate *and* durable.)

> **Never** ask leading questions ("Wasn't the menu the key?"). If a question above starts to teach, cut it.

---

## 6. Wrap-up

- Thank them. **Do not** debrief them on the "intended" strategy — they may test a later build, and you'd contaminate them.
- Confirm data handling per `CONSENT-AND-DATA.md` (what you recorded, how long you keep it, how they can withdraw).
- Fill in the report **immediately**, while behavior is fresh, into `docs/playtests/reports/`.

---

## 7. Report template

Copy this into a new file at **`docs/playtests/reports/YYYY-MM-DD-<tester-tag>.md`** (one file per session; `<tester-tag>` is a non-identifying code, not a name — see consent policy).

```markdown
# M0 Playtest Report — <tester-tag>

- **Date:** YYYY-MM-DD
- **Moderator:** <initials>
- **Build / commit:** <M0 build id or git sha>
- **Channel (source):** <friend / discord / subreddit / paid / local — see PLAYTEST-SOURCING.md>
- **Tester fit vs §3 profile:** <strong / medium / weak — and why>
- **Uncoached confirmed:** <yes/no — if no, this is NOT a core-read session>
- **Consent given (recording/telemetry):** <yes/no + what was captured>

## A. OBSERVED BEHAVIOR (what they DID — timestamps)
- First things touched (order):
- Comprehension moments:
- Confusion moments:
- Bottleneck: noticed? diagnosed?
- Revised plan / ran another service?
- Unprompted reactions:

## B. FUN & AFFECT RUBRIC (Present / Weak / Absent — from behavior)
| Signal | Score | Note |
|---|---|---|
| Leaning in | | |
| Unprompted reaction to results | | |
| Satisfaction after diagnosing a bottleneck | | |
| Frustration at own plan (not interface) | | |
| Desire to retry | | |
| Experimentation | | |
| Ownership language | | |

## C. STATED OPINION (the 12 questions — kept separate from A)
1. What is this about:
2. Trying to do:
3. Decisions felt:
4. What mattered / how they could tell:
5. Understood why things went wrong:
6. More than one viable way:
7. Would do differently:
8. Wanted to stop / didn't want to stop:
9. Most satisfying / most frustrating (and at what):
10. Confusing / untrustworthy numbers:
11. Felt like *your* restaurant:
12. Play again now / next week:

## D. VERDICT
- **Core question (multiple viable, legible strategies → want to revise & replay):** <supported / mixed / not supported>
- **FUN check:** <Present / Weak / Absent>
- **⚠️ Chore flag:** <did they complete competently but call it a chore? If yes → M0 FAIL/REWRITE signal>
- **Behavior vs. opinion disagreements:** <note any place what they DID contradicted what they SAID>
- **Top 3 findings:**
- **Recommended action:** <pass systems as-is / tune / rewrite>
```
