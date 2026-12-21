using System.Collections.Generic;
using UnityEngine;

namespace Wdi
{
    public static class MeshGen
    {
        static readonly Dictionary<string, Mesh> cache = new Dictionary<string, Mesh>();

        class B
        {
            public List<Vector3> p = new List<Vector3>(), n = new List<Vector3>(); public List<Vector2> u = new List<Vector2>(); public List<Color> c = new List<Color>(); public List<int> t = new List<int>();
            public int V(Vector3 pos, Vector3 nor, Vector2 uv, float ao = 1) { p.Add(pos); n.Add(nor); u.Add(uv); c.Add(new Color(ao, ao, ao, 1)); return p.Count - 1; }
            public void Q(int a, int b, int c2, int d) { t.Add(a); t.Add(b); t.Add(c2); t.Add(a); t.Add(c2); t.Add(d); }
            public Mesh Make(string name) { var m = new Mesh { name = name }; if (p.Count > 65000) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32; m.SetVertices(p); m.SetNormals(n); m.SetUVs(0, u); m.SetColors(c); m.SetTriangles(t, 0); m.RecalculateBounds(); return m; }
        }

        /// Box with rounded edges, centred on the origin, UVs in metres.
        public static Mesh Box(Vector3 s, float r)
        {
            r = Mathf.Min(r, Mathf.Min(s.x, Mathf.Min(s.y, s.z)) * .499f); var key = $"b{s.x:F4},{s.y:F4},{s.z:F4},{r:F4}"; if (cache.TryGetValue(key, out var hit) && hit) return hit;
            var b = new B(); var h = s * .5f; int seg = r > .02f ? 3 : 2;
            float[] Axis(float half) { if (r <= 0) return new[] { -half, half }; var l = new List<float>(); for (int i = 0; i <= seg; i++) l.Add(-half + r * i / seg); for (int i = 0; i <= seg; i++) l.Add(half - r + r * i / seg); return l.ToArray(); }
            Vector3[] N = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
            foreach (var n in N)
            {
                int w = n.x != 0 ? 0 : n.y != 0 ? 1 : 2; int ua = w == 0 ? 2 : 0, va = w == 1 ? 2 : 1; var A = Axis(h[ua]); var C = Axis(h[va]); int start = b.p.Count;
                for (int j = 0; j < C.Length; j++) for (int i = 0; i < A.Length; i++)
                    {
                        var p = Vector3.zero; p[ua] = A[i]; p[va] = C[j]; p[w] = n[w] * h[w]; var nn = n;
                        if (r > 0) { var inner = new Vector3(Mathf.Clamp(p.x, -h.x + r, h.x - r), Mathf.Clamp(p.y, -h.y + r, h.y - r), Mathf.Clamp(p.z, -h.z + r, h.z - r)); nn = (p - inner).normalized; p = inner + nn * r; }
                        b.V(p, nn, new Vector2(p[ua], p[va]));
                    }
                bool flip = Vector3.Dot(Vector3.Cross(Ax(ua), Ax(va)), n) > 0;
                for (int j = 0; j < C.Length - 1; j++) for (int i = 0; i < A.Length - 1; i++)
                    { int a = start + j * A.Length + i, q = a + 1, d = a + A.Length, e = d + 1; if (flip) { b.Q(a, q, e, d); } else b.Q(a, d, e, q); }
            }
            return cache[key] = b.Make(key);
        }
        static Vector3 Ax(int i) => i == 0 ? Vector3.right : i == 1 ? Vector3.up : Vector3.forward;

