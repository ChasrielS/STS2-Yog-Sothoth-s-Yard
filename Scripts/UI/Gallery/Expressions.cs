using Godot;
using static System.MathF;

namespace YogSothothsYard.Scripts;

public partial class LingPainting
{
    // Each slice is (x, exposed skin above the lash, lower edge of the open
    // upper lid, closed lash, bottom of the eye). X increases toward the ear.
    private readonly record struct Lid(float X, float Top, float Open, float Closed, float Bottom);

    private static readonly Lid[] KitchenLeft =
    [
        new(816,332,334,335,337), new(813,326,327,337,342), new(810,319,322,340,348),
        new(806,310,313,342,351), new(801,303,306,343,352), new(796,296,302,343,351),
        new(790,291,300,342,349), new(784,288,299,339,347), new(778,288,300,335,344),
        new(774,288,303,332,342), new(771,287,306,327,335), new(768,286,308,320,323),
        new(764,303,307,311,313)
    ];
    private static readonly Lid[] KitchenRight =
    [
        new(869,326,326,333,338), new(875,313,322,340,350), new(882,307,320,349,358),
        new(890,306,319,356,367), new(898,306,320,361,372), new(906,307,323,364,375),
        new(916,311,328,364,377), new(925,316,334,363,377), new(933,323,342,361,374),
        new(940,332,347,356,366), new(944,339,351,352,354)
    ];
    private static readonly Lid[] PondLeft =
    [
        new(920,326,329,333,335), new(917,318,320,339,346), new(913,311,315,342,351),
        new(908,304,312,344,352), new(902,301,309,343,352), new(896,299,309,340,350),
        new(891,296,310,336,345), new(889,300,312,331,338), new(886,303,312,322,325),
        new(882,305,310,312,314), new(874,306,307,307,308)
    ];
    private static readonly Lid[] PondRight =
    [
        new(968,337,340,346,348), new(974,331,336,352,363), new(982,321,334,360,370),
        new(990,323,335,365,376), new(1000,327,340,367,378), new(1009,332,346,367,377),
        new(1017,341,353,364,375), new(1023,349,358,359,366), new(1027,354,359,358,360)
    ];
    private static readonly Lid[] WinterRight =
    [
        new(1236,341,342,342,343), new(1240,338,342,343,344), new(1245,325,339,345,348),
        new(1251,320,335,347,351), new(1260,317,333,351,355), new(1270,316,330,356,363),
        new(1282,316,329,360,370), new(1293,316,328,359,369), new(1304,316,327,355,365),
        new(1313,316,328,349,358), new(1319,317,328,340,343), new(1325,316,320,328,330)
    ];

    private static float Blink(float time, float period, float offset, float speed = 1)
    {
        float x = ((time + period - offset) % period) / speed;
        return S(x, 0, .078f) - S(x, .113f, .24f);
    }

    private void Eye(Transform2D face, Lid[] lids, float close, Vector2 glint, Color skin, Color blush, Color ink)
    {
        float shine = .53f + .29f * Cos(3f * _time + glint.X * .012f);
        var light = face * glint;
        if (close < .28f)
        {
            float q = shine * S(close, .28f, 0);
            Glow(light, 9, new(White, q * .57f));
            Glow(light + V(-7, 11), 1.8f + shine, new(White, q));
        }
        if (close <= .001f) return;

        float alpha = S(close, 0, .19f);
        // The lower lid lifts a little as the upper lid descends. No texture
        // scaling across the iris, even in the two half-closed in-betweens.
        Space(lids.Length * 12);
        for (int layer = 0; layer < 6; ++layer)
        {
            for (int i = 0; i < lids.Length; ++i)
            {
                var (x, top, open, closed, bottom) = lids[i];
                float u = (float)i / (lids.Length - 1);
                float edge = S(u, 0, .12f) * S(u, 1, .91f);
                float h = Mathf.Lerp(open, closed, close);
                float thickness = Mathf.Lerp(8.3f, 5.6f, close) * Pow(Sin(PI * u * .997f), .58f);
                float a = alpha * edge;
                switch (layer)
                {
                    case 0:
                        Pair(face * V(x, top), face * V(x, h),
                            new(skin, a), new(skin.Lerp(blush, .43f), a), i == 0);
                        break;
                    case 1:
                        Pair(face * V(x, Mathf.Lerp(bottom, closed - 1, S(close, .26f, 1))),
                            face * V(x, bottom), new(blush, a), new(blush, a), i == 0);
                        break;
                    case 2:
                        Pair(face * V(x, h - thickness * 1.62f), face * V(x, h),
                            new(ink, 0), new(ink, .42f * a), i == 0);
                        break;
                    case 4:
                        Pair(face * V(x, h - thickness * .8f - .9f), face * V(x, h - thickness * .8f),
                            new(ink, 0), new(ink, alpha), i == 0);
                        break;
                    case 5:
                        Pair(face * V(x, h + thickness * .2f), face * V(x, h + thickness * .2f + 1.1f),
                            new(ink, alpha), new(ink, 0), i == 0);
                        break;
                    default:
                        Pair(face * V(x, h - thickness * .8f), face * V(x, h + thickness * .2f),
                            new(ink.Lerp(blush, .1f), alpha), new(ink, alpha), i == 0);
                        break;
                }
            }
        }
        Lid outer = lids[^2], inner = lids[^3];
        float y = Mathf.Lerp(outer.Open, outer.Closed, close);
        float side = Sign(outer.X - lids[0].X);
        var root = V(outer.X, y - 1.7f);
        var lash = V(inner.X, Mathf.Lerp(inner.Open, inner.Closed, close) - 1.3f);
        Stroke(face * lash, face * root, face * (root + V(4 * side, -.7f)),
            face * (root + V(8 * side, -6)), 3.1f, 2, 0, new(ink, alpha), new(ink, alpha), 7);
    }
}
