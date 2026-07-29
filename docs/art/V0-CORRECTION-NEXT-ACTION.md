# V0 Visual Correction — Next Authorized Action (living handoff)

Re-confirm the repository's actual state before trusting this document. It records intent as
of 2026-07-29/30 and should be re-verified against `git status`, `git log`, and the on-disk
assets and renders before it is acted on.

## The ONE next authorized action

**Open PR #5 (`fix/v0-visual-baseline-correction` → `prototype/v0-3d-restaurant-sandbox`) for
independent visual review, and have that review provide the true independent art /
readability / technical-art critique** (the sub-agent critique attempted here failed on an
API outage; the report carries a lead self-assessment in its place).

That is the entire authorized scope of the next step.

## Explicitly NOT authorized
Merging PR #5 (or PR #4), running the five-person human test, backend / `RestaurantSim.Core`
integration, M1, final art production, production animation/navigation, or a restaurant
construction system.

## Reproduce before reviewing
```bash
BL=/Applications/Blender.app/Contents/MacOS/Blender
GODOT=~/.local/opt/godot/Godot.app/Contents/MacOS/Godot
PROJ=visual/RestaurantVisualSandbox
"$BL"    --background --python tools/blender/export_all.py -- --out "$PROJ/assets/generated"
"$GODOT" --path "$PROJ" --editor --quit --headless          # import GLBs
"$GODOT" --path "$PROJ"                                       # open res://scenes/sandbox/Corrected.tscn
```

## Most valuable follow-up work (for the Art PM to weigh, not yet authorized)
1. **Skeletal character animation** (the #1 gap — see `ANIMATION-STANDARD.md`).
2. Deepen iteration to the full 5× per loop on layout, characters, and lighting.
3. Richer materials (steel, wood grain) and a proper exterior/storefront shot.
