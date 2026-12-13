using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using YogSothothsYard.Scripts.Cooking;
using YogSothothsYard.Scripts.UI;
using static System.MathF;

namespace YogSothothsYard.Scripts;

public partial class LingEffect
{
    private Vector2[] _stoves = [];

    internal static void Order(Player cook, CookingDishDefinition dish, LingCue cue, int previousCount)
    {
        if (Show(cook.Creature, cue) is not { } fx) return;
        fx._picture = GD.Load<Texture2D>(dish.SlotTexturePath);
        var slots = HaaLouLingCookingService.GetState(cook).Slots;
        // A dish with zero turns is served immediately. A previously queued copy
        // of the same recipe must not light up in its place.
        if (slots.Count > previousCount && slots[^1].DishModelId == dish.DishModelId)
            fx._pile = NCookingQueueDisplay.SlotCenter(cook, slots.Count - 1);
        if (cook.Creature.GetVfxContainer() is { } parent)
            foreach (var child in parent.GetChildren())
                if (child is LingEffect earlier && earlier != fx && earlier._cue == cue && earlier._target == cook.Creature &&
                    !earlier.IsQueuedForDeletion()) fx._stroke++;
    }

    internal static void Busy(Player cook, IReadOnlyList<CookingSlot> slots)
    {
        if (Show(cook.Creature, LingCue.Busy, slots.Count) is { } fx) fx.DishSet(slots);
    }

    internal static void Plate(Player cook, IEnumerable<CookingSlot> ready)
    {
        if (Show(cook.Creature, LingCue.Plating) is { } fx) fx.DishSet(ready);
    }

    private void DishSet(IEnumerable<CookingSlot> dishes)
    {
        _ingredients = dishes.Take(6).Select(s => HaaLouLingCookingRecipes.Get(s.DishModelId))
            .OfType<CookingDishDefinition>().Select(dish => GD.Load<Texture2D>(dish.SlotTexturePath)).ToArray();
    }

    internal static void Stoke(Player cook, int count)
    {
        int active = Math.Min(count, HaaLouLingCookingService.GetState(cook).Slots.Count);
        if (active <= 0 || Show(cook.Creature, LingCue.Stoking) is not { } fx) return;
        var local = fx.GetGlobalTransformWithCanvas().AffineInverse();
        fx._stoves = Enumerable.Range(0, Math.Min(6, active)).Select(i => NCookingQueueDisplay.SlotCenter(cook, i))
            .OfType<Vector2>().Select(point => local * point).ToArray();
    }

    internal static void Dine(Creature cook, Creature diner)
    {
        if (cook == diner) Show(cook, LingCue.Table);
        else Send(Hand(cook) ?? Center(cook), diner, LingCue.Helpings);
    }

    private void PaintBanquet(float t)
    {
        float a = 1 - Go(t, _duration - .34f, _duration);
        var p = new Vector2(192, 61);
        switch (_cue)
        {
            case LingCue.Hearth:
            case LingCue.Burner:
            case LingCue.Kindle:
                LightStove(p + new Vector2(_cue == LingCue.Burner ? 0 : 59, 0), t, a);
                break;
            case LingCue.Stoking:
                for (int i = 0; i < _stoves.Length; i++)
                {
                    var to = _stoves[i];
                    float age = t - .037f * i;
                    if (age <= 0) continue;
                    float u = Go(age, 0, .39f);
                    var from = new Vector2(82, 52);
                    var bend = to.Lerp(from, .48f) + new Vector2(170, -127);
                    Stroke(from, bend, to, 13, Ember, a, Go(age, .163f, .5f), u);
                    Stroke(from, bend, to, 6, Silk, a, Go(age, .127f, .46f), u);
                    var coal = Bow(from, bend, to, u);
                    Glow(coal, 49, Honey, a);
                    Star(coal, 19, White, a, t * 8);
                    Spray(to, age - .31f, .39f, 73, Honey, 9, -1.62f, 3.7f);
                }
                break;
            case LingCue.Cookware:
                Cookware(p + new Vector2(80, 0), t, a);
                break;
            case LingCue.Busy:
                Juggle(p + new Vector2(54, 0), t, a);
                break;
            case LingCue.QuickDish:
            case LingCue.Menu:
                Ticket(p, t, a);
                break;
            case LingCue.Plating:
                LiftLid(p, t, a);
                break;
            case LingCue.Plenty:
                CloudRice(p, t, a);
                break;
            case LingCue.Table:
            case LingCue.Helpings:
                Supper(p, t, a);
                break;
        }
    }

