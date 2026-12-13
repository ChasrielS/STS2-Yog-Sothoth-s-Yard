using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using YogSothothsYard.Scripts.Card.HaaLouLingDish;
using static System.MathF;

namespace YogSothothsYard.Scripts;

public partial class LingEffect
{
    internal static void Delicacy(Creature cook, CardModel dish, string path)
    {
        LingCue? cue = dish switch
        {
            YangWangXingKong => LingCue.Constellation,
            ZhangYuWanZi => LingCue.Octet,
            BaoZaiFan => LingCue.Claypot,
            ShengYan => LingCue.Brine,
            MaoXueWang => LingCue.RedBroth,
            KaiShuiBaiCai => LingCue.Lotus,
            ShenQianTangFen => LingCue.Depth,
            PenCai => LingCue.Pearls,
            MaLaHuoGuo => LingCue.Hotpot,
            MoYuBao => LingCue.Cuttlefish,
            HuoBaoYaoHua => LingCue.Sear,
            _ => null
        };
        if (!cue.HasValue || cook.GetVfxContainer() is not { } layer) return;
        float wait = 0;
        foreach (var child in layer.GetChildren())
        {
            if (child is not LingEffect other || other.IsQueuedForDeletion() || other._target != cook) continue;
            if (other._cue == cue && other._age < .36f) return;
            if (other._cue is LingCue.Plating or LingCue.Feast)
                wait = Max(wait, Min(.53f, other._duration - other._age - .29f));
            if (other._cue is >= LingCue.Constellation and <= LingCue.Sear)
            {
                // Nested recipes share a serving spot. Let the first plate finish rising,
                // then crossfade its garnish before the next portrait opens.
                other._duration = Min(other._duration, Max(0, other._age) + .76f);
                wait = Max(wait, Min(1.16f, other._duration - other._age - .17f));
            }
        }
        if (Show(cook, cue.Value, delay: wait) is { } fx)
            fx._picture = GD.Load<Texture2D>(path);
    }

    private void PaintDelicacy(float t)
    {
        float a = Go(t, -.03f, .13f) * (1 - Go(t, _duration - .42f, _duration));
        var p = new Vector2(244, -12);
        switch (_cue)
        {
            case LingCue.Constellation: Stargaze(p, t, a); break;
            case LingCue.Octet: Octet(p, t, a); break;
            case LingCue.Claypot:
            case LingCue.Sear:
            case LingCue.Hotpot: Sizzle(p, t, a); break;
            case LingCue.Brine: Brine(p, t, a); break;
            case LingCue.RedBroth: Boil(p, t, a); break;
            case LingCue.Lotus: Lotus(p, t, a); break;
            case LingCue.Depth: DeepSea(p, t, a); break;
            case LingCue.Pearls: TwinPearls(p, t, a); break;
            case LingCue.Cuttlefish: InkPot(p, t, a); break;
        }
    }

    private static readonly Vector2[] FishStars =
    [
        new(-133, 4), new(-61, -46), new(16, -39), new(121, 29),
        new(114, -73), new(28, 8), new(-49, 32), new(-133, 4)
    ];

    private void Stargaze(Vector2 p, float t, float a)
    {
        var night = p + new Vector2(1, -83 - 29 * Out(t / .86f));
        float grow = Out(t / .42f);
        Disc(night, new Vector2(247, 207) * grow, Fade(new Color("120d3c"), a), Fade(Plum, 0));
        Glow(night, 184, Iris, a * .52f, .48f, -.33f);
        for (int i = 0; i < 39; i++)
        {
            float size = 2 + Noise(i + 11) * 9;
            var star = night + Dir(2.4f * i - t * .12f) * new Vector2(219, 158) * Sqrt(Noise(5 * i)) * grow;
            Star(star, size * (.69f + .31f * Sin(t * 7 + i)), i % 3 == 0 ? Honey : Lilac, a, t * .52f);
        }
        for (int i = 0; i < FishStars.Length - 1; i++)
        {
            float u = Go(t, i * .072f, .23f + i * .072f);
            var from = night + FishStars[i] * grow;
            var to = night + FishStars[i + 1] * grow;
            var end = from.Lerp(to, u);
            Glow(from, 34, Sky, a * u);
            Star(from, (19 + 5 * Sin(t * 8 + i)) * u, Pearl, a, t + i * .31f);
            Stroke(from, from.Lerp(to, .49f), end, 3, Foam, a * u, core: 1);
        }
        Star(night - new Vector2(79, 6), 15, Honey, a, -.09f);
        var comet = new Vector2(154, -106);
        float pass = Go(t, .43f, 1.04f);
        var tip = night + comet * (1 - 2 * pass);
        Spear(tip, tip + comet * .87f, 10, Fade(Silk, a * Hump(pass)));
        Star(tip, 34 * Hump(pass), White, a, -.51f);
        var moon = p + new Vector2(0, 59 - 17 * grow);
        Food(_picture, moon, 109 * Pop(t / .42f), a, -.09f * Sin(t * 5));
        Arc(moon, new Vector2(121, 27) * grow, .05f, PI - .061f, 8, Lilac, a, -.16f);
    }

