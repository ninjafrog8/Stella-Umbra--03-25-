extends Node2D

@onready var spawn_timer : Timer = $"Spawn"
@onready var step_timer : Timer = $"Step"
@onready var pixel_grid = PixelGrid.new(self)

@export var bit_map : BitMap 

class Pixel extends Object:
	pass

class PixelGrid extends RefCounted:
	var owner : Node2D

	var size : Vector2i
	var grid : Array

	var pixel_rect : Rect2i


	func _init(owner_ : Node2D) -> void:
		owner = owner_
		size = owner.get_viewport_rect().size
		grid = ArrayUtil.create_grid(size.x, size.y, Vector3i.ZERO)

		pixel_rect = Rect2()
		pixel_rect.size = Vector2i(5,5)

	func draw_pixels():
		for x in range(size.x):
			for y in range(size.y):

				var pos = Vector2i(x, y)
				var p : Vector3i = ArrayUtil.access_grid_at(grid, pos)


				if p != Vector3i.ZERO:
					print(pos)

					pixel_rect.position = pos

					owner.draw_rect(pixel_rect, Color.RED)


	func spawn_pixel():
		var pos = Vector2i(size.x / 2, 100)
		
		ArrayUtil.set_grid_at(grid, pos, Vector3i(255, 255, 255))

		print("pixel created")

	func falling_sand_step():
		
		for x in range(size.x):
			for y in range(size.y, -1, -1):
				var pos = Vector2i(x, y)
				var p : Vector3i = ArrayUtil.access_grid_at(grid, pos, Vector3i.ZERO)

				if p != Vector3i.ZERO:
					ArrayUtil.set_grid_at(grid, pos + Vector2i(0, 1), p)
					ArrayUtil.set_grid_at(grid, pos, Vector3i.ZERO)


func _ready() -> void:
	spawn_timer.timeout.connect(pixel_grid.spawn_pixel)
	#step_timer.timeout.connect(pixel_grid.falling_sand_step)


func _draw() -> void:
	pixel_grid.draw_pixels()

func _process(delta: float) -> void:
	pixel_grid.falling_sand_step()
	queue_redraw()
