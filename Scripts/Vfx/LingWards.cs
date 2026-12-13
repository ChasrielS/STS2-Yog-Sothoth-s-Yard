using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;
using static System.MathF;

namespace YogSothothsYard.Scripts;

public partial class LingEffect
{
    internal static void Hold(Creature owner, LingCue guard, int strength = 0)
    {
        if (owner.GetVfxContainer() is not { } layer) return;
        foreach (var child in layer.GetChildren())
            if (child is LingEffect fx && fx._cue == guard && fx._target == owner && !fx.IsQueuedForDeletion())
            {
                fx._level = strength;
                fx._age = 0;
                fx._duration = float.PositiveInfinity;
                return;
            }
        Show(owner, guard, strength);
    }

    internal static Vector2? GuardHit(Creature owner, LingCue guard, Creature dealer)
    {
        if (Center(owner) is not { } origin || Center(dealer) is not { } target) return null;
        float side = target.X >= origin.X ? 1 : -1;
        var kind = guard == LingCue.CounterGuard ? LingCue.Deflect : LingCue.Block;
        var hit = Show(owner, kind);
        if (hit == null) return null;
        var pos = origin + new Vector2((hit._radius + 34) * side, 15);
        hit.GlobalPosition = pos;
        return pos;
    }

    private void UpdateWard()
    {
        bool active = _target is { IsAlive: true } && (_cue == LingCue.FamilyGuard
            ? _target.HasPower<MianYiPower>()
            : _target.HasPower<YuanYangFengHuanIntentPower>() || _target.HasPower<YuanYangFengHuanPower>());
        if (!active || _target?.GetCreatureNode() is not { } node) _duration = _age + .24f;
        else GlobalPosition = node.VfxSpawnPosition;
    }

    private void Blade(Vector2 grip, float theta, float size, float a, Color shine, float swing)
    {
        if (size <= 0 || a <= 0) return;
        var x = Dir(theta) * size; var y = Left(x);
        var start = grip + x * .1f; var end = grip + x;
        Quad(start - y * .053f, end - y * .045f, end - x * .21f + y * .041f, start + y * .059f, Fade(Ink, a), Fade(Ink, a));
        Quad(start - y * .032f, end - x * .053f - y * .027f, end - x * .223f + y * .029f, start + y * .039f, Fade(shine, a), Fade(Pearl, a));
        Tri(start, end - x * .05f - y * .024f, end - x * .21f + y * .021f, Fade(White, a));
        var h = grip - x * .22f;
        Quad(h - y * .038f, h + y * .038f, start + y * .038f, start - y * .038f, Fade(Ink, a), Fade(Pine, a));
        for (int j = 0; j < 4; j++)
        {
            var p = h + x * (j * .064f);
            Spear(p - y * .033f, p + x * .044f + y * .033f, size * .027f, Fade(Silk, a));
        }
        var guard = start + x * .02f;
        Spear(guard - y * .15f, guard + y * .15f, size * .12f, Fade(Ink, a));
        Spear(guard - y * .131f, guard + y * .131f, size * .086f, Fade(Honey, a));
        var knot = start + Dir(PI * .5f + swing) * size * .14f;
        var tip = knot + Dir(PI * .5f + swing * .61f) * size * .22f;
        Stroke(start, grip + y * .1f, knot, size * .033f, Ember, a, core: 1);
        Disc(knot, new Vector2(.047f, .047f) * size, Fade(Honey, a), Fade(Ember, a));
        Tri(knot, tip + new Vector2(8, 0), tip - new Vector2(8, 0), Fade(Ember, a));
        Star(end, 19, White, a, theta);
    }