    private void Octet(Vector2 p, float t, float a)
    {
        float circle = Out(t / .33f);
        for (int i = 0; i < 8; i++)
        {
            float into = Go(t, .34f + i * .038f, .65f + i * .038f);
            float angle = i * Tau / 8 + t * 2.97f;
            var bowl = p + Dir(angle) * new Vector2(133, 122) * circle * (1 - into);
            float r = (1 - into) * circle;
            Arc(p, new Vector2(133, 122) * circle, angle - .61f, angle, 8 * r, Honey, a * (1 - into));
            Glow(bowl, 39 * r, Honey, a);
            Disc(bowl, Vector2.One * (24 * r), Fade(Honey, a), Fade(new Color("79211a"), a));
            for (int stripe = -1; stripe <= 1; stripe++)
            {
                var mid = bowl + new Vector2(stripe * 10 * r, 1);
                var d = new Vector2(4, 19) * r;
                Stroke(mid - d, mid + new Vector2(-10 * r, 4), mid + d, 6 * r, Silk, a, core: .72f);
            }
            Petal(bowl + new Vector2(7, -13), 9 * r, -.7f, Leaf, a);
        }
        Food(_picture, p, 133 * Pop((t - .14f) / .47f), a, .37f - .37f * circle);
        Spray(p, t - .63f, .47f, 155, Honey, 18, -1.61f, 4.16f, 41);
    }

    private void Sizzle(Vector2 p, float t, float a)
    {
        bool pot = _cue == LingCue.Hotpot;
        bool sear = _cue == LingCue.Sear;
        float lift = Pop(t / .31f);
        var hearth = p + new Vector2(0, 100);
        Flame(hearth, t, (pot ? 244 : 168) * lift, a, false);
        if (pot)
        {
            for (int i = 0; i < 3; i++)
            {
                float u = Ramp(t, i * .111f, .84f + i * .13f);
                var mid = p + new Vector2((i - 1) * 98, -129 - (i % 2) * 73) * Out(u);
                Stroke(p, mid - new Vector2(83, 6), mid, 14, Honey, a, u * u, Out(u));
                Prop(Part.Pepper, mid, 82 * Hump(u), a, i * 1.34f - u * 4);
                Star(mid + new Vector2(29, -16), 23 * Hump(u), Pearl, a, t);
            }
        }
        else if (sear)
        {
            for (int j = 0; j < 7; j++)
            {
                var d = Dir(-.04f - .49f * j);
                float burst = Hump(Go(t, .12f, .77f));
                Spear(p, p + d * (107 + Noise(j) * 104) * Out(t / .33f), 37 * burst, Fade(Ember, a));
                Spear(p, p + d * (88 + Noise(j) * 88) * Out(t / .33f), 15 * burst, Fade(Silk, a));
            }
        }
        else
        {
            Prop(Part.Lid, p - new Vector2(0, 41 + 136 * Go(t, .14f, .57f)), 176 * lift, a * (1 - Go(t, .31f, .72f)), -.34f * lift);
            Vapour(p, t, a, 1.16f);
            for (int i = 0; i < 22; i++)
            {
                float q = Ramp(t, i * .012f, .81f + i * .01f);
                var grain = p + new Vector2((Noise(i) - .5f) * 313, -198 * Noise(i + 13)) * Hump(q);
                Petal(grain, 11 * Hump(q), i + q * 4, Silk, a, .36f);
            }
        }
        float hop = Hump(t / .56f);
        var center = p + new Vector2(0, 27 - hop * (sear ? 68 : 32));
        if (sear) Prop(Part.Wok, hearth - new Vector2(0, 25), 196 * lift, a, -.63f * hop);
        Food(_picture, center, (pot ? 163 : 131) * lift, a, -.23f * hop);
        for (int i = 0; i < 2; i++)
        {
            float angle = t * 5 + i * PI;
            Arc(center, new Vector2(126, 43) * lift, angle - 2.6f, angle, 11, i == 0 ? Silk : Ember, a, -.23f);
        }
        Spray(hearth, t - .11f, .86f, 211, Honey, 24, -1.59f, 2.81f, -52);
    }

