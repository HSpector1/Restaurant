# M0 Determinism Report

Each row runs the SAME (scenario, strategy, seed) twice and compares the authoritative state checksum.
A management sim that promises "same seed reproduces the same result" must pass this. See DETERMINISM-CONTRACT.md.

| Scenario | Strategy | Seed | Checksum run 1 | Checksum run 2 | Match |
|---|---|--:|---|---|:--:|
| lunch-rush | Focused Value | 700042 | `FB04479B19656E6B` | `FB04479B19656E6B` | ✅ |
| lunch-rush | Premium Craft | 700042 | `D9E4FBCDEA18CF0C` | `D9E4FBCDEA18CF0C` | ✅ |
| lunch-rush | Broad Menu | 700042 | `FC60BB2C22459925` | `FC60BB2C22459925` | ✅ |
| social-dinner | Focused Value | 700042 | `B0640E33CF407C80` | `B0640E33CF407C80` | ✅ |
| social-dinner | Premium Craft | 700042 | `4C9791E2062C6F87` | `4C9791E2062C6F87` | ✅ |
| social-dinner | Broad Menu | 700042 | `6D3925BD6A900E64` | `6D3925BD6A900E64` | ✅ |
| enthusiast-evening | Focused Value | 700042 | `9F262D37FD321B3B` | `9F262D37FD321B3B` | ✅ |
| enthusiast-evening | Premium Craft | 700042 | `198E44A139793975` | `198E44A139793975` | ✅ |
| enthusiast-evening | Broad Menu | 700042 | `A84C71C59BDA08BD` | `A84C71C59BDA08BD` | ✅ |

**All checksums matched: determinism holds for the sampled matrix.**
