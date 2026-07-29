class_name MockService
extends RefCounted
## MOCK / SCRIPTED / VISUALONLY service timeline (§14). This is NOT a simulation
## and owns NO gameplay truth (§15). `snapshot(scenario, t)` is a PURE function of
## scripted time — it returns an authored per-beat snapshot of facts that the
## renderer merely displays. Being pure makes it seekable (scrub / reproducible
## capture). It must never be treated as authoritative; it is a stand-in for the
## future immutable simulation snapshot.

const N_STATIONS := 4
const CLOCK_END := 360.0   # a 6:00 scripted service

static func scenario_names() -> Array:
	return [
		"Healthy service",
		"Kitchen bottleneck",
		"Front-of-house bottleneck",
		"Host & seating bottleneck",
	]

# ---- pure snapshot --------------------------------------------------------

static func snapshot(scenario: int, t: float) -> Dictionary:
	var bs := _beats(scenario)
	var cur: Dictionary = bs[0]
	for b in bs:
		if t + 0.0001 >= float(b["t"]):
			cur = b
		else:
			break
	var snap := _defaults()
	for k in cur:
		snap[k] = cur[k]
	snap["scenario"] = scenario
	snap["scenario_name"] = scenario_names()[scenario]
	snap["t"] = t
	snap["clock"] = _clock(t)
	return snap

static func peak_time(scenario: int) -> float:
	match scenario:
		1: return 165.0
		2: return 180.0
		3: return 90.0
		_: return 150.0

static func _defaults() -> Dictionary:
	var stations := []
	for i in N_STATIONS:
		stations.append([V0.StationState.NORMAL, 0])
	return {
		"tables": {},                       # id -> TableState (omitted == AVAILABLE)
		"parties": {},                      # id -> seat count present (for occupied tables)
		"stations": stations,               # [ [state, queue] x4 ]
		"waiting": 0,                        # parties queued at host
		"pass": 0,                           # ready plates sitting at the pass
		"servers": ["idle", "idle", "idle"],# each server target: table id / "pass" / "idle"
		"busser": "idle",                    # target table id / "idle"
		"host": "idle",                      # "idle" / "greet" / "overloaded"
		"overload_server": -1,               # index of an overloaded server, or -1
		"leaving": 0,                        # customers walking out (abandon)
		"headline": "",
	}

# ---- authored scenarios (peak beat is the money shot) ---------------------

