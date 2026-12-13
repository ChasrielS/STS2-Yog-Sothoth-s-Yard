using Godot;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Creatures;
using YogSothothsYard.Scripts.Cooking;
using static System.MathF;

namespace YogSothothsYard.Scripts;

public partial class LingEffect
{
    // Results contains only resolved strikes when the native hit node is requested.
    internal static Node2D? CardHit(HaaLouLingCard card, AttackCommand command, Creature target) => card switch
    {
        DaLie => Hit(target, LingCue.Hunt),
        ChenReChuShou => Hit(target, LingCue.HotSteel, card.WantsConditionalHighlight ? 1 : 0),
        ChengXuErRu => Hit(target, LingCue.Breach, stroke: command.Results.Count()),
        JieZhouChuDao => Hit(target, LingCue.Borrow),
        LianHuanZhan => Hit(target, LingCue.CrossCut, HaaLouLingCombatRules.KnifeForCard(card), command.Results.Count()),
        DaoFengZhengSheng => Hit(target, LingCue.Flourish, HaaLouLingCombatRules.KnifeForCard(card)),
        GuoQiShiZu => Hit(target, LingCue.WokToss, HaaLouLingCookingService.GetState(card.Owner).Slots.Count),
        _ => Hit(target, LingCue.Strike)
    };

    private static readonly Color Leaf = new("9ade5b");

    private void PaintEdge(float t)
    {
        float a = 1 - Go(t, _duration * .44f, _duration);
        float r = 76 + _radius * .59f;
        var low = new Vector2(0, _floor - 28);
        switch (_cue)
        {
            case LingCue.Hunt:
                Hunt(t, a, r, low);
                break;
            case LingCue.HotSteel:
                bool hot = _level > 0;
                var hit = new Vector2(0, Math.Min(28, _floor * .35f));
                Vapour(hit, t + .1f, a, hot ? 1.15f : .72f);
                if (hot) Flame(hit, t, r, 1 - Go(t, .12f, .38f), false);
                Slash(O, t, -.56f, r * 1.15f, hot ? 27 : 17, r * .38f, Ember, Silk);
                Spray(O, t, .47f, r * 1.46f, hot ? Honey : Ember, hot ? 25 : 12, -.82f, 2.6f, 64);
                break;
            case LingCue.Breach:
                Breach(t, a, r);
                break;
            case LingCue.Borrow:
                float unfold = Out(t / .16f);
                for (int side = -1; side <= 1; side += 2)
                {
                    var curl = new Vector2(side * r * .7f * unfold, -t * 60);
                    var tip = curl + new Vector2(side * r * .46f, -r * .59f);
                    Stroke(O, curl + new Vector2(0, r * .73f), tip, 34 * a, Plum, a, Go(t, .22f, .64f), unfold);
                    Stroke(O, curl + new Vector2(0, r * .7f), tip, 7 * a, Lilac, a, Go(t, .18f, .55f), unfold);
                }
                Split(Part.Curse, O, 108, t);
                Slash(O, t, 1.48f, r * 1.18f, 24, 15, Iris, Lilac, .42f);
                Spray(O, t, .6f, r * 1.33f, Lilac, 17, -1.48f, 4, 78, true);
                break;
            case LingCue.CrossCut:
                bool back = _stroke % 2 == 1;
                Color edge = _level > 0 ? Honey : Jade;
                if (back)
                {
                    var crossing = Dir(.75f) * r;
                    var end = crossing * Min(1, (_floor - 4) / crossing.Y);
                    Glow(O, r, edge, a, .31f, .75f);
                    Spear(-crossing, end, a * 10, Fade(Silk, a));
                    Arc(new Vector2(0, Min(0, _floor - r * .94f)), Vector2.One * r * (.28f + .63f * Out(t / .32f)), .04f, 5.87f, 11 * a, edge, a, -t * 6);
                }
                Slash(O, t, back ? -.75f : .75f, 1.14f * r, back ? 24 : 17, back ? 24 : -24, edge, Pearl);
                Spray(O, t, .43f, r * 1.25f, edge, 13, back ? -.68f : .64f, 2);
                break;
            case LingCue.Flourish:
                Flourish(t, a, r);
                break;
            case LingCue.WokToss:
                WokToss(t, a, r, low);
                break;
            case LingCue.Surge:
                Surge(t, a, r, low);
                break;
        }
    }

