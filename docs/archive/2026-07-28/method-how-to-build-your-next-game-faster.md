# How to Build Your Next Game Faster

### A field guide to proving a game is worth building — before you build it

*For the solo creator or the two-person team, leaning hard on AI coding agents, in any genre.*

---

**Who this is for.** You have a game idea. You are not a career engineer. You will do a lot of the work by directing AI coding agents, and you may be building something completely different from whatever the person next to you is building — an action game, a management sim, a card game, a puzzle box, a racing game. You want to move fast without wasting weeks on the wrong thing.

**This is a method, not a promise.** No book makes a game good. What a method can do is help you *learn sooner* — find out whether your idea is worth building while it is still cheap to find out, and stop pouring time into an idea that a five-hour test would have told you to change. "Faster" here never means "skip the hard parts." It means you waste less, you learn earlier, and when something is wrong you find out on day one instead of month three.

Read it in order the first time. After that, jump to the section you need. Every major section ends with a one-line **test** you can actually run and a short **watch out for** list of the ways people trip.

---

## Table of contents

1. [The central rule](#1-the-central-rule)
2. [Turn the idea into one product question](#2-turn-the-idea-into-one-product-question)
3. [Choose the cheapest valid prototype](#3-choose-the-cheapest-valid-prototype)
4. [Define the prototype contract before building](#4-define-the-prototype-contract-before-building)
5. [Build a complete gray-box loop](#5-build-a-complete-gray-box-loop)
6. [Prove player value before art](#6-prove-player-value-before-art)
7. [Lock scale, camera, input, and interaction early](#7-lock-scale-camera-input-and-interaction-early)
8. [Keep game rules separate from presentation](#8-keep-game-rules-separate-from-presentation)
9. [One source of truth for world data (and make it reproducible)](#9-one-source-of-truth-for-world-data-and-make-it-reproducible)
10. [Measure speed on the device you'll ship on](#10-measure-speed-on-the-device-youll-ship-on)
11. [Borrow the background, build the identity](#11-borrow-the-background-build-the-identity)
12. [Review gates, and knowing when to stop](#12-review-gates-and-knowing-when-to-stop)
13. [Directing AI coding agents](#13-directing-ai-coding-agents)
14. [Adapting this to your genre](#14-adapting-this-to-your-genre)
15. [Common ways this goes wrong (and how to catch it early)](#15-common-ways-this-goes-wrong-and-how-to-catch-it-early)
16. [A realistic timeline, and what "faster" means](#16-a-realistic-timeline-and-what-faster-means)
17. [Putting it all together](#17-putting-it-all-together)

Appendices: [A — The prototype brief](#appendix-a--the-prototype-brief-blank-copy-ready) · [B — The first player test](#appendix-b--the-first-player-test-script) · [C — Day-one standards](#appendix-c--day-one-standards-one-screen-checklist) · [D — The other two documents](#appendix-d--the-other-two-documents)

---

## 1. The central rule

Here it is, the whole handbook compressed into one sentence. Everything after this is just unpacking it.

> **Build the cheapest complete experience that can disprove your idea, let a real person use it, correct only what prevents an honest verdict, and integrate it only after the main game is ready to consume it.**

Read it twice. Now let's take it apart clause by clause, because every word is load-bearing.

**"the cheapest complete experience"** — *cheapest*, so you spend the least time and money that still answers the question. *Complete*, so it is a whole loop, not a pretty fragment. A gorgeous menu that leads nowhere teaches you nothing. An ugly, complete thing you can actually play teaches you everything. Cheap and complete pull against each other, and the art of this whole method is finding the point where they meet: the smallest thing that is still *whole*.

**"that can disprove your idea"** — this is the part people skip, and it's the most important. Your prototype has to be able to *fail*. If there is no possible outcome where you look at the result and say "no, this doesn't work," then you haven't built a test, you've built a demo that will always tell you what you wanted to hear. A test that can only pass is theater. Before you start, you must be able to name the result that would make you stop.

**"let a real person use it"** — not you. You already love it; you made it. You know what the buttons do and what you *meant*. A real person, ideally one who has never seen it, is the only instrument that measures whether the thing is understandable and fun. You watch them; you don't rescue them.

**"correct only what prevents an honest verdict"** — when the test surfaces problems, fix *only* the ones that stop you from getting a clean answer. If a player literally can't tell what to do, fix that — you can't get a verdict through the confusion. If a shadow flickers but the game is clearly fun anyway, leave it. One bounded fix pass, then stop. Do not slide into polishing.

**"and integrate it only after the main game is ready to consume it"** — your prototype lives somewhere it cannot hurt your real project. You fold it into the main game *last*, deliberately, once the real game actually has a place to plug it in — not the moment it looks nice. Early integration is how a throwaway experiment quietly becomes load-bearing and then you can't change it.

### The ladder of proof

Not all "does it work?" questions are the same size. There are five rungs, and each one is a genuinely harder claim than the one below it. Name the rung you're testing, and don't claim a higher one than you've earned.

1. **It runs.** Compiles, launches, doesn't crash. The *machine* can tell you this. It proves almost nothing about the game.
2. **It's understandable.** A fresh person, with no coaching, forms the *correct* idea of what to do. Only a first-time player can tell you this.
3. **It's fun.** Someone calls it fun with no "well, if you imagine..." qualifiers attached. A player, on the real device, tells you this.
4. **It scales.** Still readable and still fast when you have real content volume — forty roster spots, not three; a whole city, not one block.
5. **It's production-ready.** You have an *honest* number for what building the whole thing costs.

Rung 1 is nearly free and proves the least. Most prototypes should be aiming at rung 2 or 3. Here's the trap that catches everyone: "the tests pass" is rung 1, and it gets mistaken for a verdict on rungs 2 through 4 constantly. On one real prototype, *every single* problem that mattered — the character that was the wrong size, a surface that flickered when the camera moved, a scene that didn't read the way it was supposed to — was invisible to the automated checks and got caught only by a human looking at the actual screen. A green build is not evidence your game is understandable, fun, or scalable. Those are different rungs with different judges.

### What this handbook helps you avoid

Some pain in game development is *normal*. When you first put real art into a scene, things will flicker, things will vanish at odd camera angles, an imported model will look wrong. That is expected discovery cost — you fix it as you go, and it is not a sign you did anything wrong.

This handbook is not about that. It's about the *preventable* waste — the kind that comes from process, not from the medium:

- Building beautiful art before you knew the game was fun.
- Redoing work because two lists that were supposed to agree quietly drifted apart.
- Catching a basic scale error late, after everything was built around it.
- Guarding your real project against a prototype with a check so brittle it breaks itself.
- Over-documenting something you were going to throw away.
- Assuming a cheap placeholder was production-ready and building on it.

Keep those two categories separate in your head. Flickering when you drop in new art is the cost of doing the work. Redoing a week because you skipped a five-minute check is the thing we're here to prevent.

**The test:** you can state, in one sentence each, your one testable question, the result that would make you stop, and where your prototype lives so it can't hurt your real project.

**Watch out for:**
- A "test" with no possible failing outcome — that's a demo wearing a lab coat.
- Reading "it compiles and runs" as "it's good." That's rung 1 pretending to be rung 3.
- Falling in love with the thing you built and losing the ability to judge it — which is exactly why a real person, not you, gives the verdict.

---

## 2. Turn the idea into one product question

An idea is a feeling. "A game where you run a football club." "A cozy game about tending a garden." Feelings are wonderful and you can't test a feeling. Before you build anything, you have to boil the idea down to *one question you're genuinely unsure of* — one that a small, cheap test could actually answer with a yes or a no.

Not "can I build this?" You almost certainly can, given enough time. The question is whether the thing at the *center* of your idea — the part everything else hangs on — actually delivers the feeling you're chasing. That's what you don't know yet, and that's what's expensive to get wrong.

### The worksheet

Fill in every line before you write a line of code. If you can't answer one, that gap *is* the thing to investigate.

- **The fantasy** — what does the player get to *feel* they are? (A cunning manager. A daring driver. A clever detective.)
- **The core action** — the one thing the player physically does, over and over. (Sign a player. Take a corner. Read a clue.)
- **The core decision** — the interesting choice underneath that action. (Who to sign, and at what cost. When to brake. Which clue to trust.)
- **The intended emotion** — what should the player feel in the moment the core decision lands? (Tension. Mastery. Doubt.)
- **The biggest uncertainty** — the one thing you genuinely don't know will work.
- **The expensive-to-reverse assumption** — the belief that, if it's wrong, forces a rewrite or a re-do of a lot of art.
- **The cheapest test** — the smallest thing that could show you whether that assumption holds.
- **The pass condition** — what a good result looks like, concretely.
- **The fail condition** — what result would honestly make you stop or change direction.

If your pass and fail conditions are the same vague thing ("it feels good"), sharpen them until a stranger could tell them apart by watching someone play.

### Weak vs strong

The single biggest upgrade you can make is turning a weak question into a strong one.

- **Weak:** *"Can I build a football-management game?"* This can't fail. Of course you can build one, eventually. There's no stop condition, nothing to measure, no moment where the answer is "no." It's unfalsifiable — meaning no result could ever prove it wrong.

- **Strong:** *"Can a player make a meaningful roster decision in under two minutes while understanding both its short-term and long-term consequences?"* Now we're talking. You can watch someone try. You can time it. You can ask them what they thought the decision would do and check it against what it actually did. It has a clear pass and a clear fail. It can produce a "no."

The difference: the strong question isolates the *one uncertain, expensive-to-reverse axis* — here, whether the core decision is both quick and legible — and makes it measurable.

### Eight questions, across genres

Yours should sound like these. Each one is falsifiable, cheap to test, and can produce a real "no."

- **Action** — *Is the core movement and combat satisfying at a smooth frame rate?* Judged by a player feeling it, not by a passing test.
- **Simulation / Management** — *Can resource management stay understandable as the system grows more complex?* Judged by whether a fresh player still forms a correct plan when there's more going on.
- **Strategy** — *Does the core decision have a real counter — is it expressive, or is there one obvious best move?* Judged by whether a thoughtful player finds more than one viable line.
- **RPG** — *Does a build choice lead to a fight and a payoff that feel like they're the player's own?* Judged by whether the player takes ownership of how they progressed.
- **Racing** — *Is the handling fun right at the edge of control?* Judged by a player pushing the limit, on real hardware.
- **Narrative** — *Does a branching choice produce a consequence a fresh player actually notices and can name?* Judged by whether they can tell you what their choice changed.
- **Multiplayer** — *Is a contested moment fair and consistent for both players even with lag?* Judged by two people playing against each other, not by one person imagining the second.
- **Card / Deckbuilder** — *Is the deck-building loop expressive, or is it already solved?* Judged by whether a reviewer finds more than one strong way to play.

Notice that not one of these is "build the game." Each isolates a single uncertain thing that would be painful to discover you got wrong.

### Picking a question that can actually STOP

The whole point is a clean decision, so bias toward the question whose failure would cost you the most later. If getting the camera and scale wrong means re-doing a month of art, prove the camera and scale. If the thing that could sink you is that your clever card mechanic is secretly solvable in one obvious line, prove *that* with a handful of cards before you design a hundred.

Say the honesty rule out loud before you start: *a failed experiment is fine; a misleading success is not.* That one sentence is what keeps a prototype honest, because it makes "we proved it doesn't work" a win instead of a failure you're tempted to hide.

**The test:** you can write your product question in one sentence, and next to it a fail condition that a stranger watching a playtest could recognize.

**Watch out for:**
- The "can I build it?" question — always yes, never useful. Ask "is the core *good*?" instead.
- A pass condition you can't distinguish from the fail condition. If both are "it feels fun," you haven't defined either.
- Testing the safe part. If you prove the thing you were already confident about, you've spent time to learn nothing.

---

## 3. Choose the cheapest valid prototype

You have your question. Now: what's the *cheapest thing you can build that can honestly answer it?* Sometimes that's a spreadsheet. Sometimes it's a rough playable scene. The mistake is reaching for the biggest, most impressive form when a smaller one would answer the question just as well — and the opposite mistake, reaching for a form too flimsy to answer it at all.

First, two words you'll see throughout, defined simply:

- **gray-box** (also called a *blockout*) = the game built out of rough placeholder shapes — boxes, capsules, flat colors — instead of real art. It's the playable skeleton before the skin.
- **vertical slice** = one small but *complete* slice of the game: the whole loop working, just tiny and ugly.

### The forms, cheapest to heaviest

- **Paper** — cards, tokens, a hand-drawn grid. Best for turn-based rules, card games, tactics, social-deduction. You can test whether a decision is interesting before a single line of code.
- **Spreadsheet** — for economies and progression curves. Does the resource math create interesting choices, or does one strategy dominate? A spreadsheet answers that in an afternoon.
- **Text simulation** — a program with no graphics that just prints what happens each turn. Perfect for a management or strategy loop where the *numbers and decisions* are the game and the visuals are secondary.
- **Mocked UI** — clickable screens with fake data behind them. Tests whether the *interface* is understandable before you build the systems it controls.
- **Gray-box** — the playable blockout. Boxes and capsules moving around. This is your default for anything where *movement, space, camera, or feel* matter.
- **Engine sandbox** — a throwaway scene inside your game engine to test one mechanic (a grappling hook, a handling model) in isolation.
- **Network harness** — a minimal two-client setup with one authoritative host, for multiplayer. You need this early because "feels fine on my machine" tells you nothing about lag.

Then there's the question of *where the code lives*, which matters as much as the form. From most separate to least:

- **Standalone repo** = a completely separate copy of your code, with no link back to the real project. The prototype physically cannot touch the main game. Safest.
- **Branch** = a parallel line of development inside your real project's repository. Isolated in history, but it shares the project and can be merged in — so it's easier for prototype code to leak into the real thing.
- **Worktree** = a second working folder attached to the same repository, letting you have the main game and the prototype checked out side by side. Convenient; still one repository underneath.
- **In-main prototype** = you just build it right inside the real project. Fastest to start, most dangerous — there's nothing stopping the experiment from tangling into production code.

### A decision table

Match the pressures of your prototype to the form. Read down the left, and let the heaviest pressure win.

| If this is high... | ...lean toward |
|---|---|
| **Visual dependence** (the answer depends on how it *looks*) | gray-box, then real art |
| **Input dependence** (the answer depends on how it *feels* to control) | engine sandbox on the real device |
| **Sim complexity** (the game is mostly numbers and rules) | spreadsheet or text sim |
| **Multiplayer** | network harness with a real authoritative host |
| **Save implications** (you'll test long-term progression) | pick a form that can persist state, and design the save shape early |
| **Existing codebase to protect** | standalone repo or branch, never in-main |
| **Integration risk** (prototype could tangle into production) | standalone repo — maximum isolation |
| **Expected lifespan** (you'll keep iterating on it for weeks) | worktree or branch, so it's maintainable |

### A simple decision tree

1. **Is the game mostly rules and numbers, with visuals secondary?** → Paper or spreadsheet or text sim. Stop; you don't need an engine yet.
2. **Does the answer depend on how it looks or feels to move?** → Gray-box in an engine. If control feel is the whole question, an engine sandbox on the real device.
3. **Is it multiplayer?** → Add a network harness with one authoritative host from the start; lag is not something you bolt on later.
4. **Do you already have a real project this could damage?** → Build it in a standalone repo by default. Drop to a branch or worktree only if you truly need to share code, and even then, keep a clean boundary.
5. **Otherwise** → gray-box in whatever engine you'll ship in.

### When isolation is overkill

If you have no real project yet — this *is* the beginning of your game — then a standalone repo just to "isolate" it from nothing is ceremony. Build in a plain project and move on. Isolation earns its keep specifically when there's an existing, working thing you could break. The rule isn't "always maximally separate"; it's "as separate as the thing you're protecting demands, and no more."

**The test:** you can name your prototype's form and its home, and explain in one sentence why that's the *cheapest* form that can still answer your question.

**Watch out for:**
- Reaching for a 3D engine when a spreadsheet would answer the question — impressive, and a week wasted.
- Building in your real project "just for now," then discovering the prototype has grown roots into production code.
- Under-building: a form so thin it can't actually produce the reaction you need to judge. A paper mockup won't tell you if the driving *feels* good.

---

## 4. Define the prototype contract before building

Before you or an AI agent writes anything, write the *contract* — a short, explicit brief that says what this prototype is, what it is emphatically *not*, and how you'll know it's done. This is the single highest-leverage half-hour in the whole process. It's what keeps a two-day experiment from becoming a two-week one.

The brief matters double when you're directing AI agents, because an agent will happily build anything you leave a door open for. A vague brief doesn't produce a smaller result — it produces a *bigger* one, full of things you never asked for.

### The prototype brief — 12 items

1. **Product question** — the one sentence from Section 2. What are you actually trying to learn?
2. **Target player reaction** — the specific reaction from a real person that would count as success ("a first-timer plans two moves ahead unprompted").
3. **Authorized scope** — exactly what's in bounds to build. A short list.
4. **Explicit non-goals** — what is *deliberately not* being built. (See below — this list is as important as the scope.)
5. **Timebox** — how long you're giving this. A real limit, in hours or days, not "until it's done."
6. **Required systems** — the minimum machinery the prototype genuinely needs to answer the question.
7. **Placeholder policy** — what is allowed to stay fake. Which parts are boxes-and-capsules, which are stub data, which don't exist at all.
8. **Evidence required** — what proof you'll produce. A recording of a playtest. A screenshot on the real device. A captured performance number. Name it now so you can't hand-wave it later.
9. **Pass criteria** — what result means "yes."
10. **Stop conditions** — what result means "stop" — either because you got a clear "no," or because you've hit the timebox, or because the question turned out to be unanswerable this way.
11. **Repository boundary** — where it lives and, concretely, how it *cannot* hurt the real project.
12. **Owner decision required** — the specific decision you (or whoever owns the project) will make when the prototype is done. Name it so the prototype has a purpose beyond existing.

### Why non-goals matter as much as goals

A goal tells the builder — human or AI — what to aim at. A non-goal tells them where to *stop*, and stopping is the harder discipline. Every hour spent on something outside the question is an hour that didn't go toward answering it.

Non-goals also protect you from your own good ideas. Mid-build, you *will* think of a great feature. The non-goals list is where you already decided, calmly and in advance, that it waits. Write down what you're deferring — don't quietly build it, and don't pretend you never thought of it. A deferred idea on a list is a decision anyone can find later. A silently-built one is a gap nobody can find.

A useful pattern when working with agents: give them a hard **do-not-build** list, verbatim, as part of the brief. Not "focus on X" — an explicit "do not build inventory, do not add save/load, do not touch the networking." Agents rationalize scope creep; a hard list is what they check themselves against.

### Scope creep, by example

Here's what creep actually looks like, so you can catch it early:

- Building an **inventory system before movement is even fun.** If walking around isn't good yet, a backpack full of items won't save it.
- Wiring up **multiplayer progression before the netcode is stable.** You're decorating a house with no foundation.
- Designing **fifty cards before three cards create a real decision.** If three cards aren't interesting, fifty are just fifty flavors of not-interesting.
- Commissioning **final character art before you've proven you can even render close-up characters well.** Beautiful art on top of an unsolved pipeline is money set on fire.
- Simulating **a whole city before a single block communicates cause and effect.** If a player can't read why one block thrived, a hundred blocks are just noise.

Each of these has the same shape: spending on breadth before proving the thing that breadth depends on.

**The test:** every item on the 12-point brief is filled in, and the non-goals list has at least as much thought in it as the scope list.

**Watch out for:**
- An empty or hand-wavy non-goals list — that's an open invitation for scope creep, especially from an AI agent.
- A missing timebox. "Until it's done" is not a timebox; it's how a two-day test becomes a month.
- Promising evidence in the brief ("we'll measure performance") and then never capturing it. If you promise a number, record it — or cut the promise.

---

## 5. Build a complete gray-box loop

Now you build — and the rule is: get the boring version playable *first*.

Boxes and capsules. Flat colors. No art, no sound to speak of, no polish. If a boxes-and-capsules version of your game isn't a little bit fun — or at least clearly *pointing at* fun — prettier art will not save it. It will just cost you a month first, and then you'll have a beautiful thing that still isn't fun, and now you're too invested to change it.

The magic word is **complete**. Not big — complete.

### What "complete" means

Complete means the *whole loop closes*. The player can start, do the core action, cause a change in the world, succeed or fail, see the result, and go again. A fragment — even a lovely one — that doesn't close the loop can't produce an honest reaction, because the player never reaches the point where the game is supposed to pay off.

Tiny is fine. Ugly is fine. Incomplete is not. One small complete loop beats ten polished fragments.

### Per-genre gray-box: the smallest loop that earns an honest reaction

For each genre, this is the minimum complete loop — the least you can build and still get a real reaction to your actual question.

- **Action** — a character you control, one threat, and input-to-feedback at a smooth frame rate. Question it answers: *does moving and fighting feel good?*
- **Simulation / Management** — one resource, one decision, one consequence you can read on screen. *Can a new player form a plan?*
- **Strategy** — one real decision that has a real counter. *Is it expressive, or is there one obvious best move?*
- **Sports / Roster** — evaluate, sign, field, result, with a tiny roster. *Does it stay clear as the roster grows?*
- **RPG** — one build choice, one fight, one payoff. *Does progressing feel like it's yours?*
- **Narrative** — one branch whose consequence a fresh player actually notices. *Does the choice create ownership?*
- **Racing** — one stretch of track and a handling model. *Is it fun near the limit of control?*
- **Multiplayer** — two players, one authoritative host, one contested moment. *Is it fair and consistent with lag?*
- **Mobile / Touch** — one core interaction sized for thumbs, on a real phone. *Is it readable and reachable one-handed?*
- **Roguelike** — one seeded run, a few rooms, death, and a little meta-progression. *Is run-to-run variety meaningful?*
- **Puzzle** — one rule set and three handmade puzzles. *Is the "aha" reachable and fair — no guessing?*
- **Card / Deckbuilder** — a small deck, a few turns. *Is the play expressive, not already solved?*
- **City-builder** — one build, simulate, feedback tick. *Can the player see cause and effect?*
- **Social-deduction** — one round of hidden roles. *Does the information create useful doubt?*
- **Tactics** — one small-grid skirmish. *Can players read the board and plan two moves ahead?*

### What stays fake, simplified, or absent

Be deliberate about this — it's the whole economy of a good gray-box.

- **Stays fake (placeholder):** all art, all characters (boxes and capsules with a label), most sound, menus and framing.
- **Simplified:** the numbers can be round and hand-tuned; the content can be a handful of items instead of the full set.
- **Absent entirely:** anything on your non-goals list. Save/load if you're not testing progression. Settings, options, accessibility passes, tutorials — none of it exists yet.

### The ingredient list

A complete gray-box loop has these ingredients. If one's missing, the loop isn't complete:

- **Input** — the player can act.
- **Feedback** — the game visibly responds to that action.
- **State change** — the action actually changes the world, not just the screen.
- **Failure** — there's a way to lose, or to do worse, so success means something.
- **Reset** — the player can start over cleanly and go again.
- **Navigation** — the player can get from where they are to where the action is.
- **Camera / viewport** — you can actually see what matters (more on this in Section 7).
- **Scale** — objects are the right size relative to each other and to the player (Section 7 again — this is where projects quietly go wrong).
- **Collision** — the player and the world can't pass through each other where they shouldn't.
- **Readability** — a person who isn't you can look at the screen and tell what's going on.
- **A deterministic fixture** — a fixed, repeatable starting setup so the same test produces the same situation every time. (*Deterministic* = same inputs always give the exact same result, with no hidden randomness and no dependence on the clock. More on why this matters in Section 9.)
- **A performance instrument** — a way to see your frame rate and memory *while it runs*, wired in from the very first build. Don't add it later; you'll want it the moment something feels slow. (Section 10.)

That last two-item pair — a repeatable fixture and a performance meter, both present from day one — is what separates a gray-box you can actually *learn* from and one that just runs.

**The test:** a person who has never seen your game can pick it up, complete the full loop once without you touching the keyboard, and start it again.

**Watch out for:**
- A "vertical slice" that's actually just a nice-looking fragment — the loop never closes, so no honest reaction is possible.
- Skipping the deterministic fixture, so every test starts from a slightly different situation and you can never compare two runs.
- Adding art before the boxes-and-capsules version is even a little fun. The art won't fix "not fun"; it'll just make "not fun" more expensive to change.

---

## 6. Prove player value before art

You have a complete gray-box loop. Before you spend one hour on art, you put it in front of a real person and *watch them play*. This is the moment the whole method exists for. Everything before it was setup; everything after depends on what you learn here.

The hard truth: **you loving your game is not evidence.** You made it. You know the controls, you know the intent, you know what that unlabeled box is supposed to be. You are the least reliable judge alive. A real person — ideally someone who's never seen it — is the only instrument that measures whether the thing is understandable and fun to anyone but you.

### The first player test

Sit someone down. Give them the minimum to start ("here's how you move") and then *stop talking*. Watch. Take notes. Do not rescue them, do not explain, do not defend. When they're confused, that confusion is your most valuable data — don't step on it. Every time you jump in to help, you erase a finding.

Afterward, ask these eight questions. Ask them plainly; don't lead:

1. **What did you think you were supposed to do?**
2. **What did you actually do?**
3. **What felt satisfying?**
4. **What felt confusing?**
5. **What did you expect to happen?**
6. **What surprised you?**
7. **Did you want to try again?**
8. **Was anything stopping you from giving an honest verdict?**

The gap between question 1 and question 2 — what they *thought* they should do versus what they *did* — is often the single most useful thing you'll learn. It tells you whether the game communicates itself.

### Observe, don't lead

The failure mode here is coaching. You'll feel a powerful urge to explain, to smooth things over, to say "oh, you just need to..." Resist it completely. The player struggling *is the test working*. A test where you talked them through every rough spot tells you only that your game is playable with you sitting next to every customer, which you will not be.

### Separate the layers of "did it work"

When you review what you saw, sort it into distinct buckets — because these are genuinely different verdicts and it's easy to blur them:

- **Technical success** — did it run without breaking? (The easy one, and the least meaningful.)
- **Usability** — could they operate the controls and interface?
- **Comprehension** — did they understand what was happening and why?
- **Fun** — did they enjoy it, without qualifiers?
- **Emotional value** — did it produce the feeling you were aiming for in Section 2?
- **Replay** — did they *want* to go again?

A prototype can pass "technical success" and "usability" and completely fail "comprehension" and "fun." That's a common and important result: the machine works, the person doesn't get it. That's a design problem no amount of art will fix, and it's exactly the kind of thing this test catches before you've spent a dollar on art.

If the gray-box earns a genuine reaction — someone who isn't you wants to play again — *then* art is worth funding. If it doesn't, art is the most expensive way possible to avoid fixing the real problem.

**The test:** a first-time player completes the loop with no coaching from you, and can tell you afterward — in their own words — what they were doing and whether they'd play again.

**Watch out for:**
- Coaching. The instant you explain the confusing part, you've deleted the finding you most needed.
- Counting "it ran fine" as success. Running is rung 1; you came here for rungs 2 and 3.
- Testing only on people who already know your game (including you). They can't be confused by it anymore, so they can't tell you what's confusing.

---

## 7. Lock scale, camera, input, and interaction early

This is the section that saves the most weeks, and it's the one non-experts most often skip. Scale, camera, input, and how it feels to interact are the *foundation everything else is built on*. Get them wrong and you don't find out until you've built a lot on top — and then fixing the foundation means tearing down everything above it.

So you lock them *early*, on the *real device*, before you spend on detailed art.

### The standards to pin down (2D and 3D)

You don't need to memorize numbers — you need to *decide* yours, write them down, and check them:

- **Object and animation scale** — how big things are relative to each other and to the player. A character next to a door, a car, a tree — do the sizes make sense together?
- **Camera** — distance, field of view (how wide the lens is), zoom range. How far back does the camera sit, and how much does it show?
- **Occlusion** — *occlusion* means something getting between the camera and what the player needs to see. Does a wall, a roof, a big foreground object ever block the thing the player has to look at?
- **Screen density** — how much stuff is on screen at once, and is it readable or cluttered?
- **Cursor and touch targets** — are clickable and tappable things big enough to hit reliably? (Especially on a phone — a thumb is not a mouse pointer.)
- **Controller feel** — does input map to action in a way that feels responsive, not laggy or floaty?
- **UI scale** — is text and interface legible at the real screen size, not just zoomed in on your dev monitor?
- **Movement speed, interaction range, hitboxes** — how fast things move, how close you have to be to interact, how big the "you hit it" zones are.

### The mandatory scale-reference test

Make this your *first* real task, before you compose any scene: put a known-size reference next to every new thing, and *look at it on the actual target device.*

Here's why, from a real prototype: imported characters came in about 1.5x too tall, and nobody caught it — because a raw measurement of the model gave a misleading number, and the mistake only became obvious when someone looked at the character standing next to a door and a car *on real hardware*. It reads instantly to a human eye and it lied in the raw data. So the rule, learned the expensive way, is now this: **always put a known-size reference next to new art, and look at it on the real device.** Don't trust a number from a measurement tool alone; trust the rendered picture next to something whose size you know.

And when the character is the wrong size, shrink the character — don't enlarge the whole world to match it. Fix scale at the source, once, driven by a named value, and prove it in an isolated little test scene before anything is built around it.

### Prove the camera before the environment art

Lock the camera *first*, then freeze it. On one real 3D prototype, the camera framing was proven and blessed at the gray-box stage, and then *never moved again* — which meant that when art came in later, it slotted into a framing that was already known-good, and none of the later work risked the "does this read right?" verdict that had already been earned.

There's one thing to add when you first prove the camera: an **occlusion check**. From each camera position, is the line to the thing the player needs to see actually clear? On that same prototype, occlusion was the *one* thing the frozen camera didn't check for, and a big foreground object turned out to block a key view — caught late, precisely because there was no occlusion test at the moment the camera was proven. Add it early: for each camera view, confirm nothing blocks the subject.

### Early acceptance tests

Before detailed environment art, put these to the test — each is a quick, concrete check:

- **Obstruction** — from every camera angle, is the important thing visible?
- **Readability** — can a stranger tell what's what at real screen size?
- **Predictable movement** — does the player go where you'd expect when they push a direction?
- **Motion comfort** — does moving the camera around make anyone queasy? (Real people, real device.)
- **Selection** — can the player reliably click/tap the thing they mean to?
- **Small screens** — if it might ship on a phone, is it reachable and readable one-handed, on an actual phone?
- **Controller/mouse parity** — does it feel right on every input method you plan to support, not just the one you develop on?

Every one of these is cheap to check on a gray-box and painful to discover after art.

**The test:** on the real target device, a known-size reference stands correctly next to every object class, and from every camera view the thing the player needs to see is unobstructed.

**Watch out for:**
- Trusting a measurement number over the rendered picture. The number lied on a real project; the eye caught it. Look at it on real hardware.
- Enlarging the world to fix a too-small-looking character, instead of fixing the character. Now everything's wrong.
- Proving the camera and then never testing whether something blocks the view — occlusion is the defect that hides until late.

---

## 8. Keep game rules separate from presentation

Here's an architecture idea that sounds abstract and pays off constantly: **the part of your game that draws things should own no truth.** The rules, the money, the scores, the outcomes, the saved game — all of that lives in one place, and the renderer (the part that draws) and the UI just *display* it. They never decide anything.

Why this matters so much for *you* specifically: it's what lets you change how the game *looks* without touching how the game *works*, and vice versa. Swap a 2D view for a 3D one, redo your whole interface, try a different art style — if the rules don't live inside the visuals, all of that is cheap. If they do, every visual change risks breaking the game itself.

### The architecture, in plain language

Think of it as a one-way loop. Truth flows out to the screen; player intentions flow back to the truth. Nothing in the middle owns anything.

```
   +--------------------------------------+
   |        AUTHORITATIVE GAME STATE      |   <-- the ONE source of truth
   |   (rules, cash, scores, outcomes,    |       nothing else owns this
   |    the saved game — all of it)       |
   +--------------------------------------+
                    |
                    v
        +---------------------------+
        |    PRESENTATION ADAPTER   |   translates game truth into
        |  (game truth -> a plain,  |   a plain snapshot for drawing
        |   read-only snapshot)     |
        +---------------------------+
                    |
                    v
        +---------------------------+
        |  IMMUTABLE PRESENTATION   |   a frozen, read-only picture
        |         STATE             |   of "what to show right now"
        |   (a snapshot; no logic)  |
        +---------------------------+
                    |
                    v
        +---------------------------+
        |   RENDERER / UI / AUDIO   |   just draws the snapshot.
        |   (draws; owns NO truth)  |   decides nothing.
        +---------------------------+
                    |
                    v
        +---------------------------+
        |       PLAYER INTENT       |   the player clicks / presses;
        |   ("I want to do X")      |   this is a request, not a change
        +---------------------------+
                    |
                    v
   +--------------------------------------+
   |     AUTHORITATIVE GAME COMMAND       |   the game state decides what
   |  (the rules process the intent and   |   actually happens, then the
   |   update the ONE source of truth)    |   loop starts over at the top
   +--------------------------------------+
```

Read it as a circle. The game state is the only thing that's *true*. It hands a read-only snapshot down to the drawing layer. The player's clicks and button presses come back up as *intentions* — "I want to sign this player," "I want to move here" — and the game state, and only the game state, decides what actually happens. Then the loop runs again.

### Why the renderer must own no truth

If your drawing code is allowed to *decide* things — to hold the real score, to know the actual cash, to be the place a fact lives — then two bad things happen. First, you can't change the visuals without risking the rules. Second, you can end up with two copies of the truth that quietly disagree, and now you have a bug that only appears on screen and can't be reproduced in the logic.

Keep it strict: the renderer receives a snapshot, draws it, and sends intentions back. It never *knows* anything the game state didn't tell it, and it never *changes* anything directly.

### Reuse the pattern — but verify the actual data

Here's an important, easy-to-get-wrong point. This snapshot-in, intent-out *pattern* is wonderfully reusable. You can use the same shape of boundary for a 2D view and a 3D view, for a phone UI and a desktop UI.

But — and this is the trap — **reusing the shape of the boundary does not mean the two sides use a literally identical data contract.** On one real project, a 2D view and a 3D view shared the same *pattern*, and it was tempting to say "so one snapshot drives both." It didn't. The two snapshots had different fields and even different lists of objects — one carried things the other didn't. They looked interchangeable and were not.

So the rule is: **reuse the shape of the boundary, but verify that the actual data each side expects really matches. Don't assume they're interchangeable just because they follow the same pattern.** When you build a second view, check field by field that it's asking for what the first one provides — or accept that it's a *related* contract you'll have to reconcile, not the same one.

### Why this makes swapping look-and-feel cheap

When the rules live in one place and the visuals only read from it, changing the look is a *local* change. You rewrite the renderer against the same snapshot; the game underneath doesn't move. On one real prototype, an entire art pass — swapping every placeholder shape for real art — went in *without moving the boundary at all*: the interface between rules and drawing was byte-for-byte identical before and after. That's the payoff. The art changed completely; the game didn't have to change even slightly to allow it. That's what "the renderer owns no truth" buys you.

**The test:** you can point to the one place your game's truth lives, confirm the drawing layer only reads a snapshot of it, and — if you have two views — show they either share a verified-identical data contract or you've explicitly noted where they differ.

**Watch out for:**
- The renderer holding a fact — a score, a cash value, the "real" state of something. The moment it does, you have two truths that will disagree.
- Assuming two views that share a *pattern* share an *identical data contract*. Check field by field; they drift apart quietly.
- Building the visuals and the rules so tangled that you can't change one without the other — which is the exact thing this architecture exists to prevent.

Everything above depends on the game's truth being clean and reliable in that one place it lives. Which raises the next question: where, exactly, does your *world* data live — the positions, the obstacles, the spawn points, the rules — and can both the game and your checks read the same copy?

---

## 9. One source of truth for world data (and make it reproducible)

Section 8 kept your rules apart from your pictures. Now go one level deeper into the rules themselves: where the facts of your world actually live, and how to make those facts behave the same way every single time you run the game.

Here is the trap, and almost everyone falls into it once. Your game has a tree in it. The renderer draws the tree at position (10, 4). Somewhere else — in your movement code, your pathfinding, your "can the player stand here" check — there's a *separate* list of things that block movement, and someone forgot to add the tree to it. So the tree looks solid but characters walk straight through it. Or the reverse: there's an invisible wall where a tree used to be, because the tree got deleted from the drawing list but not the blocking list.

That is not a rendering bug. That is **two lists that were supposed to agree drifting apart** — and it is one of the most expensive, most preventable kinds of waste there is, because nothing crashes. Everything looks fine until a player walks somewhere they shouldn't and you spend an hour hunting a "ghost."

The fix is a rule: **every placed thing in your world lives in exactly one place, and both the drawing code and the rules code read from that same place.** (*Source of truth* = the ONE place a piece of data lives, that everything else reads from.) A tree isn't "a thing the renderer draws" plus "a thing the collision list blocks." It's one tree, in one list, and *drawing it* and *blocking movement around it* are two things that both read the same tree. A prop cannot exist in the world without also being an obstacle, because there is no second list for it to be missing from.

On one real 3D prototype this exact drift happened. Trees, hedges, and equipment got added to the scene as scenery — but the movement-check list never learned about them. So the automated "is this path clear?" check happily reported "all clear" while, on screen, a parked trailer was sitting right on top of a walking character. The check wasn't lying; it just couldn't see props that lived in a list it didn't read. The fix was to make one list — positions, sizes, obstacles, spawn points, camera framings, doorways — that *both* the renderer and the path-checker consume. After that, adding a prop automatically added an obstacle. You physically could not create the mismatch again.

**What goes in the one place:** the static facts of your world. Where buildings, walls, and obstacles are. Where things spawn. Where the camera can sit. Which door is where. The rules and numbers that define what's legal. Keep these as plain data — a list, a table, a config — not buried inside drawing code.

**What does NOT go there:** motion and choreography. If a character walks a path over time, that's a separate thing (a timeline, an animation) that *reads* the static data to know what it must avoid. Keep "where things are" (data) apart from "how things move" (motion). One checker can then validate any motion against the same obstacle data — because there's only one obstacle data.

Now the second half: **reproducibility.** A bug you can't reproduce is a bug you can't fix. Two habits make your whole game reproducible.

First, **seeded random** (randomness you can reproduce, because it starts from a number — a "seed" — you control) instead of raw randomness. If your game shuffles a deck, spawns enemies, or rolls damage, run all of it through a seeded generator. Then "run number 4271" always plays out identically. A tester reports a broken run; they give you the seed; you replay the exact same run and watch it break. Without seeding, they say "it happened once" and you're blind. Never reach for the language's built-in random — it's different every run and you can never get that run back.

Second, **no dependence on the wall clock.** This is the other half of *deterministic* from Section 5: if your logic asks "what time is it right now?" or advances by however many milliseconds happened to pass, your game does something slightly different every run and on every machine. Instead, advance the simulation by fixed steps you control. Then you can run the whole thing offline, fast, headless, a thousand times, and it's identical each time. This is also what lets an automated check re-run your entire scene and *prove* nothing overlaps — because "the scene" is a pure function of its data, not of when you happened to press play.

One more discipline that sounds obvious and isn't: **never move a placed object "by eye" without re-running your checks.** On that same prototype, someone nudged a trailer to make a shot look better — and quietly parked it on top of a path a character walked. It was only caught because a checker re-ran against the one obstacle list. If you move something, re-validate. A five-second nudge can silently break a path you validated an hour ago.

**The test:** Delete one obstacle from your world data and run the game. Both the picture *and* the movement rules should change together — the thing should stop being drawn AND stop blocking. If only one changes, you have two lists, and they will drift. Separately: run the same seed twice and confirm you get a byte-for-byte identical result.

**Watch out for:**
- **The second list nobody maintains** — a "collision list," "minimap list," or "AI targets list" that's a hand-kept copy of the real one. Copies drift. Derive them from the one source instead.
- **"It happened once"** — if a bug can't be reproduced, the real bug is that your game isn't deterministic yet. Fix the reproducibility before you chase the ghost.
- **Eyeballed moves** — repositioning a placed object without re-running the check that depends on it. The move takes five seconds; the silent break costs an afternoon.

---

## 10. Measure speed on the device you'll ship on

Every game has a speed budget. (*frame budget / fps* = how many times per second the game redraws; "fps" = frames per second; higher is smoother — 60 fps feels smooth, 30 is playable, below that starts to feel bad.) The whole point of this section is one uncomfortable truth: **a speed number from anywhere except the actual device you'll ship on is a floor, not a verdict.**

Here's what that means in practice. On one real prototype, the automated test setup ran the game with software rendering — that's the graphics done by the main processor instead of the graphics chip, which every automated/headless environment falls back to. That setup reported about 11 fps. Alarming. Looked like the whole approach was too slow to ship. But when the owner opened the exact same scene on their actual computer with a real graphics chip, it ran at around 120 fps. That's more than a tenfold difference for *identical code*.

If they'd trusted the 11, they'd have "failed" a design that was actually more than fast enough — and possibly thrown away weeks of good work, or bloated the schedule ripping out things that were never the problem. The slow number wasn't wrong, exactly. It was a real measurement of the real scene on the wrong hardware. Which makes it useful for one thing only: as a **floor** — a worst-case reading you can watch for regressions in your automated tests — and useless as the actual answer to "is my game fast enough?"

So the rule is blunt: **the verdict about speed comes from the real target device, and only from there.** Shipping to phones? The number that matters comes from a mid-range phone in your hand, not a simulator on your beefy laptop. Shipping to a specific console or a five-year-old laptop? Measure there. Your dev machine is almost always faster than what most players own, so a number from your dev machine is *also* a floor, just a friendlier-looking one.

Two practical habits make this cheap.

**Instrument from day one.** (*instrument / profiling* = measuring speed and memory while the game runs.) Put a little fps counter on screen from the very first playable build — before art, before anything. It costs about fifteen lines. Then every version you look at comes with a number attached, and you'll notice the day something got slow, instead of discovering it a month later when the trail is cold. On that prototype the fps counter existed from the first build and never changed — so every review checkpoint had a real number, for free.

**Capture the metrics you promise.** This is a discipline failure that's embarrassingly common: someone writes "we'll measure triangle counts, draw calls, and memory" in a plan, and then nobody ever does, and the empty checkbox sits there forever pretending it's covered. On the prototype above, a preflight doc listed exactly those numbers as required — and not one of them was ever actually recorded. The speed verdict ended up resting entirely on eyeballed fps with no geometry budget behind it. So: either capture the number, or delete the promise. Don't leave a "we'll measure performance later" checkbox unchecked and let it launder as done. If you say you'll measure draw calls, most engines hand you that number in one line — capture it, write it down, and now you have something to regress against.

A subtler point that will save you real grief: **a single number is a coarse pass/fail, not a benchmark.** That ~120 fps figure was one rounded eyeball reading, almost certainly capped by the monitor's refresh rate, reused across every test scenario. It was completely trustworthy for answering "are we comfortably above the bar?" (yes, obviously) — and completely useless for answering "did this change make us 8% slower?" (can't tell; the number's capped and rounded). If you want to track small changes over time, measure with an uncapped, precise counter. If you just want to know whether you're in the safe zone, one clear reading on the real device is plenty. Know which question you're asking.

Last thing, and it's a mindset: **protect your headroom, don't spend it.** When you find you have lots of speed to spare, the temptation is to fill it — more effects, more objects, more detail. Resist a little. On that prototype the single biggest cost by far was one high-resolution shadow-casting light, not the characters or the buildings — so the first lever if speed ever got tight was "turn down the shadow," not "cut content." Know your one biggest cost, keep a margin, and don't fund every shiny idea out of it. The margin is what absorbs the stuff you can't predict yet.

**The test:** Point at a number and say out loud what device produced it. If that device isn't the one your players will use, you have a floor, not a verdict — and you owe yourself a real reading on real hardware before you make any decision that trades away work.

**Watch out for:**
- **Reading a software-render or dev-machine number as the answer** — it can be off by 10x in either direction. Treat it as a floor, get the real reading before you decide.
- **The unchecked "we'll measure it" box** — if you promised triangles/draw calls/memory, capture them or cut the line. An unmeasured promise is a lie you told yourself.
- **Spending all your headroom the day you find it** — leave a margin for the things you haven't hit yet.

---

## 11. Borrow the background, build the identity

At some point you need things to look and sound like a real game, not gray boxes. This section is about spending that effort where it counts — and a hard truth about what you can and can't buy.

Split your world into two layers.

**The supporting layer** is the stuff that makes your world feel lived-in but that no player will remember: background props, generic crowds, ambient scenery, common sound effects, filler UI. You should *borrow* this. Grab one coherent family of ready-made assets — free or cheap, from a single source so they share a look — and use it wholesale.

**The identity layer** is the handful of things that *make your game your game*: the thing on the box, the silhouette a player recognizes in a screenshot, the signature mechanic's feedback, the one landmark or character or sound that says "oh, that's *that* game." You have to **build** this yourself. It cannot be downloaded.

That second sentence is the whole lesson, and it's worth proving. On one real prototype, the team took a big, coherent pack of decent generic assets and carefully arranged them into what should have been the game's signature location. It came out looking like a plausible, pleasant... generic place. Not the specific place it needed to be. An independent reviewer's honest verdict was that this expensive arrangement of bought assets was **no more recognizable than the original gray boxes had been.** Buying a *bigger* asset pack would not have fixed it. Identity comes from bespoke, made-for-this silhouettes and details — and the moment the team spent their effort authoring those custom landmarks instead of shopping for them, the place finally read as itself.

So: borrow the dressing, build the identity. The generic family makes the world feel populated at near-zero cost. Only the custom pieces make it *yours*.

Now, three rules that keep this from blowing up on you.

**Check the license BEFORE you download — not before you ship.** (*provenance* = a written record of where an asset came from and what license lets you use it.) Decide up front which licenses you'll accept, and only download things that clearly qualify. For each asset you keep, write one line: where it came from, the license, the version, what you changed. Do this at download time, while you have the tab open — not in a panic the week before release when you're trying to reconstruct where forty files came from. On that prototype every asset's license was confirmed *twice* — the bundled license file and the live source page — before it ever entered the scene, and every asset got a row in a provenance file. Result: zero "wait, are we even allowed to use this?" panics, ever.

**Keep reference art out of your shipped game.** Concept images, mood boards, screenshots of other games you looked at for inspiration, anything AI-generated you used to think with — those are reference. They inspire your work; they do not *become* your work. Never let a reference image sneak in as an actual texture, a traced shape, or a background. Build a firewall in your own head: reference stays in the reference folder and never crosses into shippable content.

**Run a small "can we even get this?" survey before the big art push.** Before you commit weeks to production art, spend a little time proving you can actually obtain or make the make-or-break pieces. The prototype above did this and learned early that generic assets couldn't carry the identity — which redirected the whole art plan *before* the expensive push, not after. Cheap to check; brutal to discover late.

Finally, the character-quality trap, stated honestly. Cheap placeholder characters — rigid, blocky, jointed figures that snap at the joints rather than bending smoothly — are genuinely fine for background and crowd. On that prototype, a family of blocky jointed figures worked well for distant crew and drivers, and one figure was shared and copied across a whole crowd for almost no cost. **But those same figures were explicitly ruled out for anything a player looks at up close.** A hero character in a close-up needs a genuinely different, higher-fidelity pipeline — a smoothly-deforming ("skinned") rig, real detail, per-character distinctiveness. That is a separate, later, bigger job. Do not let "the cheap crowd characters look fine" fool you into thinking your close-up hero problem is solved — it's a different problem, and you validate it separately, later. Be honest in your notes about which characters are placeholder-forever and which ones still need the real pipeline. Calling a blocky jointed figure a finished hero rig is exactly the kind of overclaim that ambushes you at the worst moment.

**The test:** Show someone a screenshot with all the borrowed dressing but your identity pieces still gray-boxed. If they can't tell what game it is, your identity layer is the real work — and no asset store will do it for you. Separately: pick any asset in your build and produce, in ten seconds, the one line saying where it came from and that you're allowed to use it.

**Watch out for:**
- **Trying to buy identity** — a bigger asset pack makes the background nicer, not the game more recognizable. Identity is bespoke.
- **License-checking after you're attached** — decide your allowed licenses and log provenance at download time, or you'll be ripping out a favorite asset at the worst possible moment.
- **Mistaking a cheap crowd rig for a finished hero** — background characters and close-up characters are two different pipelines; prove the hero one separately and later.

---

## 12. Review gates, and knowing when to stop

You've built a slice. Now: is it actually good, and are you done? This section is the checkpoint — the "gate" — that answers both, and the vocabulary for deciding what happens next.

Use **two stages**, in order, and don't skip either.

**Stage one: an outside pair of eyes, for correctness.** Someone who did *not* build the slice checks it — ideally using their own tools, not just reading your notes. Does the logic hold? Is the prototype actually isolated from your real project? Is anything leaking? Are the licenses clean? The key word is *independent*: a reviewer who just re-reads your own claims back to you is a rubber stamp, not a review. On one real prototype, the independent reviewer re-ran the isolation check from their own shell, re-parsed the asset files themselves, and scanned for problems the builder hadn't looked for — "not the builder's word for it" — and caught a genuine memory leak the builder had missed. That's what independence buys you.

**Stage two: the owner — you — on the real device, for feel.** Some things no automated check and no outside code-reviewer can judge: does it *feel* good, does it *read* clearly, is it actually fast on the target hardware. On that same prototype, the outside reviewers — sharp as they were — *missed* that imported characters were about 1.5x too tall. It looked plausible enough on paper, and a bounding-box measurement had been waved away as a technical artifact. Only the owner, looking at the character next to a known-size reference on the real device, caught it. And only the owner produced the real frame rate (the 10x-higher-than-CI number from Section 10). Feel, scale, and true speed are human-on-real-hardware judgments. Keep that stage.

When a gate finishes, give it a **clear verdict** — one of exactly four, so "can we keep going?" is never ambiguous:

- **Fail** — a load-bearing claim turned out false, or a defect kills the whole point of this slice. This is an *allowed* outcome. A prototype that honestly fails has done its job: it saved you from building the wrong thing. Say it plainly and stop.
- **Conditional-Pass** — there's a real behavior or correctness bug you must fix *before* going further. Not cosmetic. You fix it, then continue.
- **Pass-with-notes** — only cosmetic or wording issues remain. Safe to proceed; clean them up whenever.
- **Pass** — the outside review is clean AND the owner confirmed it on the real device. Fully done with this gate.

Why bother with four words instead of a thumbs-up? Because on that prototype, everything got labeled "pass with corrections" whether the correction was a real memory leak or a typo in a doc. A reader couldn't tell at a glance whether a gate had found something serious. Splitting "you must fix this first" (Conditional-Pass) from "just tidy the prose" (Pass-with-notes) makes the state of your project honest and scannable.

Now the discipline that matters most: **one bounded fix pass, then stop.** When a gate turns up problems, fix *those* problems — and only those — in one focused pass. Then freeze what's proven and stop. Do not let "while I'm in here" turn one fix pass into a second unplanned build. Freeze the proven core and iterate *behind* it. On that prototype, once the camera framing was blessed, it was frozen and never touched again — every later change was evaluated against a framing that was already known-good. That freeze is why later work never accidentally broke the thing that already worked.

And the hardest skill in this whole handbook: **knowing which of four things to do next.**

- **Continue** — the slice passed and answered its question with a yes. Move to the next question.
- **Defer** — a real piece of work is needed, but not now. *Write it down as a backlog item* and move on. Deferring is only honest if it's written down. A deferral you keep in your head is just a thing you'll secretly start building. On that prototype, a whole class of camera problem was correctly identified, scoped, named, and written down as a future task — and deliberately *not* built on the spot. That's the model: name it, park it, don't sneak-build it.
- **Rewrite** — the idea is sound but this implementation is fighting you. Rewrites are cheapest when the thing is small and gray-boxed, which is exactly why you prototype small.
- **Abandon** — the question got answered with a no. This is a win, not a failure. You spent a little to avoid spending a lot. The whole method exists to make "abandon" cheap and early instead of expensive and late.

One last distinction, because it decides whether you should feel bad. **Normal defects are not process waste.** When you integrate real art and a surface flickers, or something vanishes at a weird camera angle, or a new asset renders wrong — that's expected discovery cost. You find it, you fix it, you move on. That is *normal*, and it will keep happening no matter how good you get. **Preventable waste is different:** redoing work because two lists drifted apart, chasing a moving target with a brittle check, catching a scale error a month too late. The first kind you accept as the cost of making things. The second kind is exactly what the rest of this handbook helps you not do. Don't beat yourself up over the first. Don't excuse the second.

**The test:** After a gate, you can state — in four words or fewer — the verdict (Fail / Conditional-Pass / Pass-with-notes / Pass) and the decision (Continue / Defer / Rewrite / Abandon). If you can't say both crisply, you haven't actually finished the gate.

**Watch out for:**
- **The reviewer who just re-reads your claims** — that's a rubber stamp. Independence means they use their own tools and try to break it.
- **The fix pass that becomes a second build** — fix what the gate found, freeze, stop. "While I'm in here" is how a checkpoint eats a week.
- **The deferral you don't write down** — an unwritten "later" is a thing you'll secretly build. Park it in the backlog, visibly, or you didn't really defer it.

---

## 13. Directing AI coding agents

Most of this handbook works whether you write the code yourself or an AI agent writes it. This section is about the case where an agent does the building — because directing an agent well is a genuine skill, and doing it badly wastes more time than doing it yourself would have.

Start with **three roles that must stay separate.**

- **The Builder** — the agent doing the work. It writes the code, implements the mechanic, runs its own tests. It is also, structurally, the *worst* judge of whether the work is done, because it's invested in "done" and blind to the defects its own mental model can't see.
- **An independent Reviewer** — a *different* agent (or a person) who did not build the slice, checking correctness and isolation with their *own* tools. The builder cannot review itself for the same reason you can't proofread your own writing cold.
- **You, the owner, on the real device** — judging feel, clarity, and true speed. No agent, however good, can feel your game or produce a real frame rate on real hardware. That's yours.

Keep these apart. When they collapse into one — when the builder grades its own homework — you get confident reports of success sitting on top of real defects.

The heart of good direction is **a tight brief.** Give the Builder, up front, in roughly this order:

1. **Context** — what this is and why it exists, in a couple of sentences.
2. **Verified starting state** — the actual current state of the code, re-checked at the start, never trusted from memory. (More on this below — it matters more than it sounds.)
3. **The one question** — the single thing this session is proving, with a real pass/fail. (Straight from Section 2.)
4. **Authorized scope** — exactly what it may build. If it's not listed, it's not authorized.
5. **A HARD do-not-build list** — enumerated, explicit, verbatim. This is the single most powerful line in the brief. A vague "keep it focused" can be rationalized around; an itemized "do not build: saving, networking, the economy, any integration into the real app" cannot. On one real prototype, when the agent's instinct was to wire the throwaway into the live application "to make the demo real," the do-not-build list had already forbidden exactly that — so the correct move was the *only* move available. List the temptations by name.
6. **Milestones** — the checkpoints, marked *provisional*, with the agent required to tell you the *actual* plan as it goes. On that prototype the real milestone map diverged from the written plan (a survey step got inserted mid-flight); a reader trusting the original plan would've been misled.
7. **How you'll judge it** and **how it'll be tested** — name the verification, and be brutally honest about what the tests do and don't cover. If "the tests" are a script you run by hand with no automated enforcement, say so. Otherwise "all tests pass" will read as far stronger than it is.
8. **What evidence to produce** — screenshots, a recording, a short playtest clip. Name the artifacts up front.
9. **When to stop** — an explicit halt, so a passing checkpoint isn't read as permission to keep going.

Two rules sit on top of the brief and matter enormously.

**Check for contamination structurally, not by memorizing a version number.** You'll want to make sure the prototype's code isn't leaking into your real project. The tempting-but-wrong way is to pin an exact version ("the real project is at commit X") and treat any change as an alarm. That breaks immediately: your real project keeps moving for legitimate reasons, so the check screams "drift!" constantly, you re-pin it over and over as pure busywork, and eventually you train yourself to ignore a guard that cried wolf. On one prototype this happened exactly this way — the pinned-version check went red every time the real project made unrelated progress, got manually re-pinned three times, and is *now stuck red* because nobody re-pinned it again. It never once caught real contamination; it only ever caught its own staleness. Do it structurally instead: check that *no prototype files or imports exist anywhere in the real project*, and that the prototype stays in its own isolated home. That check goes red only for *actual* leakage — never for your real project simply advancing.

**Make the agent SHOW you it working.** "The tests pass" is not proof the game plays right. On that prototype, the load-bearing bugs — a scale error, invisible bodies from a material glitch, characters getting wrongly hidden up close — were *all* found by looking at captured screenshots, not by any test. Tests check the things you already thought to check. A screenshot or a recording or a two-minute playtest catches the thing you didn't. So require the visual evidence, look at it yourself, and after any "done," ask the plain question: *did that actually work?* — then re-run the check yourself. Treat every "done" as a claim to verify, not a fact to accept.

For **bigger jobs, use a fan-out pattern** — it's how you get many agents working without producing a mess:

1. **Several evidence agents, read-only, in parallel** — each gathers facts about part of the problem. They *only* gather; they make no decisions and change nothing. Because they can't collide (nobody's writing), they run at the same time safely.
2. **You lock the decisions** — take their findings and commit to one plan, one set of shared constants, one shape everyone will follow. This locked spine is the thing that keeps the parallel work from drifting.
3. **Several build/write agents in parallel** — each expands one slice of the locked plan. Because the spine is fixed and their slices don't overlap, they move fast and don't step on each other.
4. **One agent checks the whole thing for consistency** — a final adversarial pass over all the parallel work, looking for the seams where two slices disagree.

The locked spine in step 2 is the trick. Many parallel writers cannot stay consistent by good intentions; they stay consistent because they're all reading the same locked decisions. (This is the same "one source of truth" idea from Section 9, applied to your *process* instead of your world data.)

Finally, **handoff notes**, because agent sessions end and you'll lose your place. Keep two short living documents — one saying **CURRENT STATE** (what's true right now: where the code is, what's done, what's open) and one saying **NEXT ACTION** whose very first step is *"re-confirm reality matches this note before doing anything."* On that prototype, when a session was lost, recovery worked precisely because state lived in notes outside the code that re-verified the actual project state at the top before trusting anything. Write the note so a cold-start session re-checks reality first and trusts nothing from memory. Memory goes stale; a note that re-verifies doesn't lie to you.

**The test:** Hand your brief to a fresh agent (or read it as if you were one). Can it tell, without asking you, what to build, what NOT to build, how it'll be judged, what to show you, and when to stop? And when it reports "done," do you have a screenshot or recording you looked at yourself — not just a green checkmark?

**Watch out for:**
- **The builder grading its own homework** — keep an independent reviewer and your own real-device check separate from the agent that built it.
- **Pinning a version number as your contamination guard** — it goes stale, cries wolf, and trains you to ignore it. Check structurally for leaked files instead.
- **Accepting "the tests pass" as proof it plays right** — make it show you working footage, and re-ask "did that actually work?" yourself.

---

## 14. Adapting this to your genre

Everything so far has leaned on visual, spatial examples — cameras, scale, characters. If you're building a card game or a text sim, you might be wondering how much of this is even for you. Answer: the *method* is universal; the *emphasis* is genre-specific. Here's the split.

**Universal — applies to every genre, no exceptions:** turn your idea into one testable question with a real stop condition (Section 2). Build the cheapest *complete* loop before art (Section 5). Put a real person on it before you spend on polish (Section 6). Keep your rules separate from your presentation (Section 8). Keep one source of truth for your world data and make it reproducible with seeded randomness (Section 9). Two-stage review, then stop (Section 12). Direct your agents with a tight brief and a hard do-not-build list (Section 13). Those are load-bearing everywhere.

**Genre-specific — dial the depth up or down:** the heavy chapters on scale, camera, occlusion, character pipelines, and shipping-device speed (Sections 7, 10, 11) matter enormously for a 3D action or city game and *barely at all* for a pure text or card game. Don't perform ceremony that doesn't apply to you. A word game does not need a scale-reference test. Be honest about that and spend the saved time on what your genre actually risks.

Here's what to prove first, per genre — the smallest thing that earns an honest reaction:

- **Action** — a character you control, one threat, input-to-feedback at a smooth frame rate. Prove: does moving and fighting *feel* good? (This genre leans hard on Sections 7 and 10.)
- **Simulation / Management** — one resource, one decision, a consequence you can read. Prove: can a new player form a plan? (Leans on Section 8's clean rules and Section 9's readable state.)
- **Strategy** — one real decision with a real counter. Prove: is it expressive, or is there one obvious best move?
- **Sports / Roster** — evaluate, sign, field, result, with a *tiny* roster. Prove: does it stay clear as the roster grows?
- **RPG** — one build choice, one fight, one payoff. Prove: does progressing feel like it's *yours*?
- **Narrative** — one branch whose consequence a fresh player actually notices. Prove: does the choice create ownership?
- **Racing** — one stretch of track and a handling model. Prove: is it fun *near the limit* of control? (Leans on Sections 7 and 10.)
- **Multiplayer** — two players, one authoritative host, one contested moment. Prove: is it fair and consistent *with lag*? (This is your make-or-break; prove it before content.)
- **Mobile / Touch** — one core interaction sized for thumbs, on a *real* phone. Prove: readable and reachable one-handed? (Leans hard on Section 10 — measure on the actual phone.)
- **Roguelike** — one *seeded* run, a few rooms, death, a little meta. Prove: is run-to-run variety meaningful? (Leans hard on Section 9 — seeded runs are the whole thing.)
- **Puzzle** — one rule set and three handmade puzzles. Prove: is the "aha" reachable and fair, with no guessing?
- **Card / Deckbuilder** — a small deck, a few turns. Prove: is the play expressive, not already solved?
- **City-builder** — one build, simulate, feedback tick. Prove: can players *see* cause and effect? (Leans on Sections 8 and 9.)
- **Social-deduction** — one round of hidden roles. Prove: does the information create useful doubt?
- **Tactics** — one small-grid skirmish. Prove: can players read the board and plan two moves ahead?

Notice the pattern: every genre's "prove first" targets *the one thing most likely to be un-fun or unfair* — the handling in racing, the netcode in multiplayer, the decision space in strategy, the run variety in a roguelike. That's not the flashiest part; it's the *riskiest* part. Point your cheapest complete loop straight at it.

**The test:** For your specific genre, name the one thing that, if it isn't fun or fair, sinks the whole game — and confirm your first prototype points directly at *that*, not at the easy, always-works dressing around it.

**Watch out for:**
- **Performing ceremony from another genre** — a text game doesn't need a scale test; a puzzle game doesn't need a camera pass. Skip what doesn't apply.
- **Prototyping the safe part** — building the part that always works (the menu, the dressing) instead of the risky part (the handling, the netcode, the decision space).
- **Assuming "universal" means "identical depth"** — the method is universal; how deep you go into each section depends on what your genre actually risks.

---

## 15. Common ways this goes wrong (and how to catch it early)

Every trap in this section is real and cost someone real time. For each: the trap, the early warning sign, and the guard.

**Reading a fake-renderer or dev-machine speed as real.** You measure speed in an automated environment or on your fast dev box, see a number, and make a decision on it. *Early warning:* you can't say, out loud, which device produced the number. *Guard:* a number from anywhere but the real target is a floor, not a verdict — get the real reading before you decide (Section 10). On one prototype, a software-render reading of ~11 fps sat next to a real-hardware reading of ~120 for identical code. Trusting the 11 would've killed a design that was more than fast enough.

**Chasing a moving target with a brittle check.** You guard your project by pinning "the other thing is at version X" and alarming on any change. *Early warning:* you're re-pinning the same check by hand, again, for the third time, and it's never actually caught anything. *Guard:* check *structurally* — is any prototype code leaking into the real project? — not by memorizing a version that goes stale the instant the other work advances (Section 13). This is *preventable waste*, not normal cost.

**Letting the "what's drawn" list and the "what blocks movement" list drift apart.** Two separate lists that are supposed to agree, maintained by hand. *Early warning:* you can see something but walk through it, or you're blocked by nothing. *Guard:* one source of truth that both drawing and rules read from; adding a thing to the world adds it to both by construction (Section 9). Also preventable waste.

**Moving something "by eye" and breaking a path.** You nudge a placed object to make a shot look nicer and silently park it on top of a route. *Early warning:* you moved something and *didn't* re-run your checks. *Guard:* never reposition a placed object without re-validating against the same data your checks read (Section 9).

**Catching a scale error late.** Imported art is the wrong size, and nobody notices until it's fully dressed and viewed on the real device. *Early warning:* you've placed new art but never stood it next to a known-size reference on real hardware. *Guard:* always put a known-size reference next to new art and look at it on the actual target device, early (Section 7). On one prototype, characters came in about 1.5x too tall, a bounding-box reading was waved off as a "measurement artifact," and only the owner-on-hardware caught it — after the scene was already dressed. That rework was preventable waste.

**Polishing art before the loop is fun.** You start making things pretty before a boxes-and-capsules version is even a little bit fun. *Early warning:* you're picking colors and you haven't run a single player test. *Guard:* prove player value on the gray-box first; prettier art won't save an un-fun loop, it'll just cost you a month first (Sections 5 and 6).

**Over-documenting a throwaway.** You write pages of docs for a prototype you'll discard, and restate the same fact in five places. *Early warning:* you've written the same number into five different files. *Guard:* single-source each fact, cite where it lives, and keep throwaway docs light (Section 12's freeze-and-move-on spirit). On one prototype, a single speed number was restated across five documents — five places to update, five chances to drift.

**Assuming a cheap character rig is production-ready.** The blocky background crew looks fine, so you assume your close-up hero is handled. *Early warning:* you're describing a rigid, jointed placeholder as if it were a finished, smoothly-deforming hero rig. *Guard:* background characters and hero close-ups are two different pipelines; the cheap one is fine for crowds and a separate, later, higher-fidelity job for heroes — validate it on its own (Section 11). On one prototype a blocky jointed figure was explicitly *good enough* for distant crew and explicitly *not approved* for anything up close; conflating the two would've promised a hero quality that didn't exist.

Here is the distinction that ties the whole section together, because it decides how you should feel when something breaks.

**Normal defects are the expected cost of making things.** Surfaces that flicker where they overlap, an object that vanishes at a weird camera angle, a new asset that renders wrong the first time you integrate it — these show up the moment real art meets a moving camera, and they'll keep showing up no matter how experienced you get. You find them, you apply a standard fix, you move on. Budget for them. Don't feel bad about them.

**Preventable waste is the stuff this handbook exists to stop.** Redoing work because two lists drifted. Re-pinning a brittle check that never caught anything. Discovering a scale error a month late. Restating one fact in five files. These aren't the cost of making things — they're the cost of *not* front-loading a few cheap disciplines. When you hit one, don't shrug it off as "just game dev." Name it, fix the *process* that let it happen, and it won't happen twice.

The skill is telling the two apart in the moment. A flickering surface after art integration? Normal — fix it, move on. A path that broke because you moved a prop by eye? Preventable — and now you know to re-validate every move.

**The test:** When something breaks, you can immediately say whether it's a normal defect (accept it, fix it, move on) or preventable waste (fix the process, not just the symptom). If you're treating preventable waste as "just how game dev goes," you're paying a tax you don't have to.

**Watch out for:**
- **Blaming yourself for normal defects** — flickering surfaces and first-integration art bugs are expected discovery cost, not failure.
- **Excusing preventable waste as "normal"** — drifted lists, brittle checks, and late scale errors are exactly what a little up-front discipline removes.
- **Ignoring the early warning signs** — every trap here announces itself (an unowned second list, a re-pinned check, un-referenced new art). The signs are cheap to notice if you're looking.

---

## 16. A realistic timeline, and what "faster" means

Let's put a real number on "faster," because vague promises help no one.

Here is the evidence. A focused, well-scoped visual proof — an entire vertical slice of a real-time 3D game: camera, a complete moving scene, characters, borrowed dressing, custom identity pieces, and three adversarial review checkpoints — was executed in **one continuous session of a little under five hours.** Not five days. Not five weeks. One sitting. The milestone structure *reads* like a multi-week project, but the record says the "milestones" were review checkpoints inside a single afternoon.

Sit with that, because it reframes the whole handbook. All the gating discipline, the two-stage reviews, the freeze-the-proven-core habit — none of it is heavyweight process that slows you down. It all fit inside one session and is *why* the session produced a trustworthy answer instead of a pile of hopeful code. Heavy discipline and going fast are not opposites. The discipline is what *makes* you fast, by stopping you from building the wrong thing.

So what does "faster" actually mean? It means **learning sooner and wasting less** — not skipping steps. You reach the honest yes-or-no on your idea in hours instead of weeks. You find out on a gray box, for almost nothing, whether the loop is fun. "Faster" is about the *earliness of the verdict*, not about cutting corners to ship sooner.

**What compresses the timeline** — front-load these and you save real time:

- **Front-load your scale, camera, and input standards.** The single most repeated waste on that prototype was fixing scale *late*. Pulled forward to the very start, it removes an entire rework pass and the follow-on bugs that came with it.
- **Front-load your world-data model.** Decide on the one source of truth for positions and obstacles up front, with the checker reading the same data, and you never suffer the drifted-lists rework at all.
- **Use a light structural isolation guard, not a brittle version pin.** Set up the "no prototype files leaked into the real project" check once and it just works; the brittle alternative cost three rounds of pure busywork on that prototype and still ended up broken.

**What you must NOT skip** — these are load-bearing, and cutting them doesn't make you faster, it makes you wrong:

- **The complete gray-box loop.** The whole method rests on proving the loop before art. Skip it and you're back to spending a month on pretty before you know if it's fun.
- **A real-player test on the real device.** The developer loving it isn't evidence. And the owner-on-real-hardware catch (scale, feel, true speed) is exactly the class of problem no shortcut and no automated check will find for you.
- **The make-or-break content survey.** Before the big art push, prove you can actually get or make the pieces that carry your game's identity. On that prototype this survey is what revealed — early and cheaply — that generic assets couldn't carry the identity. Skip it and you learn the same thing expensively, after the push.

With the compressions above folded in, a proof like that plausibly runs in a bit more than *half* the time — the front-loaded invariants remove the reworks that ate the difference. That's the honest shape of "faster": same steps, fewer do-overs.

And the honest **uncertainties**, stated plainly so you don't mistake a fast proof for a finished game. That five-hour session proved the *slice* — it did not build the game. Two costs specifically remain separate and larger: the **hero-character pipeline** (the smoothly-deforming, close-up-quality characters from Section 11) was explicitly *not* validated and could be a big job on its own; and **real integration into the finished game** is its own separate effort, not something a throwaway prototype delivers. A fast, trustworthy *proof* is a genuine, valuable thing. It is not the same as a shipped game, and pretending otherwise is exactly the "misleading success" this whole method is built to prevent.

**The test:** You can point at the parts of your process you *front-loaded* to go faster (scale, world-data, isolation) and the parts you *refused to skip* (the gray-box loop, the real-device player test, the content survey) — and you're honest that a fast proof is a proof, not a finished game.

**Watch out for:**
- **Reading "faster" as "skip the loop or the player test"** — those are the load-bearing steps; cutting them makes you wrong sooner, not done sooner.
- **Mistaking a proven slice for a shipped game** — hero content and real integration are separate, larger costs you haven't paid yet.
- **Skipping the make-or-break survey to "save time"** — you'll learn the same lesson later, at many times the cost.

---

## 17. Putting it all together

Here is the whole method, in order. Nothing new — just the sequence, so you can see the shape of it start to finish.

1. Turn your idea into **one testable question** with a real stop condition.
2. Choose the **cheapest valid prototype form** that can answer it.
3. Write the **prototype brief** — including the hard do-not-build list — before you build anything.
4. Build the **complete gray-box loop**: the whole loop, tiny and ugly, in placeholder shapes.
5. Lock **scale, camera, input, interaction** early, and check them on the real device.
6. Keep your **rules separate from your presentation**, with one source of truth for world data, made reproducible with seeded randomness.
7. Put a **real person on it** — the eight-question player test — before you spend on art.
8. **Borrow the background, build the identity** — check licenses first, survey the make-or-break content before the big push.
9. Run the **two-stage gate** (outside eyes for correctness, you on the real device for feel), give a **clear verdict**, do **one bounded fix pass**, and **stop** — Continue, Defer, Rewrite, or Abandon.
10. If agents are building, **direct them with a tight brief**, check contamination structurally, and make them show you it working.

Now watch it run in two very different genres.

**A small management game.** *Question:* "Can a new player make a meaningful resource decision in under two minutes and read its consequence?" *Prototype form:* a mocked-up screen or even a spreadsheet — no art, no engine, this genre barely touches scale or camera. *Gray-box loop:* one resource, one decision that spends it, one consequence you can plainly read, and a reset. Rules kept separate from the display; the world state in one place; the same numbers driving the screen and the logic. *Player test:* hand it to someone; watch — don't coach. Ask what they thought they were supposed to do, what they actually did, whether the consequence was clear. If they can't form a plan, the decision space is too murky. *Gate:* you (owner) judge whether it *reads*; there's no real device speed issue here, so Stage two is mostly "is it understandable." *Verdict and decision:* if a fresh player forms a plan and reads the consequence — Pass, Continue to a second decision. If the consequence is invisible — Conditional-Pass, fix the readability, re-test. If nobody can ever form a plan even after fixes — that's an honest Abandon, and you've spent an afternoon instead of a season.

**A small action game.** *Question:* "Does moving and hitting things feel good with one character, one threat, and responsive controls?" *Prototype form:* an engine sandbox with boxes and capsules — this genre leans *hard* on scale, camera, input, and real-device speed. *Gray-box loop:* one capsule you control, one threat that can hurt you, input-to-feedback at a smooth frame rate, a failure state, and a reset. Lock the scale (a known-size reference next to your capsule, checked on the real device), the camera distance, and the control response *first* — before any environment art. Put the fps counter on screen from frame one. *Player test:* watch someone play; the question isn't "did they win," it's "did moving feel good, did hitting feel satisfying, did they want to try again." *Gate:* outside eyes confirm the code's clean and isolated; then you, on the *actual target device*, judge feel and true speed — because a smooth number on your dev box is only a floor. *Verdict and decision:* feels good and runs smooth on target — Pass, Continue. Feels floaty — Conditional-Pass, tune the input, re-test. Fundamentally not fun even with tuning — Abandon, cheaply, on a capsule, before you ever paid for art.

Notice how the *same ten steps* produced two completely different-looking processes — a spreadsheet in one case, an engine sandbox in the other; a "does it read?" gate in one, a "does it feel good on the real phone?" gate in the other. That's the method working as intended: universal spine, genre-specific depth.

A closing word, and I'll be honest with you. This method will not make a mediocre idea good. What it will do is tell you — fast, cheaply, and honestly — *which* of your ideas are worth your real time, and get the boring, load-bearing version of a good one playable before you spend a season making it beautiful. Most of the discipline here exists to protect you from the most expensive mistake in game development: falling in love with something that was never going to be fun, and finding out a year and a pile of art too late.

You do not need a big team or years of experience to work this way. You need one honest question at a time, the willingness to let a real person tell you the truth, and the discipline to stop when you've got your answer. Build the cheapest complete thing that can prove you wrong. Let someone play it. Fix only what blocks an honest verdict. That's the whole game. Now go build the ugly version — and find out.

---

## Appendix A — The prototype brief (blank, copy-ready)

Fill this in *before* you build. If you can't fill a line, that's a gap to resolve first.

```
1  PRODUCT QUESTION
   The single falsifiable question this prototype answers.
   (Has a clear pass AND a clear fail. If it can't fail, rewrite it.)

2  TARGET PLAYER REACTION
   The specific reaction a real player must have for this to be a "yes."

3  AUTHORIZED SCOPE
   Exactly what this prototype may build. Nothing implied.

4  EXPLICIT NON-GOALS  (the hard DO-NOT-BUILD list)
   Enumerated, by name. List the temptations you must NOT build.

5  TIMEBOX
   How long this gets before you stop and judge it.

6  REQUIRED SYSTEMS
   The minimum systems needed for the loop to be complete.

7  PLACEHOLDER POLICY
   What stays fake / simplified / absent, and stays that way.

8  EVIDENCE REQUIRED
   What artifact proves it (screenshot / recording / playtest notes).

9  PASS CRITERIA
   What result counts as "yes, continue."

10 STOP CONDITIONS
   Where you halt — including "it passed, now await a decision."

11 REPOSITORY BOUNDARY
   Where the prototype lives and how it structurally CANNOT hurt the
   real project (isolated home; no prototype files leak into the real one).

12 OWNER DECISION REQUIRED
   The specific decision you (owner) must make at the end.
```

---

## Appendix B — The first player test (script)

Hand the person the build. Do NOT explain it. Do NOT coach. Watch what they do, and only ask afterward. Your job is to stay quiet and take notes.

```
Before: say only "play this and think out loud." Nothing more.

Watch silently. Note where they hesitate, where they smile, where
they get stuck, and where they do something you didn't expect.

After they play, ask — in order — and just listen:

1  What did you think you were supposed to do?
2  What did you actually do?
3  What felt satisfying?
4  What felt confusing?
5  What did you expect to happen (that maybe didn't)?
6  What surprised you?
7  Did you want to try again?
8  Was anything stopping you from giving an honest verdict?

Sort what you heard into:
   technical success  (did it run?)
   usability          (could they operate it?)
   comprehension      (did they understand it?)
   fun                (did they enjoy it?)
   emotional value    (did they feel ownership / want more?)
   replay             (did they want another go?)

Remember: YOU loving it is not evidence. Their honest reaction is.
```

---

## Appendix C — Day-one standards (one-screen checklist)

Stand these up at the *start*, not as later patches. Skip the lines that genuinely don't apply to your genre.

```
[ ] One testable question written down, with a real pass AND fail.
[ ] The cheapest prototype form chosen (paper / sheet / sandbox / ...).
[ ] Prototype lives in its own isolated home; can't touch the real project.
[ ] Structural contamination check (no prototype files in the real project) —
    NOT a version-number pin.
[ ] Rules separate from presentation; the renderer/UI owns no truth.
[ ] ONE source of truth for world data; drawing and rules both read it.
[ ] Seeded random only. No raw randomness. No dependence on the wall clock.
[ ] Scale reference (known-size object next to new art) — checked on the
    REAL target device.   (skip for pure text/card games)
[ ] Camera distance + input response locked before environment art.
    (skip where not applicable)
[ ] fps counter on screen from the first build.  (skip for turn-based/text)
[ ] The complete gray-box loop: input, feedback, state change, failure,
    reset, readability.
[ ] Licenses decided up front; provenance logged at download time.
[ ] Hard do-not-build list written, enumerated, by name.
[ ] A CURRENT-STATE note and a NEXT-ACTION note that re-verify reality first.
[ ] Stop condition named: where you halt and await a decision.
```

---

## Appendix D — The other two documents

This handbook has two companions. All three agree and each stands alone.

- **START-HERE** (about one page) — what each of the three documents is and the order to read them: START-HERE first, then the QUICK-START-GUIDE if you want to move *today*, then this full Handbook for the *why* and the depth. It also gives a three-or-four-sentence summary of the whole method.

- **QUICK-START-GUIDE** (a compressed, do-this-then-that version of this exact method) — the same steps as action items, with the prototype brief (Appendix A), the player-test script (Appendix B), and the day-one checklist (Appendix C) inline, so you can run the whole loop from that one document without flipping back here.

If you only have five minutes: read START-HERE. If you have an afternoon and want to build: follow the QUICK-START-GUIDE. If you want to understand *why* each step earns its place — and what it costs to skip it — you're already in the right document.
