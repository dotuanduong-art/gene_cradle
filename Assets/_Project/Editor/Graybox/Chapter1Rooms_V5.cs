using System;

namespace Gene.Editor
{
    /// <summary>V5 Vực Thiếu Oxy (LDD_Ch1 §6-§7): descent through hypoxic water, cradle C9, the Anomalocaris pit.</summary>
    public static class Chapter1Rooms_V5
    {
        public static readonly RoomDef[] Rooms = { V5_01(), V5_02(), V5_03() };

        // Descent: all hypoxic except three air pockets under the ledges (breath lasts ~6 s, pockets are about 20 tiles apart).
        private static RoomDef V5_01() => new("V5_01", 995, -249, new RoomCanvas(30, 60).Floor(1, 3, 51)
            .Fill(1, 24, 19, 2, '#').Fill(10, 38, 19, 2, '#').Fill(1, 50, 19, 2, '#')
            .Paint(1, 1, 28, 58, 'h')
            .Fill(1, 26, 7, 3, '.').Fill(21, 40, 7, 3, '.').Fill(1, 52, 7, 3, '.')
            .Rows())
        {
            Doors = { new DoorDef("W1", 17, "V4_05", "E1"), new DoorDef("S1", 13, "V5_02", "N1") },
            Gates = { GateDef.Needs("ExtendedGills", "S1") },
            Markers = { "TODO_DriftingCarcasses" },
        };

        // Cradle C9 right before the arena; the top is still hypoxic so the player arrives short of breath.
        private static RoomDef V5_02() => new("V5_02", 995, -272, new RoomCanvas(30, 23).Floor(1, 3, 53).Ceiling(1, 2, 54)
            .Paint(1, 1, 28, 6, 'h')
            .Fill(12, 12, 6, 2, '#')
            .Fill(7, 18, 1, 1, 'C')
            .Paint(18, 17, 3, 1, '*').Paint(22, 16, 3, 1, '*')
            .Rows())
        {
            Doors = { new DoorDef("N1", 13, "V5_01", "S1"), new DoorDef("E1", 17, "V5_03", "W1") },
            Cradles = { "C9" },
        };

        // Anomalocaris pit: ellipse 72x40, bright water above row 24, hypoxic below, mat floor (diggable), ledges to hide behind. Gate G 3 tiles inside the W1 corridor.
        private static RoomDef V5_03() => new("V5_03", 1025, -294, Pit().Fill(1, 17, 5, 3, '.').Fill(3, 17, 1, 3, 'G')
            .Fill(20, 28, 6, 2, '#').Fill(54, 28, 6, 2, '#').Fill(36, 33, 8, 2, '#')
            .Paint(1, 24, 78, 20, 'h')
            .Fill(40, 10, 1, 1, 'B')
            .Rows())
        {
            Doors = { new DoorDef("W1", 17, "V5_02", "E1") },
            Bosses = { "Anomalocaris" },
            Arena = new ArenaDef("anomalocaris", null, true),
        };

        private static RoomCanvas Pit()
        {
            const double cx = 40, cy = 22, rx = 36, ry = 20;
            var c = new RoomCanvas(80, 45).Fill(1, 1, 78, 43, '#');
            int Half(int row) => (int)(rx * Math.Sqrt(Math.Max(0, 1 - Math.Pow((row + 0.5 - cy) / ry, 2))));
            for (var r = 1; r < 44; r++)
            {
                var hw = Half(r);
                if (hw > 0) c.Fill((int)cx - hw, r, 2 * hw, 1, '.');
            }
            for (var x = 4; x < 76; x++) // mat floor: the two lowest open cells of every column
            {
                var bottom = 0;
                for (var r = 1; r < 44; r++) if (Math.Abs(x + 0.5 - cx) < Half(r)) bottom = r;
                if (bottom > 1) c.Fill(x, bottom - 1, 1, 2, '~');
            }
            return c;
        }
    }
}
