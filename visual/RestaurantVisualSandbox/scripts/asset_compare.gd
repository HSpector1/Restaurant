extends Node3D
## Asset-assisted comparison (§29 / §11 step 7). Loads a CC0 pack asset (Universal
## Animation Library, Godot-ready GLB) next to our 1 m cube and placeholder capsule
## to test IMPORT + SCALE + ANIMATION compatibility. The source binary lives in the
## git-ignored placeholders/_assetlab/; only the rendered comparison PNG is committed.
## If the asset is absent, the scene renders a note (so it stays reproducible).

const GLB_PATH := "res://placeholders/_assetlab/UAL1_Standard.glb"

func _ready() -> void:
	Stage.setup(self, "A")
	add_child(Placeholder.floor_tile(Vector2(14, 8), Color("22262e")))

	# our known-scale references
	var cube := Placeholder.unit_cube()
	cube.position = Vector3(-3, 0, 0)
	add_child(cube)
	_label("1 m cube", Vector3(-3, 2.4, 0))

	var capsule := Placeholder.person(V0.Role.CUSTOMER)
	capsule.position = Vector3(-1, 0, 0)
	add_child(capsule)
	_label("V0 placeholder\n%.2f m" % V0.HUMAN_HEIGHT_M, Vector3(-1, 2.4, 0))

	# the CC0 asset
	var note := "asset not imported"
	var packed = load(GLB_PATH)
	if packed:
		var inst = packed.instantiate()
		add_child(inst)
		inst.position = Vector3(1.6, 0, 0)
		await get_tree().process_frame
		var h := _scene_height(inst)
		var anims := _anim_names(inst)
		# pose it with the first animation to prove animations imported
		var ap := _find_anim_player(inst)
		if ap and anims.size() > 0:
			ap.play(anims[0])
			ap.seek(0.4, true)
		note = "UAL1_Standard.glb\nmeasured %.2f m tall\n%d animations" % [h, anims.size()]
		print("[asset] imported %s: height=%.3f m, animations=%d %s" % [GLB_PATH, h, anims.size(), str(anims).substr(0, 120)])
		if h > 0.01:
			print("[asset] scale factor to reach %.2f m target = %.3f" % [V0.HUMAN_HEIGHT_M, V0.HUMAN_HEIGHT_M / h])
	else:
		print("[asset] GLB not importable/absent at ", GLB_PATH)
	_label(note, Vector3(1.6, 2.4, 0), Color("52b788"))

	var rig := CameraRig.new()
	rig.interactive = true
	add_child(rig)
	rig.set_mode(CameraRig.Mode.ORBIT_B)
	rig.frame(Vector3(-0.6, 1.0, 0), 20.0, 12.0, 9.0)

func _label(text: String, pos: Vector3, color := Color.WHITE) -> void:
	var l := Placeholder.label(text, 0.24, color)
	l.position = pos
	add_child(l)

func _scene_height(n: Node) -> float:
	var merged := AABB()
	var first := true
	for mi in _all_meshes(n):
		var a: AABB = mi.get_aabb()
		a = mi.global_transform * a
		if first:
			merged = a
			first = false
		else:
			merged = merged.merge(a)
	return merged.size.y if not first else 0.0

func _all_meshes(n: Node, acc: Array = []) -> Array:
	if n is MeshInstance3D:
		acc.append(n)
	for c in n.get_children():
		_all_meshes(c, acc)
	return acc

func _find_anim_player(n: Node) -> AnimationPlayer:
	if n is AnimationPlayer:
		return n
	for c in n.get_children():
		var r := _find_anim_player(c)
		if r:
			return r
	return null

func _anim_names(n: Node) -> Array:
	var ap := _find_anim_player(n)
	if ap == null:
		return []
	var out := []
	for a in ap.get_animation_list():
		if a != "RESET":
			out.append(a)
	return out
