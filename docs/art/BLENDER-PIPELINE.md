# Blender → GLB → Godot Pipeline

Reproducible, procedural, headless. Source of truth = the Python scripts, not `.blend`.

## Tools
- Blender **5.2.0 LTS** — `/Applications/Blender.app/Contents/MacOS/Blender`
- Godot **4.7.1-stable** — `~/.local/opt/godot/Godot.app/Contents/MacOS/Godot`
- macOS / Apple M3 Max. `1 Blender metre = 1 Godot unit = 1 real metre`.

## Layout
```
tools/blender/
  _bkit.py            shared helpers + warm PALETTE; per-piece GLB export (origin at floor)
  build_furniture.py  FURN_ (8)     build_kitchen.py   KIT_ (12)
  build_characters.py CHAR_ (9)     build_environment.py ENV_ (8)
  build_props.py      PROP_ (8)     export_all.py      regenerate all 45
  validate_exports.py import each GLB, report tris + floor origin
visual/RestaurantVisualSandbox/assets/generated/*.glb   (committed — the scene needs them)
visual/RestaurantVisualSandbox/art-source/blender/       (.blend NOT committed — regenerable)
```

## Regenerate
```bash
BL=/Applications/Blender.app/Contents/MacOS/Blender
OUT=visual/RestaurantVisualSandbox/assets/generated
"$BL" --background --python tools/blender/export_all.py -- --out "$OUT"      # all 45
"$BL" --background --python tools/blender/build_kitchen.py -- --out "$OUT"    # one kit
"$BL" --background --python tools/blender/validate_exports.py -- --out "$OUT" # QA
```
Godot imports GLBs on the next editor scan (`godot --path <proj> --editor --quit --headless`).

## Export rules (enforced by `_bkit.export_piece`)
Transforms applied · Y-up · one joined mesh per piece · origin at floor contact (wall-mounted
decor origins at their mount point by design) · uniform scale · low-tri (12–72 tris/piece).
Naming prefixes: `ENV_ FURN_ KIT_ PROP_ CHAR_ MAT_`.

## Why `.blend` is not committed
The generators are deterministic, so the `.blend` files are disposable build artifacts. Keeping
only the `.py` source + the committed GLB outputs keeps the public repo free of binary bloat
while remaining fully reproducible. The `*.glb` quarantine in `.gitignore` is overridden only
for `assets/generated/` (our original, CC0-equivalent output).
