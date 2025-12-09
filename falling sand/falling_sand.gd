extends Node2D
class_name FallingSand

const DISPLAY_SIZE = 3

@onready var sprite : Sprite2D = $"Sprite2D"
@onready var sand_state = SandState.new(self, DISPLAY_SIZE)


@onready var ball : CharacterBody2D = $"Bouncy Ball"


class BitmapData extends RefCounted:
	var size : Vector2i
	
	var any_pixels : BitMap = BitMap.new()

	## could be done using bitmap from image alpha - however materials need to be listed by solidity
	var solid_pixels : BitMap = BitMap.new()

	var static_bodies : BitMap = BitMap.new()
	var dynamic_bodies : BitMap	= BitMap.new()
	var solid_cells : BitMap = BitMap.new()

	var bitmaps: Array[Variant] = [any_pixels, solid_pixels, static_bodies, dynamic_bodies, solid_cells]
	var dirty : bool = false

	func _init(size_ : Vector2i) -> void:

		size = size_

		for b in bitmaps:
			b.create(size)


	func ready_static_bodies(parent: Node2D):
		var bodies = CollisionObjects.get_bodies_of_category(parent, CollisionObjects.CollisionCategories.STATIC)
		__ready_static_bodies(bodies)

	func __ready_static_bodies(bodies : Array[CollisionObject2D] = []):
		## if static bodies are ever moved/dynamic constantly, this will be useless, and may as well use the other bitmap
		#static_bodies.set_bit_rect(SandState.FULL_RECT, false)

		for col in bodies:
			__add_collision_object_to_bitmap(col, static_bodies)
			

	func process_dynamic_bodies(parent : Node, sand_state : SandState):
		var bodies = CollisionObjects.get_bodies_of_category(parent, CollisionObjects.CollisionCategories.DYNAMIC)
		__process_dynamic_bodies(bodies, sand_state)

	func __process_dynamic_bodies(bodies : Array[CollisionObject2D], sand_state : SandState):
		var old : BitMap = dynamic_bodies.duplicate()
		dynamic_bodies.set_bit_rect(SandState.FULL_RECT, false)

		for col in bodies:
			__add_collision_object_to_bitmap(col, dynamic_bodies)

		FallingSandUtil.iterate_rect(
			func(pos : Vector2i, ):
				var newly_dynamic = dynamic_bodies.get_bitv(pos) == true
				var pixel_at_cell = any_pixels.get_bitv(pos) == true

				if pixel_at_cell and newly_dynamic:
					pass

					## prevents from going back out of the boundry


					## pixels can be converted to particles or smt

					for n in range(30):
						for d in [Vector2i.UP, Vector2i.DOWN, Vector2i.LEFT, Vector2i.RIGHT]:
							var new_pos = pos + (d * 10)
							if is_cell_occupied(new_pos) == false:
								sand_state.set_cell(new_pos, sand_state.get_cell(pos))
								sand_state.set_cell(pos, SandState.EMPTY_CELL)

								return, 

			SandState.FULL_RECT,
			SandState.reverse_x, 
			SandState.REVERSE_Y
		)	


	func pixel_written(pos : Vector2i, pixel_state : Color):
		dirty = true

		var is_solid = Pixels.IS_STATE_SOLID(pixel_state)
		var any = Pixels.STATE_IS_MATERIAL(pixel_state, Pixels.EMPTY) == false

		solid_pixels.set_bitv(pos, is_solid)
		any_pixels.set_bitv(pos, any)

	func is_cell_occupied(pos : Vector2i):
		if SandState.FULL_RECT.has_point(pos) == false:
			return true

		return any_pixels.get_bitv(pos) or static_bodies.get_bitv(pos) or dynamic_bodies.get_bitv(pos) 

	func is_cell_solid(pos : Vector2i):
		return solid_pixels.get_bitv(pos) or static_bodies.get_bitv(pos) or dynamic_bodies.get_bitv(pos) 

	func __add_collision_object_to_bitmap(obj : CollisionObject2D, b : BitMap) -> void:
		var body_rid = obj.get_rid()

		var shape_count = PhysicsServer2D.body_get_shape_count(body_rid)
		for i in shape_count:
			var shape_rid = PhysicsServer2D.body_get_shape(body_rid, i)

			var shape_type = PhysicsServer2D.shape_get_type(shape_rid)
			var shape_data = PhysicsServer2D.shape_get_data(shape_rid)
			var shape_transform = PhysicsServer2D.body_get_shape_transform(body_rid, i)

			__add_collision_shape_to_bitmap(shape_type, shape_data, shape_transform, b, obj)

	func __add_collision_shape_to_bitmap(shape_type : int, shape_data : Variant, shape_transform : Transform2D, bitmap : BitMap, collision_object : CollisionObject2D) -> void:
		

		if shape_type == PhysicsServer2D.SHAPE_RECTANGLE:
			var half_extents : Vector2 = shape_data as Vector2

			ShapeToBitmap.rectangle_to_bitmap(half_extents, shape_transform, collision_object, bitmap, )

		elif shape_type == PhysicsServer2D.SHAPE_CIRCLE:
			var radius : float = shape_data as float

			ShapeToBitmap.real_circle_to_bitmap(radius, shape_transform, collision_object, bitmap, )

		elif shape_type == PhysicsServer2D.SHAPE_CONVEX_POLYGON:
			var polygon : PackedVector2Array = shape_data as PackedVector2Array
			ShapeToBitmap.real_polygon_to_bitmap(polygon, shape_transform, collision_object, bitmap, )

		else:
			print("Unsupported shape type: " + str(shape_type))

	class ShapeToBitmap:
		static func rectangle_to_bitmap(half_extents : Vector2, local_transform : Transform2D, collision_object : CollisionObject2D, bitmap : BitMap, ):

			var corners = [
				Vector2(-half_extents.x, -half_extents.y),
				Vector2(half_extents.x, -half_extents.y),
				Vector2(half_extents.x, half_extents.y),
				Vector2(-half_extents.x, half_extents.y)
			]#.map(func(v : Vector2): return local_transform * v)

			#var polygon = PackedVector2Array(corners)


			#real_polygon_to_bitmap(polygon, Transform2D.IDENTITY, collision_object, bitmap, )
			real_polygon_to_bitmap(corners, local_transform, collision_object, bitmap, )

		static func real_circle_to_bitmap(radius : float, local_transform : Transform2D, collision_object : CollisionObject2D, bitmap : BitMap, ):
			var center = collision_object.global_transform * local_transform.origin 

			var cell_radius = SandState.real_to_cell_value(radius)
			var cell_center = SandState.real_pos_to_cell_pos(center)

			circle_to_bitmap(cell_radius, cell_center, bitmap, )
			
		static func circle_to_bitmap(radius : int, center: Vector2i, bitmap : BitMap, ):	

			## bounds should be capped by bitmap rect (SandState.FULL_RECT as of writing this)
			for y in range(center.y - radius, center.y + radius):
				for x in range(center.x - radius, center.x + radius):
					var p = Vector2(x, y)
					if Geometry2D.is_point_in_circle(p, center, radius):
						bitmap.set_bitv(p, true)

		static func real_polygon_to_bitmap(polygon : PackedVector2Array, local_transform : Transform2D, collision_object : CollisionObject2D, bitmap : BitMap, ):
			
			## avoid type casting
			var transformed_polygon = ArrayUtil.iterate(
				polygon, 
				func(v : Vector2, _i): 
					return SandState.real_pos_to_cell_pos(collision_object.global_transform * (local_transform * v))
			) as PackedVector2Array


			polygon_to_bitmap(transformed_polygon, bitmap)

		static func polygon_bounds(polygon: PackedVector2Array) -> Rect2:
			var x_min = INF
			var x_max = -INF

			var y_min = INF
			var y_max = -INF

			for point in polygon:
				x_min = min(x_min, point.x)
				x_max = max(x_max, point.x)
				y_min = min(y_min, point.y)
				y_max = max(y_max, point.y)
			
			return Rect2(Vector2(x_min, y_min), Vector2(x_max - x_min, y_max - y_min)).intersection(SandState.FULL_RECT)

		static func polygon_to_bitmap(polygon : PackedVector2Array, bitmap : BitMap):
			var bounds = ShapeToBitmap.polygon_bounds(polygon)

			for y in range(bounds.position.y, bounds.end.y):
				for x in range(bounds.position.x, bounds.end.x):
					var p = Vector2(x, y)
					if Geometry2D.is_point_in_polygon(p, polygon):
						bitmap.set_bit(x, y, true)

	class BitmapUtil:
		static func search_bitmap_at_point(bitmap : BitMap, pos : Vector2i, dirs : Array[Vector2i]) :
			pass

			

