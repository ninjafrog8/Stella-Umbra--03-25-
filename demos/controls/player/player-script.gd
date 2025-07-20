extends Entity
class_name Player

@onready var handle_movement = HandleMovement.new(self)
@onready var ledge_vault = LedgeVault.new(self)
@onready var record_acceleration = RecordAcceleration.new(self)
@onready var handle_interaction = HandleInteraction.new(self)
@onready var inventory = Inventory.new(self)
@onready var entity_handler = HandleEntities.new()

func _ready():
	self.add_to_group("player")

func _process(_delta: float) -> void:
	## some are only processed for the player, does not need to check often, move more in??
	inventory.process()

func _physics_process(_delta: float) -> void:
	
	handle_movement.process(_delta)
	ledge_vault.process()
	PushRigidbody.process(self)
	handle_interaction.process(self)


class HandleMovement:
	
	@export var speed: float = 2000.0
	@export var jump_speed: float = 1500.0
	@export var gravity: float = 50

	var player : Player
	
	var jump_buffer : TimeoutProperty = null
	var coyote_time : TimeoutProperty.CoyoteTimeTimeout = null

	var dash : TimeoutProperty = null
	var dash_cooldown : TimeoutProperty = null
	@export var dash_speed : float = 1000#100
	class DashTimeoutData:
		var dir : Vector2
		var last_velocity : Vector2
		func _init(d, v) -> void:
			dir = d
			last_velocity = v
	
	var calculated_velocity := Vector2.ZERO
	
	func apply_gravity(delta):
		calculated_velocity.y += gravity * delta * 120
	
	func _init(parent_):
		player = parent_
		
		jump_buffer = TimeoutProperty.new(0.07, player)
		coyote_time = TimeoutProperty.CoyoteTimeTimeout.new(0.1, player)

		dash = TimeoutProperty.new(0.05, player) #0.1, player)
		dash_cooldown = TimeoutProperty.new(0.5, player) 
	
	func process(_delta : float) -> void:
		input_and_movement(_delta)

	func process_dash(_delta : float, dir : Vector2):
		if dash.is_active:
			calculated_velocity = dash.data.dir * dash_speed

			return ## dash is active, no need to process anything else

		var on_cooldown_end: Callable = func ():
			#calculated_velocity = dash.data.last_velocity
			dash_cooldown.activate()

		if Input.is_action_just_pressed("dodge") and dash_cooldown.is_active == false:
			var data = DashTimeoutData.new(dir, calculated_velocity)
			dash.activate(data, on_cooldown_end)
			#calculated_velocity = Vector2.ZERO
		
		
	func input_and_movement(_delta: float) -> void:
		var direction = PlayerState.process_input_direction()
		var p = player
		
		## TIMEOUT PROPERTIES
		process_dash(_delta, direction)

		if Input.is_action_just_pressed("jump"):
			jump_buffer.activate()

		if p.is_on_floor():
			coyote_time.activate(coyote_time.Surface.FLOOR)
		elif p.is_on_wall():
			coyote_time.activate(coyote_time.Surface.WALL)
			
			
		## x input
		if direction.x != 0:
			var friction = 1.0 if (p.is_on_floor() or p.is_on_wall()) else 0.7
			var multiplicand := 1.0
			var weight := 0.7
			
			if Input.is_action_pressed("crouch") == true:
				multiplicand = 0.3
				weight = 0.75
			
			var target = direction.x * speed * multiplicand * 0.7
			calculated_velocity.x = RandomUtil.smooth_lerp_by_duration(calculated_velocity.x, target, 1.0 / (weight * friction), _delta)	
			#calculated_velocity.x = RandomUtil.smooth_lerp(calculated_velocity.x, direction.x * speed * max, weight, _delta)
		
		else: ## no x input
			if p.is_on_floor(): #incorrect
				calculated_velocity.x = lerp(calculated_velocity.x, 0.0, _delta * 45)
			else:
				calculated_velocity.x = lerp(calculated_velocity.x, 0.0, _delta * 6)
				
		if p.is_on_floor():
			calculated_velocity.y = 0
		elif not(p.get_slide_collision_count() > 0):
			apply_gravity(_delta)
			
		if coyote_time.was_floor() and jump_buffer.is_active:
			calculated_velocity.y = -jump_speed
			jump_buffer.deactivate()
			coyote_time.deactivate()
			
		if Input.is_action_just_released("jump"):
			if calculated_velocity.y < 0:
				calculated_velocity.y *= 0.3

		if p.is_on_wall():
			var climbable = false
			
			for i in range(p.get_slide_collision_count()):
				if p.get_slide_collision(i).get_collider() is ClimbableWall:
					climbable = true
					break
				
			if climbable:	
				calculated_velocity.y = lerp(calculated_velocity.y, direction.y * jump_speed * 0.2, _delta * 60)
			if not(climbable):
				apply_gravity(_delta)
				calculated_velocity.y = min(calculated_velocity.y * 0.7, 100)
			
		if coyote_time.was_wall() and jump_buffer.is_active:
			var new = ((p.get_wall_normal() + Vector2.UP)/ 2.0)
			jump_buffer.deactivate()
			coyote_time.deactivate()
			
			calculated_velocity.y = new.y * jump_speed
			calculated_velocity.x = new.x * speed * 1.2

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
			Signals.interaction.emit(g, func (_x): animate(go_point()))
		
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

	static func _push_rigidbody(collision : KinematicCollision2D, _player : Player):
		var body = collision.get_collider()
		if body is RigidBody2D:
			body.apply_central_force(collision.get_normal() * -500)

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
	
	func setup(_player_: Player):
		Signals.interaction.connect(on_interactable)
	
	func process(player_: Player):
		var out = RandomUtil.find_closest(player_.global_position, interactables, func(x, _i): return x[0])
		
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
			
	static func pickup_item(player_, item):
		player_.inventory.add_pickupable_item(item)

class Inventory:
	var item_array : Array[Node2D] = []
	var player : Player
	var hand : Node2D

	var held_item : WeaponItem = null
	
	func _init(player_):
		player = player_
		hand = player.get_node("Node/Hand")
	
	func add_pickupable_item(item : PickupableItem):
		var new = item.get_inventory_item()
		item_array.append(new)
		item.queue_free()
		
		hand.add_child(new)

		held_item = new
		held_item.on_inventory_add(player, hand)

	func process():
		if held_item != null:
			process_item()

	func process_item():
		var mouse_pos = player.get_global_mouse_position()
		var direction = (mouse_pos - hand.global_position).normalized()
		var enemies = player.entity_handler.entities_found

		if Input.is_action_just_pressed("left_click"):
			held_item.attack(mouse_pos, direction, enemies)

		if Input.is_action_pressed("right_click"):
			
			held_item.defend(mouse_pos, direction, enemies)


class HandleEntities:
	var entities_found := []

	func ready():
		Signals.entity_location.connect(on_entity_location)

	func process(_delta):
		entities_found = []

	func on_entity_location(position: Vector2, entity: Entity):
		entities_found.append([position, entity])


static func get_player_from_node(any_node : Node):
	return any_node.get_tree().get_nodes_in_group("Player").front()