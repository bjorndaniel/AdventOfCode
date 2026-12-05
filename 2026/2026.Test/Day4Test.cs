namespace AoC2026.Tests;

public class Day4Tests(ITestOutputHelper output)
{
    [Fact]
    public void Can_parse_input()
    {
        //Given
        var filename = $"{Helpers.DirectoryPathTests}Day4-test.txt";

        //When
        var result = Day4.ParseInput(filename);

        //Then
        Assert.True(6 == result.Count(), $"Expected 6 but was {result.Count()}");
        Assert.True("o??v???y" == result[2], $"Expected o??v???y but was {result[2]}");
        var giantBarcode = result.Aggregate((a, b) => $"{a}{b}");
    }

    [Fact]
    public void Can_solve_part1_for_test()
    {
        //Given
        var filename = $"{Helpers.DirectoryPathTests}Day4-test.txt";

        //When
        var result = Day4.Part1(filename, new TestPrinter(output));

        //Then
        Assert.True("16" == result.Result, $"Expected 16 but was {result.Result}");
    }

    [Fact]
    public void Can_solve_part2_for_test()
    {
        //Given
        var filename = $"{Helpers.DirectoryPathTests}Day4-test2.txt";

        //When
        var result = Day4.Part2(filename, new TestPrinter(output));

        //Then
        Assert.True("16" == result.Result, $"Expected 16 but was {result.Result}");
    }
}