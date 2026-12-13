using Godot;
using static System.MathF;

namespace YogSothothsYard.Scripts;

public partial class LingPainting
{
    // Each slice is (x, exposed skin above the lash, lower edge of the open
    // upper lid, closed lash, bottom of the eye, cheek tint). X increases toward the ear.
    private readonly record struct Lid(float X, float Top, float Open, float Closed, float Bottom, float Tint = 1);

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
        // Keep the closed lid above the diagonal lock at the nose. The outer
        // slices cover both tips of the original open lashes as the lid drops.
        new(1237,321,340,337,341,0), new(1241,316,341,337.5f,342,0), new(1245,314,338,339,344,0),
        new(1250,313,336,341.5f,347,0), new(1256,311,334,344.5f,351,0), new(1263,311,332,347.5f,355,0),
        new(1270,313,331,349.8f,364,.1f), new(1277,314,329,351.4f,370,.36f), new(1284,315,328,352.2f,372,.72f),
        new(1291,315,327,352.3f,371), new(1298,315,327,351.5f,368), new(1305,315,327,349.8f,365),
        new(1311,313,327,347.4f,358,.88f), new(1316,312,328,344.5f,354,.45f), new(1320,312,326,341,346,.12f),
        new(1324,313,323,337,340,0), new(1327,314,320,333,335,0), new(1330,316,318,330,331,0)
    ];

    private static float Blink(float time, float period, float offset, float speed = 1)
    {
        float x = ((time + period - offset) % period) / speed;
        return S(x, 0, .078f) - S(x, .113f, .24f);
    }

    private void ProfileEye(Transform2D face, float close)
    {
        var skin = new Color("ada4ad");
        var ink = new Color("0e0c17");
        float alpha = S(close, 0, .19f);
        if (close > 0)
        {
            // The open eye has a crease and a hanging outer lash beyond the iris.
            Oval(face * V(1240, 319), V(8, 6), new(skin, alpha), new(skin, 0));
            Oval(face * V(1316, 331), V(10, 15), new(skin, alpha), new(skin, 0));
        }
        Eye(face, WinterRight, close, V(1268, 334), skin, new("ad9396"), ink, lashInset: 10);
        if (close <= .001f) return;

        // Continue the two locks just past the open lid, leaving a gap above
        // the closed lashes. The hair stays with the head throughout the blink.
        var dark = new Color(new Color("100c19"), alpha);
        var purple = new Color("312b3b");
        Space(8);
        Pair(face * V(1283, 310), face * V(1309, 310), purple, purple, true);
        Pair(face * V(1289, 315), face * V(1313, 315), purple, purple, false);
        Pair(face * V(1298, 320), face * V(1316, 320), new(purple, alpha), new(purple, alpha), false);
        Pair(face * V(1319, 326), face * V(1319, 326), dark, dark, false);
        Stroke(face * V(1308, 307), face * V(1312, 314), face * V(1316, 320),
            face * V(1319, 326), 2.4f, 1.8f, 0, dark, dark);
        Stroke(face * V(1265, 304), face * V(1272, 311), face * V(1280, 318),
            face * V(1287, 322), 7, 6, 0, purple, dark);
        Stroke(face * V(1238, 320), face * V(1246, 317), face * V(1258, 319),
            face * V(1266, 322), .3f, 1.1f, 0, new(ink, .34f * alpha), new(ink, 0));
        float y = Mathf.Lerp(327, 343, close);
        Stroke(face * V(1315, y), face * V(1321, y - 3), face * V(1325, y - 2),
            face * V(1330, y - 5), 2.4f, 2, 0, new(ink, alpha), new(ink, alpha), 8);
    }

    private void Eye(Transform2D face, Lid[] lids, float close, Vector2 glint, Color skin, Color blush, Color ink,
        float lashInset = 0)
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
                var (x, top, open, closed, bottom, tint) = lids[i];
                float u = (float)i / (lids.Length - 1);
                float edge = S(u, 0, .12f) * S(u, 1, .91f);
                float h = Mathf.Lerp(open, closed, close);
                // The skin must still cover the original inner corner when the lash draws back.
                if (layer >= 2 && lashInset > 0) x += lashInset * close * S(u, .35f, 0);
                float thickness = Mathf.Lerp(8.3f, 5.6f, close) * Pow(Sin(PI * u * .997f), .58f);
                float a = alpha * edge;
                switch (layer)
                {
                    case 0:
                        Pair(face * V(x, top), face * V(x, h),
                            new(skin, a), new(skin.Lerp(blush, .43f * tint), a), i == 0);
                        break;
                    case 1:
                        var cheek = new Color(skin.Lerp(blush, tint), a);
                        Pair(face * V(x, Mathf.Lerp(bottom, closed - 1, S(close, .26f, 1))),
                            face * V(x, bottom), cheek, cheek, i == 0);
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
