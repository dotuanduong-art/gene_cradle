using System.Collections.Generic;

namespace Gene.Editor
{
    // ============================ FORMAT GUIDE (Chapter 1 graybox room data) ============================
    // A room is one RoomDef: a block of ASCII rows plus lists that say what the special characters mean.
    // Write rooms in a static class `public static class Chapter1Rooms_V2 { public static readonly RoomDef[] Rooms = { ... }; }`.
    // Any class named Chapter1Rooms_V* with that field is picked up automatically (see Chapter1Rooms.cs); nothing to register.
    //
    // GRID  One character = one tile = one unit. Row 0 is the TOP. The bottom-left tile is at (0,0); the Room trigger covers the whole grid.
    //   All rows must have the same length. RoomCanvas (RoomCanvas.cs) draws the border, uneven floor/ceiling and shapes for you.
    //   Id "V2_03" -> scene Room_V2_03.unity, region "v2". MapX/MapY = bottom-left of the room on the chapter map (units).
    //
    // LEGEND (cell characters)
    //   #  rock (collides)            . or space  open water          ~  microbial mat (diggable with Burrow)
    //   m  collapsing mat, one platform per horizontal run               t  H2S mud (hurts)        h  hypoxic water
    //   > < ^ v  strong current pushing that way (needs dash to cross)   F  fake wall (see Gates: Fake)
    //   C  gene cradle     D  DNA cache     S  ability shrine     e  enemy spawn     B  boss spawn     (list entries below, in READING ORDER:
    //                                                                                                   top row first, left to right)
    //   P  light plate     L  light door (blocks until every P in the room is lit)     X  shortcut door (opens when ShortcutBoss is beaten)
    //   G  arena gate (shut during the Arena fight)               b  background-pass trigger (bounding box of all b cells; the shadow eats the room's Isoxys)
    //   M  mudslide start trigger (one rectangle; the wall starts 6 tiles west of the room and stops 6 tiles short of the east edge)                 *  pale light decor      +  jade decor (no collision)
    //   An Arena trigger covers the room except 4 tiles inside every wall that has a door, so put G cells 3 tiles in (in a 3-wide corridor).
    //   Neighbouring cells of the same zone character (t h > < ^ v F G X L b M * +) are merged into rectangles, so draw them as blocks.
    //   C D S e B P are SINGLE cells and sit in open water; crawlers (Trilobite Hallucigenia Wiwaxia Ottoia Vauxia) drop to the floor below the cell.
    //
    // DOORS  new DoorDef("E1", offset, "V1_02", "W1")   id = edge letter (N S E W) + digit; target room id (no "Room_") and target door id.
    //   The opening is 3 tiles wide: for E/W doors it covers rows offset..offset+2 counted from the TOP; for N/S doors, columns offset..offset+2 from the LEFT.
    //   The builder carves rock out of the opening 3 tiles deep, so you may leave the border solid. Keep blockers (G, X, L, F) at depth 3 or more.
    //   Every door needs a twin in the target room on the opposite edge that points back (the data test checks this once both rooms exist).
    //
    // LISTS  (counts must equal the number of matching cells)
    //   Cradles  {"C1"}                       ids, one per C
    //   Caches   {"v1_dna_wall"}              DnaCache ids, one per D
    //   Shrines  {"Burrow"}                   ability names (Burrow, ExtendedGills have a shrine prefab), one per S
    //   Enemies  {"Marrella*8", "Trilobite"}  species (Marrella Isoxys Haikouichthys Leanchoilia Ctenophore Trilobite Hallucigenia Wiwaxia Ottoia Vauxia),
    //                                         optional *count = a flock scattered within 3 tiles of the cell; one entry per e
    //   Bosses   {"Hurdia"}                   Hurdia Opabinia Amplectobelua Anomalocaris, one per B (two Amplectobelua become each other's partner)
    //   Gates    GateDef.Needs("MyomereDash", "S1")  = obstacle needing that ability; the listed doors/cache ids are "behind" it (MapData reads this)
    //            GateDef.Fake("CompoundEye", "v1_dna_wall") = the F cells are removed once the ability is owned; behind = door/cache ids
    //   Arena    new ArenaDef("hurdia", "MyomereDash") (boss id, reward ability or null, endsChapter) - needs B cells; G cells are its gates
    //   Dark = true   whole room is a DarkZone          ShortcutBoss = "amplectobelua"   boss id that opens the X cells
    //   Markers  {"TODO_Something"}           empty GameObjects at the room centre
    //   Special: a room with an Anomalocaris B gets a HypoxiaLine at the top of the highest h cell and an inactive arena DarkZone.
    //
    // TINY EXAMPLE
    //   new RoomDef("V1_09", 100, 0, new RoomCanvas(12, 8).Floor(1, 2, 7).Paint(5, 3, 1, 1, 'C').Rows())
    //   { Doors = { new DoorDef("W1", 2, "V1_08", "E1") }, Cradles = { "C9" } }
    // ====================================================================================================

    public sealed class DoorDef
    {
        public readonly string Id;
        public readonly char Edge;
        public readonly int Offset;
        public readonly string TargetRoom, TargetDoor;

        public DoorDef(string id, int offset, string targetRoom, string targetDoor)
        {
            Id = id;
            Edge = id[0];
            Offset = offset;
            TargetRoom = targetRoom;
            TargetDoor = targetDoor;
        }
    }

    public sealed class GateDef
    {
        public string Ability;
        public bool FakeWall;
        public string[] Behind;

        public static GateDef Needs(string ability, params string[] behind) => new() { Ability = ability, Behind = behind };
        public static GateDef Fake(string ability, params string[] behind) => new() { Ability = ability, Behind = behind, FakeWall = true };
    }

    public sealed class ArenaDef
    {
        public readonly string BossId, Reward;
        public readonly bool EndsChapter;

        public ArenaDef(string bossId, string reward, bool endsChapter = false)
        {
            BossId = bossId;
            Reward = reward;
            EndsChapter = endsChapter;
        }
    }

    public sealed class RoomDef
    {
        public readonly string Id, Region;
        public readonly float MapX, MapY;
        public readonly string[] Rows;
        public bool Dark;
        public string ShortcutBoss;
        public ArenaDef Arena;
        public List<DoorDef> Doors = new();
        public List<string> Cradles = new(), Caches = new(), Shrines = new(), Enemies = new(), Bosses = new(), Markers = new();
        public List<GateDef> Gates = new();

        public RoomDef(string id, float mapX, float mapY, string[] rows)
        {
            Id = id;
            Region = "v" + id[1];
            MapX = mapX;
            MapY = mapY;
            Rows = rows;
        }

        public int Width => Rows[0].Length;
        public int Height => Rows.Length;
        public string Scene => "Room_" + Id;
    }
}
