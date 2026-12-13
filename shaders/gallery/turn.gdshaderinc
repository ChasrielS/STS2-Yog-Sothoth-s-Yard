uniform vec2 page = vec2(1.,1.);

// A soft, slightly curved edge of sunlight crosses the painting in the
// direction of the arrow. Only this narrow strip overlaps the outgoing image.
vec4 page_turn(vec4 color, vec2 p) {
    if (page.x >= 1.) return color;
    float x = page.y > 0. ? 1. - p.x : p.x;
    float d = x - page.x * 1.33 + .18 + .077*(p.y-.5)
        + .018*sin(5.9*p.y+page.x*3.2) + .008*sin(p.y*14.0+page.x*9.);
    float edge = 1.-smoothstep(.0,.079,abs(d+.021));
    color.rgb = mix(color.rgb, vec3(1.,.963,.827),.29*edge);
    color.a *= 1.-smoothstep(-.081,.081,d);
    return color;
}
