using Godot;
using static System.MathF;

namespace YogSothothsYard.Scripts;

public partial class LingEffect
{
    private void PaintSeal(float t)
    {
        float a = 1 - Go(t, _duration - .34f, _duration);
        t -= _pulse;
        var p = new Vector2(181, 25);
        switch (_cue)
        {
            case LingCue.Burden:
            {
                float drop = Pop(t / .35f), tie = Go(t, .17f, .43f);
                var load = p + new Vector2(-17, -74 + 112 * drop);
                Glow(load, 122, Iris, a);
                Prop(Part.Bundle, load, 142 * Pop(t / .17f), a, .39f * (1 - drop));
                var strip = load + new Vector2(26 + 103 * (1 - tie), 9 - 32 * (1 - tie));
                Prop(Part.Curse, strip, 64 * Out(t / .22f), a, -.27f + 1.13f * (1 - tie));
                Arc(load, new Vector2(85, 38), -1.41f, -1.39f + tie * 5.62f, 9, Lilac, a, -.35f);
                Spray(strip, t - .28f, .45f, 116, Lilac, 14, -.91f, 2.5f, 70);
                break;
            }
            case LingCue.Cleanse:
            {
                float part = Go(t, .109f, .46f);
                var center = p + new Vector2(0, -16);
                Glow(center, 117, Lilac, a);
                Split(Part.Curse, center, 127, t);
                for (int side = -1; side <= 1; side += 2)
                {
                    var end = center + new Vector2(side * (89 + 67 * part), 55 - part * 84);
                    var torn = center + new Vector2(side * 77 * part, -37 * Hump(t / .56f));
                    var bend = center + new Vector2(side * 84, 101 - 38 * part);
                    Stroke(torn, bend, end, 19, Pine, a);
                    Stroke(torn, bend, end, 9, Foam, a);
                }
                Star(center, 86 * Hump(Go(t, .031f, .46f)), Pearl, a, 1.53f, .51f);
                Spray(center, t - .122f, .65f, 165, Foam, 14 + 5 * _level, -1.5f, 4.8f, 67, true);
                break;
            }
            case LingCue.CastOff:
            {
                float fall = Ramp(t, 0, .44f), bounce = Hump(Go(t, .44f, .74f));
                var bag = p + new Vector2(-76 + 103 * Out(t / .55f), 54 - Hump(fall) * 114 - 28 * bounce);
                float hit = Hump(Go(t, .36f, .57f));
                Prop(Part.Bundle, bag, (125 + hit * 23) * Pop(t / .18f), a, 1.33f * (fall - .65f) - bounce * .38f, 1 - .34f * hit);
                var floor = p + new Vector2(27, 109);
                for (int side = -1; side <= 1; side += 2)
                {
                    float loose = Out((t - .357f) / .41f);
                    var end = floor + new Vector2(side * loose * 126, -12 - loose * 131);
                    var control = floor + new Vector2(101 * side, -21);
                    Stroke(bag, control, end, 14, Honey, loose * a, Go(t, .51f, .86f));
                    Prop(Part.Cloud, floor + new Vector2(side * 94 * loose, -22), 115 * loose * side, a, -.27f * side);
                }
                Spray(floor, t - .381f, .48f, 135, Silk, 15, -1.58f, 3.31f);
                break;
            }
            case LingCue.HexWall:
            case LingCue.HexBlock:
                HexWall(p, t, a);
                break;
            case LingCue.Lure:
            case LingCue.PullCard:
                DrawWithCurse(p, t, a);
                break;
            case LingCue.Chest:
            case LingCue.Keep:
                TuckAway(p, t, a);
                break;
            case LingCue.Twin:
            case LingCue.DoubleSoul:
                SoulPair(p, t, a);
                break;
            case LingCue.Origin:
                ReturnToSource(p, t, a);
                break;
        }
    }

    private void HexWall(Vector2 p, float t, float a)
    {
        bool quick = _cue == LingCue.HexBlock;
        float size = quick ? .67f : 1;
        p = quick ? new Vector2(-126, 35) : p + new Vector2(46, 0);
        float bash = quick ? .14f : .42f;
        float kick = Hump(Go(t, bash - .11f, bash + .17f));
        int layers = quick ? Math.Min(2, _level - 1) : 2;
        for (int i = -layers; i <= layers; i++)
        {
            float fan = Pop((t - Abs(i) * .036f) / (quick ? .15f : .29f));
            var tag = p + new Vector2((i * 44 * fan - kick * 18) * size, (Abs(i) * 15 - 16) * size);
            Prop(Part.Curse, tag, 101 * fan * size, a, i * .18f);
        }
        if (!quick)
        {
            var bolt = p + new Vector2(212 * (1 - Go(t, .07f, bash)), 138 * (1 - Go(t, .07f, bash)) - 17);
            Wisp(bolt, -2.47f, 29, a * (1 - Go(t, bash, bash + .09f)), Lilac);
        }
        Glow(p, 155 * kick, Lilac, a);
        Star(p, 95 * kick, Silk, a, .91f);
        Spray(p, t - bash, quick ? .38f : .7f, 173 * size, Lilac, 18, -.31f, 3.35f);
    }

