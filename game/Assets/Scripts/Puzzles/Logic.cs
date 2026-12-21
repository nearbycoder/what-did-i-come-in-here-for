using System;
using System.Collections.Generic;
using System.Linq;

namespace Wdi
{
    /// Generators that only ever emit puzzles with exactly one answer, checked by brute force.
    public static class Logic
    {
        public static List<int[]> Perms(int n)
        {
            var res = new List<int[]>(); var a = Enumerable.Range(0, n).ToArray();
            void Go(int k) { if (k == n) { res.Add((int[])a.Clone()); return; } for (int i = k; i < n; i++) { (a[k], a[i]) = (a[i], a[k]); Go(k + 1); (a[k], a[i]) = (a[i], a[k]); } }
            Go(0); return res;
        }

        public enum Rel { NextTo, NotNextTo, Before, RightBefore, Gap, NotEnd, End }
        public struct Clue { public Rel rel; public int a, b, k; }

        static bool Ok(Clue c, int[] pos, int n)
        {
            int d = pos[c.b] - pos[c.a]; switch (c.rel)
            {
                case Rel.NextTo: return Math.Abs(d) == 1; case Rel.NotNextTo: return Math.Abs(d) != 1; case Rel.Before: return d > 0; case Rel.RightBefore: return d == 1; case Rel.Gap: return Math.Abs(d) == c.k; case Rel.NotEnd: return pos[c.a] != 0 && pos[c.a] != n - 1; default: return pos[c.a] == 0 || pos[c.a] == n - 1;
            }
        }
        /// Clues that pin down one left-to-right order. order[slot] = entity.
        public static List<Clue> Order(Rng r, int n, out int[] order)
        {
            var perms = Perms(n); while (true)
            {
                order = r.Perm(n); var pos = new int[n]; for (int i = 0; i < n; i++) pos[order[i]] = i; var all = new List<Clue>();
                for (int a = 0; a < n; a++) { all.Add(new Clue { rel = Rel.NotEnd, a = a, b = a }); all.Add(new Clue { rel = Rel.End, a = a, b = a }); for (int b = 0; b < n; b++) if (a != b) { all.Add(new Clue { rel = Rel.Before, a = a, b = b }); all.Add(new Clue { rel = Rel.RightBefore, a = a, b = b }); if (a < b) { all.Add(new Clue { rel = Rel.NextTo, a = a, b = b }); all.Add(new Clue { rel = Rel.NotNextTo, a = a, b = b }); all.Add(new Clue { rel = Rel.Gap, a = a, b = b, k = 2 }); all.Add(new Clue { rel = Rel.Gap, a = a, b = b, k = 3 }); } } }
                var ps = pos; var good = r.Shuffle(all.Where(c => Ok(c, ps, n))).OrderBy(c => c.rel == Rel.RightBefore ? 1 : 0).ToList(); var alive = perms.ToList(); var use = new List<Clue>(); var kinds = new Dictionary<Rel, int>();
                foreach (var c in good) { kinds.TryGetValue(c.rel, out int k); if (k >= 2) continue; var next = alive.Where(p => Ok(c, p, n)).ToList(); if (next.Count < alive.Count * .8f) { alive = next; use.Add(c); kinds[c.rel] = k + 1; } if (alive.Count == 1) break; }
                if (alive.Count != 1) continue;
                for (int i = use.Count - 1; i >= 0; i--) { var t = use.Where((_, j) => j != i).ToList(); if (perms.Count(p => t.All(c => Ok(c, p, n))) == 1) use = t; }
                if (use.Count >= n - 1 && use.Count <= n + 2) return use;
            }
        }

        // ---- who has what: categories over n columns; cat 0 is the column itself
        public struct Fact { public int ca, a, cb, b; public int kind; } // kind 0 same, 1 different, 2 a immediately left of b, 3 a somewhere left of b
        static bool Ok(Fact f, int[][] w) { int pa = f.ca == 0 ? f.a : w[f.ca - 1][f.a], pb = f.cb == 0 ? f.b : w[f.cb - 1][f.b]; return f.kind == 0 ? pa == pb : f.kind == 1 ? pa != pb : f.kind == 2 ? pb - pa == 1 : pb > pa; }
        /// sol[c][value] = column. Facts identify it uniquely.
        public static List<Fact> Grid(Rng r, int n, int cats, out int[][] sol, int maxDirect = 1)
        {
            var perms = Perms(n); var worlds = new List<int[][]>(); void Go(int c, int[][] cur) { if (c == cats) { worlds.Add((int[][])cur.Clone()); return; } foreach (var p in perms) { cur[c] = p; Go(c + 1, cur); } }
            Go(0, new int[cats][]);
            while (true)
            {
                sol = Enumerable.Range(0, cats).Select(_ => r.Perm(n)).ToArray(); var s = sol; var all = new List<Fact>();
                for (int ca = 0; ca <= cats; ca++) for (int cb = Math.Max(1, ca); cb <= cats; cb++) for (int a = 0; a < n; a++) for (int b = 0; b < n; b++) { if (ca != cb) { all.Add(new Fact { ca = ca, a = a, cb = cb, b = b, kind = 0 }); all.Add(new Fact { ca = ca, a = a, cb = cb, b = b, kind = 1 }); } if (ca > 0 && (ca != cb || a != b)) { all.Add(new Fact { ca = ca, a = a, cb = cb, b = b, kind = 2 }); all.Add(new Fact { ca = ca, a = a, cb = cb, b = b, kind = 3 }); } }
                var good = r.Shuffle(all.Where(f => Ok(f, s))); var alive = worlds; var use = new List<Fact>(); int direct = 0, same = 0, neg = 0, left = 0;
                foreach (var f in good) { if (f.ca == 0 && f.kind == 0 && direct >= maxDirect) continue; if (f.kind == 0 && same >= 3) continue; if (f.kind == 1 && neg >= 3) continue; if (f.kind == 3 && left >= 2) continue; var next = alive.Where(w => Ok(f, w)).ToList(); if (next.Count < alive.Count * .75f) { alive = next; use.Add(f); if (f.ca == 0 && f.kind == 0) direct++; if (f.kind == 0) same++; if (f.kind == 1) neg++; if (f.kind == 3) left++; } if (alive.Count == 1) break; }
                if (alive.Count != 1) continue; for (int i = use.Count - 1; i >= 0; i--) { var t = use.Where((_, j) => j != i).ToList(); if (worlds.Count(w => t.All(f => Ok(f, w))) == 1) use = t; }
                if (use.Count >= 5 && use.Count <= 9) return use;
            }
        }

        /// Breadth-first search for the shortest list of moves.
        public static List<int> Bfs<T>(T start, Func<T, bool> goal, Func<T, IEnumerable<(int move, T next)>> step, int limit = 200000)
        {
            var from = new Dictionary<T, (T prev, int move)>(); var q = new Queue<T>(); q.Enqueue(start); from[start] = (start, -1);
            while (q.Count > 0 && from.Count < limit) { var s = q.Dequeue(); if (goal(s)) { var l = new List<int>(); var c = s; while (from[c].move >= 0) { l.Add(from[c].move); c = from[c].prev; } l.Reverse(); return l; } foreach (var (m, nx) in step(s)) if (!from.ContainsKey(nx)) { from[nx] = (s, m); q.Enqueue(nx); } }
            return null;
        }
    }
}
