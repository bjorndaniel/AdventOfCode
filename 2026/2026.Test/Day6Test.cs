namespace AoC2026.Tests;

public class Day6Tests(ITestOutputHelper output)
{
    [Fact]
    public void Can_parse_input()
    {
        //Given
        var filename = $"{Helpers.DirectoryPathTests}Day6-test.txt";

        //When
        var result = Day6.ParseInput(filename);

        //Then
        Assert.True(9 == result.Count(), $"Expected 9 but was {result.Count()}");
        Assert.Contains(9, result[6]);
        Assert.Contains(8, result[6]);
    }

    [Fact]
    public void Can_solve_part1_for_test()
    {
        //Given
        var filename = $"{Helpers.DirectoryPathTests}Day6-test.txt";

        //When
        var result = Day6.Part1(filename, new TestPrinter(output));

        //Then
        Assert.True("6" == result.Result, $"Expected 6 but was {result.Result}");
    }

    [Fact]
    public void Can_solve_part2_for_test()
    {
        //Given
        var filename = $"{Helpers.DirectoryPathTests}Day6-test.txt";

        //When
        var result = Day6.Part2(filename, new TestPrinter(output));

        //Then
        Assert.True("12,22" == result.Result, $"Expected 12,22 but was {result.Result}");
    }
}