namespace AOC2026Tests.Puzzles;

public class Day02Test
{
    private static readonly string _testInput1 = """
obbvb
""";

    [Test]
    [TestCase("obbvb", 16)]
    [TestCase("roygbv", 11)]
    [TestCase("vbgyor", 30)]
    [TestCase("vvvvvv", 35)]
    public void Solve1Test(string program, long distance)
    {
        var day = new Day02([program]);
        _ = day.Solve1().Should().Be(distance);
    }

    [Test]
    [TestCase("rybryb", 32)]
    [TestCase("vrvbvg", 33)]
    [TestCase("groovyyoyo", 55)]
    [TestCase("roygbvroygbvroygbv", 103)]
    public void Solve2Test(string program, long distance)
    {
        var day = new Day02([program]);
        _ = day.Solve2().Should().Be(distance);
    }
}
