namespace AOC2026Tests.Puzzles;

public class Day04Test
{
    private static readonly string _testInput1 = """
rgbrgbrgbr
?rv
o??v???y
??bg?v??
??b?????
???
""";

    private static readonly string _testInput2 = """
rro??
?g
?g???
??r?????
??g?
??
yy?v?o
???v
b?g??
?y??v?or
????r?o
??
?????
?r??v?r
""";

    [TestCase("rgbrgbrgbr", 3)]
    [TestCase("?rv", 2)]
    [TestCase("o??v???y", 5)]
    [TestCase("??bg?v??", 4)]
    [TestCase("??b?????", 1)]
    [TestCase("???", 1)]
    public void FindCostTest(string line, long expectedCost)
    {
        Day04.FindCost(line).Should().Be(expectedCost);
    }

    [Test]
    public void Solve1Test()
    {
        var day = new Day04(_testInput1.Split("\n", StringSplitOptions.TrimEntries));
        _ = day.Solve1().Should().Be(16);
    }

    [Test]
    public void Solve2Test()
    {
        var day = new Day04(_testInput2.Split("\n", StringSplitOptions.TrimEntries));
        _ = day.Solve2().Should().Be(16);
    }
}
