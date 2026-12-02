using System.Collections.Generic;
using System.IO;
using System.Linq;
using Gene.Core;
using Gene.Enemies;
using Gene.Evolution;
using Gene.UI;
using Gene.World;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Gene.Tests.EditMode
{
    // UI-3: pure rules of the map, the bestiary and the evolution menu, plus the completeness of their strings.
    public class UiMapMenuTests
    {
        private static RoomInfo Room(string id, params string[] doorsTo) => new()
        {
            Id = id,
            Region = "v1",
            Doors = doorsTo.Select(t => new DoorInfo { Id = "to_" + t, TargetRoom = t }).ToList(),
        };

        // ---- map visibility ----

        [Test]
        public void MapVisibility_ExploredFull_NeighbourThroughDoorOutlined_RestHidden()
        {
            var rooms = new List<RoomInfo> { Room("A", "B"), Room("B", "A", "C"), Room("C", "B"), Room("D") };
            var vis = MapVisibility.Compute(rooms, new[] { "A" });
            Assert.AreEqual(RoomVisibility.Explored, vis["A"]);
            Assert.AreEqual(RoomVisibility.Outline, vis["B"]);
            Assert.AreEqual(RoomVisibility.Hidden, vis["C"]);
            Assert.AreEqual(RoomVisibility.Hidden, vis["D"]);

            vis = MapVisibility.Compute(rooms, new[] { "A", "B" });
            Assert.AreEqual(RoomVisibility.Explored, vis["B"], "an explored room stays fully drawn");
            Assert.AreEqual(RoomVisibility.Outline, vis["C"]);
        }

        [Test]
        public void MapVisibility_NothingExplored_AllHidden()
        {
            var vis = MapVisibility.Compute(new List<RoomInfo> { Room("A", "B"), Room("B", "A") }, new string[0]);
            Assert.IsTrue(vis.Values.All(v => v == RoomVisibility.Hidden));
        }

        [Test]
        public void RealMap_EveryRegionHasAName_InBothLanguages()
        {
            var map = AssetDatabase.LoadAssetAtPath<MapData>("Assets/_Project/Data/World/Map_Ch1.asset");
            Assert.IsNotNull(map);
            var table = Strings();
            foreach (var region in map.Rooms.Select(r => r.Region).Distinct()) Assert.IsTrue(table.ContainsKey("map.region." + region), region);
        }

        // ---- pins ----

        [Test]
        public void Pins_CycleThroughSixKindsThenRemove_OnePerRoom()
        {
            var pins = new List<MapPin>();
            Assert.AreEqual(PinResult.Placed, MapPins.Cycle(pins, "ch1", "A", Vector2.zero));
            for (var kind = 1; kind < MapPins.KindCount; kind++)
            {
                Assert.AreEqual(PinResult.Changed, MapPins.Cycle(pins, "ch1", "A", Vector2.zero));
                Assert.AreEqual(kind, pins.Single().Kind);
            }
            Assert.AreEqual(PinResult.Removed, MapPins.Cycle(pins, "ch1", "A", Vector2.zero));
            Assert.IsEmpty(pins);
        }

        [Test]
        public void Pins_LimitIsThirtyPerChapter_OtherChaptersDoNotCount()
        {
            var pins = new List<MapPin>();
            for (var i = 0; i < MapPins.MaxPerChapter; i++) Assert.AreEqual(PinResult.Placed, MapPins.Cycle(pins, "ch1", "R" + i, Vector2.zero));
            Assert.AreEqual(PinResult.Full, MapPins.Cycle(pins, "ch1", "extra", Vector2.zero));
            Assert.AreEqual(MapPins.MaxPerChapter, pins.Count);
            Assert.AreEqual(PinResult.Changed, MapPins.Cycle(pins, "ch1", "R0", Vector2.zero), "changing an existing pin is still allowed at the limit");
            Assert.AreEqual(PinResult.Placed, MapPins.Cycle(pins, "ch2", "R0", Vector2.zero));
        }

        [Test]
        public void Pins_SurviveJsonRoundTrip()
        {
            var data = new SaveData();
            MapPins.Cycle(data.Pins, "ch1", "Room_V1_01", new Vector2(20f, 11f));
            var back = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(data));
            Assert.AreEqual("Room_V1_01", back.Pins.Single().Room);
            Assert.AreEqual(new Vector2(20f, 11f), back.Pins.Single().Position);
        }

        // ---- cursor ----

        [Test]
        public void MapCursor_MovesToNearestRoomInThatDirection_StaysWhenNone()
        {
            var rooms = new List<(string, Vector2)> { ("A", new Vector2(0, 0)), ("B", new Vector2(40, 0)), ("C", new Vector2(80, 0)), ("D", new Vector2(40, -30)) };
            Assert.AreEqual("B", MapCursor.Move(rooms, "A", Vector2Int.right));
            Assert.AreEqual("C", MapCursor.Move(rooms, "B", Vector2Int.right));
            Assert.AreEqual("D", MapCursor.Move(rooms, "B", Vector2Int.down));
            Assert.AreEqual("A", MapCursor.Move(rooms, "A", Vector2Int.left), "nothing to the left");
            Assert.AreEqual("A", MapCursor.Move(rooms, "A", Vector2Int.up));
        }

        // ---- bestiary ----

        [Test]
        public void Bestiary_DescriptionOpensAtOneFiveTenKills()
        {
            CollectionAssert.AreEqual(new[] { 0, 1, 1, 2, 2, 3, 3 }, new[] { 0, 1, 4, 5, 9, 10, 99 }.Select(BestiaryRules.UnlockedParts));
        }

        [Test]
        public void SpeciesLog_CountsKills_MarksSeen_NoDuplicates_NoPrefixMixUp()
        {
            var data = new SaveData();
            SpeciesLog.RecordKill(data, "marrella");
            SpeciesLog.RecordKill(data, "marrella");
            SpeciesLog.RecordKill(data, "marrella_big");
            Assert.AreEqual(2, SpeciesLog.Kills(data, "marrella"));
            Assert.AreEqual(1, SpeciesLog.Kills(data, "marrella_big"));
            Assert.AreEqual(0, SpeciesLog.Kills(data, "hurdia"));
            CollectionAssert.AreEquivalent(new[] { "marrella", "marrella_big" }, data.SeenSpecies);
            Assert.AreEqual(2, JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(data)).KillCounts.Count);
        }

        [Test]
        public void BestiaryStrings_EverySpeciesHasAllFields_DescriptionWithinSixtyWords()
        {
            var table = Strings();
            var ids = AssetDatabase.FindAssets("t:EnemyData", new[] { "Assets/_Project/Data/Enemies" })
                .Select(g => AssetDatabase.LoadAssetAtPath<EnemyData>(AssetDatabase.GUIDToAssetPath(g)))
                .Where(d => d && d.Id != "dummy").Select(d => d.Id).ToList();
            Assert.Greater(ids.Count, 10);
            foreach (var id in ids)
            {
                foreach (var field in new[] { "name", "period", "desc1", "desc2", "desc3" })
                    Assert.IsTrue(table.ContainsKey($"bestiary.{id}.{field}"), $"bestiary.{id}.{field}");
                for (var language = 0; language < 2; language++)
                {
                    var words = Enumerable.Range(1, 3).Sum(n => table[$"bestiary.{id}.desc{n}"][language].Split(' ', System.StringSplitOptions.RemoveEmptyEntries).Length);
                    Assert.LessOrEqual(words, 60, $"{id} description, language {language}");
                }
            }
        }

        [Test]
        public void EvolutionStrings_EveryTraitHasABioLine_EveryAbilityAName()
        {
            var table = Strings();
            foreach (var guid in AssetDatabase.FindAssets("t:TraitData", new[] { "Assets/_Project/Data/Traits" }))
            {
                var trait = AssetDatabase.LoadAssetAtPath<TraitData>(AssetDatabase.GUIDToAssetPath(guid));
                Assert.IsTrue(table.ContainsKey($"evo.trait.{trait.Id}.bio"), trait.Id);
                Assert.IsTrue(table.ContainsKey($"trait.{trait.Id}.name"), trait.Id);
            }
            foreach (var guid in AssetDatabase.FindAssets("t:AbilityData", new[] { "Assets/_Project/Data/Abilities" }))
                Assert.IsTrue(table.ContainsKey($"ability.{AssetDatabase.LoadAssetAtPath<AbilityData>(AssetDatabase.GUIDToAssetPath(guid)).Id}.name"));
        }

        // ---- evolution menu ----

        private static EvolutionService Evolution(out TraitData shell, out TraitData soft, out TraitData jaw, out TraitData old)
        {
            shell = EconomyTestData.MineralShell();
            soft = EconomyTestData.SoftBody();
            jaw = EconomyTestData.JawTeeth();
            old = EconomyTestData.Trait("old_defense", TraitSlot.Defense, "ch0", armor: 3);
            return new EvolutionService(new EventBus(), new SaveData { ChapterId = "ch1", MaxHealth = 5, Dna = 10 }, new[] { shell, soft, jaw, old }, EconomyTestData.Rules());
        }

        [Test]
        public void TraitPreview_SwapInTheSameSlot_ShowsBeforeAfter_BetterAndWorse()
        {
            var ev = Evolution(out var shell, out var soft, out _, out _);
            ev.Buy(shell);
            ev.Equip(shell);

            var changes = TraitPreview.Changes(ev.Stats, ev.StatsIf(soft), 5).ToDictionary(c => c.Key);
            Assert.AreEqual(0.85f, changes["swim"].Before, 0.001f);
            Assert.AreEqual(1.2f, changes["swim"].After, 0.001f);
            Assert.IsTrue(changes["swim"].Better);
            Assert.AreEqual(1f, changes["armor"].Before);
            Assert.AreEqual(0f, changes["armor"].After);
            Assert.IsFalse(changes["armor"].Better);
            Assert.IsTrue(changes["dash"].Better);
            Assert.IsFalse(changes.ContainsKey("bite"), "the other slot is untouched");
            Assert.AreEqual(1f, ev.Stats.Armor, "previewing changes nothing");
        }

        [Test]
        public void TraitPreview_BiteShowsProfileValueBefore()
        {
            var ev = Evolution(out _, out _, out var jaw, out _);
            var bite = TraitPreview.Changes(ev.Stats, ev.StatsIf(jaw), 5).Single(c => c.Key == "bite");
            Assert.AreEqual(5f, bite.Before);
            Assert.AreEqual(8f, bite.After);
        }

        [Test]
        public void TraitPreview_OtherChapterTrait_NoChange()
        {
            var ev = Evolution(out _, out _, out _, out var old);
            Assert.IsEmpty(TraitPreview.Changes(ev.Stats, ev.StatsIf(old), 5));
        }

        [Test]
        public void TraitAction_DependsOnOwnershipAndDna()
        {
            var ev = Evolution(out var shell, out _, out var jaw, out _);
            Assert.AreEqual(TraitAction.Buy, TraitPreview.ActionFor(ev, shell));
            ev.Data.Dna = 1;
            Assert.AreEqual(TraitAction.NeedDna, TraitPreview.ActionFor(ev, shell));
            Assert.IsFalse(TraitPreview.CanConfirm(TraitAction.NeedDna));
            ev.Data.Dna = 10;
            ev.Buy(shell);
            Assert.AreEqual(TraitAction.Equip, TraitPreview.ActionFor(ev, shell));
            ev.Equip(shell);
            Assert.AreEqual(TraitAction.Equipped, TraitPreview.ActionFor(ev, shell));
            Assert.IsFalse(TraitPreview.CanConfirm(TraitAction.Equipped));
            Assert.AreEqual(TraitAction.Buy, TraitPreview.ActionFor(ev, jaw));
        }

        // ---- hold to confirm ----

        [Test]
        public void HoldTimer_FiresOnceAfterTheFullHold_NeedsReleaseToFireAgain()
        {
            var hold = new HoldTimer(1f);
            Assert.IsFalse(hold.Tick(true, 0.6f));
            Assert.AreEqual(0.6f, hold.Progress, 0.001f);
            Assert.IsTrue(hold.Tick(true, 0.6f));
            Assert.AreEqual(1f, hold.Progress);
            Assert.IsFalse(hold.Tick(true, 5f), "already fired");
            Assert.IsFalse(hold.Tick(false, 0.1f));
            Assert.AreEqual(0f, hold.Progress);
            Assert.IsTrue(hold.Tick(true, 1f));
        }

        [Test]
        public void HoldTimer_ReleasingEarlyStartsOver()
        {
            var hold = new HoldTimer(1f);
            hold.Tick(true, 0.9f);
            hold.Tick(false, 0.1f);
            Assert.IsFalse(hold.Tick(true, 0.2f));
        }

        // ---- helpers ----

        private static Dictionary<string, string[]> Strings()
        {
            var path = Path.Combine(Path.GetDirectoryName(Application.dataPath), "Docs/Localization/UI.csv");
            return CsvTable.Parse(File.ReadAllText(path)).Skip(1).ToDictionary(r => r[0], r => new[] { r[1], r[2] });
        }
    }
}
