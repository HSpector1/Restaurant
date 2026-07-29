class_name Placeholder
## Primitive placeholder builders (§11 placeholder-first). Every dimension reads
## from the V0 scale lock so nothing is scaled per-scene "to look right" (§17).
## All nodes are returned with their BASE at y=0 for trivial floor placement.
## VisualOnly — geometry carries no gameplay meaning.
extends RefCounted

# ---- primitives -----------------------------------------------------------

static func box(size: Vector3, color: Color, base_at_zero := true) -> MeshInstance3D:
	var mi := MeshInstance3D.new()
	var m := BoxMesh.new()
	m.size = size
	mi.mesh = m
	mi.material_override = MatLib.flat(color)
	if base_at_zero:
		mi.position.y = size.y * 0.5
	return mi

static func cylinder(height: float, radius: float, color: Color) -> MeshInstance3D:
	var mi := MeshInstance3D.new()
	var m := CylinderMesh.new()
	m.height = height
	m.top_radius = radius
	m.bottom_radius = radius
	m.radial_segments = 16
	mi.mesh = m
	mi.material_override = MatLib.flat(color)
	mi.position.y = height * 0.5
	return mi

static func floor_tile(size: Vector2, color: Color) -> MeshInstance3D:
	var mi := MeshInstance3D.new()
	var m := PlaneMesh.new()
	m.size = size
	mi.mesh = m
	mi.material_override = MatLib.flat(color)
	return mi

static func wall(length: float, height: float, thick: float, color: Color) -> MeshInstance3D:
	return box(Vector3(length, height, thick), color)

static func label(text: String, size := 0.28, color := Color.WHITE) -> Label3D:
	var l := Label3D.new()
	l.text = text
	l.font_size = 64
	l.pixel_size = size / 64.0
	l.modulate = color
	l.billboard = BaseMaterial3D.BILLBOARD_ENABLED
	l.no_depth_test = false
	l.outline_size = 12
	l.outline_modulate = Color(0, 0, 0, 0.8)
	return l

# ---- furniture ------------------------------------------------------------

static func chair(color := Color("6b7280")) -> Node3D:
	var n := Node3D.new()
	var seat := box(Vector3(0.42, 0.06, 0.42), color)
	seat.position.y = V0.CHAIR_SEAT_H_M
	n.add_child(seat)
	var back := box(Vector3(0.42, 0.45, 0.05), color)
	back.position = Vector3(0, V0.CHAIR_SEAT_H_M + 0.22, -0.18)
	n.add_child(back)
	# four thin legs
	for sx in [-0.17, 0.17]:
		for sz in [-0.17, 0.17]:
			var leg := box(Vector3(0.04, V0.CHAIR_SEAT_H_M, 0.04), color)
			leg.position = Vector3(sx, V0.CHAIR_SEAT_H_M * 0.5, sz)
			n.add_child(leg)
	return n

## Dining table with N seats and a floating STATE DISC (colored by scenario, §22).
static func table(seats: int, color := Color("8a8f98")) -> Node3D:
	var n := Node3D.new()
	n.name = "Table"
	var top_size: Vector2 = V0.TABLE_2TOP if seats <= 2 else V0.TABLE_4TOP
	var top := box(Vector3(top_size.x, 0.05, top_size.y), color)
	top.position.y = V0.TABLE_HEIGHT_M
	top.name = "Top"
	n.add_child(top)
	var post := box(Vector3(0.10, V0.TABLE_HEIGHT_M, 0.10), color)
	n.add_child(post)
	# seats around the long axis
	var seat_positions := _seat_ring(seats, top_size)
	for i in seat_positions.size():
		var ch := chair()
		ch.position = seat_positions[i].position
		ch.rotation.y = seat_positions[i].yaw
		n.add_child(ch)
	# floating state disc above the table (readability, §22/§25)
	var disc := _state_disc()
	disc.name = "StateDisc"
	disc.position = Vector3(0, V0.TABLE_HEIGHT_M + 0.55, 0)
	n.add_child(disc)
	return n

static func _seat_ring(seats: int, top: Vector2) -> Array:
	var out := []
	var dx := top.x * 0.5 + 0.30
	var dz := top.y * 0.5 + 0.30
	if seats <= 2:
		out.append({"position": Vector3(-dx, 0, 0), "yaw": deg_to_rad(90)})
		out.append({"position": Vector3(dx, 0, 0), "yaw": deg_to_rad(-90)})
	else:
		out.append({"position": Vector3(-dx, 0, -0.2), "yaw": deg_to_rad(90)})
		out.append({"position": Vector3(-dx, 0, 0.2), "yaw": deg_to_rad(90)})
		out.append({"position": Vector3(dx, 0, -0.2), "yaw": deg_to_rad(-90)})
		out.append({"position": Vector3(dx, 0, 0.2), "yaw": deg_to_rad(-90)})
	return out

