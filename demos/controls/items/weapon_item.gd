extends Node2D #extend normal item?
class_name WeaponItem

var player : Player = null
var hand : Node2D = null

var attack_cycle : int = 0

var ATTACK_CYCLE_END: int = 1

func on_inventory_add(player_: Player, hand_: Node2D):
	player = player_
	hand = hand_

func attack(position: Vector2, direction: Vector2, enemies):
	do_attack_cycle(attack_cycle, position, direction, enemies)
	attack_cycle += 1
	if attack_cycle >= ATTACK_CYCLE_END:
		attack_cycle = 0

func do_attack_cycle(cycle: int, position: Vector2, direction: Vector2, enemies):
	pass

func defend(position: Vector2, direction: Vector2, enemies):
	pass

static func same_sign(a, b):
	return (a >= 0 and b >= 0) or (a <= 0 and b <= 0)

