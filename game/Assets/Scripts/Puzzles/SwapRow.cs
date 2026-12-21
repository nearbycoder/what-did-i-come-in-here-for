using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Wdi
{
    /// Click one thing, click another, they trade places.
    public class SwapRow : MonoBehaviour, ISolvable
    {
        public List<GameObject> things = new List<GameObject>(); public Vector3[] slots; public int[] at, answer; public Action solved, changed; public bool done; int held = -1; public float lift = .05f; public Func<int[], bool> accept;
        public static SwapRow Make(Transform p, Vector3[] slots, List<GameObject> things, string[] names, int[] start, int[] answer, Action solved)
        {
            var g = Kit.Node(p, Vector3.zero, "swaprow"); var s = g.AddComponent<SwapRow>(); s.things = things; s.slots = slots; s.at = (int[])start.Clone(); s.answer = answer; s.solved = solved;
            for (int i = 0; i < things.Count; i++) { int k = i; things[i].transform.SetParent(g.transform, false); Kit.Hot(things[i], names[i], () => s.Tap(k)); }
            for (int j = 0; j < slots.Length; j++) things[s.at[j]].transform.localPosition = slots[j]; return s;
        }
        int SlotOf(int k) => Array.IndexOf(at, k);
        void Tap(int k)
        {
            if (done) return; if (held < 0) { held = k; Audio.Play("pick"); Tw.Move(things[k].transform, slots[SlotOf(k)] + Vector3.up * lift, .15f); return; }
            if (held == k) { held = -1; Audio.Play("tap"); Tw.Move(things[k].transform, slots[SlotOf(k)], .15f); return; }
            int a = SlotOf(held), b = SlotOf(k); (at[a], at[b]) = (at[b], at[a]); Audio.Play("place"); int h = held; held = -1; Tw.Move(things[h].transform, slots[b], .25f); Tw.Move(things[k].transform, slots[a], .25f); changed?.Invoke(); if (accept != null ? accept(at) : at.SequenceEqual(answer)) { done = true; Tw.Wait(this, .4f, () => solved()); }
        }
        public void Show() { done = true; at = (int[])answer.Clone(); for (int j = 0; j < slots.Length; j++) things[at[j]].transform.localPosition = slots[j]; }
        public IEnumerator AutoSolve(Bot b) { for (int j = 0; j < slots.Length && !done; j++) if (at[j] != answer[j]) { yield return b.Press(things[answer[j]]); yield return b.Press(things[at[j]]); } }
    }
}
