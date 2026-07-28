# Playtest Sourcing Plan (M0)

**Purpose:** A realistic plan for a 1-2 person team to recruit at least five *uncoached* playtesters for the M0 build, treating testers as a scarce, non-free resource.

**Status:** DRAFT — planning/hypotheses only. Only **M0** is authorized for implementation. This document does not authorize building anything; it plans how we will *find humans to test M0*.

---

## 0. Labeling key

Every non-obvious claim is tagged:

- **[VERIFIED]** — grounded in a cited source (see Sources).
- **[ASSUMPTION]** / **[ASSUMPTION — confirm]** — our working guess; confirm before spending money.
- **[OPEN QUESTION]** — unresolved; needs an answer before we lean on it.
- **[OWNER DECISION]** — Howard/Aaron must choose.

---

## 1. Why this document exists

Accepted review finding #6 flagged **playtester sourcing** as an edge gap: the plan assumed testers would simply appear. They will not. For a two-person team (Howard and Aaron) directing AI agents, human attention is the single scarcest input we have — scarcer than compute, scarcer than code. Every tester we burn on a broken build or a confusing session is a tester we cannot re-use for a fresh-eyes read later.

This plan therefore treats testers as **inventory**: finite, costly to acquire, and easy to spoil.

---

## 2. What we are recruiting *for*

The M0 core product question is:

> *Can menu, pricing, staffing, and capacity decisions create multiple understandable and viable restaurant strategies, with visible consequences that make players want to revise their plan and run another service?*

So an M0 tester is not a QA bug-hunter. We need people who will **make decisions, see consequences, and tell us whether they wanted to try again** — and, per accepted finding #4, whether it was actually **fun**, not merely comprehensible. See `M0-TEST-SCRIPT.md` for the moderator protocol and the fun/affect rubric.

**"Uncoached" is the whole point.** A tester who has read the design docs, heard Howard explain "the menu is the strategy," or been told the intended build order is *contaminated* and cannot be used for the M0 comprehension/fun read. Guard this hard: the people closest to us are the easiest to accidentally coach.

---

## 3. Target player profile (screener)

We are building a **single-player, desktop-first, premium restaurant-management simulation** — a spiritual successor in the lineage of Restaurant Empire I/II, adjacent to Chef: A Restaurant Tycoon Game, Big Ambitions, Two Point Hospital, Recipe for Disaster, and PlateUp!. Codename **"Mise"** (not final; never brand it "Restaurant Empire").

**Screen IN — a representative M0 tester:**

- Plays management / tycoon / colony / builder sims on **desktop** (mouse+keyboard), and has finished at least one.
- Is comfortable reading numbers and tables (this is a systems game, not a cozy clicker).
- Can articulate *why* they made a decision, even loosely (needed for think-aloud).
- Has **not** read our design docs and has **not** been briefed on strategy.

**Screen OUT (for the core read):**

