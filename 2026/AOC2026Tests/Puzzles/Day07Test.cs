namespace AOC2026Tests.Puzzles;

public class Day07Test
{
    private static readonly string _testInput1 = """
A is at 10606,13707
B is +17,-161 from A
C is -91,+60 from D
E is at 10379,13888
G is +0,-0 from H
SHOVEL is between F and C
F is at 9960,13817
D is between E and B
""";

    private static readonly string _testInput2 = """
A is at 0,2
SHOVEL is at 1,0
D is +1,+0 from SHOVEL
A is between B and C
D is between B and X
C is between D and X
E is between C and F
G is between X and F
""";

    [Test]
    [Ignore("Not important now")]
    public void Solve1Test()
    {
        var day = new Day07(_testInput1.Split("\n", StringSplitOptions.TrimEntries));
        _ = day.Solve1().Should().Be("10185,13797");
    }

    [Test]
    public void Solve2Test()
    {
        var day = new Day07(_testInput2.Split("\n", StringSplitOptions.TrimEntries));
        // _ = day.Solve1().Should().Be("1,0");
        _ = day.Solve2().Should().Be("10,-8");
    }
}
