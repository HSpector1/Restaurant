extends Node3D
## V0 sandbox root: stage + gray-box restaurant + camera rig + the scripted
## MockService and its ServiceView renderer, plus interactive controls and the
## capture-harness hook. Presentation-only; owns no gameplay truth (§15).

const RATE := 6.0   # scripted seconds per real second at speed 1.0

var restaurant: Restaurant
var view: ServiceView
var rig: CameraRig
var _wall_mode: int = Restaurant.WallMode.AUTO_HIDE
var _treatment := "A"

var scenario := 0
var clock := 0.0
var playing := true
var speed := 1.0

func _ready() -> void:
	Stage.setup(self, _treatment)
	restaurant = Restaurant.new()
	restaurant.name = "Restaurant"
	add_child(restaurant)
	restaurant.build()

	view = ServiceView.new()
	view.name = "ServiceView"
	add_child(view)
	view.setup(restaurant)

	rig = CameraRig.new()
	rig.name = "CameraRig"
	add_child(rig)
	rig.set_mode(CameraRig.Mode.ORBIT_B)
	rig.register_focus_targets(restaurant.focus_targets)
	_frame_overview()
	_apply_walls()
	_apply_snapshot()
	_apply_launch_args()
	print("[V0] sandbox ready: scenario=%s" % MockService.scenario_names()[scenario])

# Recording driver (Godot Movie Maker). --rec_mode=service plays the scenario;
# --rec_mode=orbit freezes at the peak and slowly orbits the camera.
var _rec_mode := ""
const REC_ORBIT_DPS := 30.0

func _apply_launch_args() -> void:
	for a in OS.get_cmdline_user_args():
		if a.begins_with("--rec_mode="): _rec_mode = a.substr(11)
		elif a.begins_with("--rec_scenario="): scenario = int(a.substr(15))
		elif a.begins_with("--rec_speed="): speed = float(a.substr(12))
		elif a.begins_with("--rec_overlay="):
			match a.substr(14):
				"off": view.set_overlay_mode(ServiceView.Overlay.OFF)
				"minimal": view.set_overlay_mode(ServiceView.Overlay.MINIMAL)
				"full": view.set_overlay_mode(ServiceView.Overlay.FULL)
		elif a.begins_with("--rec_cam="):
			match a.substr(10):
				"iso": rig.set_mode(CameraRig.Mode.ISO_A); _frame_overview()
				"orbit": rig.set_mode(CameraRig.Mode.ORBIT_B); _frame_overview()
	if _rec_mode == "service":
		clock = 0.0
		playing = true
	elif _rec_mode == "orbit":
		clock = MockService.peak_time(scenario)
		playing = false
		_apply_snapshot()

func _process(dt: float) -> void:
	if playing:
		clock += dt * RATE * speed
		if clock > MockService.CLOCK_END:
			clock = 0.0
		_apply_snapshot()
	if _rec_mode == "orbit":
		rig.orbit(REC_ORBIT_DPS * dt, 0.0)
	if _wall_mode != Restaurant.WallMode.SOLID:
		_apply_walls()

func _apply_snapshot() -> void:
	view.apply(MockService.snapshot(scenario, clock))

func _frame_overview() -> void:
	var pivot := Vector3(-1.5, 0.6, -0.4)
	match rig.mode:
		CameraRig.Mode.ISO_A:
			rig.frame(pivot, 45.0, rig.ISO_PITCH, 22.0)
		_:
			rig.frame(pivot, 24.0, 27.0, 26.0)

func _apply_walls() -> void:
	if is_instance_valid(rig) and rig.cam:
		restaurant.set_wall_mode(_wall_mode, rig.cam.global_position)

# ---- interactive controls -------------------------------------------------

func _unhandled_input(e: InputEvent) -> void:
	if not (e is InputEventKey and e.pressed and not e.echo):
		return
	match e.physical_keycode:
		KEY_1: rig.set_mode(CameraRig.Mode.ISO_A); _frame_overview()
		KEY_2: rig.set_mode(CameraRig.Mode.ORBIT_B); _frame_overview()
		KEY_3: rig.set_mode(CameraRig.Mode.HYBRID_C); _frame_overview()
		KEY_H: _cycle_wall_mode()
		KEY_J: restaurant.set_roof(not restaurant.roof.visible)
		KEY_L: restaurant.set_zone_labels(not restaurant.zone_labels.visible)
		KEY_K: view.set_hud_visible(not view._hud.visible)
		KEY_TAB: view.cycle_overlay()
		KEY_F: rig.focus_next()
		KEY_G: rig.return_to_overview()
		KEY_SPACE: playing = not playing
		KEY_R: clock = 0.0; _apply_snapshot()
		KEY_P: clock = MockService.peak_time(scenario); playing = false; _apply_snapshot()
		KEY_COMMA: speed = maxf(0.25, speed * 0.5)
		KEY_PERIOD: speed = minf(8.0, speed * 2.0)
		KEY_F1: _set_scenario(0)
		KEY_F2: _set_scenario(1)
		KEY_F3: _set_scenario(2)
		KEY_F4: _set_scenario(3)

func _set_scenario(s: int) -> void:
	scenario = s
	clock = 0.0
	playing = true
	_apply_snapshot()
	print("[V0] scenario = %s" % MockService.scenario_names()[scenario])

func _cycle_wall_mode() -> void:
	_wall_mode = (_wall_mode + 1) % 4
	_apply_walls()

# ---- capture-harness hook -------------------------------------------------

func capture_configure(cfg: Dictionary) -> void:
	if cfg.has("treatment") and cfg["treatment"] != _treatment:
		_treatment = cfg["treatment"]
		for c in get_children():
			if c is DirectionalLight3D or c is WorldEnvironment:
				c.queue_free()
		Stage.setup(self, _treatment)
	if cfg.has("scenario"):
		scenario = int(cfg["scenario"])
	if cfg.has("seek"):
		if str(cfg["seek"]).to_lower() == "peak":
			clock = MockService.peak_time(scenario)
		else:
			clock = float(cfg["seek"])
	if cfg.has("overlay"):
		match str(cfg["overlay"]).to_lower():
			"off": view.set_overlay_mode(ServiceView.Overlay.OFF)
			"minimal": view.set_overlay_mode(ServiceView.Overlay.MINIMAL)
			"full": view.set_overlay_mode(ServiceView.Overlay.FULL)
			"selection": view.set_overlay_mode(ServiceView.Overlay.SELECTION)
	if cfg.has("select"):
		view.select_table(str(cfg["select"]))
	if cfg.has("hud"):
		view.set_hud_visible(bool(cfg["hud"]))
	if cfg.has("wall_mode"):
		_wall_mode = int(cfg["wall_mode"])
	if cfg.has("roof"):
		restaurant.set_roof(bool(cfg["roof"]))
	if cfg.has("zone_labels"):
		restaurant.set_zone_labels(bool(cfg["zone_labels"]))
	playing = false
	_apply_snapshot()
	_apply_walls()
