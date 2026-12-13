using Godot;
using static System.MathF;

namespace YogSothothsYard.Scripts;

public partial class LingPainting
{
    // The local x-axis runs from beak to tail. The wrist lags the wing root;
    // the long primaries trail the wrist as the bird folds on the upstroke.
    private void Bird(Vector2 p, float size, float tilt, float bank, float beat, float glide, Color color)
    {
        Vector2 line = Ray(tilt) * size;
        Vector2 down = V(-line.Y, line.X);
        var lit = color.Lerp(new Color(1, 1, 1, color.A), .27f);
        var shade = color.Lerp(new Color(.35f, .45f, .56f, color.A), .107f);
        p -= down * (.062f * Sin(beat) * (1 - glide));
        Vector2 bill = p - line * .58f - down * .077f;
        Vector2 head = bill + line * .16f;
        Vector2 rump = p + line * .29f;
        Vector2 tail = p + line * .683f + down * (.054f + .046f * Cos(beat - .38f));
        Stroke(rump - line * .12f, rump, tail - line * .094f, tail, .12f * size, .135f * size, .073f * size, shade, lit, 8);

        void Wing(float side)
        {
            float foreshortening = .79f + side * .13f;
            float phase = beat - .11f * side;
            float up = Mathf.Lerp(Sin(phase), .094f, glide);
            float wrist = Mathf.Lerp(Sin(phase - .61f), .25f, glide);
            float tip = Mathf.Lerp(Sin(phase - 1.08f), .15f, glide);
            float bankY = bank * side;
            float fold = (1 - glide) * (.5f - .5f * Cos(phase));
            float armRaise = up * .81f + bankY;
            float wristRaise = wrist * .91f + bankY * .84f;
            Vector2 a = p - line * .14f;
            Vector2 b = a + line * (-.145f + fold * .11f + side * .061f) - down * (armRaise * .47f);
            Vector2 c = b + line * (.129f + fold * .153f + side * .076f) - down * (wristRaise * .41f);
            Vector2 d = c + line * (.404f + fold * .13f) - down * ((tip + bankY) * .32f);
            float chord = (.22f + Abs(armRaise) * .23f) * foreshortening;
            Vector2 along = line * chord + down * (.066f * (1 - .63f * Abs(up)));
            Color leading = side > 0 ? color : shade;
            Color trailing = side > 0 ? lit : color;
            Space(40);
            for (int n = 0; n <= 16; n++)
            {
                float u = n / 16f;
                Vector2 front = a.BezierInterpolate(b, c, d, u);
                Vector2 end = front + along * (1 - S(u, .39f, 1)) * (.87f + .23f * Sin(PI * u));
                Pair(front, end, leading.Lerp(lit, u * .4f), trailing, n == 0);
            }
            for (int k = 0; k < 5; ++k)
            {
                float f = k * .18f;
                Vector2 start = a.BezierInterpolate(b, c, d, .43f + .35f * f) + along * (.6f - .53f * f);
                Vector2 point = a.BezierInterpolate(b, c, d, .587f + .51f * f) + along * (1.006f - 1.07f * f) + line * .085f
                    - down * (.061f * (tip + bankY));
                Stroke(start, start.Lerp(point, .27f), start.Lerp(point, .68f), point,
                    .097f * size, (.138f - .034f * f) * size, .008f * size, leading.Lerp(trailing, .51f), trailing, 6);
            }
        }
        Wing(-1);
        Stroke(bill, bill + line * .071f, head, p - line * .22f, .001f * size, .102f * size, .08f * size, shade, color, 9);
        Stroke(head, p - line * .23f + down * .098f, p + line * .16f + down * .051f, rump + line * .146f,
            .121f * size, .248f * size, .066f * size, color, shade, 12);
        Oval(head + line * .043f, V(size * .115f, size * .095f), color, color, tilt);
        Wing(1);
    }

