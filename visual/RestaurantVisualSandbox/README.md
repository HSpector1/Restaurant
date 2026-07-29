# Restaurant Visual Sandbox — V0

Presentation-only Godot 4 sandbox for the **V0 — 3D Restaurant Readability**
experiment. It answers one question: *can a first-time viewer look at one small
3D restaurant during service and quickly understand where customers are, what
staff are doing, where congestion is forming, and which area needs attention?*

It is **not** a game, not the M0 simulation, and owns **no** gameplay truth. All
activity is a hand-authored `Mock/Scripted/VisualOnly` timeline (see
`../../docs/art/V0-PROTOTYPE-CONTRACT.md` and `scripts/` files named `*_mock` /
`*_scripted`).

## Engine

- **Godot 4.7.1-stable** · Renderer **Forward+** (Metal on Apple Silicon)
- 1 Godot unit = 1 metre (scale lock in `scripts/v0_config.gd`)

## Open / run interactively

```bash
GODOT=~/.local/opt/godot/Godot.app/Contents/MacOS/Godot
"$GODOT" --path visual/RestaurantVisualSandbox            # run main sandbox
"$GODOT" -e --path visual/RestaurantVisualSandbox         # open in editor
```

### Interactive controls (when built out in Phase B)

| Key | Action |
|---|---|
| `1` `2` `3` | Camera candidate A (isometric) / B (orbit) / C (hybrid) |
| Drag / `Q` `E` | Orbit · `WASD` pan · wheel zoom (management camera) |
| `Space` | Pause / resume the scripted service |
| `,` `.` | Slower / faster scripted time |
| `R` | Reset the scripted scenario |
| `F1..F4` | Select scenario: healthy / kitchen bottleneck / FOH bottleneck / host bottleneck |
| `Tab` | Cycle diagnostic overlays |
| `H` | Toggle wall hide / cutaway |

## Regenerate evidence (reproducible, no manual screenshots)

```bash
# from repo root:
tools/v0/capture.sh              # renders all screenshots + performance to reports/visual/v0/
```

The capture harness (`scripts/capture_runner.gd`, added in Phase C) drives the
same scenes non-interactively and writes PNGs / CSVs. Nothing about the evidence
requires a human to click.
