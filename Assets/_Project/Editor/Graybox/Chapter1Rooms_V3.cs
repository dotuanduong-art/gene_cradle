namespace Gene.Editor
{
    /// <summary>V3 Đồng Bằng Thảm Vi Khuẩn (LDD_Ch1 §6): open plain, collapsing mats, mudslide escape, buried cave, the structure under the mat. All doors of 01..04 share row offset 15.</summary>
    public static class Chapter1Rooms_V3
    {
        public static readonly RoomDef[] Rooms = { V3_01(), V3_02(), V3_03(), V3_04(), V3_05() };

        // Open plain: flat mat floor, rock mounds for cover, three Leanchoilia; cradle C6 west; an alcove in the north-east holds an Ottoia nest and a cache.
        private static RoomDef V3_01() => new("V3_01", 330, -175, new RoomCanvas(80, 23).Fill(1, 19, 78, 3, '~')
            .Fill(14, 14, 6, 5, '#').Fill(30, 12, 5, 7, '#').Fill(46, 15, 8, 4, '#').Fill(62, 11, 5, 8, '#')
            .Fill(60, 1, 17, 8, '#').Fill(62, 4, 13, 4, '.').Fill(60, 5, 2, 2, '.')
            .Fill(66, 7, 1, 1, 'e').Fill(69, 7, 1, 1, 'e').Fill(72, 7, 1, 1, 'e').Fill(74, 6, 1, 1, 'D')
            .Fill(56, 14, 1, 1, 'e').Fill(24, 16, 1, 1, 'e').Fill(40, 16, 1, 1, 'e')
            .Fill(4, 17, 1, 1, 'C')
            .Rows())
        {
            Doors = { new DoorDef("W1", 15, "V2_06", "E1"), new DoorDef("E1", 15, "V3_02", "W1") },
            Enemies = { "Ottoia", "Ottoia", "Ottoia", "Leanchoilia", "Leanchoilia", "Leanchoilia" },
            Caches = { "v3_dna_ottoia" },
            Cradles = { "C6" },
        };

        // Collapsing mats over an H2S pit: three mat bridges between rock islands, the pit (t) below.
        private static RoomDef V3_02() => new("V3_02", 410, -182, new RoomCanvas(60, 30).Ceiling(2, 5, 81)
            .Fill(14, 1, 3, 6, '#').Fill(30, 1, 3, 8, '#')
            .Fill(1, 19, 9, 10, '#').Fill(20, 19, 6, 10, '#').Fill(38, 19, 5, 10, '#').Fill(50, 19, 9, 10, '#')
            .Fill(10, 19, 10, 1, 'm').Fill(26, 19, 12, 1, 'm').Fill(43, 19, 7, 1, 'm')
            .Paint(10, 20, 40, 9, 't')
            .Rows())
        {
            Doors = { new DoorDef("W1", 15, "V3_01", "E1"), new DoorDef("E1", 15, "V3_03", "W1") },
        };

        // Mudslide escape: a long tunnel weaving between ceiling blocks and floor mounds; the start trigger (M) is near W1.
        private static RoomDef V3_03() => new("V3_03", 470, -182, Weave(new RoomCanvas(200, 30).Floor(2, 5, 91).Ceiling(2, 5, 92))
            .Paint(6, 11, 3, 10, 'M')
            .Rows())
        {
            Doors = { new DoorDef("W1", 15, "V3_02", "E1"), new DoorDef("E1", 15, "V3_04", "W1") },
        };

        private static RoomCanvas Weave(RoomCanvas c)
        {
            for (int i = 0, x = 24; x < 170; i++, x += 18)
            {
                c.Fill(x, 1, 4, 11 + 3 * (i % 2), '#');
                var top = 17 - 2 * (i % 3);
                c.Fill(x + 9, top, 5, 29 - top, '#');
            }
            return c;
        }

        // Buried: a cave sealed in mat on every side but W1; a Burrow shrine at the centre; dig down through the floor to reach the pocket at S1.
        private static RoomDef V3_04() => new("V3_04", 670, -182, new RoomCanvas(30, 30).Fill(1, 1, 28, 28, '~')
            .Fill(1, 15, 10, 3, '.').Fill(9, 10, 14, 12, '.').Fill(13, 26, 3, 3, '.')
            .Fill(15, 16, 1, 1, 'S')
            .Rows())
        {
            Doors = { new DoorDef("W1", 15, "V3_03", "E1"), new DoorDef("S1", 13, "V3_05", "N1") },
            Shrines = { "Burrow" },
            Gates = { GateDef.Needs("Burrow", "S1") },
        };

        // Under the mat: a mat ceiling with one hole under N1, a buried pentagon of jade decor, cradle C7 in its middle.
        // E1 sits at offset 24 (bottom-aligned with V4_01.W1 at offset 17, per Part 3).
        private static RoomDef V3_05() => new("V3_05", 665, -212, new RoomCanvas(40, 30).Floor(2, 4, 101).Ceiling(2, 4, 102)
            .Fill(1, 3, 38, 2, '~').Fill(18, 3, 3, 2, '.')
            .Fill(30, 12, 4, 12, '#').Fill(5, 1, 4, 8, '#')
            .Stamp(14, 10, "......+......", ".....+.+.....", "....+...+....", "...+.....+...", "...+.....+...", "....+++++....")
            .Fill(20, 13, 1, 1, 'C')
            .Rows())
        {
            Doors = { new DoorDef("N1", 18, "V3_04", "S1"), new DoorDef("E1", 24, "V4_01", "W1") },
            Cradles = { "C7" },
        };
    }
}
