# M0 Determinism Report

Each row runs the SAME (scenario, strategy, seed) twice and compares the authoritative state checksum.
A management sim that promises "same seed reproduces the same result" must pass this. See DETERMINISM-CONTRACT.md.

| Scenario | Strategy | Seed | Checksum run 1 | Checksum run 2 | Match |
|---|---|--:|---|---|:--:|
| lunch-rush | Focused Value | 700042 | `290EB112568926A4` | `290EB112568926A4` | ✅ |
| lunch-rush | Premium Craft | 700042 | `63E95A99F2C13357` | `63E95A99F2C13357` | ✅ |
| lunch-rush | Broad Menu | 700042 | `55DFC522B0BD4341` | `55DFC522B0BD4341` | ✅ |
| social-dinner | Focused Value | 700042 | `ACCE23DA358F613A` | `ACCE23DA358F613A` | ✅ |
| social-dinner | Premium Craft | 700042 | `14AF2AF9B113A2B9` | `14AF2AF9B113A2B9` | ✅ |
| social-dinner | Broad Menu | 700042 | `9835ED1C0E64FA04` | `9835ED1C0E64FA04` | ✅ |
| enthusiast-evening | Focused Value | 700042 | `D56A79E4252970E5` | `D56A79E4252970E5` | ✅ |
| enthusiast-evening | Premium Craft | 700042 | `C9AEF12F9CD876DA` | `C9AEF12F9CD876DA` | ✅ |
| enthusiast-evening | Broad Menu | 700042 | `854CEB075DABF14E` | `854CEB075DABF14E` | ✅ |

**All checksums matched: determinism holds for the sampled matrix.**
