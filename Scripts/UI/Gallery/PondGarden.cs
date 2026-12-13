using Godot;
using static System.MathF;

namespace YogSothothsYard.Scripts;

public partial class LingPainting
{
    private void Tassel(float t)
    {
        Vector2 p = TiePose(V(1056, 610));
        float a = .4f + .19f * Sin(2.42f * t) - .48f * _gust * Cos(5.9f * t);
        Vector2 q = p + V(-Sin(a), Cos(a)) * 65;
        Vector2 r = q + V(-Sin(a - .34f + .27f * Cos(2.62f * t)), 1) * 30;
        Stroke(p, p + V(-2, 17), q + V(8, -12), q, 1.5f, 2.7f, 1, new("a6837e"), new("ffebc2"));
        Stroke(q, q.Lerp(r, .35f), r + V(3, -7), r, 2, 6, .35f, new("935d41"), new("ce977b"));
        Stroke(q + V(-3, 6), q.Lerp(r, .35f), r + V(-3, -9), r + V(-4, -2), 1, 2, .1f, new("b79279"), new("ffd092"));
        Oval(q, V(6, 7), new("478874"), new("174136"));
        Glow(q + V(2, -3), 3.8f, new(1, .99f, .83f, .93f));
    }

    private void Petal(Vector2 p, float r, float angle, float turn, float alpha, bool near)
    {
        Vector2 ax = Ray(angle), up = V(-ax.Y, ax.X);
        float width = r * (.11f + .46f * Abs(turn));
        Color light = new(1, .876f, .717f, alpha), coral = new(.993f, .478f, .365f, alpha);
        Color color = coral.Lerp(light, .27f + .27f * turn);
        if (near)
        {
            Oval(p, V(r * 1.65f, width * 1.7f), new(color, alpha), new(color, 0), angle);
            Oval(p + up * (width * .33f), V(r, width), new(light, alpha), new(color, 0), angle);
            return;
        }
        var a = p - ax * r;
        var b = p + ax * r;
        var fold = up * (turn * .27f * r);
        Stroke(a, p - ax * r * .69f + fold, p + ax * r * .5f + fold, b, .3f, width * 1.64f, 0, coral, color, 9);
        Stroke(a, p - ax * r * .58f + fold, p + ax * r * .44f + up * width, b, .1f, width * .75f, 0, color, light, 9);
    }

    private void Petals(float t, bool near)
    {
        for (int i = 0; i < (near ? 8 : 26); i++)
        {
            int k = i + (near ? 182 : 27);
            float depth = Random01(k + 68);
            float phase = Random01(k + 109) * Tau;
            float age = Fraction(t * (near ? .187f : .109f) * (.85f + .48f * depth) + Random01(k + 4));
            float move = age - .65f;
            float x = (Random01(k + 75) * (_width + 550) - 37) + move * (near ? 1407 : 813)
                + 63 * Sin(phase + age * 12) - _offset - 208 * _gust;
            float y = age * 1080 - 88 + 63 * Sin(age * 16 + phase);
            float r = (near ? 15 : 6) * (1 + 1.16f * depth);
            float a = S(age, 0, .13f) * S(age, 1, .81f) * (near ? .81f : .97f);
            if (x < -_offset - 70 || x > _width - _offset + 70) continue;
            Petal(V(x, y), r, age * 10 + phase, Sin(phase + t * 3.5f), a, near);
        }
        if (near) return;
        // Contact points use the same periods and origins as the water shader.
        void Land(float u, float x, float y, float phase)
        {
            float before = 1 - S(u, .0f, .32f);
            float high = S(u, .98f, .43f);
            Vector2 p = V(_width * x - _offset, y);
            if (u > .43f)
                p += V(-117 * high + 61 * Sin(high * Tau), -high * 300);
            else
                p += V(u * 48, -3 + 2 * Sin(u * 14));
            float opacity = S(u, .43f, .67f) + S(u, .432f, .15f);
            Petal(p, 11, (u > .43f ? high * 6 : .16f) + .08f * Sin(phase + t * 4), u > .43f ? Sin(8 * high) : .42f, opacity, false);
            for (int j = 0; j < 4; j++)
            {
                var v = V(j < 2 ? -1 : 1, -.8f - .5f * (j % 2)) * (1 - before) * 30;
                v.Y += (1 - before) * (1 - before) * 48;
                Glow(p + v, 2.2f, new(White, before));
            }
        }
        Land(Fraction(t * .284f + .063f), .416f, 818, 2);
        Land(Fraction(.343f * t + .53f), .843f, 907, 3);
        Land(Fraction(.39f * t + .65f), .521f, 929, 5);
        Land(Fraction(.196f * t + .121f), .303f, 780, 4);
    }

    private void Butterflies(float t)
    {
        for (int j = 0; j < 2; j++)
        {
            float u = t * (j == 0 ? 1.27f : .87f) + j * 2.4f;
            float z = .5f + .5f * Cos(.92f * u);
            float scale = j == 0 ? .63f + .49f * z : .56f;
            float x = 366 + 174 * Cos(u) + 74 * Cos(1.77f * u + .2f) - 202 * _gust;
            float y = 559 - 139 * Sin(.84f * u + .62f) + 49 * Sin(2.02f * u) + 13 * Sin(8.41f * u) - 185 * _gust;
            var pos = V(x, y);
            var heading = Ray(-.48f + .67f * Sin(u) + .28f * Cos(2.3f * u));
            var normal = V(-heading.Y, heading.X);
            float flap = Sin(t * 26 + j + 1.37f * Sin(u * 4));
            float raise = (.67f + .32f * flap);
            float sign = Sin(.72f * u + .14f);
            var ivory = new Color("fff9c9");
            var apricot = new Color("ff9160");
            Glow(pos, 49 * scale, new(1, .96f, .65f, .36f));
            for (int side = -1; side <= 1; side += 2)
            {
                var span = normal * (side * (1.2f - raise) * 29 - 21 * flap) + heading * (side * sign * 11);
                var tone = side < 0 ? new Color("ffb769") : new Color("ffd989");
                var tip = pos + (span + heading * 20) * scale;
                var aft = pos + (span * .76f - heading * 11) * scale;
                Stroke(pos, pos.Lerp(aft, .38f), aft - heading * 11 * scale, aft,
                    1, 13 * scale, 0, apricot, tone, 10);
                Stroke(pos, pos.Lerp(tip, .32f) + heading * 4, tip - heading * 13 * scale, tip,
                    3, 17 * scale, .2f, tone, ivory, 10);
                Glow(pos.Lerp(tip, .72f), 5.2f * scale, new(White, .79f));
            }
            var end = pos + heading * (7 * scale);
            Stroke(pos - heading * (9 * scale), pos - heading * 3, pos, end, 0, 3.4f * scale, 2 * scale, new("a56538"), new("56321c"), 6);
            Stroke(end, end + heading * 5, end + heading * 6 - normal * 6, end + heading * 12 - normal * 6, 1.2f, .7f, 0,
                new("69462f"), new("b9914d"), 6);
        }
    }
}
