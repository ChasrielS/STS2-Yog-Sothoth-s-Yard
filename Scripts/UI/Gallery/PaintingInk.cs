using Godot;
using static System.MathF;

namespace YogSothothsYard.Scripts;

// A single batch per depth plane for the fine translucent shapes.
public partial class LingPainting
{
    private readonly Vector2[] _points = new Vector2[4096];
    private readonly Color[] _colors = new Color[4096];
    private readonly int[] _triangles = new int[12288];
    private int _vertices, _elements;

    private void Flush()
    {
        if (_elements == 0) return;
        RenderingServer.CanvasItemAddTriangleArray(GetCanvasItem(), _triangles.AsSpan(0, _elements),
            _points.AsSpan(0, _vertices), _colors.AsSpan(0, _vertices), ReadOnlySpan<Vector2>.Empty,
            ReadOnlySpan<int>.Empty, ReadOnlySpan<float>.Empty, default, -1);
        _elements = _vertices = 0;
    }

    private int Space(int count)
    {
        if (count + _vertices > _points.Length) Flush();
        return _vertices;
    }

    private void Vertex(Vector2 at, Color color)
    {
        _points[_vertices] = at;
        _colors[_vertices++] = color;
    }

    private void Triangle(int a, int b, int c)
    {
        _triangles[_elements++] = a;
        _triangles[_elements++] = b;
        _triangles[_elements++] = c;
    }

    private void Pair(Vector2 a, Vector2 b, Color ca, Color cb, bool start)
    {
        int j = _vertices;
        Vertex(a, ca); Vertex(b, cb);
        if (start) return;
        Triangle(j - 2, j - 1, j);
        Triangle(j - 1, j + 1, j);
    }

    private void Oval(Vector2 p, Vector2 radius, Color core, Color edge, float rotation = 0, int sides = 16)
    {
        if (core.A < .002f && edge.A < .002f) return;
        Vector2 axis = Ray(rotation);
        Vector2 x = axis * radius.X, y = V(-axis.Y, axis.X) * radius.Y;
        int j = Space(1 + sides);
        Vertex(p, core);
        for (int i = 0; i < sides; ++i)
        {
            float a = i * Tau / sides;
            Vertex(p + x * Cos(a) + y * Sin(a), edge);
            Triangle(j, j + i + 1, j + (i + 1) % sides + 1);
        }
    }

    private void Glow(Vector2 p, float r, Color c) => Oval(p, V(r, r), c, new(c, 0));

    private void Stroke(Vector2 a, Vector2 b, Vector2 c, Vector2 d,
        float from, float mid, float to, Color tint, Color end, int count = 18)
    {
        Space(2 * (count + 1));
        for (int i = 0; i <= count; i++)
        {
            float u = (float)i / count;
            Vector2 p = a.BezierInterpolate(b, c, d, u);
            Vector2 v = a.BezierDerivative(b, c, d, u).Normalized();
            float w = Mathf.Lerp(from, to, u) + (mid - (from + to) * .5f) * (4 * u * (1 - u));
            Vector2 half = V(-v.Y, v.X) * (.5f * Max(0, w));
            var color = tint.Lerp(end, u);
            Pair(p - half, p + half, color, color, i == 0);
        }
    }

    // The near plane moves across the canvas faster than the distant motes.
    private void DriftingLight(float t, int count, Color tint, float wind, float lift, float size, int seed)
    {
        for (int j = 0; j < count; ++j)
        {
            int i = j + seed;
            float z = Random01(i + 40), phase = Random01(i + 80) * Tau;
            float v = z * z + .24f;
            float x = Fraction(Random01(i) + (t * wind * v + Sin(t * .71f + phase) * 43) / (_width + 240));
            float y = Fraction(Random01(i + 172) - (t * lift * v + Sin(t * 1.13f + phase) * 13) / 1260);
            var p = V(x * (_width + 240) - 120 - _offset, y * 1260 - 90);
            float r = size * v * (.89f + .15f * Sin(t * 2.24f + phase));
            float a = tint.A * (.63f + .37f * Sin(t * (1.7f - z) + phase));
            Glow(p, 4 * r, new(tint, a * .23f));
            if (z > .83f)
                Glow(p, r * 1.7f, new(tint, a * .84f));
            else
                Oval(p, V(r, r), new(tint, a), new(tint, a * .73f), sides: 10);
        }
    }
}
