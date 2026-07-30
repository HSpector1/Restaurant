# V0 Animation Correction — Decision Log (2026-07-30)
| # | Decision | State | Rationale |
|---|---|---|---|
| AD1 | Re-author deformation-ready rig (not rig PR#6 pose-baked meshes) | Locked (PM) | pose-baked meshes have no skin/joints; would create weak shoulders/hips |
| AD2 | Procedural rig: continuous mesh + subsurf-pre-skin + ARMATURE_AUTO | Provisional | best headless deformation; clean joints still need manual paint |
| AD3 | In-place clips + scripted path movement (no root motion, no nav) | Locked (V0) | keeps mock/visual boundary; readable choreography |
| AD4 | Stop at 3 genuine archived loops this session | Locked | honest scope; PM authorized 3-loop checkpoint; no faked loops |
| AD5 | Perf via RenderingServer counters, not 1/process_delta | Locked | fixes PR#6 review E1; GPU-measured-time unavailable offscreen (flagged) |
| AD6 | Manual deformation pass (~8-14 h) required before loops 4-12 | Proposed | clean shoulders/hips/wrists unreachable procedurally; gates downstream |
