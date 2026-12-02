using System.Collections.Generic;
using System.Linq;
using Gene.Enemies;
using Gene.World;
using UnityEngine;
using static Gene.Editor.GrayboxAssets;
using Object = UnityEngine.Object;

namespace Gene.Editor
{
    /// <summary>Things the player meets: cradles, DNA caches, shrines, enemies, bosses and the arena, ability gates, markers, dark zone.</summary>
    internal static class RoomActors
    {
        public static void Build(RoomBuild b)
        {
            var d = b.Def;
            var g = b.Grid;
            var cradles = RoomGrid.Cells(g, 'C');
            for (var i = 0; i < cradles.Count; i++)
            {
                var go = b.Empty("GeneCradle_" + d.Cradles[i], "Props", Cell(cradles[i]));
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = Placeholder("PH_Deco_Cradle_0");
                sr.sortingOrder = -5;
                var box = go.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
                box.size = new Vector2(1f, 1.5f);
                Set(go.AddComponent<GeneCradle>(), ("_id", d.Cradles[i]));
                // The jade grooves pulse over four frames (about one breath) and the pod lights the water around it.
                AddClip(go.AddComponent<Gene.Visuals.SpriteFlipbook>(), "Pulse", 4f, true, Enumerable.Range(0, 4).Select(f => Placeholder($"PH_Deco_Cradle_{f}")).ToArray());
                AddGlow(go.transform, Jade, 7f, 0.5f, 1.1f, 2.4f, 0f);
            }
            var caches = RoomGrid.Cells(g, 'D');
            for (var i = 0; i < caches.Count; i++)
            {
                var go = b.Instance(WorldPrefab("DnaCache"), "Props", Cell(caches[i]));
                go.name = "DnaCache_" + d.Caches[i];
                AddGlow(go.transform, Interactable, 3.5f, 0.35f, 0.8f, 1.8f, 0.4f);
                Set(go.GetComponent<DnaCache>(), ("_id", d.Caches[i]));
                b.Refs[d.Caches[i]] = go;
            }
            var shrines = RoomGrid.Cells(g, 'S');
            for (var i = 0; i < shrines.Count; i++)
                b.Instance(WorldPrefab(d.Shrines[i] == "Burrow" ? "AbilityShrine_Dig" : "AbilityShrine_Gills"), "Props", Cell(shrines[i])).name = "AbilityShrine_" + d.Shrines[i];

            var eaten = Enemies(b);
            if (b.Pass) Set(b.Pass.GetComponent<BackgroundPass>(), ("_eaten", eaten.ToArray<Object>()));
            var bosses = Bosses(b);
            Arena(b, bosses);
            Gates(b);

            foreach (var marker in d.Markers) b.Empty(marker, "Props", new Vector3(d.Width / 2f, d.Height / 2f, 0f));
            if (d.Dark) MakeDark(b, "DarkZone", true);
        }

        private static Vector3 Cell((int x, int y) c) => new(c.x + 0.5f, c.y + 0.5f, 0f);

        // Flocks scatter within 3 tiles of the cell (fixed seed per room); crawlers are lowered onto the first solid cell below.
        private static List<GameObject> Enemies(RoomBuild b)
        {
            var spawned = new List<GameObject>();
            var rng = new System.Random(b.Def.Id.Aggregate(17, (a, c) => a * 31 + c));
            var cells = RoomGrid.Cells(b.Grid, 'e');
            for (var i = 0; i < cells.Count; i++)
            {
                var (species, count) = RoomGrid.ParseEnemy(b.Def.Enemies[i]);
                for (var n = 0; n < count; n++)
                {
                    var angle = (float)rng.NextDouble() * 6.2832f;
                    var offset = count == 1 ? Vector2.zero : 3f * Mathf.Sqrt((float)rng.NextDouble()) * new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                    var go = b.Instance(SpeciesPrefab(species), "Enemies", Cell(cells[i]) + (Vector3)offset);
                    go.name = count == 1 ? species : $"{species}_{n}";
                    if (RoomGrid.Crawlers.Contains(species)) DropToFloor(b, go, cells[i]);
                    spawned.Add(go);
                }
            }
            return spawned.Where(go => go.name.StartsWith("Isoxys")).ToList();
        }