    private void Brine(Vector2 p, float t, float a)
    {
        float wave = Out(t / .46f);
        var splash = p + new Vector2(5, 62);
        for (int side = -1; side <= 1; side += 2)
        {
            var spray = splash + new Vector2(116 * side, -154) * wave;
            var bend = splash + new Vector2(193 * side, -21) * wave;
            Stroke(splash, bend, spray, 58, Blue, a);
            Stroke(splash, bend, spray, 29, Sky, a);
            Stroke(splash, bend + new Vector2(-12 * side, -7), spray, 11, White, a);
            Arc(spray - new Vector2(37 * side, 0), Vector2.One * (39 * wave), side == 1 ? 0 : PI,
                side == 1 ? -4.54f : 7.67f, 19, Foam, a);
            Spray(spray, t - .27f, .77f, 107, Sky, 12, -1.67f, 4.3f, 119);
        }
        Food(_picture, splash - new Vector2(0, 61 * Pop(t / .42f)), 147 * wave, a);
        Arc(splash, new Vector2(163, 37) * wave, 0, 3.13f, 15, Sky, a);
    }

    private void Boil(Vector2 p, float t, float a)
    {
        float rise = Pop(t / .34f);
        for (int i = 0; i < 8; i++)
        {
            float u = (t * 1.71f + Noise(i)) % 1;
            var bubble = p + new Vector2(247 * (Noise(i + 28) - .5f), -196 * u + 56);
            float r = (9 + Noise(i) * 23) * Hump(u);
            Disc(bubble, Vector2.One * r, Fade(Ember, a), Fade(new Color("991541"), a));
            Star(bubble - new Vector2(.37f, .27f) * r, r * .49f, Silk, a);
        }
        var soup = p + new Vector2(0, 25);
        Glow(soup, 176, Ember, a);
        for (int side = -1; side <= 1; side += 2)
        {
            var rim = soup + new Vector2(side * 119 * rise, 10);
            var shield = soup + new Vector2(side * 121 * rise, -96);
            Stroke(soup + new Vector2(0, 79), rim, shield, 41, Rose, a, core: .28f);
            Stroke(soup + new Vector2(0, 79), rim, shield, 9, Silk, a);
            Prop(Part.Pepper, shield, 68 * side * rise, a, side * .92f);
        }
        Food(_picture, soup, 137 * rise, a);
        Spray(soup, t - .25f, .74f, 185, Rose, 17, -1.59f, 3.22f, 65);
    }
    private void Lotus(Vector2 p, float t, float a)
    {
        float bloom = Go(t, .08f, .81f);
        var basePoint = p + new Vector2(0, 79);
        for (int i = 0; i < 3; i++)
        {
            float u = Ramp(t, .12f * i, .86f + .183f * i);
            var r = new Vector2(204, 38) * Out(u);
            Arc(basePoint, r, i + t, i + t + Tau - .05f, 9, i != 1 ? Sky : Lilac, Hump(u) * a, core: .32f);
        }
        Glow(basePoint - new Vector2(0, 71), 227, Lilac, a * bloom);
        for (int i = -4; i <= 4; i++)
        {
            float u = Out((t - Abs(i) * .046f) / .65f);
            var angle = -PI * .5f + i * (.037f + .268f * bloom);
            float spread = 86 * u;
            var middle = basePoint + Dir(angle) * ((115 - 7 * Abs(i)) * u);
            Stroke(basePoint, middle, middle * 2 - basePoint, spread, Iris, .85f * a);
            Stroke(basePoint, middle, middle * 2 - basePoint, spread * .87f, Lilac, a);
            Stroke(basePoint, middle + new Vector2(17 * u, 0), middle * 2 - basePoint, spread * .41f, Pearl, a);
            Star(middle * 2 - basePoint, 23 * Hump(u), Pearl, a, angle);
        }
        var flower = basePoint - new Vector2(0, 66 + bloom * 28);
        Food(_picture, flower, 119 * Pop((t - .15f) / .53f), a);
        Spray(flower, t - .33f, .97f, 211, Lilac, 23, -1.62f, 4.72f, -36, true);
    }

    private void DeepSea(Vector2 p, float t, float a)
    {
        float deep = Out(t / .42f);
        var pool = p + new Vector2(0, 65);
        for (int i = 0; i < 5; i++)
        {
            var at = pool - new Vector2(0, 32 * i * deep);
            float phase = t * 4.1f + i * .73f;
            var axes = new Vector2(142 - 11 * i, 31) * deep;
            Arc(at, axes, phase, phase + 4.8f, 24, Blue, a, -.17f);
            Arc(at, axes, phase, phase + 4.96f, 7, Foam, a, -.17f);
        }
        Bubbles(p, t, a);
        Food(_picture, p + new Vector2(0, 45 - 73 * deep), 129 * Pop(t / .43f), a);
        for (int i = -2; i <= 2; i++)
        {
            float lay = Pop((t - .189f - .08f * Abs(i)) / .32f);
            var plate = pool + new Vector2(44 * i, 18 - 8 * i * i) * lay;
            ScalePlate(plate, lay, -.35f * i, a);
        }
    }

