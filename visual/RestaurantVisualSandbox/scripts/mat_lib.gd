class_name MatLib
## Cached flat materials so the whole sandbox shares a small material set
## (keeps draw calls / state changes down — §28). VisualOnly.
extends RefCounted

static var _cache: Dictionary = {}

static func flat(color: Color, unshaded := false, emit := 0.0) -> StandardMaterial3D:
	var key := "%s|%s|%.2f" % [color.to_html(), unshaded, emit]
	if _cache.has(key):
		return _cache[key]
	var m := StandardMaterial3D.new()
	m.albedo_color = color
	m.roughness = 0.85
	m.metallic = 0.0
	if unshaded:
		m.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	if emit > 0.0:
		m.emission_enabled = true
		m.emission = color
		m.emission_energy_multiplier = emit
	_cache[key] = m
	return m

static func transparent(color: Color, alpha: float) -> StandardMaterial3D:
	var key := "T|%s|%.2f" % [color.to_html(), alpha]
	if _cache.has(key):
		return _cache[key]
	var m := StandardMaterial3D.new()
	var c := color
	c.a = alpha
	m.albedo_color = c
	m.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	m.roughness = 0.9
	_cache[key] = m
	return m
