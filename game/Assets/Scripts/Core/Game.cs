using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Wdi
{
    public enum Mode { Title, Story, Trial, Run, Ending }

    public class Game : MonoBehaviour
    {
        public static Game I; public Room Room; public Hud Hud; public Player Player; public Portrait Portrait; public Mode Mode = Mode.Title; public Camera Cam;
        public float Clock, Penalty; public int Hints; public int Seed; public string SeedName = "classic"; public List<float> Splits = new List<float>(); public float RunBase; public bool Paused; Volume vol; bool overtime; GameObject titleSet; float saveAt;
        public bool Timing => Room && !Room.Finished && !Paused && Mode != Mode.Ending;

        void Awake()
        {
            I = this; Application.targetFrameRate = 60; Save.Load(); Bot.ReadArgs(); if (Save.D.quality < 0) Save.D.quality = Application.isMobilePlatform ? 0 : 1; ApplyQuality();
            gameObject.AddComponent<Tw>(); gameObject.AddComponent<Audio>(); gameObject.AddComponent<Voice>();
            var c = new GameObject("Camera") { tag = "MainCamera" }; Cam = c.AddComponent<Camera>(); c.AddComponent<AudioListener>(); Cam.nearClipPlane = .04f; Cam.farClipPlane = 160; Cam.cullingMask = ~(1 << 8); Cam.clearFlags = CameraClearFlags.SolidColor; Cam.backgroundColor = Color.black; Cam.allowHDR = true;
            var cd = Cam.GetUniversalAdditionalCameraData(); cd.renderPostProcessing = true; cd.antialiasing = Application.isMobilePlatform ? AntialiasingMode.None : AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            var v = new GameObject("Post"); vol = v.AddComponent<Volume>(); vol.isGlobal = true; vol.priority = 10; vol.profile = ScriptableObject.CreateInstance<VolumeProfile>();
            var p = new GameObject("Player"); Player = p.AddComponent<Player>(); Player.Cam = Cam; Player.Init(); p.layer = 9;
            Portrait = new GameObject("Portrait").AddComponent<Portrait>(); Portrait.Init();
            Hud = gameObject.AddComponent<Hud>(); Hud.Init();
            if (Bot.Active) gameObject.AddComponent<Bot>(); else Title(); if (Bot.UiDir != null) StartCoroutine(Hud.Demo(Bot.UiDir));
        }

        public void ApplyQuality() { int q = Save.D.quality; int n = QualitySettings.names.Length; QualitySettings.SetQualityLevel(q == 0 ? 0 : n - 1, true); QualitySettings.vSyncCount = Application.platform == RuntimePlatform.WebGLPlayer || Application.isMobilePlatform ? 0 : 1; if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset a && Application.isMobilePlatform) a.renderScale = q == 0 ? .85f : 1f; }

        public void Look(float exposure = 0, float contrast = 12, float sat = 8, float bloom = .5f, float vignette = .28f, int filter = 0xffffff, float grain = 0, float temp = 0)
        {
            var p = vol.profile; T Get<T>() where T : VolumeComponent { if (!p.TryGet<T>(out var c)) c = p.Add<T>(true); c.active = true; return c; }
            Get<Tonemapping>().mode.Override(TonemappingMode.Neutral); var ca = Get<ColorAdjustments>(); ca.postExposure.Override(exposure); ca.contrast.Override(contrast); ca.saturation.Override(sat); ca.colorFilter.Override(Mats.C(filter)); var sh = Get<ShadowsVolumeOverride>(); sh.maxShadowDistance.Override(24); sh.cascadeCount.Override(1); var b = Get<Bloom>(); b.intensity.Override(bloom); b.threshold.Override(1.05f); b.scatter.Override(.62f); var vg = Get<Vignette>(); vg.intensity.Override(vignette); vg.smoothness.Override(.5f); Get<WhiteBalance>().temperature.Override(temp); var fg = Get<FilmGrain>(); fg.intensity.Override(grain); fg.type.Override(FilmGrainLookup.Medium2);
        }

        /// The fill light: sky above, sides, ground below. Worked out by hand because SphericalHarmonicsL2.AddAmbientLight gives answers pi times apart before and after the first frame is drawn, so a room came out darker on the first visit than on the second.
        public static void Fill(Color sky, Color side, Color ground, float k = 1.6f)
        {
            sky = sky.linear; side = side.linear; ground = ground.linear; var sh = new SphericalHarmonicsL2(); for (int c = 0; c < 3; c++) { sh[c, 0] = (sky[c] + ground[c] + side[c] * 2) * .25f * k; sh[c, 1] = (sky[c] - ground[c]) * .5f * k; }
            RenderSettings.ambientMode = AmbientMode.Custom; RenderSettings.ambientProbe = sh; RenderSettings.ambientSkyColor = sky.gamma; RenderSettings.ambientEquatorColor = side.gamma; RenderSettings.ambientGroundColor = ground.gamma;
        }

        // ---- flow
        void Clear() { if (Room) { Room.gameObject.SetActive(false); Destroy(Room.gameObject); Room = null; } if (titleSet) { titleSet.SetActive(false); Destroy(titleSet); } Hud.ClearTalk(); }

        public void Title()
        {
            Clear(); Mode = Mode.Title; Paused = false; Player.Frozen = true; Player.Unlock(); titleSet = new GameObject("Hallway"); titleSet.AddComponent<Hallway>().Build(); Audio.Music("music_title"); Hud.ShowTitle();
        }
        public void StartStory(int room, bool resume)
        {
            Mode = Mode.Story; Save.D.started = true; var s = Save.D.rooms[room]; if (!resume) { s.log.Clear(); s.time = s.penalty = 0; s.hints = 0; }
            Load(room, 0, s.log.Count > 0 ? new List<string>(s.log) : null); Clock = s.time; Penalty = s.penalty; Hints = s.hints; overtime = Clock > 3600; if (s.log.Count == 0) Room.Intro(); Save.Write();
        }
        public void StartTrial(int room, int seed, string name) { Mode = Mode.Trial; Seed = seed; SeedName = name; Load(room, seed, null); }
        public void StartRun(int seed, string name) { Mode = Mode.Run; Seed = seed; SeedName = name; Splits.Clear(); RunBase = 0; Load(0, seed, null); }
        public static int DailySeed => int.Parse(DateTime.UtcNow.ToString("yyyyMMdd"));

        public void Load(int ix, int seed, List<string> log)
        {
            Clear(); Paused = false; Clock = Penalty = 0; Hints = 0; overtime = false; var info = RoomInfo.All[ix]; var g = new GameObject(info.title); g.transform.position = Vector3.zero; Room = (Room)g.AddComponent(info.type); Cam.backgroundColor = Color.black; Look();
            Room.Setup(seed, log); Physics.SyncTransforms(); Player.Frozen = false; Player.Teleport(Room.Spawn, Room.SpawnYaw); Audio.Music(info.music); Hud.EnterRoom(Room); Reflect(Room.ProbeAt); Player.Lock();
        }
        RenderTexture cube; Camera cubeCam;
        /// Photograph the room into a cubemap so brass looks like it lives here.
        public void Reflect(Vector3 at)
        {
            if (!cube) { cube = new RenderTexture(128, 128, 24, RenderTextureFormat.ARGBHalf) { dimension = TextureDimension.Cube, useMipMap = true, autoGenerateMips = false }; cubeCam = new GameObject("CubeCam").AddComponent<Camera>(); cubeCam.enabled = false; cubeCam.nearClipPlane = .1f; cubeCam.farClipPlane = 60; cubeCam.cullingMask = Cam.cullingMask; cubeCam.clearFlags = CameraClearFlags.SolidColor; cubeCam.allowHDR = true; }
            cubeCam.backgroundColor = RenderSettings.ambientEquatorColor * .5f; cubeCam.transform.position = at; cubeCam.RenderToCubemap(cube); cube.GenerateMips(); RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom; RenderSettings.customReflectionTexture = cube; RenderSettings.reflectionIntensity = 1;
        }

        public void Persist() { if (Mode != Mode.Story || !Room || Bot.Active) return; var s = Save.D.rooms[Room.Index]; s.log = new List<string>(Room.Log); s.time = Clock; s.penalty = Penalty; s.hints = Hints; Save.Write(); }
        public void OnPuzzle(Puzzle p) { Hud.RefreshHints(); }

        public void TakeHint(Puzzle p)
        {
            if (p.shown >= 3) return; float[] cost = { 60, 120, 300 }; Penalty += cost[p.shown]; p.shown++; Hints++; Persist(); if (p.shown == 3) Badge("tell"); Audio.Play("paper");
        }

        void Update()
        {
            if (!Room) return; Room.Tick(Time.deltaTime);
            if (Timing) { Clock += Time.deltaTime; if (!overtime && Clock > 3600 && Mode == Mode.Story) { overtime = true; Room.Placed("That is your hour, dear. I've filed a Form 60-M, Extension of Being Stuck. Do carry on. Nobody is waiting. Well. Somebody is."); } }
            if (Mode == Mode.Story && Time.unscaledTime > saveAt) { saveAt = Time.unscaledTime + 10; Persist(); }
        }
        void OnApplicationPause(bool p) { if (p) Persist(); }
        void OnApplicationFocus(bool f) { if (!f) Persist(); }

        public float Total => Clock + Penalty;
        public static int Rank(RoomInfo i, float t, int hints) => t <= i.gold && hints == 0 ? 0 : t <= i.silver ? 1 : t <= 3600 ? 2 : 3;
        public static readonly string[] RankName = { "UNFORGETTABLE", "MEMORABLE", "VAGUELY FAMILIAR", "WHO ARE YOU AGAIN?" };

        public void RoomDone()
        {
            if (Bot.Active) return; int ix = Room.Index; Player.Frozen = true; Player.Unlock();
            if (Mode == Mode.Ending) { Hud.ShowCredits(true); return; }
            var info = Room.Info; var s = Save.D.rooms[ix]; float t = Total; int rank = Rank(info, t, Hints); bool best = s.best < 0 || t < s.best;
            if (Mode != Mode.Run) { if (best) s.best = t; if (s.rank < 0 || rank < s.rank) s.rank = rank; }
            if (Mode == Mode.Story) { s.done = true; s.log.Clear(); s.time = s.penalty = 0; s.hints = 0; if (Hints == 0) Badge("nohint"); if (t > 3600) Badge("overtime"); if (Save.Done == 5) Badge("half"); if (Room.Puzzles.Count > 0 && t < 600) Badge("quick"); }
            if (Mode == Mode.Run)
            {
                Splits.Add(t); RunBase += t; if (ix == 9)
                {
                    Save.D.runs++; Badge("matches"); bool rec = Save.D.bestRun < 0 || RunBase < Save.D.bestRun; if (rec) { Save.D.bestRun = RunBase; Save.D.bestSplits = new List<float>(Splits); Save.D.bestRunSeed = SeedName; } if (SeedName.StartsWith("daily") && (Save.D.dailyKey != SeedName || RunBase < Save.D.dailyBest || Save.D.dailyBest < 0)) { Save.D.dailyKey = SeedName; Save.D.dailyBest = RunBase; } if (RunBase < 5400) Badge("fast"); Save.Write(); Hud.ShowRunResult(rec); return;
                }
            }
            Save.Write(); Hud.ShowResult(ix, t, rank, best);
        }
        public void Next()
        {
            int ix = Room.Index; if (Mode == Mode.Run) { Load(ix + 1, Seed, null); return; }
            if (Mode == Mode.Trial) { Title(); return; }
            if (ix == 9) { Ending(); return; }
            StartStory(ix + 1, Save.D.rooms[ix + 1].log.Count > 0);
        }
        public void Ending() { Mode = Mode.Ending; Clear(); Look(); var g = new GameObject("Home"); Room = g.AddComponent<Home>(); Room.Setup(0, null); Physics.SyncTransforms(); Player.Frozen = false; Player.Teleport(Room.Spawn, Room.SpawnYaw); Audio.Music("music_home"); Hud.EnterRoom(Room); Reflect(Room.ProbeAt); Room.Intro(); Player.Lock(); }

        public void FoundSock(int room, int n)
        {
            Audio.Play("sock"); var s = Save.D.rooms[room]; if (!s.socks.Contains(n)) s.socks.Add(n); int c = Save.Socks; string[] q = { "A left sock. They are always left. Nobody has ever lost a right sock; this is a known phenomenon.", "Another left sock. I am beginning to think the right ones know something.", "That's all the socks in here. You could start a very uncomfortable shop." };
            Room.Handel(q[Mathf.Clamp(s.socks.Count - 1, 0, 2)]); Hud.Toast($"Lost left sock {c} of 30"); if (c >= 1) Badge("sock"); if (c >= 30) Badge("socks"); Save.Write();
        }
        public static readonly (string id, string name, string how)[] Badges =
        {
            ("first", "Came In Here", "Finish Room 1"), ("half", "Half Remembered", "Finish five rooms"), ("end", "You.", "Finish the story"), ("matches", "The Matches", "Finish a Matches Run"), ("fast", "Still Warm", "Finish a Matches Run in under 90 minutes"), ("nohint", "I Can Handel It", "Finish a room without a hint"), ("tell", "Just Tell Me", "Ask Handel for an outright answer"), ("quick", "Selective Memory", "Finish any story room in under ten minutes"), ("overtime", "Extension Granted", "Take more than an hour in one room"),
            ("sock", "Left Behind", "Find a lost left sock"), ("socks", "Nothing Left", "Find all thirty left socks"), ("gerald", "Employee of the Month", "Compliment Gerald"), ("hold", "Your Call Is Important", "Get lost in the phone menu three times"), ("fish", "Three-Second Rule", "Introduce yourself to the captain five times"), ("bones", "Rib Tickler", "Hear every skeleton joke"), ("cord", "Penalty For Improper Use", "Pull the communication cord"), ("horse", "Neigh Sayer", "Bother the rocking horse"), ("bell", "Ring for Attention", "Ring the hotel bell ten times"),
        };
        public void Badge(string id) { if (Bot.Active || Save.D.badges.Contains(id)) return; foreach (var b in Badges) if (b.id == id) { Save.D.badges.Add(id); Save.Write(); Hud.Toast("Certificate awarded: " + b.name); Audio.Play("badge"); } }
    }
}
