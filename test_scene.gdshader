shader_type canvas_item;

uniform float IDK;

void vertex() {
	VERTEX += vec2(sin(TIME) * 20.0, cos(TIME) * 20.0);
}

void fragment() {
	if (COLOR.w > 0.1) {
		COLOR = vec4(UV.x, UV.y, 0.5, (sin(TIME * 4.0) + UV.x + UV.y) / 3.0);
	}
	else {
		COLOR = vec4(0.4, 0.6, 0.9, 0.2);
	}
}

//void light() {
//	// Called for every pixel for every light affecting the CanvasItem.
//	// Uncomment to replace the default light processing function with this one.
//}
