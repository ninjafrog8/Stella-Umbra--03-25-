extends Resource
class_name LineOfSightResource

## eg 20 degrees
@export var raycast_spread_range_degrees : float = 45

## how many degrees until a raycast
@export var degrees_per_raycast : float = 1

## vision falloff (center to end)
@export var detection_falloff : Curve
