using System.Buffers;
using Godot;
using static System.MathF;

namespace YogSothothsYard.Scripts;

public partial class LingEffect
{
    private static readonly Color Ink = new("182032"), Pearl = new("fffdeb"), White = Colors.White;
    private static readonly Color Jade = new("35dace"), Foam = new("a5ffdd"), Pine = new("115760");
    private static readonly Color Honey = new("ffc45a"), Silk = new("ffefaf"), Ember = new("f45531");
    private static readonly Color Lilac = new("cc9bff"), Iris = new("8538c1"), Plum = new("351957");
    private static readonly Color Blue = new("1a81f7"), Sky = new("74eeff"), Rose = new("ff6181");
    private static readonly Vector2 O = Vector2.Zero;
    private static float Sat(float x) => Math.Clamp(x, 0f, 1f);
    private static float Ramp(float x, float a, float b) => Sat((x - a) / (b - a));
    private static float Ease(float x) { x = Sat(x); return x * x * (3 - x * 2); }
    private static float Go(float x, float a, float b) => Ease((x - a) / (b - a));
    private static float Out(float x) { x = 1 - Sat(x); return 1 - x * x * x; }
    private static float Pop(float x) { x = Sat(x) - 1; return 1 + x * x * (2.7f * x + 1.7f); }
    private static float Hump(float x) => Sin(PI * Sat(x));
    private static float Noise(int id)
    {
        uint n = unchecked((uint)(id * 747796405 + 111871));
        n = unchecked(((n >> (int)((n >> 28) + 4)) ^ n) * 277803737u);
        return ((n >> 22) ^ n) / 4294967296f;
    }
    private static Vector2 Dir(float a) => new(Cos(a), Sin(a));
    private static Vector2 Left(Vector2 v) => new(-v.Y, v.X);
    private static Vector2 Bow(Vector2 a, Vector2 b, Vector2 c, float u) =>
        a.Lerp(b, u).Lerp(b.Lerp(c, u), u);
    private static Color Fade(Color c, float a) => new(c, Sat(c.A * a));

    // Build the translucent triangles in draw order. Slashes can fold back across themselves
    // without triangulating a self-intersecting polygon. Textured props split the batches.
    private Vector2[] _points = [];
    private Color[] _colors = [];
    private int[] _indices = [];
    private int _vertices, _elements;

