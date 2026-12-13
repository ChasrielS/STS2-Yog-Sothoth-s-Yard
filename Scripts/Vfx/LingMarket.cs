using Godot;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using static System.MathF;

namespace YogSothothsYard.Scripts;

public partial class LingEffect
{
    // Present the accepted cards, including real bonus copies. Large harvests keep
    // one representative of each food and the exact total without a node per card.
    internal static void Stock(Player owner, LingCue cue, IReadOnlyList<CardModel> gained, LingEffect? stove = null,
        IReadOnlyList<CardModel>? originals = null)
    {
        if (gained.Count == 0) return;
        var fx = IsInstanceValid(stove) && !stove!.IsQueuedForDeletion() ? stove : Show(owner.Creature, cue);
        if (fx == null) return;
        fx._level = gained.Count;
        fx._tally = "+" + gained.Count;
        fx._ingredients = gained.DistinctBy(food => food.Id).Take(18).Select(food => food.BigPortrait).ToArray();
        if (originals != null)
            fx._originals = originals.DistinctBy(food => food.Id).Take(8).Select(food => food.BigPortrait).ToArray();
        fx._pulse = fx._age;
        fx._duration = fx._age + (cue switch
        {
            LingCue.ProtectStove or LingCue.Refill or LingCue.Restock => 1.06f,
            LingCue.Market or LingCue.Ancient => 1.71f,
            _ => 1.5f
        });
        if (LocalContext.IsMe(owner) && Entry.FindFoodPileButton() is { } button)
            fx._pile = button.GetGlobalTransformWithCanvas() * (button.Size * .5f);
    }

    private Texture2D[] _originals = [];
    private string _tally = "";

    private void StoreFood(Vector2 center, float t, float a)
    {
        if (_ingredients.Length == 0) return;
        var end = _pile is { } canvas ? GetGlobalTransformWithCanvas().AffineInverse() * canvas : center - new Vector2(73, 32);
        float life = _duration - _pulse;
        float land = life - .06f;
        float show = life - .96f;
        int n = _ingredients.Length;
        int columns = Math.Min(6, n);
        float diameter = n switch { > 6 => 47, > 3 => 57, _ => 66 };
        float spacing = diameter * 1.16f;
        center.X = Max(center.X, 98 + columns * spacing * .5f);
        float spread = Min(.2f, (n - 1) * .053f);
        for (int i = 0; i < n; i++)
        {
            int row = i / columns;
            int length = Math.Min(columns, n - row * columns);
            float lane = i % columns - (length - 1) * .5f;
            float stagger = spread * i / Math.Max(1, n - 1);
            float rise = Pop((t - show - stagger) / .245f);
            if (rise <= .001f) continue;
            float fly = Go(t, land - .51f + stagger, land - spread * .38f + stagger * .38f);
            var pos = center + new Vector2(lane * spacing, -row * spacing + Abs(lane) * 2 - 43) * rise;
            var bend = pos.Lerp(end, .46f) + new Vector2(89 + lane * 39, lane * 24 + 61);
            var food = Bow(pos, bend, end, fly);
            if (_pile != null) Stroke(pos, bend, end, 6, Silk, a * .56f, Go(fly, .18f, 1), fly);
            Food(_ingredients[i], food, diameter * rise * (1 - fly * .71f),
                a * (1 - Go(fly, .76f, 1)), lane * (1 - fly) * .14f);
        }
        float count = Hump(Go(t, show, show + .71f));
        if ((_level > 1 || _cue is LingCue.Forage or LingCue.Uncanny) && count > .001f)
            Tally(center + new Vector2(85, 36 - count * 9), a * Min(1, count * 2));
    }

    private void Tally(Vector2 p, float opacity)
    {
        Flush();
        DrawSetTransform(p, 0, new Vector2(Transform.X.X < 0 ? -1 : 1, 1));
        DrawStringOutline(ThemeDB.FallbackFont, O, _tally, HorizontalAlignment.Left, -1, 38, 9, Fade(Ink, opacity));
        DrawString(ThemeDB.FallbackFont, O, _tally, HorizontalAlignment.Left, -1, 38, Fade(Silk, opacity));
        DrawSetTransform(O);
    }

