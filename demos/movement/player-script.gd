extends CharacterBody2D
class_name PlayerScript

@export var speed: float = 2000.0
@export var jump_speed: float = 2000.0
@export var gravity: float = 100

func _ready():
	pass

var unapplied_velocity := Vector2.ZERO

func _physics_process(_delta: float) -> void:
	print(unapplied_velocity)

	var direction: Vector2 = Vector2.ZERO
	if Input.is_action_pressed("right"):
		direction.x += 1
	if Input.is_action_pressed("left"):
		direction.x -= 1
	if Input.is_action_pressed("down"):
		direction.y += 1
	if Input.is_action_pressed("up"):
		direction.y -= 1
		
	if direction.x != 0:
		if is_on_floor():
			unapplied_velocity.x = lerp(unapplied_velocity.x, direction.x * speed * _delta * 120, _delta * 30)
		else:
			unapplied_velocity.x = lerp(unapplied_velocity.x, direction.x * speed * _delta * 120, _delta * 2)

	else:
		if is_on_floor(): #incorrect
			unapplied_velocity.x = lerp(unapplied_velocity.x, 0.0, _delta * 45)
		else:
			unapplied_velocity.x = lerp(unapplied_velocity.x, 0.0, _delta * 6)
			
	if is_on_floor():
		unapplied_velocity.y = 0
	elif not(get_slide_collision_count() > 0):
		unapplied_velocity.y += gravity * _delta * 120
		
	if is_on_floor() and Input.is_action_just_pressed("jump"):
		unapplied_velocity.y = -jump_speed

	if is_on_wall():
		var climbable = false
		
		for i in range(get_slide_collision_count()):
			if get_slide_collision(i).get_collider() is ClimbableWall:
				climbable = true
				break
		if climbable:	
			unapplied_velocity.y = lerp(unapplied_velocity.y, direction.y * jump_speed * 0.2, _delta * 60)
		if not(climbable):
			unapplied_velocity.y = 100
		
	if is_on_wall() and Input.is_action_just_pressed("jump"):
		var new = ((get_wall_normal() + Vector2.UP)/ 2.0)
		
		unapplied_velocity.y = new.y * jump_speed
		unapplied_velocity.x = new.x * speed
		 
		print(unapplied_velocity)


	velocity = unapplied_velocity
	move_and_slide()
	
