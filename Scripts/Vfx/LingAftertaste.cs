using Godot;
using MegaCrit.Sts2.Core.Entities.Players;
using static System.MathF;

namespace YogSothothsYard.Scripts;

public partial class LingEffect
{
    internal static void SeasonEnemies(Player cook, LingCue cue)
    {
        if (cook.Creature.CombatState is not { } state) return;
        foreach (var target in state.HittableEnemies)
            Pulse(target, cue);
    }

    // A small secondary hit attached to the real recipient, independent of the cook's current pose.
    private void PaintAftertaste(float t)
    {
        float a = 1 - Go(t, .22f, .68f);
        float r = Min(134, 53 + _radius * .49f);
        float fly = Out(t / .24f);
        Vector2 low = new(0, _floor - 24), hit = new(0, Min(0, _floor - 67));
        switch (_cue)
        {
            case LingCue.Skewers:
                for (int i = -1; i <= 1; i++)
                {
                    var dir = Dir(.85f + i * .34f);
                    var point = hit + new Vector2(-i * 34, 0) - dir * (1 - fly) * 117;
                    var start = point - dir * r * 1.17f;
                    Spear(start, point + dir * 37, 7, Fade(Silk, a));
                    for (int j = 0; j < 3; j++)
                    {
                        var food = point - dir * (j * 29);
                        var side = Left(dir) * 17;
                        var along = dir * 12;
                        var fill = j == 1 ? Leaf : Ember;
                        Quad(food - side - along, food + side - along, food + side + along,
                            food - side + along, Fade(fill, a), Fade(Honey, a));
                        Spear(food - side * .81f, food + along * .61f, 5, Fade(Pearl, a));
                    }
                }
                Spray(hit, t, .51f, r * 1.4f, Honey, 14, -1.3f, 3.6f);
                break;
            case LingCue.Vermicelli:
                for (int i = -1; i <= 1; i++)
                {
                    float turn = t * 6 + i;
                    var root = hit - new Vector2(0, 33 + 31 * i);
                    Arc(root, new Vector2(.91f, .31f) * r * fly, turn, turn + 5.19f, 11, Honey, a, -.36f);
                    Arc(root, new Vector2(.92f, .36f) * r * fly, turn, turn + 5, 4, Silk, a, -.36f);
                    for (int j = 0; j < 3; j++)
                    {
                        var crumb = root + (Dir(turn + j + .51f) * new Vector2(.91f, .31f) * r * fly).Rotated(-.36f);
                        Disc(crumb, new Vector2(8, 6), Fade(Ember, a), Fade(Ink, a));
                    }
                }
                Slash(hit, t, -.39f, r, 11, 18, Ember, Honey, .25f);
                break;
            case LingCue.Congee:
                Arc(low, new Vector2(r, 17) * fly, .04f, 6.17f, 9, Pearl, a, core: .34f);
                for (int i = -3; i <= 3; i++)
                {
                    var tip = low + new Vector2(i * 31, -(79 + Noise(i) * 65)) * fly;
                    var bend = low + new Vector2(7 * i, -123 * fly);
                    Stroke(low, bend, tip, 16, Pearl, a, Go(t, .18f, .56f));
                    Petal(tip, 10 * a, i + t * 4, i % 2 == 0 ? Silk : Leaf, a);
                }
                break;
            case LingCue.ChiliOil:
                var pepper = hit - new Vector2(69, 87) * (1 - fly);
                Prop(Part.Pepper, pepper, r * .91f, a, -2.52f * fly);
                SplashOil(hit, t, a, r, Ember);
                break;
            case LingCue.PoisonSteam:
                for (int i = 0; i < 3; i++)
                {
                    var cloud = low + new Vector2((i - 1) * 39, -107 * Out((t - i * .054f) / .62f));
                    Prop(Part.Cloud, cloud, (i == 1 ? -121 : 93) * fly, a, i * .31f - t, tint: Leaf);
                    Glow(cloud, 49, Iris, a * .66f);
                }
                Spray(low, t, .56f, r * 1.46f, Leaf, 13, -1.51f, 2.6f, -24);
                break;
            case LingCue.Scorch:
                Flame(low, t, 143 + _level * 10, a, false);
                Arc(low, new Vector2(1, .19f) * r * fly, -.13f, 3.44f, 9, Honey, a);
                Spray(low, t, .54f, r * 1.6f, Pearl, 15, -1.63f, 2.42f, 43, true);
                break;
            case LingCue.HotSplash:
                Slash(hit, t, -.82f, r, 17, 23, new Color("96134e"), Honey, .28f);
                SplashOil(hit, t, a, r * 1.1f, Rose);
                break;
            case LingCue.FallingStar:
                var star = _target?.Player == null ? hit : new Vector2(121, -21);
                var tail = star + new Vector2(127, -209) * (1 - Go(t, .043f, .42f));
                Spear(tail, star, 27 * a, Fade(Iris, a));
                Spear(tail, star, 8 * a, Fade(Sky, a));
                Star(star, 67 * a, Pearl, a, -1.21f - t * 1.71f);
                Glow(star, 102, Leaf, a * .72f);
                Spray(star, t, .5f, 119, Leaf, 12, -1.6f, 4.74f, 84);
                break;
            case LingCue.BrineWake:
                for (int i = -1; i <= 1; i += 2)
                {
                    var curl = low + new Vector2(i * 55 * fly, -88 * fly);
                    Arc(curl, new Vector2(42, 66) * fly, -.3f, 5.12f, 17, Sky, a, -(i * 1.36f + t));
                    Star(curl, 18 * fly, Pearl, a);
                }
                Spray(low, t, .54f, r * 1.39f, Sky, 19, -1.57f, 2.81f, 73);
                break;
            case LingCue.PearlScale:
                for (int i = -1; i <= 1; i++)
                    ScalePlate(new Vector2(139 + 11 * (1 - Abs(i)), 53 * i + 57 - 46 * fly), fly, -.86f + i * .39f, a);
                Star(new Vector2(165, 16), 35 * Hump(t / .59f), Silk, a, t);
                break;
            case LingCue.Piquant:
                var spice = new Vector2(132, 26);
                Prop(Part.Pepper, spice, 79 * fly, a, -fly * .56f);
                for (int i = -1; i <= 1; i++)
                {
                    var from = spice + new Vector2(43 * i, 82);
                    var top = from - new Vector2(0, (i == 0 ? 203 : 151) * fly);
                    Spear(from, top, 16 * a, Fade(Honey, a));
                    Star(top, 19 * fly, Silk, a);
                }
                break;
            case LingCue.StuffedTofu:
                for (int i = -1; i <= 1; i++)
                {
                    float puff = Pop((t - .091f * Abs(i)) / .31f);
                    if (puff <= .001f) continue;
                    var center = new Vector2(175 + i * 57, 82 - (96 - 57 * Abs(i)) * puff);
                    var x = new Vector2(32, 0) * puff;
                    var y = new Vector2(0, 16) * puff;
                    Glow(center, 59 * puff, Honey, a);
                    Quad(center - x, center - y, center + x, center + y, Fade(Silk, a), Fade(Pearl, a));
                    Quad(center - x, center + y, center + y * 2.42f, center - x + y * 1.42f, Fade(Honey, a), Fade(Silk, a));
                    Quad(center + x, center + y, center + y * 2.42f, center + x + y * 1.42f, Fade(Silk, a), Fade(Honey, a));
                    Disc(center, new Vector2(16, 10) * puff, Fade(Honey, a), Fade(Ember, a));
                    Petal(center - y * .61f, 12 * puff, -.41f, Leaf, a);
                    Star(center - y * 2.3f, 23 * Hump(t / .68f), Silk, a, -.15f);
                }
                break;
            case LingCue.PetalWind:
                for (int i = 0; i < 5; i++)
                {
                    float angle = i * Tau / 5 + t * 3;
                    var flower = hit + Dir(angle) * new Vector2(93, 46) * fly;
                    flower.Y -= t * 111;
                    Prop(Part.Blossom, flower, 61 * fly, a, angle, tint: Lilac);
                }
                Spray(hit, t, .55f, r * 1.41f, Rose, 13, -1.41f, 3.5f, 81, true);
                break;
        }
    }

    private void SplashOil(Vector2 p, float t, float a, float radius, Color color)
    {
        for (int i = 0; i < 9; i++)
        {
            var d = Dir(-.11f - i * .39f);
            var tip = p + d * (radius * (.58f + .73f * Noise(i)) * Out(t / .51f)) + new Vector2(0, t * t * 109);
            var bend = p.Lerp(tip, .55f) - new Vector2(0, 43);
            Stroke(p, bend, tip, 19 * a, color, a, Go(t, .07f, .41f));
            Disc(tip, Vector2.One * (11 * a), Fade(Honey, a), Fade(color, a));
        }
        Spray(p, t, .52f, radius, Honey, 13, -1.45f, 4.48f);
    }
}
