using Godot;
using System.Globalization;
using static System.MathF;

namespace YogSothothsYard.Scripts;

// Masks are expressed in the original 1920×1080 CG coordinates. Each pair of
// intersections bounds one filled strip, including holes between locks of hair.
// The regular interior divisions let a shoulder, elbow and wrist turn independently.
public partial class LingPainting
{
    private sealed class Cut
    {
        private readonly Vector2[] _source;
        private readonly Vector2[] _uv;
        private readonly Vector2[] _pose;
        private readonly Color[] _tint;
        private readonly int[] _indices;

        private readonly record struct Edge(Vector2 A, Vector2 B)
        {
            private float Slope => (B.X - A.X) / (B.Y - A.Y);
            public float At(float y) => y == B.Y ? B.X : A.X + (y - A.Y) * Slope;
            public float Fringe => Min(2.6f, .78f * Sqrt(1 + Slope * Slope));
        }

        // Absolute M, L, Q, C and Z. Close each contour independently.
        private static List<Edge> Outline(string path)
        {
            var terms = path.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            var edges = new List<Edge>();
            int i = 0;
            float Number() => float.Parse(terms[i++], CultureInfo.InvariantCulture);
            Vector2 Point() => new(Number(), Number());
            Vector2 first = default, last = default;
            void Line(Vector2 p)
            {
                // Quantize subpixels so adjacent curves share one scan line.
                p.Y = Round(p.Y * 2) * .5f;
                if (last.Y != p.Y)
                    edges.Add(p.Y > last.Y ? new(last, p) : new(p, last));
                last = p;
            }
            while (i < terms.Length)
            {
                string op = terms[i++];
                switch (op)
                {
                    case "M": first = last = Point(); break;
                    case "Z": Line(first); break;
                    case "L": Line(Point()); break;
                    case "C":
                    case "Q":
                        Vector2 a = last, b = Point(), c = Point(), d;
                        if (op == "Q")
                        {
                            d = c;
                            c = d.Lerp(b, 2f / 3f);
                            b = a.Lerp(b, 2f / 3f);
                        }
                        else d = Point();
                        float bend = (a - 2 * b + c).Length() + (b - 2 * c + d).Length();
                        int n = Math.Clamp((int)Ceiling(Sqrt(bend * .85f)), 3, 36);
                        for (int j = 1; j <= n; ++j)
                            Line(a.BezierInterpolate(b, c, d, (float)j / n));
                        break;
                    default: throw new FormatException($"Invalid contour command {op}");
                }
            }
            return edges;
        }

        public Cut(string path, float step = 27, float soften = 1f, Predicate<Vector2>? foreground = null)
        {
            var edges = Outline(path);
            var rows = new SortedDictionary<float, SortedDictionary<float, int>>();
            List<Vector2> points = [];
            List<Color> colors = [];
            List<int> triangles = [];
            List<int> front = [];

            int Add(float x, float y, float opacity)
            {
                points.Add(new(x, y));
                colors.Add(new(1, 1, 1, opacity));
                return points.Count - 1;
            }
            foreach (Edge e in edges)
            {
                rows.TryAdd(e.A.Y, []);
                rows.TryAdd(e.B.Y, []);
            }
            float max = rows.Last().Key;
            for (float y = rows.First().Key + step; y < max; y += step) rows.TryAdd(y, []);

            // Index each row once. Even where two spans merge (e.g. at the
            // elbow) both triangles then use exactly the same animated edge.
            foreach ((float y, var row) in rows)
            {
                foreach (Edge edge in edges)
                {
                    if (edge.A.Y > y || edge.B.Y < y) continue;
                    row.TryAdd(edge.At(y), 0);
                }
                float end = row.Last().Key;
                for (float x = Ceiling(row.First().Key / step) * step; x < end; x += step)
                    row.TryAdd(x, 0);
            }

            int Resolve(float x, float y)
            {
                var row = rows[y];
                if (row[x] == 0) row[x] = 1 + Add(x, y, 1);
                return row[x] - 1;
            }
            void Tri(int a, int b, int c)
            {
                // A moving foreground can cross another part of this same
                // mesh. Keep shared vertices but paint its triangles last.
                var layer = foreground != null && foreground((points[a] + points[b] + points[c]) / 3)
                    ? front : triangles;
                layer.Add(a); layer.Add(b); layer.Add(c);
            }

            void Fringe(Edge e, float top, float bottom, float sign)
            {
                float a = e.At(top), b = e.At(bottom);
                float offset = e.Fringe * sign * soften;
                int i = Resolve(a, top), j = Resolve(b, bottom);
                int k = Add(a + offset, top, 0), l = Add(b + offset, bottom, 0);
                Tri(i, j, k);
                Tri(k, j, l);
            }
            List<Edge> active = [];
            List<float> a = [], b = [];
            float top = rows.First().Key;
            foreach (float bottom in rows.Keys)
            {
                if (bottom == top) continue;
                float mid = (top + bottom) * .5f;
                active.Clear();
                foreach (Edge e in edges)
                    if (e.A.Y <= mid && e.B.Y > mid) active.Add(e);
                active.Sort((l, r) => l.At(mid).CompareTo(r.At(mid)));
                for (int i = 1; i < active.Count; i += 2)
                {
                    Edge left = active[i - 1], right = active[i];
                    float x0 = left.At(top), x1 = right.At(top);
                    float x2 = left.At(bottom), x3 = right.At(bottom);
                    if (x1 < x0 || x3 < x2) continue;
                    a.Clear(); b.Clear();
                    foreach (float x in rows[top].Keys) if (x >= x0 && x <= x1) a.Add(x);
                    foreach (float x in rows[bottom].Keys) if (x >= x2 && x <= x3) b.Add(x);
                    int s = 0, k = 0, j = Resolve(x0, top), l = Resolve(x2, bottom);
                    while (s + 1 < a.Count || k + 1 < b.Count)
                    {
                        if (s + 1 < a.Count && (k + 1 == b.Count ||
                            (a[s + 1] - x0) * (x3 - x2) <= (b[k + 1] - x2) * (x1 - x0)))
                        {
                            int next = Resolve(a[++s], top);
                            Tri(j, next, l);
                            j = next;
                        }
                        else
                        {
                            int next = Resolve(b[++k], bottom);
                            Tri(j, next, l);
                            l = next;
                        }
                    }
                    Fringe(left, top, bottom, -1);
                    Fringe(right, top, bottom, 1);
                }
                top = bottom;
            }

            _source = points.ToArray();
            _uv = new Vector2[points.Count];
            for (int i = 0; i < _uv.Length; ++i) _uv[i] = _source[i] / new Vector2(1920, 1080);
            _pose = new Vector2[points.Count];
            _tint = colors.ToArray();
            triangles.AddRange(front);
            _indices = triangles.ToArray();
        }

        public void Draw(LingPainting canvas, Func<Vector2, Vector2> move)
        {
            canvas.Flush();
            for (int i = 0; i < _pose.Length; ++i) _pose[i] = move(_source[i]);
            RenderingServer.CanvasItemAddTriangleArray(canvas.GetCanvasItem(), _indices,
                _pose, _tint, _uv, ReadOnlySpan<int>.Empty, ReadOnlySpan<float>.Empty, canvas.Original.GetRid(), -1);
        }
    }
}
