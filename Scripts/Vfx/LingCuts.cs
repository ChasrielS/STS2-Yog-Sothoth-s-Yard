using Godot;
using MegaCrit.Sts2.Core.Audio;
using MegaCrit.Sts2.Core.Audio.Debug;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Settings;
using static System.MathF;

namespace YogSothothsYard.Scripts;

public partial class LingEffect
{
    private static readonly Color[] Flavors = [new("ff664c"), new("ffb935"), new("83ed71"), new("8de4ff"), new("ffe8ef")];

    internal static void StageAttack(AttackCommand command, HaaLouLingCard card, Creature? target,
        bool followUp = false)
    {
        if (card.Owner.Character is not HaaLouLing character) return;
        var (trigger, windup) = card switch
        {
            SaoTangZhan or YuBo or HouJiBoFa => ("Sweep", .16f),
            YiDaoLiWei => ("Cleave", .36f),
            LuHuoChunQing or WuWeiJuQuan or GuoQiShiZu => ("Flare", .20f),
            QieSi or ZhanDuanEYuan or WanXiangGuiYuan => ("Julienne", .15f),
            DuoXian => ("Mince", .15f),
            ZhanLingGuiYuan or ZhanLingGuiYuanPoWang or YuanLingChuQiao => ("DrawBlade", .20f),
            _ => (null, 0f)
        };
        if (trigger == "DrawBlade" && target != null && Center(target) is { } dest)
            card.Owner.Creature.GetCreatureNode()?.Visuals.GetNodeOrNull<Node2D>("Visuals/Gesture")?.Call("aim_at", dest);
        if (trigger != null) command.WithAttackerAnim(trigger, windup);

        // Normal Attack already plays the character's swing. Only add it to these custom windups.
        if (card is YiDaoLiWei or ZhanLingGuiYuanPoWang or YuBo or HouJiBoFa or GuoQiShiZu)
            command.WithAttackerFx(sfx: character.AttackSfx);
        if (card is LuHuoChunQing) command.WithHitFx(sfx: FmodSfx.fire);
        if (card is LianHuanZhan or ChengXuErRu)
        {
            // Turn the follow-through into a returning cut, only if another hit actually fires.
            command.AfterAttackerAnim(() =>
            {
                command.WithAttackerAnim("Sweep", character.AttackAnimDelay);
                if (SaveManager.Instance.PrefsSave.FastMode != FastModeType.Instant)
                    command.WithAttackerFx(sfx: character.AttackSfx);
                return Task.CompletedTask;
            });
        }

        // AttackCommand plays a hit sound once per strike, even when it draws VFX on several enemies.
        var hit = card switch
        {
            QieSi or WanXiangGuiYuan => TmpSfx.daggerThrow,
            DuoXian or GuoQiShiZu or WuWeiJuQuan => TmpSfx.bluntAttack,
            YiDaoLiWei or HouJiBoFa or ZhanLingGuiYuanPoWang => TmpSfx.heavyAttack,
            SaoTangZhan or DaoFengZhengSheng or JieZhouChuDao or ZhanDuanEYuan
                or ZhanLingGuiYuan or YuanLingChuQiao => TmpSfx.slashAttack,
            _ => null
        };
        if (hit == null) return;
        // Instant mode skips the waits between hits. Keep the animation and damage of every strike,
        // but sound only the first one, including when Mince splits its hits across two commands.
        if (card is not (QieSi or DuoXian or ZhanDuanEYuan or WanXiangGuiYuan) ||
            SaveManager.Instance.PrefsSave.FastMode != FastModeType.Instant)
        {
            command.WithHitFx(tmpSfx: hit);
            return;
        }
        if (followUp) return;
        command.BeforeDamage(() =>
        {
            if (!command.Results.Any()) NDebugAudioManager.Instance?.Play(hit);
            return Task.CompletedTask;
        });
    }

