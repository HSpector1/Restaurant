# Loop 4 — Critique (lead; independent queued)
## Working
- **Deformation (body): clean.** The UAL 65-bone rig sits/walks/reaches with natural shoulder/
  hip/knee/ankle deformation (proc-vs-hybrid-sit: hybrid = clean seated chef; procedural = crude crouch).
- **Skinned clothing deforms with the rig** — per-leg trousers bend at the knees when sitting
  (hybrid-sit); the earlier boxy version was fixed (tapered top, real toque band+puff, split trousers).
- **Customized, not untouched Quaternius:** distinct Server (blue top + hair) vs Cook (white coat +
  toque); skin tones, palette, eyes. Roles read at a glance (hybrid-role-lineup).
- **Godot: 65-bone Skeleton3D + 43 clips import & play; runtime in the restaurant works** (hybrid-runtime).
- Validator: all 4 GLBs skin=1/65 joints/43 clips/weighted clothing.
## Defects (honest — style is at the bar, not above it)
1. **Faces minimal** (eyes only; no nose/mouth) — heads still read semi-blank at close range.
2. **Midriff gap / stubby sleeves** — the top ends above the waist; sleeves are short cones.
3. **Hair/toque are rigid (bone-parented), not skinned** — fine for head, but hair doesn't sway.
4. **Tris ~15.5k/char** (UAL body + clothing) — heavier than procedural; **LOD needed** before crowding.
5. **Perf counters not captured** in the -s headless context (0 values); needs a windowed GPU-timed pass.
6. Body-profile scale is a uniform XY scale (safe) — true proportion changes would need re-skinning.
