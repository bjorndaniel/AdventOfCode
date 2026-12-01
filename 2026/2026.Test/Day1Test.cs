namespace AoC2026.Tests;

public class Day1Tests(ITestOutputHelper output)
{
    [Fact]
    public void Can_parse_input()
    {
        //Given
        var filename = $"{Helpers.DirectoryPathTests}Day1-test.txt";

        //When
        var result = Day1.ParseInput(filename);

        //Then
        Assert.True(result.Count() == 21, $"Expected 21 but was {result.Count}");
        Assert.True(78 == result[13], $"Expected 78 but was {result[13]}");
    }

    [Fact]
    public void Can_solve_part1_for_test()
    {
        //Given
        var filename = $"{Helpers.DirectoryPathTests}Day1-test.txt";

        //When
        var result = Day1.Part1(filename, new TestPrinter(output));

        //Then
        Assert.True(result.Result == "186276", $"Expected 186276 but was {result.Result}");
    }

    [Fact]
    public void Can_solve_part2_for_test()
    {
        //Given
        var filename = $"{Helpers.DirectoryPathTests}Day1-test.txt";

        //When
        var result = Day1.Part2(filename, new TestPrinter(output));

        //Then
        Assert.True(result.Result == "193050", $"Expected 193050 but was {result.Result}");
    }
}