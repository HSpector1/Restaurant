extends Node3D
## Corrected V0 scene root: warm environment + kit restaurant + Hybrid-C camera.
## CorrectedView (actors/props per scenario) and the HUD are layered on next.
## VisualOnly; owns no gameplay truth.

var restaurant: CorrectedRestaurant
var view                      # CorrectedView (added in the storytelling pass)
var rig: CameraRig
var scenario := 1
var clock := 0.0
var playing := false
const RATE := 6.0

func _ready() -> void:
	_warm_env()
	restaurant = CorrectedRestaurant.new()
	restaurant.name = "Restaurant"
	add_child(restaurant)
	restaurant.build()
	if _has_view():
		view = load("res://scripts/corrected_view.gd").new()
		view.name = "View"
		add_child(view)
		view.setup(restaurant)
	rig = CameraRig.new()
	rig.name = "CameraRig"
	add_child(rig)
	rig.register_focus_targets(restaurant.focus_targets)
	rig.set_mode(CameraRig.Mode.HYBRID_C)
	_frame_overview()
	if view:
		view.apply(MockService.snapshot(scenario, MockService.peak_time(scenario)))
	_apply_launch_args()
	print("[V0c] corrected scene ready")

var _rec_orbit := false
func _apply_launch_args() -> void:
	for a in OS.get_cmdline_user_args():
		if a.begins_with("--rec_scenario="):
			scenario = int(a.substr(15))
			if view: view.apply(MockService.snapshot(scenario, MockService.peak_time(scenario)))
		elif a == "--rec_orbit":
			_rec_orbit = true

func _process(dt: float) -> void:
	if _rec_orbit and rig:
		rig.orbit(20.0 * dt, 0.0)

func _has_view() -> bool:
	return ResourceLoader.exists("res://scripts/corrected_view.gd")

func _frame_overview() -> void:
	rig.frame(Vector3(-0.6, 0.7, 0.4), 26.0, 33.0, 12.8)

func _warm_env() -> void:
	var we := WorldEnvironment.new()
	var e := Environment.new()
	e.background_mode = Environment.BG_COLOR
	e.background_color = Color("1c1712")
	e.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	e.ambient_light_color = Color("caa981")
	e.ambient_light_energy = 0.45
	e.tonemap_mode = Environment.TONE_MAPPER_ACES
	e.tonemap_white = 6.0
	e.ssao_enabled = true
	e.ssao_intensity = 1.6
	e.ssao_radius = 0.7
	e.sdfgi_enabled = false
	we.environment = e
	add_child(we)
	# warm key sun (front, soft)
	var sun := DirectionalLight3D.new()
	sun.rotation_degrees = Vector3(-48, -35, 0)
	sun.light_color = Color("ffdcae")
	sun.light_energy = 1.15
	sun.shadow_enabled = true
	sun.shadow_blur = 1.4
	add_child(sun)
	# cooler, brighter kitchen task light (over the back)
	var kit := SpotLight3D.new()
	kit.position = Vector3(-1.0, 3.4, -3.6)
	kit.rotation_degrees = Vector3(-90, 0, 0)
	kit.light_color = Color("cfe0ff")
	kit.light_energy = 6.0
	kit.spot_range = 8.0
	kit.spot_angle = 60.0
	add_child(kit)
	# soft fill
	var fill := DirectionalLight3D.new()
	fill.rotation_degrees = Vector3(-20, 140, 0)
	fill.light_color = Color("b9c6e0"); fill.light_energy = 0.25
	add_child(fill)

# capture-harness hook
func capture_configure(cfg: Dictionary) -> void:
	if cfg.has("scenario"):
		scenario = int(cfg["scenario"])
	if cfg.has("seek"):
		clock = MockService.peak_time(scenario) if str(cfg["seek"]).to_lower() == "peak" else float(cfg["seek"])
	if view:
		view.apply(MockService.snapshot(scenario, clock))
		if cfg.has("hud_mode"):
			view.set_hud_mode(str(cfg["hud_mode"]))
	if cfg.has("focus") and rig:
		rig.interactive = false
		rig.focus_on(_v3(cfg["focus"]), float(cfg.get("focus_dist", 7.0)), false)

func _v3(s) -> Vector3:
	if s is Array and s.size() == 3:
		return Vector3(s[0], s[1], s[2])
	var p := str(s).split(",")
	return Vector3(p[0].to_float(), p[1].to_float(), p[2].to_float()) if p.size() == 3 else Vector3.ZERO
