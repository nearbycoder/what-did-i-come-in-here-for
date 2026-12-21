using System.Collections; using UnityEngine;
namespace Wdi { public class Home : Room { public override int Index => 10; protected override void Build() { Shell(6, 5, 2.7f, new[] { "wall_cream" }, "planks", "ceiling"); Ambient(0xffffff, 0xcccccc, 0x888888, .6f); } public override IEnumerator Solution(Bot b) { yield break; } } }
