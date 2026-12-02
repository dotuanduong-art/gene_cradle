using System.Collections.Generic;
using System.Linq;

namespace Gene.Tests.EditMode
{
    /// <summary>
    /// Pure progression model for the no-softlock test: nodes are strings, edges may need tokens ("ab:&lt;id&gt;", "boss:&lt;id&gt;"),
    /// events (shrines, boss wins) are performed once any of their nodes is reachable and grant tokens.
    /// </summary>
    public sealed class ProgressionGraph
    {
        public sealed class Event
        {
            public string Name;
            public string[] Nodes, Grants;
        }

        public sealed class Result
        {
            public HashSet<string> Have = new();
            public HashSet<string> Reached = new();
            public List<string> Performed = new();
            /// <summary>Token sets: before the first event, then after each event.</summary>
            public List<HashSet<string>> States = new() { new HashSet<string>() };
        }

        private readonly List<(string from, string to, string[] needs)> _edges = new();
        private readonly HashSet<string> _cradles = new();

        public readonly List<Event> Events = new();
        public string Start;

        public void AddEdge(string a, string b, bool bothWays, params string[] needs)
        {
            _edges.Add((a, b, needs));
            if (bothWays) _edges.Add((b, a, needs));
        }

        public void AddCradle(string node) => _cradles.Add(node);

        public void AddEvent(string name, IEnumerable<string> nodes, params string[] grants) =>
            Events.Add(new Event { Name = name, Nodes = nodes.ToArray(), Grants = grants });

        public HashSet<string> Reach(string from, ISet<string> have)
        {
            var seen = new HashSet<string> { from };
            var queue = new Queue<string>();
            queue.Enqueue(from);
            while (queue.Count > 0)
            {
                var node = queue.Dequeue();
                foreach (var e in _edges)
                    if (e.from == node && !seen.Contains(e.to) && e.needs.All(have.Contains))
                    {
                        seen.Add(e.to);
                        queue.Enqueue(e.to);
                    }
            }
            return seen;
        }

        /// <summary>Plays every available event until nothing new opens. <paramref name="blocked"/> events never happen; <paramref name="dropped"/> tokens are never granted.</summary>
        public Result Solve(IEnumerable<string> blocked = null, IEnumerable<string> dropped = null)
        {
            var never = new HashSet<string>(blocked ?? Enumerable.Empty<string>());
            var drop = new HashSet<string>(dropped ?? Enumerable.Empty<string>());
            var r = new Result();
            while (true)
            {
                var reach = Reach(Start, r.Have);
                var next = Events.Where(e => !r.Performed.Contains(e.Name) && !never.Contains(e.Name) && e.Nodes.Any(reach.Contains)).ToList();
                if (next.Count == 0)
                {
                    r.Reached = reach;
                    return r;
                }
                foreach (var e in next)
                {
                    r.Performed.Add(e.Name);
                    foreach (var g in e.Grants.Where(g => !drop.Contains(g))) r.Have.Add(g);
                    r.States.Add(new HashSet<string>(r.Have));
                }
            }
        }

        /// <summary>Nodes reachable in this state from which no cradle can be reached again.</summary>
        public List<string> Softlocks(ISet<string> have) =>
            Reach(Start, have).Where(n => !Reach(n, have).Overlaps(_cradles)).OrderBy(n => n).ToList();
    }
}
