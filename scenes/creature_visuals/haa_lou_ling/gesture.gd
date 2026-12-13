extends Node2D

# Follow the actual Spine track. Interrupts and the game's time scale also control the accents.
@onready var actor: SpineSprite = get_parent()
var motion: String
var clock: float
var hand: Vector2
var reach := 0.0
var travel := 0.0
var return_start := 0.0
var home_x := 0.0
var echoes: Array[SpineSprite] = []
var chef := false
const TECHNIQUES := ["attack", "cast", "power_up", "apron", "sweep", "cleave", "flare", "julienne", "mince", "draw", "sheathe", "seal", "breathe", "recall", "first_form", "second_form", "third_form", "fourth_form"]
const PROPS := preload("res://images/vfx/haa_lou_ling/yan_xi.png")
const PANTRY := preload("res://images/vfx/haa_lou_ling/shi_cai.png")

const INK := Color("#261c28")
const JADE := Color("#35dacc")
const IVORY := Color("#ffffee")
const GOLD := Color("#ffca65")
const LEAF := Color("#87ffe2")

func _ready() -> void:
    set_process(false)
    actor.animation_started.connect(_started)
    _sync()

func _started(_sprite, _state, _track) -> void:
    _sync()

# Only the clothes are exchanged. Reapply the live track to retain its sleeve,
# blink and draw order even if the power changed in the middle of a gesture.
func set_chef(active: bool) -> void:
    if chef == active: return
    chef = active
    _dress(actor)
    for ghost in echoes:
        _dress(ghost)

func _dress(sprite: SpineSprite) -> void:
    var skeleton = sprite.get_skeleton()
    skeleton.set_skin_by_name("chef" if chef else "default")
    skeleton.set_slots_to_setup_pose()
    sprite.get_animation_state().apply(skeleton)

func _sync() -> void:
    var state = actor.get_animation_state()
    var entry = state.get_current(0) if state else null
    motion = entry.get_animation().get_name() if entry else ""
    if is_zero_approx(travel):
        home_x = actor.position.x
    return_start = travel
    if motion == "draw":
        if absf(reach) > 0.0 and echoes.is_empty():
            _make_echoes()
    else:
        for ghost in echoes:
            ghost.visible = false
    set_process(motion in TECHNIQUES or absf(travel) > 0.01)
    clock = 0.0
    queue_redraw()

func _process(_delta: float) -> void:
    var entry = actor.get_animation_state().get_current(0)
    if not entry or entry.get_animation().get_name() != motion:
        _sync()
        return
    clock = entry.get_track_time()
    if motion == "draw" or absf(travel) > 0.01:
        _advance()
    hand = to_local(hand_position())
    queue_redraw()

func hand_position() -> Vector2:
    var wrist: Transform2D = actor.get_global_bone_transform("bone9")
    return wrist * Vector2(8.0, 0.0)

func _draw() -> void:
    match motion:
        "attack": _draw_cut()
        "cast": _send_blossom()
        "power_up": _rise()
        "apron": _tie_apron()
        "first_form", "second_form", "third_form", "fourth_form": _form()
        "seal", "breathe", "recall": _spirit()
        "sweep", "cleave", "flare", "julienne", "mince", "draw", "sheathe": _technique()

# Gather the two apron ties, then flick the ladle up with the wrist.
func _tie_apron() -> void:
    var c := clock
    if c < 0.44:
        var waist: Vector2 = to_local(actor.get_global_bone_transform("bone").origin)
        var q := smoothstep(0.0, 0.212, c)
        var life := smoothstep(0.0, 0.062, c)*(1.0-smoothstep(0.211,0.391,c))
        for side in [-1.0,1.0]:
            var pin: Vector2 = waist+Vector2(side*17.0,4.0)
            var path := PackedVector2Array()
            for j in 16:
                var u := j/15.0
                var drape := sin(u*5.0+side*0.8-c*14.0)*42*u
                path.append(pin+Vector2(side*(221-189*q)*u,drape-135*u*u*(1.0-q)+u*q*42))
            draw_polyline(path,Color(INK,life),19.0,true)
            draw_polyline(path,Color(IVORY,life),15.5,true)
            draw_polyline(path,Color(JADE,life*0.8),3.5,true)
        _wash(waist,201,LEAF,life)
        _glint(waist,96*life,IVORY,life,0.39)
    if c < 0.222 or c > 1.33 or not chef: return
    var open := smoothstep(0.224,0.368,c)
    var vanish := smoothstep(1.091,1.317,c)
    var show_ladle := open*(1.0-vanish)
    if show_ladle < 0.01: return
    var angle := lerpf(-2.02,-1.49,open)+0.26*sin((c-0.43)*14.0)-vanish*0.73
    var size := show_ladle*(1.0+0.096*sin((c-0.34)*15.0))
    var tip := hand+Vector2.from_angle(angle-0.82)*144*size
    var glint := 1.0-smoothstep(0.012,0.22,absf(c-0.735))
    _wash(tip,113,GOLD,0.7*show_ladle)
    draw_set_transform(hand,angle,Vector2.ONE*size)
    draw_texture_rect_region(PANTRY, Rect2(-18,-158,165,175),Rect2(966,36,262,272),Color(IVORY,show_ladle))
    draw_set_transform(Vector2.ZERO)
    _glint(tip+Vector2(-26,-33),45*glint,IVORY,glint,0.25)
    _glint(tip+Vector2(-57,12),23*glint,LEAF,glint,0.4)