    private void LightStove(Vector2 p, float t, float a)
    {
        bool stoke = _cue == LingCue.Kindle;
        bool extra = _cue == LingCue.Burner;
        int count = stoke || extra ? 1 : 2;
        for (int i = 0; i < count; i++)
        {
            float age = t - i * .19f;
            if (age < 0) continue;
            float set = Pop(age / .28f), ignite = Go(age, .051f, .29f);
            var stove = p + new Vector2((i - (count - 1) * .5f) * 124 + (extra ? -332 : 0), -92 * (1 - set) + 14);
            float size = (stoke ? 156 : 122) * set;
            Glow(stove, 141 * ignite, Ember, a);
            Prop(Part.Stove, stove, size, a, (.47f - set * .47f) * (i % 2 == 0 ? -1 : 1));
            var fire = stove - new Vector2(0, size * .19f);
            Flame(fire, age, (stoke ? 157 : 118) * ignite, a, false);
            Spray(fire, age - .14f, .64f, 146, Honey, 17, -1.5f, 2.42f, -15);
            if (stoke)
            {
                float gust = Sin(17 * t);
                var at = fire + new Vector2(-101, 41);
                Prop(Part.Fan, at, 101 * set, a, -.63f + .47f * gust, pivot: new Vector2(.19f, .93f));
                for (int j = 0; j < 3; j++)
                {
                    var origin = at + new Vector2(15, -87 + j * 16);
                    Stroke(origin, origin + new Vector2(41, 28), origin + new Vector2(95, 10), 6,
                        Pearl, a * Hump((t * 2.7f + j * .07f) % 1));
                }
            }
            if (extra) Star(fire - new Vector2(0, 95), 39 * Hump(t / .68f), Silk, a, .19f);
        }
    }

    private void Cookware(Vector2 p, float t, float a)
    {
        for (int i = 0; i < 4; i++)
        {
            var prop = i switch { 0 => Part.Wok, 1 => Part.Rice, 2 => Part.Lid, _ => Part.Ladle };
            float fly = Ramp(t - .073f * i, 0, .61f);
            float angle = (i - 1.5f) * .45f;
            var landing = p + new Vector2(43 * (i - 1.5f), 25 - 27 * i);
            var crest = p + Dir(-1.57f + angle) * (303 + 29 * i);
            var center = Bow(p, crest, landing, fly);
            Stroke(p, crest, landing, 7, Silk, a, fly * fly, fly);
            Prop(prop, center, (i == 0 ? 167 : 112) * Pop(fly * 3), a, angle * .31f + Tau * (1 - Out(fly)));
            Star(center + new Vector2(33, -39), 23 * Hump(fly), Pearl, a, 3 * t);
        }
        Spray(p, t - .62f, .53f, 143, Honey, 17, -1.51f, 3.65f, 69);
    }

