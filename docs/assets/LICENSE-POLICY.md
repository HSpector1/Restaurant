# Asset License Policy

**Status:** Active. Applies to every external art, audio, animation, font, or data asset ever considered.

## Accepted licenses (decide before you download)
1. **CC0 / public domain** — always acceptable; still record provenance.
2. **Permissive with attribution** (e.g. CC-BY) — acceptable *if* attribution is feasible and recorded.
3. **Paid asset-store "standard" licenses** — acceptable for use in the shipped game ONLY per the exact
   terms; **ownership of a license is NOT permission to redistribute the source** in a public repo.

## Rejected by default
- Anything with unclear or missing license.
- Anything ripped or extracted from another game (e.g. legacy game set files).
- AI-generated assets used as *shippable content* (fine as private reference only; see below).

## Hard rules
- **Check the license before downloading, not before shipping.** Log it at download time.
- **Never commit paid or restricted source assets to this public repository.** Document them instead.
- **Reference art stays reference.** Concept images, mood boards, screenshots of other games, and
  AI-generated thumbnails may inform work; they must never become shipped textures, meshes, or audio.
- Ownership of an asset-store license permits *use as allowed by that license*, which usually does NOT
  include public redistribution of the source files.
- Every kept asset gets a row in `ASSET-PROVENANCE.md`: source, license, version, date, and what changed.

## M0 note
M0 integrates no assets at all. This policy governs M1+ (spatial gray-box) and the later presentation
and production-content milestones. See `../design/DEFERRED-FEATURES.md`.
