extends CharacterBody2D
class_name Player

@export var speed: float = 2000.0
@export var jump_speed: float = 2000.0
@export var gravity: float = 100

@onready var ledge_vault = LedgeVault.new(self)
@onready var record_acceleration = RecordAcceleration.new(self)
@onready var handle_interaction = HandleInteraction.new(self)

func _ready():
	pass

var unapplied_velocity := Vector2.ZERO

func _physics_process(_delta: float) -> void:
	
	input_and_movement(_delta)
	ledge_vault.process()
	PushRigidbody.process(self)
	handle_interaction.process(self)
	
func input_and_movement(_delta: float) -> void:
	var direction = PlayerState.process_input_direction()
		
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
		 
	velocity = unapplied_velocity
	move_and_slide()
	
class LedgeVault:
	var ray_in : LedgeRaycast
	var ray_out : LedgeRaycast
	var ray_group : Node2D
	
	var player_height := 120.0
	var player_width := 60.0
	
	var player : Player
	
	func _init(parent : Player):
		player = parent
		ray_in = parent.get_node("Node/ledge-in")
		ray_out = parent.get_node("Node/ledge-out")
		ray_group = parent.get_node("Node")
	
	func process():
		if is_available():
			if PlayerState.input_direction == Vector2.UP:
				animate(go_point())
		
		ray_group.scale.x = PlayerState.input_direction.x if PlayerState.input_direction.x != 0 else ray_group.scale.x
		
	func go_point():
		return (ray_in.target_point() + ray_out.target_point()) / 2.0
		
	func is_available():
		return ray_in.valid_distance(player_height) and ray_out.valid_distance(player_height)
		
	func animate(target : Vector2):
		await vertical_anim(target.y)
		await horizontal_anim(target.x)
		
	func vertical_anim(target_y : float):
		var elapsed := 0.0
		var from_y = player.global_position.y
		var duration := 0.1
		while elapsed < duration:
			var t := elapsed / duration
			player.global_position.y = lerp(from_y, target_y, t)
			elapsed += player.get_process_delta_time()
			await player.get_tree().process_frame
		player.global_position.y = target_y
		
	func horizontal_anim(target_x : float):
		var elapsed := 0.0
		var from_x = player.global_position.x
		var duration := 0.1
		while elapsed < duration:
			var t := elapsed / duration
			player.global_position.x = lerp(from_x, target_x, t)
			elapsed += player.get_process_delta_time()
			await player.get_tree().process_frame
		player.global_position.x = target_x
		
class PushRigidbody:
	static func process(player: Player):
		for i in range(player.get_slide_collision_count()):
			var collision = player.get_slide_collision(i)
			_push_rigidbody(collision, player)

	static func _push_rigidbody(collision : KinematicCollision2D, player):
		var body = collision.get_collider()
		if body is RigidBody2D:
			body.apply_central_force(collision.get_normal() * -200)

class RecordAcceleration:
	var last_velocity := Vector2.ZERO
	var acceleration := Vector2.ZERO
	var body : PhysicsBody2D

	func _init(body_owner):
		body = body_owner
		
	func process(delta):
		acceleration = (body.linear_velocity - last_velocity) / delta
		last_velocity = body.linear_velocity

class HandleInteraction:
	var player : Player
	var interactables = []
	
	func on_interactable(position, interactable):
		interactables.append([position, interactable])
		
	func _init(player_parent):
		player = player_parent
		setup(player)
	
	func setup(player: Player):
		Signals.interaction.connect(on_interactable)
	
	func process(player: Player):
		var out = RandomUtil.find_closest(player.get_global_mouse_position(), interactables, func(x, _i): return x[0])
		
		var closest = out[0]
		var closest_distance = out[1]
		
		if closest_distance < 50:
			closest[1].modulate = Color.RED
		
		interactables = []
		
