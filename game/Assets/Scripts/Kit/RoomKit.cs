using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace Wdi
{
    public abstract partial class Room
    {
        public bool Ready => ready; bool ready; public string StepKind = "wood"; readonly List<GameObject> solids = new List<GameObject>(); public Vector2 Size; public Action<bool> ExitOpen;
        void Start() { ready = true; }
        public T Track<T>(T t) => t;

        // ---- things
        public GameObject Prop(string model, Vector3 p, float yaw = 0, float k = 1, Transform parent = null)
        {
            var src = Resources.Load<GameObject>("Models/" + model); GameObject g;
            if (!src) { Debug.LogError("Missing model " + model); g = Kit.Box(null, Vector3.zero, Vector3.one * .2f, "magenta"); } else g = Instantiate(src);
            g.name = model; var n = new GameObject(model); n.transform.SetParent(parent ? parent : transform, false); n.transform.localPosition = p; n.transform.localEulerAngles = new Vector3(0, yaw, 0); n.transform.localScale = Vector3.one * k; g.transform.SetParent(n.transform, false); if (Bot.Auditing) Props.Add(n); return n;
        }
        public readonly HashSet<GameObject> Props = new HashSet<GameObject>();
        public GameObject Prop(string model, float x, float y, float z, float yaw = 0, float k = 1, Transform parent = null) => Prop(model, new Vector3(x, y, z), yaw, k, parent);
        /// A model scaled and centred to stand in a given space, base at the node's origin.
        public GameObject Fitted(string model, string name, float w, float h, Transform parent, float yaw = 0)
        {
            var n = Kit.Node(parent ? parent : transform, Vector3.zero, name); var g = Prop(model, Vector3.zero, yaw, 1, n.transform); var b = Hot.Fit(n); float k = Mathf.Min(w / Mathf.Max(b.size.x, b.size.z), h / b.size.y); var c = b.center; float bot = c.y - b.size.y / 2; DestroyImmediate(b); g.transform.localScale = Vector3.one * k; g.transform.localPosition = new Vector3(-c.x * k, -bot * k, -c.z * k); return n;
        }
        /// Named part inside an Angelo model.
        public static Transform Part(GameObject g, string name) { foreach (var t in g.GetComponentsInChildren<Transform>(true)) if (t.name == name) return t; Debug.LogError($"{g.name} has no part {name}"); return g.transform; }
        public GameObject Solid(GameObject g, float shrink = 0) { var c = Hot.Fit(g); c.isTrigger = false; c.size = Vector3.Max(Vector3.one * .01f, c.size - Vector3.one * shrink); var h = new GameObject("solid"); h.transform.SetParent(g.transform, false); var d = h.AddComponent<BoxCollider>(); d.center = c.center; d.size = c.size; DestroyImmediate(c); h.layer = 7; return g; }
        public void Block(Vector3 c, Vector3 s) { var h = new GameObject("block"); h.transform.SetParent(transform, false); h.transform.localPosition = c; h.layer = 7; h.AddComponent<BoxCollider>().size = s; }

        /// Something to poke for a joke. Lines cycle.
        public Hot Look(GameObject g, string label, params string[] lines) { var h = Kit.Hot(g, label); h.looks = lines; return h; }
        public Hot Pickup(GameObject g, string item, string label = null) { var h = Kit.Hot(g, label ?? Items[item].name, () => { if (Bot.Auditing) Audit.Look(this, g); Give(item); }, .35f); On("got:" + item, _ => g.SetActive(false)); return h; }
        public Hot DocHot(GameObject g, string doc, string label = null) => Kit.Hot(g, label ?? Docs[doc].title, () => OpenDoc(doc), .3f);

        /// A sheet of paper in the world that opens a document. Forward of the sheet points away from the reader.
        public GameObject Sheet(string doc, Vector3 p, Vector3 euler, float w = .22f, float h = .3f, string mat = "paper", Transform parent = null, string heading = null)
        {
            var g = Kit.Node(parent ? parent : transform, p, "sheet " + doc, Quaternion.Euler(euler)); Kit.Box(g.transform, Vector3.zero, new Vector3(w, h, .004f), mat, .001f);
            var d = Docs[doc]; Kit.Text(g.transform, new Vector3(0, h * .36f, -.003f), heading ?? d.title, Mathf.Min(h * .085f, w * 1.35f / Mathf.Max(6, (heading ?? d.title).Length)), Kit.Ink, Kit.Display, w * .9f);
            for (int i = 0; i < 6; i++) Kit.Box(g.transform, new Vector3(-w * (i % 3 == 2 ? .1f : .02f), h * (.2f - i * .1f), -.0022f), new Vector3(w * (i % 3 == 2 ? .5f : .72f), h * .018f, .001f), "grey", 0);
            DocHot(g, doc); return g;
        }

        /// A framed poster with a flattened model for a picture. Wall coordinates as OnWall.
        public Transform Poster(int wall, float x, float y, float w, float h, string mat, Color ink, string title, string sub, string model, float size, float yaw = 0, float lift = 0)
        {
            var n = OnWall(wall, x, y, .012f); Kit.Box(n, Vector3.zero, new Vector3(w + .05f, h + .05f, .024f), "wood_dark", .006f); Kit.Box(n, new Vector3(0, 0, -.004f), new Vector3(w, h, .022f), mat, 0); Kit.Box(n, new Vector3(0, h * .1f, -.005f), new Vector3(w * .84f, h * .52f, .022f), "paper", 0);
            var p = Fitted(model, "poster picture", w * size, h * .44f, n, yaw).transform; p.localPosition = new Vector3(0, -h * .13f + lift, -.02f); p.localScale = new Vector3(1, 1, .06f); foreach (var c in p.GetComponentsInChildren<Collider>()) DestroyImmediate(c);
            Kit.Text(n, new Vector3(0, h * .425f, -.0165f), title, h * .085f, ink, Kit.Display, w * .9f); Kit.Text(n, new Vector3(0, -h * .33f, -.0165f), sub, h * .05f, ink, Kit.Body, w * .86f); return n;
        }

        // ---- light
        public Light Lit(LightType t, Vector3 p, int hex, float power, float range = 8, bool shadow = false, Vector3 euler = default, float spot = 80)
        {
            var g = Kit.Node(transform, p, t + " light", Quaternion.Euler(euler)); var l = g.AddComponent<Light>(); l.type = t; l.color = Mats.C(hex); l.intensity = power; l.range = range; l.spotAngle = spot; l.innerSpotAngle = spot * .5f; l.shadows = shadow ? LightShadows.Soft : LightShadows.None; l.shadowStrength = .85f; l.renderMode = LightRenderMode.ForcePixel; return l;
        }
        public void Ambient(int sky, int side, int ground, float k = 1, int fog = 0, float density = 0)
        {
            Game.Fill(Mats.C(sky) * k, Mats.C(side) * k, Mats.C(ground) * k);
            RenderSettings.fog = density > 0; RenderSettings.fogMode = FogMode.ExponentialSquared; RenderSettings.fogColor = Mats.C(fog); RenderSettings.fogDensity = density;
        }

        // ---- the box you are in
        public static readonly Rect[] NoHoles = new Rect[0];
        /// Room centred on x=0,z=0. Walls: 0 north(+z) 1 east(+x) 2 south(-z) 3 west(-x). Hole rects are in wall space: x from the viewer's left, y up.
        public void Shell(float w, float d, float h, string[] walls, string floor, string ceil, string skirting = "wood", string cornice = null, Rect[][] holes = null, float dado = 0, string dadoMat = null)
        {
            Size = new Vector2(w, d); var root = Kit.Node(transform, Vector3.zero, "shell").transform;
            for (int i = 0; i < 4; i++)
            {
                if (walls[i % walls.Length] == null) continue; float len = i % 2 == 0 ? w : d, off = i % 2 == 0 ? d / 2 : w / 2; var q = Quaternion.Euler(0, i * 90, 0); var n = Kit.Node(root, q * new Vector3(-len / 2, 0, off), "wall" + i, q);
                var hs = holes != null && holes[i] != null ? holes[i] : NoHoles; Kit.Mesh(n.transform, Vector3.zero, MeshGen.Wall(len, h, hs), walls[i % walls.Length]); SolidWall(n.transform, len, h, hs);
                foreach (var r in hs) { float t = .16f; Kit.Box(n.transform, new Vector3(r.center.x, r.yMin - .02f, t / 2), new Vector3(r.width + .08f, .04f, t), skirting ?? "white", .004f); Kit.Box(n.transform, new Vector3(r.center.x, r.yMax + .02f, t / 2), new Vector3(r.width + .08f, .04f, t), skirting ?? "white", .004f); Kit.Box(n.transform, new Vector3(r.xMin - .02f, r.center.y, t / 2), new Vector3(.04f, r.height, t), skirting ?? "white", .004f); Kit.Box(n.transform, new Vector3(r.xMax + .02f, r.center.y, t / 2), new Vector3(.04f, r.height, t), skirting ?? "white", .004f); }
                void Rail(float y, float hh, float t, string m) { float x0 = 0; foreach (var r in hs.Where(r => r.yMin < y && r.yMax > y).OrderBy(r => r.x)) { if (r.xMin - x0 > .02f) Kit.Box(n.transform, new Vector3((x0 + r.xMin) / 2, y, -t / 2), new Vector3(r.xMin - x0, hh, t), m, .004f); x0 = r.xMax; } if (len - x0 > .02f) Kit.Box(n.transform, new Vector3((x0 + len) / 2, y, -t / 2), new Vector3(len - x0, hh, t), m, .004f); }
                if (skirting != null) Rail(.07f, .14f, .025f, skirting); if (cornice != null) Rail(h - .05f, .1f, .06f, cornice);
                if (dado > 0) { Rail(dado, .05f, .03f, skirting ?? "white"); if (dadoMat != null) { var hs2 = hs.Where(r => r.yMin < dado).Select(r => new Rect(r.x, r.y, r.width, Mathf.Min(r.yMax, dado) - r.y)).ToArray(); Kit.Mesh(n.transform, new Vector3(0, 0, -.006f), MeshGen.Wall(len, dado, hs2, 1, 1, 1, 0), dadoMat); } }
            }
            var f = Kit.Mesh(root, new Vector3(-w / 2, 0, -d / 2), MeshGen.Wall(w, d, NoHoles), floor, "floor"); f.transform.localEulerAngles = new Vector3(90, 0, 0);
            Block(new Vector3(0, -.25f, 0), new Vector3(w + 2, .5f, d + 2));
            if (ceil != null) { var c = Kit.Mesh(root, new Vector3(-w / 2, h, d / 2), MeshGen.Wall(w, d, NoHoles, .8f, .8f, .8f, .8f), ceil, "ceiling"); c.transform.localEulerAngles = new Vector3(-90, 0, 0); }
        }
        void SolidWall(Transform n, float len, float h, Rect[] hs) { var g = new GameObject("solid"); g.transform.SetParent(n, false); g.layer = 7; var c = g.AddComponent<BoxCollider>(); c.center = new Vector3(len / 2, h / 2, .25f); c.size = new Vector3(len + 1, h, .5f); }

        // ---- wall coordinates: a node on wall i, x metres right of centre as you face it, y up, forward into the wall
        public Transform OnWall(int i, float x, float y, float off = 0) { float o = (i % 2 == 0 ? Size.y : Size.x) / 2; var q = Quaternion.Euler(0, i * 90, 0); return Kit.Node(transform, q * new Vector3(x, 0, o - off) + Vector3.up * y, "wall" + i, q).transform; }

        // ---- the way out
        public Hot ExitDoor(int wall, float x, string model, Func<string> notYet, Action before = null)
        {
            var n = OnWall(wall, x, 0); var g = Prop(model, Vector3.zero, 0, 1, n); var leaf = Part(g, "leaf"); var glow = Kit.Quad(n, new Vector3(0, 1.02f, -.012f), .86f, 2.04f, Mats.Get("void"));
            var knob = Kit.Node(leaf, Vector3.zero, "knob"); var km = Prop("handel", Vector3.zero, 0, .9f, knob.transform); knob.SetActive(false); var at = Part(g, "knobAt"); knob.transform.position = at.position; knob.transform.rotation = n.rotation;
            var h = Kit.Hot(g, "The way out", null); h.use = () =>
            {
                var m = notYet?.Invoke(); if (m != null) { Handel(m); Audio.Play("rattle"); Tw.Shake(leaf, .004f); return; }
                if (Has("exit")) return; before?.Invoke(); Fire("exit");
            };
            On("exit", inst =>
            {
                if (Bot.Active) { Finish(); return; }
                knob.SetActive(true); Game.I.Player.Frozen = true; Audio.Play("doorknob"); Tw.Turn(knob.transform, knob.transform.localRotation * Quaternion.Euler(0, 0, 90), .6f, () => { Audio.Play("dooropen"); Tw.Turn(leaf, Quaternion.Euler(0, -105, 0), 1.3f); Tw.Wait(this, 1.4f, Finish); });
            });
            return h;
        }
        public Vector3 ProbeAt = new Vector3(0, 1.5f, 0);

    }
}
