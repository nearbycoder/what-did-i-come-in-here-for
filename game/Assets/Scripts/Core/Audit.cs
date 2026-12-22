using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Wdi
{
    /// Finds furniture that cuts into other furniture, sticks through walls, floats, or shares a surface and flickers.  tools/audit.sh
    public static class Audit
    {
        class Shell { public Vector3[] a, b, c; public Bounds box; public bool closed; public float size; }          // one connected, welded surface
        class Unit { public string name; public Transform t; public bool prop; public List<Shell> shells = new List<Shell>(); public List<(Vector3 p, Vector3 n)> pts = new List<(Vector3, Vector3)>(); public Bounds box; }
        const float Step = .035f;

        public static List<string> Run(Room room, HashSet<GameObject> props)
        {
            var outp = new List<string>(); var l = Units(room, props);
            for (int i = 0; i < l.Count; i++) for (int j = i + 1; j < l.Count; j++)
            {
                var A = l[i]; var B = l[j]; if (!A.prop && !B.prop || A.name.Contains("/quad]") || B.name.Contains("/quad]")) continue; if (!Near(A.box, B.box, 0) || A.t.IsChildOf(B.t) || B.t.IsChildOf(A.t)) continue;
                var (d1, p1, n1) = Into(A, B); var (d2, p2, n2) = Into(B, A); float d = Mathf.Max(d1, d2); if (d > .006f) outp.Add($"OVERLAP {d * 100:0.0}cm n={n1 + n2}  {A.name} {V(A.t.position)} x {B.name} {V(B.t.position)}  at {V(d1 > d2 ? p1 : p2)}");
                else { var (z, q) = Flicker(A, B); if (z > 2) outp.Add($"FLICKER n={z}  {A.name} {V(A.t.position)} x {B.name} {V(B.t.position)}  at {V(q)}"); }
            }
            float hx = room.Size.x / 2, hz = room.Size.y / 2;
            foreach (var u in l.Where(u => u.prop && Mathf.Abs(u.box.center.x) < hx + 1 && Mathf.Abs(u.box.center.z) < hz + 1))
            {
                float o = 0; Vector3 at = default; foreach (var (p, _) in u.pts) { float e = Mathf.Max(Mathf.Abs(p.x) - hx, Mathf.Abs(p.z) - hz, -p.y); if (e > o) { o = e; at = p; } } if (o > .012f && !u.name.StartsWith("door") && !u.name.StartsWith("window")) outp.Add($"THROUGH {o * 100:0.0}cm  {u.name} {V(u.t.position)}  at {V(at)}");
                if (props.Contains(u.t.parent ? u.t.parent.gameObject : null)) continue; float gap = Mathf.Min(u.box.min.y, hx - Mathf.Max(u.box.max.x, -u.box.min.x), hz - Mathf.Max(u.box.max.z, -u.box.min.z)); if (gap < .012f) continue;
                foreach (var v in l) { if (v == u || gap < .008f || !Near(u.box, v.box, .02f)) continue; gap = Mathf.Min(gap, Gap(u, v, gap)); } if (gap > .008f) outp.Add($"FLOATS {Mathf.Min(gap, 9) * 100:0.0}cm  {u.name} {V(u.t.position)} bottom {u.box.min.y:0.00} top {u.box.max.y:0.00}");
            }
            outp.AddRange(l.SelectMany(u => Buried(u, l))); return outp;
        }
        static List<Unit> Units(Room room, HashSet<GameObject> props)
        {
            var units = new Dictionary<Transform, Unit>();
            foreach (var mf in room.GetComponentsInChildren<MeshFilter>())
            {
                var r = mf.GetComponent<MeshRenderer>(); if (!r || !r.enabled || !mf.sharedMesh || !mf.sharedMesh.isReadable || mf.GetComponent<TMPro.TMP_Text>()) continue;
                var top = mf.transform; bool prop = false; for (var t = mf.transform; t && t != room.transform; t = t.parent) if (props.Contains(t.gameObject)) { top = t; prop = true; break; }
                if (!units.TryGetValue(top, out var u)) units[top] = u = new Unit { t = top, prop = prop, name = prop ? top.name : Path(top, room.transform) }; Add(u, mf);
            }
            var l = units.Values.Where(u => u.pts.Count > 0).ToList(); foreach (var u in l) { u.box = u.shells[0].box; foreach (var s in u.shells) u.box.Encapsulate(s.box); } return l;
        }
        /// Things you are meant to find that are sealed inside something solid.
        static IEnumerable<string> Buried(Unit u, List<Unit> all)
        {
            if (!u.prop) yield break; var pts = u.pts.Where((_, i) => i % Mathf.Max(1, u.pts.Count / 150) == 0).Select(x => x.p).ToList();
            foreach (var v in all) { if (v == u || !Near(u.box, v.box, 0)) continue; foreach (var s in v.shells) if (s.closed && Near(u.box, s.box, 0)) { int n = pts.Count(p => s.box.Contains(p) && Wind(s, p) > .5f); if (n > pts.Count * .55f) yield return $"BURIED {n * 100 / pts.Count}%  {u.name} {V(u.t.position)} in {v.name} {V(v.t.position)}"; } }
        }
        /// Called as something is picked up, while it is still on show.
        public static void Look(Room room, GameObject g)
        {
            var us = Units(room, room.Props); foreach (var u in us.Where(u => u.t.gameObject == g || u.t.IsChildOf(g.transform))) foreach (var s in Buried(u, us)) Console.WriteLine($"AUDIT r{room.Index + 1:00} taken  {s}");
        }
        static string V(Vector3 p) => $"({p.x:0.00},{p.y:0.00},{p.z:0.00})";
        static string Path(Transform t, Transform root) { var s = t.name; for (int k = 0; k < 2 && t.parent && t.parent != root; k++) { t = t.parent; s = t.name + "/" + s; } return "[" + s + "]"; }
        static bool Near(Bounds a, Bounds b, float e) { a.Expand(e * 2); return a.Intersects(b); }

        static readonly Dictionary<Mesh, (Vector3[] v, int[] t, int[] id, bool[] closed)> meshes = new Dictionary<Mesh, (Vector3[], int[], int[], bool[])>();
        static (Vector3[] v, int[] t, int[] id, bool[] closed) Split(Mesh m)
        {
            if (meshes.TryGetValue(m, out var r)) return r; var v = m.vertices; var tr = m.triangles; var key = new Dictionary<Vector3Int, int>(); var w = new int[v.Length]; for (int i = 0; i < v.Length; i++) { var k = Vector3Int.RoundToInt(v[i] * 20000); if (!key.TryGetValue(k, out w[i])) key[k] = w[i] = key.Count; }
            var up = Enumerable.Range(0, key.Count).ToArray(); int Root(int x) { while (up[x] != x) x = up[x] = up[up[x]]; return x; } for (int i = 0; i < tr.Length; i += 3) { up[Root(w[tr[i]])] = Root(w[tr[i + 1]]); up[Root(w[tr[i + 1]])] = Root(w[tr[i + 2]]); }
            var ids = new Dictionary<int, int>(); var id = new int[tr.Length / 3]; for (int i = 0; i < id.Length; i++) { int q = Root(w[tr[i * 3]]); if (!ids.TryGetValue(q, out id[i])) ids[q] = id[i] = ids.Count; }
            var edges = new Dictionary<(int, int), int>(); for (int i = 0; i < tr.Length; i += 3) for (int e = 0; e < 3; e++) { int a = w[tr[i + e]], b = w[tr[i + (e + 1) % 3]]; if (a == b) continue; var k = a < b ? (a, b) : (b, a); edges[k] = (edges.TryGetValue(k, out var n) ? n : 0) + (a < b ? 1 : -1); }
            var open = new int[ids.Count]; var total = new int[ids.Count]; for (int i = 0; i < tr.Length; i += 3) for (int e = 0; e < 3; e++) { int a = w[tr[i + e]], b = w[tr[i + (e + 1) % 3]]; if (a == b) continue; total[id[i / 3]]++; if (edges[a < b ? (a, b) : (b, a)] != 0) open[id[i / 3]]++; }
            return meshes[m] = (v, tr, id, open.Select((o, i) => o < total[i] * .02f).ToArray());
        }
        static void Add(Unit u, MeshFilter mf)
        {
            var (v, t, id, closed) = Split(mf.sharedMesh); var m = mf.transform.localToWorldMatrix; var w = v.Select(p => m.MultiplyPoint3x4(p)).ToArray(); bool flip = m.determinant < 0;
            foreach (var g in Enumerable.Range(0, id.Length).GroupBy(i => id[i]))
            {
                var ix = g.ToArray(); var s = new Shell { a = ix.Select(i => w[t[i * 3]]).ToArray(), b = ix.Select(i => w[t[i * 3 + (flip ? 2 : 1)]]).ToArray(), c = ix.Select(i => w[t[i * 3 + (flip ? 1 : 2)]]).ToArray(), closed = closed[g.Key] }; s.box = new Bounds(s.a[0], Vector3.zero);
                for (int i = 0; i < s.a.Length; i++) { s.box.Encapsulate(s.a[i]); s.box.Encapsulate(s.b[i]); s.box.Encapsulate(s.c[i]); } u.shells.Add(s);
                float step = Mathf.Max(Step, Mathf.Max(s.box.size.x, s.box.size.y, s.box.size.z) / 60); for (int i = 0; i < s.a.Length; i++) { var n = Vector3.Cross(s.b[i] - s.a[i], s.c[i] - s.a[i]).normalized; int k = Mathf.Clamp(Mathf.CeilToInt(Mathf.Max((s.b[i] - s.a[i]).magnitude, (s.c[i] - s.a[i]).magnitude, (s.c[i] - s.b[i]).magnitude) / step), 1, 40); for (int x = 0; x <= k; x++) for (int y = 0; y <= k - x; y++) u.pts.Add((s.a[i] + (s.b[i] - s.a[i]) * x / k + (s.c[i] - s.a[i]) * y / k, n)); }
            }
        }
        /// How far any of A's surface is inside any solid part of B.
        static (float, Vector3, int) Into(Unit A, Unit B)
        {
            float best = 0; Vector3 at = default; int count = 0; var seen = new HashSet<Vector3Int>();
            foreach (var s in B.shells) { if (!s.closed || !Near(A.box, s.box, 0)) continue; var bx = s.box; bx.Expand(-.004f); foreach (var (p, _) in A.pts) { if (!bx.Contains(p)) continue; if (!seen.Add(Vector3Int.RoundToInt(p * 200))) continue; if (Wind(s, p) < .5f) { seen.Remove(Vector3Int.RoundToInt(p * 200)); continue; } float d = Dist(s, p, 9, out _); if (d > .004f) count++; if (d > best) { best = d; at = p; } } }
            return (best, at, count);
        }
        static (int, Vector3) Flicker(Unit A, Unit B)
        {
            int n = 0; Vector3 at = default; foreach (var s in B.shells) { if (!Near(A.box, s.box, .001f)) continue; var bx = s.box; bx.Expand(.002f); foreach (var (p, nn) in A.pts) { if (!bx.Contains(p)) continue; if (Dist(s, p, .0007f, out int k) < .0006f && Vector3.Dot(nn, Vector3.Cross(s.b[k] - s.a[k], s.c[k] - s.a[k]).normalized) > .99f) { n++; at = p; } } } return (n, at);
        }
        static float Gap(Unit A, Unit B, float best) { foreach (var s in B.shells) { if (!Near(A.box, s.box, best)) continue; var bx = s.box; bx.Expand(best * 2); foreach (var (p, _) in A.pts) if (bx.Contains(p)) { best = Mathf.Min(best, Dist(s, p, best, out _)); if (best < .006f) return best; } } foreach (var s in A.shells) { if (!Near(B.box, s.box, best)) continue; var bx = s.box; bx.Expand(best * 2); foreach (var (p, _) in B.pts) if (bx.Contains(p)) { best = Mathf.Min(best, Dist(s, p, best, out _)); if (best < .006f) return best; } } return best; }
        static float Wind(Shell s, Vector3 p) { double w = 0; for (int i = 0; i < s.a.Length; i++) { Vector3 a = s.a[i] - p, b = s.b[i] - p, c = s.c[i] - p; float A = a.magnitude, B = b.magnitude, C = c.magnitude; w += Math.Atan2(Vector3.Dot(a, Vector3.Cross(b, c)), A * B * C + Vector3.Dot(a, b) * C + Vector3.Dot(b, c) * A + Vector3.Dot(c, a) * B); } return Mathf.Abs((float)(w / (2 * Math.PI))); }
        static float Dist(Shell s, Vector3 p, float max, out int at)
        {
            float best = max * max; at = 0; for (int i = 0; i < s.a.Length; i++) { Vector3 a = s.a[i], b = s.b[i], c = s.c[i]; var lo = Vector3.Min(a, Vector3.Min(b, c)); var hi = Vector3.Max(a, Vector3.Max(b, c)); var o = Vector3.Max(lo - p, Vector3.Max(p - hi, Vector3.zero)); if (o.sqrMagnitude >= best) continue; float d = (Closest(p, a, b, c) - p).sqrMagnitude; if (d < best) { best = d; at = i; } } return Mathf.Sqrt(best);
        }
        static Vector3 Closest(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
        {
            Vector3 ab = b - a, ac = c - a, ap = p - a; float d1 = Vector3.Dot(ab, ap), d2 = Vector3.Dot(ac, ap); if (d1 <= 0 && d2 <= 0) return a; var bp = p - b; float d3 = Vector3.Dot(ab, bp), d4 = Vector3.Dot(ac, bp); if (d3 >= 0 && d4 <= d3) return b; float vc = d1 * d4 - d3 * d2; if (vc <= 0 && d1 >= 0 && d3 <= 0) return a + ab * (d1 / (d1 - d3)); var cp = p - c; float d5 = Vector3.Dot(ab, cp), d6 = Vector3.Dot(ac, cp); if (d6 >= 0 && d5 <= d6) return c; float vb = d5 * d2 - d1 * d6; if (vb <= 0 && d2 >= 0 && d6 <= 0) return a + ac * (d2 / (d2 - d6)); float va = d3 * d6 - d5 * d4; if (va <= 0 && d4 - d3 >= 0 && d5 - d6 >= 0) return b + (c - b) * ((d4 - d3) / (d4 - d3 + d5 - d6)); float q = 1 / (va + vb + vc); return a + ab * (vb * q) + ac * (vc * q);
        }
    }
}