        /// Surface of revolution about Y from (radius, height) pairs, bottom to top.
        public static Mesh Lathe(string key, Vector2[] prof, int seg = 28)
        {
            key = "l" + key + seg; if (cache.TryGetValue(key, out var hit) && hit) return hit; var b = new B(); float len = 0;
            for (int k = 0; k < prof.Length - 1; k++)
            {
                var a = prof[k]; var c = prof[k + 1]; var d = c - a; if (d.sqrMagnitude < 1e-10f) continue; var nn = new Vector2(d.y, -d.x).normalized; int st = b.p.Count; float l2 = len + d.magnitude;
                for (int i = 0; i <= seg; i++) { float t = i * Mathf.PI * 2 / seg; var dir = new Vector3(Mathf.Cos(t), 0, Mathf.Sin(t)); var nor = dir * nn.x + Vector3.up * nn.y; b.V(dir * a.x + Vector3.up * a.y, nor, new Vector2(t * .3f, len)); b.V(dir * c.x + Vector3.up * c.y, nor, new Vector2(t * .3f, l2)); }
                for (int i = 0; i < seg; i++) { int q = st + i * 2; b.Q(q, q + 1, q + 3, q + 2); }
                len = l2;
            }
            return cache[key] = b.Make(key);
        }
        public static Mesh Cyl(float r, float h, float bev = .006f)
        {
            bev = Mathf.Min(bev, Mathf.Min(r, h * .5f) * .9f); float y = h * .5f;
            return Lathe($"c{r:F4},{h:F4},{bev:F4}", new[] { new Vector2(0, -y), new Vector2(r - bev, -y), new Vector2(r, -y + bev), new Vector2(r, y - bev), new Vector2(r - bev, y), new Vector2(0, y) }, r > .2f ? 40 : 24);
        }
        public static Mesh Ball(float r, int seg = 20)
        {
            var l = new List<Vector2>(); for (int i = 0; i <= seg / 2; i++) { float a = -Mathf.PI / 2 + Mathf.PI * i / (seg / 2); l.Add(new Vector2(Mathf.Cos(a) * r, Mathf.Sin(a) * r)); }
            var m = Lathe($"s{r:F4}", l.ToArray(), seg); var n = m.vertices; for (int i = 0; i < n.Length; i++) n[i] = n[i].normalized; m.normals = n; return m;
        }
        /// Tube along a path.
        public static Mesh Tube(IList<Vector3> path, float r, int seg = 10)
        {
            var b = new B(); var up = Vector3.up; float len = 0;
            for (int k = 0; k < path.Count; k++)
            {
                var d = (k == 0 ? path[1] - path[0] : k == path.Count - 1 ? path[k] - path[k - 1] : (path[k + 1] - path[k - 1])).normalized; var x = Vector3.Cross(up, d); if (x.sqrMagnitude < .01f) x = Vector3.Cross(Vector3.right, d); x.Normalize(); var y = Vector3.Cross(d, x); up = y; if (k > 0) len += (path[k] - path[k - 1]).magnitude;
                for (int i = 0; i <= seg; i++) { float t = i * Mathf.PI * 2 / seg; var n = x * Mathf.Cos(t) + y * Mathf.Sin(t); b.V(path[k] + n * r, n, new Vector2(i * r * 6f / seg, len)); }
            }
            for (int k = 0; k < path.Count - 1; k++) for (int i = 0; i < seg; i++) { int a = k * (seg + 1) + i; b.Q(a, a + 1, a + seg + 2, a + seg + 1); }
            return b.Make("tube");
        }
        public static Mesh Quad(float w, float h)
        {
            var key = $"q{w:F4},{h:F4}"; if (cache.TryGetValue(key, out var hit) && hit) return hit; var b = new B(); var n = Vector3.back;
            int a = b.V(new Vector3(-w / 2, -h / 2), n, new Vector2(0, 0)), c = b.V(new Vector3(-w / 2, h / 2), n, new Vector2(0, 1)), d = b.V(new Vector3(w / 2, h / 2), n, new Vector2(1, 1)), e = b.V(new Vector3(w / 2, -h / 2), n, new Vector2(1, 0)); b.Q(a, c, d, e); return cache[key] = b.Make(key);
        }
        /// A wall/floor in the XY plane facing -Z, lower-left at origin, with rectangular holes and baked corner darkening.
        public static Mesh Wall(float w, float h, Rect[] holes, float aoL = 1, float aoR = 1, float aoB = 1, float aoT = 1)
        {
            var b = new B(); var xs = new SortedSet<float>(); var ys = new SortedSet<float>();
            void Fill(SortedSet<float> s, float len) { foreach (var e in new[] { 0f, .06f, .16f, .32f, .6f }) { if (e < len / 2) { s.Add(e); s.Add(len - e); } } for (float v = 1; v < len - .7f; v += .8f) s.Add(v); }
            Fill(xs, w); Fill(ys, h); if (holes != null) foreach (var r in holes) { xs.Add(r.xMin); xs.Add(r.xMax); ys.Add(r.yMin); ys.Add(r.yMax); }
            var X = new List<float>(xs); var Y = new List<float>(ys); float AO(float x, float y) { float k = 1; k *= 1 - .5f * aoL * Mathf.Exp(-x / .22f); k *= 1 - .5f * aoR * Mathf.Exp(-(w - x) / .22f); k *= 1 - .5f * aoB * Mathf.Exp(-y / .22f); k *= 1 - .4f * aoT * Mathf.Exp(-(h - y) / .22f); return k; }
            foreach (var y in Y) foreach (var x in X) b.V(new Vector3(x, y, 0), Vector3.back, new Vector2(x, y), AO(x, y));
            for (int j = 0; j < Y.Count - 1; j++) for (int i = 0; i < X.Count - 1; i++)
                {
                    float cx = (X[i] + X[i + 1]) / 2, cy = (Y[j] + Y[j + 1]) / 2; bool skip = false; if (holes != null) foreach (var r in holes) if (r.Contains(new Vector2(cx, cy))) skip = true; if (skip) continue;
                    int a = j * X.Count + i; b.Q(a, a + X.Count, a + X.Count + 1, a + 1);
                }
            return b.Make("wall");
        }
    }
}
