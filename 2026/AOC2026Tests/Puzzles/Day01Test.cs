namespace AOC2026Tests.Puzzles;

public class Day01Test
{
    private static readonly string _testInput1 = """
57
57
55
57
76
78
57
45
43
78
43
76
43
78
57
45
57
76
43
43
76
""";

    [Test]
    public void Solve1Test()
    {
        var day = new Day01(_testInput1.Split("\n", StringSplitOptions.TrimEntries));
        _ = day.Solve1().Should().Be(186276);
    }

    [Test]
    public void Solve2Test()
    {
        var day = new Day01(_testInput1.Split("\n", StringSplitOptions.TrimEntries));
        _ = day.Solve2().Should().Be(193050);
    }
}