    private void Snowfall(float t)
    {
        // A short cloud of condensation follows the exhale, then dissolves
        // into the colder air. Each puff keeps its own mouth position.
        for (int i = 0; i < 13; ++i)
        {
            float u = (t + 3.61f) % 4.38f - .046f * i;
            if (u < 0 || u > 1.62f) continue;
            float age = u / 1.62f;
            Vector2 start = _snowFace * V(1261, 452);
            Vector2 p = start + V(-223 * age - 21 * age * Sin(i * 1.3f),
                16 * age - 84 * age * age + 39 * age * Cos(i * 2.1f + t * 1.84f));
            float r = 5 + 46 * age;
            float a = S(age, 0, .15f) * S(age, 1, .12f) * .192f;
            Oval(p, V(r * 1.84f, r), new(White, a), new(White, 0), .21f);
        }
        for (int i = 0; i < 17; i++)
        {
            float z = Random01(i + 883);
            float phase = Random01(i + 349) * Tau;
            float speed = 202 + 178 * z;
            float x = Fraction(Random01(i + 791) - t * speed / (_width + 168)) * (_width + 168) - 84;
            float y = Fraction(Random01(i + 955) + t * (.074f + .097f * z)) * 1270 - 108;
            float angle = t * (1.92f + 1.37f * z) + phase;
            var p = V(x - _offset + 42 * Sin(phase + t * 1.51f), y + 37 * Cos(phase + t * 1.39f));
            var axis = Ray(angle * .53f);
            var up = V(-axis.Y, axis.X);
            float r = 6 + 11 * z;
            float fold = Sin(angle);
            Glow(p, 2.41f * r, new(White, .4f));
            Stroke(p - axis * r, p + up * (r * fold * .65f), p + axis * r * .51f + up * r * .27f,
                p + axis * r, 0, r * (.23f + .64f * Abs(fold)), 0, new(.91f, .94f, 1, .64f), new(White, .97f), 9);
        }
        for (int j = 0; j < 13; ++j)
        {
            float phase = j * 3.61f;
            float wave = Sin(phase + t * 1.44f);
            float z = Random01(j + 545);
            Vector2 p = V(Max(1911, _width - _offset) - z * 560 - .57f * _wind + 16 * wave, 449 + z * 676 + 39 * Cos(phase + t));
            float r = 39 + 28 * Random01(j + 35);
            Glow(p, r * 1.64f, new(White, .45f));
            for (int k = 0; k < 5; k++)
            {
                var d = Ray(phase + k * Tau / 5 + .26f * wave);
                Glow(p + d * r * .51f, r * .71f, new(White, .77f));
            }
            Glow(p, r * .63f, new(.86f, .85f, .95f, .46f));
        }
    }

    private void Crossing(float t)
    {
        // Small, slow groups sit behind the lead flock and drift through the fog.
        for (int i = 0; i < 16; i++)
        {
            int group = i / 4;
            float u = i % 4;
            float v = Random01(i + 106);
            float span = _width + 740;
            float x = Fraction(.68f * group - t * (79 + 29 * group) / span + (u * 146 + 159 * v) / span) * span - 370;
            float y = 126 + 185 * group + 94 * Sin(1.72f * u + group) + 37 * Sin(t * 1.07f + u * .2f);
            float size = 38 + 42 * v + 12 * group;
            float phase = t * (15.11f + v * 2.59f) + 7 * u;
            float glide = S(Cos(.89f * t + v * 6), .23f, .87f);
            Color c = new(.798f, .854f, .881f, .38f + .27f * v);
            Bird(V(x - _offset, y), size, .15f * Sin(group + t * .82f), v - .5f, phase, glide, c);
        }
        for (int i = 0; i < 9; i++)
        {
            float speed = 263 + 23 * i;
            float v = Random01(i + 207);
            float rate = 10.65f + v * 3.27f;
            float span = _width + 682;
            float progress = t * speed / span;
            float x = Fraction(.525f + i * .38196f - progress) * span - 341;
            float y = 142 + (i * 331) % 707 + 83 * Sin(t * .98f + i * 2.13f);
            float size = 86 + v * 89;
            float bank = .37f * Cos(t * 1.43f + i * 2.46f);
            float tilt = .07f - .19f * Cos(t * .98f + i * 2.13f);
            float beat = t * rate + 1.36f + i * 2.63f;
            float glide = S(Cos(t * 1.91f + i * 2.53f + 3), .09f, .63f);
            Color c = new(.629f + .116f * v, .707f + .113f * v, .752f + .093f * v, .989f);
            Bird(V(x - _offset, y), size, tilt, bank, beat, glide, c);
        }
    }
}
