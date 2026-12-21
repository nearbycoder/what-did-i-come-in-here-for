using UnityEngine;

namespace Wdi
{
    /// The title backdrop: ten doors down a corridor that doesn't end.
    public class Hallway : MonoBehaviour
    {
        Transform cam; float t; GameObject handel;
        public void Build()
        {
            var g = Game.I; g.Look(1.0f, 14, 12, .7f, .38f, 0xfff0e0); var tr = transform; RenderSettings.fog = true; RenderSettings.fogMode = FogMode.ExponentialSquared; RenderSettings.fogColor = Mats.C(0x140d14); RenderSettings.fogDensity = .055f; var sh = new UnityEngine.Rendering.SphericalHarmonicsL2(); sh.AddAmbientLight(Mats.C(0x8a6a78).linear * 1.1f); RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight; RenderSettings.ambientSkyColor = RenderSettings.ambientEquatorColor = RenderSettings.ambientGroundColor = Mats.C(0x8a6a78); RenderSettings.ambientProbe = sh; g.Cam.backgroundColor = Mats.C(0x140d14);
            float L = 30, W = 3.2f, H = 2.9f; void Wall(Vector3 p, Vector3 e, float w, float h, string m) { var x = Kit.Mesh(tr, p, MeshGen.Wall(w, h, null), m); x.transform.localEulerAngles = e; }
            Wall(new Vector3(-W / 2, 0, -2), new Vector3(0, -90, 0), L, H, "wp_damask"); Wall(new Vector3(W / 2, 0, L - 2), new Vector3(0, 90, 0), L, H, "wp_damask"); Wall(new Vector3(-W / 2, 0, -2), new Vector3(90, 0, 0), W, L, "planks_dark"); Wall(new Vector3(-W / 2, H, L - 2), new Vector3(-90, 0, 0), W, L, "ceiling_dark"); Kit.Box(tr, new Vector3(0, .004f, 12), new Vector3(1.3f, .012f, 28), "carpet_red", .002f);
            foreach (var s in new[] { -1, 1 }) { Kit.Box(tr, new Vector3(s * (W / 2 - .012f), .09f, 12), new Vector3(.025f, .18f, L), "wood_dark", .004f); Kit.Box(tr, new Vector3(s * (W / 2 - .015f), H - .06f, 12), new Vector3(.06f, .12f, L), "gold", .01f); }
            string[] d = { "door_kitchen", "door_bureau", "door_train", "door_toy", "door_dark", "door_crypt", "door_hatch", "door_ice", "door_hotel", "door_mind" };
            for (int i = 0; i < 10; i++)
            {
                int s = i % 2 == 0 ? 1 : -1; float z = 1.6f + i * 1.75f; var n = Kit.Node(tr, new Vector3(s * W / 2, 0, z), "door", Quaternion.Euler(0, 90 * s, 0)); var m = Instantiate(Resources.Load<GameObject>("Models/" + d[i]), n.transform, false); var c = RoomInfo.All[i].accent; bool done = Save.D.rooms[i].done; var leaf = Room.Part(m, "leaf"); Kit.Quad(n.transform, new Vector3(0, 1.02f, -.012f), .86f, 2.04f, Mats.Glow(c, 1.5f)); if (i == 0 || done || Save.Unlocked(i)) leaf.localRotation = Quaternion.Euler(0, done ? -28 : -12, 0); var h = Instantiate(Resources.Load<GameObject>("Models/handel"), leaf, false); h.transform.position = Room.Part(m, "knobAt").position; h.transform.rotation = n.transform.rotation; h.transform.localScale *= .8f; foreach (var r in h.GetComponentsInChildren<Transform>()) if (r.name.StartsWith("eye") || r.name == "mouth" || r.name == "brow") r.gameObject.SetActive(false);
                var l = Kit.Node(n.transform, new Vector3(0, 1.5f, -.8f), "l").AddComponent<Light>(); l.type = LightType.Point; l.color = Color.Lerp(c, Mats.C(0xffd9a0), .45f); l.range = 3.8f; l.intensity = 4.2f; Kit.Text(n.transform, new Vector3(0, 2.36f, -.03f), (i + 1).ToString(), .16f, Mats.C(0xffd27a), Kit.Display);
            }
            var k = Kit.Node(tr, new Vector3(-.4f, 1.9f, -1.4f), "k").AddComponent<Light>(); k.type = LightType.Point; k.color = Mats.C(0xffe2b8); k.range = 5; k.intensity = 4; k.shadows = LightShadows.Soft;
            handel = Instantiate(Resources.Load<GameObject>("Models/handel"), tr, false); handel.transform.localPosition = new Vector3(.42f, 1.42f, -.55f); handel.transform.localScale *= 2.6f; Kit.Text(tr, new Vector3(0, 99, 0), "", .1f, Color.white); cam = g.Cam.transform; g.Cam.fieldOfView = 58; Update();
        }
        void Update()
        {
            t += Time.deltaTime; if (!cam) return; cam.SetPositionAndRotation(new Vector3(Mathf.Sin(t * .21f) * .06f - .1f, 1.5f + Mathf.Sin(t * .3f) * .03f, -1.72f), Quaternion.Euler(3 + Mathf.Sin(t * .23f) * .6f, 3 + Mathf.Sin(t * .17f) * 1.6f, 0));
            handel.transform.localPosition = new Vector3(.42f, 1.42f + Mathf.Sin(t * 1.1f) * .022f, -.55f); handel.transform.localRotation = Quaternion.Euler(Mathf.Sin(t * .9f) * 5, 14 + Mathf.Sin(t * .6f) * 14, Mathf.Sin(t * .7f) * 5); foreach (Transform x in handel.GetComponentsInChildren<Transform>()) if (x.name.StartsWith("eye")) x.localScale = new Vector3(1, t % 4.2f < .14f ? .08f : 1, 1);
        }
    }
}
