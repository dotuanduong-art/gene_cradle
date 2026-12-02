using NUnit.Framework;

namespace Gene.Tests.EditMode
{
    // The search itself, on a hand-made 3-room graph A - B - C (cradle in A).
    public class ProgressionGraphTests
    {
        private static ProgressionGraph Rooms(string keyAt)
        {
            var g = new ProgressionGraph { Start = "A" };
            g.AddCradle("A");
            g.AddEdge("A", "B", true);
            g.AddEdge("B", "C", true, "ab:key"); // the gate
            g.AddEvent("shrine", new[] { keyAt }, "ab:key");
            return g;
        }

        [Test]
        public void KeyBeforeGate_OpensEverything_NoSoftlock()
        {
            var g = Rooms("B");
            var r = g.Solve();
            CollectionAssert.AreEquivalent(new[] { "A", "B", "C" }, r.Reached);
            foreach (var state in r.States) CollectionAssert.IsEmpty(g.Softlocks(state));
        }

        [Test]
        public void KeyBehindItsOwnGate_IsNeverObtained()
        {
            var r = Rooms("C").Solve();
            CollectionAssert.AreEquivalent(new[] { "A", "B" }, r.Reached);
            CollectionAssert.IsEmpty(r.Performed);
        }

        [Test]
        public void DroppedToken_ShowsTheKeyNeedsItself_BlockedEvent_ClosesTheGate()
        {
            var g = Rooms("B");
            CollectionAssert.Contains(g.Solve(dropped: new[] { "ab:key" }).Performed, "shrine"); // reachable without the key
            CollectionAssert.DoesNotContain(g.Solve(dropped: new[] { "ab:key" }).Reached, "C");
            CollectionAssert.DoesNotContain(g.Solve(blocked: new[] { "shrine" }).Reached, "C");
        }

        // Light door A - B needs token "light:r"; the plates (the event) are in <plateAt>.
        private static ProgressionGraph LightDoor(string plateAt)
        {
            var g = new ProgressionGraph { Start = "A" };
            g.AddCradle("A");
            g.AddEdge("A", "B", true, "light:r");
            g.AddEvent("light:r", new[] { plateAt }, "light:r");
            return g;
        }

        [Test]
        public void LightDoor_PlatesOnTheNearSide_OpensAndStaysOpen()
        {
            var r = LightDoor("A").Solve();
            CollectionAssert.AreEquivalent(new[] { "A", "B" }, r.Reached);
            CollectionAssert.IsEmpty(LightDoor("A").Softlocks(r.Have));
        }

        [Test]
        public void LightDoor_PlatesOnlyOnTheFarSide_IsDetected()
        {
            var r = LightDoor("B").Solve();
            CollectionAssert.DoesNotContain(r.Reached, "B", "the far side can never be entered, so the plates there are unreachable");
            CollectionAssert.IsEmpty(r.Performed);
        }

        [Test]
        public void OneWayDropIntoAPocket_IsASoftlock()
        {
            var g = Rooms("B");
            g.AddEdge("B", "pit", false); // fall in, no way back, no cradle
            CollectionAssert.AreEqual(new[] { "pit" }, g.Softlocks(g.Solve().Have));
        }
    }
}
