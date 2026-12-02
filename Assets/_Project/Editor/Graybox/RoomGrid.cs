using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Gene.Editor
{
    /// <summary>Rectangle of cells, (X,Y) = bottom-left cell, Y counted UP from the bottom row (world units).</summary>
    public readonly struct GridRect
    {
        public readonly int X, Y, W, H;

        public GridRect(int x, int y, int w, int h) { X = x; Y = y; W = w; H = h; }
    }

    /// <summary>Reading the ASCII of a RoomDef: carving doors, merging zones, listing cells, and checking the whole definition. Pure C#, no Unity.</summary>
    public static class RoomGrid
    {
        public const int DoorWidth = 3, DoorDepth = 3;
        public const string Legend = "#. ~mth><^vCDSeBFPLXGbM*+";
        public const string Solid = "#~mFLXG";
        public static readonly string[] Species = { "Marrella", "Isoxys", "Haikouichthys", "Leanchoilia", "Ctenophore", "Trilobite", "Hallucigenia", "Wiwaxia", "Ottoia", "Vauxia" };
        public static readonly string[] Crawlers = { "Trilobite", "Hallucigenia", "Wiwaxia", "Ottoia", "Vauxia" };
        public static readonly string[] BossNames = { "Hurdia", "Opabinia", "Amplectobelua", "Anomalocaris" };
        public static readonly string[] Abilities = { "MyomereDash", "CompoundEye", "Burrow", "ExtendedGills" };
        public static readonly string[] ShrineAbilities = { "Burrow", "ExtendedGills" }; // the shrine prefabs that exist

        /// <summary>Copy of the rows with every door opening carved out of rock.</summary>
        public static char[][] Carved(RoomDef d)
        {
            var g = d.Rows.Select(r => r.ToCharArray()).ToArray();
            foreach (var door in d.Doors)
            {
                var r = Opening(d, door, DoorDepth);
                for (var y = r.Y; y < r.Y + r.H; y++)
                    for (var x = r.X; x < r.X + r.W; x++)
                        if (g[d.Height - 1 - y][x] == '#') g[d.Height - 1 - y][x] = '.';
            }
            return g;
        }

        /// <summary>The door's cells <paramref name="depth"/> tiles in from the edge (depth 1 = the trigger row).</summary>
        public static GridRect Opening(RoomDef d, DoorDef door, int depth)
        {
            switch (door.Edge)
            {
                case 'E': return new GridRect(d.Width - depth, d.Height - door.Offset - DoorWidth, depth, DoorWidth);
                case 'W': return new GridRect(0, d.Height - door.Offset - DoorWidth, depth, DoorWidth);
                case 'N': return new GridRect(door.Offset, d.Height - depth, DoorWidth, depth);
                default: return new GridRect(door.Offset, 0, DoorWidth, depth);
            }
        }

        /// <summary>Unit vector from the door into the room.</summary>
        public static (int x, int y) Inward(char edge) => edge switch { 'E' => (-1, 0), 'W' => (1, 0), 'N' => (0, -1), _ => (0, 1) };

        /// <summary>Cells holding <paramref name="c"/>, in reading order (top row first, left to right); y counts up.</summary>
        public static List<(int x, int y)> Cells(char[][] g, char c)
        {
            var list = new List<(int, int)>();
            for (var r = 0; r < g.Length; r++)
                for (var x = 0; x < g[r].Length; x++)
                    if (g[r][x] == c) list.Add((x, g.Length - 1 - r));
            return list;
        }

        /// <summary>Row-wise runs of <paramref name="c"/> (one cell tall).</summary>
        public static List<GridRect> Runs(char[][] g, char c) => Merge(g, c, false);

        /// <summary>Runs merged downwards into as few rectangles as possible.</summary>
        public static List<GridRect> Rects(char[][] g, char c) => Merge(g, c, true);

        private static List<GridRect> Merge(char[][] g, char c, bool vertical)
        {
            var done = new List<(int x, int w, int top, int bottom)>();
            var open = new List<(int x, int w, int top, int bottom)>();
            for (var r = 0; r < g.Length; r++)
            {
                var next = new List<(int x, int w, int top, int bottom)>();
                for (var x = 0; x < g[r].Length; x++)
                {
                    if (g[r][x] != c) continue;
                    var start = x;
                    while (x + 1 < g[r].Length && g[r][x + 1] == c) x++;
                    var width = x - start + 1;
                    var row = r;
                    var i = vertical ? open.FindIndex(o => o.x == start && o.w == width && o.bottom == row - 1) : -1;
                    if (i >= 0) { next.Add((start, width, open[i].top, r)); open.RemoveAt(i); }
                    else next.Add((start, width, r, r));
                }
                done.AddRange(open);
                open = next;
            }
            done.AddRange(open);
            return done.OrderBy(o => o.top).ThenBy(o => o.x).Select(o => new GridRect(o.x, g.Length - 1 - o.bottom, o.w, o.bottom - o.top + 1)).ToList();
        }

        public static (string name, int count) ParseEnemy(string spec)
        {
            var parts = spec.Split('*');
            return (parts[0], parts.Length > 1 ? int.Parse(parts[1]) : 1);
        }

        /// <summary>Everything wrong with <paramref name="d"/>, as readable lines. <paramref name="all"/> = every defined room, for door pairs.</summary>
        public static List<string> Validate(RoomDef d, IReadOnlyCollection<RoomDef> all)
        {
            var errors = new List<string>();
            void Err(string m) => errors.Add($"{d.Id}: {m}");
            if (!Regex.IsMatch(d.Id, "^V[1-5]_[0-9A-Z]{2}$")) Err("id must look like V1_01 or V2_S1");
            if (d.Rows.Length == 0 || d.Rows.Any(r => r.Length != d.Rows[0].Length)) { Err("rows are empty or have different lengths"); return errors; }
            foreach (var ch in d.Rows.SelectMany(r => r).Distinct().Where(ch => Legend.IndexOf(ch) < 0)) Err($"unknown character '{ch}'");
            var g = Carved(d);
            ValidateDoors(d, all, g, Err);
            ValidateLists(d, g, Err);
            return errors;
        }

        private static void ValidateDoors(RoomDef d, IReadOnlyCollection<RoomDef> all, char[][] g, Action<string> err)
        {
            foreach (var door in d.Doors)
            {
                if (door.Id.Length != 2 || "NSEW".IndexOf(door.Edge) < 0 || !char.IsDigit(door.Id[1])) { err($"door {door.Id}: id must be an edge letter plus a digit"); continue; }
                if (d.Doors.Count(o => o.Id == door.Id) > 1) err($"door {door.Id} is defined twice");
                var along = door.Edge is 'E' or 'W' ? d.Height : d.Width;
                if (door.Offset < 1 || door.Offset + DoorWidth > along - 1) err($"door {door.Id}: opening leaves the {along}-tile edge");
                else
                {
                    var o = Opening(d, door, DoorDepth);
                    for (var y = o.Y; y < o.Y + o.H; y++)
                        for (var x = o.X; x < o.X + o.W; x++)
                            if (Solid.IndexOf(g[d.Height - 1 - y][x]) >= 0) err($"door {door.Id}: '{g[d.Height - 1 - y][x]}' blocks the opening at ({x},{y})");
                }
                var target = all.FirstOrDefault(r => r.Id == door.TargetRoom);
                if (target == null) continue; // that room is built by another part
                var back = target.Doors.FirstOrDefault(o => o.Id == door.TargetDoor);
                if (back == null) err($"door {door.Id}: {door.TargetRoom} has no door {door.TargetDoor}");
                else if (back.TargetRoom != d.Id || back.TargetDoor != door.Id) err($"door {door.Id}: {door.TargetRoom}/{door.TargetDoor} does not point back");
                else if ("SNWE"["NSEW".IndexOf(door.Edge)] != back.Edge)
                    err($"door {door.Id}: {door.TargetDoor} must be on the opposite edge");
            }
        }

        private static void ValidateLists(RoomDef d, char[][] g, Action<string> err)
        {
            void Count(char c, int listed, string list)
            {
                var n = Cells(g, c).Count;
                if (n != listed) err($"{n} '{c}' cells but {listed} {list}");
            }
            Count('C', d.Cradles.Count, "Cradles");
            Count('D', d.Caches.Count, "Caches");
            Count('S', d.Shrines.Count, "Shrines");
            Count('e', d.Enemies.Count, "Enemies");
            Count('B', d.Bosses.Count, "Bosses");
            foreach (var c in d.Cradles.Where(c => !Regex.IsMatch(c, "^C[1-9]$"))) err($"cradle id '{c}' must be C1..C9");
            foreach (var s in d.Shrines.Where(s => !ShrineAbilities.Contains(s))) err($"no shrine prefab for '{s}'");
            foreach (var e in d.Enemies.Select(ParseEnemy).Where(e => !Species.Contains(e.name) || e.count < 1)) err($"bad enemy '{e.name}*{e.count}'");
            foreach (var b in d.Bosses.Where(b => !BossNames.Contains(b))) err($"unknown boss '{b}'");
            foreach (var gate in d.Gates)
            {
                if (!Abilities.Contains(gate.Ability)) err($"gate: unknown ability '{gate.Ability}'");
                foreach (var b in gate.Behind.Where(b => d.Doors.All(o => o.Id != b) && !d.Caches.Contains(b))) err($"gate {gate.Ability}: '{b}' is neither a door nor a cache of this room");
            }
            if (d.Arena != null && d.Arena.Reward != null && !Abilities.Contains(d.Arena.Reward)) err($"arena reward '{d.Arena.Reward}' unknown");
            if (d.Arena != null && d.Bosses.Count == 0) err("Arena needs bosses");
            if (Cells(g, 'F').Count > 0 && !d.Gates.Any(x => x.FakeWall)) err("F cells need a GateDef.Fake");
            if (d.Gates.Any(x => x.FakeWall) && Cells(g, 'F').Count == 0) err("GateDef.Fake needs F cells");
            if (Cells(g, 'G').Count > 0 && d.Arena == null) err("G cells need an Arena");
            if (Cells(g, 'X').Count > 0 && d.ShortcutBoss == null) err("X cells need ShortcutBoss");
            if (Cells(g, 'L').Count > 0 && Cells(g, 'P').Count == 0) err("L cells need at least one P plate");
            if (Rects(g, 'M').Count > 1) err("M must be a single rectangle");
        }
    }
}
