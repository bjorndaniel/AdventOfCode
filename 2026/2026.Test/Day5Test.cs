namespace AoC2026.Tests;

public class Day5Tests(ITestOutputHelper output)
{
    [Fact]
    public void Can_parse_input()
    {
        //Given
        var filename = $"{Helpers.DirectoryPathTests}Day5-test.txt";

        //When
        var result = Day5.ParseInput(filename);

        //Then
        Assert.True(6 == result.Count(), $"Expected 6 but was {result.Count()}");
        Assert.True(result.First().Action == Action.Number, $"Expected Number but was {result.First().Action}");
        Assert.True(result.First().Number == 9, $"Expected 9 but was {result.First().Number}");
        Assert.True(result[3].Action == Action.Replace, $"Expected Replace but was {result[3].Action}");
        Assert.True(result[3].Number == 1, $"Expected null but was {result[3].Number}");
        Assert.True(result[3].Replacement == 9, $"Expected null but was {result[3].Replacement}");
        Assert.True(result.Last().Action == Action.Remove, $"Expected Remove but was {result.Last().Action}");
        Assert.True(result.Last().Number == null, $"Expected null but was {result.Last().Number}");
    }

    [Fact]
    public void Can_solve_part1_for_test()
    {
        //Given
        var filename = $"{Helpers.DirectoryPathTests}Day5-test.txt";

        //When
        var result = Day5.Part1(filename, new TestPrinter(output));

        //Then
        Assert.True("4268" == result.Result, $"Expected 4268 but was {result.Result}");
    }

    [Fact]
    public void Can_solve_part2_for_test()
    {
        //Given
        var filename = $"{Helpers.DirectoryPathTests}Day5-test.txt";

        //When
        var result = Day5.Part2(filename, new TestPrinter(output));

        //Then
        Assert.True("35332647" == result.Result, $"Expected 35332647 but was {result.Result}");
    }
}