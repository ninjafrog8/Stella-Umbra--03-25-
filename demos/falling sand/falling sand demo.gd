extends Node2D

const TIME_STEP_INTERVAL := (1.0 / 120.0)
var time_passed : float = 0.0
var steps : int = 0

var pixels : Array[Pixel] = []

const GRAVITY := 9.8

var shape : Shape2D = RectangleShape2D.new()


class Pixel:
	var pos : Vector2
	var velocity : Vector2
	var color : Color
	var size : Vector2
	
	func update():
		pos += velocity
		
		velocity.y += GRAVITY * TIME_STEP_INTERVAL
		
	func _init(pos_ : Vector2, color_ : Color, size_ : Vector2):
		pos = pos_
		color = color_
		size = size_
		velocity = Vector2.ZERO
		
	static func random_pixel():
		return Pixel.new(Vector2(0, -10), Color.hex(randi_range(0, pow(256, 3))), Vector2(5, 5))
		

func _draw():
	for pixel in pixels:
		draw_rect(Rect2(pixel.pos, pixel.size), pixel.color)
	
func _ready():
	pass
	
func _process(delta):
	time_passed += delta
	
	var old_steps = steps
	
	while time_passed >= TIME_STEP_INTERVAL:
		time_passed -= TIME_STEP_INTERVAL
		steps += 1
		step()
	
		if steps % 10 == 0:
			pixels.append(Pixel.random_pixel())
		
	if old_steps != steps:
		queue_redraw()
		

	
func step():
	for pixel in pixels:
		pixel.update()
