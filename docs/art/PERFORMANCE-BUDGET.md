# Performance Budget — V0 3D Restaurant Readability Sandbox

**Status:** Exploratory measurement. V0 RECOMMENDS; it does not approve visual
direction, authorize M1, or set production budgets. Those are Howard & Aaron's calls.

This document records the provisional performance budget (§28) and the MEASURED
results captured on a single high-end machine. Read the caveats at the end before
treating any number here as a target or guarantee.

---

## 1. Targets (§28)

The provisional budget the sandbox measured against:

| Parameter | Value |
| --- | --- |
| Reference resolution | 1920 x 1080 |
| Frame-rate target | 60 FPS |
| Frame-rate minimum acceptable | 30 FPS |

At 60 FPS the per-frame budget is 16.67 ms; at the 30 FPS floor it is 33.33 ms.

## 2. Test environment

All numbers were captured under one fixed configuration. They do NOT sweep across
hardware, resolutions, or driver settings.

| Field | Value |
| --- | --- |
| Machine | Apple M3 Max, macOS 26.5.1, arm64 |
| Display | Built-in Retina / ProMotion |
| Engine | Godot 4.7.1-stable (4.7.1.stable.official.a13da4feb) |
| Renderer | Forward+, Metal 4.0 |
| Resolution | 1920 x 1080 |
| VSync | **OFF** (uncapped — see §5) |
| Scene fidelity | Gray-box only (no final art, shaders, VFX, or characters) |
| Language | GDScript only (no C#) |

Reproduce: `tools/v0/capture.sh` (editor scan -> screenshots -> perf probe).
Source data: `reports/visual/v0/performance/performance.csv`.

## 3. Measured results (verbatim)

Reproduced exactly from `reports/visual/v0/performance/performance.csv`.
Columns: `config, actors, mesh_instances, draw_calls, primitives, avg_fps,
worst_fps, avg_frame_ms, worst_frame_ms, video_mem_mb`.

```
config,actors,mesh_instances,draw_calls,primitives,avg_fps,worst_fps,avg_frame_ms,worst_frame_ms,video_mem_mb
empty_restaurant,9,268,671,136926,257,116,3.89,8.65,332.6
healthy_service,32,329,848,399046,358,330,2.79,3.03,338.0
peak_kitchen_full,31,342,758,450408,322,72,3.11,13.91,337.8
peak_foh_all_diagnostics,25,320,708,258564,361,330,2.77,3.03,336.5
max_zoom_out,31,342,791,474844,360,330,2.78,3.03,337.8
```

Rendered as a table for readability (values are identical to the CSV above):

| config | actors | mesh_inst | draw_calls | primitives | avg_fps | worst_fps | avg_ms | worst_ms | vram_mb |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| empty_restaurant | 9 | 268 | 671 | 136,926 | 257 | 116 | 3.89 | 8.65 | 332.6 |
| healthy_service | 32 | 329 | 848 | 399,046 | 358 | 330 | 2.79 | 3.03 | 338.0 |
| peak_kitchen_full | 31 | 342 | 758 | 450,408 | 322 | 72 | 3.11 | 13.91 | 337.8 |
| peak_foh_all_diagnostics | 25 | 320 | 708 | 258,564 | 361 | 330 | 2.77 | 3.03 | 336.5 |
| max_zoom_out | 31 | 342 | 791 | 474,844 | 360 | 330 | 2.78 | 3.03 | 337.8 |

Config notes:
- `empty_restaurant` — the built floor with no scripted service running (9 actors).
- `healthy_service` — Scenario 0 at peak (`10-scenario-healthy.png`).
- `peak_kitchen_full` — Scenario 1 kitchen-bottleneck at peak
  (`11-scenario-kitchen-bottleneck.png`).
- `peak_foh_all_diagnostics` — Scenario 2 FOH-bottleneck at peak with FULL overlays
  (`12-scenario-foh-bottleneck.png`, `22-overlay-full.png`).
- `max_zoom_out` — camera pulled to maximum distance, most geometry on screen.

## 4. Interpretation

On this one machine, the gray-box sandbox has **large headroom** against the
provisional budget:

- **Typical frame ~3 ms (~330 FPS).** The four service configurations all sit at
  2.77–3.11 ms average, roughly 5x under the 16.67 ms / 60 FPS budget and ~10x
  under the 33.33 ms / 30 FPS floor.
- **Worst single frame 13.91 ms (72 FPS).** This one-off hitch, recorded in
  `peak_kitchen_full`, is still inside the 60 FPS budget and well above the 30 FPS
  floor. It reads as a transient (scenario spin-up / scripted event) rather than a
  sustained cost — the same config's average frame is 3.11 ms. The second-highest
  worst-frame is `empty_restaurant` at 8.65 ms.
- **Draw calls < 850.** The peak is 848 (`healthy_service`); every config stays
  under 850.
- **VRAM ~335 MB.** All configs fall in a narrow 332.6–338.0 MB band; scene
  complexity barely moves the video-memory footprint at this fidelity.
- **Actor / mesh scaling is not a bottleneck here.** Going from 9 to 32 actors and
  from 136k to 475k primitives did not push average frame time above ~3.9 ms.

**Verdict:** at gray-box fidelity, on this hardware, with vsync off, the sandbox
far exceeds the 60 FPS target and never approaches the 30 FPS minimum.

## 5. VSync note

These are **uncapped** numbers (vsync OFF). The ~330 FPS averages are headroom
figures, not a claim that the app renders 330 frames to the display. With vsync ON,
frame-rate would be capped to the display refresh (e.g. 60 Hz, or higher on the
ProMotion panel). The uncapped view is the useful one for a budget: it shows how
much of the frame the renderer is actually using (~3 ms) versus how much it has
(16.67 ms at 60 FPS).

## 6. Caveats — what these numbers are NOT

These are exploratory numbers from a 12–20 hour gray-box experiment (§33). Treat
them as a floor-of-cost signal, not a production budget:

- **One machine only.** Every figure is from a single Apple M3 Max. Lower-end and
  non-Apple hardware is **untested** — no other GPU, resolution, or thermal profile
  was measured. Performance on a mainstream or minimum-spec target is unknown.
- **Gray-box only.** No final art, materials, PBR shaders, VFX, audio, lighting
  polish, or production characters exist (§13). Real assets, real shaders, skinned
  and animated characters, more actors, and richer materials will cost **far more**
  than the primitives measured here. The asset-assisted animation test
  (`60-asset-assisted-animation-lib.png`) imported one CC0 character; a full cast
  animating at peak service was not measured.
- **Not a stress test.** Configs cover authored peak scenarios, not adversarial
  worst cases (max actors + max overlays + max shadows + smallest hardware).
- **Not production guarantees.** Nothing here approves a target or certifies
  shippability. These numbers exist to inform Howard & Aaron, not to bind M1.
- **Values not listed are "not measured in V0."** CPU-side sim cost, load times,
  and battery/thermal behavior over long sessions were not captured.

## 7. Recommendation

At gray-box fidelity on high-end Apple silicon, performance is a non-issue and does
not constrain visual-direction decisions at this stage. Before any budget is fixed,
V0 recommends re-measuring with (a) representative production art and shaders,
(b) a full animated cast at peak service, and (c) at least one lower-end target
device, using the same `tools/v0/capture.sh` probe for comparability.
