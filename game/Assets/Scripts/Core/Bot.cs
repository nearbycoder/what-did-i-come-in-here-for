using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Wdi
{
    /// Plays the game through the same colliders and buttons a person uses.
    ///   -bot                 solve every room on several seeds, check reach, check save replay, exit 0 or 1
    ///   -bot -room 3 -seeds 20
    ///   -shots <dir> [-room 3] [-solve n]   photograph rooms and every station
    public class Bot : MonoBehaviour
    {
        public static bool Auditing, Active, Fast, Touch, PressKit; static string shots, guide; static int only = 0, seeds = 4, firstSeed = 0; static readonly List<string> errors = new List<string>(); public static readonly List<string> Lines = new List<string>(); static bool cur, voices; static string ctx = ""; public static string UiDir; public static float Notch; public static Vector2Int Size = new Vector2Int(1600, 900);
        public static void ReadArgs()
        {
            var a = Environment.GetCommandLineArgs().Concat((Environment.GetEnvironmentVariable("WDI_ARGS") ?? "").Split(' ')).ToArray(); for (int i = 0; i < a.Length; i++) { string n = i + 1 < a.Length ? a[i + 1] : ""; if (a[i] == "-bot") Active = Fast = true; if (a[i] == "-audit") Active = Fast = Auditing = true; if (a[i] == "-voices") Active = Fast = voices = true; if (a[i] == "-shots") { Active = Fast = true; shots = n; } if (a[i] == "-guide") { Active = Fast = true; guide = n; } if (a[i] == "-notch") Notch = .07f; if (a[i] == "-touch") Touch = true; if (a[i] == "-press") PressKit = true; if (a[i] == "-size") { var q = n.Split('x'); Size = new Vector2Int(int.Parse(q[0]), int.Parse(q[1])); } if (a[i] == "-ui") { UiDir = n; Save.Mute = true; } if (a[i] == "-room") only = int.Parse(n); if (a[i] == "-seeds") seeds = int.Parse(n); if (a[i] == "-seed") firstSeed = int.Parse(n); }
            if (Active) Application.logMessageReceived += (m, s, t) => { if (t == LogType.Error || t == LogType.Exception || t == LogType.Assert) { errors.Add($"{ctx}: {m} {s.Split('\n').FirstOrDefault(x => x.Contains("Wdi"))}"); } };
        }
        public static void Heard(string w, string t, string spoken = null) { Lines.Add(w + ": " + t); if (Voice.Find(w, t, spoken) == null && t.Any(char.IsLetter) && Unvoiced.Add(w + ": " + t)) Console.WriteLine($"UNVOICED {w}\t{t.Replace("\n", " ")}\t{spoken}"); }
        static readonly HashSet<string> Unvoiced = new HashSet<string>();
        void Err(string s) { errors.Add(ctx + ": " + s); Out("   ! " + s); }
        static void Out(string s) { Debug.Log("[bot] " + s); }

        IEnumerator Start() { yield return null; if (voices) { ctx = "voices"; yield return Voice.Check(Err); } else if (Auditing) yield return AuditAll(); else if (guide != null) yield return Guide(); else if (shots != null) yield return Shots(); else yield return All(); foreach (var e in errors.Distinct()) Console.WriteLine("BOTERR " + e); Console.WriteLine($"BOTDONE errors={errors.Distinct().Count()}"); Application.Quit(errors.Count > 0 ? 1 : 0); }

        IEnumerator All()
        {
            for (int r = 1; r <= 10; r++)
            {
                if (only > 0 && r != only) continue; for (int s = firstSeed; s < firstSeed + seeds; s++)
                {
                    int seed = s == 0 ? 0 : s * 7717 + r; ctx = $"room {r} seed {seed}"; int e0 = errors.Count; Game.I.Load(r - 1, seed, null); yield return null; yield return null; var room = Game.I.Room; Flood(room); presses = 0;
                    if (s == 0) { foreach (var p in room.Puzzles) { if (p.hints.Any(string.IsNullOrEmpty)) Err("empty hint " + p.id); foreach (var n in p.needs) if (n.Length == 0) Err("bad need"); } if (room.SockSpots.Count < 3) Err("too few sock spots"); if (room.Items.Values.Any(i => !Resources.Load<GameObject>("Models/" + i.model))) Err("item model missing: " + string.Join(",", room.Items.Values.Where(i => !Resources.Load<GameObject>("Models/" + i.model)).Select(i => i.model))); }
                    yield return Run(room.Solution(this), 40);
                    foreach (var p in room.Puzzles) if (!room.Has(p.id)) Err("unsolved puzzle " + p.id); if (!room.Finished) Err("did not finish");
                    if (s == firstSeed) { foreach (var h in room.GetComponentsInChildren<Hot>()) if (h.name == "sock" && !Reach(h)) Err("unreachable sock at " + h.transform.position); }
                    var log = room.Log.Where(l => l != "exit").ToList(); int cut = log.Count / 2; var half = log.Take(cut).ToList(); Game.I.Load(r - 1, seed, half); yield return null; room = Game.I.Room; if (!half.All(room.Has)) Err("replay lost flags"); 
                    Out($"room {r} seed {seed}: {(errors.Count == e0 ? "OK" : "FAIL")} presses={presses} puzzles={room.Puzzles.Count}"); Console.WriteLine($"BOT room {r} seed {seed}: {(errors.Count == e0 ? "OK" : "FAIL")} presses={presses} puzzles={room.Puzzles.Count}");
                }
            }
        }
        IEnumerator Run(IEnumerator it, int depth)
        {
            while (true) { object c; try { if (!it.MoveNext()) yield break; c = it.Current; } catch (Exception e) { Err("solution threw " + e.Message + " " + e.StackTrace?.Split('\n').FirstOrDefault(x => x.Contains("Wdi"))); yield break; } if (c is IEnumerator sub) yield return Run(sub, depth - 1); else if (c is Skip) { } else yield return c; }
        }
        class Skip { } static readonly Skip skip = new Skip(); int presses;

        // ---- walking map
        HashSet<Vector2Int> walk = new HashSet<Vector2Int>(); const float G = .22f;
        void Flood(Room room)
        {
            Physics.SyncTransforms(); walk.Clear(); var q = new Queue<Vector2Int>(); var s = new Vector2Int(Mathf.RoundToInt(room.Spawn.x / G), Mathf.RoundToInt(room.Spawn.z / G)); if (!Free(s)) Err("spawn is inside something"); q.Enqueue(s); walk.Add(s);
            while (q.Count > 0 && walk.Count < 6000) { var c = q.Dequeue(); foreach (var d in new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right }) { var n = c + d; if (!walk.Contains(n) && Free(n)) { walk.Add(n); q.Enqueue(n); } } }
            if (walk.Count >= 6000) Err("player can escape the room bounds");
        }
        bool Free(Vector2Int c) { var p = new Vector3(c.x * G, 0, c.y * G); return !Physics.CheckCapsule(p + Vector3.up * .5f, p + Vector3.up * 1.4f, .23f, 1 << 7, QueryTriggerInteraction.Ignore); }
        public bool Reach(Hot h)
        {
            Physics.SyncTransforms(); var col = h.GetComponent<Collider>(); if (!col) return false; var b = col.bounds; var pts = new List<Vector3> { b.center }; if (col is BoxCollider bc) foreach (var k in new[] { new Vector3(.35f, 0, 0), new Vector3(-.35f, 0, 0), new Vector3(0, .35f, 0), new Vector3(0, -.35f, 0), new Vector3(0, 0, -.45f), new Vector3(0, .45f, -.4f) }) pts.Add(bc.transform.TransformPoint(bc.center + Vector3.Scale(bc.size, k)));
            foreach (var c in walk) { var e = new Vector3(c.x * G, 1.58f, c.y * G); if ((e - b.center).sqrMagnitude > 12 && b.SqrDistance(e) > 9) continue; foreach (var p in pts) if (Player.PickRay(new Ray(e, (p - e).normalized), null, out _) == h) return true; }
            return false;
        }
        bool InView(Hot h) { Physics.SyncTransforms(); var st = h.station; var col = h.GetComponent<Collider>(); if (!col) return false; foreach (var asp in new[] { 16 / 9f }) { st.Pose(asp, st.fov, out var pos, out var rot); var b = col.bounds; var l = Quaternion.Inverse(rot) * (b.center - pos); float t = Mathf.Tan(st.fov * .5f * Mathf.Deg2Rad); if (l.z <= 0 || Mathf.Abs(l.y) > l.z * t || Mathf.Abs(l.x) > l.z * t * asp) return false; bool hit = false; foreach (var o in new[] { Vector3.zero, new Vector3(.3f, 0, 0), new Vector3(-.3f, 0, 0), new Vector3(0, .3f, 0), new Vector3(0, -.3f, 0) }) { var p = b.center + Vector3.Scale(b.size, o); if (Player.PickRay(new Ray(pos, (p - pos).normalized), st, out _) == h) { hit = true; break; } } if (!hit) return false; } return true; }

        // ---- verbs used by Room.Solution
        public object Press(Hot h, string what = null)
        {
            presses++; if (!h) { Err("press on nothing " + what); return skip; } h.Init(); if (!h.gameObject.activeInHierarchy) { Err($"'{h.Label}' ({h.name}) is not active"); return skip; }
            if (h.station && !h.isEntry) { if (Game.I.Player.Station != h.station) { Err($"'{h.Label}' needs station {h.station.title}, at {Game.I.Player.Station?.title}"); return skip; } if (!InView(h)) Err($"'{h.Label}' ({h.name}) can't be clicked from station {h.station.title}"); }
            else { if (Game.I.Player.Station) Err($"'{h.Label}' pressed while in {Game.I.Player.Station.title}"); Flood(Game.I.Room); if (!Reach(h)) Err($"'{h.Label}' ({h.name}) can't be reached"); }
            h.Click(h.GetComponent<Collider>().bounds.center + (h.useAt != null ? h.transform.right * .01f : Vector3.zero)); return skip;
        }
        public object Press(GameObject g) => Press(g ? g.GetComponent<Hot>() : null, g ? g.name : "null");
        public object Go(Station s) { if (Game.I.Player.Station == s) return skip; if (Game.I.Player.Station) Game.I.Player.Unfocus(); Press(s.entry); if (Game.I.Player.Station != s) Err("could not focus " + s.title + (s.blocked?.Invoke() is string m ? " blocked: " + m : "")); return skip; }
        public object Leave() { Game.I.Player.Unfocus(); return skip; }
        public object With(string item, Hot h) { var r = Game.I.Room; if (!r.Owns(item)) Err("does not own " + item); r.Holding = item; Press(h); r.Holding = null; return skip; }
        public object Take(string item, GameObject g) { Press(g); if (!Game.I.Room.Has("got:" + item)) Err("did not get " + item); return skip; }
        public object Expect(string flag) { if (!Game.I.Room.Has(flag)) Err("expected flag " + flag); return skip; }
        public IEnumerator Solve(ISolvable s) => s.AutoSolve(this);

        // ---- photographs
        [Serializable] public class GPuz { public string id, title, nudge, clue, answer; public string[] needs; }
        [Serializable] public class GRoom { public string title, blurb, memento, mementoModel, glyph, accent; public float gold, silver; public List<GPuz> puzzles = new List<GPuz>(); public List<string> items = new List<string>(); }
        [Serializable] public class GAll { public string version; public List<GRoom> rooms = new List<GRoom>(); public List<string> badges = new List<string>(); }
        /// Everything the cheat sheet needs, straight from the rooms: puzzles, order, hints, Story answers, and where the socks are.
        IEnumerator Guide()
        {
            Directory.CreateDirectory(guide); var all = new GAll { version = Application.version }; var rt = new RenderTexture(900, 675, 24) { antiAliasing = 4 }; foreach (var b in Game.Badges) all.badges.Add(b.name + "|" + b.how);
            for (int r = 0; r < 10; r++)
            {
                Game.I.Load(r, 0, null); for (int i = 0; i < 6; i++) yield return null; var room = Game.I.Room; var f = room.Info; var g = new GRoom { title = f.title, blurb = f.blurb, memento = f.memento, mementoModel = f.mementoModel, glyph = f.glyph.ToString(), accent = ColorUtility.ToHtmlStringRGB(f.accent), gold = f.gold, silver = f.silver };
                foreach (var p in room.Puzzles) g.puzzles.Add(new GPuz { id = p.id, title = p.title, needs = p.needs, nudge = p.hints[0], clue = p.hints[1], answer = p.hints[2] }); foreach (var it in room.Items.Values) g.items.Add(it.name); all.rooms.Add(g);
                Game.I.Player.enabled = false; Game.I.Cam.targetTexture = rt; var cam = Game.I.Cam; cam.fieldOfView = 56; int k = 0; var half = room.Size * .5f - Vector2.one * .3f; Physics.SyncTransforms();
                foreach (var h in room.GetComponentsInChildren<Hot>(true)) if (h.label == "A single left sock")
                {
                    var hit0 = h.GetComponentsInChildren<Collider>(true); var c = hit0.Length > 0 ? hit0[0].bounds.center : h.transform.position; float best = -1; Vector3 bp = c + new Vector3(0, 1, -1.4f);
                    foreach (var y in new[] { 1.5f, 1.1f, 2.0f, .6f }) for (int d = 0; d < 24; d++) foreach (var dist in new[] { 1.5f, 1.1f, .8f })
                    {
                        var p = c + Quaternion.Euler(0, d * 15, 0) * Vector3.forward * dist; p.y = y; if (Mathf.Abs(p.x) > half.x || Mathf.Abs(p.z) > half.y || Physics.CheckSphere(p, .12f)) continue; var dir = c - p; if (!Physics.Raycast(p, dir.normalized, out var ht, dir.magnitude + .2f) || ht.collider.GetComponentInParent<Hot>() != h) continue;
                        float score = dist + (y > 1 && y < 1.8f ? .5f : 0) - Mathf.Abs(dir.normalized.y) * .4f; if (score > best) { best = score; bp = p; }
                    }
                    if (best < 0) Console.WriteLine($"BOT guide: room {r + 1} sock {k} has no clear view"); cam.transform.SetPositionAndRotation(bp, Quaternion.LookRotation(c - bp)); yield return null; cam.Render(); RenderTexture.active = rt; var t = new Texture2D(900, 675, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, 900, 675), 0, 0); t.Apply(); var v = cam.WorldToViewportPoint(c); File.WriteAllBytes($"{guide}/sock_{r + 1:00}_{k++}.jpg", t.EncodeToJPG(88)); Destroy(t);
                }
                Game.I.Player.enabled = true;
            }
            File.WriteAllText($"{guide}/guide.json", JsonUtility.ToJson(all, true));
        }
        IEnumerator AuditAll()
        {
            for (int r = 1; r <= 11; r++)
            {
                if (only > 0 && r != only) continue; ctx = "audit " + r; if (r == 11) Game.I.Ending(); else Game.I.Load(r - 1, firstSeed, null); for (int i = 0; i < 6; i++) yield return null; var first = Audit.Run(Game.I.Room, Game.I.Room.Props); foreach (var l in first) Console.WriteLine($"AUDIT r{r:00} start  {l}"); if (r == 11) continue;
                Flood(Game.I.Room); foreach (var sk in Game.I.Room.GetComponentsInChildren<Hot>()) if (sk.name == "sock" && !Reach(sk)) Console.WriteLine($"AUDIT r{r:00} start  UNREACHABLE sock at {sk.transform.position}"); yield return Run(Game.I.Room.Solution(this), 40); for (int i = 0; i < 20; i++) yield return null; foreach (var l in Audit.Run(Game.I.Room, Game.I.Room.Props).Except(first)) Console.WriteLine($"AUDIT r{r:00} solved {l}");
            }
        }
        IEnumerator Shots()
        {
            Directory.CreateDirectory(shots); var rt = new RenderTexture(1600, 900, 24) { antiAliasing = 4 }; Game.I.Cam.targetTexture = rt; Fast = false; int solve = Array.IndexOf(Environment.GetCommandLineArgs(), "-solve") >= 0 ? 1 : 0;
            void Snap(string n) { Game.I.Cam.Render(); RenderTexture.active = rt; var t = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); t.Apply(); File.WriteAllBytes($"{shots}/{n}.jpg", t.EncodeToJPG(88)); Destroy(t); }
            IEnumerator Room(int r)
            {
                var room = Game.I.Room; for (int i = 0; i < 6; i++) yield return null; Game.I.Player.enabled = false; var cam = Game.I.Cam.transform; Game.I.Cam.fieldOfView = 66; cam.SetPositionAndRotation(room.Spawn + Vector3.up * 1.58f, Quaternion.Euler(6, room.SpawnYaw, 0)); yield return null; Snap($"r{r:00}_a_hover"); foreach (var lit in room.GetComponentsInChildren<Hot>(true)) lit.Glow(false); Snap($"r{r:00}_a_spawn"); var c = room.Size * .5f - Vector2.one * .45f; int k = 0;
                foreach (var (x, z) in new[] { (-c.x, -c.y), (c.x, -c.y), (c.x, c.y), (-c.x, c.y) }) { cam.position = new Vector3(x, 1.75f, z); cam.rotation = Quaternion.LookRotation(new Vector3(-x * .8f, 1.05f, -z * .8f) - cam.position); yield return null; Snap($"r{r:00}_b_corner{k++}"); }
                k = 0; foreach (var s in room.GetComponentsInChildren<Station>()) { s.enter?.Invoke(); s.Pose(16 / 9f, s.fov, out var p, out var q); cam.SetPositionAndRotation(p, q); Game.I.Cam.fieldOfView = s.fov; yield return null; yield return null; Snap($"r{r:00}_c_{k++:00}_{new string(s.title.Where(char.IsLetterOrDigit).ToArray())}"); s.exit?.Invoke(); }
                if (room is Home h) { h.Parlour(); Game.I.Player.enabled = false; Game.I.Cam.fieldOfView = 58; cam.SetPositionAndRotation(new Vector3(30, 1.58f, -1.0f), Quaternion.Euler(8, 0, 0)); yield return null; yield return null; Snap("r11_d_parlour"); }
                Game.I.Player.enabled = true;
            }
            if (only == 0) { Game.I.Title(); for (int i = 0; i < 20; i++) yield return null; Snap("r00_title"); }
            for (int r = 1; r <= 11; r++) { if (only > 0 && r != only) continue; ctx = "shots " + r; if (r == 11) Game.I.Ending(); else Game.I.Load(r - 1, firstSeed, null); yield return Room(r); if (solve > 0 && r < 11) { Game.I.Load(r - 1, firstSeed, null); yield return null; Fast = true; Flood(Game.I.Room); Game.I.Cam.targetTexture = rt; yield return Run(Game.I.Room.Solution(this), 40); Fast = false; Game.I.Player.Unfocus(); yield return Room(r + 100); } }
        }
    }
}
