extends Object
class_name RandomUtil


static func make_rectangle_shape(size : Vector2) -> RectangleShape2D:
    var r := RectangleShape2D.new()

    r.size = size
    return r


static func random_color() -> Color:
    # Generate random values for red, green, and blue (0-255 range)
    var red = randi_range(0, 255)
    var green = randi_range(0, 255)
    var blue = randi_range(0, 255)
    
    # Combine the RGB components into a single integer
    var hex_color = int(red) << 16 | int(green) << 8 | int(blue)
    return Color.hex(hex_color)