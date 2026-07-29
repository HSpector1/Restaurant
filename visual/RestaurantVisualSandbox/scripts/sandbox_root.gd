extends Node3D
## V0 sandbox root. Builds the stage, the gray-box restaurant, and the camera rig,
## and wires interactive controls. The scripted service + overlays are layered on
## in Phase B (mock_service.gd). Presentation-only; owns no gameplay truth.

var restaurant: Restaurant
var rig: CameraRig
var _wall_mode: int = Restaurant.WallMode.AUTO_HIDE
var _treatment := "A"

func _ready() -> void:
	Stage.setup(self, _treatment)
	restaurant = Restaurant.new()
	restaurant.name = "Restaurant"
	add_child(restaurant)
	restaurant.build()

	rig = CameraRig.new()
	rig.name = "CameraRig"
	add_child(rig)
	rig.set_mode(CameraRig.Mode.ORBIT_B)
	rig.register_focus_targets(restaurant.focus_targets)
	_frame_overview()
	_apply_walls()
	print("[V0] sandbox shell ready: %d tables, %d stations." % [restaurant.tables.size(), restaurant.stations.size()])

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

func _process(_dt: float) -> void:
	# camera-relative wall handling follows the camera each frame
	if _wall_mode != Restaurant.WallMode.SOLID:
		_apply_walls()

func _unhandled_input(e: InputEvent) -> void:
	if e is InputEventKey and e.pressed and not e.echo:
		match e.physical_keycode:
			KEY_1:
				rig.set_mode(CameraRig.Mode.ISO_A); _frame_overview()
			KEY_2:
				rig.set_mode(CameraRig.Mode.ORBIT_B); _frame_overview()
			KEY_3:
				rig.set_mode(CameraRig.Mode.HYBRID_C); _frame_overview()
			KEY_H:
				_cycle_wall_mode()
			KEY_J:
				restaurant.set_roof(not restaurant.roof.visible)
			KEY_L:
				restaurant.set_zone_labels(not restaurant.zone_labels.visible)
			KEY_F:
				rig.focus_next()
			KEY_G:
				rig.return_to_overview()

func _cycle_wall_mode() -> void:
	_wall_mode = (_wall_mode + 1) % 4
	_apply_walls()
	print("[V0] wall mode = %s" % Restaurant.WallMode.keys()[_wall_mode])

# ---- capture-harness hook (set treatment / wall mode for shell shots) ------
func capture_configure(cfg: Dictionary) -> void:
	if cfg.has("treatment") and cfg["treatment"] != _treatment:
		_treatment = cfg["treatment"]
		for c in get_children():
			if c is DirectionalLight3D or c is WorldEnvironment:
				c.queue_free()
		Stage.setup(self, _treatment)
	if cfg.has("wall_mode"):
		_wall_mode = int(cfg["wall_mode"])
	if cfg.has("roof"):
		restaurant.set_roof(bool(cfg["roof"]))
	if cfg.has("zone_labels"):
		restaurant.set_zone_labels(bool(cfg["zone_labels"]))
	_apply_walls()
