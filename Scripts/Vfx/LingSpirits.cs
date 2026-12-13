using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using static System.MathF;

namespace YogSothothsYard.Scripts;

public partial class LingEffect
{
    // Trigger from the applied amount, so a resisted or capped application leaves no false mark.
    // Transfer and Splash have their own post-resolution routes to the actual recipients.
    internal static void GuiYuan(Creature target, Creature? giver, CardModel? source)
    {
        if (source is YinHunRuShen or YuBo) return;
        if (source is LaoNiDanDai && giver != null)
        {
            Send(Hand(giver), target, LingCue.Entrust);
            return;
        }

        var (cue, wait) = source switch
        {
            ZhanLingGuiYuan => (LingCue.Sever, .16f),
            ZhanLingGuiYuanPoWang => (LingCue.Refraction, .22f),
            TiaoXi => (LingCue.Breath, 0f),
            ZhenLing => (LingCue.Talisman, 0f),
            DangHui => (LingCue.Refrain, 0f),
            LiHun => (LingCue.Unbind, 0f),
            GuiYuBenChu => (LingCue.Oblivion, 0f),
            WanXiangGuiYuan => (LingCue.Purify, 0f),
            _ => (LingCue.Release, 0f)
        };

        if (cue == LingCue.Purify && target.GetVfxContainer() is { } parent)
        {
            // Successive applications on the same enemy feed one orbit until the flurry lands.
            foreach (var child in parent.GetChildren())
                if (child is LingEffect { _cue: LingCue.Purify } orbit && orbit._target == target && !orbit.IsQueuedForDeletion())
                {
                    orbit._level = Math.Min(orbit._level + 1, 7);
                    orbit._pulse = orbit._age;
                    orbit._duration = orbit._age + .63f;
                    return;
                }
        }
        if (Show(target, cue, 1, wait) is { } effect && giver != null &&
            cue is LingCue.Talisman or LingCue.Unbind or LingCue.Refrain && Hand(giver) is { } palm)
            effect._source = effect.ToLocal(palm);
    }

    internal static LingEffect? Send(Vector2? from, Creature to, LingCue cue, int strength = 0)
    {
        if (from == null) return null;
        float lag = cue switch
        {
            LingCue.Wraith => strength * .105f,
            LingCue.Ripple => strength * .055f,
            LingCue.Soul => .125f,
            _ => 0f
        };
        if (Show(to, cue, strength, lag) is not { } fx) return null;
        fx._source = fx.ToLocal(from.Value);
        return fx;
    }

    // A bright pearl pulls a tapering body of coloured smoke. Angle points along the flight.
    private void Wisp(Vector2 center, float angle, float size, float opacity, Color color)
    {
        if (opacity < .01f || size < .25f) return;
        var x = Dir(angle) * size;
        var y = Left(x);
        var tip = center - x * 2.74f + y * .73f;
        Glow(center, size * 2.9f, color, opacity * .8f);
        Stroke(center + x * .49f, center - x * 1.28f - y * 1.23f, tip, 1.36f * size, color, opacity);
        Stroke(center + x * .59f, center - x * .99f - y * .63f, tip - y * .17f, .82f * size, White, opacity);
        Stroke(center + y * .39f, center - x * 1.07f + y * .93f, center - x * 2.1f - y * .13f, .29f * size, color, opacity * .89f);
        Disc(center, new Vector2(size * .87f, size * .79f), Fade(White, opacity), Fade(color, opacity), angle);
        Disc(center + x * .22f - y * .15f, new Vector2(size * .54f, size * .48f), Fade(White, opacity), Fade(Pearl, opacity * .9f), angle);
    }

