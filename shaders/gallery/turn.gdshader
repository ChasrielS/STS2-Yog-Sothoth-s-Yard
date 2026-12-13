shader_type canvas_item;
render_mode unshaded;
#include "res://shaders/gallery/turn.gdshaderinc"
void fragment() {
    COLOR = page_turn(COLOR, SCREEN_UV);
}