func _spirit() -> void:
    var tint := GOLD if motion == "seal" else (LEAF if motion == "breathe" else Color("#b19bff"))
    var hold := 0.93 if motion == "breathe" else (0.57 if motion == "recall" else 0.29)
    var opacity := smoothstep(0.068,0.19,clock)*(1.0-smoothstep(hold,hold+0.25,clock))
    if opacity < 0.01: return
    var center := hand + Vector2(22,-6)
    _wash(center,111.0,tint,opacity)
    var phase := 5.6 * clock
    if motion == "seal":
        var span := smoothstep(0.08,0.19,clock)*65.0
        for i in 4:
            var base := i*PI*0.5 - 0.57 + phase*0.41
            var v := Vector2.from_angle(base)
            var w := v.rotated(PI*0.5)
            var p := center + v*span
            draw_polyline(PackedVector2Array([p.lerp(center-w*span,0.38),p,p.lerp(center+w*span,0.38)]),Color(tint,opacity),7.5,true)
            _glint(p,18*opacity,IVORY,opacity,base)
        _glint(center,45*opacity,tint,opacity,0.13)
    elif motion == "recall":
        var q := smoothstep(0.3,0.62,clock)
        var size := Vector2(38,101)*(1.0-q*0.48)
        for i in 2:
            var angle := i*PI+phase*1.6
            _arc(center,size,angle-2.55,angle,13.0,Color(tint,opacity),-0.27)
            _glint(center+(Vector2.from_angle(angle)*size).rotated(-0.27),25*opacity,IVORY,opacity,angle)
    else:
        var u := smoothstep(0.2,0.96,clock)
        for i in 7:
            var angle := i*TAU/7.0+phase*0.43
            var p := center+Vector2.from_angle(angle)*(23.0+54*(1.0-u))
            _petal(p,angle,22.0*opacity,tint,opacity)
        _glint(center,41*opacity,GOLD,opacity,phase)

func _wash(p: Vector2, size: float, color: Color, a: float) -> void:
    if a <= 0.005: return
    for i in range(6):
        draw_circle(p, size * (1.0 - i * 0.135), Color(color, a * (0.038 + 0.014 * i)), true, -1.0, true)

func _glint(p: Vector2, size: float, color: Color, a: float, angle: float = 0.0) -> void:
    if size < 0.5 or a < 0.015: return
    var x := Vector2.from_angle(angle) * size
    var y := x.orthogonal()
    draw_colored_polygon(PackedVector2Array([p+x, p+(x+y)*0.15, p+y*0.66, p+(y-x)*0.15,
        p-x, p-(x+y)*0.15, p-y*0.66, p+(x-y)*0.15]), Color(color,a))

func _petal(p: Vector2, angle: float, size: float, col: Color, alpha: float) -> void:
    if size < 0.6 or alpha < 0.01: return
    var x := Vector2.from_angle(angle) * size
    var y := x.orthogonal() * 0.42
    draw_colored_polygon(PackedVector2Array([p-x,p-x*0.4-y*0.94,p+x*0.45-y*0.81,p+x,p+x*0.24+y,p-x*0.62+y*0.66]), Color(col,alpha))
    draw_colored_polygon(PackedVector2Array([p-x,p+x*0.35,p+x,p+x*0.24+y,p-x*0.62+y*0.66]), Color(IVORY,alpha*0.75))

