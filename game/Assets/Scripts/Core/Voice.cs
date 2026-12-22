using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;

namespace Wdi
{
    /// Recorded speech. Clips are mp3s in StreamingAssets/voice, fetched only when somebody is about to say them, so the web build doesn't grow.
    /// Resources/voice.txt lists them: key, seconds, and how open the mouth is twenty times a second.
    public class Voice : MonoBehaviour
    {
        public class Clip { public string key, lips; public float secs; public AudioClip audio; public bool asked, failed; }
        static Voice I; static Dictionary<string, Clip> all; AudioSource src; List<Clip> now; int ix; float at, wait, fade; readonly List<Clip> cache = new List<Clip>();
        public static bool Playing => I && I.now != null; public static float Lip { get; private set; }
        void Awake() { I = this; src = gameObject.AddComponent<AudioSource>(); src.playOnAwake = false; Read(); }
        static void Read() { if (all != null) return; all = new Dictionary<string, Clip>(); var t = Resources.Load<TextAsset>("voice"); if (!t) return; foreach (var l in t.text.Split('\n')) { var p = l.Trim().Split(' '); if (p.Length == 3) all[p[0]] = new Clip { key = p[0], secs = float.Parse(p[1], System.Globalization.CultureInfo.InvariantCulture), lips = p[2] }; } }
        /// FNV-1a of who said it and exactly what they said. audio/voice/script.py does the same sum.
        public static string Key(string who, string text) { uint h = 2166136261; foreach (var b in System.Text.Encoding.UTF8.GetBytes(who + ":" + text)) { h ^= b; h *= 16777619; } return h.ToString("x8"); }
        /// The clip for a line, or for each part of its spoken version ("one|two|three") when the line has a puzzle's own numbers in it.
        public static List<Clip> Find(string who, string text, string spoken)
        {
            Read(); if (all.TryGetValue(Key(who, text), out var c)) return new List<Clip> { c }; if (spoken == null) return null; var l = new List<Clip>(); foreach (var p in spoken.Split('|')) { if (!all.TryGetValue(Key(who, p), out c)) return null; l.Add(c); } return l;
        }
        public static float Length(List<Clip> l) => l.Sum(c => c.secs);
        public static void Fetch(List<Clip> l) { if (I && l != null) foreach (var c in l) if (!c.asked) I.StartCoroutine(I.Get(c)); }
        IEnumerator Get(Clip c)
        {
            c.asked = true; c.failed = false; var url = Application.streamingAssetsPath + "/voice/" + c.key + ".mp3"; if (!url.Contains("://")) url = new Uri(url).AbsoluteUri;
            using (var r = UnityWebRequestMultimedia.GetAudioClip(url, AudioType.MPEG)) { yield return r.SendWebRequest(); if (r.result == UnityWebRequest.Result.Success) c.audio = DownloadHandlerAudioClip.GetContent(r); if (!c.audio) { c.failed = true; c.asked = false; Debug.LogWarning("No voice " + url + " " + r.error); } }
            cache.Add(c); while (cache.Count > 40) { var o = cache[0]; cache.RemoveAt(0); if (now != null && now.Contains(o)) { cache.Add(o); break; } if (o.audio) Destroy(o.audio); o.audio = null; o.asked = false; }
        }
        /// Loads every clip the way the game would, for the bot: the file is there, it decodes, and it's as long as the list says.
        public static IEnumerator Check(Action<string> bad)
        {
            Read(); if (all.Count == 0) bad("no voice list"); int n = 0; foreach (var c in all.Values.ToArray()) { if (!c.asked) I.StartCoroutine(I.Get(c)); while (!c.audio && !c.failed) yield return null; if (c.failed) bad("voice missing: " + c.key); else if (Mathf.Abs(c.audio.length - c.secs) > .35f) bad($"voice {c.key} is {c.audio.length:0.00}s, not {c.secs:0.00}s"); else n++; } Debug.Log($"VOICES {n} of {all.Count} load"); Console.WriteLine($"VOICES {n} of {all.Count} load");
        }
        public static void Play(List<Clip> l) { if (!I) return; Fetch(l); I.now = l; I.ix = 0; I.at = 0; I.wait = 0; I.fade = 0; I.src.Stop(); Lip = 0; }
        public static void Stop() { if (!I || I.now == null) return; I.now = null; I.fade = .09f; Lip = 0; }
        void Update()
        {
            float dt = Time.unscaledDeltaTime; if (now == null) { if (fade > 0) { fade -= dt; src.volume = Save.D.voice * Mathf.Clamp01(fade / .09f); if (fade <= 0) src.Stop(); } return; }
            var c = now[ix]; src.volume = Save.D.voice;
            if (at == 0) { if (!c.audio || c.audio.loadState == AudioDataLoadState.Loading) { wait += dt; if (c.failed || wait > 2.5f) now = null; return; } src.clip = c.audio; src.Play(); }
            at += dt; int k = Mathf.Clamp((int)(at * 20), 0, c.lips.Length - 1); Lip = (c.lips[k] - 'a') / 9f; if (at >= c.secs) { at = 0; wait = 0; if (++ix >= now.Count) { now = null; Lip = 0; } }
        }
    }
}
