extends RayCast2D
class_name LedgeRaycast

## difference between vertical position of self and target, returns -1 if no collision
func vault_distance():
	if is_colliding():
		return abs(global_position.y - get_collision_point().y)
	return -1.0
	
func valid_distance(player_height : float):
	var d = vault_distance()
	return d > player_height * 0.1 and d < player_height * 2

func target_point():
	return get_collision_point()
