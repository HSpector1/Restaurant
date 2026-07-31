# M1A Playable Visual Graybox — Contract (design lock)

**Branch** `m1a/graybox-ui` off the reviewed M0 sim head `c360ebc` (PR #9). Owner-authorized as a **bounded**
milestone: put the frozen M0 simulation behind a basic clickable interface so it feels like an actual game.
Full M1 production remains **unauthorized**; `main` remains **paused**; ship as a PR the owner merges.

## 1. The one rule
**The M0 sim core is frozen.** `src/RestaurantSim.Core` is byte-identical to `c360ebc` and is not edited.
M1A is a **read model over it**: the UI builds a `ServicePlan`, calls `Forecaster.Compute` and
`ServiceSimulator.Run`, and renders the results. It computes **no** sim truth of its own. If a feature seems to
need a core change, stop and report it (do not fork the sim).

## 2. Stack
Blazor WebAssembly (`src/RestaurantSim.App`), .NET 8, referencing `RestaurantSim.Core` verbatim. Chosen so the
authoritative C# sim runs unchanged in the browser (deterministic, single source of truth), delivered as a URL
the owner opens and future external testers can reach by link — no port, no re-implementation. New project added
to `Restaurant.sln`; `RestaurantSim.Core` / tests untouched (146 tests still green; 61/61 Core scenario tests
confirmed).

## 3. The loop (what M1A delivers — the owner's brief)
1. **Choose a market** — the three `M0Content` scenarios (value lunch / social / enthusiast), with mix + notes.
2. **Build a menu from cards** — the 12 recipes as add/remove cards, grouped by course, showing per-segment appeal.
3. **Adjust prices** — `−/+` buttons per dish (default = suggested price).
4. **Assign employees visually** — the 8 staff as cards with a station selector (Cold/Sauté/Grill/Pastry/FOH/Off).
5. **Set seating** — slider + nudge buttons.
6. **See who it attracts** — a live pre-service "Who you'll attract" panel: per-segment pool / appeal / share of
   crowd / expected arrivals + the plain-language attraction notes + expected covers/revenue/profit range.
7. **Open Restaurant** — commits the plan and runs the frozen sim (`CaptureLog: true`).
8. **Watch a simplified service unfold** — replays the sim's sampled service-log frames on a timer: a dining-room
   of seat dots filling, cooking/queue counts, revenue, and a live service feed. (Coarse ~15-min-frame replay of a
   completed deterministic run — not a live tick engine. Finer/live animation would be a separate, checksum-neutral
   core addition, out of M1A scope.)
9. **Read a clear post-service report** — headline profit/loss, the causal "what happened & why", forecast-vs-actual,
   the guest funnel, expected-vs-actual crowd, by-dish, crowd satisfaction, kitchen pressure.
10. **Revise and play again** — keep the plan, return to planning, or re-run.

The seed is a fixed default (20260728), so a change in the result comes from what the player changed.

## 4. Non-goals (explicit, per the owner)
No city, campaign, decorations, final art, or advanced restaurant construction. No new recipes/segments/markets.
No mods/save/audio. No repeat-visits/reputation/marketing/reservations. No change to sim balance or economics.
This is greybox interaction fidelity only — enough to feel like a game and to test the loop, not a shipped skin.

## 5. Legibility carry-forward
The graybox proactively addresses one PR #9 review note at the **UI layer** (no core change): the attraction panel
carries a one-line caption explaining that a strongly-attracted segment can be a larger share of arrivals than its
baseline pool, so "attracted > pool" does not read as an error. The other review notes (unstaffed-kitchen /
no-mains attraction-note edges, premium whole-service effect, the stale weak-attraction comment) live in the sim
and are out of M1A's frozen-core scope.

## 6. Done criteria
- The full loop (plan → forecast → open → animated service → report → revise) runs in a browser with **no runtime
  errors**, driven by the frozen core. (Verified end-to-end via Playwright against system Chrome.)
- `RestaurantSim.Core` unchanged; solution builds clean (0 warnings); 146 tests still pass.
- Shipped as a PR off `c360ebc`; **not merged**; `main` paused; M1-full unauthorized.

## 7. Review / ship model
Autonomous build → this PR for owner (Howard/Aaron) review and merge. Independent review may follow. `Continue`
from any review authorizes the next bounded step, not full M1. Do not merge, do not begin M1 production, until the
owner says so.
