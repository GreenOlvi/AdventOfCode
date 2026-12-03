namespace AOC2026Tests.Puzzles;

public class Day03Test
{
    private static readonly TestCaseData[] _testInputs1 = [
        new("""
#...#
.....
.....
.....
#...#
""", 1),

        new("""
.#..#
.....
.....
.#..#
.....
""", 1),

        new("""
.....
.....
.##..
.##..
.....
""", 1),

        new("""
#.###
.##.#
##.##
.#.#.
.##.#
""", 1),

        new("""
#..#
.##.
.##.
#..#
""", 2),

        new("""
#...#
.....
..#.#
.....
#.#.#
""", 2),

        new("""
#...#..
.......
..#...#
.......
#...#..
.......
..#...#
""", 2),

        new("""
.##..
.##.#
.....
#.##.
..##.
""", 2),

        new("""
#.#.#
.....
#.#.#
.....
#.#.#
""", 5),

        new("""
#####
#####
#####
#####
#####
""", 30)];

    private static readonly TestCaseData[] _testInputs2 = [
        new("""
#...#
.....
.....
.....
#...#
""", 1),

        new("""
.#...
....#
.....
#....
...#.
""", 1),

        new("""
..#..
.....
#...#
.....
..#..
""", 1),

        new("""
....#..
.......
#......
.......
......#
.......
..#....
""", 1),

        new("""
#..#..#
.......
.......
#..#..#
.......
.......
#..#..#
""", 6),

        new("""
..#....
....#..
.#....#
...#...
#....#.
..#....
....#..
""", 6),

        new("""
#.###
.##.#
##.##
.#.#.
.##.#
""", 5),

        new("""
#######
#######
#######
#######
#######
#######
#######
""", 196),
    ];

    [TestCaseSource(nameof(_testInputs1))]
    public void Solve1_1Test(string input, int expectedCount)
    {
        var day = new Day03(input.Split("\n", StringSplitOptions.TrimEntries));
        _ = day.Solve1().Should().Be(expectedCount);
    }

    [TestCaseSource(nameof(_testInputs2))]
    public void Solve2Test(string input, int expectedCount)
    {
        var day = new Day03(input.Split("\n", StringSplitOptions.TrimEntries));
        _ = day.Solve2().Should().Be(expectedCount);
    }
}
