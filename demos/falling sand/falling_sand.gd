extends Node2D
class_name FallingSand

@onready var spawn_timer : Timer = $"Spawn"
@onready var sprite : Sprite2D = $"Sprite2D"
@onready var sand_state = SandState.new(self, 2)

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
		return any_pixels.get_bitv(pos)

	func is_cell_solid(pos : Vector2i):
		return solid_pixels.get_bitv(pos)
		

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
	
	func _init(owner_ : Node2D, display_size_ : int = 2, size_ : Vector2i = Vector2i.ZERO) -> void:
		owner = owner_
		display_size = display_size_
		
		size = size_
		if size == Vector2i.ZERO:
			size = owner_.get_viewport_rect().size / display_size
			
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

	sand_state.falling_sand_step()

	sand_state.draw_pixels()


var draw_index = 0
func draw_material():
	const size = 1
	const materials = [Pixels.SAND, Pixels.WATER, Pixels.GROUND]

	## toggle
	if Input.is_action_just_pressed("right_click"):
		draw_index += 1
		if draw_index >= materials.size():
			draw_index = 0

	if Input.is_action_pressed("left_click"):
		var pos = Vector2i(floor(get_global_mouse_position().x / sand_state.display_size), floor(get_global_mouse_position().y / sand_state.display_size))
		

		for x in range(-size, size + 1):
			for y in range(-size, size + 1):
				var new_pos = pos + Vector2i(x, y)
				if new_pos.x >= 0 and new_pos.x < sand_state.size.x and new_pos.y >= 0 and new_pos.y < sand_state.size.y:
					if sand_state.get_cell(new_pos) == FallingSand.SandState.EMPTY_CELL:
						## set the material
						sand_state.set_cell(new_pos, Pixels.STATE_FROM_MATERIAL(materials[draw_index]))

		