class SandState extends RefCounted:
	var owner : Node2D

	var size : Vector2i
	var display_size : int

	var pixel_rect : Rect2i
	
	const EMPTY_CELL: Color = Color8(0, 0, 0, 0)
	static var  reverse_x = true
	static var REVERSE_Y = true

	var pixel_manager = Pixels.new(self)
	
	var pixels_state : Image 
	var bitmap_data : BitmapData
	
	var dirty: bool = true

	static var FULL_RECT : Rect2i
	

	## bitmap for updated pixels, so can create dirty rects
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
		reverse_x = not(reverse_x)

		for_each_pixel(process_pixel, reverse_x, REVERSE_Y)


	func process_pixel(pos : Vector2i, pixel : Color):
		var instance = pixel_manager.material_instances[Pixels.STATE_TO_MATERIAL(pixel)]	
	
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

	## TO DEPRICATE
	## USE const TRANSFORM2D??
	static func real_pos_to_cell_pos(pos : Vector2) -> Vector2i:
		return real_to_cell_value(pos) as Vector2i

	static func real_to_cell_value(value : Variant) -> Variant:
		return floor(value / DISPLAY_SIZE)
		

func _ready() -> void:
	#spawn_timer.timeout.connect(sand_state.spawn_pixel.bind())

	for x in range(2, sand_state.size.x - 2):
		for y in range(2, 5):
			sand_state.pixels_state.set_pixel(x, sand_state.size.y - y, Pixels.STATE_FROM_MATERIAL(Pixels.GROUND))

	for y in range(5, sand_state.size.y - 1):
		for x in [0, 1, sand_state.size.x -2, sand_state.size.x - 1]:
			sand_state.set_cell(Vector2i(x, y), Pixels.STATE_FROM_MATERIAL(Pixels.GROUND))

	sand_state.bitmap_data.ready_static_bodies.call_deferred(self)


