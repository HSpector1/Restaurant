extends Node3D
## Scale-reference scene (§17). A labelled lineup so every imported asset can be
## compared against known human-scale primitives — the scene is NOT re-scaled to
## look right; assets are scaled to match this. VisualOnly.

func _ready() -> void:
	Stage.setup(self, "A")
	var floor := Placeholder.floor_tile(Vector2(26, 12), Color("22262e"))
	add_child(floor)
	_grid()

	var x := -9.0
	var step := 2.6
	x = _place(Placeholder.unit_cube(), x, "1 m cube", "1.0 × 1.0 × 1.0 m")
	x += step
	x = _place(Placeholder.person(V0.Role.CUSTOMER), x, "Adult", "%.2f m tall" % V0.HUMAN_HEIGHT_M)
	x += step
	x = _place(Placeholder.door_frame(), x, "Door", "%.2f × %.2f m" % [V0.DOOR_HEIGHT_M, V0.DOOR_WIDTH_M])
	x += step
	x = _place(Placeholder.table(2), x, "Table 2-top", "H %.2f m" % V0.TABLE_HEIGHT_M)
	x += step + 0.6
	x = _place(Placeholder.table(4), x, "Table 4-top", "%.2f × %.2f m" % [V0.TABLE_4TOP.x, V0.TABLE_4TOP.y])
	x += step + 0.6
	x = _place(Placeholder.chair(), x, "Chair", "seat %.2f m" % V0.CHAIR_SEAT_H_M)
	x += step
	x = _place(Placeholder.counter(1.2), x, "Counter", "H %.2f m" % V0.COUNTER_HEIGHT_M)
	x += step
	x = _place(Placeholder.appliance(), x, "Appliance", "%.2f × %.2f m" % [V0.APPLIANCE_W_M, V0.APPLIANCE_H_M])

	# aisle-width reference strip (main / kitchen / pinch) laid on the floor
	_aisle_swatch(Vector3(-9, 0.02, 3.5), V0.AISLE_MAIN_M, V0.C_CALM, "main aisle %.2f m" % V0.AISLE_MAIN_M)
	_aisle_swatch(Vector3(-4, 0.02, 3.5), V0.AISLE_KITCHEN_M, V0.C_WAIT_SOFT, "kitchen %.2f m" % V0.AISLE_KITCHEN_M)
	_aisle_swatch(Vector3(0.5, 0.02, 3.5), V0.AISLE_PINCH_M, V0.C_ALERT, "pinch %.2f m" % V0.AISLE_PINCH_M)

	var rig := CameraRig.new()
	rig.interactive = true
	add_child(rig)
	rig.set_mode(CameraRig.Mode.ORBIT_B)
	rig.frame(Vector3(0, 1.0, 0), 18.0, 20.0, 17.0)

func _place(node: Node3D, x: float, title: String, dim: String) -> float:
	node.position = Vector3(x, 0, 0)
	add_child(node)
	var l1 := Placeholder.label(title, 0.30, Color.WHITE)
	l1.position = Vector3(x, 2.55, 0)
	add_child(l1)
	var l2 := Placeholder.label(dim, 0.22, Color("9fb3c8"))
	l2.position = Vector3(x, 2.25, 0)
	add_child(l2)
	return x

func _grid() -> void:
	# 1 m grid lines so scale is legible without reading every label
	var mat := MatLib.flat(Color("2f3540"), true)
	for i in range(-13, 14):
		var line := MeshInstance3D.new()
		var m := BoxMesh.new()
		m.size = Vector3(0.02, 0.001, 12)
		line.mesh = m
		line.material_override = mat
		line.position = Vector3(i, 0.01, 0)
		add_child(line)

func _aisle_swatch(pos: Vector3, width: float, color: Color, text: String) -> void:
	var strip := Placeholder.floor_tile(Vector2(width, 2.0), color)
	strip.material_override = MatLib.transparent(color, 0.45)
	strip.position = pos
	add_child(strip)
	var l := Placeholder.label(text, 0.20, color.lightened(0.3))
	l.position = pos + Vector3(0, 0.6, 0)
	add_child(l)
