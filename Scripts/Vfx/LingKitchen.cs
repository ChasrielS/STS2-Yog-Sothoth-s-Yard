using Godot;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using YogSothothsYard.Scripts.Cooking;
using static System.MathF;

namespace YogSothothsYard.Scripts;

public partial class LingEffect
{
    private readonly List<(Texture2D Face, float Launch)> _dishes = [];
    private (Vector2? Point, Texture2D? Face)[] _cards = [];
    private Texture2D[] _ingredients = [];
    private Vector2? _pile;

    internal static LingEffect? OpenBasket(Creature cook)
    {
        var fx = Show(cook, LingCue.Feast);
        if (fx != null) fx._duration = float.MaxValue;
        return fx;
    }

    internal void Serve(string path)
    {
        if (!IsInstanceValid(this) || IsQueuedForDeletion()) return;
        float launch = Max(_age, _dishes.Count == 0 ? .24f : _dishes[^1].Launch + .084f);
        _dishes.Add((GD.Load<Texture2D>(path), launch));
    }

    internal void CloseBasket()
    {
        if (!IsInstanceValid(this) || IsQueuedForDeletion()) return;
        _duration = Max(_age + .45f, _dishes.Count == 0 ? .72f : _dishes[^1].Launch + 1.15f);
    }

    internal static void Harvest(Player owner, int spent, IReadOnlyList<CardModel> cards)
    {
        if (Show(owner.Creature, LingCue.Chop, spent) is not { } fx) return;
        fx._duration = 1.68f;
        fx._ingredients = cards.Take(16).Select(c => c.BigPortrait).ToArray();
        fx._stroke = cards.Count;
        if (LocalContext.IsMe(owner) && Entry.FindFoodPileButton() is { } button)
            fx._pile = button.GetGlobalTransformWithCanvas() * (button.Size * .5f);
    }

    internal static void Share(Creature cook, Creature diner, string dish)
    {
        if (Send(Hand(cook) ?? Center(cook), diner, LingCue.Share) is { } fx)
            fx._picture = GD.Load<Texture2D>(dish);
    }

    internal static void Recipe(Creature owner, IEnumerable<CardModel> ingredients, bool first, ModelId dishId)
    {
        if (Show(owner, LingCue.Recipe, first ? 1 : 0) is not { } fx) return;
        fx._ingredients = ingredients.Take(7).Select(c => c.BigPortrait).ToArray();
        if (HaaLouLingCookingRecipes.Get(dishId) is { } dish) fx._picture = GD.Load<Texture2D>(dish.SlotTexturePath);
    }

    internal static (Vector2? Point, Texture2D? Face)[] CollectHand(Player player, IReadOnlyList<CardModel> cards)
    {
        if (NCombatRoom.Instance is not { } room || !LocalContext.IsMe(player)) return [];
        var hand = room.Ui.Hand;
        var captured = cards.Select(card =>
            (hand.GetCard(card)?.GetGlobalTransformWithCanvas().Origin, (Texture2D?)card.BigPortrait)).ToArray();
        if (player.Creature.HasPower<CaiCongXinShengPower>()) return captured;

        // Exchange models still go through CardPileCmd. Replace only visible hand nodes
        // to avoid stacking an exhaust sound per card on top of the basket animation.
        foreach (var card in cards)
        {
            if (hand.GetCard(card) is not { } view || !hand.IsAncestorOf(view)) continue;
            hand.Remove(card);
            view.QueueFreeSafely();
        }
        return captured;
    }

    internal static void Exchange(Creature cook, (Vector2? Point, Texture2D? Face)[] hand, IReadOnlyList<CardModel> added)
    {
        if (Show(cook, LingCue.Exchange) is not { } fx) return;
        fx._cards = hand;
        fx._ingredients = added.Take(12).Select(c => c.BigPortrait).ToArray();
        if (hand.Length > 0 && Entry.FindFoodPileButton() is { } button)
            fx._pile = button.GetGlobalTransformWithCanvas() * (button.Size * .5f);
    }

    internal static void Debt(Creature owner, int count, bool discard)
    {
        if (Show(owner, LingCue.Debt, count) is not { } fx || NCombatRoom.Instance is not { } room) return;
        if (owner.Player is { } player && LocalContext.IsMe(player))
        {
            Control destination = discard ? room.Ui.DiscardPile : room.Ui.DrawPile;
            fx._pile = destination.GetGlobalTransformWithCanvas() * (destination.Size * .5f);
        }
    }

