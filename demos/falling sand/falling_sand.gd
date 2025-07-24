extends Node2D
class_name FallingSand

@onready var spawn_timer : Timer = $"Spawn"
@onready var sprite : Sprite2D = $"Sprite2D"
@onready var sand_state = SandState.new(self, 4)

class SandState extends RefCounted:
	var owner : Node2D

	var size : Vector2i
	var display_size : int

	var pixel_rect : Rect2i
	
	const EMPTY_CELL: Color = Color8(0, 0, 0, 0)
	const INVALID_CELL: Color = Color8(1, 0, 0, 0)

	var pixel_manager = Pixels.new(self)
	
	var pixel_data : Image 
	var collision_data : BitMap
	
	var dirty: bool = true
	
	func _init(owner_ : Node2D, display_size_ : int = 2, size_ : Vector2i = Vector2i.ZERO) -> void:
		owner = owner_
		display_size = display_size_
		
		size = size_
		if size == Vector2i.ZERO:
			size = owner_.get_viewport_rect().size / display_size
			
		pixel_data = Image.create(size.x, size.y, false, Image.FORMAT_RGBA8)

		pixel_rect = Rect2()
		
		var ds: Vector2i = Vector2i(display_size, display_size)
		
		pixel_rect.size = ds
		owner.sprite.scale = ds
		
		var s : Sprite2D = owner.sprite
		s.position = (size * display_size * 0.5)

		pixel_manager.set_shader_colors(s)


	func draw_pixels():
	
		if dirty == true:
			var texture : ImageTexture = ImageTexture.create_from_image(pixel_data)
			owner.sprite.texture = texture
		
		dirty = false
		
	func spawn_pixel(pixel_material : int):
		var pos := Vector2i(size.x / 2, size.y / 4)
	
		set_cell(pos, Color8(randf(), randf(), randf(), pixel_material))


	func falling_sand_step():
	
		for_each_pixel(process_pixel, false, true)


	func process_pixel(pos : Vector2i, pixel : Color):
		var instance = pixel_manager.material_instances[pixel.a8]	
	
		instance.load(pos, pixel)
	

	func for_each_cell(f : Callable, reverse_x : bool = false, reverse_y : bool = false):

		for x in FallingSandUtil.should_reverse_range(reverse_x, size.x):
			for y in FallingSandUtil.should_reverse_range(reverse_y, size.y):
				var pos := Vector2i(x, y)
				
				var cell : Color = get_cell(pos)
				
				f.call(pos, cell)

	func for_each_pixel(f : Callable, reverse_x : bool = false, reverse_y : bool = false):
	
		var per_cell : Callable = func(pos : Vector2i, cell : Color):
			if cell != EMPTY_CELL and cell != INVALID_CELL:
				
				f.call(pos, cell)
	
		for_each_cell(per_cell, reverse_x, reverse_y )
		
	## INVALID_CELL if out of bounds
	func get_cell(pos : Vector2i) -> Color:
		var c: Color = pixel_data.get_pixelv(pos)
		
		return c

	func set_cell(pos : Vector2i, value : Color):
		pixel_data.set_pixelv(pos, value)
		dirty = true

func _ready() -> void:
	
	spawn_timer.timeout.connect(sand_state.spawn_pixel.bind(Pixels.SAND))
	#step_timer.timeout.connect(sand_state.falling_sand_step)

func _process(delta: float) -> void:
	sand_state.falling_sand_step()

	sand_state.draw_pixels()
