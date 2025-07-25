extends Node2D
class_name FallingSand

const DISPLAY_SIZE = 4

@onready var spawn_timer : Timer = $"Spawn"
@onready var sprite : Sprite2D = $"Sprite2D"
@onready var sand_state = SandState.new(self, DISPLAY_SIZE)


class BitmapData extends RefCounted:
	var size : Vector2i
	
	var any_pixels : BitMap = BitMap.new()

	## could be done using bitmap from image alpha - however materials need to be listed by solidity
	var solid_pixels : BitMap = BitMap.new()

	var static_bodies : BitMap = BitMap.new()
	var physics_bodies : BitMap	= BitMap.new()
	var solid_cells : BitMap = BitMap.new()

	var bitmaps = [any_pixels, solid_pixels, static_bodies, physics_bodies, solid_cells]
	var dirty : bool = false

	func _init(size_ : Vector2i) -> void:

		size = size_

		for b in bitmaps:
			b.create(size)

	func pixel_written(pos : Vector2i, pixel_state : Color):
		dirty = true

		var is_solid = Pixels.IS_STATE_SOLID(pixel_state)
		var any = Pixels.STATE_IS_MATERIAL(pixel_state, Pixels.EMPTY) == false

		solid_pixels.set_bitv(pos, is_solid)
		any_pixels.set_bitv(pos, any)

	func is_cell_occupied(pos : Vector2i):
		return any_pixels.get_bitv(pos) or physics_bodies.get_bitv(pos)

	func is_cell_solid(pos : Vector2i):
		return solid_pixels.get_bitv(pos) or physics_bodies.get_bitv(pos)

	func __add_collision_object_to_bitmap(obj : CollisionObject2D, b : BitMap, display_size : int) -> void:
		for shape in CollisionObjects.shapes_from_collision_object(obj):
			__add_collision_shape_to_bitmap(shape, b , obj, display_size)

	func __add_collision_shape_to_bitmap(shape : Shape2D, b : BitMap, collision_object : CollisionObject2D, display_size : int) -> void:
	
		var display_bounding_box = shape.get_rect()
		var local_pos = display_bounding_box.position as Vector2i
		var global_pos = collision_object.global_position as Vector2i

		var pos = global_pos + local_pos

		var display_box_size = display_bounding_box.size as Vector2i

		

		if shape is RectangleShape2D:
			#var matrix_bounding_box = display_bounding_box * Transform2D.scaled(display_size, display_size)

			var display_size_to_matrix_size = (1.0 / display_size)
			
			var new_pos = Vector2i(pos * display_size_to_matrix_size)
			var new_size = Vector2i(display_box_size * display_size_to_matrix_size)

			var matrix_bounding_box= Rect2i(new_pos, new_size)
			matrix_bounding_box = matrix_bounding_box.intersection(SandState.FULL_RECT)

			b.set_bit_rect(matrix_bounding_box, true)

		elif shape is CircleShape2D:
			pass


class SandState extends RefCounted:
	var owner : Node2D

	var size : Vector2i
	var display_size : int

	var pixel_rect : Rect2i
	
	const EMPTY_CELL: Color = Color8(0, 0, 0, 0)

	var pixel_manager = Pixels.new(self)
	
	var pixels_state : Image 
	var bitmap_data : BitmapData
	
	var dirty: bool = true

	static var FULL_RECT : Rect2i
	
	func _init(owner_ : Node2D, display_size_ : int = 2, size_ : Vector2i = Vector2i.ZERO) -> void:

		owner = owner_
		display_size = display_size_
		
		size = size_
		if size == Vector2i.ZERO:
			size = owner_.get_viewport_rect().size / display_size

		FULL_RECT = Rect2i(Vector2i.ZERO, size)
			
		pixels_state = Image.create(size.x, size.y, false, Image.FORMAT_RGBA8)
		bitmap_data = BitmapData.new(size)

		pixel_rect = Rect2()
		
		var ds: Vector2i = Vector2i(display_size, display_size)
		
		pixel_rect.size = ds
		owner.sprite.scale = ds
		
		var s : Sprite2D = owner.sprite
		s.position = (size * display_size * 0.5)

		pixel_manager.set_shader_colors(s)

	func draw_pixels():
	
		if dirty == true:
			var texture : ImageTexture = ImageTexture.create_from_image(pixels_state)
			owner.sprite.texture = texture
		
		dirty = false
		
	func spawn_pixel():

		var material = [Pixels.SAND, Pixels.WATER, Pixels.WATER, Pixels.WATER, Pixels.WATER]

		for x in range(-5, 6):
				
			material.shuffle()
			var pixel_material = material[0]

			var pos := Vector2i((size.x / 2) + (x * 5), 0)
		
			set_cell(pos, Pixels.STATE_FROM_MATERIAL(pixel_material))


	func falling_sand_step():

		for_each_pixel(process_pixel, true, true)


	func process_pixel(pos : Vector2i, pixel : Color):
		var instance = pixel_manager.material_instances[pixel.a8]	
	
		instance.process(pos, pixel)
	

	func for_each_cell(f : Callable, reverse_x : bool = false, reverse_y : bool = false):

		for x in FallingSandUtil.should_reverse_range(reverse_x, size.x):
			for y in FallingSandUtil.should_reverse_range(reverse_y, size.y):
				var pos := Vector2i(x, y)
				
				var cell : Color = get_cell(pos)
				
				f.call(pos, cell)

	func for_each_pixel(f : Callable, reverse_x : bool = false, reverse_y : bool = false):
	
		var per_cell : Callable = func(pos : Vector2i, cell : Color):
			if cell != EMPTY_CELL:
				f.call(pos, cell)
	
		for_each_cell(per_cell, reverse_x, reverse_y )
		
	## ERROR if out of bounds
	func get_cell(pos : Vector2i) -> Color:
		var c: Color = pixels_state.get_pixelv(pos)
		
		return c

	func set_cell(pos : Vector2i, value : Color):
		pixels_state.set_pixelv(pos, value)

		bitmap_data.pixel_written(pos, value)

		dirty = true

	static func real_pos_to_cell_pos(pos : Vector2) -> Vector2i:
		return floor(pos / DISPLAY_SIZE) as Vector2i
		

