extends ComplexEntity

@onready var state_manager = ManageState.new(self)
@onready var brain = Brain.new(self)
@onready var vision = Vision.new(self)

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
		TARGET, 
		ATTACK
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

	func process(delta):
		current_state.process()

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
	var state_type : int
	var manager : ManageState
	const StateTypes := ManageState.StateTypes 	

	func _init(o : ManageState, state_type_ : int) -> void:
		manager = o
		state_type = state_type_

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
			manager.owner.velocity = dir * 200
			manager.owner.move_and_slide()

		func enter():
			dir = [Vector2.LEFT, Vector2.RIGHT][randi_range(0, 1)]

	class Target extends State:
		func _init(o : ManageState) -> void:
			super(o, StateTypes.ATTACK)

		func enter():
			pass
	
	class Attack extends State:
		func _init(o : ManageState) -> void:
			super(o, StateTypes.ATTACK)

class Brain:
	var owner : ComplexEntity

	var alertness : float

	func _init(e) -> void:
		owner = e


class Vision:
	var owner : ComplexEntity
	var sensing : SimpleSensing

	func _init(e) -> void:
		owner = e
		sensing = owner.get_node("SimpleSensing")

	
