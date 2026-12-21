using System.Collections; using UnityEngine;
namespace Wdi { public class Room08 : Room { public override int Index => 7; protected override void Build() { Shell(6, 5, 2.7f, new[] { "wall_cream" }, "planks", "ceiling"); Ambient(0xffffff, 0xcccccc, 0x888888, .6f); Lit(LightType.Point, new Vector3(0, 2, 0), 0xffffff, 5); } public override IEnumerator Solution(Bot b) { yield break; } } }
