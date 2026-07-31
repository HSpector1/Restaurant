# Loop 6 — DECISION

## Loop 6 Verdict: **Fail**
## Action: **Targeted remediation** (then re-review; do NOT authorize Loop 7 yet)

## Why Fail (not Conditional-Pass)
The loop's **stated purpose** — the entrance + table-turn state must read at the default management
overview, primarily through behaviour rather than the HUD — is **not met**. Independent gameplay-readability
review is explicit: with the HUD off, the physical scene reads only as "the front is crowded"; the *why*
(dirty/reset bottleneck), host-vs-busser roles, and turnover-vs-simply-full all rely on the readability
pips / presentation bar. Eleven of thirteen gate categories are below bar and **six fall below the
critical-3 floor** (dirty-table 1.5, busser-at-overview 1.5, host-at-overview 2.0, host/turnover-failure
2.0, busser-action 2.5, table-turn 2.5). Per §14 "no critical category may fall below 3" and §20 stop
conditions (host/busser role <4; dirty tables colour-dependent; reset reads as instant swap at overview;
host overload not distinct from idle; busser overload not distinct from normal cleaning; tub not
hand-gripped) — several stop conditions are triggered. Scores are not inflated and the bar was not lowered.

## What is sound and should be PRESERVED (do not redo)
- Host + busser characters build on the accepted hybrid foundation; all authored clips export.
- **No regression** in Loop 5 work (server tray, cook tool, customer sit/eat/seek, LOD1, healthy-service).
- Pipeline reproducibility (4.5), Godot reliability (4.5), overall deformation (4.0) all pass.
- Performance is honest and shows no blowup (10-char cast 166k tris / 590 draw calls; LOD1 −24.8%).
- The bus-tub, clipboard, and table-state-lineup props are reusable; the queue-density delta is a real win.

## Targeted-remediation path (the specific, addressable fixes)
1. **Table carries its own state at overview + in greyscale (root cause).** Replace tiny tabletop props
   as the primary cue with a bold, silhouette/value-level physical difference per state that survives
   zoom-out and desaturation — e.g. dirty = a tall dark dish-stack + clearly knocked-askew chairs (big
   displacement) + stripped surface; being-cleaned = busser+tub committed at the table; reset/available =
   neat low settings + squared chairs. Verify greyscale AND at the management camera, not just close-up.
2. **Host costume identity.** Give a real formalwear silhouette cue (proper waistcoat/collar) in clean
   family-consistent solid shading; remove the ragged white-to-blue hem seam and the orphan shoulder-cap
   "pad". Make host read without the clipboard.
3. **Busser body identity + pose-distinct actions.** Add on-body cues (rolled sleeves/rag/half-apron) so
   the busser reads without the tub; make **wipe** a flat repeated horizontal hand-plane over a table
   surface (distinct from reach/clear) and separate tubhold from tubcarry.
4. **Two-handed tub actually gripped.** Socket to `hand_l` (or a two-hand/midpoint) with both hands' fingers
   closed on the handles; verify on the walking bake, not only the static closeup.
5. **Host/busser must read at overview**, not only in close-up — larger role-coded silhouette cues.

## Standing constraints honored
No PR merged. No `.cs`/`src`/`tests`/M0/backend touched. M1 not begun. No human test. No production
AI/pathfinding/seating logic (all choreography scripted; snapshot controls table state). Superseded
procedural Loops 1–3 retained. Raw Quaternius mesh git-ignored; only derivatives committed. This is
**6 of a minimum 10 loops (target 12 not complete)**. Loop 7 NOT begun — awaiting the Art PM decision.
