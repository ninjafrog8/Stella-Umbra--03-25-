extends PhysicsBody2D

@onready var COLLISION_NODE = get_children()[0]

func _ready():
	pass

func _process(_delta):
	Signals.collision_body.emit(COLLISION_NODE.shape, COLLISION_NODE.global_transform.translated(global_transform.get_origin()))
