# M0 System Contracts

**Status:** Locked for M0. The code in `RestaurantSim.Core` implements these object contracts.
Each object states what it Knows, what it Can do, what it Cannot do, and its Invariant.

These are the master plan's §11 contracts narrowed to the M0 scope. Anything not listed here is
out of M0 scope.

---

## World / fixtures (immutable definitions)

### Segment
- **Knows:** budget (cents), patience-for-seating (min), patience-for-food (min), quality
  expectation (0..1000), price sensitivity (bp), atmosphere weight (0..1000), course tendency,
  service-failure sensitivity (0..1000), novelty preference (0..1000).
- **Cannot:** change at runtime. Segments are fixtures.

### Recipe (12 of them)
- **Knows:** course (Starter/Main/Dessert), primary station, optional secondary station,
  ingredient cost (cents), quality ceiling (0..1000), base difficulty (0..1000), active
  station-minutes per dish, prep-complexity weight, holding tolerance (min), per-segment appeal
  (0..1000), suggested price (cents).
- **Cannot:** store runtime state. A recipe is a definition; execution modifies a dish ticket.
- **Invariant:** no single recipe strictly dominates all others across cost/quality/appeal/load.

### Station (4: Cold/Prep, Sauté/Range, Grill/Oven, Pastry/Plating)
- **Knows:** which recipes it can produce, and its per-minute throughput derived from assigned
  employees and their station fit.
- **Cannot:** produce more simultaneous dishes than its capacity without queueing or failing.
- **Invariant:** capacity reservations never exceed usable capacity; overflow becomes queue time
  or an explicit failure, never silent.

### Employee (8)
- **Knows:** wage (cents/service), speed (bp), quality skill (0..1000), reliability (bp), station
  fit per station (0..1000).
- **Can:** be assigned to exactly one of {Cold, Sauté, Grill, Pastry, FrontOfHouse, Off}.
- **Cannot:** work two assignments at once; an `Off` employee incurs no wage and does no work.
- **Invariant:** labor cost derives only from employees actually working the service.

---

## Runtime (authoritative, per service)

### Restaurant
- **Knows:** its menu (chosen recipes + prices), staffing/station assignment, capacity posture
  (seats + walk-in acceptance), starting cash.
- **Cannot:** recalculate the market or rewrite a persisted forecast.
- **Invariant:** one service = one authoritative ledger and one calendar of minutes.

### Party (customer unit)
- **Knows:** its segment, size, budget, patience, the menu/prices it observed, its own elapsed
  waits, and the dishes actually delivered to it.
- **Can:** consider → (queue or walk away) → seat → browse → order → wait → eat → pay → leave;
  and form a satisfaction memory.
- **Cannot:** see hidden kitchen queue depth or employee skill numbers; be in two states at once;
  revise its memory after leaving.
- **Invariant:** every satisfaction effect traces to an observed or experienced event (a wait it
  felt, a dish it received, a service interaction), never to hidden global state.

### Seat pool (abstracted tables)
- **Knows:** total seats (from capacity posture) and seats currently occupied.
- **Cannot:** seat more covers than capacity; seat one seat to two parties at once.
- **Invariant:** occupied seats ≤ capacity at every minute.

### Order / Dish ticket
- **Knows:** its party, chosen dishes by course, timestamps, and current stage.
- **Can:** be placed, fired, produced, completed, delivered, or fail.
- **Cannot:** generate revenue unless the dish was completed and delivered and paid.
- **Invariant:** a failed/undelivered dish produces ingredient cost but **zero** revenue.

### Forecast (immutable snapshot)
- **Knows:** the pre-service expected covers, expected contribution, and a confidence band,
  computed only from information available before commit.
- **Cannot:** be recomputed using post-service results, current formulas, or new information.
- **Invariant:** once results exist, the stored forecast is byte-identical to what was shown at
  commit time.

### Ledger (append-only)
- **Knows:** revenue, ingredient cost, labor cost, fixed operating allocation, contribution.
- **Cannot:** edit history silently.
- **Invariant:** `contribution == revenue − ingredientCost − laborCost − fixedOverhead` exactly,
  in integer cents.

### ServiceResult / Causal report
- **Knows:** demand generated / served / lost-to-capacity / lost-to-wait; orders by dish;
  revenue; ingredient cost; labor cost; contribution; average ticket time; satisfaction by
  segment; quality by dish; station utilization; employee utilization; service failures;
  complexity penalty; bottleneck cause; most-profitable dish; least-useful dish; highest-pressure
  station; and a deterministic checksum.
- **Cannot:** collapse the outcome into a single universal "restaurant quality" score.
- **Invariant:** every reported number is derived from authoritative state, not recomputed by a
  separate formula in the view.

---

## Gate (what closes M0)

Technical (Builder-verifiable): determinism reproduced; money/state invariants pass; no dominant
strategy across scenarios; ≥2 viable strategies by context; poor strategies fail legibly; reports
expose the bottleneck cause; scope clean.

Human (owner-verifiable): comprehension, voluntary replay, and positive affect from ≥5 uncoached
players. See `M0-PROTOTYPE-CONTRACT.md` §9.