    private void PaintSpirit(float t)
    {
        float u = Sat(t / _duration), r = _radius;
        float a = Go(t, -.018f, .098f) * (1 - Go(u, .53f, 1));
        var foot = new Vector2(0, _floor * .7f);
        switch (_cue)
        {
            case LingCue.Sever:
            case LingCue.Release:
                for (int i = 0; i < (_cue == LingCue.Sever ? 2 : 1); i++)
                {
                    float f = Ramp(u, .11f * i, 1);
                    var p = new Vector2((i == 0 ? 1 : -1) * (Sin(f * 5.2f) * 42 + 27), 24 - 172 * Out(f * .72f));
                    Wisp(p, -1.57f + Cos(f * 5.2f) * .54f, 26 * a, a, i == 0 ? Foam : Lilac);
                }
                Glow(O, r * 1.41f, Jade, a * .53f);
                Spray(O, t, .57f, 154, Foam, 10, -1.42f, 2.53f, -65);
                break;
            case LingCue.Refraction:
                // The last three mirror shards catch a reflection, turn edge-on and dissolve.
                for (int i = -1; i <= 1; i++)
                {
                    float f = Ramp(t, .055f * (i + 1), .69f + .084f * (i + 1));
                    float turn = i * .88f + 2.6f * f;
                    var pos = new Vector2(i * (36 + 82 * Out(f)) + Sin(6 * f) * 20, 24 - 211 * Out(f * .79f) + 36 * Abs(i));
                    var x = Dir(turn) * 39;
                    var y = Left(x) * .57f * Cos(turn * 3);
                    float glint = (1 - Go(f, .33f, .68f)) * a;
                    Quad(pos - x, pos + y, pos + x, pos - y, Fade(White, glint), Fade(Iris, glint));
                    Spear(pos - x, pos + y, 5, Fade(Foam, glint));
                    Wisp(pos, -1.41f + .45f * i, 22 * Go(f, .23f, .56f), a, i == 0 ? Lilac : Foam);
                }
                Spray(O, t, .61f, r * 1.47f, Sky, 14, -1.49f, 1.69f, -47);
                break;
            case LingCue.Purify:
                // The ellipse clears the health bar even on the smallest slimes. New lights
                // arrive along an outer spiral without redistributing the ones in flight.
                int count = Math.Min(8, _level + 1);
                float since = t - _pulse;
                float close = Go(since, .21f, .59f);
                var hub = new Vector2(0, -Min(96, r * .62f) * (1 - close));
                float wide = r * (1.52f + .33f * (1 - Out(since / .19f)) - close * .96f);
                var ring = new Vector2(wide, Min(wide * .74f, _floor * .67f - hub.Y));
                for (int i = 0; i < count; i++)
                {
                    float theta = (i % 2) * PI + (i / 2) * 2.36f + 6.4f * t;
                    float arrive = i == count - 1 && i > 1 ? Out(since / .185f) : 1;
                    var orbit = ring * (1 + .34f * (1 - arrive));
                    var tint = i % 2 == 0 ? Jade : Lilac;
                    float alpha = arrive * a;
                    Arc(hub, orbit, theta - .97f, theta, 10, tint, alpha);
                    Arc(hub, orbit * 1.06f, theta - 1.28f, theta - .15f, 3, Pearl, alpha * .91f);
                    Wisp(hub + Dir(theta) * orbit, theta + PI * .59f, 20 * alpha, alpha, tint);
                }
                break;
            case LingCue.Unbind:
                if (_source.LengthSquared() > 1)
                {
                    float reach = Out(t / .153f);
                    var bend = _source * .48f - new Vector2(0, 147);
                    float thread = (1 - Go(t, .15f, .58f)) * a;
                    Stroke(_source, bend, O, 28, Iris, thread, Go(t, .18f, .48f), reach);
                    Stroke(_source, bend, O, 10, Foam, thread, Go(t, .17f, .41f), reach);
                    Stroke(_source, bend + new Vector2(-34, -72), O, 6, Lilac, thread, Go(t, .21f, .46f), reach);
                }
                Prop(Part.Shade, O, 2.26f * r, 1 - Go(u, .17f, .64f));
                for (int i = 0; i < 3; i++)
                {
                    var from = new Vector2(-r * .51f, 28);
                    var control = from + new Vector2(89, -39 - 136 * i);
                    var to = new Vector2(135 + 50 * i, -188 + 81 * i);
                    float f = Out(Ramp(u, .096f * i, 1));
                    var pos = Bow(from, control, to, f);
                    Stroke(from, control, to, 32, Lilac, a, Go(f, .34f, 1), f);
                    Wisp(pos, (to - control).Lerp(control - from, 1 - f).Angle(), 29 * a, a, i == 1 ? Foam : Pearl);
                }
                break;
            case LingCue.Breath:
                for (int i = 0; i < 2; i++)
                {
                    float path = Go(u, .033f, .82f), side = i == 0 ? -1 : 1;
                    var from = new Vector2(159 * side, 122);
                    var mid = new Vector2(side * 178, -198);
                    var to = new Vector2(12, 47);
                    Stroke(from, mid, to, 34, Jade, a * .75f, Go(path, .57f, 1), path);
                    Stroke(from, mid, to, 13, Silk, a, Go(path, .45f, 1), path);
                    Wisp(Bow(from, mid, to, path), (mid - from).Lerp(to - mid, path).Angle(), 21, a, Foam);
                }
                Glow(new Vector2(8, 47), 158, Honey, Hump(Go(u, .47f, 1)));
                Prop(Part.Blossom, new Vector2(8, 47), 68 * Pop(Ramp(u, .44f, .8f)), a, -.41f + u * .65f);
                break;
            case LingCue.Talisman:
                float fall = Ease(t / .234f);
                var palm = _source.LengthSquared() > 1 ? _source : new Vector2(-69, -204);
                var apex = palm * .34f - new Vector2(0, 257);
                var seal = Bow(palm, apex, O, fall) + new Vector2(0, Sin(t * 10) * 9);
                Stroke(palm, apex, O, 19, Ember, a, Go(t, .12f, .41f), fall);
                Stroke(palm, apex, O, 8, Silk, a, Go(t, .14f, .39f), fall);
                for (int j = 0; j < 11; j++)
                {
                    float f = j / 11f;
                    Star(Bow(palm, apex, O, f), 21 * Hump(f), Silk, a * Hump(Ramp(t, .18f * f, .42f + .18f * f)), f * 2);
                }
                Glow(O, 1.74f * r, Ember, Go(t, .14f, .25f) * a, .7f);
                Prop(Part.Seal, seal, 110 * (.83f + fall * .3f), a, .94f * (1 - fall) - .28f);
                float spread = Out(Ramp(t, .207f, .619f));
                for (int i = 0; i < 2; i++)
                {
                    float radius = r * (.57f + i * .18f + spread * .72f);
                    Arc(O, new Vector2(radius, radius), 0, Tau, 6 - i * 3, Silk, spread * a, core: 1f);
                }
                Spray(O, t - .17f, .55f, 1.77f * r, Honey, 15);
                Wisp(new Vector2(41 + 61 * spread, 61 - 192 * spread), -1.34f, 23, spread * a, Foam);
                break;
            case LingCue.Refrain:
                if (_source.LengthSquared() > 1)
                {
                    var sway = _source * .52f + new Vector2(0, -72);
                    float flight = Out(t / .26f);
                    Stroke(_source, sway, O, 20, Jade, .52f * a, Go(t, .099f, .39f), flight);
                    Stroke(_source, sway, O, 6, Pearl, a, Go(t, .088f, .36f), flight);
                    Wisp(Bow(_source, sway, O, flight), (-sway).Angle(), 22, Hump(flight), Foam);
                }
                for (int i = 0; i < 2; i++)
                {
                    var origin = new Vector2(-r * 1.47f, 64 + i * 22);
                    var peak = new Vector2(24, -105 + i * 35);
                    var end = new Vector2(r * 1.65f, -68 + i * 41);
                    float f = Ramp(t, i * .088f, .56f + i * .135f);
                    float m = Out(f);
                    Stroke(origin, peak, end, 26 - i * 10, i == 0 ? Silk : Foam, a, Go(f, .16f, 1), m);
                    Wisp(Bow(origin, peak, end, m), -.26f, 23, Hump(Sqrt(f)), Foam);
                }
                Prop(Part.Cloud, foot - new Vector2(0, 54 * Out(u)), 2.1f * r, a * .71f, -.15f);
                Spray(O, t, .66f, r * 1.65f, Honey, 11, -1.13f, 2.51f, -52, true);
                break;
            case LingCue.Oblivion:
                float rise = Go(t, .02f, .84f);
                var pos2 = foot - new Vector2(0, 262 * rise);
                Glow(pos2, 178, Foam, a);
                for (int i = 0; i < 4; i++)
                {
                    float theta = t * 7 + i * 1.57f;
                    Arc(pos2, new Vector2(129 - 70 * rise, 62 - 35 * rise), theta - 2, theta, 19, Foam, a, theta * .33f);
                }
                Wisp(pos2, -1.53f + .3f * Sin(t * 6), 37, a, Pearl);
                Spray(foot, t, .92f, 170, Foam, 18, -PI * .48f, 1.7f, -136, true);
                break;
            case LingCue.Gather:
                float q = Out(t / .353f);
                Glow(O, r * 1.8f, Plum, a);
                for (int i = 0; i < 5; i++)
                {
                    float angle = i * Tau / 5 + q * 2.97f;
                    float radius = (1.82f - 1.7f * q) * r;
                    Arc(O, new Vector2(radius + 18, radius + 18), angle - 1.48f, angle, 18, Lilac, a);
                    Wisp(Dir(angle) * radius, angle + 2.8f, 21 * (1 - q), a, Foam);
                }
                Star(O, 139 * Hump(q), Pearl, a, -.81f);
                break;
        }
    }


