class_name CameraRig
extends Node3D
## Three camera candidates in one rig (§19):
##   ISO_A    — classic isometric: orthographic, fixed high 3/4 angle, 90° step rotation.
##   ORBIT_B  — rotatable management camera: free orbit / pan / zoom within bounds.
##   HYBRID_C — overview by default; focus on a target then return to overview.
##
## Driven interactively (mouse/keys) AND programmatically (capture harness).
## VisualOnly.

enum Mode { ISO_A, ORBIT_B, HYBRID_C }

@export var mode: int = Mode.ORBIT_B
@export var interactive: bool = true

var pivot: Vector3 = Vector3.ZERO
var yaw: float = 45.0
var pitch: float = 34.0
var distance: float = 22.0
var ortho_size: float = 22.0
var cam: Camera3D

const PITCH_MIN := 14.0
const PITCH_MAX := 80.0
const DIST_MIN := 6.0
const DIST_MAX := 48.0
const ORTHO_MIN := 7.0
const ORTHO_MAX := 44.0
const ISO_YAW := 45.0
const ISO_PITCH := 35.264   # true isometric elevation

var _focus_targets: Array = []       # Array[Vector3]
var _focus_index: int = -1
var _overview := {}
var _tween: Tween
var _pan_speed := 8.0

func _ready() -> void:
	cam = Camera3D.new()
	cam.name = "Camera3D"
	add_child(cam)
	cam.current = true
	cam.near = 0.05
	cam.far = 500.0
	_save_overview()
	apply_mode()

# ---- public API (also used by the capture harness) -----------------------

func set_mode(m: int) -> void:
	mode = m
	apply_mode()

func apply_mode() -> void:
	match mode:
		Mode.ISO_A:
			yaw = ISO_YAW
			pitch = ISO_PITCH
			distance = 80.0                      # ortho: distance only avoids clipping
			cam.projection = Camera3D.PROJECTION_ORTHOGONAL
			cam.size = ortho_size
		_:
			cam.projection = Camera3D.PROJECTION_PERSPECTIVE
			cam.fov = 50.0
			if distance < DIST_MIN:
				distance = 22.0
	_update()

func frame(p_pivot: Vector3, p_yaw: float, p_pitch: float, p_dist_or_size: float) -> void:
	pivot = p_pivot
	yaw = p_yaw
	pitch = p_pitch
	if cam and cam.projection == Camera3D.PROJECTION_ORTHOGONAL:
		ortho_size = p_dist_or_size
	else:
		distance = p_dist_or_size
	_save_overview()
	_update()

func orbit(dyaw: float, dpitch: float) -> void:
	if mode == Mode.ISO_A:
		return
	yaw = fmod(yaw - dyaw, 360.0)
	pitch = clampf(pitch + dpitch, PITCH_MIN, PITCH_MAX)
	_update()

func rotate_iso(step_deg: float) -> void:
	yaw = fmod(yaw + step_deg, 360.0)
	_update()

func zoom(factor: float) -> void:
	if cam.projection == Camera3D.PROJECTION_ORTHOGONAL:
		ortho_size = clampf(ortho_size * factor, ORTHO_MIN, ORTHO_MAX)
	else:
		distance = clampf(distance * factor, DIST_MIN, DIST_MAX)
	_update()

func pan(dx: float, dz: float) -> void:
	var yr := deg_to_rad(yaw)
	var fwd := Vector3(sin(yr), 0, cos(yr))
	var right := Vector3(cos(yr), 0, -sin(yr))
	var scale := (ortho_size if cam.projection == Camera3D.PROJECTION_ORTHOGONAL else distance) * 0.06
	pivot += (right * dx + fwd * dz) * scale
	_update()

# ---- hybrid focus (§19 Candidate C) --------------------------------------

func register_focus_targets(targets: Array) -> void:
	_focus_targets = targets.duplicate()

func focus_on(target: Vector3, dist := 9.0, tween := true) -> void:
	if _overview.is_empty():
		_save_overview()
	var to_pivot := target
	var to_pitch := 28.0
	var to_dist := dist
	if tween and is_inside_tree():
		_do_tween(to_pivot, yaw, to_pitch, to_dist)
	else:
		pivot = to_pivot; pitch = to_pitch; distance = to_dist; _update()

func focus_next() -> void:
	if _focus_targets.is_empty():
		return
	_focus_index = (_focus_index + 1) % _focus_targets.size()
	focus_on(_focus_targets[_focus_index])

func return_to_overview(tween := true) -> void:
	if _overview.is_empty():
		return
	if tween and is_inside_tree():
		_do_tween(_overview.pivot, _overview.yaw, _overview.pitch, _overview.distance)
	else:
		pivot = _overview.pivot; yaw = _overview.yaw
		pitch = _overview.pitch; distance = _overview.distance
		_update()
	_focus_index = -1

func _save_overview() -> void:
	_overview = {"pivot": pivot, "yaw": yaw, "pitch": pitch, "distance": distance}

func _do_tween(p: Vector3, y: float, pt: float, d: float) -> void:
	if _tween and _tween.is_running():
		_tween.kill()
	_tween = create_tween().set_trans(Tween.TRANS_CUBIC).set_ease(Tween.EASE_OUT)
	_tween.tween_method(func(t):
		pivot = pivot.lerp(p, t)
		yaw = lerpf(yaw, y, t)
		pitch = lerpf(pitch, pt, t)
		distance = lerpf(distance, d, t)
		_update(), 0.0, 1.0, 0.6)

# ---- internal -------------------------------------------------------------

func _update() -> void:
	if not cam:
		return
	var pr := deg_to_rad(pitch)
	var yr := deg_to_rad(yaw)
	var offset := Vector3(distance * cos(pr) * sin(yr), distance * sin(pr), distance * cos(pr) * cos(yr))
	cam.global_position = pivot + offset
	cam.look_at(pivot, Vector3.UP)
	if cam.projection == Camera3D.PROJECTION_ORTHOGONAL:
		cam.size = ortho_size

# ---- interaction ----------------------------------------------------------

func _unhandled_input(event: InputEvent) -> void:
	if not interactive:
		return
	if event is InputEventMouseMotion and (event.button_mask & MOUSE_BUTTON_MASK_LEFT):
		orbit(event.relative.x * 0.3, event.relative.y * 0.3)
	elif event is InputEventMouseButton and event.pressed:
		match event.button_index:
			MOUSE_BUTTON_WHEEL_UP:
				zoom(0.92)
			MOUSE_BUTTON_WHEEL_DOWN:
				zoom(1.08)

func _process(delta: float) -> void:
	if not interactive:
		return
	var mx := 0.0
	var mz := 0.0
	if Input.is_physical_key_pressed(KEY_A): mx -= 1.0
	if Input.is_physical_key_pressed(KEY_D): mx += 1.0
	if Input.is_physical_key_pressed(KEY_W): mz += 1.0
	if Input.is_physical_key_pressed(KEY_S): mz -= 1.0
	if mx != 0.0 or mz != 0.0:
		pan(mx * _pan_speed * delta, mz * _pan_speed * delta)
