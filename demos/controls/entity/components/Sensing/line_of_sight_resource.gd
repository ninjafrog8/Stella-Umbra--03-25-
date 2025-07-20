extends Resource
class_name LineOfSightResource

## eg 20 degrees
@export var raycast_spread_range_degrees : float = 45

## how many degrees until a raycast
@export var degrees_per_raycast : float = 1


## vision falloff (center to end)
@export var ray_detection_falloff : Curve

# make based on size?? (so number of rays detected + distance to solve for angle size of object)
## proportional, start to end of ray
@export var distance_detection_falloff : Curve

## objective, units/s
@export var veolocity_detection : Curve 
