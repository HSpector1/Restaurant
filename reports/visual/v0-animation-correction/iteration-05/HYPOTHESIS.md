# Loop 5 — Customer Cast & Interaction Readiness — HYPOTHESIS

**Loop goal (PM framing):** Loop 5 is NOT facial/clothing polish. The actual gate is proving
*animated customers, sitting, population variation, prop gripping, and one functioning LOD.*

## Hypotheses under test

1. **Customer character** — a complete customer can be built on the same hybrid foundation
   (Quaternius UAL CC0 rig/skin/43 clips + custom skinned clothing + bone-parented hair/face)
   as the server/cook, with a casual silhouette that is NOT "a server minus apron."

2. **Deterministic population variation** — sampling `2 body × 3+ skin × 3 hair × 6 palette ×
   2 face(+trouser)` yields a cast that reads as distinct individuals, reproducibly, from seed
   parameters only (no `Math.random`).

3. **Customer animation language** — the seated action set (idle / eat / seek-attention /
   impatient) can be authored on top of the clean UAL `Sitting_Idle` base and read as
   themselves, reusing the 43-clip library for enter/walk/sit/stand/leave.

4. **Sitting gate** — the UAL seated pose survives into every authored seated clip with no
   floating / sinking / collapse. (A broken sit = Loop 5 failure.)

5. **Prop grip** — finger bones can produce an *intentional* grip: a cook's closed fist around
   a tool handle, and a server's cupped hand under a tray.

6. **Animated LOD1** — a Blender-Decimate LOD1 in the 7k–10k range preserves skeleton, skin,
   all clips, the sit, and identity.

7. **Mini healthy-service scene** — a purely scripted, deterministic timeline (no AI / no nav)
   can stage enter→sit→eat→seek→stand→leave for a customer crowd plus a carrying server and a
   cook, along straight paths.

8. **Honest performance** — LOD0 vs LOD1 cost can be measured with real, render-independent
   geometry counts (not a `1/process_delta` fabrication).

## Method
Blender 5.2 headless Python builds the customized derivative GLBs (`tools/blender/build_hybrid.py`);
Godot 4.7 windowed capture harness renders all evidence. Authored clips use a
*sample-clean-base-pose → hold all bones → overlay acting-bone deltas* strategy so an authored
clip can never fall back to the T-pose rest. Raw UAL mesh stays git-ignored; only derivatives commit.
