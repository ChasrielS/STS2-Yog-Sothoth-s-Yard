using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using static System.MathF;

namespace YogSothothsYard.Scripts;

public partial class LingEffect
{
    // A repeated block during a single cast tightens the same knot. Keep the native
    // block numbers and timings even when all three grants resolve in one frame.
    internal static void Guard(Creature owner, HaaLouLingCard card)
    {
        switch (card)
        {
            case JiaDao: Show(owner, LingCue.Parry); break;
            case WenZhuZhenJiao: Show(owner, LingCue.Footing, HaaLouLingCombatRules.KnifeForCard(card)); break;
            case HuHaoCaiPu: Show(owner, LingCue.ProtectBook); break;
            case FuZhou: Show(owner, LingCue.Burden); break;
            case XiJinWeiQun: Pulse(owner, LingCue.Sash); break;
            case LianMianBuJue: Show(owner, LingCue.Undertow, HaaLouLingCombatRules.KnifeForCard(card)); break;
        }
    }

    internal static void Empower(PowerModel power, HaaLouLingCard card)
    {
        LingCue? cue = (card, power) switch
        {
            (DaoFaJingJin, DaoFaJingJinPower) => LingCue.Carve,
            (WenXiDaoFa, WenXiDaoFaPower) => LingCue.Practice,
            (ZhenBenShi, StrengthPower) => LingCue.Stone,
            (GangRouBingJi, GangRouBingJiPower) => LingCue.Balance,
            (ZhouZhang, ZhouZhangPower) => LingCue.HexWall,
            (YiZhouWeiYin, YiZhouWeiYinPower) => LingCue.Lure,
            (YaXiangDi, YaXiangDiPower) => LingCue.Chest,
            (GuiYuanJue, GuiYuanJuePower) => LingCue.Twin,
            (GuiYuBenChu, GuiYuBenChuPower) => LingCue.Origin,
            (CaiLan, CaiLanPower) => LingCue.Refill,
            (TianZao, TianZaoBasePower) => LingCue.Hearth,
            (GuoWanPiaoPen, GuoWanPiaoPenPower) => LingCue.Cookware,
            (WuMiZhiChui, MianFeiPengRenPower) => LingCue.Plenty,
            (ShunShouTianHuo, ShunShouTianHuoPower) => LingCue.Kindle,
            _ => null
        };
        if (cue.HasValue) Show(power.Owner, cue.Value, power.Amount);
    }

