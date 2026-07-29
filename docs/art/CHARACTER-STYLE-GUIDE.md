# Character Style Guide

Stylized low-poly people (`tools/blender/build_characters.py`) replacing the V0 capsules.
Parametric `person(clothing, skin, hair, pose, prop, hat, apron)` builds head + hair + torso +
arms + legs + shoes and bakes a pose.

## Proportions
~1.8 m tall, slightly enlarged head for character appeal, chunky beveled limbs. Origin
between the feet at the floor. Low-tri.

## Role = colour + a second, non-colour signal
| Role | Colour | Second signal |
|---|---|---|
| Cook | white (`chef_white`) | **toque** + apron, cooking lean |
| Server | blue (`server_blue`) | **apron** + **tray** (plate + glass), carry pose |
| Host | teal (`host_teal`) | **clipboard**, at the podium |
| Busser | green (`busser_green`) | **bus bin**, carry pose |
| Customer | warm/varied | no staff prop; sit / wait / stand poses |

Identity never relies on colour alone — cook toque, server tray, host clipboard, busser bin,
and posture all read at management distance and survive desaturation better than shirt colour.

## Variants / poses (9 GLB)
Customers: `Sit_A`, `Sit_B`, `Wait_A`, `Stand_A` (skin/hair/clothing variety). Staff:
`Host_Stand`, `Server_Carry`, `Server_Idle`, `Cook_Cook`, `Busser_Carry`.
`CorrectedView` swaps the right pose variant per scenario beat.

## Status — the top remaining gap
These are **static posed meshes, NOT skeletally rigged/animated** (see `ANIMATION-STANDARD.md`).
Good enough to read role + action in stills and to tell the bottleneck story by placement;
not yet "acting" in motion. A skeletal rig + retargeted clips is the #1 next art task.

## Evidence
`reports/visual/v0-correction/screenshots/42-character-lineup.png`, plus the close-ups
`20-kitchen-closeup.png` / `21-foh-closeup.png`.
