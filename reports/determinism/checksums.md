# M0 Determinism Report

Each row runs the SAME (scenario, strategy, seed) twice and compares the authoritative state checksum.
A management sim that promises "same seed reproduces the same result" must pass this. See DETERMINISM-CONTRACT.md.

| Scenario | Strategy | Seed | Checksum run 1 | Checksum run 2 | Match |
|---|---|--:|---|---|:--:|
| lunch-rush | Focused Value | 700042 | `C814AFAA4D8752DE` | `C814AFAA4D8752DE` | ✅ |
| lunch-rush | Premium Craft | 700042 | `5557C04E975AC6B9` | `5557C04E975AC6B9` | ✅ |
| lunch-rush | Broad Menu | 700042 | `94F1C552E4AA22B1` | `94F1C552E4AA22B1` | ✅ |
| social-dinner | Focused Value | 700042 | `68DAC31EA1162335` | `68DAC31EA1162335` | ✅ |
| social-dinner | Premium Craft | 700042 | `CAE10EA87B4DAB16` | `CAE10EA87B4DAB16` | ✅ |
| social-dinner | Broad Menu | 700042 | `6FDD51884C785357` | `6FDD51884C785357` | ✅ |
| enthusiast-evening | Focused Value | 700042 | `D56A79E4252970E5` | `D56A79E4252970E5` | ✅ |
| enthusiast-evening | Premium Craft | 700042 | `4D834261A7A6813E` | `4D834261A7A6813E` | ✅ |
| enthusiast-evening | Broad Menu | 700042 | `5BFCAD8E0DCCAD5B` | `5BFCAD8E0DCCAD5B` | ✅ |

**All checksums matched: determinism holds for the sampled matrix.**