# A pair of tapered curves and a bright leading edge leave the silhouette readable.
func _arc(center: Vector2, radii: Vector2, start: float, stop: float, breadth: float, color: Color, lean: float = 0.0) -> void:
    if color.a <= 0.01 or breadth < 0.4 or absf(stop - start) < 0.025: return
    var border := PackedVector2Array()
    var inside := PackedVector2Array()
    for i in range(27):
        var u := float(i) / 26.0
        var direction := Vector2.from_angle(lerpf(start, stop, u))
        var width := breadth * sin(u*PI) * (0.36+0.94*u)
        var pos := center + (radii * direction).rotated(lean)
        border.append(pos)
        if i > 0 and i < 26: inside.append(pos-(direction*width).rotated(lean))
    inside.reverse()
    border.append_array(inside)
    draw_colored_polygon(border, color)

func _draw_cut() -> void:
    if clock < 0.082 or clock >= 0.861: return
    var lead := smoothstep(0.083,0.198,clock)
    var release := smoothstep(0.185,0.428,clock)
    # Turn the edge through depth, then slide the grip home at the other hand.
    var turn := PI*smoothstep(0.536,0.704,clock)
    var yaw := Vector2(cos(turn),0.22*sin(turn))
    var out := smoothstep(0.081,0.137,clock)*yaw.length()*(1.0-smoothstep(0.676,0.817,clock))
    var angle := lerpf(0.46,-0.46,lead)+0.38*smoothstep(0.28,0.568,clock)+yaw.angle()-0.31*smoothstep(0.632,0.806,clock)
    var flash := smoothstep(0.09,0.145,clock) * (1.0-release)
    if flash > 0.005:
        var edge := Vector2(196.0, -189.0)
        var start := lerpf(2.46,0.02,release)
        var stop := lerpf(1.18,-0.76,lead) - release*0.3
        _arc(edge,Vector2(340,159),start,stop,54.0,Color("#143e4c",flash*0.6),-0.08)
        _arc(edge,Vector2(336,155),start,stop,42.0,Color(JADE,flash*0.88),-0.08)
        _arc(edge,Vector2(335,155),start-0.16,stop,17.0,Color(IVORY,flash),-0.08)
        _arc(edge,Vector2(355,169),start-0.6,stop+0.08,5.0,Color(LEAF,flash),-0.08)
        _arc(edge,Vector2(287,131),start-0.13,stop+0.48,8.0,Color(LEAF,flash*0.72),-0.08)
    _blade(angle, out, flash)
    for i in range(8):
        var u := clampf((clock-0.131-0.009*i)/0.35,0.0,1.0)
        var track := Vector2(328.0+17.0*i,-55.0-22.0*i)+Vector2(55+27*(i%4),-23.0-28.0*(i%3))*(1.0-pow(1.0-u,3.0))
        _glint(track, (10.0+6.0*(i%3))*sin(PI*u), IVORY if i%2 else LEAF, 1.0-u,-0.62)
    var catch := 1.0-smoothstep(0.0,0.091,absf(clock-0.815))
    _glint(hand+Vector2(-23,6),58.0*catch,IVORY,catch,-0.52)

