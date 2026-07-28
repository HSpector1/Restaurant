# Consent & Data Policy (Playtests + Future Telemetry)

**Purpose:** A lightweight, honest consent and data-handling policy for M0 playtests — and the standing rule for any telemetry we might ship in the game later.

**Status:** DRAFT — policy/planning. Only **M0** is authorized for implementation. This policy governs how we treat *people's data* during M0 testing, and pre-commits the principles for any future shipped-game telemetry. It authorizes no data collection by itself; it constrains what we may collect *if and when* we collect at all.

---

## 1. Principles (non-negotiable)

These hold for M0 sessions today and for anything the shipped game might ever measure:

1. **No telemetry or session recording without explicit consent.** No screen capture, no audio, no keystroke logging, no "quietly note what they did" — nothing recorded — until the person has said yes, out loud or in writing, to that specific thing.
2. **Documented purpose.** Before we collect anything we write down *why* we need it and *what question it answers.* If we can't state the purpose, we don't collect it.
3. **Minimum necessary.** We collect the least data that answers the question. We do **not** collect real names, contact details, precise location, device fingerprints, or anything about the person beyond what the M0 read requires.
4. **Defined retention.** Every kind of data has a stated shelf life and is deleted at the end of it. No indefinite hoarding.
5. **A way to decline — and to withdraw.** A person can refuse recording and still take part (moderator just takes written notes instead), and can ask us to delete their data afterward. Declining costs them nothing.

---

## 2. What we collect at M0, why, and for how long

| Data | Why (purpose) | Necessary? | Retention [ASSUMPTION — confirm] |
|---|---|---|---|
| Session **screen + audio recording** | Re-watch observed behavior vs. stated opinion (test script §3) | Only *with* consent; notes-only if declined | Delete raw recording **≤ 60 days** after the report is written |
| **Behavior notes / report** (`reports/`) | The actual M0 findings | Yes | Keep — but **pseudonymized** (tester-tag, not name) |
| **Tester tag** (e.g., `T-07`) | Link a report to a session without storing identity | Yes | Keep (non-identifying) |
| **Screener answers** (genre hours, desktop y/n) | Confirm fit to target player (sourcing §3) | Yes | Delete **≤ 30 days** after session |
| **Contact info** (email/Discord handle to schedule) | Scheduling only | Minimal | Delete **≤ 30 days** after session; never stored in the report |
| Real name, address, payment/PII | — | **No — do not collect** | n/a |

**Rules that follow from the table:**

- Reports in `docs/playtests/reports/` use a **tester-tag, never a real name.** Keep any tag→identity mapping *out* of the repo (repo is source of truth for findings, not for people's identities).
- Raw recordings live **outside the repo** and are deleted on the retention clock above.
- **[OWNER DECISION]** confirm the exact retention windows (30/60 days are our proposed defaults).

---

## 3. Reusable consent blurb (say aloud or paste before a session)

> **Before we start — quick consent.**
> This is a playtest of an early build. I'd like to **record the screen and our voices** so I can review how the game played afterward. I'm interested in *what the game does and doesn't communicate* — not in judging you; there's no right or wrong.
>
> **What I'll record:** the screen and our audio during this session.
> **Why:** so I can re-watch what happened and write up what worked and what confused people.
> **What I won't collect:** your real name, contact info beyond scheduling, or anything else about you. Notes are labeled with a code, not your name.
> **How long I keep it:** the recording is deleted within about 60 days once I've written my notes; scheduling contact info is deleted within about 30 days.
> **Your choice:** you can say **no to recording** and we'll do exactly the same session with me just taking notes. You can also change your mind partway through, and you can ask me to delete your data afterward — no reason needed.
>
> **Is it okay to record? (yes / no)**

If the answer is **no**: proceed notes-only. Do not record. Do not treat declining as a problem.

---

## 4. Standing rule for FUTURE shipped-game telemetry

We are not building telemetry now — **only M0 is authorized**, and M0 has no shipped telemetry. But accepted review finding #6 named telemetry consent as a gap, so we pre-commit the rule so nobody "just adds analytics" later without thinking:

- **Opt-in is the default posture we design toward.** [OWNER DECISION] whether launch telemetry is strictly opt-in or opt-out — but if opt-out, it must be **clearly disclosed on first run with a one-click off**, never buried.
- **Opt-out must always exist and always work** — a single, obvious toggle that fully stops collection.
- **Minimum-necessary and purpose-documented** apply exactly as in §1. Telemetry answers a *named product question* (e.g., "which strategies do players actually run?") or we don't collect it.
- **No PII in gameplay telemetry.** Aggregate/pseudonymous events only; no names, no precise location, no cross-product identifiers.
- **EU-data awareness.** [ASSUMPTION — confirm] a desktop game sold on Steam will reach EU players, which brings **GDPR**-style obligations (lawful basis, disclosure, deletion/access rights, data-minimization). We do not need to solve this now, but any telemetry design must be reviewed against it *before* it ships. Treat "we'll figure out GDPR later" as a blocker, not a footnote.
- **[OPEN QUESTION]** which platform/analytics tooling (if any) we would use, and whether it can honor deletion requests and EU residency — must be answered before a single telemetry event ships.

---

## 5. Open questions & owner decisions (rollup)

- **[OWNER DECISION]** Confirm retention windows (proposed: recordings ≤60d, screener/contact ≤30d).
- **[OWNER DECISION]** Future shipped telemetry: opt-in vs. clearly-disclosed opt-out.
- **[OPEN QUESTION]** Where do raw recordings and the tag→identity map live (outside the repo, access-controlled)?
- **[OPEN QUESTION]** GDPR/EU-data path for any future telemetry — tooling that supports disclosure, deletion, and residency.

---

*This policy pairs with `M0-TEST-SCRIPT.md` (which requires consent before recording) and `PLAYTEST-SOURCING.md` (IP-exposure note §8 covers protecting the build; this file covers protecting the person).*