    internal static void Sweep(IEnumerable<Creature> enemies, int level)
    {
        var line = enemies.Select(e => e.GetCreatureNode()).OfType<MegaCrit.Sts2.Core.Nodes.Combat.NCreature>()
            .OrderBy(n => n.GlobalPosition.X).ToList();
        if (line.Count == 0 || Show(line[0].Entity, LingCue.Sweep, level) is not { } fx) return;
        fx.GlobalPosition = line[0].GlobalPosition - new Vector2(0, 66);
        fx._source = line[^1].GlobalPosition - line[0].GlobalPosition;
    }

    private void Slash(Vector2 center, float t, float angle, float radius, float thickness, float bow,
        Color baseColor, Color edge, float life = .34f)
    {
        float q = t / life;
        if (q is < 0 or >= 1) return;
        var v = Dir(angle) * radius;
        var side = Left(Dir(angle));
        Vector2 a = center - v - side * bow, b = center + side * bow, c = center + v - side * bow;
        // End the stroke at the feet and keep its full upper arc on small foes.
        float ground = Max(center.Y + 1, _floor - .32f * thickness);
        if (a.Y > ground) a = center.Lerp(a, (ground - center.Y) / (a.Y - center.Y));
        if (c.Y > ground) c = center.Lerp(c, (ground - center.Y) / (c.Y - center.Y));
        float head = .38f + .62f * Out(q * 4.7f), tail = Go(q, .24f, 1.09f);
        float alpha = 1 - Go(q, .35f, 1);
        float w = thickness * (1 - .86f * Go(q, .16f, .95f));
        Glow(center, radius * .91f, baseColor, alpha * .96f, .3f, angle);
        Stroke(a, b, c, w * 2.25f, Ink, alpha * .55f, tail, head);
        Stroke(a, b, c, w * 1.65f, baseColor, alpha, tail, head);
        Stroke(a, b, c, w, edge, alpha, tail, head);
        var lip = side * (.15f * w);
        Stroke(a, b + lip, c, w * .61f, White, alpha, tail, head);
        var offset = side * (w * .95f + radius * .16f * q);
        Stroke(a + offset, b + offset * 1.6f, c + offset * .2f, w * .12f, edge, alpha, tail + .09f, head);
        Stroke(a - offset * .45f, b - offset, c - offset * 1.7f, w * .16f, Pearl, alpha, tail, head - .13f);
        Star(Bow(a, b, c, head), w * 1.35f, Pearl, alpha, angle + 1.14f);
        float impact = 1 - Go(q, .09f, .66f);
        Star(center, radius * .65f * impact, White, impact, angle + 1.33f, .4f);
    }

    // Use the last hit that actually landed. Querying hit-count modifiers a second time
    // could consume a modifier or change a run when another mod adjusts a multi-hit card.
    internal void FinishCycle()
    {
        if (!IsInstanceValid(this) || IsQueuedForDeletion() || !IsInsideTree()) return;
        _duration = .17f;
        if (_target != null) Show(_target, LingCue.Finale, _stroke);
    }

    // The freed seals wait at the sword hand during the game's per-card exhaust animation.
    // The time limit also retires them if the turn or combat is interrupted.
    private List<float>? _cords;
    internal static LingEffect? Tie(LingEffect? charge, Creature owner)
    {
        if (!IsInstanceValid(charge) || charge!.IsQueuedForDeletion())
            charge = Show(owner, LingCue.TautCord);
        if (charge == null) return null;
        var knots = charge._cords ??= [];
        if (knots.Count < 6) knots.Add(charge._age);
        else knots[(charge._stroke++) % 6] = charge._age;
        charge._duration = charge._age + 2.2f;
        return charge;
    }

    internal void CutLoose()
    {
        if (IsInstanceValid(this) && !IsQueuedForDeletion()) _duration = _age + .38f;
    }