    private void DrawWithCurse(Vector2 p, float t, float a)
    {
        bool quick = _cue == LingCue.PullCard;
        if (quick) p = new Vector2(-131, 31);
        float lift = Go(t, .082f, quick ? .25f : .46f);
        var paper = p + new Vector2(62 * lift, 56 - 131 * lift);
        if (!quick) Prop(Part.Ledger, p + new Vector2(0, 64), 161 * Pop(t / .19f), a);
        for (int i = 0; i < Math.Clamp(_level, 1, 3); i++)
        {
            float u = Go(t, .11f + i * .052f, quick ? .45f : .72f);
            var pos = p + new Vector2(u * (6 - 42 * i), 56 - 86 * u + i * 12);
            var mid = p + new Vector2(-11 + 28 * Sin(t * 9), -18);
            Stroke(pos, mid, paper, 12, Iris, a, core: .44f);
            Stroke(pos, mid, paper, 4, Lilac, a, core: .44f);
            Prop(Part.GuardCard, pos, 68 * u, a, -.27f * (i + 1));
        }
        Prop(Part.Curse, paper, (quick ? 64 : 86) * Pop(t / .21f), a, lift * .47f);
        Star(paper - new Vector2(30, 41), 31 * Hump(t / .73f), Pearl, a, t);
    }

    private void TuckAway(Vector2 p, float t, float a)
    {
        bool quick = _cue == LingCue.Keep;
        float u = Go(t, quick ? .08f : .29f, quick ? .37f : .79f);
        float scale = quick ? .67f : 1;
        var chest = p + new Vector2(0, 39 + Hump(u) * 11);
        Glow(chest, 128 * scale, Honey, a);
        Prop(Part.Chest, chest, 173 * scale * Pop(t / .22f), a, -.18f * Hump(t / .4f));
        for (int i = 0; i < Math.Clamp(_level, 1, 3); i++)
        {
            var from = p + new Vector2(71 - i * 52, -108 - i * 21) * scale;
            var slide = Bow(from, p - new Vector2(86, 123), chest, u);
            Prop(Part.GuardCard, slide, (81 - u * 41) * scale * Pop(t / .15f), (1 - Go(u, .76f, 1)) * a, .3f - u * .77f);
        }
        Spray(chest, t - (quick ? .266f : .62f), .52f, 152 * scale, Honey, 15, -1.52f, 2.4f);
        Star(chest + new Vector2(6, 19) * scale, 44 * Hump(u), Pearl, a, -.36f);
    }

    private void SoulPair(Vector2 p, float t, float a)
    {
        bool quick = _cue == LingCue.DoubleSoul;
        if (quick) p = new Vector2(-101, 23);
        var center = p + new Vector2(0, 43);
        if (!quick) Prop(Part.Ledger, center, 184 * Pop(t / .31f), a, -.086f);
        for (int side = -1; side <= 1; side += 2)
        {
            float q = Ramp(t, quick ? .01f : .153f, quick ? .52f : .98f);
            var fork = new Vector2(side * 77, -142);
            var end = center + fork * Out(q) * (quick ? .67f : 1f);
            var wake = center + new Vector2(-side * 73 * Hump(q), -90 * q);
            Stroke(center, wake, end, 29 * q, side > 0 ? Jade : Lilac, a * .79f, Go(q, .52f, 1));
            Wisp(end, -.5f * PI + side * (.5f + .49f * Sin(q * 5)), (quick ? 20 : 35) * Pop(q * 2.8f), a, side > 0 ? Sky : Lilac);
            Star(end - new Vector2(side * 18, 18), 23 * Hump(q), White, a, t);
        }
    }

    private void ReturnToSource(Vector2 p, float t, float a)
    {
        float open = Pop(t / .37f), release = Go(t, .28f, .91f);
        var pool = p + new Vector2(39, 56);
        for (int side = -1; side <= 1; side += 2)
        {
            var c = pool + new Vector2(75 * side * open, -22 * Sin(t * 5));
            Prop(Part.Cloud, c, side * 182 * open, a, -.16f * side, tint: Lilac);
            var point = pool + new Vector2(side * 113, -116 * release);
            var bend = c - new Vector2(side * 55, 107 + 41 * release);
            Stroke(pool, bend, point, 20 * open, Iris, a, release, open);
        }
        Arc(pool, new Vector2(143, 37) * open, -2.7f + t, 3.26f + t, 11, Lilac, a);
        var pearl = pool + new Vector2(-61 * release + 51 * Sin(t * 8) * Hump(release), -199 * release - 16);
        Stroke(pool, pool + new Vector2(111, -120), pearl, 33 * open, Sky, a * (1 - release * .72f));
        Wisp(pearl, -1.9f - .74f * release, (27 + release * 22) * open, a, Foam);
        for (int i = 0; i < 7; i++)
        {
            float th = Tau * i / 7 + t * 1.26f;
            var ember = pool + Dir(th) * new Vector2(118, 49) * open;
            Star(ember.Lerp(pearl, release), 16 * open, White, a, th);
        }
        Spray(pearl, t - .5f, .55f, 128, Foam, 19, -1.65f, 4.5f, 57, true);
    }
}
