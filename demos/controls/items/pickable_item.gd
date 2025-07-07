extends RigidBody2D
class_name PickupableItem

@export var inventory_item_scene : PackedScene
@onready var inventory_item = inventory_item_scene.instantiate()

func _physics_process(delta):
	Signals.interaction.emit(global_position, Player.HandleInteraction.pickup_item.bind(self))
	
func get_inventory_item():
	return inventory_item