        private static void DropToFloor(RoomBuild b, GameObject go, (int x, int y) cell)
        {
            var floor = cell.y;
            while (floor >= 0 && RoomGrid.Solid.IndexOf(b.Grid[b.Def.Height - 1 - floor][cell.x]) < 0) floor--;
            var top = floor + 1f; // world y of the surface; -1 -> 0 when nothing is below
            var sprite = go.GetComponentInChildren<SpriteRenderer>();
            var lift = sprite ? top - sprite.bounds.min.y : top + 0.5f - go.transform.position.y;
            go.transform.position += Vector3.up * lift;
        }

        private static List<GameObject> Bosses(RoomBuild b)
        {
            var list = new List<GameObject>();
            var cells = RoomGrid.Cells(b.Grid, 'B');
            for (var i = 0; i < cells.Count; i++)
            {
                var go = b.Instance(BossPrefab(b.Def.Bosses[i]), "Enemies", Cell(cells[i]));
                go.name = b.Def.Bosses[i] + (b.Def.Bosses.Count(n => n == b.Def.Bosses[i]) > 1 ? "_" + i : "");
                list.Add(go);
            }
            var twins = list.Where(go => go.GetComponent<Amplectobelua>()).ToList();
            if (twins.Count == 2)
            {
                Set(twins[0].GetComponent<Amplectobelua>(), ("_partner", twins[1].GetComponent<Amplectobelua>()));
                Set(twins[1].GetComponent<Amplectobelua>(), ("_partner", twins[0].GetComponent<Amplectobelua>()));
            }
            var anomalocaris = list.Select(go => go.GetComponent<Anomalocaris>()).FirstOrDefault(a => a);
            if (anomalocaris)
            {
                var h = RoomGrid.Cells(b.Grid, 'h');
                var line = b.Empty("HypoxiaLine", "Props", new Vector3(b.Def.Width / 2f, h.Count == 0 ? 0f : h.Max(c => c.y) + 1f, 0f));
                Set(anomalocaris, ("_hypoxiaLine", line.transform), ("_darkness", MakeDark(b, "ArenaDarkness", false)));
            }
            return list;
        }

        private static GameObject MakeDark(RoomBuild b, string name, bool active)
        {
            var go = b.Empty(name, "Zones", new Vector3(b.Def.Width / 2f, b.Def.Height / 2f, 0f));
            var box = go.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(b.Def.Width, b.Def.Height);
            go.AddComponent<DarkZone>();
            go.SetActive(active);
            return go;
        }

        // The trigger stops 4 tiles short of every wall with a door, so the gates (3 tiles in) close behind a player who has walked through.
        private static void Arena(RoomBuild b, List<GameObject> bosses)
        {
            var a = b.Def.Arena;
            if (a == null) return;
            bool Has(char edge) => b.Def.Doors.Any(d => d.Edge == edge);
            var inset = RoomGrid.DoorDepth + 1;
            var x0 = Has('W') ? inset : 0;
            var y0 = Has('S') ? inset : 0;
            var rect = new GridRect(x0, y0, b.Def.Width - x0 - (Has('E') ? inset : 0), b.Def.Height - y0 - (Has('N') ? inset : 0));
            var go = b.Empty("BossArena_" + a.BossId, "Props", RoomBuild.Center(rect));
            var box = go.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(rect.W, rect.H);
            Set(go.AddComponent<BossArena>(), ("_bossId", a.BossId), ("_bosses", bosses.Select(x => x.GetComponent<Boss>()).Cast<Object>().ToArray()),
                ("_reward", a.Reward == null ? null : AbilityAsset(a.Reward)), ("_gates", b.ArenaGates.ToArray()), ("_endsChapter", a.EndsChapter));
        }

        private static void Gates(RoomBuild b)
        {
            foreach (var gate in b.Def.Gates)
            {
                var go = b.Empty("Gate_" + gate.Ability, "Props", Vector3.zero);
                Set(go.AddComponent<AbilityGate>(), ("_required", AbilityAsset(gate.Ability)), ("_blocker", gate.FakeWall ? b.FakeWalls : null),
                    ("_behind", gate.Behind.Select(id => b.Refs[id]).ToArray()));
            }
        }
    }
}
