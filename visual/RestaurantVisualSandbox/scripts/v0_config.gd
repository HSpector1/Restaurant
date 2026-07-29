extends Node
## V0 — Shared configuration singleton (autoload name: `V0`).
##
## Single source of truth for the LOCKED scale standard (§17), the role/state
## visual language (§21, §22), and naming. Everything in the sandbox reads its
## numbers and colours from here so nothing is scaled "to look right" per-scene.
##
## VISUAL TRUTH BOUNDARY (§15): none of this owns gameplay truth. All state here
## is presentation vocabulary driven by a Mock/Scripted timeline. See
## docs/art/READABILITY-CONTRACT.md and V0-PROTOTYPE-CONTRACT.md.

# ---------------------------------------------------------------------------
# Scale standard — metric. 1 Godot unit = 1 metre. (§17)
# These are visual-testing starting points, not final architectural rules.
# ---------------------------------------------------------------------------
const SCALE_UNIT_M := 1.0

const HUMAN_HEIGHT_M := 1.80          # adult, range 1.75–1.85
const HUMAN_RADIUS_M := 0.25          # shoulder half-width for a capsule proxy

const DOOR_HEIGHT_M := 2.05           # interior door, range 2.0–2.1
const DOOR_WIDTH_M := 0.95            # range 0.85–1.0

const TABLE_HEIGHT_M := 0.75          # dining table, range 0.74–0.78
const TABLE_2TOP := Vector2(0.70, 0.70)
const TABLE_4TOP := Vector2(1.10, 0.80)

const CHAIR_SEAT_H_M := 0.45          # range 0.43–0.48
const CHAIR_FOOTPRINT_M := 0.48

const COUNTER_HEIGHT_M := 0.92        # kitchen counter, range 0.88–0.95
const APPLIANCE_H_M := 0.90           # major appliance block height
const APPLIANCE_W_M := 0.80

const WALL_HEIGHT_M := 3.00           # interior ceiling height
const WALL_THICK_M := 0.15

# Circulation widths — one comfortable path and one deliberate pinch (§18)
const AISLE_MAIN_M := 1.40            # main dining circulation
const AISLE_KITCHEN_M := 1.10         # kitchen working aisle
const AISLE_PINCH_M := 0.85           # the intentional narrow-risk choke point

# ---------------------------------------------------------------------------
# Role palette (§21). Colour is ONE signal; every role also carries a second,
# non-colour signal (silhouette height, prop, headwear, or marker) so roles
# stay distinguishable without relying on colour alone.
# ---------------------------------------------------------------------------
enum Role { CUSTOMER, HOST, SERVER, COOK, BUSSER, MANAGER }

const ROLE := {
	Role.CUSTOMER: {"name": "Customer", "color": Color("d9c7a3"), "prop": "none",      "marker": "none",  "height": 1.78},
	Role.HOST:     {"name": "Host",     "color": Color("2ec4b6"), "prop": "podium",    "marker": "none",  "height": 1.82},
	Role.SERVER:   {"name": "Server",   "color": Color("3a86ff"), "prop": "tray",      "marker": "none",  "height": 1.80},
	Role.COOK:     {"name": "Cook",     "color": Color("f4f4f4"), "prop": "toque",     "marker": "none",  "height": 1.80},
	Role.BUSSER:   {"name": "Busser",   "color": Color("52b788"), "prop": "bin",       "marker": "none",  "height": 1.79},
	Role.MANAGER:  {"name": "Manager",  "color": Color("9b5de5"), "prop": "clipboard", "marker": "star",  "height": 1.83},
}

# ---------------------------------------------------------------------------
# State colours (§22). Used by floating status pips / table discs / station bars.
# Chosen so "calm" reads cool/green and "pressure" reads warm/red at a glance.
# ---------------------------------------------------------------------------
const C_CALM      := Color("52b788")  # green   — available / normal / healthy
const C_ACTIVE    := Color("3a86ff")  # blue    — occupied / working / in-progress
const C_WAIT_SOFT := Color("ffd166")  # amber   — waiting, still patient
const C_WAIT_HARD := Color("f77f00")  # orange  — waiting too long / growing queue
const C_ALERT     := Color("e63946")  # red     — unhappy / congested / overloaded
const C_DIRTY     := Color("8d6b4b")  # brown   — needs cleaning
const C_READY     := Color("00b4d8")  # cyan    — food ready / needs payment
const C_IDLE      := Color("9aa0a6")  # grey    — idle / unavailable

# Table lifecycle states (§22)
enum TableState { AVAILABLE, PREPARING, OCCUPIED, WAITING_ORDER, WAITING_FOOD, EATING, NEEDS_PAYMENT, DIRTY, CLEANING }
const TABLE_STATE_COLOR := {
	TableState.AVAILABLE:     C_CALM,
	TableState.PREPARING:     C_IDLE,
	TableState.OCCUPIED:      C_ACTIVE,
	TableState.WAITING_ORDER: C_WAIT_SOFT,
	TableState.WAITING_FOOD:  C_WAIT_HARD,
	TableState.EATING:        C_ACTIVE,
	TableState.NEEDS_PAYMENT: C_READY,
	TableState.DIRTY:         C_DIRTY,
	TableState.CLEANING:      C_CALM,
}
const TABLE_STATE_NAME := {
	TableState.AVAILABLE: "Available", TableState.PREPARING: "Preparing",
	TableState.OCCUPIED: "Seated", TableState.WAITING_ORDER: "Waiting to order",
	TableState.WAITING_FOOD: "Waiting for food", TableState.EATING: "Eating",
	TableState.NEEDS_PAYMENT: "Needs payment", TableState.DIRTY: "Dirty",
	TableState.CLEANING: "Being cleaned",
}

# Kitchen station pressure (§22)
enum StationState { NORMAL, QUEUE, CONGESTED, FOOD_READY, IDLE, UNAVAILABLE }
const STATION_STATE_COLOR := {
	StationState.NORMAL: C_CALM, StationState.QUEUE: C_WAIT_SOFT,
	StationState.CONGESTED: C_ALERT, StationState.FOOD_READY: C_READY,
	StationState.IDLE: C_IDLE, StationState.UNAVAILABLE: Color("4a4e54"),
}

# Customer patience → colour ramp (green → amber → red)
static func patience_color(p: float) -> Color:
	# p in [0,1]; 1 = fresh/patient, 0 = out of patience
	p = clampf(p, 0.0, 1.0)
	if p > 0.5:
		return C_CALM.lerp(C_WAIT_SOFT, (1.0 - p) * 2.0)
	return C_WAIT_SOFT.lerp(C_ALERT, (0.5 - p) * 2.0)

# ---------------------------------------------------------------------------
# Naming (§14) — labels that must never imply authoritative simulation truth.
# ---------------------------------------------------------------------------
const TRACK_NAME := "V0 — 3D Restaurant Readability Sandbox"
const DATA_KIND := "Mock / Scripted / VisualOnly"   # never "SimulationResult"