    private void Buffer(int vertices, int elements)
    {
        if (_vertices + vertices <= _points.Length && _vertices + vertices <= _colors.Length
            && _elements + elements <= _indices.Length) return;
        Flush();
        if (_points.Length != 0) return;
        _points = ArrayPool<Vector2>.Shared.Rent(2048);
        _colors = ArrayPool<Color>.Shared.Rent(2048);
        _indices = ArrayPool<int>.Shared.Rent(8192);
    }
    private void Flush()
    {
        if (_elements == 0) return;
        RenderingServer.CanvasItemAddTriangleArray(GetCanvasItem(), _indices.AsSpan(0, _elements),
            _points.AsSpan(0, _vertices), _colors.AsSpan(0, _vertices), ReadOnlySpan<Vector2>.Empty,
            ReadOnlySpan<int>.Empty, ReadOnlySpan<float>.Empty, default, -1);
        _elements = _vertices = 0;
    }
    private void ReleaseBuffer()
    {
        if (_points.Length == 0) return;
        ArrayPool<Vector2>.Shared.Return(_points);
        ArrayPool<Color>.Shared.Return(_colors);
        ArrayPool<int>.Shared.Return(_indices);
        _points = [];
        _colors = [];
        _indices = [];
        _elements = _vertices = 0;
    }
    private void Vertex(Vector2 p, Color c)
    {
        _points[_vertices] = p;
        _colors[_vertices++] = c;
    }
    private void Index(int a, int b, int c)
    {
        _indices[_elements++] = a;
        _indices[_elements++] = b;
        _indices[_elements++] = c;
    }
    private void Quad(Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color start, Color end)
    {
        Buffer(4, 6);
        int j = _vertices;
        Vertex(a, start); Vertex(b, start); Vertex(c, end); Vertex(d, end);
        Index(j, j + 1, j + 2); Index(j, j + 2, j + 3);
    }
    private void Tri(Vector2 a, Vector2 b, Vector2 c, Color color)
    {
        Buffer(3, 3);
        int j = _vertices;
        Vertex(a, color); Vertex(b, color); Vertex(c, color);
        Index(j, j + 1, j + 2);
    }
    private void Disc(Vector2 pos, Vector2 axes, Color center, Color edge, float angle = 0, int steps = 18)
    {
        if (Max(center.A, edge.A) < 0.002f || Abs(axes.X * axes.Y) < .01f) return;
        Buffer(steps + 1, steps * 3);
        int j = _vertices;
        Vertex(pos, center);
        Vector2 x = Dir(angle), y = Left(x);
        for (int i = 0; i < steps; i++)
        {
            float a = Tau * i / steps;
            Vertex(pos + x * (axes.X * Cos(a)) + y * (axes.Y * Sin(a)), edge);
            Index(j, j + i + 1, j + (i + 1) % steps + 1);
        }
    }
    private void Glow(Vector2 p, float radius, Color color, float a, float flat = 1f, float angle = 0f)
    {
        if (a <= .003f || radius <= 0) return;
        var size = new Vector2(radius, radius * flat);
        Disc(p, size, Fade(color, .52f * a), Fade(color, 0), angle);
        Disc(p, size * .65f, Fade(color, .65f * a), Fade(color, 0), angle);
        Disc(p, size * .29f, Fade(color.Lerp(Pearl, .34f), .85f * a), Fade(color, 0), angle);
    }
    private void Spear(Vector2 a, Vector2 b, float width, Color color, float bias = .42f)
    {
        if (width <= 0 || color.A < .004f) return;
        var m = a.Lerp(b, bias);
        var normal = Left(b - a).Normalized() * width * .5f;
        Quad(a, m + normal, b, m - normal, color, color);
    }
    private void Star(Vector2 p, float size, Color c, float a, float angle = 0, float ratio = .65f)
    {
        if (size <= .1f || a <= .004f) return;
        var x = Dir(angle) * size;
        var y = Left(x) * ratio;
        Spear(p - x, p + x, size * .25f, Fade(c, a), .5f);
        Spear(p - y, p + y, size * .24f, Fade(c, a), .5f);
        Spear(p - x * .37f, p + x * .37f, size * .15f, Fade(White, a), .5f);
    }
    private void Petal(Vector2 p, float size, float angle, Color color, float a, float depth = .49f)
    {
        if (size <= .05f || a <= .002f) return;
        var x = Dir(angle) * size;
        var y = Left(x) * depth;
        Quad(p - x, p - x * .25f - y * .78f, p + x * .5f - y, p + x, Fade(color, a), Fade(color.Lerp(White, .45f), a));
        Quad(p - x, p - x * .38f + y * .88f, p + x * .41f + y * .67f, p + x, Fade(color, a * .9f), Fade(Pearl, a));
    }
    // A width envelope on a quadratic path. Optional constant core for threads and ties.
    private void Stroke(Vector2 a, Vector2 b, Vector2 c, float width, Color color, float opacity,
        float first = 0, float last = 1, float core = 0, int steps = 18)
    {
        if (width < .05f || opacity < .004f || last - first < .001f) return;
        Buffer(steps * 2 + 2, steps * 6);
        for (int i = 0; i <= steps; i++)
        {
            float q = (float)i / steps, u = first + (last - first) * q;
            var point = Bow(a, b, c, u);
            var side = Left((b - a).Lerp(c - b, u)).Normalized() * (width * .5f * (core + (1 - core) * Sin(PI * q)));
            var tint = Fade(color, opacity * (.52f + .48f * Sin(PI * q)));
            int j = _vertices;
            Vertex(point - side, tint); Vertex(point + side, tint);
            if (i > 0) { Index(j - 2, j - 1, j); Index(j, j - 1, j + 1); }
        }
    }
    private void Arc(Vector2 center, Vector2 radius, float from, float to, float width, Color color, float a,
        float angle = 0, float core = 0)
    {
        if (width <= .04f || a <= .004f || Abs(to - from) <= .005f) return;
        int steps = Math.Clamp((int)(Abs(to - from) * 10), 10, 80);
        Buffer(steps * 2 + 2, steps * 6);
        for (int i = 0; i <= steps; i++)
        {
            float u = (float)i / steps;
            var n = Dir(from + (to - from) * u);
            var p = center + (n * radius).Rotated(angle);
            var edge = n.Rotated(angle) * width * (core + (1 - core) * Sin(PI * u) * (.59f + .77f * u));
            var tint = Fade(color, a * (core + (1 - core) * (.33f + u * .67f)));
            int j = _vertices;
            Vertex(p, tint); Vertex(p - edge, tint);
            if (i > 0) { Index(j - 2, j - 1, j); Index(j, j - 1, j + 1); }
        }
    }
    private void Spray(Vector2 p, float t, float duration, float radius, Color color, int count,
        float angle = 0, float spread = Tau, float gravity = 62, bool petals = false)
    {
        if (t < 0 || t > duration * 1.25f) return;
        for (int i = 0; i < count; i++)
        {
            int seed = i * 13 + _stroke * 71;
            float u = (t / duration - Noise(seed) * .115f) / (.55f + .55f * Noise(seed + 1));
            if (u is <= 0 or >= 1) continue;
            float theta = angle + spread * ((i + Noise(seed + 2)) / count - .5f);
            var dir = Dir(theta);
            var pos = p + dir * radius * (.31f + Noise(seed + 3) * .77f) * Out(u) + new Vector2(0, gravity * u * u);
            float w = 3 + Noise(seed + 4) * 9, alpha = 1 - Go(u, .48f, 1);
            Color col = i % 4 == 0 ? Pearl : color;
            if (petals && i % 3 != 1)
                Petal(pos, w * 1.24f, theta + u * (2 + Noise(seed + 5) * 6), col, alpha, Cos(u * 7 + i) * .5f);
            else if (i % 4 == 1)
                Star(pos, w * Hump(Sqrt(u)), col, alpha, theta + u, 1.9f);
            else
                Spear(pos - dir * w * (.62f + 5 * (1 - u) * (1 - u)), pos + dir * w, w * .47f * alpha, Fade(col, alpha));
        }
    }
}
