# Loop 5 — COMPLETION

**Verdict: Conditional-Pass · Action: Defer.** (Full reasoning in DECISION.md; honest scores in
SCORES.md; independent critiques both rounds in CRITIQUE.md.)

## Deliverables checklist

| # | Required | Status | Evidence |
|---|---|---|---|
| 1 | ≥1 complete customer character (hybrid foundation, not server-minus-apron) | ✅ | customer-blender-neutral.png, population-standing |
| 2 | Deterministic variation (body×skin×hair×palette×face + trouser) | ✅ | customer-population-standing.png (V1–V6) |
| 3 | Customer animation language reusing the 43-clip UAL library | ✅ | +Eat/Impatient/SeekAttention authored; enter/sit/leave reuse UAL |
| 4 | Sitting gate — ≥4 customers, no float/sink/collapse | ✅ 4.0 | population-seated, lod-compare-sit, customer-sit |
| 5 | Prop-grip correction via finger bones (tray/tool) | ⚠️ 3.5 | grip-cook-tool.png (fist wraps handle), grip-serve-closeup.png |
| 6 | Hair/headwear socketed & deformation-safe | ✅ | bone-parented to Head; population shots, seek/eat |
| 7 | Clothing correction where materially needed | ⚠️ | trousers fixed to full-leg + varied; chest panel deferred |
| 8 | Animated LOD1 (~7–10k tris, skeleton/skin/clips/sit/identity kept) | ✅ 4.5 | 8,655 tris; lod-compare-sit.png, lod-compare-seek.png |
| 9 | Mini healthy-service scene (scripted enter→sit→eat→seek→leave, no AI/nav) | ✅ | service-front/hero/top.png; mini_service.gd |
| 10 | Full iteration-05 evidence archive | ✅ | this folder |
| 11 | Performance (server+cook+4cust, LOD0 vs LOD1, real counters) | ✅ | perf-lod.csv (29.5% scene tri reduction; honest gpu/fps note) |
| 12 | ≥1 independent critique each (art/readability/tech), failures documented | ✅ | CRITIQUE.md (3 initial + 1 re-review) |
| 13 | One focused commit | ✅ | `art: v0 anim iter 05 build customer and interaction baseline` |
| 14 | PR #8 kept draft/open/unmerged, description updated | ✅ | see PR #8 |

## What was built
- `tools/blender/build_hybrid.py` extended: `customer` role (casual jacket/collar, full-leg
  trousers, face with nose/mouth/brows, hair/cap), `--name/--trouser/--lod` args, deterministic
  variation, and **authored clips** via sample-base-pose→hold-all-bones→overlay-deltas:
  ServeCarry (cupped tray hand), CookHold (fist around tool), seated Eat / Impatient / SeekAttention.
- `mini_service.gd` + MiniService.tscn — scripted, deterministic healthy-service timeline
  (staggered so one frame shows enter/sit/eat/seek/idle/leave), a tray-carrying server, a cook.
- `mini_perf.gd` + MiniPerf.tscn — windowed perf probe reporting render-independent scene tris.
- `prop_socket.gd` — tray vs tool props on hand_r; `hybrid_review.gd` — pop / twoup modes.
- 6 committed customer derivative GLBs (V1–V6) + 1 animated LOD1; rebuilt server/cook grips.
- 18 evidence PNGs + perf-lod.csv + Blender deformation/skeleton/weight renders.

## What honestly fell short (carried forward, not hidden)
- **Server tray contact** clips the hand / lacks a clean rest → prop interaction 3.5 (<4).
- **Eat** reads as toward-mouth, not unambiguously eating (no food prop) → action readability 3.5 (<4).
- **Chest garment** still a flat floating panel → style compatibility 3.5 (target 4.2), deliberately
  deferred per "Loop 5 is not clothing polish."
- Population palette recycles (V3≈V6, V1≈V5) → ~4–5 distinct individuals, not 6.

## Loop accounting & constraints
5 of a minimum 10 loops complete (target 12 not complete). No PR merged. Backend/M0/`.cs`/`src`/
`tests` untouched. M1 not begun. No human test run. No production AI/navigation. Superseded
procedural Loops 1–3 retained as evidence, not resumed. Raw Quaternius mesh remains git-ignored.
