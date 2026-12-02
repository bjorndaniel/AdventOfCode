namespace AoC2026;

public class Day2
{
    public static string ParseInput(string filename)
    {
        var lines = File.ReadAllLines(filename);
        return lines.First();
    }

    [Solveable("2026/Puzzles/Day2.txt", "Day 2 part 1", 2)]
    public static SolutionResult Part1(string filename, IPrinter printer)
    {
        var program = ParseInput(filename);
        var pattern = "roygbv";
        var distance = 0;
        var current = 'r';
        foreach(var c in program)
        {
            if(c == current)
            {
                distance += 6;
            }
            else if(pattern.IndexOf(current) < pattern.IndexOf(c))
            {
                distance += Math.Abs(pattern.IndexOf(current) - pattern.IndexOf(c));
            }
            else
            {
                distance += 6 - Math.Abs(pattern.IndexOf(current) - pattern.IndexOf(c));
            }
            current = c;
        }


        return new SolutionResult(distance.ToString());
    }

    [Solveable("2026/Puzzles/Day2.txt", "Day 2 part 2", 2)]
    public static SolutionResult Part2(string filename, IPrinter printer)
    {
        var program = ParseInput(filename);
        var remaining = program;
        var pattern = "roygbv";
        var distance = 0;
        var current = 'r';
        var rearangedString = "r";
        while(remaining.Length > 0)
        {
            var currentIndex = pattern.IndexOf(current);
            var farthestCharacter = remaining[0];
            var farthestDistance = -1;
            var tDistance = 0;
            foreach(var character in remaining)
            {
                if(character == current)
                {
                    tDistance = 6;
                }
                else if(pattern.IndexOf(current) < pattern.IndexOf(character))
                {
                    tDistance = Math.Abs(pattern.IndexOf(current) - pattern.IndexOf(character));
                }
                else
                {
                    tDistance = 6 - Math.Abs(pattern.IndexOf(current) - pattern.IndexOf(character));
                }
                if(tDistance > farthestDistance)
                {
                    farthestDistance = tDistance;
                    farthestCharacter = character;
                }
            }

            distance += farthestDistance;
            current = farthestCharacter;
            rearangedString += current;
            var index = remaining.IndexOf(current);
            if(index >= 0)
            {
                remaining = remaining[..index] + remaining[(index + 1)..];
            }

        }
        return new SolutionResult(distance.ToString());
    }
}