func _ready() -> void:
	#spawn_timer.timeout.connect(sand_state.spawn_pixel.bind())

	for x in range(2, sand_state.size.x - 2):
		for y in range(2, 5):
			sand_state.pixels_state.set_pixel(x, sand_state.size.y - y, Pixels.STATE_FROM_MATERIAL(Pixels.GROUND))

	for y in range(5, sand_state.size.y - 1):
		for x in [0, 1, sand_state.size.x -2, sand_state.size.x - 1]:
			sand_state.set_cell(Vector2i(x, y), Pixels.STATE_FROM_MATERIAL(Pixels.GROUND))


func _process(delta: float) -> void:
	draw_material()

	sand_state.bitmap_data.physics_bodies.set_bit_rect(SandState.FULL_RECT, false)

	for col in CollisionObjects.get_collision_objects(self):
		sand_state.bitmap_data.__add_collision_object_to_bitmap(col, sand_state.bitmap_data.physics_bodies, sand_state.display_size)

	sand_state.falling_sand_step()

	sand_state.draw_pixels()


var draw_index = 0
var last_mouse_cell : Vector2i = Vector2i.ZERO
func draw_material():
	const size = 1
	const materials = [Pixels.SAND, Pixels.WATER, Pixels.GROUND]

	var mouse_cell =  SandState.real_pos_to_cell_pos(get_global_mouse_position())
	## toggle
	if Input.is_action_just_pressed("right_click"):
		draw_index += 1
		if draw_index >= materials.size():
			draw_index = 0

	if Input.is_action_pressed("left_click"):

		var line = Geometry2D.bresenham_line(last_mouse_cell, mouse_cell)

		for pos in line:
			for x in range(-size, size + 1):
				for y in range(-size, size + 1):
					var new_pos = pos + Vector2i(x, y)
					if new_pos.x >= 0 and new_pos.x < sand_state.size.x and new_pos.y >= 0 and new_pos.y < sand_state.size.y:
						if sand_state.bitmap_data.is_cell_occupied(new_pos) == false:
							## set the material
							sand_state.set_cell(new_pos, Pixels.STATE_FROM_MATERIAL(materials[draw_index]))

	last_mouse_cell = mouse_cell

class CollisionObjects:

	enum CollisionCategories {STATIC, PHYSICS}

	static func get_collision_objects(node : Node) -> Array[CollisionObject2D]:
		var obj : Array[CollisionObject2D] = []

		for child in node.get_children():
			if child is CollisionObject2D:
				obj.append(child)

		return obj

	static func categorise_bodies(col : Array[CollisionObject2D]):

		var bodies : Dictionary[CollisionCategories, Array] = {
			CollisionCategories.STATIC: [],
			CollisionCategories.PHYSICS: []
		}

		for child in col:
			if child is StaticBody2D:
				bodies[CollisionCategories.STATIC].append(child)
			else:
				bodies[CollisionCategories.PHYSICS].append(child)

		return bodies

	static func shapes_from_collision_object(obj : CollisionObject2D) -> Array[Shape2D]:
		var shapes : Array[Shape2D] = []

		for owner_id in obj.get_shape_owners():
			for shape_id in range(obj.shape_owner_get_shape_count(owner_id)):
				var shape = obj.shape_owner_get_shape(owner_id, shape_id)
				shapes.append(shape)

		return shapes

	static func shapes_from_collision_objects(col : Array[CollisionObject2D]) -> Array[Shape2D]:
		var shapes : Array[Shape2D] = []

		for obj in col:
			shapes.append_array(shapes_from_collision_object(obj))

		return shapes
