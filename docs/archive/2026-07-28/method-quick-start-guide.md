# Quick-Start Guide

## Build Your Next Game Faster — the method, compressed into do-this-then-that

This is the whole method as a checklist. If you've read the full handbook, this is your
field card. If you haven't, this still stands on its own — but read the one callout below,
because everything here is just that sentence, unpacked into steps.

> **The central rule:** Build the cheapest complete experience that can disprove your idea,
> let a real person use it, correct only what prevents an honest verdict, and integrate it
> only after the main game is ready to consume it.

A few words you'll see, defined once:
- **gray-box / blockout** = the game built from rough placeholder shapes (boxes, capsules,
  flat colors) instead of art.
- **deterministic** = same inputs always produce the same result (no hidden randomness, no
  reliance on the clock); **seeded random** = randomness you can reproduce because it starts
  from a number (a "seed") you control.
- **source of truth** = the ONE place a piece of data lives that everything else reads from.
- **fps** = frames per second — how many times a second the game redraws; higher is smoother.

Work top to bottom. Don't skip a step because it "looks obvious" — the obvious steps are the
ones people skip and pay for later.

---

## Step 0 — Write your one product question (15 minutes)

Turn the idea into a single testable question with a clear pass and a clear fail.

- **Weak** (unfalsifiable, no stop): "Can I build a football-management game?"
- **Strong** (testable, has a pass/fail): "Can a player make a meaningful roster decision
  in under two minutes while understanding its short- and long-term consequences?"

Fill this in before you write any code:

```
FANTASY (what the player gets to feel they are): ________________
CORE ACTION (the verb they do most):             ________________
CORE DECISION (the interesting choice):          ________________
INTENDED EMOTION:                                ________________
BIGGEST UNCERTAINTY (what you're unsure works):  ________________
MOST EXPENSIVE-TO-REVERSE ASSUMPTION:            ________________
CHEAPEST TEST THAT COULD DISPROVE IT:            ________________
PASS CONDITION (a real person does/feels ___):   ________________
FAIL CONDITION (an honest "no" looks like ___):  ________________
```

If you can't write a fail condition, you don't have a question yet. A failed experiment is
fine. A misleading success is the expensive one.

---

## Step 1 — Pick the cheapest valid prototype form (10 minutes)

Choose the *least* machinery that can still answer the question. In rough order of cost:
paper → spreadsheet → text sim → mocked UI → gray-box in an engine → network harness.

Then choose *where the code lives* by how much it could hurt your real project:
- **No real project yet, or zero integration risk** → just a new folder/repo. Isolation is
  overkill; don't over-engineer.
- **You have a real game and this could contaminate it** → a **standalone repo** (a fully
  separate copy with no link back). This is the safest, and it's what a risky visual or
  systems spike wants.
- **In between** → a **branch** (a parallel copy inside the same repo) or a **worktree** (a
  second working folder off the same repo). Cheaper isolation, but you must not let
  prototype code leak into the real project.

Rule of thumb: the more a prototype could poison the real game, the more separate it lives.

---

## Step 2 — Write the prototype brief BEFORE building (20 minutes)

Copy this, fill every line. The non-goals matter as much as the goals — they're what stop a
one-day probe from becoming a one-month project.

```
THE PROTOTYPE BRIEF
 1  PRODUCT QUESTION      — the one falsifiable question from Step 0.
 2  TARGET PLAYER REACTION — the specific reaction that means "yes."
 3  AUTHORIZED SCOPE       — the smallest set of things you WILL build.
 4  EXPLICIT NON-GOALS     — what you will NOT build (list it, out loud).
 5  TIMEBOX                — hours/days; when you stop regardless.
 6  REQUIRED SYSTEMS       — the minimum systems the loop needs to exist.
 7  PLACEHOLDER POLICY     — what stays fake (art, audio, data, AI).
 8  EVIDENCE REQUIRED      — what you must SHOW (recording, screenshot, playtest).
 9  PASS CRITERIA          — the observation that = proceed.
10  STOP CONDITIONS        — the observations that = stop / defer / rewrite.
11  REPOSITORY BOUNDARY    — where it lives; how it structurally can't hurt the real game.
12  OWNER DECISION REQUIRED — the one call you (the owner) will make at the end.
```

Scope-creep to refuse in item 4: inventory before movement is fun; multiplayer progression
before the netcode is stable; fifty cards before three cards make a real decision; final
character art before close-up characters are proven; a whole city before one block shows
cause and effect.

---

## Step 3 — Build a COMPLETE gray-box loop (the main work)

"Complete" means the whole loop runs end to end — ugly, but nothing missing. Boxes and
capsules only. Get the boring version playable before you draw a single nice-looking thing. If
a boxes-and-capsules version isn't a *little* bit fun, prettier art won't save it — it will
just cost you a month first.

