extends RigidBody2D
class_name AbstractItem

@export var inventory_item_path : NodePath

func _physics_process(delta):
	Signals.interaction.emit(global_position, self)
	