    private void PaintMarket(float t)
    {
        var p = new Vector2(186, 65);
        float a = 1 - Go(t, _duration - .41f, _duration - .044f);
        float pop = Pop(t / .32f);
        switch (_cue)
        {
            case LingCue.Ancient: AncientBlessing(p + new Vector2(48, 0), t, a); break;
            case LingCue.Forage: BambooGrove(p + new Vector2(69, 0), t, a); break;
            case LingCue.Market: MarketRush(p, t, a); break;
            case LingCue.Shopping:
            {
                var bag = p + new Vector2(-12, 18 * (1 - pop));
                Prop(Part.Hamper, bag, 149 * pop, a, -.18f * Hump(t / .71f));
                for (int i = 0; i < 5; i++)
                {
                    float u = Ramp(t, .045f + i * .07f, .58f + i * .075f);
                    var coin = Bow(bag - new Vector2(113, 51), bag + new Vector2(-102 + i * 41, -247), bag + new Vector2(133, -7), u);
                    Prop(Part.Coin, coin, 59 * Hump(u), a, 5 * u, .25f + .75f * Abs(Cos(13 * u)));
                    Star(coin - new Vector2(22, 13), 16 * Hump(u), Silk, a, u);
                }
                StoreFood(p - new Vector2(0, 44), t, a);
                break;
            }
            case LingCue.Restock:
                Prop(Part.Ledger, p, 161 * pop, a, -.12f);
                var seal = p + new Vector2(34, -81 + 77 * Go(t, .012f, .277f));
                Prop(Part.Seal, seal, 55 * pop, a, .21f);
                Spray(seal, t - .19f, .5f, 111, Honey, 11, -.7f, 3.4f, 52);
                StoreFood(p - new Vector2(0, 58), t, a);
                break;
            case LingCue.Uncanny:
                Heap(p, t, a);
                break;
            case LingCue.Baskets:
            {
                float copy = Pop((t - .207f) / .43f);
                Glow(p, 154, Honey, a * Hump(t / .68f));
                for (int i = 0; i < 2; i++)
                {
                    int side = i * 2 - 1;
                    var bundle = p + new Vector2(38 + 75 * side * copy, -31 * Hump(copy) + side * 14);
                    Prop(Part.Harvest, bundle, side * 139 * pop, i == 0 ? a : a * copy, .19f * side * copy);
                }
                Spray(p, t - .27f, .59f, 173, Leaf, 21, -1.57f, 3.93f, 97, true);
                StoreFood(p - new Vector2(0, 78), t, a);
                break;
            }
            case LingCue.Refill:
            {
                var basket = _ingredients.Length == 0 ? p : p + new Vector2(-11, 16);
                float turn = Go(t, .16f, .46f);
                Prop(Part.Hamper, basket, 135 * pop, a * (1 - turn));
                for (int i = 0; i < 3; i++)
                {
                    float u = Ramp(t, i * .048f, .31f + i * .061f);
                    var part = basket + new Vector2((i - 1) * (68 - 35 * u), -124 + u * 105);
                    Prop(Garnish(i), part, 56 * Hump(u), a, i - u);
                }
                Prop(Part.Harvest, basket, 147 * pop, a * turn, -.15f + .121f * turn);
                Spray(basket, t - .19f, .49f, 142, Honey, 11, -1.58f, 2.7f);
                StoreFood(basket - new Vector2(0, 73), t, a);
                break;
            }
            case LingCue.Change:
            {
                float mix = Go(t, .02f, .58f);
                for (int i = 0; i < _originals.Length; i++)
                {
                    var ring = Dir(i * Tau / _originals.Length + 3.4f * mix);
                    var before = new Vector2(148, 66) * ring * (1 - mix);
                    Food(_originals[i], p + before - new Vector2(0, 73 * (1 - mix)), 66 * (1 - mix), a, mix * 2.7f);
                }
                Prop(Part.Wok, p, 177 * pop, a, Cos(17 * t) * .18f);
                var ladle = p + new Vector2(28 + 37 * Cos(t * 18), -58 + 16 * Sin(t * 18));
                Prop(Part.Ladle, ladle, 109 * pop, a, PI + .31f * Cos(t * 18));
                Glow(p, 137, Foam, Hump(Go(t, .24f, .71f)));
                Spray(p, t - .39f, .51f, 153, Jade, 18, -1.45f, 3.04f, 80, true);
                StoreFood(p - new Vector2(0, 73), t, a);
                break;
            }
        }
    }
    private void AncientBlessing(Vector2 p, float t, float a)
    {
        // Grow out of the offering palm, hold the crown, then contract into the drop.
        var basePoint = p - new Vector2(37, 15);
        float reach = Out(t / .69f);
        float fold = Go(t, .69f, 1.26f);
        float size = (1 - fold * .79f) * reach;
        var heart = basePoint - new Vector2(-22, 111 * size);
        Glow(heart, 218 * size, Plum, a);
        Disc(heart, new Vector2(178, 147) * size, Fade(Ink, a * .88f), Fade(Iris, 0));
        for (int i = 0; i < 8; i++)
        {
            float turn = i * Tau / 8 - t * .67f;
            var arc = new Vector2(164, 136) * size;
            Arc(heart, arc, turn, turn + .61f, 6, Lilac, a, -.14f);
            Star(heart + (Dir(turn) * arc).Rotated(-.14f), (15 + 8 * Sin(i + 8 * t)) * reach, Pearl, a, turn + t);
        }
        Prop(Part.Roots, basePoint, 244 * size, a, .077f * Sin(t * 6), pivot: new Vector2(.5f, .93f));
        for (int i = 0; i < 7; i++)
        {
            float v = Go(t, .04f + .043f * i, .49f + .067f * i);
            var tip = heart + Dir((i - 3) * .43f - 1.57f) * 121 * size;
            var joint = basePoint + new Vector2((i - 3) * 21 * size, -111 * size);
            Stroke(basePoint, joint, tip, 8, Foam, a * .78f, fold, v);
            Star(Bow(basePoint, joint, tip, v), 21 * Hump(v), Pearl, a, i);
        }
        var gem = heart.Lerp(p + new Vector2(0, -67), fold);
        Glow(gem, 85, Lilac, a);
        Star(gem, 59 * Hump(Go(t, .32f, .9f)), Pearl, a, .31f);
        StoreFood(p - new Vector2(0, 49), t, a);
    }