    private void PaintStance(float t)
    {
        float a = 1 - Go(t, _duration - .32f, _duration);
        var spot = new Vector2(160, 31);
        var ground = new Vector2(0, _floor - 38);
        switch (_cue)
        {
            case LingCue.Parry:
                // Meet the outstretched blade below the played card, even in the front co-op slot.
                var stop = new Vector2(181, _floor - 69);
                float recoil = Go(t, .123f, .51f);
                var shade = stop + new Vector2(103 - Out(t / .12f) * 79 + recoil * 117, -14 - recoil * 83);
                Prop(Part.Shade, shade, -118, a * (1 - Go(t, .12f, .48f)), -.61f + t);
                Arc(stop, new Vector2(98, 39) * Pop(t / .21f), 2.81f, 6.34f, 11, Silk, a, -.22f);
                Star(stop, 71 * Hump(t / .33f), White, a, -.28f);
                Spray(stop, t - .076f, .44f, 125, Honey, 15, -.89f, 2.65f);
                break;
            case LingCue.Footing:
                float step = Out(t / .36f);
                for (int side = -1; side <= 1; side += 2)
                {
                    var dust = ground + new Vector2(side * (47 + step * 109), -13 - 23 * step);
                    Prop(Part.Cloud, dust, side * 147 * step, a * .87f, -side * .28f);
                }
                var oval = new Vector2(173, 35) * step;
                Arc(ground, oval, -.57f + t, 5.53f + t, 11, Silk, a, core: .32f);
                if (_level > 0)
                {
                    Arc(ground, new Vector2(231, 33) * Out((t - .12f) / .46f), -2.82f, 2.85f, 15, Foam, a, core: .18f);
                    for (int i = 0; i < 7; i++)
                    {
                        var hit = ground + new Vector2((i - 3) * 45, 8 * Cos(i));
                        Spear(hit, hit + new Vector2((i - 3) * 9, -(50 + Noise(i) * 63) * step), 15 * a, Fade(Silk, a));
                    }
                }
                Spray(ground, t, .61f, 163, _level > 0 ? Jade : Silk, 19, -1.56f, 3, 56);
                break;
            case LingCue.ProtectBook:
                float shut = Out(t / .21f), grab = Go(t, .23f, .62f);
                var book = spot + new Vector2(44 - grab * 91, -66 * shut + 53);
                Glow(book, 134, Sky, a * .74f);
                Prop(Part.Ledger, book, 133, a * (1 - shut), -.14f, 1 - shut * .79f);
                Prop(Part.Cookbook, book, 101 * Pop(t / .26f), a * shut, -.23f + .36f * grab);
                Arc(book, new Vector2(91, 121), -1.54f, 1.31f, 23 * grab, Blue, a * .7f);
                Arc(book, new Vector2(95, 124), -1.37f, 1.38f, 7 * grab, Sky, a);
                Star(book + new Vector2(86, 23), 35 * Hump(Go(t, .14f, .68f)), Silk, a, .14f);
                break;
            case LingCue.ProtectStove:
                float brace = Pop(t / .193f);
                var stove = new Vector2(142, _floor - 81);
                Flame(stove, t, 116, a, false);
                Prop(Part.Stove, stove, 122 * Pop(t / .29f), a);
                var board = stove + new Vector2(81, -27);
                float bang = Hump(Go(t, .169f, .376f));
                var coal = board + new Vector2(13 + 119 * (1 - Out(t / .22f)) + 77 * Go(t, .19f, .67f), -13 - 97 * Hump(t / .81f) * (1 - bang));
                Prop(Part.Board, board, 144 * brace, a, 2.43f - brace * .68f - bang * .15f);
                Glow(coal, 43, Ember, a);
                Petal(coal, 18, .36f - t * 6, Ember, a, .71f);
                Spray(board, t - .16f, .59f, 135, Honey, 19, -1, 3.24f);
                StoreFood(stove - new Vector2(0, 91), t - _pulse, a);
                break;
            case LingCue.Sash:
                TieSash(spot, t, a);
                break;
            case LingCue.Undertow:
                Undertow(ground, t, a);
                break;
            case LingCue.Focus:
                var wrist = new Vector2(128, 52);
                float held = Go(t, .083f, .37f);
                for (int i = 0; i < Math.Clamp(_level + 3, 5, 10); i++)
                {
                    float u = Ramp(t, i * .019f, .48f + i * .016f);
                    var from = wrist + new Vector2(228 * (Noise(i) - .5f), (i % 2 == 0 ? -1 : 1) * (61 + Noise(i + 11) * 46));
                    var bend = from + new Vector2(136, 0);
                    var tip = wrist + new Vector2(159, 4);
                    Stroke(from, bend, tip, 13 * Hump(u), i % 2 == 0 ? Foam : Jade, a, u * u, Out(u));
                    Star(Bow(from, bend, tip, u), 11 * Hump(u), Pearl, a);
                }
                Glow(wrist + new Vector2(103, 0), 176, Jade, a * held, .29f);
                Star(wrist + new Vector2(152, -8), 67 * Hump(Go(t, .22f, .68f)), Silk, a, -.12f, .44f);
                break;
            case LingCue.Carve: Carve(spot, t, a); break;
            case LingCue.Stone: Stone(spot, t, a); break;
            case LingCue.Balance:
            case LingCue.BalanceSpark: Balance(spot, t, a); break;
            case LingCue.Practice:
                var page = spot + new Vector2(18, 38 - 31 * Out(t / .36f));
                Prop(Part.Ledger, page, 156 * Pop(t / .28f), a, -.12f);
                float unroll = Go(t, .16f, .64f);
                for (int i = 0; i < 3; i++)
                {
                    var ink = page + new Vector2((i - 1) * 39, -72 * unroll);
                    Blade(ink, -1.91f + .41f * i, 98 * unroll, a * (i == 1 ? 1 : .64f), Foam, -unroll);
                }
                Spray(page, t - .26f, .7f, 165, Jade, 12, -1.6f, 2.38f, 22, true);
                break;
        }
    }
    private void TieSash(Vector2 at, float t, float a)
    {
        float pull = Go(t, .084f, .39f);
        var knot = at + new Vector2(9, 32 - 15 * pull);
        Prop(Part.Apron, knot, 136 * Pop(t / .24f), a, -.19f * (1 - pull));
        for (int side = -1; side <= 1; side += 2)
        {
            var bow = knot + new Vector2(side * 71, -82 + pull * 91);
            var tip = knot + new Vector2(side * (62 + pull * 51), 68 - pull * (side < 0 ? 58 : 107) + 11 * Sin(10 * t + side));
            Stroke(knot, bow, tip, 24, Pine, a, core: .61f);
            Stroke(knot, bow, tip, 17, Pearl, a, core: .58f);
        }
        Glow(knot, 77, Silk, a * Hump(t / .72f));
        for (int i = 0; i < _level; i++)
        {
            float u = Ramp(t - _pulse, .053f + .102f * i, .63f + .126f * i);
            var c = knot + new Vector2(9 + 24 * i + u * 46, 4);
            Arc(c, new Vector2(81, 113) * Out(u / .67f), -1.55f, 1.32f, 15, i == 0 ? Foam : Honey, Hump(u) * a);
            Star(c + new Vector2(74, -9), 25 * Hump(u), White, a, t * 2.7f);
        }
    }

