# local-assets/ — QUARANTINE (git-ignored, never committed)

This directory is **ignored by Git** (see `.gitignore`). It is the only place
owner-supplied asset packages may be **extracted for local evaluation**.

## Hard rules (§10)

1. **Nothing in here is ever committed** to this public repository. Ownership of
   an asset-store license is **not** permission to redistribute its source files.
2. Original archives stay **outside the repo** (the owner keeps them on Desktop).
   Only transient extracts for a local render test live here, and only for
   packages whose license permits it.
3. Every package's license disposition is recorded as **text** in
   `docs/art/ASSET-EVALUATION.md`. This folder holds bytes; that file holds the
   record.

## Current disposition (see docs/art/ASSET-EVALUATION.md for the full table)

| Package | License | May extract here? | May ever commit source? |
|---|---|---|---|
| Downtown City MegaKit [Standard] | CC0 1.0 (Quaternius) | Yes | No (repo hygiene — large binary; not needed) |
| Universal Animation Library [Standard] | Likely CC0 — confirm at source | Only after source-confirmation | No |
| FBX-…zip (loose props) | None found | **No — do not use** | No |
| wintersets.zip (legacy installer) | None (presumed proprietary) | **No — do not use** | No |

If you are an agent and you find yourself wanting to commit anything from here,
stop and re-read §10 of the assignment and `docs/art/ASSET-EVALUATION.md`.
