namespace AoC2026;

public class Day5
{
    public static List<Button> ParseInput(string filename)
    {
        var line = File.ReadAllLines(filename).First();
        var buttons = new List<Button>();
        foreach (var button in line.Split(" "))
        {
            var code = button[1..^1];
            if (int.TryParse(code, out int number))
            {
                buttons.Add(new(Action.Number, number));
            }
            else if (code.StartsWith("*"))
            {
                buttons.Add(new(Action.Multiply, int.Parse(code[1..])));
            }
            else if (code.StartsWith("/"))
            {
                buttons.Add(new(Action.Divide, int.Parse(code[1..])));
            }
            else if (code[1..^1] == "->")
            {
                buttons.Add(new(Action.Replace, int.Parse(code.First().ToString()), int.Parse(code.Last().ToString())));
            }
            else if (code == "oct")
            {
                buttons.Add(new(Action.Octal));
            }
            else if (code == "bksp")
            {
                buttons.Add(new(Action.Remove));
            }
        }
        return buttons;
    }

    [Solveable("2026/Puzzles/Day5.txt", "Day 5 part 1", 5)]
    public static SolutionResult Part1(string filename, IPrinter printer)
    {
        var buttons = ParseInput(filename);
        var numbers = new List<long>();
        var sequences =
            from a in buttons
            from b in buttons
            from c in buttons
            select new[] { a, b, c };

        foreach (var seq in sequences)
        {
            var value = "0";
            foreach (var a in seq)
            {
                value = Apply(value, a);
                // switch (a.Action)
                // {
                //     case Action.Number:
                //         value += a.Number;
                //         break;
                //     case Action.Divide:
                //         value = (long.Parse(value!) / a.Number).ToString();
                //         break;
                //     case Action.Multiply:
                //         value = (long.Parse(value!) * a.Number).ToString();
                //         break;
                //     case Action.Octal:
                //         value = Convert.ToString(long.Parse(value!), 8);
                //         break;
                //     case Action.Remove:
                //         if (value!.Length == 1)
                //         {
                //             value = "0";
                //         }
                //         else
                //         {
                //             value = value[..^1];
                //         }
                //         break;
                //     case Action.Replace:
                //         value = value!.Replace(a.Number.ToString()!, a.Replacement.ToString());
                //         break;
                // }
            }
            numbers.Add(long.Parse(value!));

        }
        return new SolutionResult(numbers.Distinct().Sum().ToString());

    }

    [Solveable("2026/Puzzles/Day5.txt", "Day 5 part 2", 5)]
    public static SolutionResult Part2(string filename, IPrinter printer)
    {
        var buttons = ParseInput(filename);
        var foundNumbers = new HashSet<string> { "0" };
        var queue = new Queue<string>();
        queue.Enqueue("0");
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            foreach (var button in buttons)
            {
                var next = Apply(current, button);

                if (next.Length > 4)
                {
                    continue;
                }
                if (foundNumbers.Add(next))
                {
                    queue.Enqueue(next);
                }
            }
        }

        return new SolutionResult(foundNumbers.Select(_ => long.Parse(_)).Distinct().Sum().ToString());
    }

    private static string Apply(string value, Button a)
    {
        switch (a.Action)
        {
            case Action.Number:
                return value + a.Number;
            case Action.Divide:
                return (long.Parse(value) / a.Number).ToString();
            case Action.Multiply:
                return (long.Parse(value) * a.Number).ToString();
            case Action.Octal:
                return Convert.ToString(long.Parse(value), 8);
            case Action.Remove:
                return value.Length == 1 ? "0" : value[..^1];
            case Action.Replace:
                return value.Replace(a.Number.ToString()!, a.Replacement.ToString());
            default:
                return value;
        }
    }
}

public record struct Button(Action Action, int? Number = null, int? Replacement = null);
public enum Action
{
    Number,
    Multiply,
    Divide,
    Replace,
    Octal,
    Remove
}