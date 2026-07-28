# M0 Determinism Report

Each row runs the SAME (scenario, strategy, seed) twice and compares the authoritative state checksum.
A management sim that promises "same seed reproduces the same result" must pass this. See DETERMINISM-CONTRACT.md.

| Scenario | Strategy | Seed | Checksum run 1 | Checksum run 2 | Match |
|---|---|--:|---|---|:--:|
| lunch-rush | Focused Value | 700042 | `F07AA46F729A0A8F` | `F07AA46F729A0A8F` | ✅ |
| lunch-rush | Premium Craft | 700042 | `A0D653B17FF192D8` | `A0D653B17FF192D8` | ✅ |
| lunch-rush | Broad Menu | 700042 | `E63EABF147F55033` | `E63EABF147F55033` | ✅ |
| social-dinner | Focused Value | 700042 | `54F356FF43370823` | `54F356FF43370823` | ✅ |
| social-dinner | Premium Craft | 700042 | `CC04BB7D20A81AEE` | `CC04BB7D20A81AEE` | ✅ |
| social-dinner | Broad Menu | 700042 | `A0054A9CE5021BBE` | `A0054A9CE5021BBE` | ✅ |
| enthusiast-evening | Focused Value | 700042 | `94FEB3F3011C1E36` | `94FEB3F3011C1E36` | ✅ |
| enthusiast-evening | Premium Craft | 700042 | `24EE4A83E7436797` | `24EE4A83E7436797` | ✅ |
| enthusiast-evening | Broad Menu | 700042 | `764B71FDC6B9E691` | `764B71FDC6B9E691` | ✅ |

**All checksums matched: determinism holds for the sampled matrix.**
