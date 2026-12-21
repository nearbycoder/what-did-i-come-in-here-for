using System.Collections.Generic;
using UnityEngine;

namespace Wdi
{
    /// Sound effects, music crossfades and the gibberish everybody speaks.
    public class Audio : MonoBehaviour
    {
        static Audio I; readonly List<AudioSource> pool = new List<AudioSource>(); AudioSource a, b; string current; float duck = 1; static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>(); AudioSource voice;
        void Awake()
        {
            I = this; for (int i = 0; i < 14; i++) { var s = gameObject.AddComponent<AudioSource>(); s.playOnAwake = false; pool.Add(s); }
            a = gameObject.AddComponent<AudioSource>(); b = gameObject.AddComponent<AudioSource>(); a.loop = b.loop = true; a.volume = b.volume = 0; voice = gameObject.AddComponent<AudioSource>();
        }
        static AudioClip Clip(string n) { if (clips.TryGetValue(n, out var c)) return c; c = Resources.Load<AudioClip>("Audio/" + n); if (!c) Debug.LogWarning("Missing audio " + n); return clips[n] = c; }
        public static void Play(string n, float vol = 1, float pitch = 1)
        {
            if (!I || Bot.Active) return; var c = Clip(n); if (!c) return; foreach (var s in I.pool) if (!s.isPlaying) { s.pitch = pitch; s.volume = vol * Save.D.sfx; s.clip = c; s.Play(); return; }
        }
        /// Played note for puzzles: semitones above middle C.
        public static void Note(string inst, int semi, float vol = 1) => Play("note_" + inst, vol, Mathf.Pow(2, semi / 12f));
        public static void Babble(float pitch, string kind) { if (!I || Bot.Active) return; var c = Clip("babble_" + kind); if (!c) return; I.voice.pitch = pitch * Random.Range(.88f, 1.16f); I.voice.volume = Save.D.voice * .55f; I.voice.clip = c; I.voice.Play(); }
        public static void Music(string n) { if (!I || Bot.Active || I.current == n) return; I.current = n; (I.a, I.b) = (I.b, I.a); I.a.clip = n == null ? null : Clip(n); I.a.volume = 0; if (I.a.clip) I.a.Play(); }
        public static void Duck(bool on) { if (I) I.duck = on ? .45f : 1; }
        void Update() { float t = Save.D.music * .5f * duck, d = Time.unscaledDeltaTime; a.volume = Mathf.MoveTowards(a.volume, a.clip ? t : 0, d * .5f); b.volume = Mathf.MoveTowards(b.volume, 0, d * .5f); if (b.volume <= 0 && b.isPlaying) b.Stop(); }
    }
}
