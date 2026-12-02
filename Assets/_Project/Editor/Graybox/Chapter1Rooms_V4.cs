namespace Gene.Editor
{
    /// <summary>V4 Phế Tích Ngũ Giác (LDD_Ch1 §6): hatchery, faulty copies, light puzzle, gene memory relief, oxygen race. Every door sits on rows/columns 17..19 so the rooms line up on the map.</summary>
    public static class Chapter1Rooms_V4
    {
        private static readonly string[] Pentagon = { "...+...", "..+.+..", ".+...+.", ".+...+.", "..+++.." };
        private static readonly string[] Creature = { ".+++.", "+.+.+", ".+++." };

        public static readonly RoomDef[] Rooms = { V4_01(), V4_02(), V4_03(), V4_04(), V4_05() };

        // Incubation hall: cradle C8 and a row of ten broken cradles (jade decor, no component) between colonnade pillars.
        private static RoomDef V4_01() => new("V4_01", 705, -212, Props(new RoomCanvas(50, 23).Floor(1, 2, 41).Ceiling(1, 2, 44)
            .Fill(12, 1, 2, 6, '#').Fill(24, 1, 2, 6, '#').Fill(36, 1, 2, 6, '#')
            .Fill(6, 19, 1, 1, 'C')).Rows())
        {
            Doors = { new DoorDef("W1", 17, "V3_05", "E1"), new DoorDef("E1", 17, "V4_02", "W1") },
            Cradles = { "C8" },
        };

        private static RoomCanvas Props(RoomCanvas c)
        {
            for (var x = 14; x < 44; x += 3) c.Paint(x, 18, 1, 4, '+');
            return c;
        }

        // Faulty copies: stand-ins until the pentaradial variants exist; pillars give the machine-like patrol some corners.
        private static RoomDef V4_02() => new("V4_02", 755, -212, new RoomCanvas(40, 23).Floor(1, 2, 42).Ceiling(1, 2, 43)
            .Fill(10, 1, 3, 10, '#').Fill(20, 9, 3, 12, '#').Fill(30, 1, 3, 9, '#')
            .Fill(26, 8, 1, 1, 'e').Fill(14, 12, 1, 1, 'e').Fill(7, 18, 1, 1, 'e').Fill(35, 18, 1, 1, 'e')
            .Stamp(15, 3, "..+..", ".+.+.", ".+++.")
            .Rows())
        {
            Doors = { new DoorDef("W1", 17, "V4_01", "E1"), new DoorDef("E1", 17, "V4_03", "W1") },
            Enemies = { "Leanchoilia", "Leanchoilia", "Trilobite", "Trilobite" },
            Markers = { "TODO_PentaradialVariants" },
        };

        // Light puzzle: dark room; the Ctenophore at the west must be led down into the plate pit (the whole 5x2 pit is the plate), which lights the door (L) in the east corridor.
        private static RoomDef V4_03() => new("V4_03", 795, -219, new RoomCanvas(40, 30).Floor(2, 3, 7).Ceiling(1, 3, 8)
            .Fill(8, 1, 3, 9, '#').Fill(20, 12, 3, 10, '#').Fill(26, 1, 3, 7, '#')
            .Fill(34, 14, 5, 3, '#').Fill(34, 20, 5, 3, '#')
            .Fill(12, 27, 5, 2, '.').Fill(12, 27, 5, 2, 'P')
            .Fill(36, 17, 1, 3, 'L')
            .Fill(5, 12, 1, 1, 'e')
            .Rows())
        {
            Doors = { new DoorDef("W1", 17, "V4_02", "E1"), new DoorDef("E1", 17, "V4_04", "W1") },
            Enemies = { "Ctenophore" },
            Dark = true,
        };

        // Gene memory: a relief of jade pentagons above a row of creature shapes (decor only, no text).
        private static RoomDef V4_04() => new("V4_04", 835, -212, new RoomCanvas(40, 23).Floor(1, 2, 45).Ceiling(1, 2, 46)
            .Stamp(6, 3, Pentagon).Stamp(14, 3, Pentagon).Stamp(22, 3, Pentagon).Stamp(30, 3, Pentagon)
            .Stamp(8, 11, Creature).Stamp(16, 10, Creature).Stamp(24, 11, Creature).Stamp(32, 10, Creature)
            .Fill(7, 15, 26, 1, '+')
            .Rows())
        {
            Doors = { new DoorDef("W1", 17, "V4_03", "E1"), new DoorDef("E1", 17, "V4_05", "W1") },
        };

        // Oxygen race: three hypoxic bands 24 tiles wide (breath lasts ~36 tiles) separated by air; ceiling niches hold small bubbles.
        private static RoomDef V4_05() => new("V4_05", 875, -219, new RoomCanvas(120, 30).Floor(2, 4, 61).Ceiling(2, 4, 62)
            .Fill(14, 22, 3, 8, '#').Fill(22, 1, 3, 10, '#').Fill(48, 22, 3, 8, '#').Fill(56, 1, 3, 10, '#').Fill(84, 22, 3, 8, '#').Fill(92, 1, 3, 10, '#')
            .Paint(5, 1, 24, 28, 'h').Paint(41, 1, 24, 28, 'h').Paint(77, 1, 24, 28, 'h')
            .Fill(8, 1, 4, 4, '.').Fill(44, 1, 4, 4, '.').Fill(80, 1, 4, 4, '.')
            .Fill(110, 24, 1, 1, 'S')
            .Rows())
        {
            Doors = { new DoorDef("W1", 17, "V4_04", "E1"), new DoorDef("E1", 17, "V5_01", "W1") },
            Shrines = { "ExtendedGills" },
            Gates = { GateDef.Needs("ExtendedGills", "E1") },
        };
    }
}