    private void Juggle(Vector2 p, float t, float a)
    {
        float lift = Pop(t / .27f);
        var hub = p - new Vector2(0, lift * 72);
        var orbit = new Vector2(121, 83) * lift;
        Arc(hub, orbit, t * 5, t * 5 + 5.94f, 13, Honey, a, -.28f);
        for (int i = 0; i < 3; i++)
        {
            float angle = -1.88f + i * Tau / 3 + t * 6.1f;
            var utensil = i == 0 ? Part.Wok : i == 1 ? Part.Ladle : Part.Scroll;
            var pos = hub + (Dir(angle) * orbit).Rotated(-.28f);
            Prop(utensil, pos, 81 * lift, a, angle + 2.31f);
            Star(pos + new Vector2(32, 11), 18 * lift, Silk, a, angle);
        }
        for (int i = 0; i < _ingredients.Length; i++)
        {
            float fill = Go(t - i * .027f, .16f, .57f);
            var pos = hub + Dir(-t * 2 + i * Tau / _ingredients.Length) * (_ingredients.Length > 1 ? 51 * fill : 0);
            Food(_ingredients[i], pos, (_ingredients.Length == 1 ? 91 : 58) * fill, a);
        }
        if (_level > 0) Spray(hub, t - .37f, .6f, 166, Honey, 19, -2.13f, 4.3f, -7);
    }
    private void Ticket(Vector2 p, float t, float a)
    {
        bool menu = _cue == LingCue.Menu;
        float pop = Pop(t / .26f);
        p.X += 96 * (_stroke % 2);
        if (menu)
        {
            float open = Go(t, .034f, .32f);
            Prop(Part.Cookbook, p, 123 * pop, a * (1 - open), -.26f - open * .53f);
            Prop(Part.Ledger, p, 208 * open, a, -.13f);
            for (int i = 0; i < 3; i++)
            {
                float u = Ramp(t, .118f + i * .066f, .416f + i * .066f);
                var root = p + new Vector2(0, 45);
                var corner = p + new Vector2(93 * Cos(u * PI), -72 - Hump(u) * 27);
                Quad(root, root + new Vector2(92 * Cos(u * PI), -9), corner, p - new Vector2(5, 77),
                    Fade(Silk, Hump(u) * a), Fade(Pearl, Hump(u) * a));
            }
        }
        else
        {
            for (int i = 0; i < 4; i++)
            {
                float toss = Ramp(t, .028f * i, .43f + i * .039f);
                var pos = p + new Vector2((i - 1.5f) * 66, -161 - 42 * Noise(i)) * Hump(toss);
                Prop(Garnish(i), pos, 56 * Hump(toss), a, .66f * i - 4 * toss);
            }
            Prop(Part.Wok, p + new Vector2(0, -27 * Hump(t / .49f)), 163 * pop, a, .31f * Sin(12 * t));
            Vapour(p, t, a, .91f);
        }
        float send = Go(t, .584f, 1.09f);
        var from = p - new Vector2(0, 93);
        var end = _pile is { } canvas ? GetGlobalTransformWithCanvas().AffineInverse() * canvas : from - new Vector2(0, 66);
        var via = from + new Vector2(102, -203);
        var posDish = Bow(from, via, end, send);
        Stroke(from, via, end, 11, menu ? Foam : Honey, a, send * send, send);
        Food(_picture, posDish, 101 * Pop((t - .23f) / .261f) * (1 - send * .56f), 1 - Go(send, .84f, 1));
        Spray(from, t - .29f, .47f, 109, Silk, 12, -1.57f, 4.8f);
        Star(end, 34 * Hump(Go(t, .863f, 1.15f)), White, 1, .31f);
    }

    private void LiftLid(Vector2 p, float t, float a)
    {
        float lift = Out((t - .111f) / .46f);
        float jump = Hump(Go(t, .082f, .56f));
        Glow(p, 117, Ember, a);
        Prop(Part.Wok, p, 162 * Pop(t / .15f), a, -.12f * jump);
        Vapour(p, t + .24f, lift * a, 1.38f);
        var lid = p + new Vector2(146 * lift, -18 - 91 * lift - 98 * jump);
        Prop(Part.Lid, lid, 178 * Pop(t / .15f), a * (1 - Go(t, .32f, .78f)), 1.16f * lift, .81f);
        for (int j = 0; j < _ingredients.Length; j++)
        {
            float rise = Pop((t - .121f - j * .05f) / .35f);
            var dish = p + new Vector2((j - (_ingredients.Length - 1) * .5f) * 70, -125 - 18 * (j % 2)) * rise;
            Food(_ingredients[j], dish, (_ingredients.Length > 2 ? 71 : 113) * rise, a, .32f * (rise - 1));
            Star(dish - new Vector2(39, 27), 29 * rise, White, a, t * 3);
        }
        Spray(p, t - .141f, .84f, 216, Silk, 23, -1.42f, 2.66f, 82, true);
    }