    private void PaintCords(float t)
    {
        if (_cords == null || _target == null || Hand(_target) is not { } palm) return;
        var start = ToLocal(palm);
        float cut = Go(t, _duration - .248f, _duration - .015f);
        float opacity = 1 - Go(t, _duration - .19f, _duration);
        for (int i = 0; i < _cords.Count; i++)
        {
            float u = t - _cords[i];
            float fold = (i % 2 == 0 ? 1 : -1) * ((i + 1) / 2);
            float phase = 4 * t + i * 7;
            float reach = Out(u / .15f);
            var hover = new Vector2(234 - 14 * Abs(fold) + 9 * Cos(phase), -36 - 60 * fold + 9 * Sin(phase));
            var tip = hover + new Vector2(117 * cut, fold * 31 * cut);
            var bend = (start + tip) * .5f + new Vector2(19, 57 * (1 - reach) - 27 * Sin(phase) * (1 - cut));
            // Lift the threads only after clearing her face, including a full fan of seals.
            bend.Y = Max(start.Y - 12, bend.Y);
            bend.X = Max(start.X + 93, bend.X);
            var end = Bow(start, bend, tip, reach);
            var knot = Bow(start, bend, tip, .7f * reach);
            float hot = Hump(reach);
            Stroke(start, bend, tip, 10, Plum, opacity, cut, reach, .86f);
            Stroke(start, bend, tip, 6, Ember, opacity, cut, reach, .95f);
            Stroke(start, bend, tip, 2.7f, Silk, opacity, cut, reach, .64f);
            Glow(end, 64, Iris, (.36f + .56f * hot) * opacity);
            Prop(Part.Curse, end, 63 * Pop(u / .22f), opacity, -fold * .19f + .21f * Sin(phase) + cut * 2);
            Star(knot, 17 + 9 * hot, Silk, opacity * reach, .5f * phase);
        }
    }

