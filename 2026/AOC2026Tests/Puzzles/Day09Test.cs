namespace AOC2026Tests.Puzzles;

public class Day09Test
{
    private static readonly TestCaseData[] _testInputs = [
    new TestCaseData("""
...#..
......
F...F.
L..7..
......
...#..
""", 290521L, 662985L),

    new TestCaseData("""
F-7
|#|
L-J
""", 50104L, 50104L),

    new TestCaseData("""
..........
.|.F..|...
..|....-..
...L.F-..J
L...#...-.
.....-...|
..7#L..|..
|.........
..||..-.-.
..........
""", 1853455L, 2663193L)
];

    [Test]
    [TestCaseSource(nameof(_testInputs))]
    public void Solve1Test(string input, long expected1, long expected2)
    {
        var day = new Day09(input.Split("\n", StringSplitOptions.TrimEntries));
        _ = day.Solve1().Should().Be(expected1);
    }

    [Test]
    [TestCaseSource(nameof(_testInputs))]
    public void Solve2Test(string input, long expected1, long expected2)
    {
        var day = new Day09(input.Split("\n", StringSplitOptions.TrimEntries));
        _ = day.Solve2().Should().Be(expected2);
    }
}