    private void CloudRice(Vector2 p, float t, float a)
    {
        float gather = Go(t, .09f, .67f);
        var above = p - new Vector2(0, 94);
        Prop(Part.Wok, p, 181 * Pop(t / .27f), a);
        Vapour(p, t, a, 1.27f);
        for (int i = 0; i < 19; i++)
        {
            float angle = i * Tau / 19 + 4 * gather;
            var start = above + new Vector2(148, 117) * Dir(angle);
            var grain = start.Lerp(above, gather);
            Petal(grain, 9 + 5 * Noise(i), angle + t * 3, Pearl, a * Hump(gather), .41f);
            Glow(grain, 16, Foam, a * Hump(gather));
        }
        Glow(above, 159, Honey, a * Hump(Go(t, .293f, .853f)));
        float filled = Pop((t - .38f) / .42f);
        Prop(Part.Rice, above - new Vector2(0, 8 * Sin(t * 7)), 136 * filled, a, .21f - .21f * filled);
        Spray(above, t - .51f, .68f, 147, Foam, 18, -1.62f, 4.52f, 76);
    }

    private void Supper(Vector2 p, float t, float a)
    {
        if (_cue == LingCue.Helpings)
        {
            p.X = 126;
            float u = Go(t, 0, .57f);
            var elbow = new Vector2((_source.X + p.X) * .5f, Min(-329, _source.Y - 246));
            var dish = Bow(_source, elbow, p, u);
            Stroke(_source, elbow, p, 12, Honey, a, u * u, u);
            Prop(Part.Shrimp, dish, 114 * Pop(t / .16f), a, .14f * Sin(u * 7));
        }
        else
        {
            // The front player in co-op stands beside the played card. Slide the
            // serving tray below the card text and leave the health bar uncovered.
            var tray = new Vector2(p.X + 31, _floor - 56);
            float size = Pop(t / .28f);
            var axes = new Vector2(154, 44) * size;
            Disc(tray, axes, Fade(new Color("a76542"), a), Fade(new Color("462632"), a), steps: 40);
            Arc(tray, axes, 0, Tau, 6, Honey, a, core: 1);
            for (int i = 0; i < 3; i++)
            {
                var dish = i == 0 ? Part.Rice : i == 1 ? Part.Roast : Part.Shrimp;
                var seat = tray + new Vector2((i - 1) * 84, i == 1 ? -39 : -16);
                float set = Pop((t - i * .078f) / .32f);
                Prop(dish, seat - new Vector2(0, (1 - set) * 102), 117 * set, a, -.24f * (1 - set));
            }
            Vapour(tray - new Vector2(0, 71), t, a * .79f, 1.14f);
        }
        for (int i = 0; i < 4; i++)
        {
            float u = Ramp(t, .27f + i * .066f, _duration - .159f + .052f * i);
            var heart = p + new Vector2(59 * (i - 1.5f) + 14 * Sin(i + u * Tau), -48 - 149 * u);
            float r = (11 + Noise(i + 8) * 6) * Hump(u);
            Glow(heart, 4 * r, Rose, .9f);
            for (int side = -1; side <= 1; side += 2)
                Disc(heart + new Vector2(side * .59f, -.31f) * r, Vector2.One * r * .75f, Fade(Pearl, a), Fade(Rose, a));
            Tri(heart + new Vector2(-1.21f, 0) * r, heart + new Vector2(1.21f, 0) * r,
                heart + new Vector2(0, 1.39f) * r, Fade(Rose, a));
            Star(heart - new Vector2(.5f, .51f) * r, r * .61f, White, a);
        }
    }
}