    private void PaintCut(float t)
    {
        float r = _radius, floor = _floor, power = Sat(_level / 5f);
        int sign = (_stroke & 1) == 0 ? 1 : -1;
        float a = 1 - Go(t, .19f, _duration);
        switch (_cue)
        {
            case LingCue.Strike:
                Slash(O, t, -.68f, r * 1.64f, 29, -19, Pine, Foam);
                Spray(O, t, .4f, r * 1.42f, Jade, 12, -.55f, 4f, 32);
                break;
            case LingCue.Windup:
                DrawIn(t, r);
                break;
            case LingCue.HeavyCut:
                Slam(t, r);
                break;
            case LingCue.LowSlice:
                var low = new Vector2(0, floor * .47f);
                Glow(low, r * .95f, Honey, a, .39f);
                Spray(low, t, .4f, r * 1.56f, _level > 0 ? Silk : Honey, 12, -1.26f, 2.69f, 76);
                Star(low, 57 * a, Pearl, a, -.89f, 1.7f);
                break;
            case LingCue.Sweep:
                GroundWave(t);
                break;
            case LingCue.Julienne:
                float tilt = 1.05f + sign * .24f;
                for (int i = -1; i <= 1; i++)
                    Slash(new Vector2(i * r * .43f, 0), t - (i + 1) * .025f, tilt, r * 1.25f, i == 0 ? 19 : 10, -7, Jade, Pearl, .23f);
                for (int i = 0; i < 8; i++)
                {
                    float u = Sat(t / .46f);
                    var p = new Vector2((i - 4) * 13 + sign * (i * 19 - 31) * u, -Hump(u) * (61 + 74 * Noise(i)) + u * floor);
                    Vector2 v = Dir(tilt + u * (i - 3.5f)) * 32f;
                    Stroke(p - v, p + Left(v) * .4f, p + v, 7f, Silk, a, core: .57f, steps: 6);
                }
                break;
            case LingCue.Mince:
                float drop = Out(t / .093f), bounce = Hump(Ramp(t, .083f, .328f));
                var chop = new Vector2(sign * 20, -r * (1 - drop) * 1.72f - 58 * bounce);
                Slash(O, t, 1.52f + sign * .27f, r * 1.19f, 32, 6, Ember, Honey, .24f);
                Prop(Part.Cleaver, chop, sign * r * 1.47f, a, -sign * (.19f + bounce * .44f));
                Arc(new Vector2(0, 35), new Vector2(141, 26) * Out(t / .29f), 0, Tau, 8, Honey, a, core: .83f);
                for (int i = 0; i < 13; i++)
                {
                    float u = Sat((t - .038f) / (.26f + .16f * Noise(i * 8)));
                    var p = new Vector2((Noise(i + 7) - .5f) * 245 * Out(u), 18 + u * 80 - Hump(u) * (44 + 82 * Noise(i + 6)));
                    var v = Dir(i * .84f + u * i) * 7; var n = Left(v);
                    Quad(p - v - n, p - v + n, p + v + n, p + v - n, Fade(i % 2 == 0 ? Flavors[2] : Rose, 1 - u), Fade(Silk, 1 - u));
                }
                break;
            case LingCue.Ignite:
                if (_target == null || Hand(_target) is not { } hand) break;
                var start = ToLocal(hand);
                Flame(start + new Vector2(96, -28), t, 69 + 35 * power, a, true);
                break;
            case LingCue.TemperedCut:
                var basePos = new Vector2(0, floor * .77f);
                Flame(basePos, t, r * (1.58f + power), a, true);
                Slash(O, t, -1.06f, r * (1.84f + power * .82f), 36 + power * 21, -r * .42f, Blue, Sky, .48f);
                Spray(O, t, .74f, r * 2.7f, Sky, 19, -1.52f, 2.47f, 62, true);
                break;
            case LingCue.RisingCut:
                for (int i = 0; i < 5; i++)
                {
                    var pos = new Vector2((i - 2) * r * .26f, 0);
                    float rad = r * (1.44f + power * .46f);
                    Slash(pos, t - i * .042f, -.94f + .12f * i, rad, 19 + 4 * power, -rad * .42f, Flavors[i], Silk, .37f);
                    Spray(pos, t - i * .042f, .55f, rad, Flavors[i], 7, -2.18f + i * .42f, 1.16f, 55, true);
                }
                break;
            case LingCue.SpiritCut:
                Prop(Part.Shade, O, r * 2.4f * (1 + .25f * Go(t, 0, .4f)), 1 - Go(t, .05f, .37f), -.21f * t);
                Slash(O, t, -.55f, r * (1.84f + .53f * power), 35 + power * 20, -36, Iris, Pearl, .42f);
                Slash(O, t - .044f, -.64f, r * 1.62f, 15, 45, Jade, White, .29f);
                Spray(O, t, .68f, r * (1.8f + .6f * power), Lilac, 16, -.9f, 4, 66, true);
                break;
            case LingCue.BrokenMirror:
                BreakMirror(t, r);
                break;
            case LingCue.MirrorEcho:
                Slash(O, t, -.53f, r * 1.39f, 17 + 15 * power, 15, Iris, Foam);
                Spray(O, t, .46f, r * 1.63f, Sky, 12, -1.28f, 3.4f);
                break;
            case LingCue.GhostDraw:
                var demon = new Vector2(19 + 92 * Go(t, 0, .74f), -49 - 78 * Out(t / .45f));
                Glow(demon, 206, Iris, a);
                Prop(Part.Shade, demon, 310 * Pop(t / .31f), a, -.21f + Go(t, .1f, .79f) * .51f);
                for (int i = 0; i < 4; i++) Arc(demon, new Vector2(199, 51 - 6 * i), i + 6 * t, i + 3.9f + 6 * t, 13, Lilac, a, -.45f);
                break;
            case LingCue.ShadeRend:
                Glow(O, r * 2.4f, Plum, a);
                Prop(Part.Shade, O, r * 2.77f * (1 + t * .37f), 1 - Go(t, .16f, .59f));
                for (int i = -1; i <= 1; i++)
                    Slash(new Vector2(36 * i, 14 * i), t - (i + 1) * .043f, 2.16f - .14f * i, 2.12f * r, 37, 32, Iris, Lilac, .42f);
                Spray(O, t, .82f, r * 2.36f, Iris, 24, -2, 5, 63, true);
                break;
            case LingCue.TautCord:
                PaintCords(t);
                break;
            case LingCue.CurseKnot:
                float sever = Out(Ramp(t, .081f, .49f));
                for (int i = -1; i <= 1; i += 2)
                {
                    var end = new Vector2(i * (220 + 53 * sever), i * 76 - 53 * sever);
                    var start2 = new Vector2(i * sever * 108, -81 * Hump(sever));
                    Stroke(start2, new Vector2(i * 106, -28 + 97 * sever), end, 12, Ember, a, core: .96f);
                    Prop(Part.Curse, end * .7f, 69, a, i * sever * 2);
                }
                Split(Part.Knot, O, 134, t, sign);
                Slash(O, t - .04f, sign * -.84f, r * 2, 29, -18, Ember, Silk);
                Spray(O, t, .5f, r * 1.65f, Rose, 12);
                break;
            case LingCue.Cycle:
                var theta = _stroke * 2.4f;
                Slash(O, t, theta, 1.91f * r, 36, -35, Iris, Silk);
                Wisp(O + Dir(theta + t * 5) * r * (.5f + t), theta + t * 5, 26, a, Lilac);
                Spray(O, t, .52f, r * 1.81f, Foam, 8);
                break;
            case LingCue.Finale:
                float u2 = Out(t / .41f);
                float lift = Min(r * .83f, 127f);
                var core = new Vector2(0, -lift * Out(t / .31f));
                r = Min(Min(164, (floor + lift) * .61f), r * (.97f + power * .15f));
                Glow(core, r * 2.45f, Lilac, a * .86f);
                var lotus = new Vector2(r * 1.71f, r * 1.46f);
                for (int i = 0; i < 9; i++)
                {
                    var angle = i * Tau / 9 - t * .55f;
                    var tip = core + Dir(angle) * lotus * Out(t / .41f);
                    Petal(tip, r * .64f * Hump(Go(t, .05f, 1)), angle, i % 2 == 0 ? Jade : Lilac, a * .87f, .32f);
                }
                for (int i = 0; i < 6; i++)
                {
                    float angle = Tau * i / 6 + 1.7f * u2;
                    var direction = Dir(angle);
                    Arc(core, new Vector2(r * (.56f + 1.44f * u2), r * .68f), -1.87f, 1.76f, 16, Silk, a, angle);
                    Wisp(core + direction * r * (.38f + 1.45f * u2), angle + 1.15f, 29, a, i % 2 == 0 ? Foam : Lilac);
                }
                Star(core, r * 2.39f * (1 - u2), White, a, .73f);
                Star(core, r * .93f * a, Silk, a, -.46f);
                Spray(O, t, .91f, r * 2.9f, Honey, 29, petals: true);
                break;
            case LingCue.Splash:
                Slash(O, t, -.33f, r * 1.81f, 32, 34, Pine, Foam);
                for (int i = 0; i < 3; i++)
                {
                    float wave = Ramp(t, i * .082f, .68f + i * .082f);
                    Arc(O, new Vector2(208, 62) * Out(wave), 0, Tau, 7 - 4 * wave, i == 1 ? Silk : Foam, Hump(Sqrt(wave)), .17f, .91f);
                }
                break;
        }
    }


