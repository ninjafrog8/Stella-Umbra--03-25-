extends Node

signal physics_object_process
signal physics_constraint_process

func _physics_process(delta: float) -> void:
    
    physics_constraint_process.emit(delta)
    physics_object_process.emit(delta)