    private void PaintWard(float t)
    {
        float r = _radius;
        float arrive = Pop(t / .3f);
        float a = float.IsPositiveInfinity(_duration) ? 1 : 1 - Go(t, _duration - .24f, _duration);
        switch (_cue)
        {
            case LingCue.FamilySweep:
                {
                    // The guardian unfolds behind the cook, then the smaller ward remains in front.
                    float rise = Out(t / .59f);
                    float alpha = Go(t, 0, .18f) * (1 - Go(t, .72f, 1.42f));
                    // Carry the eye beyond the native power popups. The tails open first and the
                    // muzzle lifts as the ward takes over, leaving room for allies on both sides.
                    float leave = Go(t, .74f, 1.42f);
                    var at = new Vector2(-67 + rise * 196 + 39 * leave, -25 - rise * 171 - 69 * leave);
                    float tilt = -.29f + .35f * rise - .16f * leave;
                    float foxSize = 412 * (.58f + .42f * rise);
                    Glow(at, 353, Honey, alpha * .93f, .86f);
                    for (int i = 0; i < 3; i++)
                    {
                        float open = Out((t - .067f * i) / .56f);
                        var joint = at + new Vector2(-96, 147);
                        Prop(Part.Tail, joint, -(282 + _level * 7) * open, alpha * .87f,
                            -.87f + i * .61f * open + Sin(t * 6 + i) * .086f, pivot: new Vector2(.2f, .87f));
                    }
                    Prop(Part.Fox, at, foxSize, alpha, tilt);
                    var eye = at + new Vector2(.328f, -.129f).Rotated(tilt) * foxSize;
                    float glint = Hump(Go(t, .34f, .8f));
                    Glow(eye, 48, Foam, glint * .82f);
                    Star(eye, 62 * glint, Silk, glint, -.096f, .32f);
                    Prop(Part.Cloud, at + new Vector2(93 * rise + 112 * leave, 139 + 12 * Sin(t * 5)), 297, alpha, -.042f);
                    Prop(Part.Cloud, at + new Vector2(149 + rise * 169 + 74 * leave, 49 + 27 * Sin(t * 5)), -198, alpha * .89f, -.24f);
                    Spray(at, t, 1.17f, 365, Honey, 27, -.88f, 3.9f, 111, true);
                    break;
                }
            case LingCue.FamilyGuard:
                {
                    float breathe = Sin(t * 3);
                    float span = .83f + .17f * arrive;
                    var radius = new Vector2((r + 36 + breathe * 4) * span, (_floor + 35) * span);
                    float alpha = a * (.67f + .28f * (1 - Go(t, .21f, .76f)));
                    Arc(O, radius, -1.42f, 1.41f, 31, Jade, alpha * .54f);
                    Arc(O, radius, -1.49f, 1.49f, 9, Silk, alpha);
                    Arc(O, radius + new Vector2(11, 11), -1.1f, 1.08f, 3, Honey, alpha);
                    var flower = new Vector2(radius.X + 3, breathe * 13);
                    Glow(flower, 68, Honey, alpha);
                    Prop(Part.Blossom, flower, 59 * arrive, alpha + .08f * a, t * .28f);
                    for (int i = 0; i < 4; i++)
                    {
                        float angle = ((i * .25f + t * .23f) % 1) * 2.74f - 1.37f;
                        Star(Dir(angle) * radius, 13, White, alpha * Cos(angle), angle);
                    }
                    break;
                }
            case LingCue.CounterGuard:
                {
                    float theta = -.97f - .08f * Sin(t * 3.4f);
                    var grip = new Vector2(r * .62f, 113 + 4 * Sin(3.4f * t));
                    var size = 233 * arrive;
                    Glow(grip + Dir(theta) * 93, 201, Lilac, .64f * a, .24f, theta);
                    Arc(grip, new Vector2(251, 221), -1.8f, .12f, 18, Lilac, a * (1 - Go(t, .18f, .74f)));
                    Blade(grip, theta, size, .83f * a, Lilac, Sin(t * 4) * .46f);
                    for (int i = 0; i < Min(7, _level); i++)
                        Star(grip + Dir(theta) * (45 + 18 * i) + new Vector2(27, 0), 9, Silk, a, theta);
                    break;
                }
            case LingCue.Block:
            case LingCue.Deflect:
                {
                    float u = Out(t / .4f);
                    var tint = _cue == LingCue.Deflect ? Lilac : Honey;
                    Glow(O, 173, tint, a * (1 - u * .74f));
                    Star(O, 151 * (1 - u), White, a, -.67f);
                    for (int i = 0; i < 3; i++)
                        Arc(O, new Vector2(53, 159) * u, 0, Tau, 11 - i * 3, i == 0 ? Silk : tint, 1 - u * .97f, .35f + i * 1.01f, .64f);
                    Spray(O, t, .71f, 184, tint, 26, gravity: 32, petals: _cue == LingCue.Block);
                    if (_cue == LingCue.Deflect) Slash(O, t, -1.19f, 181, 37, 23, Iris, Pearl);
                    break;
                }
            case LingCue.SteelBind:
                {
                    float draw = Pop(t / .32f);
                    var at = new Vector2(0, 79);
                    Prop(Part.Shackle, at, 276 * draw, a, Sin(t * 17) * .031f);
                    Glow(at, 134, Ember, a * .73f, .47f);
                    Arc(at, new Vector2(163, 58) * draw, 0, PI, 11, Honey, a, .12f);
                    Star(at, 68 * Hump(Go(t, .16f, .66f)), Silk, a, .67f);
                    Spray(at, t - .16f, .6f, 174, Honey, 13, -1.25f, 3.74f, 116);
                    break;
                }
            case LingCue.SteelBurst:
                {
                    var at = new Vector2(22, 43);
                    Split(Part.Shackle, at, 247, t, 1);
                    Blade(at + new Vector2(-39, 53), -.99f, 222 * arrive, a, Foam, .37f);
                    Slash(at, t, -1.01f, 189, 48, -28, Jade, Pearl, .48f);
                    Spray(at, t, .72f, 254, Foam, 23, -1.47f, 4.82f, 118);
                    break;
                }
            case LingCue.Sheathe:
                {
                    float u = Ramp(t, .105f, .49f);
                    var p = new Vector2(43, 76);
                    float b = Hump(u);
                    Glow(p, 151, Honey, b, .62f);
                    Star(p, 125 * b, Pearl, b, -.26f, .39f);
                    var foot = new Vector2(0, _floor * .86f);
                    Arc(foot, new Vector2(186 + 8 * Min(6, _level), 26) * Out(u), 0, Tau, 6, Silk, a, core: .83f);
                    Spray(p, t - .184f, .56f, 152, Honey, 15, gravity: 33);
                    break;
                }
            case LingCue.Forms:
                {
                    var bottom = new Vector2(233, 102);
                    for (int i = 0; i < 4; i++)
                    {
                        float u = Ramp(t, .063f * i, .49f + i * .063f);
                        float retract = Go(t, .76f + i * .075f, 1.126f + i * .075f);
                        float theta = -1.52f + (i - 1.5f) * .49f * Pop(u);
                        float opacity = a * (1 - retract);
                        var p = bottom + new Vector2((i - 1.5f) * 31 * Pop(u), -140 * retract);
                        var c = i % 2 == 0 ? Honey : Foam;
                        Glow(p + Dir(theta) * 123, 171, c, opacity * .57f, .29f, theta);
                        Blade(p, theta, 234 * Pop(u), opacity, c, .62f * Sin(t * 7 + i));
                        Spray(p + Dir(theta) * 177, t - i * .063f, .79f, 69, c, 7, theta, 2.79f, 35);
                    }
                    break;
                }
        }
    }
}
