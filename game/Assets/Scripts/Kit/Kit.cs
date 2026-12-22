using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Wdi
{
    /// Everything has an auto-solver so the bot can prove each room is completable through its real controls.
    public interface ISolvable { IEnumerator AutoSolve(Bot b); }

    public static class Kit
    {
        static readonly Dictionary<string, TMP_FontAsset> fonts = new Dictionary<string, TMP_FontAsset>();
        public static TMP_FontAsset Font(string n) { if (!fonts.TryGetValue(n, out var f) || !f) fonts[n] = f = Resources.Load<TMP_FontAsset>("Fonts/" + n); return f; }
        public const string Display = "DisplaySDF", Type = "TypeSDF", Hand = "HandSDF", Body = "BodySDF";

        public static GameObject Node(Transform p, Vector3 lp, string name = "node", Quaternion? r = null) { var g = new GameObject(name); g.transform.SetParent(p, false); g.transform.localPosition = lp; g.transform.localRotation = r ?? Quaternion.identity; return g; }
        public static GameObject Mesh(Transform p, Vector3 lp, Mesh m, string mat, string name = "mesh") => Mesh(p, lp, m, Mats.Get(mat), name);
        public static GameObject Mesh(Transform p, Vector3 lp, Mesh m, Material mat, string name = "mesh")
        { var g = Node(p, lp, name); g.AddComponent<MeshFilter>().sharedMesh = m; g.AddComponent<MeshRenderer>().sharedMaterial = mat; return g; }
        public static GameObject Box(Transform p, Vector3 lp, Vector3 size, string mat, float bevel = .008f, string name = "box") => Mesh(p, lp, MeshGen.Box(size, bevel), mat, name);
        public static GameObject Cyl(Transform p, Vector3 lp, float r, float h, string mat, Vector3 euler = default, float bevel = .005f) { var g = Mesh(p, lp, MeshGen.Cyl(r, h, bevel), mat, "cyl"); g.transform.localEulerAngles = euler; return g; }
        public static GameObject Ball(Transform p, Vector3 lp, float r, string mat) => Mesh(p, lp, MeshGen.Ball(r), mat, "ball");
        public static GameObject Quad(Transform p, Vector3 lp, float w, float h, Material m) { var g = Mesh(p, lp, MeshGen.Quad(w, h), m, "quad"); g.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; return g; }

        /// Text facing -Z of its parent. size is cap-ish height in metres.
        public static TextMeshPro Text(Transform p, Vector3 lp, string s, float size, Color c, string font = Body, float width = 2, TextAlignmentOptions al = TextAlignmentOptions.Center, float height = 0)
        {
            var g = Node(p, lp, "text"); var t = g.AddComponent<TextMeshPro>(); t.font = Font(font); t.fontSize = size * 14f; t.color = c; t.alignment = al; t.rectTransform.sizeDelta = new Vector2(width, height > 0 ? height : size * 3); t.textWrappingMode = height > 0 ? TextWrappingModes.Normal : TextWrappingModes.NoWrap; t.overflowMode = TextOverflowModes.Overflow; t.richText = true; t.text = s;
            if (height <= 0 && al == TextAlignmentOptions.Center) { t.rectTransform.sizeDelta = new Vector2(width, size * 40); t.fontSizeMax = size * 14f; t.fontSizeMin = size * 4f; t.enableAutoSizing = true; } // one line never spills off its button, note or screen
            t.renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; return t;
        }
        public static readonly Color Ink = Mats.C(0x2a2320), Pale = Mats.C(0xfff4dc);

        public static Hot Hot(GameObject g, string label, Action use = null, float prio = 0) { var h = g.GetComponent<Hot>() ?? g.AddComponent<Hot>(); h.label = label; h.use = use; h.prio = prio; if (Game.I.Room && Game.I.Room.Ready) h.Init(); return h; }

        /// Make a prop something you lean in to.
        public static Station Station(GameObject root, string title, Vector3 center, float w, float h, Vector3? view = null, Vector3 boxC = default, Vector3 boxS = default)
        {
            var s = root.AddComponent<Station>(); s.title = title; s.center = center; s.w = w; s.h = h; if (view.HasValue) { s.view = view.Value; if (Mathf.Abs(Vector3.Dot(s.view.normalized, Vector3.up)) > .95f) s.up = Vector3.forward; }
            s.glow = root.GetComponentsInChildren<Renderer>().Where(r => !r.GetComponent<TMP_Text>()).ToArray();
            var e = Node(root.transform, Vector3.zero, "entry"); var hot = e.AddComponent<Hot>(); hot.isEntry = true; hot.station = s; hot.label = title; s.entry = hot;
            var c = e.AddComponent<BoxCollider>(); c.isTrigger = true;
            if (boxS == default) { var tmp = Wdi.Hot.Fit(root); c.center = tmp.center; c.size = tmp.size + Vector3.one * .02f; UnityEngine.Object.DestroyImmediate(tmp); } else { c.center = boxC; c.size = boxS; }
            hot.use = () => { var msg = s.blocked?.Invoke(); if (msg != null) { Game.I.Room.Handel(msg); Audio.Play("tap"); } else Game.I.Player.Focus(s); };
            return s;
        }

        public static Btn Btn(Transform p, Vector3 lp, Vector2 size, string label, string mat, Action click, Color? ink = null, float depth = .025f, string font = Body, float ts = 0, string name = null)
        {
            var g = Node(p, lp, name ?? "btn " + label); var b = g.AddComponent<Btn>(); b.body = Mesh(g.transform, Vector3.zero, MeshGen.Box(new Vector3(size.x, size.y, depth), Mathf.Min(.008f, size.y * .2f)), mat).transform; b.click = click; b.depth = depth;
            b.text = Text(b.body, new Vector3(0, 0, -depth / 2 - .0015f), label, ts > 0 ? ts : Mathf.Min(size.y * .5f, size.x * (font == Type ? .92f : 1.1f) / Mathf.Max(1, label.Length)), ink ?? Ink, font, size.x * .9f);
            Hot(g, label, b.Press); return b;
        }
        public static Lamp Lamp(Transform p, Vector3 lp, float r, Color c, bool on = false, float power = 2.4f)
        {
            var g = Mesh(p, lp, MeshGen.Lathe($"lamp{r}", new[] { new Vector2(r, 0), new Vector2(r * .92f, r * .45f), new Vector2(r * .6f, r * .8f), new Vector2(0, r * .95f) }, 16), "lamp_off", "lamp"); g.transform.localEulerAngles = new Vector3(-90, 0, 0);
            Mesh(g.transform, new Vector3(0, -.002f, 0), MeshGen.Cyl(r * 1.25f, .008f), "steel_dark"); var l = g.AddComponent<Lamp>(); l.r = g.GetComponent<MeshRenderer>(); l.onMat = Mats.Glow(c, power); l.offMat = Mats.Tint("lamp_off", Color.Lerp(c, Color.black, .72f)); l.Set(on); return l;
        }
        public static TextMeshPro Screen(Transform p, Vector3 lp, Vector2 size, string s, Color c, float ts = 0, string font = Type, string bezel = "charcoal")
        {
            if (bezel != null) Box(p, lp + new Vector3(0, 0, .006f), new Vector3(size.x + .03f, size.y + .03f, .02f), bezel, .008f); Box(p, lp, new Vector3(size.x, size.y, .012f), "screen", .004f);
            return Text(p, lp + new Vector3(0, 0, -.0085f), s, ts > 0 ? ts : size.y * .5f, c * 1.4f, font, size.x * .94f);
        }
        public static Tumbler Tumbler(Transform p, Vector3 lp, string alphabet, int start, float size = .09f, string mat = "ivory", Action change = null)
        {
            var g = Node(p, lp, "tumbler"); var t = g.AddComponent<Tumbler>(); t.alphabet = alphabet; t.index = start; t.change = change;
            Box(g.transform, new Vector3(0, 0, .01f), new Vector3(size * 1.02f, size * 1.3f, .03f), "steel_dark", .006f); t.drum = Mesh(g.transform, Vector3.zero, MeshGen.Box(new Vector3(size * .86f, size * 1.05f, .03f), .012f), mat).transform;
            t.text = Text(t.drum, new Vector3(0, 0, -.0165f), "", size * .62f, Ink, Type, size); t.Refresh();
            t.up = Btn(g.transform, new Vector3(0, size * .98f, 0), new Vector2(size * .86f, size * .42f), "▲", "brass", () => t.Step(1), Ink, .02f); t.down = Btn(g.transform, new Vector3(0, -size * .98f, 0), new Vector2(size * .86f, size * .42f), "▼", "brass", () => t.Step(-1), Ink, .02f);
            t.up.Hot.label = t.down.Hot.label = ""; return t;
        }
        public static CodeLock Lock(Transform p, Vector3 lp, string alphabet, string answer, Action solved, float size = .09f, string plate = "steel", Rng r = null, string font = null)
        {
            var g = Node(p, lp, "lock"); var l = g.AddComponent<CodeLock>(); l.answer = answer; l.solved = solved; int n = answer.Length; float pitch = size * 1.12f;
            if (plate != null) Box(g.transform, new Vector3(0, 0, .035f), new Vector3(n * pitch + size * .5f, size * 3, .03f), plate, .012f);
            for (int i = 0; i < n; i++) { int s = 0; if (alphabet[s] == answer[i]) s = 1 % alphabet.Length; var t = Tumbler(g.transform, new Vector3((i - (n - 1) / 2f) * pitch, 0, 0), alphabet, s, size, "ivory", l.Check); if (font != null) t.text.font = Font(font); l.t.Add(t); }
            return l;
        }
        public static Keypad Keypad(Transform p, Vector3 lp, string answer, Action solved, float k = 1, string body = "charcoal", string key = "ivory", int max = 0)
        {
            var g = Node(p, lp, "keypad"); g.transform.localScale = Vector3.one * k; var pad = g.AddComponent<Keypad>(); pad.answer = answer; pad.solved = solved; pad.max = max > 0 ? max : answer.Length;
            Box(g.transform, new Vector3(0, -.02f, .03f), new Vector3(.3f, .46f, .04f), body, .015f); pad.screen = Screen(g.transform, new Vector3(0, .15f, .002f), new Vector2(.24f, .07f), "", Mats.C(0x7dffb0), .042f);
            string keys = "789456123C0>"; for (int i = 0; i < 12; i++) { char c = keys[i]; var b = Btn(g.transform, new Vector3((i % 3 - 1) * .08f, .06f - (i / 3) * .07f, 0), new Vector2(.068f, .058f), c == '>' ? "OK" : c.ToString(), c == 'C' ? "red" : c == '>' ? "green" : key, () => pad.Key(c), c == 'C' || c == '>' ? Pale : Ink); pad.keys[c] = b; }
            pad.Refresh(); return pad;
        }
        public static Dial Dial(Transform p, Vector3 lp, float r, string[] marks, int start, Action<int> change, string mat = "bakelite", float sweep = 360, float ts = 0, bool labels = true, string ink = "FFF4DC", float spread = 1.42f)
        {
            var g = Node(p, lp, "dial"); var d = g.AddComponent<Dial>(); d.n = marks.Length; d.index = start; d.change = change; d.sweep = sweep; d.marks = marks;
            d.knob = Node(g.transform, Vector3.zero, "knob").transform; Cyl(d.knob, new Vector3(0, 0, -.012f), r, .03f, mat, new Vector3(90, 0, 0), .006f); Cyl(d.knob, new Vector3(0, 0, -.034f), r * .72f, .03f, mat, new Vector3(90, 0, 0), .008f); Box(d.knob, new Vector3(0, r * .5f, -.046f), new Vector3(r * .14f, r * .85f, .014f), "ivory", .003f);
            if (labels) for (int i = 0; i < d.n; i++) { float a = d.Angle(i) * Mathf.Deg2Rad; Text(g.transform, new Vector3(Mathf.Sin(a), Mathf.Cos(a), 0) * r * spread + new Vector3(0, 0, -.004f), marks[i], ts > 0 ? ts : r * .34f, HexC(ink), Body, r * 2); }
            d.Refresh(true); var h = Hot(g, "Turn", null); h.useAt = d.ClickAt; h.labelFn = () => d.marks[d.index]; var bc = g.AddComponent<BoxCollider>(); bc.isTrigger = true; bc.size = new Vector3(r * 2.1f, r * 2.1f, .08f); bc.center = new Vector3(0, 0, -.02f); return d;
        }
        public static Color HexC(string h) { ColorUtility.TryParseHtmlString("#" + h, out var c); return c; }
        public static Toggle Toggle(Transform p, Vector3 lp, float k, bool on, Action<bool> change, string label = "Switch", string mat = "brass")
        {
            var g = Node(p, lp, "toggle"); var t = g.AddComponent<Toggle>(); t.on = on; t.change = change; Box(g.transform, new Vector3(0, 0, .005f), new Vector3(k * .6f, k, .012f), "charcoal", .005f); t.arm = Node(g.transform, Vector3.zero, "arm").transform; Box(t.arm, new Vector3(0, 0, -k * .28f), new Vector3(k * .16f, k * .16f, k * .5f), mat, k * .05f); Ball(t.arm, new Vector3(0, 0, -k * .55f), k * .14f, "red"); t.Refresh(true);
            var h = Hot(g, label, t.Flip); var bc = g.AddComponent<BoxCollider>(); bc.isTrigger = true; bc.size = new Vector3(k * .8f, k * 1.1f, k * .7f); bc.center = new Vector3(0, 0, -k * .2f); return t;
        }
    }

    public class Btn : MonoBehaviour
    {
        public Transform body; public Action click; public float depth; public TextMeshPro text; public bool mute; Hot hot; public Hot Hot => hot ? hot : hot = GetComponent<Hot>();
        public void Press() { if (!mute) Audio.Play("click", .7f, UnityEngine.Random.Range(.95f, 1.06f)); var b = body; float d = depth * .45f; Tw.To(this, .16f, x => b.localPosition = new Vector3(0, 0, Mathf.Sin(x * Mathf.PI) * d)); click?.Invoke(); }
        public void Mat(string m) => body.GetComponent<MeshRenderer>().sharedMaterial = Mats.Get(m);
        public void Mat(Material m) => body.GetComponent<MeshRenderer>().sharedMaterial = m;
        public string Label { set { text.text = value; if (Hot) Hot.label = value; } }
    }
    public class Lamp : MonoBehaviour { public MeshRenderer r; public Material onMat, offMat; public bool On { get; private set; } public void Set(bool on) { On = on; r.sharedMaterial = on ? onMat : offMat; } }

    public class Tumbler : MonoBehaviour, ISolvable
    {
        public string alphabet; public int index; public Transform drum; public TextMeshPro text; public Action change; public Btn up, down; public bool locked; public char target;
        public char Char => alphabet[index];
        public void Refresh() => text.text = Char.ToString();
        public void Step(int d) { if (locked) return; index = (index + d + alphabet.Length) % alphabet.Length; Audio.Play("tick", .6f); var t = drum; Tw.To(this, .14f, x => { t.localRotation = Quaternion.Euler(d * 40 * (1 - x), 0, 0); if (x > .3f) Refresh(); }); Refresh(); change?.Invoke(); }
        public IEnumerator AutoSolve(Bot b) { int g = 0; while (Char != target && g++ < 80) { int f = (alphabet.IndexOf(target) - index + alphabet.Length) % alphabet.Length; yield return b.Press(f <= alphabet.Length / 2 ? up.Hot : down.Hot); } }
    }
    public class CodeLock : MonoBehaviour, ISolvable
    {
        public List<Tumbler> t = new List<Tumbler>(); public string answer; public Action solved; public bool open; public Func<string, bool> accept;
        public string Value => new string(t.Select(x => x.Char).ToArray());
        public void Check() { if (open) return; if (accept != null ? accept(Value) : Value == answer) { open = true; foreach (var x in t) x.locked = true; Audio.Play("unlock"); Tw.Wait(this, .35f, () => solved()); } }
        public void Show() { open = true; for (int i = 0; i < t.Count; i++) { t[i].index = Mathf.Max(0, t[i].alphabet.IndexOf(answer[i])); t[i].Refresh(); t[i].locked = true; } }
        public IEnumerator AutoSolve(Bot b) { for (int i = 0; i < t.Count; i++) { t[i].target = answer[i]; yield return t[i].AutoSolve(b); } }
    }
    public class Keypad : MonoBehaviour, ISolvable
    {
        public string answer, value = ""; public Action solved; public Action<string> wrong; public Func<string, bool> accept; public int max = 4; public TextMeshPro screen; public bool open; public Dictionary<char, Btn> keys = new Dictionary<char, Btn>(); public string idle; Station st;
        public void Refresh() => screen.text = value.Length > 0 ? value : idle ?? new string('-', Mathf.Min(max, 6));
        public void Key(char c)
        {
            if (open) return;
            if (c == 'C') value = ""; else if (c == '>') { Enter(); return; } else if (value.Length < max) { value += c; Audio.Play("beep", .5f, 1 + (c - '0') * .06f); }
            Refresh();
        }
        void Enter()
        {
            if (value.Length == 0) return;
            if (accept != null ? accept(value) : value == answer) { open = true; screen.text = "OK"; Audio.Play("unlock"); Tw.Wait(this, .4f, () => solved()); }
            else { Audio.Play("wrong"); Tw.Shake(transform); var v = value; value = ""; screen.text = "NOPE"; Tw.Wait(this, .7f, () => { if (!open) Refresh(); }); wrong?.Invoke(v); }
        }
        void Update()
        {
            if (!st) st = GetComponentInParent<Station>(); if (!st || !st.Focused || open || Game.I.Player.Frozen) return; var kb = Keyboard.current; if (kb == null) return;
            for (int i = 0; i < 10; i++) if (kb[(Key)((int)UnityEngine.InputSystem.Key.Digit1 + (i + 9) % 10)].wasPressedThisFrame || kb[(Key)((int)UnityEngine.InputSystem.Key.Numpad0 + i)].wasPressedThisFrame) keys[(char)('0' + i)].Press();
            if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame) keys['>'].Press(); if (kb.deleteKey.wasPressedThisFrame) keys['C'].Press();
        }
        public void Show(string s = "OK") { open = true; screen.text = s; }
        public IEnumerator AutoSolve(Bot b) { yield return b.Press(keys['C'].Hot); foreach (var c in answer) yield return b.Press(keys[c].Hot); yield return b.Press(keys['>'].Hot); }
    }
    public class Dial : MonoBehaviour, ISolvable
    {
        public int n, index, target; public float sweep; public Transform knob; public Action<int> change; public string[] marks; public bool locked, wrap = true;
        public float Angle(int i) => sweep >= 360 ? i * 360f / n : -sweep / 2 + i * sweep / Mathf.Max(1, n - 1);
        public void Refresh(bool now = false) { var q = Quaternion.Euler(0, 0, -Angle(index)); if (now) knob.localRotation = q; else Tw.Turn(knob, q, .16f); }
        public void ClickAt(Vector3 w) { var l = transform.InverseTransformPoint(w); Step(l.x < -.002f ? -1 : 1); }
        public void Step(int d) { if (locked) return; if (sweep >= 360) index = (index + d + n) % n; else { int k = index + d; if (k >= n) k = 0; if (k < 0) k = n - 1; index = k; } Audio.Play("tick", .7f, .9f + index * .03f); Refresh(); change?.Invoke(index); }
        public void Set(int i) { index = i; Refresh(true); }
        public IEnumerator AutoSolve(Bot b) { int g = 0; var h = GetComponent<Hot>(); while (index != target && g++ < 60) yield return b.Press(h); }
    }
    public class Toggle : MonoBehaviour
    {
        public bool on, locked; public Transform arm; public Action<bool> change;
        public void Refresh(bool now = false) => Tw.Turn(arm, Quaternion.Euler(on ? 32 : -32, 0, 0), .12f, null, now);
        public void Flip() { if (locked) { Audio.Play("tap"); return; } on = !on; Audio.Play("switch", .8f); Refresh(); change?.Invoke(on); }
        public void Set(bool v) { on = v; Refresh(true); }
    }
    /// Turns forever. Fans, reels, gears, regret.
    public class Spin : MonoBehaviour { public Vector3 rate; void Update() => transform.Rotate(rate * Time.deltaTime, Space.Self); }
    /// Bobs and sways a little so rooms feel alive.
    /// A label wrapped round something: turns on the thing's axis so it always reads square on.
    public class Faces : MonoBehaviour
    {
        public float yaw = 40, pitch;
        public static Transform On(Transform p, Vector3 lp, float pitch = 0) { var f = Kit.Node(p, lp, "faces").AddComponent<Faces>(); f.pitch = pitch; return f.transform; }
        void LateUpdate()
        {
            var d = transform.parent.InverseTransformPoint(Game.I.Cam.transform.position) - transform.localPosition;
            transform.localRotation = Quaternion.Euler(Mathf.Clamp(Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg, -pitch, pitch), Mathf.Clamp(Mathf.Atan2(-d.x, -d.z) * Mathf.Rad2Deg, -yaw, yaw), 0);
        }
    }
    public class Sway : MonoBehaviour { public Vector3 move, turn; public float speed = 1, phase; Vector3 p; Quaternion q; void Start() { p = transform.localPosition; q = transform.localRotation; } void Update() { float t = Time.time * speed + phase; transform.localPosition = p + move * Mathf.Sin(t); transform.localRotation = q * Quaternion.Euler(turn * Mathf.Sin(t * .83f + 1)); } }
    public class Flicker : MonoBehaviour { public Light l; float ph; public float amount = .3f, speed = 8; float b; void Start() { if (!l) l = GetComponent<Light>(); b = l.intensity; ph = UnityEngine.Random.value * 90; } void Update() => l.intensity = b * (1 - amount + amount * Mathf.PerlinNoise(Time.time * speed, ph)); }
}
