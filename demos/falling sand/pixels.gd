extends RefCounted
class_name Pixels

enum {EMPTY, WATER, SAND, GROUND}

var material_instances : Dictionary[int, Variant] = {
	EMPTY : null,
	WATER : WaterPixel.instance,
	SAND : SandPixel.instance,
	GROUND : GroundPixel.instance
}

enum {FLUID, SOLID}

static var material_properties : Dictionary[int, MaterialProperties] = {
	EMPTY : MaterialProperties.new(Color.TRANSPARENT, FLUID),
	WATER : MaterialProperties.new(Color.BLUE, FLUID),
	SAND : MaterialProperties.new(Color.SANDY_BROWN, SOLID),
	GROUND : MaterialProperties.new(Color.DARK_GREEN, SOLID)
}

class MaterialProperties:
	var DISPLAY_COLOR : Color
	var CLASS : int

	func _init(display_color_, class_) -> void:
		DISPLAY_COLOR = display_color_
		CLASS = class_

func _init(sand_state : FallingSand.SandState):
	for pixel_type in material_instances.values():
		if pixel_type is BasePixel:
			pixel_type.init(sand_state)

func set_shader_colors(sprite : Sprite2D):
	var colors = material_properties.values().map(func(x): return x.DISPLAY_COLOR)

	var m : ShaderMaterial = sprite.material
	m.set_shader_parameter("pixel_colors", colors)

class BasePixel:
	var sand_state : FallingSand.SandState
	var pos : Vector2i
	var pixel_state : Color

	const EMPTY_CELL = FallingSand.SandState.EMPTY_CELL
	
	func init(sand_state_ : FallingSand.SandState):
		sand_state = sand_state_
		
	func process(pos_ : Vector2i, pixel_state_: Color):
		return 
		
	func get_new_position() -> Vector2i:
		return pos

	func __is_available(new_pos) -> bool:
		return sand_state.bitmap_data.is_cell_occupied(new_pos) == false

	func __get_cell(at_pos) -> Color:
		return sand_state.get_cell(at_pos)

	func __get_material(at_pos) -> int:
		var p =__get_cell(at_pos)

		return Pixels.STATE_TO_MATERIAL(p)

class BaseProcessedPixel extends BasePixel:
	
	func process(pos_ : Vector2i, pixel_state_: Color):
		pos = pos_
		pixel_state = pixel_state_

		var old_pos = pos
		var new_pos = get_new_position()
	
		if new_pos != old_pos:
		
			var swap = __get_cell(new_pos) 

			sand_state.set_cell(old_pos, swap)
			sand_state.set_cell(new_pos, pixel_state)


class SandPixel extends BaseProcessedPixel: 
	static var instance : BaseProcessedPixel = SandPixel.new()

	func __is_available(new_pos) -> bool:
		return sand_state.bitmap_data.is_cell_solid(new_pos) == false
	
	func get_new_position():
		var down = pos + Vector2i.DOWN

		if __is_available(down):			
			return down

		var x_order = [-1, 1]
		x_order.shuffle()

		for x in x_order:
			var side = down + Vector2i(x, 0)
			if __is_available(side):
				return side

		return pos

	
class WaterPixel extends BaseProcessedPixel:
	static var instance : BaseProcessedPixel = WaterPixel.new()

	func get_new_position():
		var down = pos + Vector2i.DOWN

		## DOWN
		if __is_available(down):			
			return down


		##SIDE DOWN
		var x_order = [-1, 1]
		x_order.shuffle()

		for x in x_order:
			var side = down + Vector2i(x, 0)
			if __is_available(side):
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
					if __is_available(new_side) or x > other:
						lowest[d] = x
						break
					if __is_available(pos + Vector2i(d * x, 0)) == false:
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

## could be moved into sand_state, automatically choose 
static func STATE_FROM_MATERIAL(type : int):
	return Color8(0, 0, 0, type)

static func STATE_IS_MATERIAL(col : Color, type : int):
	return Pixels.STATE_TO_MATERIAL(col) == type

static func STATE_TO_MATERIAL(col : Color):
	return col.a8

static func IS_MATERIAL_SOLID(material : int):
	return material_properties[material].CLASS == SOLID

static func IS_STATE_SOLID(col : Color):
	return Pixels.IS_MATERIAL_SOLID(Pixels.STATE_TO_MATERIAL(col))


#static func col_vec4f(col : Color):
#	return Vector4(col.r, col.g, col.b, col.a)
