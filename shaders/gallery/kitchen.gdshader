shader_type canvas_item;
render_mode unshaded;
#include "res://shaders/gallery/turn.gdshaderinc"

uniform vec2 frame;
uniform float moment;
uniform sampler2D sprig: source_color, filter_linear;

float leaf(vec2 p, vec2 base, vec2 tip, float r) {
    vec2 delta = tip - base;
    float f = clamp(dot(p-base,delta)/dot(delta,delta),0.,1.);
    float distance_to_axis = length(p - base - delta*f);
    return 1. - smoothstep(-9.,9., distance_to_axis - r*sqrt(max(0.,4.*f*(1.-f))));
}

// The leaves in the CG are already defocused. Use soft edges on this near plane.
float foliage(vec2 p) {
    float alpha = 1.-smoothstep(.71,1.,length((p-vec2(-43,1156))/vec2(324,514)));
    alpha = max(alpha,leaf(p,vec2(-63,684),vec2(90,760),45.));
    alpha = max(alpha,leaf(p,vec2(87,686),vec2(37,562),15.));
    alpha = max(alpha,leaf(p,vec2(72,764),vec2(186,646),23.));
    alpha = max(alpha,leaf(p,vec2(76,885),vec2(224,722),41.));
    alpha = max(alpha,leaf(p,vec2(132,925),vec2(353,764),45.));
    alpha = max(alpha,leaf(p,vec2(132,790),vec2(258,761),23.));
    alpha = max(alpha,leaf(p,vec2(175,932),vec2(287,798),36.));
    alpha = max(alpha,leaf(p,vec2(191,1000),vec2(344,860),17.));
    alpha = max(alpha,leaf(p,vec2(124,998),vec2(327,990),31.));
    alpha = max(alpha,leaf(p,vec2(173,1105),vec2(381,1103),50.));
    return max(alpha,leaf(p,vec2(295,1083),vec2(435,987),37.));
}

float seed(vec2 p) {
    vec3 q = fract(p.xyx * vec3(.1031, .11369, .13787));
    q += dot(q, q.yzx + 19.19);
    return fract((q.x + q.y) * q.z);
}

float mist(vec2 p) {
    vec2 a = floor(p);
    vec2 u = fract(p);
    u = u*u*(3.0-2.0*u);
    return mix(mix(seed(a), seed(a + vec2(1,0)), u.x),
        mix(seed(a + vec2(0,1)), seed(a + vec2(1)), u.x), u.y);
}

float plume(vec2 p, float t, float phase) {
    float height = -p.y;
    float u = clamp(height / 264.0, 0.0, 1.0);
    float w = 11.0 + 67.0 * u;
    float center = sin(height*.029 - t*2.25 + phase) * 17.0
                 + sin(height*.016 - t*1.56 + phase*1.4) * (u*25.0) - u*u * 56.0;
    vec2 flow = vec2((p.x - center) / 39.0, (p.y + t * 113.0) / 59.0 + phase);
    float n = mist(flow * 1.26) + .37 * mist(flow * 2.46 + t*.43);
    float x = abs((p.x - center)/w + (n-.67)*1.05);
    return (1.0 - smoothstep(.10, 1.38, x)) * (.23 + n * .48)
        * smoothstep(-7.0, 47.0, height) * (1.0 - smoothstep(.31, 1.0, u));
}

void fragment() {
    float t = moment;
    vec2 p = UV * vec2(frame.x,1080.0);
    vec2 pot = vec2(frame.y + 469.0 + sin(.74*t) * 3.5 + 23.0 * exp(-1.9*t), 685.0 + 2.7*cos(.68*t));
    vec2 local = p - pot;
    vec2 px = local / 1.345 + vec2(914, 524);
    // Continue the unfurnished wall and the window on very wide displays.
    px.x = px.x < 19.0 ? 19.0 + mod(19.0 - px.x, 196.0) : px.x;
    px.x = px.x > 1885.0 ? 1885.0 - mod(px.x - 1885.0, 46.0) : px.x;
    vec2 uv = px * TEXTURE_PIXEL_SIZE;
    vec2 d = TEXTURE_PIXEL_SIZE * 1.18;
    float soup = 1.0 - smoothstep(.76, 1.0, length(local/vec2(114.0, 13.0)));
    uv.y += .0025 * soup * (sin(px.x * .095 - 4.5*t) + .8*cos(px.x*.15 + 6.6*t));

    vec3 c = texture(TEXTURE, uv).rgb * .32;
    c += (texture(TEXTURE, uv+d).rgb + texture(TEXTURE,uv-d).rgb +
          texture(TEXTURE,uv+vec2(-d.x,d.y)).rgb + texture(TEXTURE,uv+vec2(d.x,-d.y)).rgb) * .17;
    c = mix(c, vec3(dot(c,vec3(.28,.58,.14))), .155);
    float lit = smoothstep(655.0, 1260.0, px.x + px.y * .52);
    float pane = px.x + .69 * px.y + 13.0 * sin(t*.97);
    float ray = pow(max(0.0,cos(pane * .023 - .48)),6.0);
    float light = lit * (.047 + .048*ray + .032*cos(t*1.58) + .091*exp(-t*1.53));
    // A moving penumbra behind the steam keeps it legible against the window.
    float shade = (1.0 - smoothstep(766., 1360., px.x + .35*px.y)) * smoothstep(180.,420.,px.x);
    c = mix(c, c * vec3(.77,.76,.715) + vec3(.01,.024,.044), shade*.93);
    c = mix(c, vec3(1.0,.982,.918), min(.42, light*1.95));
    c += .018*ray*lit;
    c *= .78 + .22*smoothstep(0.0, .69, UV.x);
    if (local.y < 9.0 && local.y > -278.0 && abs(local.x) < 274.0) {
        float vapor = plume(local+vec2(60,1), t, 1.4) + plume(local+vec2(-8,-4),t*.94,4.0)
                    + .88*plume(local+vec2(-64,1),t*1.05,.2);
        c = mix(c, vec3(1,.985,.925), min(.92, vapor*.88));
    }
    if (p.x < 520. && p.y > 525.) {
        vec2 plant = p + vec2(35.0,0.0);
        float sway = smoothstep(0.,1.,(1080. - p.y)/555.);
        plant.x -= (14.*sin(1.66*t) + 57.*exp(-2.49*t)*cos(4.93*t))*sway;
        plant.y += 6.*cos(1.66*t+p.x*.012)*sway;
        // The defocused leaf overlaps the original saucepan. At its feathered
        // edges sample the leaf interior so the old rim cannot move with it.
        float tip = smoothstep(242., 266., plant.x) * (1. - smoothstep(829., 854., plant.y));
        vec2 inside = vec2(clamp(plant.x, 264., 313.), clamp(plant.y, 767., 799.));
        vec3 closeup = texture(sprig, mix(plant, inside, tip) / vec2(1920.,1080.)).rgb;
        c = mix(c, closeup * (1. + .055 * sin(1.05*t + plant.y*.008)), foliage(plant));
    }
    COLOR = page_turn(vec4(c, COLOR.a), SCREEN_UV);
}