    private void Undertow(Vector2 low, float t, float a)
    {
        // Two successive crests turn back and carry the shield to the draw side.
        float away = Go(t, .41f, .98f);
        for (int i = 0; i < 3; i++)
        {
            if (i == 2 && _level == 0) break;
            float rise = Out((t - .111f * i) / .38f);
            var crest = low + new Vector2(140 + 41 * i, -rise * (71 + i * 24));
            var foot = low + new Vector2(-101 + 64 * i, -14);
            var bend = crest + new Vector2(28, 96);
            Stroke(foot, bend, crest, 55 * rise, Pine, a, core: .33f);
            Stroke(foot, bend, crest, 32 * rise, Jade, a);
            Arc(crest, new Vector2(64, 71) * rise, 1.24f, -2.67f, 34, Jade, a);
            Arc(crest, new Vector2(69, 76) * rise, 1.18f, -2.57f, 9, Pearl, a);
            Spray(crest - new Vector2(0, 60), t - .14f * i, .52f, 91, Sky, 9, -1.8f, 3.9f, 72);
        }
        if (_level > 0)
        {
            var card = Bow(low + new Vector2(167, -110), new Vector2(170, -284), new Vector2(-196, 41), away);
            Prop(Part.GuardCard, card, 78 * Pop((t - .207f) / .251f), a, .38f - away * 1.31f);
            Star(card + new Vector2(28, -29), 24, Silk, a * Hump(t / .98f), t);
        }
    }

    private void Carve(Vector2 p, float t, float a)
    {
        float cut = Go(t, .24f, .38f);
        var stump = p + new Vector2(25, 9);
        for (int side = -1; side <= 1; side += 2)
        {
            var block = stump + new Vector2(56 * side * cut, side * (42 + 29 * cut) - 23 * Hump(cut));
            var texture = _props ??= GD.Load<Texture2D>(PropsPath);
            var rect = Regions[(int)Part.Board];
            rect.Size = new Vector2(rect.Size.X * .5f, rect.Size.Y);
            if (side > 0) rect.Position += new Vector2(rect.Size.X, 0);
            Stamp(texture, rect, block, 87 * Pop(t / .19f), 1 - Go(t, .4f, .76f), PI * .5f + side * cut * .89f);
        }
        float strike = Go(t, .147f, .28f);
        var grip = stump - new Vector2(182 - strike * 89, -12);
        Blade(grip, -.15f, 207 * strike, a, Foam, strike - .79f);
        Slash(stump, t - .224f, -.15f, 159, 16, 7, Honey, Silk);
        Spray(stump, t - .23f, .76f, 175, Honey, 24, -.31f, 4.4f, 94, true);
    }