    private void BambooGrove(Vector2 p, float t, float a)
    {
        float grow = Out(t / .42f);
        for (int side = -1; side <= 1; side += 2)
        {
            var bush = p + new Vector2(side * 84 * grow, -116 * grow - 14 * Sin(t * 5 + side));
            Prop(Part.Bamboo, bush, side * 148 * grow, a, side * (.38f - .47f * grow + .14f * Sin(t * 7)));
            Prop(Part.Cloud, p + new Vector2(side * (54 + 74 * grow), 21), 143 * grow, a * .71f);
        }
        var fresh = p - new Vector2(0, 39 * Pop((t - .19f) / .39f));
        Prop(Part.Shoot, fresh, 109 * Pop((t - .07f) / .32f), a, .46f * (1 - grow) - .11f);
        Spray(p, t - .095f, .93f, 223, Leaf, 26, -1.61f, 3.33f, 148, true);
        StoreFood(p - new Vector2(0, 79), t, a);
    }

    private void MarketRush(Vector2 p, float t, float a)
    {
        float run = Go(t, .1f, .76f);
        var basket = p + new Vector2(106 - 103 * run, -22 * Hump(run));
        for (int i = 0; i < 11; i++)
        {
            float u = Ramp(t, i * .046f, .42f + i * .047f);
            var start = p + new Vector2(244 + Noise(i) * 69, -45 - 107 * Noise(i + 7));
            var arc = p + new Vector2(126 + 104 * Noise(i + 3), -251 + 76 * Noise(i));
            var pos = Bow(start, arc, basket, u);
            Stroke(start, arc, basket, 10, Honey, Hump(u), u * u, u);
            Prop(i % 3 == 1 ? Part.Coin : Garnish(i), pos, 72 * Hump(u), a, i + 3 * u);
        }
        Prop(Part.Harvest, basket, 164 * Pop(t / .24f), a, .23f - .34f * run);
        Spray(basket, t - .51f, .65f, 181, Honey, 19, -1.51f, 4.1f, 86, true);
        StoreFood(p - new Vector2(0, 61), t, a);
    }

    private void Heap(Vector2 p, float t, float a)
    {
        int limit = Math.Min(6, _level);
        for (int i = 0; i < limit; i++)
        {
            float fall = Ramp(t, i * .068f, .27f + i * .068f);
            float squash = Hump(Go(t, .23f + i * .068f, .38f + i * .068f));
            float side = i < 3 ? i - 1 : i < 5 ? i - 3.5f : 0;
            var stop = p + new Vector2(66 * side, 30 - (i < 3 ? 0 : i < 5 ? 46 : 93));
            var meat = stop + new Vector2(side * (1 - fall) * 76, -227 * (1 - fall * fall));
            Prop(Part.StrangeMeat, meat, 79 * (1 + squash * .26f) * Pop(fall * 2.8f), a,
                .24f * side + (1 - fall) * 2.3f, 1 - .41f * squash);
            Glow(stop, 64, Rose, a * squash);
        }
        Spray(p, t - .28f, .61f, 156, Rose, 15, -1.62f, 3.9f, 72);
        StoreFood(p - new Vector2(0, 108), t, a);
    }
}