    internal static void Fortune(Creature owner, LingCue kind, string? dish = null)
    {
        if (Show(owner, kind) is not { } fx) return;
        if (dish != null) fx._picture = GD.Load<Texture2D>(dish);
        if (owner.GetVfxContainer() is { } layer)
        {
            foreach (var other in layer.GetChildren())
                if (other is LingEffect item && item != fx && item._target == owner &&
                    item._cue is LingCue.FortuneDish or LingCue.FortuneEnergy or LingCue.FortuneKnife)
                    fx._stroke++;
        }
    }

    // Project the actual food portrait onto a circular porcelain inset. The card frame and
    // square border never travel with it. Coordinates here are local to the combat canvas.
    private void Food(Texture2D? image, Vector2 p, float diameter, float a, float angle = 0)
    {
        if (image == null || diameter <= 1 || a <= .01f) return;
        Glow(p, diameter * .91f, Honey, a * .71f);
        Disc(p, Vector2.One * diameter * .56f, Fade(Pearl, a), Fade(Honey, a), steps: 28);
        Flush();
        const int slices = 24;
        Span<Vector2> points = stackalloc Vector2[slices];
        Span<Vector2> uv = stackalloc Vector2[slices];
        float aspect = image.GetWidth() / (float)image.GetHeight();
        for (int i = 0; i < slices; i++)
        {
            Vector2 d = Dir(i * Tau / slices);
            points[i] = p + d.Rotated(angle) * diameter * .5f;
            uv[i] = Vector2.One * .5f + d * new Vector2(.47f / aspect, .47f);
        }
        DrawPolygon(points, stackalloc Color[] { Fade(White, a) }, uv, image);
    }

    private void Flame(Vector2 hearth, float t, float height, float alpha, bool blue)
    {
        float h = height * (.23f + .77f * Out(t / .146f)) * (.97f + .055f * Sin(t * 35));
        Color bottom = blue ? Blue : Ember;
        Color edge = blue ? Sky : Honey;
        Glow(hearth - new Vector2(0, h * .4f), h, bottom, alpha);
        for (int i = 0; i < 13; i++)
        {
            float phase = Noise(i + 3) * Tau;
            float u = (t * 2.6f + Noise(i + 7)) % 1;
            float lane = (i - 6) / 6f;
            var p = hearth + new Vector2(lane * h * .57f, -h * u * .18f);
            float rise = (.8f - .47f * Abs(lane)) * (.76f + u * .53f);
            var tip = p + new Vector2(h * (.14f * Sin(phase + u * 3) - lane * .19f), -h * rise);
            var control = p.Lerp(tip, .5f) + new Vector2(Cos(phase + t * 17) * h * .33f, 0);
            float w = h * (.16f + .098f * Cos(phase));
            float a = alpha * Hump(u);
            Stroke(p, control, tip, w * 1.52f, bottom, a, steps: 13);
            Stroke(p, control, tip, w, edge, a, 0, .78f, steps: 10);
            Stroke(p, control, tip, w * .54f, Pearl, a, 0, .54f, steps: 8);
        }
        Disc(hearth, new Vector2(h * .66f, h * .16f), Fade(Pearl, alpha), Fade(edge, 0));
    }
    private void Vapour(Vector2 origin, float t, float alpha, float size)
    {
        for (int i = 0; i < 5; i++)
        {
            float f = (t * 1.38f + Noise(i + 19)) % 1;
            var p = origin + new Vector2((i - 2) * 23 * size, -f * 143 * size);
            float width = size * (36 + 73 * f);
            float a = alpha * Hump(f);
            var c = p + new Vector2(11 * Sin(t * 6 + i), 0);
            Disc(c, new Vector2(width * .8f, width * .44f), Fade(Pearl, a * .36f), Fade(Silk, 0));
            Prop(Part.Cloud, c, (i % 2 == 0 ? 1 : -1) * width, a * .58f, -.26f * Sin(t * 7 + i));
        }
    }

