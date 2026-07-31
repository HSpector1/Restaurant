# Loop 6 — Independent Review (four reviewers) + required review-question answers

Four independent critics reviewed the rendered evidence and pipeline code. Findings are recorded in
substance including everything that fails. Nothing is self-scored; nothing was fabricated.

## Character-art review
- **Host role readability 2.5 — FAIL.** Reads as "server-minus-apron with a clipboard." The torso's
  white-to-blue lower hem reads as a *ragged/torn shirt*, not formalwear; a stray white shoulder-cap
  reads as an orphan pad/artifact; the clipboard says manager/inspector more than host.
- **Busser role readability 3.5 — FAIL.** The bus-tub prop is strong and legible, but the body is
  colour-only differentiation — drop the tub and it's a green customer. No rolled sleeves/rag/half-apron
  on the body.
- **Style compatibility 3.8 — FAIL (bar 4.2).** Busser fits the family; the host's jagged two-tone torso
  uses a shading language no other role uses, breaking coherence.
- **Overall deformation 4.0 — PASS (borderline).** Skinning/proportions stable; defects are the hem seam
  and the shoulder-cap "pad", which are modeling/texture not rig.

## Animation-readability review
- **Host action readability 3.5 — FAIL.** check-list & apologetic read; **greet & gesture-to-dining are
  weak/ambiguous**, and greet collides with the busser's reach.
- **Busser action readability 2.5 — FAIL.** tubhold and tubcarry are the same static pose; **wipe does not
  read as wiping** and is indistinguishable from reach/clear. Only the tub prop + standing-vs-seated
  contrast carry any signal.
- **Table-turn storytelling 3.5 — FAIL.** Standing-busser-among-seated-diners reads; the specific
  clear/wipe/reset beat does not read in context and the tub is lost at scene scale.

## Gameplay-readability review (the primary gate)
- **Entrance-queue readability 3.5 — FAIL (near-miss).** Crowd-density delta is the one genuine win, but
  only reads as an A/B against the healthy baseline; a lone overload frame is ambiguous.
- **Dirty-table readability 1.5 — FAIL.** The table itself carries almost no state; dirty/available/reset
  are separated only by tiny tabletop props that vanish at overview and in greyscale.
- **Table-turn storytelling 2.5 — FAIL.** The why-are-guests-waiting causal story does not read at overview.
- **Host/turnover failure at overview 2.0 — FAIL.**
- **Host role at overview 2.0 — FAIL. Busser role at overview 1.5 — FAIL.** Neither is a distinct
  silhouette at management-camera distance.
- **Verdict: overload does NOT read at default overview.** With the HUD off, the only true reading is
  "the front is crowded"; *why* (dirty/reset bottleneck), host-vs-busser, and turnover-vs-simply-full are
  carried by the readability pips / presentation bar — the inverse of the gate.

## Technical-art review
- **Prop interaction 3.5 — FAIL.** Clipboard credible. **The two-handed bus tub is socketed to `spine_02`
  (torso), not a hand** — hands are posed to meet it but do not close on the handles; a reliable-but-
  decoupled choice that will drift on the walking bake. Clears float geometry (~2 cm torso clearance).
- **Overall deformation 4.0 — PASS.** Host vest / busser apron+cuffs / sleeves hold; shared hem artifact
  is pre-existing, not a regression.
- **Pipeline reproducibility 4.5 — PASS.** sample-base-pose + overlay-delta + pinned-walk bake is sound,
  deterministic, Blender-5 safe.
- **Godot reliability 4.0 — PASS.**
- **REGRESSIONS: NONE.** server-tray, cook-tool, customer sit/eat/seek, LOD compare, healthy-service all
  intact (Loop-5 assets unchanged; role branches cleanly gated).
- **Perf honesty: verified.** LOD1 24.8% reduction exact; per-char cost identical Loop5↔Loop6; gpu/fps
  caveat honest.

## Required review-question answers (§13), judged HUD-off at overview
1. Host reads without a label? **No** at overview (clipboard-in-a-crowd; costume weak).
2. Busser reads without a label? **Only via the tub prop**, not the body; not at overview.
3. Entrance queue understood spatially? **Partly** — crowd density reads as A/B, not in isolation.
4. Can the viewer see WHY guests are waiting? **No** at overview — open-but-dirty is sub-pixel.
5. Dirty vs clean without colour? **No** — fails the greyscale test on the tables themselves.
6. Table reset reads as a process not an instant swap? **Only in close-up**, not at overview.
7. Busser overloaded in the failure sequence? **Weakly** — via a second busser + loaded tub, not clearly.
8. Host occupied rather than idle? **Weakly** — inferred from the crowd, not the host's pose.
9. Kitchen visibly not the primary cause? **Partly** — by absence (calm back-of-house), not affirmatively.
10. Scenario reads at default overview? **No** — only "front is crowded" reads without the HUD.
11. Physical scene doing more explanatory work than the HUD? **No** — table state/why-waiting rely on pips.
