extends RefCounted
class_name Pixels

enum {EMPTY, SAND, WATER, SOLID}

var material_instances : Dictionary[int, Variant] = {
	EMPTY : null,
	SAND : SandPixel.instance,
	WATER : WaterPixel.instance,
	SOLID : SolidPixel.instance
}

func _init(state : FallingSand.SandState):
	for pixel_type in material_instances.values():
		if pixel_type is BasePixel:
			pixel_type.init(state)

func set_shader_colors(sprite : Sprite2D):
	var colors = material_instances.values().map(func(x): return FallingSandUtil.col_vec4f(x.DISPLAY_COLOR) if x != null else Color(0, 0, 0, 0))

	var m : ShaderMaterial = sprite.material
	m.set_shader_parameter("pixel_colors", colors)



class BasePixel:
	var state : FallingSand.SandState
	var pos : Vector2i
	var pixel_state : Color

	const EMPTY = FallingSand.SandState.EMPTY_CELL
	
	func init(state_ : FallingSand.SandState):
		state = state_
		
	func load(pos_ : Vector2i, pixel_state_: Color):
		pos = pos_
		pixel_state = pixel_state_
		
		var old_pos = pos
		var new_pos = process()
	
		state.set_cell(old_pos, EMPTY)
		state.set_cell(new_pos, pixel_state)
		
	func process() -> Vector2i:
		return pos

class SandPixel extends BasePixel: 
	static var instance : BasePixel = SandPixel.new()
	static var DISPLAY_COLOR = Color8(255, 0, 0, 255)
	
	func process():
		return pos + Vector2i.DOWN

	
class WaterPixel extends BasePixel:
	static var instance : BasePixel = WaterPixel.new()
	static var DISPLAY_COLOR = Color.BLUE
	
class SolidPixel extends BasePixel:
	static var instance : BasePixel = SolidPixel.new()
	static var DISPLAY_COLOR = Color.BROWN
	
