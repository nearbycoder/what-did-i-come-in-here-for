using System;
using System.Collections;
using UnityEngine;

namespace Wdi
{
    /// A button that steps through a list of values.
    public class Cycle : MonoBehaviour, ISolvable
    {
        public Btn btn; public string[] opts, mats; public int index, target; public bool locked; public Action change;
        public static Cycle Make(Transform p, Vector3 lp, Vector2 size, string[] opts, Action change, string mat = "ivory", float ts = 0, string font = Kit.Body, string[] mats = null, Color? ink = null)
        {
            Cycle c = null; var b = Kit.Btn(p, lp, size, opts[0], mat, () => { if (c.locked) return; c.Set((c.index + 1) % c.opts.Length); c.change?.Invoke(); }, ink, .02f, font, ts); c = b.gameObject.AddComponent<Cycle>(); c.btn = b; c.opts = opts; c.mats = mats; c.change = change; c.Set(0); return c;
        }
        public void Set(int i) { index = i; btn.Label = opts[i]; if (mats != null) btn.Mat(mats[i]); }
        public IEnumerator AutoSolve(Bot b) { int g = 0; while (index != target && g++ < 40) yield return b.Press(btn.Hot); }
    }
}
