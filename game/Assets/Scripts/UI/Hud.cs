using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Wdi
{
    public partial class Hud : MonoBehaviour
    {
        UIDocument doc; PanelSettings ps; VisualElement root, play, safe, bag, dot, talk, face, toasts, stick, nub, veil, fade, padDot; Label clock, cardT, cardS, who, line, tip, itemName; Button back; VisualElement card, bubble;
        struct Line { public string who, text; public List<Voice.Clip> said; public bool idle; } readonly Queue<Line> lines = new Queue<Line>(); string full; float shown, hold; bool talking; string faceNow = "handel"; Action onVeilClose; string veilKind; float tipHide; int lastClock = -1; float scale = 1; bool wasTouch;
        public bool Busy => veil != null; public bool Talking => talking || lines.Count > 0;

        static VisualElement El(string cls, VisualElement p = null) { var e = new VisualElement(); foreach (var c in cls.Split(' ')) e.AddToClassList(c); p?.Add(e); e.pickingMode = PickingMode.Ignore; return e; }
        static Label Lb(string t, string cls, VisualElement p = null) { var e = new Label(Rich(t)); foreach (var c in cls.Split(' ')) if (c != "") e.AddToClassList(c); p?.Add(e); e.pickingMode = PickingMode.Ignore; return e; }
        static Button Bt(string t, string cls, Action a, VisualElement p = null) { var e = new Button(() => { Audio.Play("ui"); a(); }) { text = t }; e.RemoveFromClassList("unity-button"); foreach (var c in cls.Split(' ')) e.AddToClassList(c); p?.Add(e); e.focusable = false; return e; }

        public void Init()
        {
            ps = Resources.Load<PanelSettings>("UI/Panel"); doc = new GameObject("UI").AddComponent<UIDocument>(); doc.panelSettings = ps; root = doc.rootVisualElement; root.styleSheets.Add(Resources.Load<StyleSheet>("UI/Game")); root.AddToClassList("root"); root.pickingMode = PickingMode.Ignore;
            play = El("root", root); stick = El("stick", play); nub = El("nub", play); StickAt(null, null); safe = El("root", play);
            dot = El("dot", play); tip = Lb("", "tip", play); tip.style.display = DisplayStyle.None; card = El("card", safe); var ct = El("", card); cardT = Lb("", "t display", ct); cardS = Lb("", "s", ct); clock = Lb("60:00", "clock type", card);
            var tools = El("tools", safe); Bt("Notes", "tool", ToggleNotes, tools); Bt("Hint", "tool", ToggleHints, tools); Bt("Menu", "tool", ShowPause, tools);
            itemName = Lb("", "itemname", safe); bag = El("bag", safe); back = Bt("Step back", "tool back", () => Game.I.Player.Unfocus(), safe);
            talk = El("talk", safe); face = El("face", talk); face.pickingMode = PickingMode.Position; face.RegisterCallback<PointerDownEvent>(_ => ToggleHints()); face.style.backgroundImage = Background.FromRenderTexture(Game.I.Portrait.RT); bubble = El("bubble", talk); bubble.pickingMode = PickingMode.Position; bubble.RegisterCallback<PointerDownEvent>(_ => SkipLine()); who = Lb("", "who", bubble); line = Lb("", "line", bubble); bubble.style.display = DisplayStyle.None;
            toasts = El("toasts", root); padDot = El("dot on", root); padDot.style.display = DisplayStyle.None; fade = El("fade", root); fade.style.display = DisplayStyle.None; play.style.display = DisplayStyle.None; Rescale();
        }
        static int sw, sh; static int SW { get => sw > 0 ? sw : Screen.width; set => sw = value; } static int SH { get => sh > 0 ? sh : Screen.height; set => sh = value; }
        void Rescale() { float s = Mathf.Min(SW / 1280f, SH / 720f); if (Application.isMobilePlatform || Game.I.Player && Game.I.Player.IsTouch) s = Mathf.Max(s, Mathf.Min(SH / 650f, SW / 1060f)); scale = Mathf.Clamp(s, .55f, 5) * Save.D.uiScale; ps.scale = scale; if (safe == null) return;
            var a = sw > 0 ? new Rect(sw * Bot.Notch, 0, sw * (1 - 2 * Bot.Notch), sh) : Screen.safeArea; float side = Mathf.Max(0, Mathf.Max(a.xMin, SW - a.xMax) / scale - 8), low = Mathf.Max(0, a.yMin / scale - 12); if (Mathf.Abs(side - inset.x) + Mathf.Abs(low - inset.y) < .5f && inTitle == titleEl) return;
            inset = new Vector2(side, low); inTitle = titleEl; safe.style.left = safe.style.right = side; safe.style.bottom = low; toasts.style.right = 22 + side; if (titleEl != null) { titleEl.Q(className: "title").style.left = side; titleEl.Q(className: "foot").style.left = 64 + side; } }
        Vector2 inset; VisualElement inTitle;
        Vector2 ToPanel(Vector2 sp) => new Vector2(sp.x, SH - sp.y) / scale;
        public bool Over(Vector2 sp) { if (veil != null) return true; var p = root.panel?.Pick(ToPanel(sp)); return p != null && p != root && p != doc.rootVisualElement; }

        void Update()
        {
            Rescale(); var g = Game.I; bool touch = g.Player.IsTouch; if (touch != wasTouch) { wasTouch = touch; root.EnableInClassList("touch", touch); }
            Speak(Time.unscaledDeltaTime);
            if (g.Room)
            {
                float left = 3600 - g.Clock; bool story = g.Mode == Mode.Story; float v = story ? left : g.Total + g.RunBase; int iv = (int)v; if (iv != lastClock) { lastClock = iv; clock.text = story ? (left >= 0 ? Fmt.Time(left) : "+" + Fmt.Time(-left)) : Fmt.Time(v); clock.EnableInClassList("over", story && left < 0); }
                clock.style.display = Save.D.hideTimer || g.Mode == Mode.Ending ? DisplayStyle.None : DisplayStyle.Flex;
            }
            var kb = Keyboard.current; if (kb == null) return;
            if (kb.escapeKey.wasPressedThisFrame) { if (veil != null) { if (veilKind != "modal") CloseVeil(); } else if (g.Room && g.Player.Station) g.Player.Unfocus(); else if (g.Room && !g.Player.Frozen) ShowPause(); }
            if (g.Room && veilKind != "modal") { if (kb.hKey.wasPressedThisFrame) ToggleHints(); if (kb.jKey.wasPressedThisFrame || kb.nKey.wasPressedThisFrame) ToggleNotes(); if (kb.tabKey.wasPressedThisFrame) CycleItem(); }
            if (kb.spaceKey.wasPressedThisFrame) { if (veilKind == "doc") CloseVeil(); else SkipLine(); }
        }

        // ---- playing
        public void EnterRoom(Room r) { CloseVeil(true); HideTitle(); play.style.display = DisplayStyle.Flex; cardT.text = r.Info.title; cardS.text = r.Info.sub + (Game.I.Mode == Mode.Run ? "  ·  Matches Run" : Game.I.Mode == Mode.Trial ? "  ·  " + Game.I.SeedName : ""); card.style.borderLeftColor = r.Info.accent; back.style.display = DisplayStyle.None; RefreshBag(); lastClock = -1; Fade(false); }
        public void Fade(bool to, Action then = null, float d = .7f) { fade.style.display = DisplayStyle.Flex; Tw.To(this, d, x => fade.style.opacity = to ? x : 1 - x, () => { if (!to) fade.style.display = DisplayStyle.None; then?.Invoke(); }); }
        public void OnFocus(Station s) { back.style.display = s ? DisplayStyle.Flex : DisplayStyle.None; dot.style.display = s ? DisplayStyle.None : DisplayStyle.Flex; }
        public void StickAt(Vector2? a, Vector2? b) { if (stick == null) return; stick.style.display = nub.style.display = a.HasValue ? DisplayStyle.Flex : DisplayStyle.None; if (!a.HasValue) return; var p = ToPanel(a.Value); var q = ToPanel(b.Value); stick.style.left = p.x; stick.style.top = p.y; nub.style.left = q.x; nub.style.top = q.y; }
        public void PadCursor(Vector2? p) { padDot.style.display = p.HasValue ? DisplayStyle.Flex : DisplayStyle.None; if (p.HasValue) { var q = ToPanel(p.Value); padDot.style.left = q.x; padDot.style.top = q.y; } }
        public void Pointer(Hot h, Vector2 pt, bool locked)
        {
            dot.EnableInClassList("on", h); var l = h ? h.Label : null; if (string.IsNullOrEmpty(l)) { if (Time.unscaledTime > tipHide) tip.style.display = DisplayStyle.None; return; }
            var p = locked ? new Vector2(SW * .5f, SH * .5f) / scale : ToPanel(pt); tip.text = l; tip.style.display = DisplayStyle.Flex; tip.style.left = p.x + 18; tip.style.top = p.y + 14;
        }
        public void TooFar(Vector2 sp) { var p = Game.I.Player.Locked ? new Vector2(SW * .5f, SH * .5f) / scale : ToPanel(sp); tip.text = "Too far. Get closer."; tip.style.display = DisplayStyle.Flex; tip.style.left = p.x + 18; tip.style.top = p.y + 14; tipHide = Time.unscaledTime + 1.1f; }
        public void TapLabel(Hot h) { tipHide = Time.unscaledTime + 1.1f; }

        public void RefreshBag()
        {
            bag.Clear(); var r = Game.I.Room; if (!r) return;
            foreach (var d in r.Bag) { var id = d.id; var s = El("slot", bag); s.pickingMode = PickingMode.Position; var im = new Image { image = Game.I.Portrait.Icon(d), pickingMode = PickingMode.Ignore }; s.Add(im); if (r.Holding == id) s.AddToClassList("on"); s.RegisterCallback<PointerDownEvent>(e => { e.StopPropagation(); ClickItem(id); }); s.RegisterCallback<PointerEnterEvent>(_ => itemName.text = d.name); s.RegisterCallback<PointerLeaveEvent>(_ => itemName.text = Held()); }
            itemName.text = Held();
        }
        string Held() { var r = Game.I.Room; return r && r.Holding != null && r.Items.TryGetValue(r.Holding, out var d) ? "Holding: " + d.name : ""; }
        public void ClickItem(string id) { var r = Game.I.Room; var d = r.Items[id]; Audio.Play("tap"); if (r.Holding == id) { r.Holding = null; } else { r.Holding = id; if (d.doc != null) r.OpenDoc(d.doc); else Say("handel", d.desc, d.spoken, true); } RefreshBag(); }
        void CycleItem() { var r = Game.I.Room; var l = r.Bag.Select(b => b.id).ToList(); if (l.Count == 0) return; int i = l.IndexOf(r.Holding ?? ""); r.Holding = i + 1 >= l.Count ? null : l[i + 1]; Audio.Play("tap"); RefreshBag(); }
        public void Got(ItemDef d) { RefreshBag(); Toast(d.name); }

        public void Toast(string s) { if (Bot.Active) return; var t = Lb(s, "toast", toasts); t.style.opacity = 0; Tw.To(this, .25f, x => t.style.opacity = x); Tw.To(this, .5f, x => t.style.opacity = 1 - x, () => t.RemoveFromHierarchy(), 3.2f); }

        // ---- talking
        public void Say(string w, string text, string spoken = null, bool idle = false) { if (Bot.Active) { Bot.Heard(w, text, spoken); return; } foreach (var l in lines) if (l.text == text) return; if (talking && full == text) return; if (lines.Count > 13) lines.Dequeue(); if (idleNow && talking && lines.Count == 0) { shown = full.Length; hold = 0; Voice.Stop(); } var said = Save.D.voice > .01f ? Voice.Find(w, text, spoken) : null; Voice.Fetch(said); lines.Enqueue(new Line { who = w, text = text, said = said, idle = idle }); if (talking && hold > 0 && lines.Count == 1) hold = Mathf.Min(hold, .5f); }
        public void ClearTalk() { Voice.Stop(); lines.Clear(); talking = false; if (bubble != null) bubble.style.display = DisplayStyle.None; }
        /// *Stress* in the script becomes italics on screen.
        static string Rich(string t) => t.IndexOf('*') < 0 ? t : System.Text.RegularExpressions.Regex.Replace(t, @"\*([\w\u0001][^*\n]*)\*", "<i>$1</i>");
        void SkipLine() { if (!talking) return; if (shown < full.Length) { shown = full.Length; line.text = Rich(full); } else { hold = 0; Voice.Stop(); } }
        float pace; bool said, idleNow;
        void Speak(float dt)
        {
            if (said && Voice.Playing) Game.I.Portrait.Talk(.1f, Voice.Lip);
            if (!talking)
            {
                if (lines.Count == 0) return; var l = lines.Dequeue(); var c = Cast.All[l.who]; full = l.text; shown = 0; hold = 1.3f + full.Length * .036f; talking = true; faceNow = l.who; idleNow = l.idle; pace = 46; said = l.said != null; if (said) { Voice.Play(l.said); pace = Mathf.Max(14, full.Length / Voice.Length(l.said) * 1.12f); hold = .45f; } else Voice.Stop(); who.text = c.name; who.style.color = Color.Lerp(c.color, Color.black, .45f); face.style.borderTopColor = face.style.borderBottomColor = face.style.borderLeftColor = face.style.borderRightColor = c.color; bubble.style.display = DisplayStyle.Flex; Game.I.Portrait.Show(l.who); Audio.Duck(true);
            }
            if (shown < full.Length)
            {
                float a = shown; shown = Mathf.Min(full.Length, shown + dt * pace); if (!said && (int)a / 3 != (int)shown / 3 && char.IsLetter(full[Mathf.Min(full.Length - 1, (int)shown)])) Audio.Babble(Cast.All[faceNow].pitch, Cast.All[faceNow].voice); line.text = Rich(full.Substring(0, (int)shown) + "\u0001" + full.Substring((int)shown)).Replace("\u0001", "<color=#00000000>") + "</color>"; if (!said) Game.I.Portrait.Talk(.1f);
            }
            else { if (!Voice.Playing) hold -= dt; if (hold <= 0) { talking = false; if (lines.Count == 0) { bubble.style.display = DisplayStyle.None; Audio.Duck(false); if (Cast.All[faceNow].model != "handel") { Game.I.Portrait.Show("handel"); var c = Cast.All["handel"].color; face.style.borderTopColor = face.style.borderBottomColor = face.style.borderLeftColor = face.style.borderRightColor = c; } } } }
        }

        // ---- overlays
        VisualElement Veil(string kind, Action close = null) { CloseVeil(true); veilKind = kind; veil = El("veil"); root.Insert(root.IndexOf(toasts), veil); veil.pickingMode = PickingMode.Position; veil.RegisterCallback<PointerDownEvent>(e => { if (e.target == veil && veilKind != "modal") CloseVeil(); }); onVeilClose = close; Game.I.Player.ReleaseTouches(); Game.I.Player.Frozen = true; Game.I.Player.Unlock(); return veil; }
        public void CloseVeil(bool quiet = false) { if (veil == null) return; veil.RemoveFromHierarchy(); veil = null; veilKind = null; var c = onVeilClose; onVeilClose = null; Game.I.Paused = false; Time.timeScale = 1; if (Game.I.Mode != Mode.Title && Game.I.Room && !Game.I.Room.Finished) { Game.I.Player.Frozen = false; if (!quiet) Game.I.Player.Lock(); } if (!quiet) c?.Invoke(); }
        VisualElement Sheet(string cls, VisualElement p) { var s = El("sheet " + cls, p); s.pickingMode = PickingMode.Position; s.style.opacity = 0; s.style.translate = new Translate(0, 18); float t0 = Time.unscaledTime; s.schedule.Execute(() => { float x = Mathf.Clamp01((Time.unscaledTime - t0) / .2f); s.style.opacity = x; s.style.translate = new Translate(0, 18 * (1 - Tw.Smooth(x))); }).Every(8).Until(() => Time.unscaledTime - t0 > .25f); return s; }
        ScrollView Scroll(VisualElement p) { var s = new ScrollView(ScrollViewMode.Vertical) { horizontalScrollerVisibility = ScrollerVisibility.Hidden }; p.Add(s); return s; }

        public void ShowDoc(Doc d) { if (Bot.Active) return; var v = Veil("doc"); var s = Sheet(d.style, v); Lb(d.title, "h display", s); var sc = Scroll(s); Lb(d.body, "b " + (d.style == "type" ? "type" : d.style == "hand" ? "hand" : ""), sc); var r = El("row", s); r.style.marginTop = 16; Bt("Put it back", "btn", () => CloseVeil(), r); }
        public void ToggleNotes() { if (veilKind == "notes") { CloseVeil(); return; } if (veil != null || !Game.I.Room) return; ShowNotes(null); }
        void ShowNotes(string pick)
        {
            var r = Game.I.Room; var v = Veil("notes"); var s = Sheet("", v); s.style.width = 760; Lb("Notebook", "h display", s); if (r.Read.Count == 0) { Lb("Nothing yet. Anything you read is copied in here automatically, because you have, historically, not been great at remembering things.", "b", s); }
            else { pick ??= r.Read[r.Read.Count - 1]; var tabs = El("tabs", s); foreach (var id in r.Read) { if (!r.Docs.ContainsKey(id)) continue; var i = id; var b = Bt(r.Docs[id].title, "btn " + (id == pick ? "" : "quiet"), () => ShowNotes(i), tabs); b.style.fontSize = 13; b.style.paddingTop = b.style.paddingBottom = 6; b.style.paddingLeft = b.style.paddingRight = 11; } var d = r.Docs[pick]; var inner = El("sheet " + d.style, s); inner.style.maxHeight = 400; inner.style.marginTop = 4; var sc = Scroll(inner); Lb(d.body, "b " + (d.style == "type" ? "type" : d.style == "hand" ? "hand" : ""), sc); }
            var row = El("row", s); row.style.marginTop = 14; Bt("Close", "btn", () => CloseVeil(), row);
        }
        public void ToggleHints() { if (veilKind == "hints") { CloseVeil(); return; } if (veil != null || !Game.I.Room || Game.I.Mode == Mode.Ending) return; ShowHints(); }
        public void RefreshHints() { if (veilKind == "hints") ShowHints(); }
        void ShowHints()
        {
            var r = Game.I.Room; var v = Veil("hints"); var s = Sheet("", v); s.style.width = 720; Lb("Ask Handel", "h display", s); Lb("“I shall help. I shall also remember that you asked.” Pick the thing you're stuck on.", "b", s).style.marginBottom = 12; var sc = Scroll(s); bool any = false;
            foreach (var p in r.Open) { any = true; var q = p; var c = El("puz", sc); Lb(p.title, "q display", c); for (int i = 0; i < p.shown; i++) Lb(p.hints[i], "a", c); if (p.shown < 3) Bt(p.shown == 0 ? "A nudge  (+1:00)" : p.shown == 1 ? "A proper clue  (+2:00)" : "Just tell me  (+5:00)", "btn " + (p.shown == 2 ? "" : "alt"), () => { Game.I.TakeHint(q); ShowHints(); }, c); }
            if (!any) Lb("There's nothing left to solve. Try the door. I'm extremely good at doors.", "b", sc);
            var row = El("row", s); row.style.marginTop = 12; Bt("Back to it", "btn quiet", () => CloseVeil(), row);
        }

        public void ShowPause()
        {
            if (!Game.I.Room || Game.I.Room.Finished) return; var v = Veil("pause"); Game.I.Paused = true; Time.timeScale = 0; Game.I.Persist(); var s = Sheet("", v); s.style.width = 560; Lb("Please hold", "h display", s); Lb($"{Game.I.Room.Info.title} — {(Game.I.Mode == Mode.Story ? "your progress is saved" : "run in progress, clock stopped")}. Socks in here: {(Game.I.Room.Index < 10 ? Save.D.rooms[Game.I.Room.Index].socks.Count : 3)} of 3.", "b", s).style.marginBottom = 14; Options(s); var row = El("row", s); row.style.marginTop = 14; row.style.flexWrap = Wrap.Wrap; Bt("Resume", "btn", () => CloseVeil(), row);
            if (Game.I.Mode == Mode.Story) Bt("Restart room", "btn alt", () => { int i = Game.I.Room.Index; Game.I.StartStory(i, false); }, row); else if (Game.I.Mode != Mode.Ending) Bt("Restart", "btn alt", () => { if (Game.I.Mode == Mode.Run) Game.I.StartRun(Game.I.Seed, Game.I.SeedName); else Game.I.StartTrial(Game.I.Room.Index, Game.I.Seed, Game.I.SeedName); }, row);
            Bt("Leave", "btn alt", () => { CloseVeil(true); Game.I.Persist(); Game.I.Title(); }, row);
        }
        void Options(VisualElement p)
        {
            void Sl(string n, float lo, float hi, Func<float> g, Action<float> set) { var o = El("opt", p); Lb(n, "", o); var s = new Slider(lo, hi) { value = g() }; s.RegisterValueChangedCallback(e => { set(e.newValue); Save.Write(); }); o.Add(s); }
            void To(string n, Func<bool> g, Action<bool> set) { var o = El("opt", p); Lb(n, "", o); var s = new UnityEngine.UIElements.Toggle { value = g() }; s.RegisterValueChangedCallback(e => { set(e.newValue); Save.Write(); }); o.Add(s); }
            var d = Save.D; Sl("Music", 0, 1, () => d.music, x => d.music = x); Sl("Sounds", 0, 1, () => d.sfx, x => d.sfx = x); Sl("Voices", 0, 1, () => d.voice, x => d.voice = x); Sl("Look speed", .2f, 3, () => d.sens, x => d.sens = x); Sl("Text and button size", .8f, 1.4f, () => d.uiScale, x => d.uiScale = x);
            To("Drag to look (no mouse capture)", () => d.dragLook, x => d.dragLook = x); To("Invert vertical look", () => d.invertY, x => d.invertY = x); To("Reduce motion", () => d.reduceMotion, x => d.reduceMotion = x); To("Hide the clock", () => d.hideTimer, x => d.hideTimer = x); To("High quality graphics", () => d.quality > 0, x => { d.quality = x ? 1 : 0; Game.I.ApplyQuality(); });
        }
    }
}
