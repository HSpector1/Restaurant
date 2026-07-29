extends Node
## Reproducible screenshot harness (§29 evidence). Renders capturable scenes to
## PNG files at absolute OS paths, no manual screenshotting. VisualOnly / Prototype.
##
## Usage (from a shell):
##   Godot --path PROJ res://scenes/diagnostics/Capture.tscn -- \
##       --scene=res://scenes/sandbox/ScaleReference.tscn --out=/abs/out.png \
##       --cam=orbit --pivot=0,1,0 --yaw=20 --pitch=22 --size=17 --wait=8
## or a batch:
##   Godot --path PROJ res://scenes/diagnostics/Capture.tscn -- --shots=res://data/shots_all.json
##
## A shot object: {scene,out,cam,pivot,yaw,pitch,size,wait, config:{...}}
## `config` is passed to the loaded scene's optional capture_configure() so the
## restaurant sandbox can be set to a scenario / seek time / overlay / treatment.

var _args := {}

func _ready() -> void:
	_args = _parse_args(OS.get_cmdline_user_args())
	get_window().size = Vector2i(int(_args.get("w", 1920)), int(_args.get("h", 1080)))
	var shots := _build_shots()
	print("[capture] %d shot(s)" % shots.size())
	var ok := 0
	for shot in shots:
		if await _run_shot(shot):
			ok += 1
	print("[capture] done: %d/%d ok" % [ok, shots.size()])
	get_tree().quit(0 if ok == shots.size() else 1)

func _build_shots() -> Array:
	if _args.has("shots"):
		var txt := FileAccess.get_file_as_string(_args["shots"])
		var data: Variant = JSON.parse_string(txt)
		if typeof(data) == TYPE_DICTIONARY and data.has("shots"):
			return data["shots"]
		if typeof(data) == TYPE_ARRAY:
			return data
		push_error("[capture] bad shots file: " + _args["shots"])
		return []
	# single inline shot
	return [{
		"scene": _args.get("scene", "res://scenes/sandbox/Sandbox.tscn"),
		"out": _args.get("out", "/tmp/v0_capture.png"),
		"cam": _args.get("cam", ""),
		"pivot": _args.get("pivot", ""),
		"yaw": _args.get("yaw", ""),
		"pitch": _args.get("pitch", ""),
		"size": _args.get("size", ""),
		"wait": int(_args.get("wait", 10)),
	}]

func _run_shot(shot: Dictionary) -> bool:
	var scene_path: String = shot.get("scene", "")
	var packed: PackedScene = load(scene_path)
	if packed == null:
		push_error("[capture] cannot load " + scene_path)
		return false
	var inst := packed.instantiate()
	add_child(inst)
	# let the scene build itself
	await get_tree().process_frame
	await get_tree().process_frame
	# scene-specific configuration (scenario/seek/overlay/treatment)
	if shot.has("config") and inst.has_method("capture_configure"):
		inst.capture_configure(shot["config"])
		await get_tree().process_frame
	# camera override
	var rig := _find_rig(inst)
	if rig and shot.get("cam", "") != "":
		rig.interactive = false
		match str(shot["cam"]).to_lower():
			"iso": rig.set_mode(CameraRig.Mode.ISO_A)
			"orbit": rig.set_mode(CameraRig.Mode.ORBIT_B)
			"hybrid": rig.set_mode(CameraRig.Mode.HYBRID_C)
		var pivot: Vector3 = _to_vec3(shot.get("pivot", ""), rig.pivot)
		var yaw: float = _to_f(shot.get("yaw", ""), rig.yaw)
		var pitch: float = _to_f(shot.get("pitch", ""), rig.pitch)
		var siz: float = _to_f(shot.get("size", ""), (rig.ortho_size if rig.cam.projection == Camera3D.PROJECTION_ORTHOGONAL else rig.distance))
		rig.frame(pivot, yaw, pitch, siz)
		# hybrid focus: after framing the overview, focus on a target (§19 Candidate C)
		if shot.has("config") and shot["config"].has("focus"):
			rig.focus_on(_to_vec3(shot["config"]["focus"], rig.pivot), _to_f(shot["config"].get("focus_dist", 9.0), 9.0), false)
	# settle then capture
	var wait: int = int(shot.get("wait", 10))
	for i in wait:
		await get_tree().process_frame
	await RenderingServer.frame_post_draw
	var img := get_viewport().get_texture().get_image()
	var out: String = shot.get("out", "capture.png")
	if not out.begins_with("/") and _args.has("outdir"):
		out = _args["outdir"].rstrip("/") + "/" + out
	DirAccess.make_dir_recursive_absolute(out.get_base_dir())
	var err := img.save_png(out)
	print("[capture] %s  (%dx%d, err=%d) <- %s" % [out, img.get_width(), img.get_height(), err, scene_path])
	inst.queue_free()
	await get_tree().process_frame
	return err == OK

# ---- helpers --------------------------------------------------------------

func _find_rig(n: Node) -> CameraRig:
	if n is CameraRig:
		return n
	for c in n.get_children():
		var r := _find_rig(c)
		if r:
			return r
	return null

func _parse_args(argv: PackedStringArray) -> Dictionary:
	var d := {}
	for a in argv:
		if a.begins_with("--"):
			var kv := a.substr(2).split("=", true, 1)
			d[kv[0]] = kv[1] if kv.size() > 1 else "1"
	return d

func _to_vec3(s: Variant, fallback: Vector3) -> Vector3:
	if s == null:
		return fallback
	if s is Array and s.size() == 3:
		return Vector3(s[0], s[1], s[2])
	var text := str(s)
	if text == "":
		return fallback
	var parts := text.split(",")
	if parts.size() == 3:
		return Vector3(parts[0].to_float(), parts[1].to_float(), parts[2].to_float())
	return fallback

func _to_f(s: Variant, fallback: float) -> float:
	if s == null:
		return fallback
	if s is float or s is int:
		return float(s)
	var text := str(s)
	if text == "":
		return fallback
	return text.to_float()