    private void GroundWave(float t)
    {
        float u = Out(t / .265f), v = Go(t, .13f, .625f), alpha = 1 - Go(t, .19f, .63f);
        var left = new Vector2(-243, -43);
        var right = _source + new Vector2(241, -114);
        var middle = _source * .52f + new Vector2(-13, 106);
        Stroke(left, middle, right, 64, Ember, alpha * .85f, v, u, steps: 32);
        Stroke(left, middle, right, 40, Honey, alpha, v, u, steps: 32);
        Stroke(left, middle, right, 22, Pearl, alpha, v, u, steps: 32);
        for (int i = -1; i <= 1; i += 2)
            Stroke(left, middle + new Vector2(28, 66 * i), right, 6, Silk, alpha, v, u, steps: 30);
        var front = Bow(left, middle, right, u);
        Glow(front, 161, Honey, alpha, .31f);
        Star(front, 78 * alpha, White, alpha, -.49f, .45f);
        if (_level != 0)
            Stroke(left + new Vector2(17, -36), middle + new Vector2(14, -99), right,
                12, Foam, alpha, v, u, steps: 27);
    }

    // The purple vapour in 一刀立威 pulls in during the lift and parts on impact.
    // Use a separate back layer so the raised card, creature and intent remain legible.
    private void DrawIn(float t, float r)
    {
        float pull = Go(t, 0, .33f);
        float a = Go(t, 0, .18f) * (1 - Go(t, .33f, .63f));
        var center = new Vector2(0, -r * .67f);
        float radius = r * (1.8f - .84f * pull);
        Glow(center, 3.34f * r, Plum, a * .95f);
        for (int i = 0; i < 7; i++)
        {
            float angle = i * Tau / 7 + pull * .96f;
            var pos = center + Dir(angle) * new Vector2(radius, radius * .72f);
            Glow(pos, r * 1.42f, Ink, .99f * a);
            Arc(pos, new Vector2(r, r * .72f), angle + 1.7f, angle + 5.9f, 32, Iris, .41f * a);
            var edge = center + Dir(angle - .28f) * radius * 2.37f;
            edge.Y = Min(edge.Y, _floor - 15);
            pos.Y = Min(pos.Y, _floor - 11);
            Stroke(edge, pos, center, 12, Lilac, a * .92f, Go(t, .14f, .36f), Out(t / .36f));
        }
        float gather = Hump(Go(t, .15f, .42f));
        var high = center - new Vector2(81, 219);
        Star(high, 104 * gather, Silk, gather, -.08f, .36f);
        Glow(high, 82, Honey, gather);
    }

