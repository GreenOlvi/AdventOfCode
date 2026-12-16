namespace AOC2026Tests.Puzzles;

public class Day08Test
{
    private static readonly string _testInput1 = """
Seed: abcde
Password start: 60
Password length: 8
""";

    [Test]
    public void Solve1Test()
    {
        var day = new Day08(_testInput1.Split("\n", StringSplitOptions.TrimEntries));
        _ = day.Solve1().Should().Be("dceacbed");
    }

    [Test]
    public void Solve2Test()
    {
        var day = new Day08(_testInput1.Split("\n", StringSplitOptions.TrimEntries));
        _ = day.Solve2().Should().Be("edebcaac");
    }
}
