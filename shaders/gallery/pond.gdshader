shader_type canvas_item;
render_mode unshaded;
#include "res://shaders/gallery/turn.gdshaderinc"
uniform vec2 frame;
uniform float moment;

float ripple(vec2 p, vec2 pos, float age, float extent) {
    float radius = length((p-pos) * vec2(1.,5.1));
    float u = 1.0-(1.0-age)*(1.0-age);
    float wave = radius - u * extent;
    float rings = (1.-smoothstep(.2,2.,abs(wave))) + .56*(1.-smoothstep(0.,2.,abs(wave+u*17.)));
    return rings * smoothstep(0.,.045,age) * (1.-smoothstep(.08,.99,age));
}

void fragment() {
    float t = moment;
    vec2 p = UV * vec2(frame.x,1080.);
    float breeze = sin(t*1.78 + UV.x*4.5) + .38*sin(3.*t + UV.x*6.8) + 1.82*exp(-1.53*t);
    vec2 ratio = vec2(1920.,1080.);
    // Preserve the height of the waterline and keep both trees inside ultrawide displays.
    vec2 screen = p;
    screen.x = screen.x - .5 * frame.x + 960.;
    screen.x = 960. + (screen.x-960.) / max(frame.x/1920.,1.);
    vec2 q = (screen - vec2(960.,540.)) * (.973-.023*exp(-1.2*t)) + vec2(960.,540.);
    q += vec2(-6.*sin(.55*t)-8.*exp(-1.3*t), 4.*cos(.75*t));

    float canopy = 1.0 - smoothstep(.0,312.,q.y);
    q.x += canopy * (breeze*13. + sin(.041*q.x + t*2.)*4.);
    q.y += canopy * (breeze*6. + sin(.013*q.x + t*1.62)*4.);
    float bank = mix(711.,807.,smoothstep(603.,1540.,q.x)) + 43.*smoothstep(1530.,1760.,q.x);
    float water = smoothstep(bank,bank+26.,q.y);
    water *= (1.0 - smoothstep(958.,1030., q.y)) * smoothstep(395.,479.,q.x)
          + (1.0 - smoothstep(772.,816.,q.y)) * (1.-smoothstep(395.,479.,q.x));
    // Keep the reeds and flower stems on the near bank out of the refraction.
    water *= smoothstep(227.,426.,q.x) * (1.-smoothstep(892.,962.,q.y));
    water *= smoothstep(34.,70.,abs(q.x - 595. - (q.y-809.)*.62) + max(0.,831.-q.y));
    float sway = smoothstep(729.,965., q.y) * (1.-smoothstep(933.,1080.,q.y));
    float shore = 1. - smoothstep(318.,440.,q.x) + smoothstep(1460.,1600.,q.x);
    q.x += sway * shore * (14.*breeze + 3.5*sin(q.x*.024 + t*2.));
    float a = sin(.16*q.y + t*2.35 + 1.02*sin(q.x*.016+t));
    float b = sin(q.y*.33 - t*2.52 + .08*q.x + sin(q.y*.076+t));
    float c = sin(q.y*.113 + t*1.78 - sin(q.x*.0093 + 1.59*t));
    q.x += water * (a*3.2 + b*1.5 + 5.*c);
    q.y += water * (.95*a+1.07*b+1.75*c);

    vec3 col = texture(TEXTURE,clamp(q / ratio, vec2(.001),vec2(.999))).rgb;
    float gleam = smoothstep(1.78,2.75, a+b+c);
    col = mix(col, vec3(1.0,.987,.822),water*gleam*.72);
    float rays = q.x + q.y * .58 + 15. * breeze;
    float dapple = sin(.016*rays + t*.74) + .4*sin(.038*rays - .79*t) + .15*cos(.079*rays);
    float light = (.07+.13*smoothstep(.19,1.17,dapple)) * smoothstep(160.,550.,q.x)
        * (1.-smoothstep(1100.,1840.,q.x)) * (1.-smoothstep(786.,1040.,q.y));
    col = mix(col,vec3(1,.937,.783),light);
    float sun = 1.-smoothstep(.07,1.,length((q-vec2(618,518))/vec2(565,405)));
    col += vec3(.079,.059,.039)*sun*(.69 + .35*cos(1.74*t)+.28*breeze);
    if(p.y > 743.) {
        float r = ripple(p, vec2(.416*frame.x,818),fract(t*.284+.063),147.)
                + ripple(p,vec2(.843*frame.x,907),fract(.343*t+.53),104.)
                + ripple(p,vec2(.521*frame.x,929),fract(.39*t+.65),117.)
                + ripple(p,vec2(.303*frame.x,780),fract(.196*t+.121),102.);
        col = mix(col,vec3(.98,1.,.916),min(1.,.81*r));
    }
    col *= .87 + .13*smoothstep(.0,.45,UV.x);
    COLOR = page_turn(vec4(col, COLOR.a), SCREEN_UV);
}