## A thin, always-visible disc used as a table/station status pip.
static func _state_disc(color := V0.C_CALM) -> MeshInstance3D:
	var mi := MeshInstance3D.new()
	var m := CylinderMesh.new()
	m.height = 0.07
	m.top_radius = 0.34
	m.bottom_radius = 0.34
	m.radial_segments = 22
	mi.mesh = m
	mi.material_override = MatLib.flat(color, false, 0.9)
	return mi

static func counter(length: float, color := Color("7a7f88")) -> Node3D:
	var n := Node3D.new()
	var c := box(Vector3(length, V0.COUNTER_HEIGHT_M, 0.7), color)
	n.add_child(c)
	return n

static func appliance(color := Color("5b6068")) -> Node3D:
	var n := Node3D.new()
	n.add_child(box(Vector3(V0.APPLIANCE_W_M, V0.APPLIANCE_H_M, 0.7), color))
	return n

static func door_frame(color := Color("caa06a")) -> Node3D:
	var n := Node3D.new()
	var post_w := 0.12
	for sx in [-1, 1]:
		var post := box(Vector3(post_w, V0.DOOR_HEIGHT_M, 0.16), color)
		post.position.x = sx * (V0.DOOR_WIDTH_M * 0.5 + post_w * 0.5)
		n.add_child(post)
	var lintel := box(Vector3(V0.DOOR_WIDTH_M + post_w * 2, 0.16, 0.16), color)
	lintel.position.y = V0.DOOR_HEIGHT_M
	n.add_child(lintel)
	return n

## 1 m reference cube (wire-look via emissive edges + translucent body).
static func unit_cube(color := Color("ffd166")) -> Node3D:
	var n := Node3D.new()
	var body := box(Vector3(1, 1, 1), color)
	body.material_override = MatLib.transparent(color, 0.25)
	n.add_child(body)
	return n

# ---- actors (§21 role readability: colour + a second, non-colour signal) --

static func person(role: int) -> Node3D:
	var info: Dictionary = V0.ROLE[role]
	var h: float = info["height"]
	var col: Color = info["color"]
	var n := Node3D.new()
	n.name = "Actor_" + str(info["name"])
	# body capsule, feet at y=0
	var body := MeshInstance3D.new()
	var cap := CapsuleMesh.new()
	cap.height = h
	cap.radius = V0.HUMAN_RADIUS_M
	cap.radial_segments = 12
	cap.rings = 6
	body.mesh = cap
	body.material_override = MatLib.flat(col)
	body.position.y = h * 0.5
	body.name = "Body"
	n.add_child(body)
	# a small "head" cap so silhouettes read as people, tinted by role
	var head := MeshInstance3D.new()
	var hs := SphereMesh.new()
	hs.radius = 0.16
	hs.height = 0.32
	head.mesh = hs
	head.material_override = MatLib.flat(col.lightened(0.15))
	head.position.y = h - 0.12
	n.add_child(head)
	_attach_role_signal(n, role, h)
	return n

## The mandatory SECOND signal per role — never colour alone (§21).
static func _attach_role_signal(n: Node3D, role: int, h: float) -> void:
	match role:
		V0.Role.COOK:  # white toque
			var toque := cylinder(0.22, 0.14, Color.WHITE)
			toque.position = Vector3(0, h - 0.02, 0)
			n.add_child(toque)
		V0.Role.SERVER:  # tray held forward
			var tray := box(Vector3(0.34, 0.03, 0.28), Color("cfd8e3"))
			tray.position = Vector3(0, h * 0.62, 0.32)
			n.add_child(tray)
		V0.Role.HOST:  # clipboard
			var cb := box(Vector3(0.20, 0.26, 0.02), Color("2b3a44"))
			cb.position = Vector3(0.20, h * 0.60, 0.20)
			cb.rotation.x = deg_to_rad(-20)
			n.add_child(cb)
		V0.Role.BUSSER:  # bus bin
			var bin := box(Vector3(0.34, 0.22, 0.26), Color("2f6b4a"))
			bin.position = Vector3(0, h * 0.55, 0.30)
			n.add_child(bin)
		V0.Role.MANAGER:  # floating star marker
			var star := label("★", 0.5, Color("ffd166"))
			star.position = Vector3(0, h + 0.45, 0)
			n.add_child(star)
		V0.Role.CUSTOMER:
			pass  # guests carry no staff prop; identity is "the ones being served"
