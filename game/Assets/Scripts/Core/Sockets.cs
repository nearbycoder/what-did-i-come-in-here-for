using System.Collections.Generic;
using UnityEngine;

namespace Wdi
{
    /// Three lost left socks per room. Rooms offer more hiding places than socks; the seed picks.
    public static class Sockets
    {
        public static void Place(Room room, Rng r)
        {
            var spots = room.SockSpots; if (spots.Count < 3) return; if (Bot.Auditing) { foreach (var s in spots) { var g = room.Prop("sock", s.pos, s.yaw, 1, s.parent); var sk = g.AddComponent<Hot>(); sk.label = "sock"; sk.prio = .4f; } return; }
            var ix = r.Perm(spots.Count); string[] mats = { "fabric_red", "fabric_blue", "fabric_orange", "fabric_green", "fabric_lilac" };
            for (int k = 0; k < 3; k++)
            {
                int n = k; var s = spots[ix[k]]; var go = room.Prop("sock", s.pos, s.yaw, 1, s.parent);
                foreach (var m in go.GetComponentsInChildren<Renderer>()) { var a = m.sharedMaterials; for (int i = 0; i < a.Length; i++) if (a[i].name == "fabric_red") a[i] = Mats.Get(mats[(room.Index + k) % mats.Length]); m.sharedMaterials = a; }
                var h = go.AddComponent<Hot>(); h.label = "A single left sock"; h.prio = .4f; h.use = () => room.Fire("sock:" + n);
                room.On("sock:" + n, inst => { go.SetActive(false); if (!inst) Game.I.FoundSock(room.Index, n); });
            }
        }
    }
    public struct SockSpot { public Vector3 pos; public float yaw; public Transform parent; }
    public abstract partial class Room
    {
        public readonly List<SockSpot> SockSpots = new List<SockSpot>();
        protected void Sock(float x, float y, float z, float yaw = 0, Transform parent = null) => SockSpots.Add(new SockSpot { pos = new Vector3(x, y, z), yaw = yaw, parent = parent });
    }
}
