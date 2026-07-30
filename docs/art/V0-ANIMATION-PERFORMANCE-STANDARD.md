# V0 Animation Performance Standard
DO NOT report 1/get_process_delta_time() as GPU perf (the PR #6 review's E1). Use RenderingServer
counters + measured render time. Checkpoint (animated-performance.csv, M3 Max, 1920x1080):
35 skeletons/35 AnimationPlayers, 118 mesh instances, 475 draw calls, 541k primitives, ~291 MB
VRAM, CPU render ~0.25 ms. NOTE: viewport_get_measured_render_time_gpu returned 0.00 offscreen
(context limit) — a true GPU-ms number needs an interactive window / GPU timer query. Perf task:
LOD the 11.8k-tri characters (~541k prims is the main cost driver). Target 60 FPS on the M3 Max
(not min-spec). Draw calls & VRAM are already low.
