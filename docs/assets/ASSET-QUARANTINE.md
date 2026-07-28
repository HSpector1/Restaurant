# Asset Quarantine

**Status:** Active. All owner-supplied asset packages are quarantined. None are integrated into M0, none
are committed to this repository, and their availability must NOT influence M0 architecture.

## Why quarantine
The owner supplied several asset packages (environment kit, animation library, loose FBX props, a legacy
set package). M0 is a headless simulation with graphics, animation, and asset integration on its explicit
non-goals list. Letting available art pull the design toward a renderer now would violate the M0 contract
("do not add a feature merely because the architecture could support it").

## Quarantine rules
1. Do not import any of these files into `src/` or any build.
2. Do not commit the binary files to GitHub (this repo is **public**; `.gitignore` blocks `*.zip`,
   `*.fbx`, `*.glb`, `*.blend`, images, and audio as defense in depth).
3. Do not let asset availability shape M0 (e.g. do not add a scene format "so the kit could load later").
4. Record every package in `ASSET-PROVENANCE.md`; record unresolved questions below.

## Unresolved questions (must be answered before any use, at M1+ at the earliest)
- **Universal Animation Library[Standard]** — the bundled `License.txt` is empty. Confirm the CC0 status
  on quaternius.com and record the confirmation (author + license URL + date) before any use.
- **FBX-20260727T232629Z-1-001.zip** — no license file and unknown origin. Establish where these props
  came from and under what terms before touching them.
- **wintersets.zip** — a legacy installer package with no clear license; treat as proprietary
  game content and **do not use** unless the owner produces explicit rights.
- **Downtown City MegaKit[Standard]** — CC0-confirmed and cleared for future use, but still not committed
  here; decide the asset-delivery mechanism (Git LFS vs external store) when a presentation milestone
  is actually authorized.

## Disposition
Quarantined until (a) M1+ is authorized by the owners, and (b) each package's license question above is
resolved and recorded. See `LICENSE-POLICY.md`.