    private void PaintKitchen(float t)
    {
        float a = Go(t, -.022f, .13f) * (1 - Go(t, _duration - .34f, _duration));
        var hand = new Vector2(139, 46);
        switch (_cue)
        {
            case LingCue.StoveFire:
                {
                    float size = Pop(t / .26f);
                    var p = hand + new Vector2(103, 10 + 29 * (1 - size));
                    Glow(p, 179, Ember, a * .94f);
                    Prop(Part.Wok, p, 215 * size, a, .06f * Sin(t * 11));
                    Flame(p + new Vector2(0, 65), t, 146 + 47 * Hump(2 * t), a, false);
                    var pivot = p + new Vector2(-101, 18);
                    Prop(Part.Fan, pivot, 107, a, -.19f + .51f * Sin(19 * t), pivot: new Vector2(.15f, .92f));
                    Spray(p, t, .9f, 184, Honey, 24, -1.44f, 2.7f, -65);
                    break;
                }
            case LingCue.Steam:
                Vapour(hand - new Vector2(0, 80), t, a, 1.41f);
                Spray(hand, t, 1.05f, 221, Pearl, 15, -1.72f, 1.45f, -44);
                break;
            case LingCue.KnifeWork:
            case LingCue.Chop:
                Prep(hand, t, a, _cue == LingCue.Chop);
                break;
            case LingCue.Spices:
                {
                    var p = hand + new Vector2(58, 59 - 47 * Hump(t / .8f));
                    Glow(p, 141, Honey, a, .78f);
                    Prop(Part.Spices, p, 142 * Pop(t / .14f), a, -.13f + .31f * Go(t, .088f, .38f));
                    for (int i = 0; i < 5; i++)
                    {
                        float u = Ramp(t, i * .037f, .51f + i * .037f);
                        var into = p + new Vector2(178 + i * 21, -211 + i * 32);
                        var elbow = p + new Vector2(76 + i * 11, -259 + i * 37);
                        Stroke(p, elbow, into, 16, Flavors[i], a, Go(u, .24f, 1), Out(u));
                        Spray(Bow(p, elbow, into, u), t - i * .037f, .59f, 65, Flavors[i], 7, -.44f, 2.92f, 28, true);
                    }
                    break;
                }
            case LingCue.Feast:
                {
                    float open = Out(Ramp(t, .095f, .38f));
                    var p = hand + new Vector2(68, 39 - 41 * Hump(t * .81f) + 6 * Sin(6 * t));
                    Glow(p, 196, Honey, a);
                    Prop(Part.Basket, p, 193 * Pop(t / .22f), a);
                    Vapour(p - new Vector2(0, 28), t, open * a, 1.36f);
                    Prop(Part.Lid, p + new Vector2(94 * open, -33 - 140 * open - 57 * Hump(open)), 197 * Pop(t / .22f), a * (1 - Go(t, .21f, .72f)), open * .96f);
                    for (int i = 0; i < _dishes.Count; i++)
                    {
                        float age = t - _dishes[i].Launch;
                        if (age is < 0 or > 1.061f) continue;
                        int n = _dishes.Count;
                        float angle = -1.39f + .37f * Sin(i * 2.4f);
                        Vector2 point = p + Dir(angle) * 213 * Out(age / .56f) + new Vector2(0, -38 * Hump(age / .54f) + Sin(7 * t + i) * 7);
                        Food(_dishes[i].Face, point, (n > 5 ? 76 : 94) * Pop(age / .23f), a * (1 - Go(age, .68f, 1.06f)), angle * .069f);
                        Spray(point, age - .173f, .62f, 93, Silk, 9, gravity: 61);
                    }
                    break;
                }
            case LingCue.Recipe:
            case LingCue.Exchange:
                Pantry(hand, t, a);
                break;
            case LingCue.Debt:
                Ledger(hand + new Vector2(74, 26), t, a);
                break;
            default:
                FortuneReveal(hand + new Vector2(93, 35), t, a);
                break;
        }
    }


