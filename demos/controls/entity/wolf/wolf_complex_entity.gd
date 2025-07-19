extends ComplexEntity

@onready var brain : Brain = Brain.new(self)
@onready var vision : Vision = Vision.new(self)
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
		TARGET	
	}

	var states = {
		StateTypes.IDLE : State.Idle.new(self),
		StateTypes.WANDER : State.Wander.new(self),
		StateTypes.ATTACK : State.Attack.new(self),
		StateTypes.TARGET : State.Target.new(self)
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
			s._on_manager_init()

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
	var vision : Vision

	func _init(o : ManageState, state_type_ : StateTypes) -> void:
		manager = o
		state_type = state_type_

	func _on_manager_init():
		owner = manager.owner
		brain = owner.brain
		vision = owner.vision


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

			if vision.is_player_detected():
				manager.transition_to(StateTypes.TARGET)


		func enter():
			dir = [Vector2.LEFT, Vector2.RIGHT][randi_range(0, 1)]

	class Target extends State:
		func _init(o : ManageState) -> void:
			super(o, StateTypes.TARGET)

		func process():
			var dir = owner.global_position.direction_to(brain.player_last_seen)

			owner.velocity = dir * Vector2(500, 0)
			owner.move_and_slide()

			vision.is_player_detected()

		func enter():
			pass
	
	class Attack extends State:
		func _init(o : ManageState) -> void:
			super(o, StateTypes.ATTACK)

class Brain:
	var owner : ComplexEntity

	var alertness : float

	var player_last_seen : Vector2

	func _init(e) -> void:
		owner = e


class Vision:
	var owner : ComplexEntity
	var sensing : SimpleSensing

	func _init(e) -> void:
		owner = e
		sensing = owner.get_node("SimpleSensing")


	func has_detected_player():
		var p = owner.get_tree().get_nodes_in_group("player").front()
		return(sensing.detection_chance(p))
		

	func is_player_detected():
		var b = randf() <= has_detected_player()

		## inpure, refactor (object_detected_location is also inpure, see simple sensing)
		if b:
			owner.brain.player_last_seen = sensing.object_detected_location

		return b
