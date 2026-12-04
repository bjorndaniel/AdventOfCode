namespace AoC2026.Tests;

public class Day3Tests(ITestOutputHelper output)
{
    [Fact]
    public void Can_parse_input()
    {
        //Given
        var filename = $"{Helpers.DirectoryPathTests}Day3-test.txt";

        //When
        var result = Day3.ParseInput(filename);

        //Then
        Assert.True(result.GetLength(0) == 5, $"Expected 5 but was {result.GetLength(0)}");
        Assert.True(result.GetLength(1) == 5, $"Expected 5 but was {result.GetLength(1)}");
        Assert.True(result[0, 0] == '#', $"Expected # but was {result[0, 0]}");
        Assert.True(result[0, 2] == '#', $"Expected . but was {result[0, 0]}");
        Assert.True(result[1, 2] == '.', $"Expected . but was {result[0, 0]}");
        Assert.True(result[2, 2] == '#', $"Expected # but was {result[0, 0]}");
        Assert.True(result[1, 0] == '.', $"Expected # but was {result[0, 0]}");
    }

    [Fact]
    public void Can_solve_part1_for_test()
    {
        //Given
        var filename = $"{Helpers.DirectoryPathTests}Day3-test.txt";

        //When
        var result = Day3.Part1(filename, new TestPrinter(output));

        //Then
        Assert.True("5" == result.Result, $"Expected 5 but was {result.Result}");
    }

    [Fact]
    public void Can_solve_part2_for_test()
    {
        //Given
        var filename = $"{Helpers.DirectoryPathTests}Day3-test2.txt";

        //When
        var result = Day3.Part2(filename, new TestPrinter(output));

        //Then
        Assert.True("6" == result.Result, $"Expected 6 but was {result.Result}");
    }
}