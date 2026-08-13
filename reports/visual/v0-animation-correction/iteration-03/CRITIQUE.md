# Loop 3 — Critique (lead; independent queued)
## Working
- The restaurant is populated with ANIMATED rigged actors (not static boxes): cooks working the
  line, servers at the pass + walking, customers seated (Sit), a busser, a host. Role reads by
  colour + clip + position. Motion gives the room life (recordings).
- Healthy vs kitchen differ by animated staffing (cook cluster at the congested grill; walker count).
- 35 skeletons + 35 AnimationPlayers run at once: 475 draw calls, 541k prims, ~291 MB VRAM — cheap.
## Defects (honest)
1. **Sit hip compression creases** — the pelvis-down Sit pose creases at the hips (auto-weight
   ceiling; needs manual hip weights/corrective shape). Visible at close range.
2. **Props are child-offset, not bone-attached** — toque/tray/clipboard approximate the hand/head,
   don't track the clip precisely (need BoneAttachment3D). Prop-hand contact is approximate.
3. **No clip blending** (no AnimationTree) — actions hard-switch; walkers still have mild foot slide.
4. **Kitchen-vs-FOH-via-motion not yet fully staged** — this loop staged healthy + kitchen; the
   FOH "food piling / servers overloaded in motion" and host-queue-in-motion tells are Loop 9/10 work.
5. **Overview still busy** — motion helps but reading the *specific* bottleneck at overview via
   behaviour alone is not yet proven (needs the choreography loops 7-10 + blending).
6. **11.8k-tri chars × 35 = 413k char prims** — LOD needed before crowding further.
## Perf-method honesty (review E1)
Used RenderingServer measured render-time (not 1/process_delta). GPU-measured-time returned 0.00
in the offscreen capture context (measurement-context limit); trustworthy signals reported:
draw calls 475, prims 541k, VRAM 291 MB, CPU render ~0.25 ms, 35 skeletons/anim-players. A true
GPU-ms number needs an interactive windowed session or a GPU timer query.
