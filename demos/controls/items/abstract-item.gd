extends RigidBody2D
class_name AbstractItem

@export var inventory_item_path : NodePath

func _physics_process(delta):
	Signals.interaction.emit(global_position, Player.HandleInteraction.pickup_item.bind(self))
	
func get_inventory_item():
	return get_node(inventory_item_path)
