extends ComplexEntity

@onready var brain : Brain = Brain.new(self)
@onready var senses : Senses = Senses.new(self)
@onready var state_manager : ManageState = ManageState.new(self)

func _ready() -> void:
	super()
	state_manager.transition_to(state_manager.StateTypes.IDLE)

## does not need to be called every frame
func _process(delta):
	super(delta)

	state_manager.process(delta)

class ManageState:
	enum StateTypes { 
		IDLE,
		WANDER,
		ATTACK,
		HUNT	
	}

	var states = {
		StateTypes.IDLE : State.Idle.new(self),
		StateTypes.WANDER : State.Wander.new(self),
		StateTypes.ATTACK : State.Attack.new(self),
		StateTypes.HUNT : State.Hunt.new(self)
	}

	var current_state : State = null

	var owner : ComplexEntity = null
	var timer : Timer = null

	func _init(e) -> void:
		owner = e

		timer = Timer.new()
		e.add_child(timer)
		timer.one_shot = true

		for s in states.values():
			s._ready()

	func process(delta):
		current_state.process()
		print(current_state.state_type)

	func transition_to(new_state : int):
		if current_state:
			current_state.exit()

		current_state = states[new_state]
		current_state.enter()

	func on_timeout(time : float, f : Callable):
		var t = timer

		t.start(time)

		t.timeout.connect(f, CONNECT_ONE_SHOT)

class State:
	var manager : ManageState
	var owner : ComplexEntity
	const StateTypes := ManageState.StateTypes 
	var state_type : StateTypes
	var brain : Brain
	var senses : Senses

	func _init(o : ManageState, state_type_ : StateTypes) -> void:
		manager = o
		state_type = state_type_

	func _ready():
		owner = manager.owner
		brain = owner.brain
		senses = owner.senses
		ready()

	func ready():
		pass


	func enter():
		pass

	func exit():
		pass

	func process():
		pass

	class Idle extends State:
		func _init(o : ManageState) -> void:
			super(o, StateTypes.IDLE)

		func enter():
			manager.on_timeout(
				randf_range(1.0, 5.0),
				func (): manager.transition_to(StateTypes.WANDER),
			)

	class Wander extends State:
		func _init(o : ManageState) -> void:
			super(o, StateTypes.WANDER)

		var dir : Vector2

		func process():
			owner.velocity = dir * 200
			owner.move_and_slide()

			if senses.is_player_detected():
				manager.transition_to(StateTypes.HUNT)


		func enter():
			dir = [Vector2.LEFT, Vector2.RIGHT][randi_range(0, 1)]

	class Hunt extends State:
		func _init(o : ManageState) -> void:
			super(o, StateTypes.HUNT)

		func process():
			var dir = owner.global_position.direction_to(brain.player_last_seen)

			owner.velocity = dir * Vector2(500, 0)
			owner.move_and_slide()

			senses.is_player_detected()

			for b in senses.bite_area.get_overlapping_bodies():
				if b is Player:
					manager.transition_to(StateTypes.ATTACK)
					break

		func enter():
			pass
	
	class Attack extends State:
		var finished : bool

		func _init(o : ManageState) -> void:
			super(o, StateTypes.ATTACK)

		func enter():
			finished = false

		func process():
			senses.is_player_detected()

			if finished == false:
				for b in senses.bite_area.get_overlapping_bodies():
					if b is Player:
						b.deal_damage(20)
						print("bit player")
						finished = true
						manager.on_timeout(
							0.5,
							func(): manager.transition_to(StateTypes.HUNT)
						)


		

class Brain:
	var owner : ComplexEntity

	var alertness : float

	var player_last_seen : Vector2

	func _init(e) -> void:
		owner = e


class Senses:
	var owner : ComplexEntity
	var sensing : SimpleSensing

	var bite_area : Area2D

	func _init(e) -> void:
		owner = e
		sensing = owner.get_node("SimpleSensing")
		bite_area = owner.get_node("Area2D")


	func has_detected_player():
		var p = owner.get_tree().get_nodes_in_group("player").front()
		return(sensing.detection_chance(p))
		

	func is_player_detected():
		var b = randf() <= has_detected_player()

		## inpure, refactor (object_detected_location is also inpure, see simple sensing)
		if b:
			owner.brain.player_last_seen = sensing.object_detected_location

		return b
