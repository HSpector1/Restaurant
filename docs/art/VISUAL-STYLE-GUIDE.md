# Visual Style Guide — Stylized Warm Diorama

The V0-correction direction: a **warm, handcrafted restaurant diorama** — readable at
management distance, inviting, not hyperreal, not a generic asset-pack look, not a copy of
any commercial game.

## Shape language
Softened, chunky silhouettes (everything is beveled in `_bkit`). Clear functional shapes;
restrained small detail; distinct silhouettes per role and per kitchen station. Avoid thin
fragile geometry, surface noise, and toy-like proportions that undercut restaurant credibility.

## Palette (`_bkit.PALETTE`)
Warm woods (`wood_oak`, `wood_light`, `wood_floor`), cream/plaster walls, muted green +
deep blue accents, brushed steel for the kitchen, terracotta floor/pots, brass fixtures.
High-saturation "diagnostic" colours (the state ramp) sit **on top of** the art direction as
overlays — they are not the art direction.

## Lighting (`corrected_root._warm_env`)
Warm dining light: pendant `OmniLight3D`s (`#ffcf9a`) + a warm key sun. Cooler, brighter
kitchen task light: a `SpotLight3D` (`#cfe0ff`) over the back-of-house — front/back are
visibly separated. ACES tonemap, light SSAO, soft shadows. No area goes to black; no heavy
bloom; no cinematic look that harms management visibility.

## Evidence
`reports/visual/v0-correction/screenshots/40-furniture-kit.png`, `41-kitchen-kit.png`,
`42-character-lineup.png`, and the overviews `10–13`. Before/after vs PR #4 in `before-after/`.

## Status
This is the **readability/art-direction baseline**, not the final shipped style. Known
early-stage roughness: flat-ish steel shading, static character poses (see
`ANIMATION-STANDARD.md`), and some role/state nuance that still leans on the readability pips.
