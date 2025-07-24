extends Node2D
class_name FallingSand

@onready var spawn_timer : Timer = $"Spawn"
@onready var step_timer : Timer = $"Step"
@onready var pixel_state = PixelState.new(self, 4)

@export var bit_map : BitMap

class PixelState extends RefCounted:
	var owner : Node2D

	var size : Vector2i
	var display_size : int
	
	var grid : Array

	var pixel_rect : Rect2i
	
	const EMPTY_CELL: Vector3i = Vector3i.ZERO
	const INVALID_CELL: Vector3i = Vector3i(-1, -1, -1)
	
		
	func _init(owner_ : Node2D, display_size_ : int = 2, size_ : Vector2i = Vector2i.ZERO,   ) -> void:
		owner = owner_
		display_size = display_size_
		
		size = size_
		if size == Vector2i.ZERO:
			size = owner_.get_viewport_rect().size / display_size	
	
		grid = ArrayUtil.create_grid(size.x, size.y, EMPTY_CELL)

		pixel_rect = Rect2()
		pixel_rect.size = Vector2i(display_size, display_size)

	func draw_pixels():
		for_each_pixel(
		func(pos : Vector2i, p : Vector3i):
			pixel_rect.position = pos * display_size
			owner.draw_rect(pixel_rect, Color.RED)
		)
		
	func spawn_pixel():
		var pos := Vector2i(size.x / 2, size.y / 4)
	
		set_cell(pos, Vector3i(255, 255, 255))


	func falling_sand_step():
		
		var f : Callable = func(pos : Vector2i, pixel : Vector3i):
			set_cell(pos, EMPTY_CELL)
			set_cell(pos + Vector2i(0, 1), pixel)
	
		for_each_pixel(f, false, true)

	func for_each_cell(f : Callable, reverse_x : bool = false, reverse_y : bool = false):

		for x in FallingSandUtil.should_reverse_range(reverse_x, size.x):
			for y in FallingSandUtil.should_reverse_range(reverse_y, size.y):
				var pos := Vector2i(x, y)
				
				var cell : Vector3i = get_cell(pos)
				
				f.call(pos, cell)

	func for_each_pixel(f : Callable, reverse_x : bool = false, reverse_y : bool = false):
	
		var for_each_pixel : Callable = func(pos : Vector2i, cell : Vector3i):
			if cell != EMPTY_CELL and cell != INVALID_CELL:
				
				f.call(pos, cell)
	
		for_each_cell(for_each_pixel, reverse_x, reverse_y )
		
	## INVALID_CELL if out of bounds
	func get_cell(pos : Vector2i) -> Vector3i:
		var o = ArrayUtil.access_grid_at(grid, pos, INVALID_CELL)
		
		return o

	func set_cell(pos : Vector2i, value : Vector3i):
		ArrayUtil.set_grid_at(grid, pos, value)

func _ready() -> void:
	spawn_timer.timeout.connect(pixel_state.spawn_pixel)
	#step_timer.timeout.connect(pixel_state.falling_sand_step)


func _draw() -> void:
	pixel_state.draw_pixels()

func _process(delta: float) -> void:
	pixel_state.falling_sand_step()
	queue_redraw()