    private void Prep(Vector2 hand, float t, float a, bool harvest)
    {
        var p = hand + new Vector2(68, 38);
        float appear = Pop(t / .205f);
        float rhythm = (Max(0, t - .056f) * 4.27f) % 1;
        float raise = Hump(rhythm) * (1 - Go(t, .55f, .818f));
        Glow(p, 181, Honey, a, .46f);
        Prop(Part.Board, p, 216 * appear, a, -.22f, .73f);
        for (int i = 0; i < 8; i++)
        {
            float u = Ramp(t, .142f + i * .064f, .51f + i * .057f);
            var part = p + new Vector2(22 + i * 5 + 88 * u, -21 - Hump(u) * (82 + i * 8));
            var color = harvest ? Flavors[(i + 2) % 3] : Silk;
            Disc(part, new Vector2(18, 10), Fade(Pearl, a), Fade(color, a), u * 4);
            if (harvest) Petal(part, new Vector2(11, 9).Length(), u * 7, Flavors[(i + 2) % 3], a);
        }
        var wrist = p + new Vector2(-61, -51 - raise * 56);
        Prop(Part.Cleaver, wrist, 133 * appear, a, -raise * .77f, pivot: new Vector2(.11f, .36f));
        Star(p + new Vector2(14, -25), 46 * Pow(1 - raise, 2), Pearl, a, -.46f);
        if (harvest)
        {
            var basket = p + new Vector2(139, -33 - 11 * Sin(t * 7));
            Prop(Part.Harvest, basket, 137 * appear, a, -.083f);
            var dest = _pile is { } screen ? GetGlobalTransformWithCanvas().AffineInverse() * screen : basket;
            for (int i = 0; i < _ingredients.Length; i++)
            {
                float age = t - .17f - i * .032f;
                if (age <= 0 || age > .97f) continue;
                float lift = Sat(age / .346f);
                float fly = Go(age, .343f, .94f);
                Vector2 from = p + new Vector2(24, -26);
                var crest = from + new Vector2(49 + 67 * Noise(2 * i), -261 + 107 * Noise(3 * i));
                var stop = basket + new Vector2((i % 3 - 1) * 26, -22);
                var arc = stop.Lerp(dest, .44f) + new Vector2(81, 48 + (i % 3) * 29);
                var pos = lift < 1 ? Bow(from, crest, stop, lift) : Bow(stop, arc, dest, fly);
                Stroke(from, crest, stop, 9, Flavors[i % 5], a, Go(age, .11f, .355f), lift);
                if (_pile != null) Stroke(stop, arc, dest, 7, Silk, .59f * a, Go(fly, .32f, 1), fly);
                Food(_ingredients[i], pos, 52 * Pop(lift * 2.6f) * (1 - fly * .51f), a * (1 - Go(fly, .79f, 1)), (i % 3 - 1) * .34f * (1 - fly));
            }
            if (_stroke > 0 && t > .26f)
            {
                var at = basket + new Vector2(36, -84);
                Flush();
                if (Transform.X.X < 0)
                {
                    DrawSetTransform(at, 0, new Vector2(-1, 1));
                    at = new Vector2(-60, 0);
                }
                DrawStringOutline(ThemeDB.FallbackFont, at, "+" + _stroke, HorizontalAlignment.Left, -1, 37, 9, Fade(Ink, a));
                DrawString(ThemeDB.FallbackFont, at, "+" + _stroke, HorizontalAlignment.Left, -1, 37, Fade(Silk, a));
                DrawSetTransform(O);
            }
            Spray(p, t, .91f, 173, Flavors[2], 13 + Math.Min(6, _level), -.89f, 1.77f, 119, true);
        }
        else
        {
            for (int i = 0; i < 3; i++)
                Slash(p + new Vector2(35 + i * 9, -67), t - .186f - i * .23f, 1.17f, 89, 16, -15, Pine, Foam, .22f);
        }
    }

