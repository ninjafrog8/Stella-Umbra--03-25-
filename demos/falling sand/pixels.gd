extends RefCounted
class_name Pixels

## must have fluids and SOLID pixels stored together
enum {EMPTY, WATER, SAND, GROUND}

var material_instances : Dictionary[int, Variant] = {
	EMPTY : null,
	WATER : WaterPixel.instance,
	SAND : SandPixel.instance,
	GROUND : GroundPixel.instance
}

enum {FLUID, SOLID}
const solid_pixels : Dictionary[int, int] = {
	EMPTY : FLUID,
	WATER : FLUID,
	SAND : SOLID,
	GROUND : SOLID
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

	const EMPTY_CELL = FallingSand.SandState.EMPTY_CELL
	
	func init(state_ : FallingSand.SandState):
		state = state_
		
	func process(pos_ : Vector2i, pixel_state_: Color):
		pos = pos_
		pixel_state = pixel_state_
		
		var old_pos = pos
		var new_pos = get_new_position()
	
		var swap = __get_cell(new_pos) 

		state.set_cell(old_pos, swap)
		state.set_cell(new_pos, pixel_state)
		
	func get_new_position() -> Vector2i:
		return pos

	func __is_empty(new_pos) -> bool:
		var p = __get_cell(new_pos)
		return p == EMPTY_CELL

	func __get_cell(at_pos) -> Color:
		return state.get_cell(at_pos)

	func __get_material(at_pos) -> int:
		var p =__get_cell(at_pos)

		return Pixels.STATE_TO_MATERIAL(p)



class SandPixel extends BasePixel: 
	static var instance : BasePixel = SandPixel.new()

	## use enum for colors / other pixel properties object?
	static var DISPLAY_COLOR = Color.SANDY_BROWN

	func __is_empty(new_pos) -> bool:
		var p = state.get_cell(new_pos)
		return Pixels.IS_STATE_SOLID(p) == false
	
	func get_new_position():
		var down = pos + Vector2i.DOWN

		if __is_empty(down):			
			return down

		var x_order = [-1, 1]
		x_order.shuffle()

		for x in x_order:
			var side = down + Vector2i(x, 0)
			if __is_empty(side):
				return side

		return pos

	
class WaterPixel extends BasePixel:
	static var instance : BasePixel = WaterPixel.new()
	static var DISPLAY_COLOR = Color.BLUE

	func get_new_position():
		var down = pos + Vector2i.DOWN

		## DOWN
		if __is_empty(down):			
			return down


		##SIDE DOWN
		var x_order = [-1, 1]
		x_order.shuffle()

		for x in x_order:
			var side = down + Vector2i(x, 0)
			if __is_empty(side):
				return side

		## FLOW
		var lowest : Dictionary = {
			-1: INF,
			1: INF
		}

		var other = INF
		for d in [-1, 1]:
			for x in range(1, 200):
					var new_side = down + Vector2i(d * x, 0)
					if __is_empty(new_side) or x > other:
						lowest[d] = x
						break
					if __is_empty(pos + Vector2i(d * x, 0)) == false:
						lowest[d] = INF
						break

			other = lowest[d]

		var lowest_val = lowest.values().min()
		if lowest_val != INF:
			if lowest[-1] == lowest[1]:
				return pos + Vector2i(x_order[0], 0)

			if lowest[-1] == lowest_val:
				return pos + Vector2i(-1, 0)
			return pos + Vector2i(1, 0)

		return pos
	
class GroundPixel extends BasePixel:
	static var instance : BasePixel = GroundPixel.new()
	static var DISPLAY_COLOR = Color.DARK_GREEN	
	
static func STATE_FROM_MATERIAL(type : int):
	return Color8(0, 0, 0, type)

static func STATE_IS_MATERIAL(col : Color, type : int):
	return Pixels.STATE_TO_MATERIAL(col) == type

static func STATE_TO_MATERIAL(col : Color):
	return col.a8

static func IS_MATERIAL_SOLID(material : int):
	return solid_pixels[material] == SOLID

static func IS_STATE_SOLID(col : Color):
	return Pixels.IS_MATERIAL_SOLID(Pixels.STATE_TO_MATERIAL(col))
