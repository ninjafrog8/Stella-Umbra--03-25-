extends Object
class_name ArrayUtil

static func get_siblings_of_multi(array : Array, target : Variant):
	var siblings = []
	for group in array:
		if target in group:
			for sibling in group:
				if sibling not in siblings and sibling != target:
					siblings.append(sibling)
		
	return siblings


static func create_grid(width : int, height : int, value : Variant) -> Array:
	var grid = []
	for y in range(height):
		var row = []
		for x in range(width):
			row.append(value)
		grid.append(row)
	return grid

static func create_square_grid(size : int, value : Variant) -> Array:
	return create_grid(size, size, value)

static func access_grid_at(grid : Array, pos : Vector2i, fail_value : Variant = null) -> Variant:
	var x = pos.x
	var y = pos.y
	
	if y < 0 or y >= grid.size():
		return fail_value
	if x < 0 or x >= grid[y].size():
		return fail_value
	return grid[y][x]

## Set the value of a grid at a given position, returns 1 if successful, 0 if not
static func set_grid_at(grid : Array, pos : Vector2i, value : Variant):
	var x = pos.x
	var y = pos.y
	
	if y < 0 or y >= grid.size():
		return 0
	if x < 0 or x >= grid[y].size():
		return 0
	grid[y][x] = value
	return 1


## Passes in the value and index as it iterates over the array
static func iterate(list, function : Callable):
	var output_list = []

	for i in range(list.size()):
		output_list.append(function.call(list[i], i))

	return output_list

static func iterate_extend(list : Array[Variant], function : Callable):
	var out = iterate(list, function)
	return multidimensial_to_linear(out)

static func iterate_until_true(list : Array[Variant], function : Callable) -> bool:
	var i = 0
	for item in list:
		if function.call(item, i):
			return true
		i += 1
	return false

static func multidimensial_to_linear(array : Array) -> Array:
	var linear = []
	for row in array:
		for item in row:
			linear.append(item)
	return linear

## Find the highest item in the list linearly, valued using the function if provided, (lowest if inverted)
static func find_most(array : Array[Variant], inverted : bool = false, function : Callable = func (a): return a) -> int:
	var most = null
	var most_item = null

	for item in array:
		var item_value = function.call(item)
		if most == null:
			most_item = item
			most = item_value

		else:
			if inverted:
				if item_value < most:
					most_item = item
					most = item_value
			else:
				if item_value > most:
					most = item_value
					most_item = item

	return most_item


static func sum(array : Array[Variant]):
	var s : Variant = 0 if array is Array[int] or array is Array[float] or array[0] is float or array[0] is int else ""
	for x in array:
		s += x

	return s

static func iterate_and_sum(array : Array[Variant], f : Callable):
	return sum(iterate(array, f))

static func zip(a: Array, b: Array) -> Array:
	var result := []
	var count : int = min(a.size(), b.size())
	for i in range(count):
		result.append([a[i], b[i]])
	return result