    private void Hunt(float t, float a, float r, Vector2 low)
    {
        float catchUp = Out(t / .131f), scatter = Go(t, .09f, .69f);
        for (int side = -1; side <= 1; side += 2)
        {
            var p = low + new Vector2(side * r * (.5f + .58f * scatter), -35 - 26 * catchUp);
            Prop(Part.Bamboo, p, -side * r * .86f, a * .93f, side * (-.3f + scatter * .93f));
        }
        // A closing trail of paw prints with a split, four-point sight.
        for (int i = 0; i < 3; i++)
        {
            float kick = Pop((t - i * .054f) / .103f);
            var track = low + new Vector2((i - 2.9f) * 46, -3 - i * 11 + (i % 2) * 24);
            var pad = new Vector2(10, 7) * kick;
            Disc(track, pad, Fade(Silk, a), Fade(Honey, a), .43f);
            for (int j = 0; j < 3; j++)
                Disc(track + Dir(-1.29f + j * .85f) * (13 * kick), pad * .54f, Fade(Pearl, a), Fade(Leaf, a));
        }
        float focus = (1.02f - .55f * catchUp + .35f * scatter) * r;
        float ring = 1 - Go(t, .16f, .43f);
        for (int i = 0; i < 4; i++)
        {
            float angle = i * PI * .5f;
            var ray = Dir(angle);
            Arc(O, Vector2.One * focus, angle + .15f, angle + 1.42f, 5, Leaf, ring, core: .68f);
            Spear(ray * (focus - 18), ray * (focus + 22), 10, Fade(Silk, ring));
        }
        Slash(O, t, -.31f, r * 1.17f, 17, 28, Pine, Leaf);
        Spray(O, t, .59f, r * 1.45f, Leaf, 22, -1.23f, 4.45f, 116, true);
    }

    private void Breach(float t, float a, float r)
    {
        bool opened = _stroke > 0;
        float split = Out(t / .36f);
        for (int side = -1; side <= 1; side += 2)
        {
            var d = new Vector2(1, -.23f) * (side * split * r * (opened ? .75f : .31f));
            d.Y += Min(0, _floor - .84f * r);
            Prop(Part.Shade, d, side * r * .99f, a * .79f, side * split * .54f);
            float angle = side == 1 ? 0 : PI;
            var axes = new Vector2(r * .52f, r * .72f);
            Arc(d, axes, angle - 1.18f, angle + 1.22f, 22, Plum, a, t * side);
            Arc(d, axes, angle - 1.36f, angle + 1.34f, 6, Lilac, a, t * side);
        }
        if (!opened)
            Slash(O, t, 1.22f, r, 16, -12, Iris, Sky);
        else
        {
            float flash = 1 - Go(t, .07f, .33f);
            var point = Dir(-.23f) * r * 1.62f;
            Glow(O, r * 1.88f, Honey, flash, .29f, -.23f);
            Spear(-point, point, 53 * flash, Fade(Honey, flash), .62f);
            Spear(-point, point, 24 * flash, Fade(White, flash), .69f);
            Star(O, r * .92f * flash, White, flash, 1.32f, .37f);
            Spray(O, t, .45f, r * 1.46f, Honey, 24, -.23f, 2.76f);
        }
    }

    private void Flourish(float t, float a, float r)
    {
        int waves = Math.Min(_level, 5);
        for (int i = 0; i <= waves; i++)
        {
            float local = t - .033f * i;
            if (local < 0) break;
            float spin = Out(local / .47f), fade = a * (1 - Go(local, .196f, .53f));
            float angle = -1.41f + .37f * i + spin * .41f;
            var pivot = Dir(angle + PI) * (r * .54f);
            pivot.Y += Min(0, _floor - r * 1.19f);
            var rad = new Vector2(.88f + .58f * spin, .66f + .08f * i) * r;
            Arc(pivot, rad, -1.74f, -1.04f + 2.08f * spin, 24 * fade, Pine, fade, angle);
            Arc(pivot, rad, -1.54f, -1.04f + 2.18f * spin, 8 * fade, Foam, fade, angle);
            Star(pivot + Dir(angle) * rad.X, 22 * fade, White, fade, angle + 1.2f);
        }
        Slash(O, t, -.62f, r * 1.29f, 22 + waves * 2, r * .58f, Jade, Pearl, .38f);
        Spray(O, t, .59f, r * 1.52f, Foam, 14 + waves * 3, -1.53f, 3.24f, 83, true);
    }

