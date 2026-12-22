using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Wdi
{
    public class Puzzle
    {
        public string id, title; public string[] needs; public string[] hints = new string[3]; public int shown;
    }
    public class ItemDef { public string id, spoken, name, desc, model, doc; public Vector3 euler; public float zoom = 1; }
    public class Doc { public string id, title, body, style; }

    /// A room is a pile of props plus an ordered log of things that have happened.
    /// Loading a save simply replays the log with instant = true, so every effect is written once.
    public abstract partial class Room : MonoBehaviour
    {
        public abstract int Index { get; }
        public RoomInfo Info => RoomInfo.All[Index];
        public int Seed { get; private set; }
        protected Rng R;

        public readonly List<string> Log = new List<string>();
        readonly HashSet<string> have = new HashSet<string>();
        readonly Dictionary<string, List<Action<bool>>> on = new Dictionary<string, List<Action<bool>>>();
        public readonly List<Puzzle> Puzzles = new List<Puzzle>();
        public readonly Dictionary<string, ItemDef> Items = new Dictionary<string, ItemDef>();
        public readonly Dictionary<string, Doc> Docs = new Dictionary<string, Doc>();
        public readonly List<string> Read = new List<string>();
        public Vector3 Spawn = new Vector3(0, 0, -1.5f); public float SpawnYaw;
        public string Holding;
        public bool Finished { get; private set; }

        public void Setup(int seed, List<string> replay)
        {
            Seed = seed; R = new Rng(seed * 31 + Index * 7919 + 17);
            Build(); Sockets.Place(this, R);
            foreach (var n in GetComponentsInChildren<Hot>(true)) n.Init();
            if (replay != null) foreach (var f in replay.ToArray()) { if (f.StartsWith("read:")) { Read.Add(f.Substring(5)); Log.Add(f); have.Add(f); } else Apply(f, true); }
        }
        protected abstract void Build();
        public virtual void Intro() { }
        public virtual void Tick(float dt) { }
        /// The scripted solution, driven through the same objects a player clicks.
        public abstract IEnumerator Solution(Bot b);

        // ---- flags
        public bool Has(string f) => have.Contains(f);
        public bool HasAll(params string[] f) => f.All(have.Contains);
        public void On(string flag, Action<bool> h) { if (!on.TryGetValue(flag, out var l)) on[flag] = l = new List<Action<bool>>(); l.Add(h); }
        public void Fire(string flag)
        {
            if (have.Contains(flag)) return;
            Apply(flag, false);
            var p = Puzzles.FirstOrDefault(x => x.id == flag);
            if (p != null) { Audio.Play("solve"); Game.I.Hud.Toast("Solved: " + p.title); Game.I.OnPuzzle(p); }
            Game.I.Persist();
        }
        void Apply(string flag, bool instant)
        {
            if (!have.Add(flag)) return; Log.Add(flag);
            if (on.TryGetValue(flag, out var l)) foreach (var h in l.ToArray()) h(instant);
        }

        // ---- puzzles and hints
        public void Puz(string id, string title, string needs, string nudge, string clue, string answer)
            => Puzzles.Add(new Puzzle { id = id, title = title, needs = string.IsNullOrEmpty(needs) ? new string[0] : needs.Split(','), hints = new[] { nudge, clue, answer } });
        public IEnumerable<Puzzle> Open => Puzzles.Where(p => !Has(p.id) && p.needs.All(Has));

        // ---- items
        public ItemDef Item(string id, string name, string desc, string model, Vector3 euler = default, float zoom = 1, string doc = null)
            => Items[id] = new ItemDef { id = id, name = name, desc = desc, model = model, euler = euler, zoom = zoom, doc = doc };
        public bool Owns(string id) => Has("got:" + id) && !Has("used:" + id);
        public void Give(string id) { if (Has("got:" + id)) return; Audio.Play("pickup"); Fire("got:" + id); Game.I.Hud.Got(Items[id]); }
        public void Use(string id) { if (Holding == id) Holding = null; Fire("used:" + id); Game.I.Hud.RefreshBag(); }
        public IEnumerable<ItemDef> Bag => Log.Where(l => l.StartsWith("got:")).Select(l => l.Substring(4)).Where(i => Items.ContainsKey(i) && !Has("used:" + i)).Select(i => Items[i]);

        // ---- documents
        public Doc AddDoc(string id, string title, string body, string style = "paper") => Docs[id] = new Doc { id = id, title = title, body = body, style = style };
        public void OpenDoc(string id)
        {
            if (!Read.Contains(id)) { Read.Add(id); have.Add("read:" + id); Log.Add("read:" + id); if (on.TryGetValue("read:" + id, out var l)) foreach (var h in l) h(false); Game.I.Persist(); }
            Audio.Play("paper"); Game.I.Hud.ShowDoc(Docs[id]);
        }

        public void Say(string who, string line, string spoken = null) => Game.I.Hud.Say(who, line, spoken);
        public void Handel(string line, string spoken = null) => Say("handel", line, spoken);
        /// A remark about the scenery. The next thing anybody says talks over it.
        public void Quip(string line) => Game.I.Hud.Say("handel", line, null, true);
        public void Placed(string line, string spoken = null) => Say("placed", line, spoken);

        public void Finish()
        {
            if (Finished) return; Finished = true; Game.I.RoomDone();
        }
    }

    public class RoomInfo
    {
        public string title, sub, blurb, memento, mementoModel; public char glyph; public Color accent; public Type type; public float gold, silver, bronze; public string music;
        static RoomInfo N(string t, string s, string b, string mem, string mm, char g, int col, Type ty, float gold, string music)
            => new RoomInfo { title = t, sub = s, blurb = b, memento = mem, mementoModel = mm, glyph = g, accent = Mats.C(col), type = ty, gold = gold * 60, silver = gold * 60 * 1.8f, bronze = gold * 60 * 3f, music = music };
        public static readonly RoomInfo[] All =
        {
            N("The Kitchen, Allegedly", "Room 1", "Your Nana's kitchen, reproduced from memory by someone who was not paying attention.", "a fridge magnet", "mem_magnet", 'E', 0xf2b84b, typeof(Room01), 10, "music_kitchen"),
            N("Please Take a Number", "Room 2", "The Bureau of Forgotten Reasons. Now serving 37. You are not 37.", "a queue ticket", "mem_ticket", '8', 0x9db08a, typeof(Room02), 12, "music_bureau"),
            N("The Lost Train of Thought", "Room 3", "It left the station in 1962 and has not reached its point.", "a conductor's whistle", "mem_whistle", 'D', 0xb5483a, typeof(Room03), 14, "music_train"),
            N("Losing Your Marbles", "Room 4", "A toy workshop. They are your marbles. You did lose them.", "your marble", "mem_marble", 'L', 0x4fb0e8, typeof(Room04), 14, "music_toys"),
            N("Photographic Memory", "Room 5", "A darkroom where the truth develops slowly and smells of vinegar.", "a photograph", "mem_photo", 'A', 0xe0352b, typeof(Room05), 14, "music_darkroom"),
            N("Skeletons in the Closet", "Room 6", "Every family has some. Yours take requests.", "a skeleton key", "mem_key", 'S', 0x9a63d8, typeof(Room06), 14, "music_skeletons"),
            N("HMS Repression", "Room 7", "Things you have pushed down, at a depth of four hundred feet. The captain is a goldfish.", "a goldfish", "mem_goldfish", '0', 0x2aa7a5, typeof(Room07), 14, "music_submarine"),
            N("Brain Freeze", "Room 8", "Polar research station and artisan ice-cream parlour. Staffed by penguins.", "a waffle cone", "mem_cone", 'C', 0x8fd8f5, typeof(Room08), 14, "music_ice"),
            N("Deja Vu", "Room 9", "You have been here before. You will have been here before. Check-out is at eleven.", "a room key", "mem_roomkey", 'N', 0xf08a3c, typeof(Room09), 16, "music_hotel"),
            N("The Back of Your Mind", "Room 10", "Where everything you ever forgot has been kept very, very safe.", "", "", ' ', 0xcfb6f2, typeof(Room10), 14, "music_mind"),
            N("Home", "The next room", "", "", "", ' ', 0xf2b84b, typeof(Home), 1, "music_home"),
        };
    }
}
