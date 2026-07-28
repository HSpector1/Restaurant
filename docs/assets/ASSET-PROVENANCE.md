# Asset Provenance

**Status:** M0 uses ZERO external art/audio/animation assets. This file records the asset packages the
owner supplied, their licenses, and their disposition. **None are integrated into M0**, and the binary
source files are deliberately NOT committed to this repository (see `ASSET-QUARANTINE.md` and `.gitignore`).

The repository may document restricted assets without containing the restricted files themselves.

## Recorded packages (supplied by the owner, held outside the repo)

| Package | Source / author | License (as found in the package) | Redistribution | Disposition |
|---|---|---|---|---|
| `Downtown City MegaKit[Standard].zip` (224 MB) | Quaternius (quaternius.com) | **CC0 1.0 Universal** (public-domain dedication), confirmed in bundled `License_Standard.txt` | Permitted (CC0) | **Cleared for future use**, but not in M0 and not committed (repo hygiene: 224 MB of binaries; not needed until a presentation milestone). |
| `Universal Animation Library[Standard].zip` (15 MB) | Quaternius (same author family, "[Standard]" free pack) | `License.txt` present but **empty** in the package; `README.txt` present. Quaternius free packs are CC0 by the author's convention. | **Likely CC0 — CONFIRM at source before use** | Quarantined pending license confirmation at quaternius.com. Not in M0. |
| `FBX-20260727T232629Z-1-001.zip` (1.4 MB) | Unknown (loose FBX props, no bundled license file) | **None found** | **Unknown — do not use** | Quarantined. Provenance must be established before any use. |
| `wintersets.zip` (17 MB) | Unknown legacy installer package (German `Deinstallationsanleitung.txt`, `zapinfo` installer metadata; consistent with a legacy game's set assets) | **None (installer package)** | **Presumed proprietary — do not use** | Quarantined; treat as DO-NOT-USE legacy game content unless the owner produces a clear license. |

## Rules

- Confirm every asset's license **twice** before it ever enters a build: the bundled license file AND the
  live source page. Record the result here with the date.
- CC0 clearance does not by itself mean "commit the binary to the public repo." Large binaries and
  future art belong in a dedicated asset pipeline (e.g. Git LFS or an external store), decided later.
- Nothing here influences M0 architecture. M0 is headless and asset-free by contract.
