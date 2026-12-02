namespace AoC2026.Tests;

public class Day2Tests(ITestOutputHelper output)
{
    [Fact]
    public void Can_parse_input()
    {
        //Given
        var filename = $"{Helpers.DirectoryPathTests}Day2-test.txt";

        //When
        var result = Day2.ParseInput(filename);

        //Then
        Assert.True("obbvb" == result);
    }

    [Fact]
    public void Can_solve_part1_for_test()
    {
        //Given
        var filename = $"{Helpers.DirectoryPathTests}Day2-test.txt";

        //When
        var result = Day2.Part1(filename, new TestPrinter(output));

        //Then
        Assert.True(result.Result == "16", $"Expected 16 but was {result.Result}");
    }

    [Fact]
    public void Can_solve_part1_for_test1()
    {
        //Given
        var filename = $"{Helpers.DirectoryPathTests}Day2-test1.txt";

        //When
        var result = Day2.Part1(filename, new TestPrinter(output));

        //Then
        Assert.True(result.Result == "11", $"Expected 11 but was {result.Result}");
    }

    [Fact]
    public void Can_solve_part2_for_test()
    {
        //Given
        var filename = $"{Helpers.DirectoryPathTests}Day2-test2.txt";

        //When
        var result = Day2.Part2(filename, new TestPrinter(output));

        //Then
        Assert.True(result.Result == "32", $"Expected 32 but was {result.Result}");
    }
}