# Loop 5 — Independent Critique (two rounds)

Three independent critics (art / readability / technical) reviewed the rendered evidence and
the pipeline code. Their findings drove a refinement pass; a fourth independent critic then
re-reviewed the changed items. Nothing below is self-scored — these are the independent verdicts,
recorded verbatim in substance including the parts that fail.

## Round 1 — initial independent critiques

### Art critic — style-compatibility 3.6 / 5 (target 4.2, NOT met)
- Population variation real but shallow: concentrated in torso color + hair; **legs uniformly
  tan**, faces blank. "Closer to jersey-swapping than a cast of individuals."
- **Biggest art risk: the chest garment reads as a hard, floating, boxy debug panel** that does
  not wrap the torso — exactly the placeholder look to avoid.
- Customers ARE clearly distinct from crew (not "server minus apron"). Palette & soft forms do
  belong to the warm restaurant world.

### Readability critic — action 3.0 / 5, role 3.5 / 5
- SEEK reads (single high arm, best action). Seated-idle reads.
- **EAT is AMBIGUOUS** — hand stalls at chest holding nothing; does not read as eating.
- **IMPATIENT is WEAK** — both-arms-outward collides with SEEK; reads as a shrug/confusion.
- Server tray reads in closeup; not verifiable at hero distance.

### Technical critic
- SIT **PASS** (4/5) — feet on floor, hips/knees plausible, shadow contact, no float/sink/collapse.
- DEFORM **PASS** (4/5) — clean single-bone weights; clothing bends with the leg; minor cylinder
  interpenetration at the inner knee (cosmetic).
- PROP GRIP **CONCERN** (2/5) — fingers genuinely curl but **the tray is a floating prop the hand
  clips through; the fingers close on empty air.** Gesture, not contact.
- LOD **PASS** (4.5/5) — LOD0/LOD1 visually equivalent in sit and seek; rig+skin+clips+sit preserved.
- PIPELINE **PASS** (4/5) — the hold-all-bones/overlay-delta approach is correct and reproducible;
  docstring slightly oversells "overlay" (interior frames are linear-interpolated); base-clip
  name match is fragile (mitigated by exact/`_Loop` preference).
- PERF **honest** — real geometry cost; `gpu_ms/fps=unavailable` is honest disclosure, not fabrication.

## Refinement pass (in response to Round 1)
- **Prop grip:** split by role — cook now grips a **cylindrical tool handle in a closed fist**
  (fingers wrap the handle); server carries the tray on a **lighter cupped supporting hand**.
- **Eat:** hand raised to face height with curled food-holding fingers + head tilt.
- **Impatient:** retargeted to a **two-arm open-palm exasperated shrug**, distinct from SEEK's
  single overhead raise.
- **Population:** added **per-customer trouser-color variation** (charcoal/tan/blue/grey).
- **Not addressed** (deliberately, per PM "Loop 5 is not clothing polish"): the chest-garment
  silhouette. Carried forward.

## Round 2 — independent re-review of the changed items
- PROP-INTERACTION **BETTER → 3.5 / 5.** Cook's fist convincingly wraps the handle; server tray
  reads as carried but still clips the hand / lacks a clean rest point. (Up from 2.0.)
- ACTION-READABILITY **BETTER → 3.5 / 5.** **Impatient-vs-seek collision decisively resolved**
  (two-arm shrug vs single overhead raise). Eat reads as toward-mouth but stops short with no
  food prop — legible, not unambiguous. (Up from 3.0.)
- POPULATION-VARIATION **BETTER → 4.0 / 5.** Trouser variation is real; standing lineup reads as
  distinct outfits. Caveat: palette recycles (V3≈V6, V1≈V5) → ~4–5 distinct individuals, not 6.
- STYLE-COMPATIBILITY **3.5 / 5 (target 4.2, still NOT met).** The floating boxy chest panel is
  unchanged and remains the weakest link.

**Residual (carried forward, honestly unmet):** server-tray clean contact; an eat food-prop;
the chest-garment silhouette (wrap the torso, add neckline/shoulders).
