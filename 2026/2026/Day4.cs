namespace AoC2026;

public class Day4
{
    public static List<string> ParseInput(string filename)
    {
        var lines = File.ReadAllLines(filename);
        return lines.ToList();
    }

    [Solveable("2026/Puzzles/Day4.txt", "Day 4 part 1", 4)]
    public static SolutionResult Part1(string filename, IPrinter printer)
    {
        var barcodes = ParseInput(filename);
        var instructions = 0;
        foreach (var code in barcodes)
        {
            instructions += MinPeriod(code);
        }
        return new SolutionResult(instructions.ToString());
    }

    [Solveable("2026/Puzzles/Day4.txt", "Day 4 part 2", 4)]
    public static SolutionResult Part2(string filename, IPrinter printer)
    {
        var barcodes = ParseInput(filename);
        var giantBarcode = barcodes.Aggregate((a, b) => $"{a}{b}");
        var instructions = MinPeriod(giantBarcode);
        return new SolutionResult(instructions.ToString());
    }

    private static int MinPeriod(string s)
    {
        for (int p = 1; p <= s.Length; p++)
        {
            var slot = new char[p];
            Array.Fill(slot, '?');
            var ok = true;
            for (int i = 0; i < s.Length && ok; i++)
            {
                var c = s[i];
                if (c == '?')
                {
                    continue;
                }
                var k = i % p;
                if (slot[k] == '?')
                {
                    slot[k] = c;
                }
                else if (slot[k] != c)
                {
                    ok = false;
                }
            }
            if (ok)
            {
                return p;
            }
        }
        return s.Length;
    }
}