func _process(delta: float) -> void:
	draw_material()

	sand_state.bitmap_data.process_dynamic_bodies(self, sand_state)

	sand_state.falling_sand_step()

	sand_state.draw_pixels()


var draw_index = 0
var last_mouse_cell : Vector2i = Vector2i.ZERO
func draw_material():
	const size = 1
	var materials = [Pixels.SAND, Pixels.WATER, Pixels.GROUND, Pixels.SALT, Pixels.ABSORBENT]

	var real_mouse_pos = get_global_mouse_position()
	var mouse_cell =  SandState.real_pos_to_cell_pos(real_mouse_pos)
	## toggle
	if Input.is_action_just_pressed("right_click"):
		draw_index += 1
		if draw_index >= materials.size():
			draw_index = 0

	if Input.is_action_just_pressed("jump"):
			var new = ball.duplicate()
			new.global_position = real_mouse_pos
			add_child(new)
			return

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

	enum CollisionCategories {STATIC, DYNAMIC}

	static func get_collision_objects(node : Node2D) -> Array[CollisionObject2D]:
		var obj : Array[CollisionObject2D] = []

		for child in node.get_children():
			if child is CollisionObject2D:
				obj.append(child)

		return obj as Array[CollisionObject2D]

	static func categorise_bodies(col : Array[CollisionObject2D]):

		var bodies : Dictionary[int, Array] = {
			CollisionCategories.STATIC: [] as Array[CollisionObject2D],
			CollisionCategories.DYNAMIC: [] as Array[CollisionObject2D]
		}

		for child in col:
			if child is StaticBody2D:
				bodies[CollisionCategories.STATIC].append(child)
			else:
				bodies[CollisionCategories.DYNAMIC].append(child)

		return bodies

	static func get_bodies_of_category(node : Node2D, category : CollisionCategories) -> Array[CollisionObject2D]:
		var bodies = categorise_bodies(get_collision_objects(node))
		var categorised : Array[CollisionObject2D] = bodies[category]
		return categorised 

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
