using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Wdi
{
    /// Seeded randomness. Seed 0 is the story; System.Random is avoided because its sequence is not promised across runtimes.
    public class Rng
    {
        uint s;
        public Rng(int seed) { s = (uint)seed * 2654435769u + 0x9E3779B9u; for (int i = 0; i < 8; i++) Next(); }
        uint Next() { s ^= s << 13; s ^= s >> 17; s ^= s << 5; return s; }
        public int Range(int a, int bExclusive) => a + (int)(Next() % (uint)(bExclusive - a));
        public float Float() => (Next() & 0xFFFFFF) / 16777216f;
        public bool Coin() => (Next() & 64) != 0;
        public T Pick<T>(IList<T> l) => l[Range(0, l.Count)];
        public T[] Shuffle<T>(IEnumerable<T> src) { var l = new List<T>(src); for (int i = l.Count - 1; i > 0; i--) { int j = Range(0, i + 1); (l[i], l[j]) = (l[j], l[i]); } return l.ToArray(); }
        public int[] Perm(int n) { var a = new int[n]; for (int i = 0; i < n; i++) a[i] = i; return Shuffle(a); }
        public string Digits(int n, bool distinct = false)
        {
            var r = ""; while (r.Length < n) { char c = (char)('0' + Range(r.Length == 0 ? 1 : 0, 10)); if (!distinct || r.IndexOf(c) < 0) r += c; } return r;
        }
    }

    /// Tiny tween runner. Tweens die with their owner.
    public class Tw : MonoBehaviour
    {
        class T { public UnityEngine.Object o; public float t, d, delay; public Action<float> f; public Action done; }
        static readonly List<T> all = new List<T>();
        public static void To(UnityEngine.Object owner, float dur, Action<float> f, Action done = null, float delay = 0)
        {
            if (Bot.Fast) { f(1); done?.Invoke(); return; }
            all.Add(new T { o = owner, d = Mathf.Max(dur, .0001f), f = f, done = done, delay = delay });
        }
        public static void Wait(UnityEngine.Object owner, float dur, Action done) => To(owner, dur, _ => { }, done);
        public static float Smooth(float x) => x * x * (3 - 2 * x);
        public static float Back(float x) { const float c = 1.70158f; x -= 1; return 1 + (c + 1) * x * x * x + c * x * x; }
        public static float Bounce(float x) { if (x < .36f) return 7.56f * x * x; if (x < .73f) { x -= .545f; return 7.56f * x * x + .75f; } if (x < .91f) { x -= .818f; return 7.56f * x * x + .9375f; } x -= .955f; return 7.56f * x * x + .984f; }
        void Update()
        {
            for (int i = 0; i < all.Count; i++)
            {
                var t = all[i]; if (t == null) continue; if (!t.o) { all[i] = null; continue; }
                if (t.delay > 0) { t.delay -= Time.deltaTime; continue; }
                t.t += Time.deltaTime; float x = Mathf.Clamp01(t.t / t.d);
                if (x >= 1) all[i] = null; t.f(x); if (x >= 1) t.done?.Invoke();
            }
            all.RemoveAll(a => a == null);
        }

        public static void Move(Transform tr, Vector3 to, float d, Action done = null, bool instant = false)
        { if (instant) { tr.localPosition = to; done?.Invoke(); return; } var a = tr.localPosition; To(tr, d, x => tr.localPosition = Vector3.LerpUnclamped(a, to, Smooth(x)), done); }
        public static void Turn(Transform tr, Quaternion to, float d, Action done = null, bool instant = false)
        { if (instant) { tr.localRotation = to; done?.Invoke(); return; } var a = tr.localRotation; To(tr, d, x => tr.localRotation = Quaternion.SlerpUnclamped(a, to, Smooth(x)), done); }
        public static void Pop(Transform tr) { var s = tr.localScale; To(tr, .35f, x => tr.localScale = s * Mathf.LerpUnclamped(.6f, 1, Back(x))); }
        public static void Shake(Transform tr, float amt = .015f) { var p = tr.localPosition; To(tr, .35f, x => tr.localPosition = p + new Vector3(Mathf.Sin(x * 40) * amt * (1 - x), 0, 0)); }
    }

    public static class Fmt
    {
        public static string Time(float s, bool ms = false)
        {
            if (s < 0) s = 0; int h = (int)(s / 3600), m = (int)(s / 60) % 60, c = (int)s % 60;
            var r = h > 0 ? $"{h}:{m:00}:{c:00}" : $"{m:00}:{c:00}"; return ms ? r + $".{(int)(s * 100) % 100:00}" : r;
        }
        public static readonly string[] Num = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen", "twenty" };
        public static readonly string[] Ord = { "zeroth", "first", "second", "third", "fourth", "fifth", "sixth", "seventh", "eighth", "ninth", "tenth" };
        public static string Cap(string s) => char.ToUpper(s[0]) + s.Substring(1);
        public static string List(IList<string> l) { var r = ""; for (int i = 0; i < l.Count; i++) r += (i == 0 ? "" : i == l.Count - 1 ? " and " : ", ") + l[i]; return r; }
    }
}
