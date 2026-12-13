shader_type canvas_item;
render_mode unshaded;
#include "res://shaders/gallery/turn.gdshaderinc"
uniform vec2 frame;
uniform float moment;

float haze(vec2 uv) {
    vec2 p=floor(uv), u=fract(uv);
    u=u*u*(3.-2.*u);
    vec4 h = vec4(0.,177.,149.,326.) + dot(p,vec2(177.,149.));
    vec4 k = fract(sin(h) * 18436.233);
    return mix(mix(k.x,k.y,u.x),mix(k.z,k.w,u.x),u.y);
}

void fragment() {
    float t = moment;
    vec2 p = UV * vec2(frame.x,1080.);
    vec2 uv = vec2(p.x/1920., UV.y);
    vec2 wind = vec2(t*.039, t*.014);
    float n = .55*haze(uv*vec2(4.,6.)+wind)
            + .29*haze(uv*vec2(9.,18.)+wind*3.52)
            + .16*haze(uv*vec2(25.,40.)+wind*8.2);
    float shadow = smoothstep(.13,.82,UV.x -.29*UV.y + .18*n);
    vec3 sky = mix(vec3(.891,.929,.947),vec3(.717,.804,.883),shadow);
    sky += (n-.45)*vec3(.16,.124,.103);
    sky = mix(sky,vec3(.994,.998,1.), (1.-smoothstep(.0,.44,UV.y)) * (.83-.32*shadow));
    vec2 sun = (p-vec2(frame.y + 1650.,25.)) / vec2(643.,370.);
    float halo = 1.-smoothstep(.0,1.,length(sun));
    sky = mix(sky,vec3(.999,.987,1.),halo*(.86+.12*cos(t*1.71)));
    float mist = (1.0 - smoothstep(.0,.84,abs(UV.y-.61-.24*n)));
    sky = mix(sky,vec3(.955,.948,.901), mist*n*.48);
    float far = smoothstep(.666,1.11,UV.y+n*.061);
    sky = mix(sky,vec3(.499,.606,.689),.75*far);
    float bank = smoothstep(.831,1.15, UV.y + n*.076);
    sky = mix(sky,vec3(.181,.238,.322),bank*(.58+.44*n));
    float drift = haze(vec2(p.x*.024+t*.081, p.y*.009));
    sky += .12*(drift-.34)*bank;
    COLOR = page_turn(vec4(sky, COLOR.a), SCREEN_UV);
}
