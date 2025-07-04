extends CharacterBody2D
class_name Player

@onready var handle_movement = HandleMovement.new(self)
@onready var ledge_vault = LedgeVault.new(self)
@onready var record_acceleration = RecordAcceleration.new(self)
@onready var handle_interaction = HandleInteraction.new(self)
@onready var inventory = Inventory.new()

func _ready():
	pass


func _physics_process(_delta: float) -> void:
	
	handle_movement.process(_delta)
	ledge_vault.process()
	PushRigidbody.process(self)
	handle_interaction.process(self)

class HandleMovement:
	
	@export var speed: float = 2000.0
	@export var jump_speed: float = 2000.0
	@export var gravity: float = 100
	var player : Player
	
	var calculated_velocity := Vector2.ZERO
	
	func _init(parent_):
		player = parent_
	
	func process(_delta : float) -> void:
		input_and_movement(_delta)

	func input_and_movement(_delta: float) -> void:
		var direction = PlayerState.process_input_direction()
		var p = player
			
		if direction.x != 0:
			if p.is_on_floor():
				calculated_velocity.x = lerp(calculated_velocity.x, direction.x * speed * _delta * 120, _delta * 30)
			else:
				calculated_velocity.x = lerp(calculated_velocity.x, direction.x * speed * _delta * 120, _delta * 2)

		else:
			if p.is_on_floor(): #incorrect
				calculated_velocity.x = lerp(calculated_velocity.x, 0.0, _delta * 45)
			else:
				calculated_velocity.x = lerp(calculated_velocity.x, 0.0, _delta * 6)
				
		if p.is_on_floor():
			calculated_velocity.y = 0
		elif not(p.get_slide_collision_count() > 0):
			calculated_velocity.y += gravity * _delta * 120
			
		if p.is_on_floor() and Input.is_action_just_pressed("jump"):
			calculated_velocity.y = -jump_speed
			
		if Input.is_action_just_released("jump"):
			calculated_velocity.y *= 0.7

		if p.is_on_wall():
			var climbable = false
			
			for i in range(p.get_slide_collision_count()):
				if p.get_slide_collision(i).get_collider() is ClimbableWall:
					climbable = true
					break
			if climbable:	
				calculated_velocity.y = lerp(calculated_velocity.y, direction.y * jump_speed * 0.2, _delta * 60)
			if not(climbable):
				calculated_velocity.y = 100
			
		if p.is_on_wall() and Input.is_action_just_pressed("jump"):
			var new = ((p.get_wall_normal() + Vector2.UP)/ 2.0)
			
			calculated_velocity.y = new.y * jump_speed
			calculated_velocity.x = new.x * speed
			 
		p.velocity = calculated_velocity
		p.move_and_slide()
	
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
			var g = go_point()
			Signals.interaction.emit(g, func (x): animate(go_point()))
		
		ray_group.scale.x = PlayerState.input_direction.x if PlayerState.input_direction.x != 0 else ray_group.scale.x
		
	func go_point():
		return (ray_in.target_point() + ray_out.target_point()) / 2.0
		
	func is_available():
		## use distance above ground as well?? (prevent climbing over small rocks/items)
		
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
	var sprite : Sprite2D 
	const INTERACT_CUTOFF = 100
	
	func on_interactable(position, interactable):
		interactables.append([position, interactable])
		
	func _init(player_parent):
		player = player_parent
		sprite = player.get_node("InteractIcon")
		setup(player)
	
	func setup(player: Player):
		Signals.interaction.connect(on_interactable)
	
	func process(player: Player):
		var out = RandomUtil.find_closest(player.global_position, interactables, func(x, _i): return x[0])
		
		var closest_data = out[0] if out[0] == null else out[0][1]
		var closest_pos = out[1]
		var closest_distance = out[2]
		
		
		if closest_distance < INTERACT_CUTOFF:
			process_sprite(true, closest_pos)
			if Input.is_action_just_pressed("interact"):
				interact(closest_data)
			
		else:
			process_sprite(false, null)
		
		interactables = []
		
	func process_sprite(display : bool, pos = null):
		sprite.visible = display
		if display:
			sprite.global_position = pos
			
	func interact(data):
		data.call(player)
			
	static func pickup_item(player, item):
		player.inventory.add_collectable_item(item)

class Inventory:
	var item_array : Array[Node2D] = []
	
	func add_collectable_item(item : AbstractItem):
		var new = item.get_inventory_item()
		item_array.append(new)
		item.queue_free()
