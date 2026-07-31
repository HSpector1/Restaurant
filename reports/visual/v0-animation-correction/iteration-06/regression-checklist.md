# Loop 6 — Regression Checklist (accepted Loop 5 work)

Loop 5 character GLBs were NOT rebuilt in Loop 6 (server/cook/customer assets are byte-unchanged); only
host/busser were added and the shared `build_hybrid.py` role branches are cleanly gated by `if role ==`.
Each accepted item was re-rendered and independently confirmed intact.

| Item | Result | Evidence |
|---|---|---|
| Server tray carry | PASS — tray level on cupped hand, fingers wrapped | regression/server-tray.png |
| Cook tool grip | PASS — spatula through closed fist, toque on | regression/cook-tool.png |
| Customer sitting | PASS — clean seat, no float/sink | regression/customer-sit.png |
| Customer eating | PASS — fork+morsel to mouth, seated | regression/customer-eat.png |
| Customer seek-attention | PASS — single raised arm, seated | regression/customer-seek.png |
| Customer enter→leave | PASS — reused UAL Walk/Sitting clips unchanged | (mini_service healthy-service) |
| LOD1 playback | PASS — LOD1 matches LOD0 (sit) | regression/lod-compare.png |
| Healthy-service scene | PASS — full cast populates, roles coexist | regression/healthy-service.png |

Confirmed no regression in: prop attachment, sitting, deformation, character style, LOD identity,
animation import, Godot runtime, pipeline reproducibility. Independent technical-art review: "REGRESSIONS
FOUND: NO."