func _blade(angle: float, amount: float, flash: float) -> void:
    var dir := Vector2.from_angle(angle)
    var guard := hand+dir*28
    var len := 242.0*amount+4.0
    var tip := guard+dir*len
    _wash(tip,68.0,JADE,flash)
    # Red silk trails the wrist, flexing in two sections before hanging straight again.
    var root := hand+dir*19+Vector2(0,9)
    var swing := (1.0-smoothstep(0.21,0.47,clock)) * 0.83 - 0.52*sin((clock-0.37)*18.0)*smoothstep(0.26,0.43,clock)
    var d := Vector2.DOWN.rotated(swing)
    var end := root+d*23
    var s := d.rotated(0.32*sin(18*clock))
    var fringe := end+s*40
    var side := s.orthogonal()
    draw_line(root,end,INK,8.0,true)
    draw_line(root,end,Color("#cb4840"),3.5,true)
    var silk := PackedVector2Array([end-side*4,fringe-side*14,fringe+s*5,fringe+side*13,end+side*3])
    draw_colored_polygon(silk, Color("#c63c40"))
    silk.append(silk[0])
    draw_polyline(silk,INK,3.5,true)
    draw_line(end-side*2,fringe-side*7,Color("#ff8268"),3.5,true)
    draw_circle(end,9,INK,true,-1,true)
    draw_circle(end,6,Color("#df514b"),true,-1,true)
    draw_circle(end-Vector2(2,2),2.4,GOLD,true,-1,true)
    draw_set_transform(guard,angle)
    # Leave the character's fingers visible between the two ends of the grip.
    draw_line(Vector2(-74,0),Vector2(-42,0),INK,24.0,true)
    draw_line(Vector2(-69,0),Vector2(-44,0),Color("#59434a"),15.0,true)
    draw_line(Vector2(-71,0),Vector2(-63,0),GOLD,16.0,true)
    draw_line(Vector2(-17,0),Vector2(0,0),INK,19.0,true)
    if amount>0.015:
        var end_x := len*0.83
        var steel := PackedVector2Array([Vector2(-1,-15),Vector2(end_x,-14),Vector2(len,-10),Vector2(end_x,12),Vector2(0,15)])
        draw_colored_polygon(steel,INK)
        draw_colored_polygon(PackedVector2Array([Vector2(0,-11),Vector2(end_x,-10),Vector2(len*0.96,-7),Vector2(end_x,8),Vector2(0,11)]),Color("#9cc9cf"))
        draw_colored_polygon(PackedVector2Array([Vector2(0,-2),Vector2(end_x,-1),Vector2(len*0.96,-7),Vector2(end_x,8),Vector2(0,11)]),IVORY)
        draw_colored_polygon(PackedVector2Array([Vector2(0,-10),Vector2(end_x*0.55,-10),Vector2(end_x*0.68,-1),Vector2(end_x*0.26,-1)]),Color("#e1ffff"))
        if flash>0.07: draw_line(Vector2(8,9),Vector2(end_x,7),Color(LEAF,flash),6.0,true)
    draw_rect(Rect2(-11,-29,23,58),INK)
    draw_rect(Rect2(-7,-25,15,50),Color("#ba8047"))
    draw_rect(Rect2(-6,-24,9,42),Color("#f8ce79"))
    draw_rect(Rect2(-6,-19,9,9),IVORY)
    draw_set_transform(Vector2.ZERO)
    _glint(tip,33*flash,IVORY,flash,angle+0.16)

func _send_blossom() -> void:
    var grow := smoothstep(0.095,0.258,clock)
    var fade := 1.0-smoothstep(0.45,0.935,clock)
    var k := grow*fade
    if k<0.004: return
    var u := smoothstep(0.202,0.819,clock)
    var p := hand.lerp(Vector2(236,-211),smoothstep(0.32,0.53,clock)) + Vector2(61+189*u, -29-85*u-18*sin(PI*u))
    var burst := smoothstep(0.187,0.355,clock)*(1.0-smoothstep(0.352,0.70,clock))
    _wash(p,149*k,JADE,k)
    for side in [-1.0, 1.0]:
        var origin := p-Vector2(34+135*u,0)
        var w := Vector2(104+62*u,74)*burst
        if burst > 0.04:
            _arc(origin,w,side*2.18,side*0.54,8*burst,Color(LEAF,0.84*burst),-0.18)
            _arc(origin,w*0.82,side*2.07,side*0.27,4*burst,Color(IVORY,burst),-0.18)
    for i in range(2):
        var angle := grow*2.1+u*2.4+PI*i
        _arc(p,Vector2(75,54)*k,angle,angle+2.7,11*k,Color(LEAF,k),-0.61)
    for i in range(5):
        var angle := TAU*i/5.0+0.31+u*1.25
        var off := 15.0+21*grow+87*u
        _petal(p+Vector2.from_angle(angle)*off,angle+0.18+u*1.2,32.0*k,LEAF if i%2 else JADE,k)
    draw_circle(p,15*k,GOLD,true,-1,true)
    _glint(p,34*k,IVORY,k,0.125+u*0.37)
    for i in range(6):
        var v := clampf((clock-0.202-i*0.048)/0.493,0.0,1.0)
        _glint(p+Vector2(-12.0-i*14,-24.0+sin(i*2.38)*64.0-51.0*v),17*sin(PI*v),GOLD if i%2 else LEAF,k,0.662)

