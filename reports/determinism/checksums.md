# M0 Determinism Report

Each row runs the SAME (scenario, strategy, seed) twice and compares the authoritative state checksum.
A management sim that promises "same seed reproduces the same result" must pass this. See DETERMINISM-CONTRACT.md.

| Scenario | Strategy | Seed | Checksum run 1 | Checksum run 2 | Match |
|---|---|--:|---|---|:--:|
| lunch-rush | Focused Value | 700042 | `53FE6CB73895DFD0` | `53FE6CB73895DFD0` | ✅ |
| lunch-rush | Premium Craft | 700042 | `1ED20899EFF0DDD8` | `1ED20899EFF0DDD8` | ✅ |
| lunch-rush | Broad Menu | 700042 | `436FF41289FE7205` | `436FF41289FE7205` | ✅ |
| social-dinner | Focused Value | 700042 | `03D07167B29AD3DB` | `03D07167B29AD3DB` | ✅ |
| social-dinner | Premium Craft | 700042 | `88DE7DE1B16EC8E5` | `88DE7DE1B16EC8E5` | ✅ |
| social-dinner | Broad Menu | 700042 | `1596320D44E545CE` | `1596320D44E545CE` | ✅ |
| enthusiast-evening | Focused Value | 700042 | `74E86E0E4B14A59B` | `74E86E0E4B14A59B` | ✅ |
| enthusiast-evening | Premium Craft | 700042 | `2DA79E2ACC88CA2F` | `2DA79E2ACC88CA2F` | ✅ |
| enthusiast-evening | Broad Menu | 700042 | `99FFF626AF60EE22` | `99FFF626AF60EE22` | ✅ |

**All checksums matched: determinism holds for the sampled matrix.**