static func _beats(scenario: int) -> Array:
	var S := V0.TableState
	var K := V0.StationState
	match scenario:
		1:  # KITCHEN BOTTLENECK — grill overwhelmed, food never reaches the pass
			return [
				{"t": 0, "headline": "Doors open. Kitchen calm."},
				{"t": 60, "headline": "Filling up, kitchen keeping pace.",
					"tables": {"T1": S.EATING, "T5": S.OCCUPIED, "T2": S.WAITING_ORDER},
					"stations": [[K.QUEUE, 1], [K.NORMAL, 0], [K.NORMAL, 0], [K.NORMAL, 0]],
					"servers": ["T2", "pass", "idle"], "host": "greet", "waiting": 1},
				{"t": 120, "headline": "A grill queue is starting to build.",
					"tables": {"T1": S.WAITING_FOOD, "T2": S.WAITING_FOOD, "T4": S.OCCUPIED, "T5": S.EATING, "T8": S.WAITING_ORDER},
					"stations": [[K.QUEUE, 3], [K.QUEUE, 1], [K.NORMAL, 0], [K.NORMAL, 0]],
					"servers": ["T8", "pass", "T4"], "host": "greet", "waiting": 2, "pass": 1},
				{"t": 165, "headline": "The grill is overwhelmed — food isn't reaching the pass; servers wait empty-handed.",
					"tables": {"T1": S.WAITING_FOOD, "T2": S.WAITING_FOOD, "T4": S.WAITING_FOOD, "T5": S.WAITING_FOOD, "T8": S.WAITING_FOOD, "T7": S.EATING, "T3": S.OCCUPIED},
					"stations": [[K.CONGESTED, 5], [K.QUEUE, 3], [K.NORMAL, 1], [K.NORMAL, 0]],
					"servers": ["pass", "pass", "pass"], "host": "greet", "waiting": 2, "pass": 0},
				{"t": 255, "headline": "Grill recovering; food moving again.",
					"tables": {"T1": S.EATING, "T2": S.EATING, "T4": S.WAITING_FOOD, "T5": S.NEEDS_PAYMENT, "T7": S.DIRTY},
					"stations": [[K.QUEUE, 2], [K.NORMAL, 0], [K.NORMAL, 0], [K.NORMAL, 0]],
					"servers": ["T4", "T5", "pass"], "busser": "T7", "waiting": 1, "pass": 2},
			]
		2:  # FRONT-OF-HOUSE BOTTLENECK — kitchen fine, food/tables not being served
			return [
				{"t": 0, "headline": "Doors open."},
				{"t": 90, "headline": "Kitchen humming; food starting to stack at the pass.",
					"tables": {"T1": S.EATING, "T2": S.WAITING_ORDER, "T5": S.OCCUPIED, "T9": S.EATING},
					"stations": [[K.NORMAL, 0], [K.NORMAL, 0], [K.FOOD_READY, 0], [K.NORMAL, 0]],
					"servers": ["T2", "idle", "idle"], "host": "greet", "waiting": 1, "pass": 3},
				{"t": 180, "headline": "Food's ready and tables need service — the kitchen is NOT the problem.",
					"tables": {"T3": S.WAITING_ORDER, "T6": S.WAITING_ORDER, "T2": S.WAITING_ORDER,
						"T1": S.NEEDS_PAYMENT, "T9": S.NEEDS_PAYMENT, "T7": S.DIRTY, "T8": S.DIRTY, "T4": S.DIRTY,
						"T5": S.EATING},
					"stations": [[K.IDLE, 0], [K.NORMAL, 0], [K.IDLE, 0], [K.FOOD_READY, 0]],
					"servers": ["T3", "overloaded", "overloaded"], "overload_server": 1,
					"busser": "idle", "host": "greet", "waiting": 1, "pass": 6},
				{"t": 270, "headline": "Extra hands on the floor; backlog clearing.",
					"tables": {"T1": S.EATING, "T3": S.WAITING_FOOD, "T7": S.CLEANING, "T8": S.DIRTY},
					"stations": [[K.NORMAL, 0], [K.NORMAL, 0], [K.NORMAL, 0], [K.NORMAL, 0]],
					"servers": ["T3", "T1", "pass"], "busser": "T7", "waiting": 0, "pass": 2},
			]
		3:  # HOST & SEATING BOTTLENECK — entrance queue while clean tables sit dirty
			return [
				{"t": 0, "headline": "Doors open."},
				{"t": 45, "headline": "A queue is forming at the host stand.",
					"tables": {"T1": S.EATING, "T2": S.DIRTY, "T5": S.DIRTY, "T9": S.EATING},
					"stations": [[K.NORMAL, 0], [K.NORMAL, 0], [K.IDLE, 0], [K.IDLE, 0]],
					"servers": ["T1", "idle", "idle"], "host": "overloaded", "waiting": 4},
				{"t": 90, "headline": "The door is backed up while clean-able tables sit dirty — seating is the bottleneck. Kitchen has spare capacity.",
					"tables": {"T1": S.EATING, "T9": S.EATING, "T2": S.DIRTY, "T5": S.DIRTY, "T8": S.DIRTY, "T4": S.DIRTY},
					"stations": [[K.IDLE, 0], [K.IDLE, 0], [K.IDLE, 0], [K.NORMAL, 0]],
					"servers": ["idle", "idle", "idle"], "busser": "idle",
					"host": "overloaded", "waiting": 5, "leaving": 1},
				{"t": 180, "headline": "Busser reset the tables; the queue is seating.",
					"tables": {"T1": S.EATING, "T2": S.CLEANING, "T5": S.OCCUPIED, "T8": S.CLEANING, "T4": S.WAITING_ORDER},
					"stations": [[K.QUEUE, 1], [K.NORMAL, 0], [K.NORMAL, 0], [K.NORMAL, 0]],
					"servers": ["T4", "T5", "idle"], "busser": "T2", "host": "greet", "waiting": 2},
			]
		_:  # HEALTHY — the reference for what "normal" looks like
			return [
				{"t": 0, "headline": "Doors open."},
				{"t": 60, "headline": "First guests seated; smooth start.",
					"tables": {"T1": S.EATING, "T2": S.WAITING_ORDER, "T5": S.OCCUPIED},
					"stations": [[K.NORMAL, 0], [K.NORMAL, 0], [K.NORMAL, 0], [K.NORMAL, 0]],
					"servers": ["T2", "pass", "idle"], "host": "greet", "waiting": 1, "pass": 1},
				{"t": 150, "headline": "Busy but under control — every zone keeping pace.",
					"tables": {"T1": S.EATING, "T2": S.EATING, "T4": S.WAITING_FOOD, "T5": S.EATING,
						"T7": S.WAITING_ORDER, "T8": S.OCCUPIED, "T3": S.NEEDS_PAYMENT, "T9": S.EATING},
					"stations": [[K.NORMAL, 1], [K.NORMAL, 0], [K.QUEUE, 1], [K.NORMAL, 0]],
					"servers": ["T7", "T4", "T3"], "busser": "idle", "host": "greet", "waiting": 1, "pass": 1},
				{"t": 240, "headline": "Tables turning cleanly.",
					"tables": {"T1": S.NEEDS_PAYMENT, "T2": S.DIRTY, "T4": S.EATING, "T5": S.CLEANING, "T8": S.EATING},
					"stations": [[K.NORMAL, 0], [K.NORMAL, 0], [K.NORMAL, 0], [K.NORMAL, 0]],
					"servers": ["T1", "pass", "T4"], "busser": "T5", "host": "idle", "waiting": 0, "pass": 1},
			]

# ---- helpers --------------------------------------------------------------

static func _clock(t: float) -> String:
	var m := int(t) / 60
	var s := int(t) % 60
	return "%02d:%02d" % [m, s]

## Deterministic pseudo-random in [0,1) from an int key (no Math.random; visual jitter only).
static func hash01(key: int) -> float:
	var x := (key * 2654435761) & 0x7fffffff
	return float(x % 10000) / 10000.0