Find your genre's smallest complete loop and build exactly that:

- **Action:** a character + one threat + input→feedback at a smooth frame rate.
- **Simulation/Management:** one resource → decision → a consequence you can read.
- **Strategy:** one real decision with a real counter (not one obvious best move).
- **Sports/Roster:** evaluate → sign → field → result, with a tiny roster.
- **RPG:** one build choice → one fight → one payoff.
- **Narrative:** one branch a fresh player actually notices the consequence of.
- **Racing:** one stretch of track + a handling model.
- **Multiplayer:** two players + one authoritative host + one contested moment.
- **Mobile/Touch:** one core interaction sized for thumbs on a real phone.
- **Roguelike:** one seeded run → a few rooms → death + a little meta.
- **Puzzle:** one rule set + three handmade puzzles.
- **Card/Deckbuilder:** a small deck + a few turns.
- **City-builder:** one build → simulate → feedback tick.
- **Social-deduction:** one round of hidden roles.
- **Tactics:** one small-grid skirmish you can read and plan two moves ahead in.

The gray-box ingredient checklist — every box ticked, or the loop isn't complete:

```
[ ] Input               — the player can act.
[ ] Feedback            — the game visibly responds.
[ ] State change        — something in the world actually changes.
[ ] Failure             — you can lose / be wrong / hit a wall.
[ ] Reset               — you can start over cleanly.
[ ] Navigation          — you can get from one part to another.
[ ] Camera / viewport   — the player can see what they need to.
[ ] Scale               — objects are the right size relative to each other.
[ ] Collision           — things block or don't, on purpose, and it's checked.
[ ] Readability         — a stranger can tell what's happening.
[ ] Deterministic fixture — a fixed, reproducible test scene (seeded, no clock).
[ ] Performance instrument — a way to measure speed/memory while it runs.
```

Keep the game rules separate from how it looks. The renderer/UI owns no truth: game state
decides what's real, presentation just draws it. That makes swapping the look-and-feel cheap
later, and lets you reuse the *shape* of that boundary in another project — but verify the
actual data each side expects really matches; don't assume two renderers are interchangeable
just because they share a pattern.

---

## Step 4 — Lock scale, camera, input, interaction — and check on the real device

Do this early, in gray-box, not after art. These are the settings that are miserable to
change once art depends on them.

**The mandatory scale-reference test:** put a known-size reference (a human-height marker)
next to every new object class — character, vehicle, building, prop — and look at it on the
actual target hardware, not just your dev machine. On one real 3D prototype, imported
characters rendered about 1.5x too tall and nobody caught it until it was viewed on the real
device. A bounding-box *number* can under-report an oversized rigged mesh; trust the rendered
figure on hardware, not the number.

Prove the camera and input first, then **freeze the camera** and stop touching it. Add these
acceptance checks now, not after art:

```
[ ] Nothing important is hidden behind something else (no occlusion of what matters).
[ ] Text and key objects are readable at real screen density / real phone size.
[ ] Movement is predictable; no motion sickness on a 3D camera.
[ ] Selecting / targeting works; touch targets are reachable one-handed on a phone.
[ ] Controller and mouse both feel right (parity), if you support both.
[ ] Scale is within tolerance for every object class — verified on device.
```

---

## Step 5 — One source of truth for world data (+ make it reproducible)

Put positions, obstacles, spawns, and rules in ONE place that BOTH the game and your checks
read from. Add each thing to that source *the moment it exists* — the day you render a tree,
the tree also exists in the list your movement/routing checker reads.

The classic, preventable waste: the "what's drawn" list and the "what blocks movement" list
drift apart, so props are visible but invisible to your path checks. Link them from the start.
And never move a placed object "by eye" — re-run your check after any move, or you'll silently
break a path.

Use **seeded random** and avoid clock-dependence, so every bug reproduces and you can test
offline. Same seed, same run, every time.

---

## Step 6 — Measure speed on the device you'll actually ship on

A speed number from a fake/software renderer or a beefy dev box is a **floor, not the
verdict.** On one real case the software floor read about 11 fps while the real hardware ran
about 120 fps — more than a 10x gap. If you'd trusted the floor you'd have "fixed" a
problem that didn't exist; if you'd trusted a fast dev box you'd have shipped a slow game.

Instrument from day one, and actually *capture* the numbers you promised — fps, and where it
matters, triangles / draw calls / memory. Don't leave a "we'll measure performance" checkbox
unchecked. Record it or cut the promise. Then protect your headroom instead of spending it all
on the prototype.

---

## Step 7 — Run the first player test on the real device (do NOT coach)

Get one real person who isn't you. Hand them the gray-box on the target device. Watch. Don't
explain, don't rescue, don't lead. The developer loving it is not evidence.