func _rise() -> void:
    var fold := smoothstep(0.025,0.149,clock)*(1.0-smoothstep(0.171,0.34,clock))
    var center := Vector2(12,-155)
    if fold > 0.005:
        _wash(center,136*fold,GOLD,fold)
        _glint(center,55*fold,IVORY,fold,clock*5)
    var k := smoothstep(0.16,0.314,clock)*(1.0-smoothstep(0.45,0.891,clock))
    if k<0.01: return
    var u := 1.0-pow(1.0-clampf((clock-0.162)/0.78,0.0,1.0),3.0)
    for i in range(2):
        var side := -1 if i==0 else 1
        var p := Vector2(side*109.0,-82-155.0*u)
        _arc(p,Vector2(136.0,224.0)*u,PI*0.48,PI*(0.48-side*1.08*u),26*k, Color(GOLD,k*0.9))
        _arc(p,Vector2(142.0,237.0)*u,PI*0.38,PI*(0.38-side*1.04*u),9*k, Color(IVORY,k))
    _arc(Vector2(0,-19),Vector2(257,42)*u,0.0,PI*1.87,16*k,Color(GOLD,k*0.86))
    for i in range(16):
        var v := clampf((clock-0.18-(i%5)*0.045)/0.55,0.0,1.0)
        var p := Vector2((-1 if i%2 else 1)*(86.0+(i*41)%174+v*47),-45.0-(1.0-pow(1.0-v,2.0))*(260+(i%4)*101))
        var size := (12+i%4*7)*sin(PI*v)
        if i%3: _glint(p,size,IVORY if i%2 else GOLD,k,1.47)
        else: _petal(p,-1.51+sin(i+v*3.0),size,GOLD,k)


# Only the artwork moves. The interaction bounds, VFX anchors and combat UI stay put.
func aim_at(target: Vector2) -> void:
    var distance: float = actor.get_parent().to_local(target).x - (actor.position.x-travel)
    reach = signf(distance)*clampf(absf(distance) - 231.0, 0.0, 1370.0)

func _make_echoes() -> void:
    for i in 2:
        var ghost := SpineSprite.new()
        ghost.visible = false
        ghost.show_behind_parent = true
        ghost.skeleton_data_res = actor.skeleton_data_res
        actor.add_child(ghost)
        if chef: _dress(ghost)
        var state = ghost.get_animation_state()
        state.set_time_scale(0.0)
        var e = state.set_animation("draw",false,0)
        e.set_mix_duration(0.0)
        echoes.push_back(ghost)

func _distance(t: float) -> float:
    var push := smoothstep(0.065,0.193,t)
    var brake := 0.038*sin(PI*smoothstep(0.17,0.405,t))
    return lerpf(return_start,reach,push)*(1.0+brake)*(1.0-smoothstep(0.618,0.93,t))

func _advance() -> void:
    if motion == "draw":
        travel = _distance(clock)
        for i in echoes.size():
            var ghost := echoes[i]
            var t := maxf(0.0,clock-(i+1)*0.037)
            var gap := _distance(t)-travel
            var a := smoothstep(2.0,65.0,absf(gap))*(0.34-0.105*i)
            ghost.visible = a > 0.01
            if ghost.visible:
                ghost.position.x = gap / actor.transform.x.x if absf(actor.transform.x.x) > 0.001 else 0.0
                ghost.modulate = Color(0.3,1.0,0.89,a)
                ghost.get_animation_state().get_current(0).set_track_time(t)
    else:
        # A rapid follow-up takes control of the body without teleporting it.
        travel = return_start*(1.0-smoothstep(0.0,0.14,clock))
    actor.position.x = home_x + travel
    if absf(travel)<0.01 and motion not in TECHNIQUES:
        set_process(false)