    private void WokToss(float t, float a, float r, Vector2 low)
    {
        float lob = Ramp(t, .018f, .76f), up = Hump(lob);
        float flip = Hump(t / .42f);
        int load = Math.Min(_level, 4);
        var handle = low + new Vector2(22 - 45 * flip, -.39f * r - 34 * flip - 18 * lob);
        var coal = low - new Vector2(0, 3);
        Flame(coal, t, r * (1.23f + .17f * load), a, false);
        var lip = new Vector2(.89f, .58f) * r;
        float sweep = .66f * flip - .36f;
        Arc(handle, lip, 3.15f, -.61f, 19 * a, Ember, a, sweep);
        Arc(handle, lip, 3.45f, -.34f, 8 * a, Silk, a, sweep);
        for (int i = 0; i < load + 3; i++)
        {
            float lane = (i + .5f) * 2 / (load + 3) - 1;
            var to = new Vector2(lane * r * 1.33f, -r * (1.12f + Noise(i) * .74f));
            var p = handle + new Vector2(to.X * up, to.Y * up);
            Prop(Garnish(i), p, 48 + Noise(i) * 20, a, lane * (up + 4 * lob));
        }
        Prop(Part.Wok, handle, r * (1.08f + .24f * Pop(t / .2f)), a, .47f - flip * .93f);
        Slash(O, t, -1.09f, r * 1.1f, 29, r * .67f, Ember, Honey, .35f);
        Spray(low, t, .73f, r * 2.37f, Honey, 28, -1.56f, 2.37f, 115);
    }

    private static Part Garnish(int i) => (i % 4) switch
    {
        0 => Part.Pepper, 1 => Part.Cabbage, 2 => Part.Shoot, _ => Part.StrangeMeat
    };

    private void Surge(float t, float a, float r, Vector2 low)
    {
        int force = Math.Min(_level, 5);
        float spread = Out(t / .41f), flash = 1 - Go(t, .09f, .37f);
        var center = new Vector2(0, Min(_floor - 37, 46));
        var ring = new Vector2(1, .17f) * r * (.35f + spread * .77f);
        Arc(low, ring, .13f, 6.27f, 15 * a, Jade, a, core: .23f);
        Glow(center, r * 1.5f, Pine, a);
        for (int side = -1; side <= 1; side += 2)
        {
            var gust = low + new Vector2(side * r * spread * .71f, -11 - t * 71);
            Prop(Part.Cloud, gust, side * r * (.57f + t * .64f), spread * a * .84f, -side * .31f);
        }
        for (int i = 0; i < force + 3; i++)
        {
            float lane = 2 * (i + .5f) / (force + 3) - 1;
            var dir = Dir(-1.23f + lane * 1.08f);
            float reach = r * (.48f + spread) * (1 + force * .05f) * (.61f + Noise(i + (int)Position.X) * .54f);
            var bend = center + Dir(-1.72f + lane * .81f) * (reach * .61f);
            var tip = center + dir * reach;
            float sink = Go(t, .14f + Noise(i) * .042f, .62f);
            Stroke(center, bend, tip, 38 * a, Pine, a, sink);
            Stroke(center, bend, tip, 21 * a, i % 2 == 0 ? Foam : Honey, a, sink);
            Stroke(center, bend, tip, 12 * flash, White, flash, sink);
            Star(tip, a * 13, Pearl, a, dir.Angle());
        }
        Slash(center, t, -.08f, r * 1.08f, 24, 35, Honey, Silk);
        Spray(center, t, .61f, r * 1.63f, Foam, 12 + force * 2, -1.3f, 2.8f);
    }
}
