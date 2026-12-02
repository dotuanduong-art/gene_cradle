using System.Linq;
using Gene.World;
using UnityEngine;
using static Gene.Editor.GrayboxAssets;

namespace Gene.Editor
{
    /// <summary>The non-creature legend characters: hazard zones, currents, platforms, blockers, plates and decor.</summary>
    internal static class RoomZones
    {
        private static readonly (char c, float angle)[] Currents = { ('>', 0f), ('<', 180f), ('^', 90f), ('v', 270f) };
        private static readonly Color Hypoxic = new(0x6E / 255f, 0x3B / 255f, 0x4E / 255f, 0.35f);

        public static void Build(RoomBuild b)
        {
            var g = b.Grid;
            var rules = WorldRulesAsset();

            foreach (var r in RoomGrid.Rects(g, 't')) b.Stretched(WorldPrefab("ToxicZone"), "Zones", r).name = "ToxicZone";
            foreach (var r in RoomGrid.Rects(g, 'h'))
                b.Block("HypoxicZone", "Zones", r, Hypoxic, -5, true, true).AddComponent<HypoxicZone>();
            foreach (var (c, angle) in Currents)
                foreach (var r in RoomGrid.Rects(g, c))
                {
                    var current = b.Block("WaterCurrent_" + c, "Zones", r, new Color(1f, 1f, 1f, 0.12f), -5, true, true, angle);
                    Set(current.AddComponent<WaterCurrent>(), ("_rules", rules));
                }
            foreach (var r in RoomGrid.Runs(g, 'm')) b.Stretched(WorldPrefab("CollapsingMat"), "Platforms", r).name = "CollapsingMat";

            PlacePass(b);
            PlaceMudslide(b);
            Blockers(b);
            foreach (var r in RoomGrid.Rects(g, '*')) b.Block("LightDecor", "Decor", r, new Color(1f, 1f, 0.85f, 0.18f), -8, false, false);
            foreach (var r in RoomGrid.Rects(g, '+')) b.Block("JadeDecor", "Decor", r, new Color(Jade.r, Jade.g, Jade.b, 0.6f), -8, false, false);
        }

        // One trigger over the bounding box of every b cell; the shadow is the Anomalocaris placeholder, black at 60%, double size.
        private static void PlacePass(RoomBuild b)
        {
            var cells = RoomGrid.Cells(b.Grid, 'b');
            if (cells.Count == 0) return;
            var box = Bounds(cells);
            var go = b.Instance(WorldPrefab("BackgroundPass"), "Zones", RoomBuild.Center(box));
            go.GetComponent<BoxCollider2D>().size = new Vector2(box.W, box.H);
            var shadow = go.transform.Find("Shadow");
            var sprite = shadow.GetComponent<SpriteRenderer>();
            sprite.sprite = Placeholder("PH_Anomalocaris_Shadow"); // 64 x 20 units, already water-dark; wider than the 40-unit screen
            sprite.color = new Color(1f, 1f, 1f, 0.8f); // the sprite already fades to dither at its rim; the rest lets the sun rays show through
            shadow.localScale = Vector3.one * 1.15f;
            b.Pass = go;
        }

        // Start trigger = the M rectangle; the wall starts 6 tiles outside the west edge and stops 6 tiles short of the east edge (direction (1,0)).
        private static void PlaceMudslide(RoomBuild b)
        {
            var cells = RoomGrid.Cells(b.Grid, 'M');
            if (cells.Count == 0) return;
            var box = Bounds(cells);
            var go = b.Instance(WorldPrefab("Mudslide"), "Zones", RoomBuild.Center(box));
            go.GetComponent<BoxCollider2D>().size = new Vector2(box.W, box.H);
            var wall = go.transform.Find("Wall");
            var wallBox = wall.GetComponent<BoxCollider2D>();
            wall.localScale = new Vector3(1f, b.Def.Height / wallBox.size.y, 1f);
            var origin = go.transform.position;
            wall.position = new Vector3(-6f, b.Def.Height / 2f, 0f);
            Set(go.GetComponent<Mudslide>(), ("_endX", b.Def.Width - 6f - origin.x));
        }

        // Fake walls, arena gates, shortcut doors, light doors and plates: separate objects so they can be switched off.
        private static void Blockers(RoomBuild b)
        {
            var g = b.Grid;
            var fake = RoomGrid.Rects(g, 'F');
            if (fake.Count > 0)
            {
                b.FakeWalls = b.Empty("FakeWalls", "Blockers", Vector3.zero);
                var tint = Color.Lerp(b.Rock, Interactable, 0.3f);
                for (var i = 0; i < fake.Count; i++)
                    b.Block("FakeWall_" + i, "Blockers", fake[i], tint, -8, true, false).transform.SetParent(b.FakeWalls.transform, true);
            }
            var gates = RoomGrid.Rects(g, 'G');
            for (var i = 0; i < gates.Count; i++)
                b.ArenaGates.Add(b.Block("ArenaGate_" + i, "Blockers", gates[i], new Color(Interactable.r, Interactable.g, Interactable.b, 0.7f), 2, true, false));

            foreach (var r in RoomGrid.Rects(g, 'X'))
                Set(b.Stretched(WorldPrefab("ShortcutDoor"), "Blockers", r).GetComponent<ShortcutDoor>(), ("_bossId", b.Def.ShortcutBoss));

            // Geometry: a plate trigger covers its whole P rectangle (the pit), not just the 1x0.25 sprite at the bottom: the lured jelly only
            // stops 1.5 tiles from the player and cannot be steered onto a sliver. The visual stays the small sprite at the bottom centre.
            var plates = RoomGrid.Rects(g, 'P').Select(r =>
            {
                var plate = b.Instance(WorldPrefab("LightPlate"), "Blockers", new Vector3(r.X + r.W / 2f, r.Y + 0.125f, 0f));
                var box = plate.GetComponent<BoxCollider2D>();
                box.size = new Vector2(r.W, r.H);
                box.offset = new Vector2(0f, r.H / 2f - 0.125f);
                return plate.GetComponent<LightPlate>();
            }).ToArray();
            foreach (var r in RoomGrid.Rects(g, 'L'))
                Set(b.Stretched(WorldPrefab("LightDoor"), "Blockers", r).GetComponent<LightDoor>(), ("_plates", (Object[])plates), ("_id", "light_" + b.Def.Id));
        }

        private static GridRect Bounds(System.Collections.Generic.List<(int x, int y)> cells)
        {
            var x0 = cells.Min(c => c.x);
            var y0 = cells.Min(c => c.y);
            return new GridRect(x0, y0, cells.Max(c => c.x) - x0 + 1, cells.Max(c => c.y) - y0 + 1);
        }
    }
}