    private void Slam(float t, float r)
    {
        var ground = new Vector2(0, _floor * .76f);
        float a = 1 - Go(t, .16f, .68f), q = Out(t / .41f);
        float burn = 1 - Go(t, .072f, .4f);
        var high = new Vector2(-159, -Min(531, r * 2.33f + 256));
        var sweep = new Vector2(-67, -112);
        Glow(ground, r * 3.25f, Ember, a, .42f);
        float tail = Go(t, .056f, .33f);
        Stroke(high, sweep, ground, 111, Ember, burn, tail, 1, .09f);
        Stroke(high, sweep, ground, 74, Honey, burn, tail, 1, .19f);
        Stroke(high, sweep, ground, 44, Pearl, burn, tail, 1, .15f);
        Stroke(high - new Vector2(29, 1), sweep - new Vector2(72, 0), ground, 11, Silk, a, tail, .94f);
        Stroke(high + new Vector2(12, 11), sweep + new Vector2(92, 0), ground, 15, Ember, a, tail, .86f);
        Star(ground, 211 * burn, White, burn, -.19f, .4f);
        for (int j = 0; j < 8; j++)
        {
            float f = Ramp(t, .014f * j, .51f + .032f * j);
            float side = j % 2 == 0 ? -1 : 1;
            var curl = ground + new Vector2(side * (103 + 66 * (j / 2)) * Out(f), -52 - 134 * Hump(f) - 49 * Noise(j + 1));
            float opacity = Hump(Sqrt(f)) * .76f;
            Glow(curl, 88, Plum, opacity);
            Arc(curl, new Vector2(51, 62) * (1 - f), j + .4f + f * 3.8f, j + 4.35f + f * 3.8f, 17 * (1 - f), Lilac, opacity);
        }
        for (int i = -1; i <= 1; i += 2)
        {
            var radii = new Vector2(r * (.8f + 1.5f * q), 67 * q);
            Arc(ground, radii, 2.94f, 6.23f, 16, Honey, a, .07f * i);
            var tip = ground + new Vector2(i * r * (.66f + 1.49f * q), -207 * q);
            Stroke(ground, ground + new Vector2(i * r * 2.08f * q, 13), tip, 51, Pearl, a * (1 - q * .83f));
            for (int j = 0; j < 4; j++)
            {
                float u = Ramp(t, j * .021f, .48f + j * .064f);
                var pos = ground + new Vector2(i * (52 + j * 66) * Out(u), u * 25 - Hump(u) * (184 - j * 28));
                var x = Dir(u * (8 - j) * i) * 15 * (1 - u);
                var y = Left(x) * 1.72f;
                Quad(pos - x, pos + y, pos + x * 1.42f, pos - y, Fade(Ink, a), Fade(Ember, a));
                Tri(pos - x, pos - y, pos, Fade(Honey, a));
            }
        }
        Spray(ground, t, .74f, r * 2.9f, Honey, 28, -PI * .5f, 3.4f, 128);
    }