    private void Bubbles(Vector2 p, float t, float a)
    {
        for (int i = 0; i < 16; i++)
        {
            float u = (Noise(i) + t * (.71f + Noise(i + 7) * .57f)) % 1;
            var at = p + new Vector2(291 * (Noise(i + 22) - .5f) + 14 * Sin(5 * t + i), 88 - u * 236);
            float r = (7 + 13 * Noise(i * 3)) * Hump(u);
            Disc(at, Vector2.One * r, Fade(Blue, a * .11f), Fade(Sky, a * .77f));
            Star(at - new Vector2(.27f, .44f) * r, r * .49f, Pearl, a);
        }
    }

    private void ScalePlate(Vector2 center, float size, float angle, float a)
    {
        var axes = Dir(angle) * (26 * size);
        var normal = Left(axes);
        Quad(center - axes, center - normal, center + axes, center + normal * 1.32f, Fade(Pine, a), Fade(Jade, a));
        Tri(center - axes, center - normal, center + axes * .61f, Fade(Sky, a));
        Spear(center - axes, center + normal * 1.32f, 7 * size, Fade(Pearl, a));
    }

    private void TwinPearls(Vector2 p, float t, float a)
    {
        var mid = p + new Vector2(0, 28);
        float draw = Out(t / .45f);
        for (int i = -1; i <= 1; i += 2)
        {
            var orbit = mid + new Vector2(i * 61 * draw, -46 * draw);
            Arc(orbit, new Vector2(84, 113) * draw, .27f + t * i, 5.89f + t * i, 15, Honey, a, .62f * i);
            for (int j = 0; j < 4; j++)
            {
                float q = Ramp(t - .064f * j, .05f, .74f);
                var end = mid + new Vector2(i * (153 - 33 * j), -37 - j * 44) * Out(q);
                float r = (27 - j * 2) * Pop(q / .54f);
                Glow(end, r * 1.81f, Honey, a * .66f);
                Disc(end, Vector2.One * r, Fade(Silk, a), Fade(new Color("943710"), a));
                Disc(end - new Vector2(.35f, .43f) * r, Vector2.One * r * .32f, Fade(Pearl, a), Fade(Honey, a));
                Star(end - new Vector2(.44f, .73f) * r, r * .73f, Pearl, a, -.33f);
            }
        }
        Food(_picture, mid, 146 * Pop(t / .28f), a);
        Spray(mid, t - .22f, .78f, 174, Silk, 21, -1.58f, 3.7f);
    }

    private void InkPot(Vector2 p, float t, float a)
    {
        var bowl = p + new Vector2(0, 56);
        float unfurl = Pop(t / .41f);
        Glow(bowl - new Vector2(0, 47), 176, Plum, a);
        Bubbles(p, t, a);
        for (int j = 0; j < 4; j++)
        {
            int side = j % 2 == 0 ? 1 : -1;
            float flex = Sin(t * 7 + j);
            float u = Out((t - j * .064f) / .58f);
            var bend = bowl + new Vector2(side * (j < 2 ? 178 : 233), j < 2 ? -81 : 34) * u;
            var tip = bowl + new Vector2((j < 2 ? 49 : 137) * side + flex * 29, j < 2 ? -204 : -109) * u;
            Stroke(bowl, bend, tip, 47, Plum, a, 0, u, .33f);
            Stroke(bowl, bend, tip, 38, new Color("b13468"), a, 0, u, .29f);
            var lip = tip - new Vector2(23 * side * u, 0);
            if (u > .88f) Arc(lip, Vector2.One * 23 * u, side == 1 ? 0 : PI, side == 1 ? -4.31f : 7.45f,
                12, Rose, a * Go(u, .88f, 1), core: .46f);
            for (int i = 0; i < 6; i++)
            {
                float v = .31f + i * .112f;
                var sucker = Bow(bowl, bend, tip, v) - new Vector2(side * 7, 0);
                float r = 8 - i * .73f;
                if (v < u) Disc(sucker, Vector2.One * r, Fade(Pearl, a), Fade(Rose, a));
            }
        }
        Food(_picture, bowl, 139 * unfurl, a, -.09f * Sin(8 * t));
        Spray(bowl, t - .15f, 1.07f, 221, Lilac, 21, -1.7f, 3.77f, 66, true);
    }
}
