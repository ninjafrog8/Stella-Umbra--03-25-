extends Node

signal physics_object_process
signal physics_constraint_process
signal enforce_constraint_process

func _physics_process(delta: float) -> void:
    
    for i in range(10):
        physics_constraint_process.emit(delta)
        enforce_constraint_process.emit(delta)
    physics_object_process.emit(delta)