    private void PaintFlight(float t)
    {
        var (duration, lift, color) = _cue switch
        {
            LingCue.Soul => (.51f, 276f, Foam),
            LingCue.Wraith => (.45f, 124f + 102 * _level, Lilac),
            LingCue.Ripple => (.36f, 118f, Jade),
            LingCue.Riposte => (.21f, -51f, Silk),
            LingCue.Vigor => (.45f, 168f, Honey),
            LingCue.Share => (.55f, 176f, Honey),
            LingCue.Mirror => (.23f, 64f, Sky),
            LingCue.Entrust => (.51f, 172f, Foam),
            _ => (.42f, 167f, Honey)
        };
        var start = _source;
        // A dish tossed back to the left travels at waist height until it clears the face.
        bool passBack = start.X > 0 && _cue is LingCue.Share or LingCue.Vigor or LingCue.Entrust;
        if (passBack) start.Y = Max(52, start.Y);
        var mid = start * .45f - new Vector2(0, passBack ? -86 : lift);
        float u = Sat(t / duration), v = Go(t, duration * .31f, duration + .185f);
        float a = 1 - Go(t, duration, _duration);
        var p = Bow(start, mid, O, u);
        var d = (mid - start).Lerp(-mid, u).Normalized();
        if (u > 0 && v < 1)
        {
            Stroke(start, mid, O, 38, _cue == LingCue.Wraith ? Plum : Pine, a * .63f, v, u, steps: 29);
            Stroke(start, mid, O, 21, color, a, v, u, steps: 29);
            Stroke(start, mid, O, 7, Pearl, a, v, u, steps: 29);
            var bend = new Vector2(39, -37);
            Stroke(start, mid + bend, O, 5, color, a, v * .92f, u, steps: 24);
            for (int i = 1; i <= 17; i++)
            {
                float f = t / duration - i * .029f;
                if (f is < 0 or > 1) continue;
                var pt = Bow(start, mid, O, f) + new Vector2(Sin(i * 7), Cos(i * 4.87f)) * (4 + i * 1.67f);
                Star(pt, (15 - i * .7f) * Hump(f), color, (1 - i * .044f) * a, i * .1f);
            }
        }
        float carry = 1 - Go(t, duration, duration + .124f);
        Glow(p, 82, color, carry);
        switch (_cue)
        {
            case LingCue.Share:
                Prop(Part.Rice, p, 88 * carry, carry, .14f * Sin(t * 15));
                if (_picture != null) Food(_picture, p - new Vector2(0, 27), 61, carry);
                break;
            case LingCue.Vigor:
                Prop(Part.Scroll, p, (91 + _level * 3) * carry, carry, -.55f + u * .85f);
                break;
            case LingCue.Reward:
                Prop(Part.Blossom, p, 86 * carry, carry, t * 7);
                break;
            case LingCue.Wraith:
                Prop(Part.Shade, p, 112 * carry, carry, d.Angle() + PI);
                Prop(Part.Curse, p + new Vector2(14, 23), 49 * carry, carry, t * 4);
                break;
            case LingCue.Mirror:
            case LingCue.Riposte:
                Spear(p - d * 156, p + d * 95, 23, Fade(color, carry));
                Spear(p - d * 144, p + d * 82, 11, Fade(White, carry));
                break;
            case LingCue.Ripple:
                Arc(p, new Vector2(74, 25), -2.79f, 2.79f, 8, Sky, carry, d.Angle());
                Wisp(p, d.Angle(), 24, carry, Foam);
                break;
            default:
                Wisp(p, d.Angle(), 31, carry, color);
                if (_cue == LingCue.Entrust)
                    Prop(Part.Blossom, p + new Vector2(11, -25), 47, carry, u * 4);
                break;
        }
        if (t < duration) return;
        float q = Ramp(t, duration, _duration), size = Out(q) * _radius;
        Glow(O, _radius * 1.27f, color, a);
        if (_cue is LingCue.Riposte or LingCue.Mirror)
            Slash(O, t - duration, -.57f, 1.51f * _radius, 31, -18, color, White, .29f);
        else
        {
            Arc(O, new Vector2(size * 1.22f, size * .69f), -.17f, 6f, 12, color, a, -.26f);
            Star(O, 87 * a, Pearl, a, .53f);
        }
        Spray(O, t - duration, _duration - duration, 146, color, 14, gravity: 33, petals: _cue is LingCue.Vigor or LingCue.Share or LingCue.Entrust);
    }
}
