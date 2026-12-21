using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;

namespace Wdi
{
    /// `-ui <dir>` walks through every screen for real and photographs it, HUD included.
    public partial class Hud
    {
        public IEnumerator Demo(string dir)
        {
            Application.runInBackground = true; Application.targetFrameRate = 60; var sz = Bot.Size; var cam = new RenderTexture(sz.x, sz.y, 24) { antiAliasing = 4 }; var ui = new RenderTexture(sz.x, sz.y, 24); Game.I.Cam.targetTexture = cam; ps.targetTexture = ui; ps.clearColor = true;
            root.style.backgroundImage = Background.FromRenderTexture(cam); SW = sz.x; SH = sz.y; Rescale();
            Directory.CreateDirectory(dir); int n = 0; var g = Game.I; for (int i = 0; i < 5; i++) { var r = Save.D.rooms[i]; r.done = true; r.best = 1500 + i * 210; r.rank = i % 3; } Save.D.rooms[0].socks.Add(1); g.Title(); if (Bot.PressKit) { g.Portrait.Press(dir + "/press"); for (int i = 0; i < 8; i++) yield return null; foreach (var ht in FindObjectsByType<Transform>(FindObjectsSortMode.None)) if (ht.name.StartsWith("handel") && ht.root.name == "Hallway") ht.gameObject.SetActive(false); var big = new RenderTexture(2400, 1350, 24) { antiAliasing = 4 }; g.Cam.targetTexture = big; for (int i = 0; i < 4; i++) { yield return null; g.Cam.Render(); } RenderTexture.active = big; var bt = new Texture2D(2400, 1350, TextureFormat.RGB24, false); bt.ReadPixels(new Rect(0, 0, 2400, 1350), 0, 0); bt.Apply(); RenderTexture.active = null; File.WriteAllBytes(dir + "/press/hall.png", bt.EncodeToPNG()); Application.Quit(); yield break; }
            IEnumerator Snap(string s, float wait = .7f) { yield return new WaitForSecondsRealtime(wait); Game.I.Cam.Render(); Game.I.Portrait.Shoot(); yield return null; RenderTexture.active = ui; var t2 = new Texture2D(sz.x, sz.y, TextureFormat.RGB24, false); t2.ReadPixels(new Rect(0, 0, sz.x, sz.y), 0, 0); t2.Apply(); RenderTexture.active = null; File.WriteAllBytes($"{dir}/{n++:00}_{s}.jpg", t2.EncodeToJPG(90)); Destroy(t2); }
            yield return Snap("title", 1.5f); ShowRooms(); yield return Snap("rooms"); ShowRoom(2); yield return Snap("room"); ShowRun(); yield return Snap("run"); ShowBadges(); yield return Snap("badges"); ShowSettings(); yield return Snap("settings"); CloseVeil(true);
            g.StartStory(0, false); yield return Snap("intro", 3.2f); foreach (var d in g.Room.Docs.Keys) { g.Room.OpenDoc(d); break; } yield return Snap("doc"); CloseVeil(true); ShowHints(); yield return Snap("hints"); g.TakeHint(g.Room.Puzzles[0]); g.TakeHint(g.Room.Puzzles[0]); ShowHints(); yield return Snap("hints2"); CloseVeil(true); ShowNotes(null); yield return Snap("notes"); CloseVeil(true); int k = 0; foreach (var i in g.Room.Items.Keys) { g.Room.Give(i); if (++k == 4) break; } yield return Snap("bag"); foreach (var s in g.Room.GetComponentsInChildren<Station>()) { g.Player.Frozen = false; g.Player.Focus(s); break; } yield return Snap("station", 1.4f); g.Player.Unfocus(); ShowPause(); yield return Snap("pause"); CloseVeil(true);
            ShowResult(0, 1412, 1, true); yield return Snap("result"); CloseVeil(true); g.StartRun(Game.DailySeed, "daily 2026-01-01"); yield return Snap("runroom", 1.2f); for (int i = 0; i < 10; i++) { g.Splits.Add(400 + i * 37); g.RunBase += 400 + i * 37; } ShowRunResult(true); yield return Snap("runresult"); CloseVeil(true);
            root.EnableInClassList("touch", true); wasTouch = false; g.StartStory(7, false); root.EnableInClassList("touch", true); StickAt(new Vector2(260, 260), new Vector2(300, 290)); yield return Snap("touch", 3); StickAt(null, null); root.EnableInClassList("touch", false);
            g.Ending(); yield return Snap("home", 2.5f); var h = (Home)g.Room; h.Parlour(); yield return Snap("nana1", 2); float t = 0; while (veilKind != "modal" && t < 40) { t += Time.unscaledDeltaTime; SkipLine(); yield return null; } yield return Snap("choice", 1); CloseVeil(true); ShowCredits(true); yield return Snap("credits", 7); Application.Quit();
        }
    }
}