- Anyone who worked on or was briefed on Mise.
- People who only play action/shooter/sports titles and dislike spreadsheets — they are a real future audience segment but not the M0 comprehension cohort.
- **[ASSUMPTION]** For M0 specifically, deprioritize pure-console/controller-only players: M0 is a **CLI/terminal build** with no controller support. Controller/Steam Deck matters commercially later ([VERIFIED] Deck verification and controller support materially affect management-sim sales — accepted finding #6 / market context), but it is out of scope for the M0 read.

**One-line screener question (reusable):**
> "Roughly how many hours have you put into management or tycoon games like Two Point Hospital, Big Ambitions, RimWorld, or a restaurant/city builder in the last year, and did you play them on desktop?"

Answers of "dozens+ on desktop" = strong fit. "Never / only on console" = weak fit for M0.

---

## 4. The build we are handing them: an M0 CLI / headless problem

**Critical constraint:** M0 is a **C#/.NET deterministic simulation core with a CLI/terminal front end.** There is no GUI, no installer, no store page. This shapes every distribution choice below.

Implications, and how we deal with them:

| Problem | Mitigation |
|---|---|
| A raw terminal binary looks like malware to a normal player. | Ship a **self-contained single-file build** (`dotnet publish` self-contained, per-OS) so there is **no .NET install step**. Zip it with a one-page `HOW-TO-RUN.txt` (double-click / right-click→Open on macOS Gatekeeper, `chmod +x` note for Linux). |
| CLI intimidates non-technical testers. | For remote/unmoderated testers, prefer a **hosted terminal session** (see below) over asking them to run a binary. For friends/local, do it **moderated over a screen-share** so we drive the terminal setup and they drive the decisions. |
| Gatekeeper / SmartScreen will block an unsigned binary. | **[ASSUMPTION — confirm]** We will not code-sign for M0 (cost + cert hassle). Instead, moderated sessions or hosted terminals sidestep the OS-trust prompt entirely. |
| We need to see *behavior*, not just hear opinions. | Prefer **moderated screen-share** for M0 so the moderator can log observed behavior live (finding: observed vs stated must be separated — see test script). |

**Distribution options, cheapest-trust-first:**

1. **Moderated screen-share (default for M0).** Tester joins a video call; **we** run the build on our machine or theirs via screen-control, they call the shots and think aloud. Zero install trust problem, maximal observation. Best signal, highest moderator cost (our time).
2. **Hosted terminal / web-shell.** Run the M0 binary on a small VM and expose it through a browser terminal (e.g., a `ttyd`/`gotty`-style shell or a container-per-session) behind a one-time link. **[ASSUMPTION — confirm]** feasibility and cost; good for unmoderated remote where we cannot ask a stranger to run an unsigned binary. **[OPEN QUESTION]** does exposing a shell to the internet create an abuse/security surface we must sandbox? (Yes — one-time link, disposable container, no host FS access.)
3. **Direct binary + `HOW-TO-RUN.txt`.** Zip via a private link (see IP note §8). Only for **technically comfortable** testers who pass a "are you OK running a terminal program?" pre-check.

---

## 5. Channels

Five channels below. For each: recruitment method, expected cost, scheduling, build distribution, and screening. **Costs are per accepted-finding discipline — no fabricated figures; ranges are labeled.**

### Channel A — Friends who did *not* read the design docs

- **Recruitment:** Direct ask from Howard/Aaron's own network. The catch: **you must find friends who are genuinely uncoached.** Keep an explicit "do-not-ask" list of anyone who has heard the pitch.
- **Expected cost:** **[ASSUMPTION]** ~$0 cash; cost is *social capital* + our moderator time (~45-60 min/session). Cheapest channel, but the **scarcest supply of truly uncoached people** and the highest coaching-contamination risk.
- **Scheduling:** Text/DM, pick a slot directly. Fastest to schedule.
- **Build distribution:** Moderated screen-share (option 1). We drive the terminal.
- **Screening:** Apply the §3 screener honestly. A friend who never plays sims is a weak-fit *and* likely to be polite rather than truthful — a double failure mode. **Guard against politeness bias**: friends over-praise. Weight their *observed behavior* far above their stated opinion.

### Channel B — Tycoon / management-game Discords

- **Recruitment:** Post in playtest/feedback channels of servs for adjacent games (management-sim communities, tycoon-game hubs). **Read each server's rules first** — many ban unsolicited recruitment; use only servers that permit it or ask a mod. **[OPEN QUESTION]** which specific servers allow paid/unpaid playtest recruitment — build a small allow-list before posting.
- **Expected cost:** **[ASSUMPTION]** $0-$25/tester if we offer a small thank-you (a few dollars gift code, or a future key). Cash-optional; goodwill-driven.
- **Scheduling:** Async signup form → we book moderated slots, or run unmoderated via hosted terminal.
- **Build distribution:** Hosted terminal (option 2) for reach, or screen-share for the best-fit volunteers.
- **Screening:** Naturally high fit — these people already play the genre — but skew toward *enthusiast/expert*, which can *underweight* first-timer confusion. Balance with at least one genre-lighter tester.

### Channel C — Permitted subreddits

- **Recruitment:** Post where the rules explicitly allow playtest recruitment (e.g., dedicated playtesting/gamedev-recruitment subs and any game-specific sub that permits it). **Do not spam general game subs** — most forbid self-promo and will remove/ban.
- **Expected cost:** **[ASSUMPTION]** $0 cash + our time to write a compliant post and vet respondents. Moderate scheduling overhead (strangers flake).
- **Scheduling:** Screener form linked in the post → book confirmed fits only. Expect **[ASSUMPTION]** a high no-show rate; over-recruit by ~2x.
- **Build distribution:** Hosted terminal (strangers, unsigned-binary trust problem); screen-share for the strongest fits who agree to a call.
- **Screening:** Screener form is mandatory here — Reddit surfaces a lot of off-target volunteers. Filter hard on the §3 desktop-sim question.

### Channel D — Paid remote-playtest platforms (PlaytestCloud / UserTesting)

- **Recruitment:** Their panels. You define an audience, they recruit; results come back as recordings + surveys.
- **Expected cost:**
  - **PlaytestCloud:** priced in **Video Tokens** — most standard single-session playtests are **~1 token/player**, advanced targeting from ~1.5 tokens; token bundles come via subscription tiers (**Professional Basic ~$1,175/mo billed yearly / 120 tokens/yr** and up), with an **Indie Pass** for studios under $1M revenue. [VERIFIED — PlaytestCloud pricing page / G2, 2026] Effective per-tester cost depends entirely on the plan; **[ASSUMPTION — confirm]** the Indie Pass is the only tier that makes sense for us, and we should price it directly before committing.
  - **UserTesting:** does **not** publish per-session pricing; sold as **annual contracts commonly $25k-$35k minimum** for a first contract, median north of ~$40k/yr. [VERIFIED — Vendr / UserIntuition, 2026] **This is almost certainly out of budget for a two-person team.** Generic panels also skew toward general consumers, not sim enthusiasts.
  - Rule of thumb for *ad-hoc* paid testers elsewhere: **[ASSUMPTION]** ~$30-$80 per unmoderated session, more for a specialized audience. [VERIFIED — general user-testing cost ranges, Articos/UXtweak 2026]
- **Scheduling:** Platform-managed; results in **[ASSUMPTION]** days, not hours.
- **Build distribution:** **This is the hard part for a CLI build.** These platforms expect a URL or an installable app, not a terminal binary. → We must expose M0 through a **hosted terminal/web-shell** (option 2) and give the platform a plain link. **[OPEN QUESTION]** confirm the chosen platform can point participants at an arbitrary web URL and record their screen while they use it.
- **Screening:** Best *targeting* controls of any channel (age, genre, spend), but **[OWNER DECISION]** whether M0 is worth paid spend at all, given that a CLI build is a poor fit for these platforms and M0's real question is *fun/comprehension* best read by a live moderator. **Recommendation:** defer paid platforms to a later, GUI-having milestone; use them for M0 only if free channels cannot yield 5 fits.

### Channel E — Local gamedev / university groups

- **Recruitment:** Local IGDA-style meetups, university game-dev clubs, game-design courses (offer to be a "bring your build" night). In-person is high-signal and high-trust.
- **Expected cost:** **[ASSUMPTION]** ~$0 cash + travel/time; maybe pizza. Access depends on Howard/Aaron actually having a local group within reach. **[OPEN QUESTION]** do we have one?
- **Scheduling:** Tied to the group's meeting cadence — **least flexible**, plan weeks ahead.
- **Build distribution:** In-person, on **our laptop** (moderated) — completely sidesteps the install/trust problem. Ideal for a CLI build.
- **Screening:** Gamedev crowds are systems-literate (good) but can slip into *designer-critique* mode ("here's how I'd build it") instead of *player* mode. Redirect them to think-aloud *play*, not design feedback.

---

## 6. Channel comparison at a glance

| Channel | Cash cost [ASSUMPTION unless noted] | Uncoached supply | CLI-build fit | Signal quality | Scheduling speed |
|---|---|---|---|---|---|
| A. Uncoached friends | ~$0 | Low (contamination risk) | High (moderated) | Medium (politeness bias) | Fast |
| B. Tycoon Discords | $0-$25/tester | Medium-High | Medium (hosted term) | High (on-genre) | Medium |
| C. Permitted subreddits | ~$0 | High | Medium (hosted term) | Medium (flake risk) | Medium |
| D. Paid platforms | High (see §5D) [VERIFIED ranges] | High (targeted) | **Low** (no CLI support) | High but pricey | Slow |
| E. Local gamedev/uni | ~$0 | Medium | **High** (in-person) | High | Slow |

**Recommended M0 mix:** lead with **A + B + E** (near-zero cash, good CLI fit); use **C** to top up to five; treat **D** as a deferred/last-resort. This keeps M0 testing effectively free-in-cash and spends our real scarce resource — moderator time — where it yields the most behavioral signal.

---

## 7. Minimum-viable N (if five representative testers are unreachable)

Five is the target. It is not sacred. Guidance:

- **[VERIFIED — usability rule of thumb]** ~5 users surface the large majority of *usability* problems in a system; this is a well-known heuristic (Nielsen). M0 is partly a comprehension/usability read, so five is a defensible target.
- **Minimum viable N = 3** *if all three are genuinely representative and uncoached.* Three on-target testers who independently reach the same comprehension/fun verdict is a stronger signal than five where three are off-profile friends being polite.
- **Quality gate over quantity:** **[OWNER DECISION]** we would rather ship the M0 verdict on **3 good-fit uncoached** sessions than on 5 where fit is compromised. Document exactly who tested and their fit in each report.
- If we cannot reach even **3** good-fit testers, that is itself a finding: **stop and report** that M0 could not be validated for lack of representative testers, rather than validating on a non-representative sample. **[OWNER DECISION]** on whether to then pay for Channel D to reach N=3.

---

## 8. IP-exposure note for a pre-release build

We are handing a pre-release build of a **premium** product to strangers. Minimize exposure:

- **No source, ever.** Ship compiled binaries only. The deterministic sim core and any tuning tables are competitive substance — never distribute source or config we would not want a competitor to see.
- **Prefer moderated / hosted-terminal delivery** (options 1-2) over handing out downloadable binaries. A binary that leaves our control can be redistributed, decompiled, or leaked. A hosted session leaves nothing on the tester's machine.
- **If we must ship a binary:** private, expiring links (not a public URL); a build watermarked with a per-tester tag so a leak is traceable; **[ASSUMPTION — confirm]** whether we ask for a lightweight click-through NDA/"please don't share or stream this build" agreement — heavy NDAs kill goodwill and are hard to enforce against strangers, so keep it a **plain-language request, not a legal cudgel** for M0.
- **No streaming/recording of the build without our OK for a pre-release milestone** — and no *tester*-side recording of the build's contents. (Separately, *our* recording of the *session* requires **their** consent — see `CONSENT-AND-DATA.md`.)
- **Assume any pre-release build may leak.** Do not put anything in the M0 build (unreleased brand, roadmap, real financials) that would hurt us if screenshotted. M0 is a CLI sim of one restaurant; keep it that way.
- **[OPEN QUESTION]** at which milestone (M1? M2?) does the exposure calculus justify code-signing + a real click-through agreement? Revisit before the first GUI build goes to strangers.

---

## 9. Open questions & owner decisions (rollup)

- **[OWNER DECISION]** Is any paid-platform spend authorized for M0, or is M0 strictly free-channel? (Recommendation: free-channel only.)
- **[OWNER DECISION]** Minimum viable N floor — is 3 acceptable, and what happens if we can't reach 3?
- **[OWNER DECISION]** Do we ask for a plain-language "don't share this build" agreement, and at which milestone does that harden?
- **[OPEN QUESTION]** Which Discords/subreddits actually permit playtest recruitment? (Build the allow-list before posting.)
- **[OPEN QUESTION]** Hosted-terminal feasibility, cost, and sandboxing for a headless build exposed to strangers.
- **[OPEN QUESTION]** Do Howard/Aaron have a reachable local gamedev/university group?

---

## Sources

- [PlaytestCloud — Pricing](https://www.playtestcloud.com/pricing)
- [PlaytestCloud Pricing Overview — G2](https://www.g2.com/products/playtestcloud/pricing)
- [UserTesting Software Pricing & Plans 2026 — Vendr](https://www.vendr.com/marketplace/usertesting)
- [UserTesting Pricing in 2026 — UserIntuition](https://www.userintuition.ai/reference-guides/usertesting-pricing/)
- [User Testing Cost: The Honest Breakdown (2026) — Articos](https://www.articos.com/blog/user-testing-cost)
- [UserTesting Pricing in 2026 — UXtweak](https://blog.uxtweak.com/usertesting-pricing/)

*Nielsen "~5 users find most usability problems" is cited as a widely-known heuristic, not from a fresh fetch above — treat as a rule of thumb.*