    private void Pantry(Vector2 hand, float t, float a)
    {
        bool exchange = _cue == LingCue.Exchange;
        var shelf = hand + new Vector2(105, 9);
        var inverse = GetGlobalTransformWithCanvas().AffineInverse();
        var destination = _pile is { } pixel ? inverse * pixel : hand + new Vector2(-113, 26);
        if (exchange)
        {
            for (int i = 0; i < _cards.Length; i++)
            {
                var face = _cards[i].Face;
                if (face == null || _cards[i].Point is not { } loc) continue;
                var source = inverse * loc;
                float q = Go(t, i * .032f, .43f + i * .032f);
                var p = Bow(source, source.Lerp(shelf, .6f) - new Vector2(0, 96), shelf, q);
                if (q >= 1) continue;
                Glow(p, 64, Honey, a);
                Stamp(face, new Rect2(O, face.GetSize()), p, 83 * (1 - q * .68f), a * (1 - q * q), q * 1.31f);
            }
            Prop(Part.Harvest, shelf, 151 * Pop(t / .29f), a, -.09f * Sin(12 * t));
        }
        else
        {
            if (_level > 0) Prop(Part.Scroll, shelf + new Vector2(-95, -112), 101, a * (1 - Go(t, .35f, .8f)), -.21f);
            Prop(Part.Ledger, shelf, 225 * Pop(t / .36f), a);
            Glow(shelf, 188, Honey, a, .79f);
        }
        int n = _ingredients.Length;
        for (int i = 0; i < n; i++)
        {
            float u = exchange ? Go(t, .42f + i * .033f, .92f + i * .033f) : Go(t, .056f + i * .037f, .74f + i * .036f);
            float dx = (i - (n - 1) * .5f);
            Vector2 src = exchange ? shelf : shelf + new Vector2(dx * 72, -148);
            var dest = exchange ? destination : shelf;
            var middle = src.Lerp(dest, .42f) + new Vector2(dx * 34, exchange ? 61 + Abs(dx) * 19 : -87);
            var item = Bow(src, middle, dest, u);
            var color = Flavors[i % 5];
            Stroke(src, middle, dest, 13, color, .83f * a, Go(u, .24f, 1), u);
            if (u < 1) Food(_ingredients[i], item, 59 * (.67f + Hump(u) * .49f), a * (1 - Go(u, .93f, 1)), dx * .22f);
            if (exchange && u >= 1) Star(dest, 31 * (1 - Go(t, .92f + i * .033f, 1.16f + i * .033f)), Silk, a);
        }
        if (!exchange)
        {
            float reveal = Pop(Ramp(t, .63f, 1.06f));
            var dish = shelf - new Vector2(0, reveal * 75);
            Food(_picture, dish, 145 * reveal, a);
            Spray(dish, t - .65f, .72f, 161, Honey, 19, gravity: 64, petals: true);
        }
    }

    private void Ledger(Vector2 p, float t, float a)
    {
        var dest = _pile is { } pixel ? GetGlobalTransformWithCanvas().AffineInverse() * pixel : new Vector2(-156, 104);
        Prop(Part.Ledger, p, 181 * Pop(t / .26f), a, .087f);
        float coin = Out(t / .36f);
        Prop(Part.Coin, p + new Vector2(-28, -22 - 118 * (1 - coin)), 59, a * (1 - Go(t, .46f, .76f)), t * 8);
        Star(p, 74 * Hump(Go(t, .21f, .54f)), Silk, a, -.61f);
        for (int i = 0; i < Min(_level, 6); i++)
        {
            float q = Go(t, .29f + i * .042f, .95f + i * .042f);
            var m = p.Lerp(dest, .5f) + new Vector2(41, dest.X < 0 ? 35 + i * 17 : -179 - i * 32);
            Stroke(p, m, dest, 14, Iris, a, Go(q, .37f, 1), q);
            Prop(Part.Curse, Bow(p, m, dest, q), 62, a * (1 - Go(q, .9f, 1)), q * Tau - .62f);
        }
    }

    private void FortuneReveal(Vector2 at, float t, float a)
    {
        var p = at + new Vector2(78 * (_stroke % 4), -11 - 96 * (_stroke / 4));
        float u = Out(Ramp(t, .16f, .6f));
        var reveal = p - new Vector2(0, u * 96);
        Split(Part.Curse, p, 104, t, 1);
        Glow(reveal, 156, Honey, a * u);
        for (int i = 0; i < 8; i++)
        {
            var n = Dir(i * Tau / 8 + t);
            Spear(reveal + n * 41, reveal + n * (58 + 76 * Hump(u)), 19, Fade(Silk, Hump(u)));
        }
        switch (_cue)
        {
            case LingCue.FortuneDish: Food(_picture, reveal, 118 * u, a); break;
            case LingCue.FortuneKnife: Blade(reveal + new Vector2(-24, 38), -.9f, 142 * u, a, Foam, Sin(t * 7)); break;
            case LingCue.FortuneEnergy:
                Disc(reveal, Vector2.One * 44 * u, Fade(Foam, a), Fade(Pine, a));
                Arc(reveal, Vector2.One * 48 * u, 0, Tau, 6, Honey, a, core: 1);
                Star(reveal, 38 * u, Silk, a, -.29f, 1.44f);
                break;
        }
        Spray(reveal, t - .17f, .62f, 145, Honey, 16, petals: true);
    }
}
