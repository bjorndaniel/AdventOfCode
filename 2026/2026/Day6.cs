using System.Runtime.CompilerServices;
using NetTopologySuite.Triangulate.QuadEdge;

namespace AoC2026;

public class Day6
{
    public static Dictionary<int, HashSet<int>> ParseInput(string filename)
    {
        var lines = File.ReadAllLines(filename);
        var graph = new Dictionary<int, HashSet<int>>();
        foreach (var line in lines)
        {
            var parts = line.Split('-');
            var from = int.Parse(parts[0]);
            foreach (var to in parts[1].Split(',').Select(int.Parse))
            {
                Connect(from, to);
                Connect(to, from);
            }
        }
        return graph;

        void Connect(int a, int b)
        {
            if (!graph.TryGetValue(a, out var set))
            {
                graph[a] = set = new HashSet<int>();
            }
            set.Add(b);
        }
    }

    [Solveable("2026/Puzzles/Day6.txt", "Day 6 part 1", 6)]
    public static SolutionResult Part1(string filename, IPrinter printer)
    {
        var graph = ParseInput(filename);
        var middle = graph.Keys.MinBy(_ => FindFarthest(graph, _));
        return new SolutionResult(middle.ToString());
    }

    [Solveable("2026/Puzzles/Day6.txt", "Day 6 part 2", 6)]
    public static SolutionResult Part2(string filename, IPrinter printer)
    {
        var graph = ParseInput(filename);
        var positions = Positions(graph);
        if (filename.Contains("test"))
        {
            var known = new[] { (1, 11, 20), (2, 10, 22), (3, 12, 20) };
            var position = FindPositions(positions, known, 7);
            return new SolutionResult($"{position.X},{position.Y}");
        }
        else
        {
            var known = new[] { (1, 47, 30), (2, 29, 59), (3, 56, 35) };
            var position = FindPositions(positions, known, 2026);
            return new SolutionResult($"{position.X},{position.Y}");
        }
    }

    private static int FindFarthest(Dictionary<int, HashSet<int>> graph, int start)
    {
        var distance = new Dictionary<int, int> { [start] = 0 };
        var queue = new Queue<int>();
        queue.Enqueue(start);
        var max = 0;
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            foreach (var next in graph[current])
            {
                if (distance.ContainsKey(next))
                {
                    continue;
                }
                distance[next] = distance[current] + 1;
                max = Math.Max(max, distance[next]);
                queue.Enqueue(next);
            }
        }
        return max;
    }

    private static Dictionary<int, int> Distances(Dictionary<int, HashSet<int>> graph, int start)
    {
        var dist = new Dictionary<int, int> { [start] = 0 };
        var queue = new Queue<int>();
        queue.Enqueue(start);
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            foreach (var next in graph[current])
            {
                if (dist.TryAdd(next, dist[current] + 1))
                {
                    queue.Enqueue(next);
                }
            }
        }
        return dist;
    }

    private static Dictionary<int, (int U, int V)> Positions(Dictionary<int, HashSet<int>> graph)
    {
        var corners = graph.Keys.Where(n => graph[n].Count == 2).ToList();
        var a = corners[0];
        var dA = Distances(graph, a);
        var b = corners.Where(c => c != a).MinBy(c => dA[c]);
        var dB = Distances(graph, b);
        var length = dA[b];

        return graph.Keys.ToDictionary(
            n => n,
            n => ((dA[n] - dB[n] + length) / 2, (dA[n] + dB[n] - length) / 2));
    }

    private static (int X, int Y) FindPositions(Dictionary<int, (int U, int V)> local, (int Id, int X, int Y)[] known, int target)
    {
        var (u1, v1) = local[known[0].Id];
        var (du2, dv2) = (local[known[1].Id].U - u1, local[known[1].Id].V - v1);
        var (du3, dv3) = (local[known[2].Id].U - u1, local[known[2].Id].V - v1);
        var (du, dv) = (local[target].U - u1, local[target].V - v1);

        double det = du2 * dv3 - du3 * dv2;
        if (det == 0)
        {
            throw new InvalidOperationException("Known lights are in a straight line");
        }
        var s = (du * dv3 - du3 * dv) / det;
        var t = (du2 * dv - du * dv2) / det;
        var x = known[0].X + s * (known[1].X - known[0].X) + t * (known[2].X - known[0].X);
        var y = known[0].Y + s * (known[1].Y - known[0].Y) + t * (known[2].Y - known[0].Y);
        return ((int)Math.Round(x), (int)Math.Round(y));
    }
}