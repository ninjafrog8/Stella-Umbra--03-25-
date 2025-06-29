extends CharacterBody2D
class_name PlayerScript 

@export var speed: float = 200.0
@export var jump_speed: float = 400.0

func _ready():
    pass


func _physics_process(_delta: float) -> void:

    var direction: Vector2 = Vector2.ZERO
    if Input.is_action_pressed("ui_right"):
        direction.x += 1
    if Input.is_action_pressed("ui_left"):
        direction.x -= 1
    if Input.is_action_pressed("ui_down"):
        direction.y += 1
    if Input.is_action_pressed("ui_up"):
        direction.y -= 1


    if direction != Vector2.ZERO:
        direction = direction.normalized()

        velocity.x = direction.x * speed


    
    if Input.is_action_just_pressed("jump") and is_on_floor():
        velocity.y = -jump_speed

    move_and_slide()
    