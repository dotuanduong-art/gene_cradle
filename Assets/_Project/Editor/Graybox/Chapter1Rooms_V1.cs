namespace Gene.Editor
{
    /// <summary>V1 Thềm Nông (LDD_Ch1 §6): wake up, first meal, the shadow, pogo lesson, ambush, Hurdia. Doors of rooms 01..06 share row offset 10 so they line up on the map.</summary>
    public static class Chapter1Rooms_V1
    {
        public static readonly RoomDef[] Rooms = { V1_01(), V1_02(), V1_03(), V1_04(), V1_05(), V1_06() };

        // Wake-up: cradle C1 under an overhang, a pale light path east, a trench in the floor leading to S1 (the shortcut from Rạn Tối).
        private static RoomDef V1_01() => new("V1_01", 0, 0, new RoomCanvas(40, 23).Floor(2, 5, 11).Ceiling(1, 4, 12)
            .Fill(1, 7, 8, 2, '#').Fill(14, 1, 3, 6, '#').Fill(26, 14, 3, 7, '#').Fill(31, 1, 2, 4, '#')
            .Fill(18, 15, 7, 7, '.')
            .Fill(4, 12, 1, 1, 'C')
            .Paint(9, 11, 3, 1, '*').Paint(14, 12, 3, 1, '*').Paint(19, 11, 3, 1, '*').Paint(24, 10, 3, 1, '*').Paint(29, 10, 3, 1, '*').Paint(34, 11, 3, 1, '*')
            .Rows())
        {
            Doors = { new DoorDef("E1", 10, "V1_02", "W1"), new DoorDef("S1", 20, "V2_06", "N1") },
            Cradles = { "C1" },
        };

        // First meal: a Marrella school under a rock slab; fake wall F hides a pocket with a DNA cache.
        private static RoomDef V1_02() => new("V1_02", 40, 0, new RoomCanvas(60, 23).Floor(2, 5, 21).Ceiling(1, 4, 22)
            .Fill(18, 12, 3, 9, '#').Fill(40, 11, 2, 10, '#').Fill(33, 9, 9, 2, '#').Fill(8, 1, 3, 5, '#')
            .Fill(46, 14, 14, 8, '#').Fill(46, 16, 3, 3, '.').Fill(49, 16, 1, 3, 'F').Fill(50, 16, 5, 3, '.').Fill(52, 17, 1, 1, 'D')
            .Fill(28, 7, 1, 1, 'e')
            .Rows())
        {
            Doors = { new DoorDef("W1", 10, "V1_01", "E1"), new DoorDef("E1", 10, "V1_03", "W1") },
            Enemies = { "Marrella*8" },
            Caches = { "v1_dna_wall" },
            Gates = { GateDef.Fake("CompoundEye", "v1_dna_wall") },
        };

        // The shadow: a tall room of open water, an Isoxys school, and the pass trigger across the middle where the shadow swims through the background.
        private static RoomDef V1_03() => new("V1_03", 100, -7, new RoomCanvas(60, 30).Floor(3, 7, 31).Ceiling(2, 5, 32)
            .Fill(12, 19, 3, 9, '#').Fill(44, 16, 3, 12, '#').Fill(46, 16, 8, 2, '#').Fill(30, 1, 3, 8, '#').Fill(5, 1, 6, 4, '#')
            .Fill(14, 14, 1, 1, 'e')
            .Paint(24, 1, 12, 28, 'b')
            .Rows())
        {
            Doors = { new DoorDef("W1", 10, "V1_02", "E1"), new DoorDef("E1", 10, "V1_04", "W1") },
            Enemies = { "Isoxys*10" },
        };

        // Pogo lesson: a tunnel 4 tiles high with three trilobites on the floor; a mat patch in the tunnel floor hides a pocket with a cache.
        private static RoomDef V1_04() => new("V1_04", 160, 0, new RoomCanvas(40, 23).Fill(1, 1, 38, 21, '#')
            .Fill(1, 3, 6, 17, '.').Fill(33, 3, 6, 17, '.').Fill(7, 9, 26, 4, '.')
            .Fill(1, 3, 2, 3, '#').Fill(4, 3, 2, 4, '#').Fill(1, 17, 3, 3, '#').Fill(5, 15, 2, 5, '#').Fill(36, 3, 3, 3, '#').Fill(34, 3, 2, 4, '#').Fill(35, 16, 3, 4, '#')
            .Fill(11, 12, 1, 1, 'e').Fill(15, 12, 1, 1, 'e').Fill(29, 12, 1, 1, 'e')
            .Fill(20, 13, 4, 2, '~').Fill(20, 15, 4, 3, '.').Fill(21, 16, 1, 1, 'D')
            .Rows())
        {
            Doors = { new DoorDef("W1", 10, "V1_03", "E1"), new DoorDef("E1", 10, "V1_05", "W1") },
            Enemies = { "Trilobite", "Trilobite", "Trilobite" },
            Caches = { "v1_dna_mat" },
            Gates = { GateDef.Needs("Burrow", "v1_dna_mat") },
        };

        // Ambush: a flat mud (mat) stretch with two Ottoia, rock pillars and a slab; cradle C2 at the east end.
        private static RoomDef V1_05() => new("V1_05", 200, 0, new RoomCanvas(50, 23).Floor(2, 4, 51).Ceiling(1, 3, 52)
            .Fill(8, 18, 30, 3, '#').Fill(8, 17, 30, 1, '~')
            .Fill(14, 8, 3, 9, '#').Fill(30, 4, 8, 2, '#').Fill(36, 6, 2, 4, '#').Fill(22, 1, 4, 5, '#')
            .Fill(18, 16, 1, 1, 'e').Fill(28, 16, 1, 1, 'e')
            .Fill(45, 15, 1, 1, 'C')
            .Rows())
        {
            Doors = { new DoorDef("W1", 10, "V1_04", "E1"), new DoorDef("E1", 10, "V1_06", "W1") },
            Enemies = { "Ottoia", "Ottoia" },
            Cradles = { "C2" },
        };

        // Mini-boss Hurdia: flat floor, both doors lead through a short corridor closed by a gate (G) 3 tiles in.
        private static RoomDef V1_06() => new("V1_06", 250, 0, new RoomCanvas(40, 23).Floor(2, 2, 0)
            .Fill(1, 1, 4, 9, '#').Fill(1, 13, 4, 8, '#').Fill(35, 1, 4, 9, '#').Fill(35, 13, 4, 8, '#')
            .Fill(3, 10, 1, 3, 'G').Fill(36, 10, 1, 3, 'G')
            .Fill(20, 12, 1, 1, 'B')
            .Rows())
        {
            Doors = { new DoorDef("W1", 10, "V1_05", "E1"), new DoorDef("E1", 10, "V2_01", "W1") },
            Bosses = { "Hurdia" },
            Arena = new ArenaDef("hurdia", "MyomereDash"),
        };
    }
}
