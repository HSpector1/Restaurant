class_name Stage
extends RefCounted
## Shared environment + lighting. Two visual treatments (§27):
##   "A" — clean stylized management sim: higher ambient, soft light, flat-ish, readable.
##   "B" — grounded but readable: lower ambient, stronger sun + shadows + SSAO, muted.
## The SAME gray-box geometry is rendered under both to compare (§27). VisualOnly.

static func setup(root: Node, treatment := "A") -> void:
	var we := WorldEnvironment.new()
	we.name = "WorldEnvironment"
	var env := Environment.new()
	env.background_mode = Environment.BG_COLOR
	env.tonemap_mode = Environment.TONE_MAPPER_ACES
	env.tonemap_white = 6.0
	env.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR

	var sun := DirectionalLight3D.new()
	sun.name = "Sun"
	sun.rotation_degrees = Vector3(-52.0, -46.0, 0.0)
	sun.shadow_enabled = true
	sun.shadow_blur = 1.5

	if treatment == "B":
		env.background_color = Color("0b0d10")
		env.ambient_light_color = Color("5b636e")
		env.ambient_light_energy = 0.22
		env.ssao_enabled = true
		env.ssao_intensity = 2.2
		env.ssao_radius = 0.6
		env.sdfgi_enabled = false
		sun.light_energy = 1.35
		sun.light_color = Color("fff2d9")
	else:  # "A"
		env.background_color = Color("161b22")
		env.ambient_light_color = Color("aab4c2")
		env.ambient_light_energy = 0.75
		env.ssao_enabled = true
		env.ssao_intensity = 1.0
		env.ssao_radius = 0.5
		sun.light_energy = 1.25
		sun.light_color = Color("fff6ea")

	we.environment = env
	root.add_child(we)
	root.add_child(sun)

	# a soft fill from the opposite side keeps silhouettes readable in both
	var fill := DirectionalLight3D.new()
	fill.name = "Fill"
	fill.rotation_degrees = Vector3(-28.0, 140.0, 0.0)
	fill.light_energy = 0.25
	fill.shadow_enabled = false
	root.add_child(fill)
