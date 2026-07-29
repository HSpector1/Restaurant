# V0 — Asset Evaluation & Provenance (§10)

**Verified:** 2026-07-29 · **Method:** each archive inspected read-only from the owner's
Desktop (`~/Desktop/Restaurant Empire/`); only text/license files were read; **no binary
was extracted into the repo**. Licenses confirmed **twice** where possible: the bundled
license file **and** the live source page.

> **Hard rule (§10).** Ownership of an asset-store package is **not** permission to upload
> its source files to a public GitHub repo. No supplied package's source is committed here.
> Archives stay on the owner's disk; any local extract lives only in the git-ignored
> `local-assets/`.

## Disposition table

| Package | Source / author | Version | License | Commercial use | Public redistribution | Import result | V0 status |
|---|---|---|---|---|---|---|---|
| `Downtown City MegaKit[Standard].zip` (235 MB) | **Quaternius** (quaternius.com) | Standard / FREE (partial model set) | **CC0 1.0 Universal** — stated in bundled `License_Standard.txt` **and** at source | **Yes** | Permitted (CC0), **but not done** — repo hygiene (large binary; not needed for gray-box) | *Pending local import test (Phase C, asset-assisted comparison)* | **Approved for local evaluation** |
| `Universal Animation Library[Standard].zip` (16 MB) | **Quaternius** | Standard / FREE | **CC0 1.0** — bundled `License.txt` is **empty (0 bytes)**; **confirmed CC0 at quaternius.com 2026-07-29** ("Free to use in personal, educational and commercial projects. CC0 License") | **Yes** | Permitted (CC0), **not done** (hygiene) | *Ships Godot-ready GLB + `Godot_Setup.png`; retarget test pending (Phase C)* | **Approved for local evaluation** |
| `FBX-20260727T232629Z-1-001.zip` (1.5 MB) | **Unknown** (loose FBX props: `Table_RoundLarge`, `Houseplant_*`, `Bathroom_Mirror2`, `Light_*`) | Unknown | **None found** — no license file in the archive; publisher unidentifiable | **Unknown** | **No** | Not attempted | **Rejected — do not use** (no provenance) |
| `wintersets.zip` (17 MB) | **Unknown legacy game mod** ("Zapsters-Wintersets modded by Zapster"; `zapinfo` installer, German `Deinstallationsanleitung.txt`, backdrops/lightmaps/camera-swing terminology) | Unknown | **None** (installer package; presumed proprietary legacy game content) | **No** | **No** | Not attempted | **Rejected — do not use** |

## Per-package detail

### Downtown City MegaKit [Standard] — CC0, cleared
`License_Standard.txt` (verbatim): *"License: CC0 1.0 Universal (CC0 1.0) Public Domain
Dedication … Models by @Quaternius."* This is the **free** version (a portion of the models);
a paid SOURCE version exists with Godot projects/shaders. Contains `Exports/FBX (Unity)/…`
(e.g. `Brick_*.fbx`) and `Textures/`. It is a **downtown/city exterior** kit — buildings,
brick columns, trims — so its relevance to a restaurant *interior* is limited; useful mainly
for an **exterior/street context** block and as a scale-compatibility check. **FBX import**
in Godot 4.7 works via the built-in `ufbx` importer (no external converter needed) but FBX
retains Unity axis/scale conventions — expect a 0.01 scale factor and axis fix on import.

### Universal Animation Library [Standard] — CC0, cleared (source-confirmed)
Bundled `License.txt` and `README.txt` are **empty**, which is a packaging omission, not a
license grant — so per policy it was treated as *unresolved* until the **source page confirmed
CC0** (quaternius.com, 2026-07-29). Ships `Unreal-Godot/UAL1_Standard.glb` (+`_RM.glb`
root-motion) and a `Godot_Setup.png` guide — i.e. **explicitly Godot-ready animations in glTF**,
which import natively in Godot 4 with their `AnimationPlayer`. This is the single most
relevant supplied pack for eventual character motion. **V0 does not build the animation state
machine** (§26); at most a Phase-C retarget/scale spot-check is warranted.

### FBX-…zip — no license, do not use
Ironically the most *restaurant-relevant* props (round tables, houseplants, a bathroom mirror,
ceiling/stand lights), but the archive carries **no license file and no identifiable publisher**.
Under `LICENSE-POLICY` ("anything with unclear or missing license is rejected by default"),
it is **do-not-use** until the owner establishes where it came from and under what terms.

### wintersets.zip — legacy game content, do not use
Structure (`zapinfo` installer, `Data/meshes/*.txt`, "Sets/backdrops/thumbs/camera-swing"
vocabulary, German uninstall guide) is unmistakably a **legacy game's set-mod package**. No
license; presumed proprietary. **Do not use** unless the owner produces explicit rights.

## Import compatibility (summary)
- **glTF/GLB** (Universal Animation Library) → native Godot 4 import, animations intact. Best path.
- **FBX** (MegaKit) → Godot 4.7 built-in importer; watch Unity-scale (×0.01) and axis conversion; compare against the scale-reference scene before trusting.
- **No package is imported into V0 by default** (placeholder-first, §11). Any Phase-C
  asset-assisted screenshot uses only CC0 packs, extracted to `local-assets/` (git-ignored),
  and is documented as a *comparison*, never as the sandbox's identity.

## Recommended future use (M1+, not V0)
- **Characters/animation:** Universal Animation Library (CC0, Godot-ready) is the prime candidate — pending a proper retarget evaluation.
- **Exterior/street dressing:** Downtown City MegaKit (CC0) for context blocks only.
- **Interior props:** source a **licensed** restaurant-interior kit; the loose FBX pack is not usable as-is.
- **Delivery:** even for CC0, decide Git-LFS-vs-external-store before committing any large binary; do not push source packs into this public repo.