```
THE FIRST PLAYER TEST — 8 questions, asked AFTER they play
1  What did you think you were supposed to do?
2  What did you actually do?
3  What felt satisfying?
4  What felt confusing?
5  What did you expect to happen?
6  What surprised you?
7  Did you want to try again?
8  Was anything stopping you from giving an honest verdict?
```

Separate the layers in your head: technical success (it ran) ≠ usability (they could operate
it) ≠ comprehension (they understood it) ≠ fun ≠ emotional value ≠ replay (they wanted another
go). You need the later ones, not just "it ran."

---

## Step 8 — Two-stage review gate, then STOP

Two different kinds of eyes:
1. **An outside reviewer** (someone who did NOT build it) checks correctness, isolation, and
   determinism. Scale the depth to the risk.
2. **You (the owner), or a real player, on the real device** check feel, readability, and
   speed. A green outside review alone does not close the gate; the on-device verdict does.

Use a clean verdict vocabulary:

```
FAIL              — the question answered "no," or it's broken.
CONDITIONAL-PASS  — promising, but a behavior fix is required before continuing.
PASS-WITH-NOTES   — good; only cosmetic/doc notes remain.
PASS              — proceed.
```

Then: **one bounded fix pass, and stop.** Freeze what's proven and iterate behind it. Write
deferrals into a backlog — do NOT quietly start building them; a silently filled gap is a gap
nobody can find later. Know the three exits: **defer** (park it, written down), **rewrite** (the
approach was wrong, redo it small), **abandon** (the question answered "no" — a win; you learned
it cheap).

Tell the two cost types apart. **Normal defects** — flickering overlapping surfaces, something
vanishing at a bad camera angle, an art-integration bug — are expected discovery cost; fix them
as you go. **Preventable waste** — redoing work because two lists drifted, chasing a moving
target with a brittle check, catching a scale error too late — is what this method exists to
stop. Don't lump them together.

---

## Step 9 — Integrate only when the main game is ready to consume it

The last clause of the central rule. A proven prototype is proof, not a shipped feature. Wire
it into the real game only when the real game actually has a place for it — not the moment the
prototype turns green.

If you guard the real project against contamination, do it **structurally** — check that no
prototype paths or imports have leaked into the real game's files — not by memorizing an exact
commit number of a repo that keeps moving. A moving target makes a pinned number stale
instantly and gives you false alarms.

---

## If you're using AI coding agents (you probably are)

Three roles: the **Builder** agent, an **independent Reviewer** agent, and **you** as owner on
the real device. Give the Builder the same 12-item brief above plus a hard **do-not-build**
list, and make it *show you it working* — a recording, a screenshot, a playtest. "The tests
pass" is not proof it plays right; after any "done," ask "did that actually work?" and re-check
the claim yourself.

For bigger jobs, fan out: several agents gather evidence → you lock the decisions → several
agents build in parallel → one agent checks it all for consistency. Keep a short handoff note
(a CURRENT-STATE + NEXT-ACTION file) so a fresh session re-checks reality first — any commit
hash written in a doc is a timestamp, not a contract.

---

## What "faster" actually means

Faster is **learning sooner and wasting less** — not skipping steps. A focused, well-scoped
visual proof was once done in about one continuous ~5-hour session: proof a tight question can
be answered fast. What made it fast was front-loading scale and the world-data model plus a
light structural isolation guard. What you must NOT skip: the complete gray-box loop, a
real-player test on the real device, and a quick "can we even get the make-or-break content?"
check before any big art push. Be honest that hero close-up art and real integration are
separate, larger costs — a cheap blocky placeholder character is fine for background and crowds,
but a hero close-up needs a genuinely higher-fidelity pipeline you prove later, on its own.

---

## The one-screen day-one standards checklist

Pin this where you can see it:

```
DAY-ONE STANDARDS
[ ] One falsifiable product question, with a written FAIL condition.
[ ] Prototype form = the cheapest that can answer it.
[ ] Repository boundary chosen; isolation matched to real risk.
[ ] The 12-item brief written, non-goals included, BEFORE any code.
[ ] Gray-box loop is COMPLETE (all ingredients ticked) before any art.
[ ] Game rules separated from presentation; renderer owns no truth.
[ ] Scale reference beside every object class — checked ON THE DEVICE.
[ ] Camera + input proven, then camera FROZEN.
[ ] ONE source of truth for world data; drawn == blocking; seeded RNG; no clock.
[ ] Performance instrumented from day one; numbers CAPTURED on the real device.
[ ] First player test done on the real device; you watched, didn't coach.
[ ] Two-stage gate; ONE bounded fix pass; deferrals written down, not built.
[ ] Integrate only when the main game is ready to consume it.
```