func _technique() -> void:
    var onset := 0.0
    var impact := 0.0
    var end := 0.0
    var angle_from := 0.0
    var angle_to := 0.0
    var color := LEAF
    var wide := 1.0
    match motion:
        "cleave":
            onset = 0.055
            impact = 0.37
            end = 1.109
            angle_from = -1.32
            angle_to = 0.16
            color = Color("#ffb150")
            wide = 1.27
        "sweep":
            onset = 0.066
            impact = 0.168
            end = 0.914
            angle_from = -0.45
            angle_to = -0.04
            color = Color("#ffce6e")
        "flare":
            onset = 0.07
            impact = 0.204
            end = 0.925
            angle_from = 0.31
            angle_to = -1.0
            color = Color("#3cacff")
            wide = 1.17
        "julienne":
            onset = 0.025
            impact = 0.146
            end = 0.553
            angle_from = -0.83
            angle_to = 0.11
            wide = 0.76
        "mince":
            onset = 0.036
            impact = 0.152
            end = 0.562
            angle_from = -0.81
            angle_to = 0.05
            color = GOLD
            wide = 0.81
        "draw":
            onset = 0.116
            impact = 0.207
            end = 1.042
            angle_from = 0.23
            angle_to = -0.38
            color = Color("#a697ff")
            wide = 1.24
        "sheathe":
            onset = 0.046
            impact = 0.235
            end = 0.561
            angle_from = -0.81
            angle_to = -0.31
    if clock < onset or clock >= end: return
    var u := smoothstep(impact-0.068,impact+0.037,clock)
    var settle := smoothstep(impact+0.04,impact+0.29,clock)
    var angle := lerpf(angle_from,angle_to,u)
    var ext := smoothstep(onset,onset+0.065,clock)
    var fold := smoothstep(end-0.28,end-0.074,clock)
    var flash := sin(PI*sqrt(smoothstep(impact-0.059,impact+0.236,clock)))
    if motion == "sheathe":
        fold = smoothstep(0.227,0.387,clock)
        ext *= 1.0-smoothstep(0.346,0.529,clock)
        flash = 0.0
        var gleam := 1.0-smoothstep(0.0,0.1,absf(clock-0.507))
        _glint(hand+Vector2(-16,3),78.0*gleam,IVORY,gleam,0.76)
    elif motion == "mince" or motion == "julienne":
        fold = 0.0
        angle -= settle*0.23
        ext *= 1.0-smoothstep(end-0.13,end-0.022,clock)
    else:
        angle += settle * (0.83 if motion=="flare" else -0.18)
        ext *= 1.0-smoothstep(end-0.135,end-0.027,clock)
    var yaw := Vector2(cos(fold*PI),0.13*sin(fold*PI))
    angle += yaw.angle()-0.34*fold
    ext *= yaw.length()
    if flash > 0.01:
        if motion == "sweep" or motion == "draw":
            var radius := Vector2(394.0,89.0 if motion=="sweep" else 127.0)
            var start := lerpf(3.06,0.28,settle)
            var stop := lerpf(1.9,-0.61,u)-settle*0.25
            _arc(Vector2(137,-124),radius,start,stop,64.0,Color(color,flash*0.7),-0.046)
            _arc(Vector2(137,-124),radius*1.02,start,stop,26.0,Color(IVORY,flash),-0.046)
            _arc(Vector2(137,-124),radius*0.91,start,stop,11.0,Color(color,flash),0.064)
        else:
            var from := lerpf(angle_from,angle_to,settle*0.78)
            var to := lerpf(angle_from,angle_to,u)
            var radius := 261.0 if motion=="mince" else 316.0+16.0*(wide-1.0)
            var pivot := hand-Vector2.from_angle(angle)*50.0
            var r := Vector2(radius,radius*0.90)
            _arc(pivot,r,from,to,68.0*wide,Color(color,flash*0.81))
            _arc(pivot,r*1.013,from,to,29.0*wide,Color(IVORY,flash))
            _arc(pivot,r*0.79,from,to,13.0*wide,Color(color,flash))
            _arc(pivot,r*1.072,from,to,6.5*wide,Color(color,flash))
        var tip := hand+Vector2.from_angle(angle)*242.0
        _wash(tip,85.0*wide,color,flash)
        _glint(tip,61.0*flash,color,flash,angle)
    if motion == "mince":
        draw_set_transform(hand,angle,Vector2.ONE*maxf(0.01,ext))
        draw_texture_rect_region(PROPS,Rect2(-36,-39,273,116),Rect2(630,421,304,132))
        draw_set_transform(Vector2.ZERO)
    else:
        _blade(angle,ext,flash*0.78)

