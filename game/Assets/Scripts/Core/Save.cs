using System;
using System.Collections.Generic;
using UnityEngine;

namespace Wdi
{
    [Serializable] public class RoomSave
    {
        public bool done; public float best = -1; public int rank = -1; public List<string> log = new List<string>(); public float time, penalty; public int hints; public List<int> socks = new List<int>(); public List<string> seen = new List<string>();
    }
    [Serializable] public class SaveData
    {
        public int version = 1; public List<RoomSave> rooms = new List<RoomSave>(); public bool started, finished; public int runs; public float bestRun = -1; public List<float> bestSplits = new List<float>(); public string bestRunSeed = "";
        public string dailyKey = ""; public float dailyBest = -1;
        public float sens = 1, music = .7f, sfx = .9f, voice = .8f, uiScale = 1; public bool invertY, reduceMotion, hideTimer, fps; public int quality = -1; public bool dragLook;
        public List<string> badges = new List<string>();
    }

    public static class Save
    {
        const string Key = "wdi.save.v1";
        public static SaveData D { get; private set; }
        public static void Load()
        {
            try { D = JsonUtility.FromJson<SaveData>(PlayerPrefs.GetString(Key, "")) ?? new SaveData(); } catch { D = new SaveData(); }
            while (D.rooms.Count < 10) D.rooms.Add(new RoomSave());
        }
        public static bool Mute; public static void Write() { if (Mute) return;  if (Bot.Active) return; PlayerPrefs.SetString(Key, JsonUtility.ToJson(D)); PlayerPrefs.Save(); }
        public static void Wipe() { var o = D; D = new SaveData { sens = o.sens, music = o.music, sfx = o.sfx, voice = o.voice, uiScale = o.uiScale, invertY = o.invertY, reduceMotion = o.reduceMotion, quality = o.quality, dragLook = o.dragLook }; while (D.rooms.Count < 10) D.rooms.Add(new RoomSave()); Write(); }
        public static int Socks { get { int n = 0; foreach (var r in D.rooms) n += r.socks.Count; return n; } }
        public static int Done { get { int n = 0; foreach (var r in D.rooms) if (r.done) n++; return n; } }
        public static bool Unlocked(int i) => i == 0 || D.rooms[i - 1].done || D.finished;
    }
}
