using System.Collections.Generic;
using UnityEngine;

namespace Wdi
{
    public class Speaker { public string name, model, voice; public float pitch; public Color color; }
    public static class Cast
    {
        static Speaker S(string n, string m, string v, float p, int c) => new Speaker { name = n, model = m, voice = v, pitch = p, color = Mats.C(c) };
        public static readonly Dictionary<string, Speaker> All = new Dictionary<string, Speaker>
        {
            ["handel"] = S("Handel", "handel", "brass", 1f, 0xf2b84b), ["placed"] = S("Ms. Placed", "placed", "reed", 1.15f, 0xcfa6ec), ["you"] = S("You", "lightbulb_big", "reed", .9f, 0xf4f0e6),
            ["captain"] = S("Captain Gill", "goldfish_face", "bubble", 1.2f, 0xf28a34), ["tibia"] = S("Great-Aunt Tibia", "skull", "bone", 1.25f, 0xe9ddc0), ["humphrey"] = S("Uncle Humerus", "skull", "bone", .75f, 0xe9ddc0), ["patella"] = S("Cousin Patella", "skull", "bone", 1.0f, 0xe9ddc0),
            ["penguin"] = S("Dr. Pengelly", "penguin_face", "squeak", 1f, 0x8fd8f5), ["phone"] = S("The Phone System", "phone_face", "reed", 1.35f, 0x9db08a), ["nana"] = S("Nana", "nana_face", "reed", .95f, 0xf49ab8), ["jack"] = S("Jack (in the box)", "jack_face", "squeak", 1.2f, 0xe0453a), ["concierge"] = S("The Concierge", "bell_desk", "reed", .7f, 0xf08a3c), ["conductor"] = S("Tannoy", "tannoy_face", "brass", .8f, 0xb5483a),
        };
    }

