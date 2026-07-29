# Environment & Kitchen Kit Standard

One coherent kit, not a pile of models. All pieces procedural (`tools/blender/`), low-tri,
joined to one mesh per piece, origin at floor contact (wall-mounted decor at its mount point).

## Inventory (45 GLB, `assets/generated/`)
- **FURN_ (8):** Table_4Top, Table_2Top, Chair, Booth, HostStand, WaitBench, ServiceStation, BusTub.
- **KIT_ (12):** Grill, Range, Fryer, PrepStation, ColdStation, Sink, Dishwasher, Fridge,
  Shelves, Pass (with heat-lamp bar), TicketRail, HeatLamp.
- **ENV_ (8):** Window, DoorFront, Sign, Plant, WallArt, PendantLight, MenuBoard, Awning.
- **PROP_ (8):** PlateClean, PlateFood, PlateDirty, Glass, BillFolder, PlaceSetting,
  Centerpiece, TicketStrip.

## Scale & modularity
Metric (`v0_config` / real dims): counter/service height 0.90 m, table 0.75 m, chair seat
0.45 m, door 2.05 m. Pieces are instanced and placed by `corrected_restaurant.gd`; the same
GLB is reused everywhere (shared kit → low draw calls, ~600 for the whole scene).

## Materials
Shared warm palette from `_bkit.PALETTE`; each piece embeds only the materials it uses.
Steel for the kitchen line; warm woods for dining; terracotta/plaster for the shell.

## Budget
12–72 tris/piece; whole scene ~130–158 visible mesh instances, ~318k–479k primitives,
~305 MB VRAM (see `PERFORMANCE`). Add pieces by writing a builder fn + adding to `PIECES`.

## Evidence
`reports/visual/v0-correction/screenshots/40-furniture-kit.png`, `41-kitchen-kit.png`.
