# Loop 3 — Core task language + healthy/kitchen integration
**Hypothesis:** Carry/Cook/Sit/Wipe clips + placing rigged animated actors in the restaurant
(from a Mock snapshot, role-tinted, playing role clips) makes the service read through MOTION,
and healthy vs kitchen-bottleneck become distinguishable by animated staffing (cook density,
servers at the pass, walkers).
**Method:** add clips to build_rig.py; animated_service.gd builds CorrectedRestaurant + spawns
CHAR_Base_Average actors: seated customers (Sit), cooks (Cook, cluster at congested grill),
servers (Walk in aisle + Carry/Idle at pass), busser (Wipe/Walk), host (Idle); role tint +
toque/tray/clipboard props. Reuses the frozen MockService.
**Acceptance (§15 Loop 3):** a role's task is understandable from motion; healthy vs kitchen differ.
**Evidence:** healthy-animated.png, kitchen-animated.png, recordings loop03-{healthy,kitchen}-service.mp4,
kitchen-mid-frame.png, performance/animated-performance.csv.