    private void Stone(Vector2 p, float t, float a)
    {
        float pull = Pop((t - .15f) / .4f);
        float size = Pop(t / .19f) * (1 + .03f * Min(6, _level));
        var rock = p + new Vector2(19 + Sin(t * 64) * 3 * (1 - pull), 63 - 167 * pull);
        var bottom = rock + new Vector2(0, 30 * size);
        for (int i = 0; i < 7; i++)
        {
            var x = bottom + new Vector2(23 * (i - 3), 0);
            Spear(x, x + new Vector2((i - 3) * 11, 118 * pull), 14, Fade(Honey, a * Hump(Go(t, .12f, .6f))));
        }
        Glow(rock, 162, Honey, a * pull);
        var handle = rock - new Vector2(0, 34 * size);
        Arc(handle, new Vector2(38, 42) * size, PI, Tau, 23 * size, Ink, a, core: 1);
        Arc(handle, new Vector2(33, 38) * size, PI, Tau, 13 * size, new Color("ceae92"), a, core: 1);
        var left = new Vector2(74, 0) * size;
        var top = rock - new Vector2(0, 38 * size);
        var edge = rock - new Vector2(0, 8 * size);
        Quad(top - left * .61f, top + left * .61f, edge + left, edge - left, Fade(Silk, a), Fade(new Color("c6997b"), a));
        Quad(edge - left, edge + left, bottom + left, bottom - left, Fade(new Color("a28174"), a), Fade(new Color("664544"), a));
        Tri(edge + left, top + left * .45f, bottom + left * .31f, Fade(new Color("865d53"), a));
        Tri(edge - left, top - left * .41f, bottom - left * .61f, Fade(Silk, a * .46f));
        Tri(bottom - left, edge - left * .82f, bottom + left * .6f, Fade(Ink, a * .24f));
        for (int i = 0; i < 9; i++)
        {
            var chip = rock + new Vector2((Noise(i) - .5f) * 109, 45 * Noise(i + 13) - 23) * size;
            Spear(chip, chip + new Vector2(11, -6) * size, size * 4, Fade(i % 2 == 0 ? Silk : Ink, .37f * a));
        }
        Spear(top - left * .55f, top + left * .44f, 6, Fade(White, a));
        Star(top + left * .45f, 41 * Hump(Go(t, .3f, .93f)), Pearl, a, -.12f);
        Spray(rock, t - .31f, .64f, 178, Honey, 18, -1.5f, 4.1f, 114);
    }

    private void Balance(Vector2 p, float t, float a)
    {
        bool quick = _cue == LingCue.BalanceSpark;
        float meet = Out(t / (quick ? .27f : .49f));
        var center = quick ? new Vector2(-117, 41 - 94 * meet) : p + new Vector2(16, -36);
        if (!quick)
        {
            float spin = -.44f - meet * .79f;
            Blade(center - Dir(spin) * 89, spin, 216 * Pop(t / .28f), a, Silk, -1 + meet);
        }
        for (int i = 0; i < 2; i++)
        {
            float d = i * PI + meet * 3.61f + t * 1.91f;
            var rad = new Vector2(1, .73f) * ((quick ? 104 : 142) - meet * (quick ? 96 : 42));
            var color = i == 0 ? Jade : Honey;
            Arc(center, rad, d - 3.64f, d, quick ? 16 : 33, color, a, -.49f);
            Arc(center, rad * 1.03f, d - 3.07f, d, 7, Pearl, a, -.49f);
            Star(center + (Dir(d) * rad).Rotated(-.49f), quick ? 14 : 31, Pearl, a, d);
        }
        float impact = Hump(Go(t, quick ? .1f : .19f, quick ? .49f : .82f));
        Star(center, 68 * impact, Silk, a, -.13f);
        Glow(center, 99 * impact, Honey, a);
        if (quick) Spray(center, t - .155f, .37f, 102, Honey, 9 + 3 * Math.Min(2, _level));
    }
}
