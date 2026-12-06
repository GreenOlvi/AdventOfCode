using AOC2026.Common;

namespace AOC2026Tests.Puzzles;

public class Day06Test
{
    private static readonly string _testInput1 = """
7-8
6-9,8
1-4,6
5-7,6,2
9-2,4
3-1
8-3
""";

    [Test]
    public void Solve1Test()
    {
        var day = new Day06(_testInput1.Split("\n", StringSplitOptions.TrimEntries));
        _ = day.Solve1().Should().Be(6);
    }

    [Test]
    public void Solve2Test()
    {
        var day = new Day06(_testInput1.Split("\n", StringSplitOptions.TrimEntries),
                [new Point2(11, 20), new Point2(10, 22), new Point2(12, 20)],
                7);
        _ = day.Solve2().Should().Be("12,22");
    }

    [Test]
    [TestCase(0, 0, 0, 0, 0, 0)]
    [TestCase(1, 1, 0, 0, -1, 1)]
    [TestCase(1, -2, 0, 0, 2, 1)]
    [TestCase(12, 19, 11, 21, 13, 22)]
    public void Rot90Test(int px, int py, int ox, int oy, int ex, int ey)
    {
        Day06.Rot90(new Point2(px, py), new Point2(ox, oy)).Should().Be(new Point2(ex, ey));
    }

    [Test]
    [TestCase(0, 0, 0, 0, 0, 0)]
    [TestCase(1, 1, 0, 0, -1, -1)]
    [TestCase(1, -2, 0, 0, -1, 2)]
    [TestCase(12, 19, 11, 21, 10, 23)]
    public void Rot180Test(int px, int py, int ox, int oy, int ex, int ey)
    {
        Day06.Rot180(new Point2(px, py), new Point2(ox, oy)).Should().Be(new Point2(ex, ey));
    }

    [Test]
    [TestCase(0, 0, 0, 0, 0, 0)]
    [TestCase(1, 1, 0, 0, 1, -1)]
    [TestCase(1, -2, 0, 0, -2, -1)]
    [TestCase(12, 19, 11, 21, 9, 20)]
    public void Rot270Test(int px, int py, int ox, int oy, int ex, int ey)
    {
        Day06.Rot270(new Point2(px, py), new Point2(ox, oy)).Should().Be(new Point2(ex, ey));
    }

    [Test]
    [TestCase(0, 0, 0, 0, 0, 0)]
    [TestCase(1, 1, 0, 0, 1, -1)]
    [TestCase(1, -2, 0, 0, 1, 2)]
    [TestCase(12, 19, 11, 21, 12, 23)]
    public void FlipHTest(int px, int py, int ox, int oy, int ex, int ey)
    {
        Day06.FlipH(new Point2(px, py), new Point2(ox, oy)).Should().Be(new Point2(ex, ey));
    }
}
