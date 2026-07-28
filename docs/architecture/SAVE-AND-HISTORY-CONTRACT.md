# Save & History Contract

Purpose: state the one determinism property M0 already guarantees that a future save/replay system will depend on, and enumerate — clearly marked as *not built in M0* — the forward requirements such a system must meet.

**Status:** Forward-looking. **M0 has no production save system; that is an explicit non-goal** (`M0-PROTOTYPE-CONTRACT.md` §4, "a full production save system"; §7 "no production assets ... Everything on the non-goals list is absent, not stubbed"). This document records the guarantee M0 *does* provide and the requirements a later save system *will* have. Nothing here is implemented in M0, except where it says "M0 already guarantees."

---

## 1. What M0 already guarantees

M0 does not save anything. But it establishes the single property that makes save/replay tractable later:

> **The simulation is a pure function of `(world, seed, committed plan)`.**
> `ServiceSimulator.Run(world, scenario, plan, seed)` reads no wall clock, no `System.Random`, no ambient state, and performs no I/O. Given the same inputs it produces byte-identical authoritative state, summarized by the same 64-bit checksum.

The consequence a future save system inherits for free:

> **Persisting the inputs — `(world/fixtures, scenario, committed plan, seed, and RNG stream positions)` — and replaying them reproduces the identical `ServiceResult` and identical `Checksum`.**

There is no need to serialize the entire mid-service object graph to reproduce a service: the inputs *are* the save. This is exactly the property `DETERMINISM-CONTRACT.md` §6 forward-references — *"persisting `(initial state, seed, command log, RNG stream positions)` and replaying yields an identical checksum"* — and it is proven today by:

- the same-seed checksum reproduction across the full strategy × scenario matrix (`RestaurantSim.Determinism.Tests`),
- the three locked **golden checksums** (`RestaurantSim.Scenario.Tests`), which are effectively a hand-maintained "replay expectation" for three fixed runs, and
- the harness double-run determinism report.

Because the RNG is a set of named, per-entity streams derived deterministically from the root seed (`ADR-003`), "RNG stream positions" for M0 reduce to the root seed plus the command inputs — there is no hidden global RNG cursor to capture. (A future system with long-lived, incrementally-advanced streams would need to persist their positions explicitly; M0's re-derivation model does not.)

## 2. Forward requirements (NOT built in M0)

The following are requirements a real save/replay/history system will have to meet. **None of these exist in M0.** They are recorded here so the eventual builder implements them deliberately, not so anything is scaffolded now. (Sources: the master plan's save-system requirements, §12.7/§12.8; `M0-PROTOTYPE-CONTRACT.md` non-goals.)

1. **Schema version on every save.** A save file carries an explicit format/schema version so a future engine can recognize and migrate old saves rather than misread them.

2. **Content manifest versions.** Fixtures (segments, recipes, employees, scenarios) must be identified by stable, namespaced IDs and schema versions, so a replay is validated against the content it was recorded with. A missing or changed content item must be diagnosed, not silently substituted (the master plan's "missing-mod diagnostics").

3. **Immutable historical records.** Anything recorded as history — the pre-service `ForecastSnapshot` above all — is written once and never rewritten. This extends the M0 forecast-immutability invariant (`ADR-004`) into persistence: a stored forecast must remain byte-identical to what was shown at commit time, so a "forecast vs actual" review is honest across a save/load boundary.

4. **Atomic write-then-replace.** Saves are written to a temporary file and atomically renamed over the target, with validation before the overwrite, so a crash mid-write cannot corrupt an existing save. Rotating autosaves and a recovery save sit alongside manual saves.

5. **Migrations.** Loading an older save runs forward migrations to the current schema. Migrations are first-class, tested, and long-lived.

6. **No silent data loss.** Loading must never quietly drop state it doesn't understand; unknown or unmigratable data is surfaced as a diagnostic, never discarded without warning. Backward-compatibility and mid-service save/load are covered by their own regression tests.

## 3. The aspiration: save compatibility as a product feature

The master plan names **OpenTTD** as the model to learn from: *"OpenTTD's long-running commitment to loading old save revisions is the aspirational model: save compatibility is a product feature, not housekeeping"* (§12.7), and among the OpenTTD lessons, *"save compatibility can become a durable product promise"* (§ Study of comparable projects). The intent for the eventual game is that a player's saved restaurants keep loading across versions — a promise, not an afterthought.

M0's contribution to that promise is upstream and structural: by making the sim a pure, integer-only, seed-driven function with a stable checksum **now**, it guarantees that whatever save format is chosen later can be validated by replay ("does loading this save and re-running produce the recorded checksum?"). The hard part of save compatibility — a deterministic core whose replays are trustworthy — is the part M0 has already locked. The file format, migrations, and versioning listed in §2 remain entirely future work.
