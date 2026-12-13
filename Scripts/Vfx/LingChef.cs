using Godot;
using static System.MathF;

namespace YogSothothsYard.Scripts;

public partial class LingEffect
{
    // The rising seam opens over the scarf, leaving the eyes and the raised ladle in the clear.
    private void PaintChef(float t)
    {
        var hip = new Vector2(10, 90);
        float open = Out(t / .34f), wind = 1 - Go(t, .045f, .44f);
        if (wind > 0)
        {
            Glow(hip, 161, Honey, wind, .67f);
            for (int i = 0; i < 2; i++)
            {
                float s = i * 2 - 1;
                var a = hip + new Vector2(-54 * s, 10);
                var b = new Vector2(237 * s, 25);
                var c = new Vector2(-70 * s, -144);
                float from = Go(t, .025f, .48f);
                float to = .39f + open * .61f;
                Stroke(a, b, c, 43, Jade, wind * .61f, from, to);
                Stroke(a, b, c, 25, Pearl, wind, from, to);
                Stroke(a, b + new Vector2(20 * s, 5), c, 4, Honey, wind, from + .04f, to);
                Star(Bow(a, b, c, to), 34, Silk, wind, .5f + s * t * 5);
            }
        }
        for (int i = 0; i < 11; i++)
        {
            float angle = i * Tau / 11 + .15f;
            float u = Ramp(t, -.05f, .36f + Noise(7 * i) * .42f);
            float radius = .77f + .41f * Out(u);
            var p = new Vector2(9, 19 - 55 * u) + Dir(angle) * new Vector2(115, 117) * radius;
            float fade = 1 - Go(u, .13f, 1);
            float size = (56 + Noise(i * 9) * 47) * (.79f + Hump(u) * .5f);
            Prop(Part.Cloud, p, (i % 2 == 0 ? 1 : -1) * size, fade * .88f, .31f * Sin(angle + 4 * u));
        }
        for (int i = 0; i < 6; i++)
        {
            float u = Ramp(t - i * .041f, 0, .84f);
            float angle = -.3f - .51f * i;
            var p = new Vector2(13, 28 + 69 * u * u) + Dir(angle) * new Vector2(154, 177) * (.65f + Out(u) * .59f);
            float a = Hump(Pow(u, .61f));
            if (i is 1 or 4) Prop(Part.Blossom, p, (35 + i * 3) * a, a, angle + 2 * u);
            else Star(p, 26 * a, Silk, a, u * 2, 1.52f);
        }
        Spray(hip, t, .69f, 192, Honey, 19, -1.57f, 2.9f, 47, true);
    }
}
