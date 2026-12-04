namespace AoC2026;

public class Day3
{
    public static char[,] ParseInput(string filename)
    {
        var lines = File.ReadAllLines(filename);
        var grid = new char[lines.Count(), lines[0].Length];
        for (int i = 0; i < grid.GetLength(0); i++)
        {
            for (int j = 0; j < grid.GetLongLength(1); j++)
            {
                grid[i, j] = lines[i][j];
            }
        }
        return grid;
    }

    [Solveable("2026/Puzzles/Day3.txt", "Day 3 part 1", 3)]
    public static SolutionResult Part1(string filename, IPrinter printer)
    {
        var grid = ParseInput(filename);
        var rows = grid.GetLength(0);
        var cols = grid.GetLength(1);
        var count = 0;
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (grid[r, c] != '#')
                {
                    continue;
                }
                for (int side = 1; r + side < rows && c + side < cols; side++)
                {
                    if (grid[r, c + side] == '#' && grid[r + side, c] == '#' && grid[r + side, c + side] == '#')
                    {
                        count++;
                    }
                }
            }
        }

        return new SolutionResult(count.ToString());
    }

    [Solveable("2026/Puzzles/Day3.txt", "Day 3 part 2", 3)]
    public static SolutionResult Part2(string filename, IPrinter printer)
    {
        var grid = ParseInput(filename);
        var points = new HashSet<(int r, int c)>();
        var rows = grid.GetLength(0);
        var cols = grid.GetLength(1);
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (grid[r, c] == '#')
                {
                    points.Add((r, c));
                }
            }
        }

        var count = 0;
        var list = points.ToList();

        for (int i = 0; i < list.Count; i++)
        {
            for (int j = i + 1; j < list.Count; j++)
            {
                var (r1, c1) = list[i];
                var (r2, c2) = list[j];

                var dr = r2 - r1;
                var dc = c2 - c1;
                var p3 = (r1 - dc, c1 + dr);
                var p4 = (r2 - dc, c2 + dr);

                if (points.Contains(p3) && points.Contains(p4))
                {
                    count++;
                }
                p3 = (r1 + dc, c1 - dr);
                p4 = (r2 + dc, c2 - dr);
                if (points.Contains(p3) && points.Contains(p4))
                {
                    count++;
                }
            }
        }
        return new SolutionResult((count / 4).ToString());
    }
}