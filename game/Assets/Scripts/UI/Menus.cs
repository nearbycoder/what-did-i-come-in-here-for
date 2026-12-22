using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Wdi
{
    public partial class Hud
    {
        VisualElement titleEl;
        static Texture2D shadeTex; static Texture2D Shade() { if (shadeTex) return shadeTex; shadeTex = new Texture2D(128, 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; for (int i = 0; i < 128; i++) { float x = i / 127f; shadeTex.SetPixel(i, 0, new Color(.05f, .03f, .06f, .93f * (1 - Mathf.SmoothStep(.35f, 1, x)))); } shadeTex.Apply(); return shadeTex; }
        void HideTitle() { titleEl?.RemoveFromHierarchy(); titleEl = null; }
        public void ShowTitle()
        {
            CloseVeil(true); HideTitle(); play.style.display = DisplayStyle.None; Fade(false); titleEl = El("root"); root.Insert(0, titleEl); var shade = El("", titleEl); shade.style.position = Position.Absolute; shade.style.left = shade.style.top = shade.style.bottom = 0; shade.style.width = Length.Percent(72); shade.style.backgroundImage = Background.FromTexture2D(Shade()); shade.pickingMode = PickingMode.Ignore; var t = El("title", titleEl); var d = Save.D;
            Lb("THE BUREAU OF FORGOTTEN REASONS PRESENTS", "kick type", t); Lb("What Did I\nCome In\nHere For?", "big display", t); Lb(d.finished ? "You remembered. Then you forgot the matches. Ten rooms, a talking doorknob, and a cake going stale." : "You walked into the kitchen and forgot why. So does everybody. But this time you fell out after the thought. Ten rooms. One talking doorknob.", "sub", t);
            int cur = Mathf.Clamp(Save.Done, 0, 9); var r = El("row", t); r.style.flexWrap = Wrap.Wrap;
            if (!d.started) Bt("Walk in", "btn", () => Go(() => Game.I.StartStory(0, false)), r); else if (!d.finished) Bt($"Continue: Room {cur + 1}", "btn", () => Go(() => Game.I.StartStory(cur, true)), r); else Bt("The Matches Run", "btn", ShowRun, r);
            var r2 = El("row", t); r2.style.marginTop = 8; r2.style.flexWrap = Wrap.Wrap; Bt("Rooms", "btn alt", ShowRooms, r2); if (!d.finished) Bt("Speedruns", "btn alt", ShowRun, r2); else Bt("See the ending again", "btn alt", () => Go(() => Game.I.Ending()), r2); Bt("Certificates", "btn alt", ShowBadges, r2); Bt("Settings", "btn alt", ShowSettings, r2); Bt("Credits", "btn alt", () => ShowCredits(false), r2); if (!Application.isMobilePlatform && Application.platform != RuntimePlatform.WebGLPlayer) Bt("Quit", "btn alt", Application.Quit, r2);
            Lb($"v{Application.version}  ·  free and open source (MIT)  ·  {Save.Socks}/30 left socks  ·  {Save.D.badges.Count}/{Game.Badges.Length} certificates", "foot", titleEl);
        }
        void Go(Action a) { CloseVeil(true); Fade(true, () => { HideTitle(); a(); }, .45f); }

        void ShowRooms()
        {
            var v = Veil("rooms"); var s = Sheet("", v); s.style.maxWidth = 1040; Lb("Ten rooms. In you go.", "h display", s); var sc = Scroll(s); var g = El("rooms", sc);
            for (int i = 0; i < 10; i++)
            {
                int ix = i; var inf = RoomInfo.All[i]; var sv = Save.D.rooms[i]; bool open = Save.Unlocked(i); var c = El("rc" + (open ? "" : " lock"), g); c.style.borderTopColor = inf.accent; c.pickingMode = PickingMode.Position; Lb(inf.sub.ToUpper(), "n type", c); Lb(open ? inf.title : "?????", "t display", c); El("grow", c);
                Lb(!open ? "Finish the room before it" : sv.done ? $"{Game.RankName[Mathf.Max(0, sv.rank)]}\nBest {Fmt.Time(sv.best)}  ·  socks {sv.socks.Count}/3" : sv.log.Count > 0 ? $"In progress, {Fmt.Time(sv.time)}" : "Not yet entered", "m", c); if (open) c.RegisterCallback<ClickEvent>(_ => ShowRoom(ix));
            }
            var row = El("row", s); row.style.marginTop = 12; Bt("Back", "btn quiet", () => CloseVeil(), row);
        }
        void ShowRoom(int i)
        {
            var v = Veil("room"); var s = Sheet("", v); var inf = RoomInfo.All[i]; var sv = Save.D.rooms[i]; s.style.width = 620; Lb(inf.title, "h display", s); Lb(inf.blurb, "b", s); Lb($"Unforgettable: under {Fmt.Time(inf.gold)} with no hints.  Memorable: under {Fmt.Time(inf.silver)}.", "b", s).style.marginTop = 10; var r = El("row", s); r.style.marginTop = 16; r.style.flexWrap = Wrap.Wrap;
            if (sv.log.Count > 0) Bt("Resume", "btn", () => Go(() => Game.I.StartStory(i, true)), r); Bt(sv.log.Count > 0 ? "Start over" : "Enter", sv.log.Count > 0 ? "btn alt" : "btn", () => Go(() => Game.I.StartStory(i, false)), r);
            if (sv.done || Save.D.finished) { Bt("Time trial", "btn alt", () => Go(() => Game.I.StartTrial(i, 0, "classic trial")), r); Bt("Shuffled answers", "btn alt", () => { int sd = UnityEngine.Random.Range(1, 999999); Go(() => Game.I.StartTrial(i, sd, "shuffle " + sd)); }, r); }
            Bt("Back", "btn quiet", ShowRooms, r);
        }
        void ShowRun()
        {
            var v = Veil("run"); var s = Sheet("", v); s.style.width = 700; Lb("The Matches Run", "h display", s); Lb("All ten rooms, back to back, one clock. You left the matches in the first kitchen, and there is a cake going stale. Hints cost time. Shuffled runs rebuild every code, clue and culprit from a seed, so you can't just remember the answers. That would be ironic.", "b", s); var d = Save.D;
            var st = El("row", s); st.style.marginTop = 14; Stat(st, "BEST RUN", d.bestRun > 0 ? Fmt.Time(d.bestRun) : "—"); Stat(st, "TODAY", d.dailyKey == "daily " + Game.DailySeed ? Fmt.Time(d.dailyBest) : "—"); Stat(st, "RUNS", d.runs.ToString());
            bool ok = d.finished; if (!ok) Lb("Finish the story to open full runs. Any room you have finished can be time-trialled now from the Rooms list.", "b", s).style.marginTop = 10;
            var tf = new TextField { value = "", maxLength = 9 }; tf.textEdition.placeholder = "seed number"; var r = El("row", s); r.style.marginTop = 14; r.style.flexWrap = Wrap.Wrap; Bt("Classic", "btn", () => Go(() => Game.I.StartRun(0, "classic")), r).SetEnabled(ok); Bt("Daily shuffle", "btn", () => Go(() => Game.I.StartRun(Game.DailySeed, "daily " + Game.DailySeed)), r).SetEnabled(ok);
            Bt("Random shuffle", "btn alt", () => { int sd = UnityEngine.Random.Range(1, 999999); Go(() => Game.I.StartRun(sd, "seed " + sd)); }, r).SetEnabled(ok); var r2 = El("row", s); r2.style.marginTop = 6; r2.style.alignItems = Align.Center; r2.Add(tf); Bt("Race this seed", "btn alt", () => { if (int.TryParse(tf.value, out var sd) && sd > 0) Go(() => Game.I.StartRun(sd, "seed " + sd)); else Toast("Seeds are whole numbers above zero."); }, r2).SetEnabled(ok); Bt("Back", "btn quiet", () => CloseVeil(), r2);
        }
        static void Stat(VisualElement p, string k, string v) { var e = El("stat", p); Lb(k, "k type", e); Lb(v, "v display", e); }
        void ShowBadges() { var v = Veil("badges"); var s = Sheet("", v); s.style.width = 760; Lb("Certificates of Participation", "h display", s); var sc = Scroll(s); foreach (var b in Game.Badges) { bool on = Save.D.badges.Contains(b.id); var c = El("puz", sc); c.style.opacity = on ? 1 : .5f; Lb((on ? "✓  " : "") + b.name, "q display", c); Lb(b.how, "b", c); } var row = El("row", s); row.style.marginTop = 10; Bt("Back", "btn quiet", () => CloseVeil(), row); }
        void ShowSettings()
        {
            var v = Veil("settings"); var s = Sheet("", v); s.style.width = 560; Lb("Settings", "h display", s); Options(s); var r = El("row", s); r.style.marginTop = 14; r.style.flexWrap = Wrap.Wrap; Bt("Done", "btn", () => CloseVeil(), r); if (!Save.D.finished) Bt("Unlock every room", "btn alt", () => { foreach (var x in Save.D.rooms) x.done = true; Save.Write(); CloseVeil(true); ShowTitle(); Toast("Every room is open. No judgement. Some judgement."); }, r);
            Bt("Forget everything", "btn alt", () => { var w = Veil("wipe"); var z = Sheet("", w); z.style.width = 460; Lb("Erase all progress?", "h display", z); Lb("Rooms, times, socks, certificates. The Bureau will not be able to help you. The Bureau is, in fact, how this happens.", "b", z); var q = El("row", z); q.style.marginTop = 14; Bt("Forget it all", "btn", () => { Save.Wipe(); CloseVeil(true); ShowTitle(); }, q); Bt("Keep it", "btn quiet", ShowSettings, q); }, r);
        }

        public void ShowResult(int ix, float t, int rank, bool best)
        {
            var inf = RoomInfo.All[ix]; var g = Game.I; var v = Veil("modal"); g.Player.Frozen = true; var s = Sheet("", v); s.style.width = 720; Audio.Play("stamp"); Lb(g.Mode == Mode.Run ? "Split" : "Exit granted", "h display", s); var row = El("row", s); var left = El("grow", row); Lb(inf.title, "b", left); var stm = Lb(Game.RankName[rank], "stampmark display", left);
            var st = El("row", left); Stat(st, "TIME", Fmt.Time(g.Clock)); if (g.Penalty > 0) Stat(st, "HINTS", "+" + Fmt.Time(g.Penalty)); Stat(st, "TOTAL", Fmt.Time(t)); if (g.Mode == Mode.Run) Stat(st, "RUN", Fmt.Time(g.RunBase)); else Stat(st, "SOCKS", Save.D.rooms[ix].socks.Count + "/3");
            if (best && g.Mode != Mode.Run) Lb("A personal best. Written down before anyone forgets.", "b", left).style.marginTop = 8;
            if (inf.mementoModel != "") { var ic = new Image { image = g.Portrait.Icon(new ItemDef { id = "memento" + ix, model = inf.mementoModel }) }; ic.style.width = ic.style.height = 170; row.Add(ic); if (g.Mode == Mode.Story) Lb($"In the doorway, on the floor: {inf.memento}. Scratched on the back is a single character: “{inf.glyph}”. It feels like something you should know.", "b", s).style.marginTop = 10; }
            var r = El("row", s); r.style.marginTop = 16; r.style.flexWrap = Wrap.Wrap; string nx = g.Mode == Mode.Trial ? "Back to the hallway" : ix == 9 ? "Go home" : $"On to Room {ix + 2}"; Bt(nx, "btn", () => { CloseVeil(true); Fade(true, () => g.Next(), .5f); }, r); if (g.Mode == Mode.Story) Bt("Take a break", "btn quiet", () => { CloseVeil(true); g.Title(); }, r); else if (g.Mode == Mode.Trial) Bt("Again", "btn alt", () => { CloseVeil(true); g.StartTrial(ix, g.Seed, g.SeedName); }, r);
            if (g.Mode == Mode.Story && ix == 0) g.Badge("first");
        }
        public void ShowRunResult(bool rec)
        {
            var g = Game.I; var v = Veil("modal"); g.Player.Frozen = true; var s = Sheet("", v); s.style.width = 760; Audio.Play("stamp"); Lb("You got the matches", "h display", s); Lb(rec ? "A new best. The cake is still warm." : "The cake is a little firmer than it was. Nobody minds.", "b", s); var st = El("row", s); st.style.marginTop = 10; Stat(st, "FINAL TIME", Fmt.Time(g.RunBase, true)); Stat(st, "SEED", g.SeedName); Stat(st, "BEST", Fmt.Time(Save.D.bestRun)); var gr = El("rooms", s); gr.style.width = 690; gr.style.marginTop = 10;
            for (int i = 0; i < g.Splits.Count; i++) { var c = El("", gr); c.style.width = 330; c.style.flexDirection = FlexDirection.Row; c.style.justifyContent = Justify.SpaceBetween; c.style.marginRight = 14; c.style.marginBottom = 3; Lb($"{i + 1}. {RoomInfo.All[i].title}", "b", c); Lb(Fmt.Time(g.Splits[i]), "b type", c); }
            var r = El("row", s); r.style.marginTop = 14; Bt("Copy result", "btn alt", () => { GUIUtility.systemCopyBuffer = $"What Did I Come In Here For? — {g.SeedName} — {Fmt.Time(g.RunBase)}\n" + string.Join(" ", g.Splits.Select((x, i) => x <= RoomInfo.All[i].gold ? "🟨" : x <= RoomInfo.All[i].silver ? "🟩" : "🟫")) + "\nhttps://nearbycoder.github.io/what-did-i-come-in-here-for/"; Toast("Copied. Go and boast."); }, r); Bt("Done", "btn", () => { CloseVeil(true); g.Title(); }, r);
        }

        public void ShowChoice(string text, Action a) { var v = Veil("modal"); v.style.backgroundColor = new Color(0, 0, 0, .15f); var c = El("choice", v); c.pickingMode = PickingMode.Position; Bt(text, "btn", () => { CloseVeil(true); Game.I.Player.Frozen = true; a(); }, c); }

        public void ShowCredits(bool ending)
        {
            CloseVeil(true); var g = Game.I; veilKind = "modal"; veil = El("credits"); root.Insert(root.IndexOf(toasts), veil); veil.pickingMode = PickingMode.Position; var col = El("", veil); col.style.position = Position.Absolute; col.style.alignItems = Align.Center; col.style.width = 760;
            void L(string s, int size, string cls = "", int gap = 6) { var l = Lb(s, cls, col); l.style.fontSize = size; l.style.marginBottom = gap; }
            L("What Did I Come In Here For?", 46, "display", 60);
            if (ending) { L("You came in for the candles.\nYou stayed for the cake.", 24, "", 70); }
            L("CAST", 14, "type", 14); foreach (var x in new[] { "Handel, a doorknob ....... Himself", "Ms. Placed ....... The part of her that keeps things safe", "Nana ....... Dot", "Captain Gill ....... A goldfish, three seconds at a time", "Tibia, Humerus and Patella ....... Relatives", "Dr. Pengelly and team ....... Penguins", "Gerald ....... Gerald", "You ....... You" }) L(x, 18);
            L("", 20); L("MADE WITH", 14, "type", 14); L("Unity 7, and Angelo for every model in every room", 18); L("Music and sound effects synthesised from scratch in Python", 18); L("Voices performed by a computer (Qwen3-TTS). Every one was invented; nobody real was copied", 18); L("Typefaces: Caprasimo, Courier Prime, Patrick Hand, Figtree, DejaVu", 18, "", 40);
            L("FOR", 14, "type", 14); L("everyone who has ever stood in a kitchen, looking at a drawer,\nwaiting for it to come back to them.", 20, "", 40); L("And for the people in the next room,\nwho are happy you came in either way.", 20, "", 80);
            if (ending) { L("…you have forgotten the matches.", 26, "display", 20); L("The Matches Run is now open.", 18, "", 200); } else L("Free and open source, MIT licence", 16, "", 200);
            float y = 0; bool done = false; Button b = null; b = Bt(ending ? "Oh no" : "Back", "btn", () => { if (done) return; done = true; veil.RemoveFromHierarchy(); veil = null; veilKind = null; if (ending) { Save.D.finished = true; g.Badge("end"); Save.Write(); g.Title(); } }, veil); b.style.position = Position.Absolute; b.style.right = 26; b.style.bottom = 22; if (ending) { Audio.Music("music_home"); }
            veil.schedule.Execute(() => { y += .8f; col.style.top = new StyleLength(StyleKeyword.Auto); col.style.top = SH / scale * (ending ? .95f : .12f) - y; }).Every(16);
        }
    }
}
