using System;
using System.Collections.Generic;
using UnityEngine;

namespace Wdi
{
    /// Anything the player can point at. Lives in the room, or inside a Station (then it only answers while focused).
    public class Hot : MonoBehaviour
    {
        public string label; public Func<string> labelFn; public Action use; public Action<Vector3> useAt; public string[] accepts; public Action<string> give; public bool auto = true; public string[] looks; public float prio;
        public Station station; public bool isEntry; int lookIx; bool inited;
        Renderer[] rends; static MaterialPropertyBlock mpb; static readonly int GlowId = Shader.PropertyToID("_Glow");
        public Room room => Game.I.Room;

        public void Init()
        {
            if (inited) return; inited = true;
            if (!isEntry) station = GetComponentInParent<Station>(true);
            if (!GetComponent<Collider>()) Fit(gameObject);
            gameObject.layer = 6;
        }
        public string Label => labelFn != null ? labelFn() : label;

        public static BoxCollider Fit(GameObject go, float pad = 0)
        {
            var b = new Bounds(); bool any = false; var inv = go.transform.worldToLocalMatrix;
            foreach (var mf in go.GetComponentsInChildren<MeshFilter>(true))
            {
                if (!mf.sharedMesh) continue; var mb = mf.sharedMesh.bounds; var m = inv * mf.transform.localToWorldMatrix;
                for (int i = 0; i < 8; i++) { var p = m.MultiplyPoint3x4(mb.center + Vector3.Scale(mb.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, ((i & 4) >> 1) - 1))); if (!any) { b = new Bounds(p, Vector3.zero); any = true; } else b.Encapsulate(p); }
            }
            var c = go.AddComponent<BoxCollider>(); c.isTrigger = true; if (any) { c.center = b.center; c.size = Vector3.Max(b.size + Vector3.one * pad, Vector3.one * .02f); }
            return c;
        }

        public void Glow(bool on)
        {
            if (rends == null) rends = isEntry && station ? station.glow ?? new Renderer[0] : GetComponentsInChildren<Renderer>(true);
            if (mpb == null) mpb = new MaterialPropertyBlock();
            foreach (var r in rends) { if (!r || r is SkinnedMeshRenderer || r.GetComponent<TMPro.TMP_Text>()) continue; if (on) { r.GetPropertyBlock(mpb); mpb.SetFloat(GlowId, 1); r.SetPropertyBlock(mpb); } else r.SetPropertyBlock(null); }
        }

        public void Click(Vector3 at)
        {
            var h = room.Holding;
            if (accepts != null)
            {
                foreach (var a in accepts) if (a == h || (auto && room.Owns(a))) { give?.Invoke(a); return; }
            }
            if (h != null && use == null && useAt == null && give == null) { }
            if (useAt != null) { useAt(at); return; }
            if (use != null) { use(); return; }
            if (looks != null && looks.Length > 0) { room.Handel(looks[Mathf.Min(lookIx, looks.Length - 1)]); lookIx = (lookIx + 1) % looks.Length; Audio.Play("tap"); }
        }
    }

    /// Something worth leaning in to look at: a puzzle face, a desk, a board.
    public class Station : MonoBehaviour
    {
        public string title; public Vector3 center; public float w = 1, h = 1; public Vector3 view = Vector3.forward; public Vector3 up = Vector3.up; public Hot entry; public Func<string> blocked; public Action enter, exit; public Renderer[] glow; public float fov = 42; public bool still;
        public Vector3 Center => transform.TransformPoint(center);
        public Vector3 View => transform.TransformDirection(view).normalized;
        public Vector3 Up => transform.TransformDirection(up).normalized;
        public bool Focused => Game.I.Player.Station == this;
        public void Pose(float aspect, float f, out Vector3 pos, out Quaternion rot)
        {
            float t = Mathf.Tan(f * .5f * Mathf.Deg2Rad); float d = Mathf.Max(h * .5f / t, w * .5f / (t * aspect)) * 1.12f;
            rot = Quaternion.LookRotation(View, Up); pos = Center - View * d - Up * (h * .03f);
        }
        public void Done(float delay = .8f) { Tw.Wait(this, delay, () => { if (Focused) Game.I.Player.Unfocus(); }); }
    }
}