# Four short, directional forms. The weapon pivot is sampled from the active
# wrist even while Spine is mixing out of another action.
func _form() -> void:
    var t := clock
    if t < 0.071 or t >= 0.862: return
    var open := smoothstep(0.072,0.165,t)
    var fold := smoothstep(0.618,0.828,t)
    var ease := smoothstep(0.135,0.288,t)
    var power := smoothstep(0.112,0.241,t)*(1.0-smoothstep(0.337,0.649,t))
    var color := LEAF
    var angle := 0.0
    var length := 1.0
    match motion:
        "first_form":
            angle = 0.36-ease*1.73+smoothstep(0.333,0.641,t)*0.29
            var start := 0.46 - smoothstep(0.234,0.456,t)*1.52
            _arc(hand,Vector2(279,270),start,angle,44.0,Color(JADE,power*0.83))
            _arc(hand,Vector2(285,276),start,angle,17.0,Color(IVORY,power))
        "second_form":
            color = GOLD
            angle = -0.87+ease*0.88-0.18*sin((t-0.25)*19.0)*(1.0-fold)
            var guard := hand+Vector2.from_angle(angle)*154
            _arc(guard,Vector2(129,32)*ease,0.01,PI*1.99,11.0*ease,Color(GOLD,power*ease),angle)
            _glint(guard,79*power,IVORY,power,angle)
            # Let the curved guard pass the tip and recoil towards the wrist.
            var block := smoothstep(0.186,0.329,t)
            var lift := block-0.25*smoothstep(0.341,0.72,t)
            var light := block*(1.0-smoothstep(0.398,0.74,t))
            var rim := hand+Vector2(92+66*lift,-15)
            var span := 1.42*block
            _arc(rim,Vector2(158,137),-span,span,35.0,Color(GOLD,light))
            _arc(rim,Vector2(152,136),-span,span,14.0,Color(IVORY,light))
            _arc(rim,Vector2(179,153),span,-span,6.0,Color(LEAF,light))
            for i in 5:
                var scatter := clampf((t-0.26-0.019*i)/0.389,0.0,1.0)
                var point := rim+Vector2(156,0)+Vector2(52+23*(i%3),53*(i-2))*scatter
                _glint(point,(18+4*(i%2))*sin(scatter*PI),IVORY,1.0-scatter,i*0.39+t)
        "third_form":
            var twist := smoothstep(0.163,0.548,t)
            var flat := Vector2(cos(twist*TAU),0.19*sin(twist*TAU))
            angle = flat.angle()-0.123
            length = flat.length()
            power = smoothstep(0.128,0.269,t)*(1.0-smoothstep(0.469,0.649,t))
            var scythe := Vector2(277,58)
            var corner := twist*TAU
            _arc(hand,scythe,corner-2.7,corner,34.0,Color(JADE,power),-0.12)
            _arc(hand,scythe*1.045,corner-3.1,corner,13.0,Color(IVORY,power),-0.12)
        "fourth_form":
            color = GOLD
            angle = -0.69+2.1*ease-0.17*smoothstep(0.336,0.673,t)
            length = minf(1.0,(-hand.y-34.0)/maxf(1.0,242.0*sin(angle)))
            var foot := hand+Vector2.from_angle(angle)*(28+242*length)
            # Lock the contact to the floor as the arm starts to draw back.
            var shock := smoothstep(0.24,0.568,t)
            var flare := smoothstep(0.216,0.295,t)*(1.0-smoothstep(0.413,0.715,t))
            foot.y = lerpf(foot.y, -13.0, smoothstep(0.18,0.269,t))
            _wash(foot,144.0,GOLD,flare)
            _arc(foot,Vector2(212,43)*shock,0.04,TAU,21.0*shock,Color(GOLD,flare))
            _arc(foot,Vector2(222,47)*shock,0.14,TAU,9.5*shock,Color(IVORY,flare))
            _arc(foot,Vector2(259,51)*shock,PI+0.21,TAU,6.0*shock,Color(LEAF,flare))
            for i in [-3,-2,-1,1,2,3]:
                var u := clampf((t-0.223-0.027*absf(i))/0.38,0.0,1.0)
                var outward := Vector2(69*i,-157+35*absf(i))
                var chip := foot+outward*(1.0-(1.0-u)*(1.0-u))+Vector2.DOWN*u*u*60.0
                _petal(chip,outward.angle()+u*0.59,35.0*sin(u*PI),GOLD if i%2 else LEAF,1.0-u*u)
                _glint(chip+Vector2(12*i,-24),16.0*sin(u*PI),IVORY,1.0-u*u,t*5.0)
    var close := Vector2(cos(fold*PI),0.09*sin(fold*PI))
    angle = lerpf(angle, -0.39, fold)+close.angle()
    length = clampf(length,0.012,1.0)*open*close.length()*(1.0-smoothstep(0.785,0.855,t))
    var tip := hand+Vector2.from_angle(angle)*(28+242*length)
    _wash(tip,86.0,color,power)
    _blade(angle,length,power*0.72)
    _glint(tip,power*56,IVORY,power,angle+0.5)
