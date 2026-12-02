namespace Gene.Editor
{
    /// <summary>V2 Rạn Archaeocyath (LDD_Ch1 §6): current gate, sponges, hypoxic pocket, fight room, big cradle, Opabinia, Rạn Tối.</summary>
    public static class Chapter1Rooms_V2
    {
        public static readonly RoomDef[] Rooms = { V2_01(), V2_02(), V2_S1(), V2_03(), V2_04(), V2_05(), V2_06() };

        // Current gate: a full-height band of current pushing west splits the shaft; S1 (bottom, east of the band) is only reachable by dashing through it.
        private static RoomDef V2_01() => new("V2_01", 290, -17, new RoomCanvas(40, 40).Floor(2, 3, 41)
            .Fill(5, 25, 3, 14, '#').Fill(8, 1, 3, 12, '#').Fill(24, 5, 3, 16, '#').Fill(31, 22, 3, 17, '#').Fill(22, 28, 6, 2, '#').Fill(30, 1, 4, 6, '#')
            .Paint(14, 1, 6, 38, '<')
            .Rows())
        {
            Doors = { new DoorDef("W1", 10, "V1_06", "E1"), new DoorDef("S1", 28, "V2_02", "N1") },
            Gates = { GateDef.Needs("MyomereDash", "S1") },
        };

        // Sponges: Vauxia on top of the reef columns, Hallucigenia on ledges, cradle C3 between them.
        private static RoomDef V2_02() => new("V2_02", 290, -62, new RoomCanvas(40, 45).Floor(2, 3, 42)
            .Fill(8, 20, 4, 24, '#').Fill(26, 14, 4, 30, '#').Fill(1, 30, 6, 2, '#').Fill(33, 26, 6, 2, '#').Fill(14, 34, 8, 2, '#')
            .Fill(27, 13, 1, 1, 'e').Fill(9, 19, 1, 1, 'e').Fill(35, 25, 1, 1, 'e').Fill(3, 29, 1, 1, 'e')
            .Fill(17, 32, 1, 1, 'C')
            .Rows())
        {
            Doors = { new DoorDef("N1", 28, "V2_01", "S1"), new DoorDef("S1", 31, "V2_03", "N1"), new DoorDef("E1", 18, "V2_S1", "W1") },
            Enemies = { "Vauxia", "Vauxia", "Hallucigenia", "Hallucigenia" },
            Cradles = { "C3" },
        };

        // Secret hypoxic pocket: almost all hypoxic water with rock baffles; the cache sits at the far end.
        private static RoomDef V2_S1() => new("V2_S1", 330, -50, new RoomCanvas(30, 23)
            .Fill(8, 1, 3, 10, '#').Fill(14, 1, 3, 12, '#').Fill(20, 10, 3, 12, '#').Fill(25, 1, 3, 8, '#')
            .Paint(1, 1, 28, 21, 'h')
            .Fill(27, 14, 1, 1, 'D')
            .Rows())
        {
            Doors = { new DoorDef("W1", 8, "V2_02", "E1") },
            Caches = { "v2_dna_hypoxic" },
            Gates = { GateDef.Needs("ExtendedGills", "v2_dna_hypoxic") },
        };

        // Fight room: Wiwaxia and two Leanchoilia at once; a side alcove (west) with a wild Haikouichthys school guards a cache.
        private static RoomDef V2_03() => new("V2_03", 290, -85, new RoomCanvas(40, 23).Floor(2, 4, 43)
            .Fill(1, 13, 9, 8, '#').Fill(2, 15, 8, 4, '.').Fill(15, 14, 3, 8, '#').Fill(27, 12, 6, 2, '#')
            .Fill(18, 8, 1, 1, 'e').Fill(30, 10, 1, 1, 'e').Fill(6, 16, 1, 1, 'e').Fill(24, 17, 1, 1, 'e')
            .Fill(3, 17, 1, 1, 'D')
            .Rows())
        {
            Doors = { new DoorDef("N1", 31, "V2_02", "S1"), new DoorDef("E1", 10, "V2_04", "W1") },
            Enemies = { "Leanchoilia", "Leanchoilia", "Haikouichthys*6", "Wiwaxia" },
            Caches = { "v2_dna_school" },
        };

        // Big cradle room: calm, light decor around cradle C4.
        private static RoomDef V2_04() => new("V2_04", 330, -85, new RoomCanvas(40, 23).Floor(2, 3, 61)
            .Fill(8, 1, 2, 8, '#').Fill(30, 14, 2, 8, '#').Fill(14, 16, 4, 6, '#')
            .Paint(16, 7, 9, 7, '*').Fill(20, 10, 1, 1, 'C')
            .Rows())
        {
            Doors = { new DoorDef("W1", 10, "V2_03", "E1"), new DoorDef("S1", 18, "V2_05", "N1") },
            Cradles = { "C4" },
        };

        // Elite Opabinia: both doors lead through a short corridor closed by a gate (G) 3 tiles in.
        private static RoomDef V2_05() => new("V2_05", 330, -115, new RoomCanvas(40, 30)
            .Fill(14, 1, 4, 5, '#').Fill(21, 1, 4, 5, '#').Fill(14, 24, 4, 5, '#').Fill(21, 24, 4, 5, '#')
            .Fill(8, 10, 3, 10, '#').Fill(29, 8, 3, 10, '#')
            .Fill(18, 3, 3, 1, 'G').Fill(18, 26, 3, 1, 'G')
            .Fill(20, 14, 1, 1, 'B')
            .Rows())
        {
            Doors = { new DoorDef("N1", 18, "V2_04", "S1"), new DoorDef("S1", 18, "V2_06", "N2") },
            Bosses = { "Opabinia" },
            Arena = new ArenaDef("opabinia", "CompoundEye"),
        };

        // Rạn Tối: dark room, 2 Ctenophores, a pair of Amplectobelua; the shortcut door N1 (X) opens when they fall; cradle C5 in the exit corridor.
        private static RoomDef V2_06() => new("V2_06", 280, -145, new RoomCanvas(50, 30).Floor(2, 3, 71)
            .Fill(8, 14, 3, 14, '#').Fill(22, 16, 3, 12, '#').Fill(30, 1, 3, 10, '#')
            .Fill(16, 1, 4, 5, '#').Fill(23, 1, 4, 5, '#').Fill(36, 1, 4, 5, '#').Fill(43, 1, 4, 5, '#')
            .Fill(43, 15, 4, 5, '#').Fill(43, 23, 4, 5, '#')
            .Fill(20, 3, 3, 1, 'X').Fill(40, 3, 3, 1, 'G').Fill(46, 20, 1, 3, 'G')
            .Fill(10, 8, 1, 1, 'e').Fill(38, 20, 1, 1, 'e')
            .Fill(15, 12, 1, 1, 'B').Fill(36, 10, 1, 1, 'B')
            .Fill(47, 21, 1, 1, 'C')
            .Rows())
        {
            Dark = true,
            ShortcutBoss = "amplectobelua",
            Doors = { new DoorDef("N1", 20, "V1_01", "S1"), new DoorDef("N2", 40, "V2_05", "S1"), new DoorDef("E1", 20, "V3_01", "W1") },
            Enemies = { "Ctenophore", "Ctenophore" },
            Bosses = { "Amplectobelua", "Amplectobelua" },
            Cradles = { "C5" },
            Arena = new ArenaDef("amplectobelua", null),
        };
    }
}