    /// A tiny stage far below the floor where whoever is talking gets filmed for the HUD, and where item icons are photographed.
    public class Portrait : MonoBehaviour
    {
        public RenderTexture RT; Camera cam, iconCam; Transform stage; readonly Dictionary<string, GameObject> models = new Dictionary<string, GameObject>(); string now; float mouth, talk, blink = 2, look; Vector3 gaze; readonly Dictionary<string, Texture2D> icons = new Dictionary<string, Texture2D>(); Light key; float mood;
        const int L = 8;
        public void Init()
        {
            transform.position = new Vector3(0, -60, 0); stage = Kit.Node(transform, Vector3.zero, "stage").transform; RT = new RenderTexture(256, 256, 16, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            cam = Cam("portrait cam", RT); cam.transform.localPosition = new Vector3(0, 0, -.62f); cam.fieldOfView = 17;
            var g = Kit.Node(transform, new Vector3(-.5f, .5f, -.8f), "key"); key = g.AddComponent<Light>(); key.type = LightType.Point; key.range = 4; key.intensity = 1.6f; key.color = Mats.C(0xfff0d8); var f = Kit.Node(transform, new Vector3(.7f, -.1f, -.5f), "fill").AddComponent<Light>(); f.type = LightType.Point; f.range = 4; f.intensity = .7f; f.color = Mats.C(0xa8c8ff);
            Show("handel");
        }
        public void Shoot() => cam.Render();
        static bool Under(Transform t, string n) { for (; t; t = t.parent) if (t.name.StartsWith(n)) return true; return false; }
        /// Cut-outs for the icon, the site and the cheat sheet.
        public void Press(string dir)
        {
            System.IO.Directory.CreateDirectory(dir); var c = Cam("press", null); c.enabled = false; c.transform.localPosition = new Vector3(0, 0, -.62f); c.fieldOfView = 17; stage.gameObject.SetActive(false); var rt = new RenderTexture(1024, 1024, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 8 }; c.targetTexture = rt; key.intensity = 2.6f; var rim = Kit.Node(transform, new Vector3(.45f, .35f, -.75f), "rim").AddComponent<Light>(); rim.type = LightType.Point; rim.range = 4; rim.intensity = 1.7f; rim.color = Mats.C(0xffe9d0); var sh = new UnityEngine.Rendering.SphericalHarmonicsL2(); sh.AddAmbientLight(new Color(.62f, .58f, .6f)); var keep = RenderSettings.ambientProbe; RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Custom; RenderSettings.ambientProbe = sh;
            void One(string m, string file, Vector3 e, float zoom = 1, System.Predicate<Transform> hide = null) { var src = Resources.Load<GameObject>("Models/" + m); if (!src) return; var h = Kit.Node(transform, Vector3.zero, "press").transform; Instantiate(src, h, false); h.localRotation = Quaternion.Euler(e); SetLayer(h.gameObject); Frame(h.gameObject, .172f * zoom); if (hide != null) foreach (var r in h.GetComponentsInChildren<Renderer>()) if (hide(r.transform)) r.enabled = false; c.Render(); RenderTexture.active = rt; var t = new Texture2D(1024, 1024, TextureFormat.RGBA32, false); t.ReadPixels(new Rect(0, 0, 1024, 1024), 0, 0); t.Apply(); RenderTexture.active = null; System.IO.File.WriteAllBytes($"{dir}/{file}.png", t.EncodeToPNG()); DestroyImmediate(t); DestroyImmediate(h.gameObject); }
            foreach (var kv in Cast.All) if (kv.Value.model != null) One(kv.Value.model, "cast_" + kv.Key, new Vector3(2, -8, 0)); One("handel", "handel_front", Vector3.zero); One("handel", "handel_blank", Vector3.zero, 1, t => Under(t, "eye")); One("handel", "handel_left", new Vector3(6, 24, -4)); One("handel", "handel_right", new Vector3(6, -24, 4));
            for (int i = 0; i < 10; i++) if (RoomInfo.All[i].mementoModel != null) One(RoomInfo.All[i].mementoModel, "mem_" + (i + 1), new Vector3(16, -24, 0)); foreach (var d in new[] { "door_kitchen", "door_bureau", "door_train", "door_toy", "door_dark", "door_crypt", "door_hatch", "door_ice", "door_hotel", "door_mind" }) { One(d, d, Vector3.zero); One(d, d + "_leaf", Vector3.zero, 1, t => !Under(t, "leaf")); One(d, d + "_frame", Vector3.zero, 1, t => Under(t, "leaf")); }
            foreach (var m in new[] { "sock", "cake_home", "matchbox", "teapot", "nana", "placed", "penguin", "goldfish", "teddy", "loco", "phone", "skull", "cuckoo", "fridge", "typewriter", "sundae" }) One(m, m, new Vector3(12, -26, 0)); stage.gameObject.SetActive(true); key.intensity = 1.6f; Destroy(rim.gameObject); RenderSettings.ambientProbe = keep;
        }
        Camera Cam(string n, RenderTexture rt) { var c = Kit.Node(transform, Vector3.zero, n).AddComponent<Camera>(); c.cullingMask = 1 << L; c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = new Color(0, 0, 0, 0); c.targetTexture = rt; c.nearClipPlane = .01f; c.farClipPlane = 5; c.allowHDR = false; return c; }
        static void SetLayer(GameObject g) { foreach (var t in g.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = L; }
        public void Show(string who)
        {
            if (now == who) return; var m = Cast.All[who].model; if (m == null) return; if (now != null && models.TryGetValue(now, out var o)) o.SetActive(false); now = who;
            if (!models.TryGetValue(who, out var g)) { var src = Resources.Load<GameObject>("Models/" + m); if (!src) return; g = Instantiate(src, stage, false); g.transform.localPosition = Vector3.zero; SetLayer(g); Frame(g, .2f); models[who] = g; }
            g.SetActive(true);
        }
        void Frame(GameObject g, float size) { var b = new Bounds(); bool any = false; foreach (var r in g.GetComponentsInChildren<Renderer>()) { if (!any) { b = r.bounds; any = true; } else b.Encapsulate(r.bounds); } float k = size / Mathf.Max(b.size.x, b.size.y); var root = g.transform; var off = b.center - root.position; root.localScale = root.localScale * k; root.position -= off * k; }
        float lip = -1; public void Talk(float t, float open = -1) { talk = t; lip = open; } public void Quiet() => talk = 0;
        void Update()
        {
            if (now == null || !models.TryGetValue(now, out var g) || !g) return; float dt = Time.unscaledDeltaTime; talk -= dt; mouth = Mathf.Lerp(mouth, talk > 0 ? lip >= 0 ? lip : .5f + .5f * Mathf.Sin(Time.unscaledTime * 26) : .12f, dt * 22); blink -= dt; if (blink < -.13f) blink = Random.Range(1.6f, 5); look -= dt; if (look < 0) { look = Random.Range(.7f, 2.5f); gaze = new Vector3(Random.Range(-1f, 1f), Random.Range(-.6f, .6f)); }
            stage.localRotation = Quaternion.Euler(Mathf.Sin(Time.unscaledTime * 1.3f) * 3 + (talk > 0 ? Mathf.Sin(Time.unscaledTime * 13) * (lip >= 0 ? lip * 2 : 2.5f) : 0), Mathf.Sin(Time.unscaledTime * .7f) * 9, Mathf.Sin(Time.unscaledTime * .9f) * 3);
            foreach (Transform t in g.GetComponentsInChildren<Transform>())
            {
                if (t.name == "mouth") t.localScale = new Vector3(1, 1, 1) + Up(t) * (mouth * 1.6f - .3f);
                else if (t.name.StartsWith("eye")) t.localScale = Vector3.one - Up(t) * (blink < 0 ? .92f : 0);
            }
        }
        static Vector3 Up(Transform t) { var u = t.parent.InverseTransformDirection(Vector3.up); u = Quaternion.Inverse(t.localRotation) * Vector3.up; return Mathf.Abs(u.y) > .7f ? Vector3.up : Mathf.Abs(u.z) > .7f ? Vector3.forward : Vector3.right; }

        public Texture2D Icon(ItemDef d)
        {
            if (icons.TryGetValue(d.id + d.model, out var t) && t) return t; var src = Resources.Load<GameObject>("Models/" + d.model); if (!src) return null;
            var rt = RenderTexture.GetTemporary(144, 144, 16, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB, 4); if (!iconCam) { iconCam = Cam("icon cam", null); iconCam.enabled = false; }
            stage.gameObject.SetActive(false); var h = Kit.Node(transform, Vector3.zero, "icon").transform; var g = Instantiate(src, h, false); h.localRotation = Quaternion.Euler(18, -28, 0) * Quaternion.Euler(d.euler); SetLayer(g); Frame(h.gameObject, .17f * d.zoom); iconCam.transform.localPosition = new Vector3(0, 0, -.62f); iconCam.fieldOfView = 17; iconCam.targetTexture = rt; iconCam.Render();
            var old = RenderTexture.active; RenderTexture.active = rt; t = new Texture2D(144, 144, TextureFormat.RGBA32, false); t.ReadPixels(new Rect(0, 0, 144, 144), 0, 0); t.Apply(); RenderTexture.active = old; iconCam.targetTexture = null; RenderTexture.ReleaseTemporary(rt); DestroyImmediate(h.gameObject); stage.gameObject.SetActive(true); return icons[d.id + d.model] = t;
        }
    }
}
