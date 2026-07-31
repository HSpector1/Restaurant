# Loop 5 — DECISION

> **UPDATE after targeted remediation (`remediation/REMEDIATION.md`):** the three carried-forward
> gates were fixed and independently re-reviewed — prop interaction **4.3**, action readability
> **4.2**, style compatibility **4.4**, all ≥ bar, no regression. With those cleared, **Loop 5 now
> meets all gate thresholds (Pass).** The original Conditional-Pass rationale below is retained for
> the record. Loop 6 remains not-yet-authorized pending owner sign-off.

## Verdict (original 89aed1f): **Conditional-Pass**

## Action: **Defer** (do not auto-authorize Loop 6; owner decides whether to accept the 3.5s or
require the carried-forward fixes first)

## Rationale
The core Loop-5 gates — the ones the PM named as "the actual gate" — are met:

- **Animated customers** ✓ — a complete customer character on the hybrid foundation, with an
  authored seated action language (idle / eat / seek / impatient) plus reused enter/sit/leave.
- **Sitting** ✓ (4.0) — clean, no float/sink/collapse; the hard gate holds.
- **Population variation** ✓ (4.0) — deterministic, reads as distinct outfits/people.
- **Prop gripping** — proven in principle (cook fist wraps a tool handle), but the server tray
  contact is imperfect → 3.5, below the 4.0 bar.
- **One functioning LOD** ✓ (4.5) — animated LOD1 preserves skeleton/skin/clips/sit/identity.

Three items sit below their bars and are reported without inflation: **prop interaction 3.5**,
**customer action readability 3.5**, **style compatibility 3.5** (target 4.2). Per the PM's own
stated trigger — *"if prop interaction stays <4 … report Conditional-Pass honestly rather than
inflate"* — the correct verdict is Conditional-Pass, not Pass.

This is **not a Rewrite**: the pipeline is sound, the sit/LOD/deformation/variation gates pass,
and the two failing readability items improved materially in a single refinement pass (prop 2.0→3.5,
action 3.0→3.5, the impatient/seek collision fully resolved). The shortfalls are bounded polish,
not structural.

## Carried forward (explicitly unmet, for the owner's decision)
1. **Server tray contact** — rest the tray cleanly on the hand (no clip/float). Highest-value fix
   for the prop-interaction bar.
2. **Eat food-prop + hand-to-mouth** — socket a small food item and close the last gap to the
   mouth so eat reads unambiguously.
3. **Chest-garment silhouette** — reshape the torso panel to wrap the body (neckline/shoulders)
   so it stops reading as a floating boxy slab. This is the single biggest lift toward the 4.2
   style bar. (Intentionally deferred this loop per "Loop 5 is not clothing polish.")
4. **Population palette spread** — de-duplicate V3≈V6 and V1≈V5 for a richer crowd.

## Standing constraints honored
No PR merged. No backend / M0 / `.cs` / `src` / `tests` touched. M1 not begun. No human test run.
No production AI/navigation (the mini-scene is a scripted, deterministic timeline). Superseded
procedural Loops 1–3 retained as evidence, not resumed. Raw Quaternius mesh remains git-ignored;
only customized derivatives are committed. This is **5 of a minimum 10 loops** (target 12).
