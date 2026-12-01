namespace AoC2026;

public class Day1
{
    public static List<int> ParseInput(string filename)
    {
        var lines = File.ReadAllLines(filename);
        return [.. lines.Select(_ => int.Parse(_))];
    }

    [Solveable("2026/Puzzles/Day1.txt", "Day 1 part 1", 1)]
    public static SolutionResult Part1(string filename, IPrinter printer)
    {
        var ids = ParseInput(filename);
        var grouped = ids.GroupBy(_ => _);
        var result = grouped.OrderByDescending(_ => _.Count()).Take(3).Select(_ => _.Key);
        return new SolutionResult(result.Aggregate((a,b) => a * b).ToString());
    }

    [Solveable("2026/Puzzles/Day1.txt", "Day 1 part 2", 1)]
    public static SolutionResult Part2(string filename, IPrinter printer)
    {
        var ids = ParseInput(filename);
        var grouped = ids.GroupBy(_ => _);
        var result = grouped.OrderBy(_ => _.Count()).Take(3).Select(_ => _.Key);
        return new SolutionResult(result.Aggregate((a, b) => a * b).ToString());
    }
}