    private void Split(Part part, Vector2 center, float width, float t, int tilt = 1)
    {
        var region = Regions[(int)part];
        float split = Ramp(t, .075f, .65f), jump = Hump(split);
        var tex = part < Part.Fox ? _props ??= GD.Load<Texture2D>(PropsPath)
            : _spirits ??= GD.Load<Texture2D>(SpiritsPath);
        for (int i = 0; i <= 1; i++)
        {
            int side = i * 2 - 1;
            var pos = center + new Vector2(side * width * .77f * Out(split), -jump * 63 + split * split * 103 + side * tilt * 37 * split);
            var rect = new Rect2(region.Position + new Vector2(region.Size.X * .5f * i, 0), region.Size * new Vector2(.5f, 1f));
            Stamp(tex, rect, pos, width * .5f, 1 - Go(split, .31f, 1), side * split * 1.54f,
                pivot: new Vector2(1 - i, .5f));
        }
    }

    private void BreakMirror(float t, float r)
    {
        var tex = _props ??= GD.Load<Texture2D>(PropsPath);
        var region = Regions[(int)Part.Mirror];
        float a = 1 - Go(t, .46f, .86f), q = Ramp(t, .092f, .83f);
        Glow(O, 2.35f * r, Lilac, a);
        Flush();
        const int count = 14;
        Span<Vector2> uv = stackalloc Vector2[3];
        Span<Vector2> points = stackalloc Vector2[3];
        ReadOnlySpan<Color> pigment = stackalloc Color[] { Fade(White, a) };
        for (int i = 0; i < count; i++)
        {
            float step = Tau / count, theta = (i + .5f) * step;
            var mid = Dir(theta) * r * .62f;
            var center = mid + Dir(theta) * Out(q) * r * (1 + Noise(i) * .99f) + new Vector2(0, 72 * q * q - Min(58, r * .39f));

            for (int j = 0; j < 3; j++)
            {
                var dir = j == 0 ? O : Dir((i + j - 1) * step) * 1.12f;
                uv[j] = (region.GetCenter() + dir * region.Size * .44f) / tex.GetSize();
                var local = dir * r * 1.22f - mid;
                local.X *= 1 - .91f * Pow(Sin(q * (3 + Noise(i + 1) * 4)), 2);
                points[j] = center + local.Rotated(q * (Noise(13 + i) * 5 - 2.5f));
            }
            DrawPolygon(points, pigment, uv, tex);
            Spear(points[0], points[1], 4, Fade(Pearl, a));
        }
        Slash(O, t, -.68f, r * 2.23f, 43, -41, Iris, Foam, .46f);
        Slash(O, t - .052f, .7f, r * 2.03f, 33, 25, Jade, White, .41f);
        Spray(O, t, .83f, r * 2.85f, Sky, 32, gravity: 154);
    }
}
