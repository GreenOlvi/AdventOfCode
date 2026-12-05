namespace AOC2026Tests.Puzzles;

public class Day05Test
{
    private static readonly string _testInput1 = """
[9] [*9] [/2] [1->9] [oct] [bksp]
""";

    [Test]
    public void ParseTest()
    {
        var result = Day05.ParseInput(_testInput1);
        result.Should().BeEquivalentTo(
            new Day05.Button[] {
                new Day05.Digit(9),
                new Day05.MultiplyBy(9),
                new Day05.DivideBy(2),
                new Day05.Replace('1', '9'),
                new Day05.Oct(),
                new Day05.Bksp(),
            });
    }

    [Test]
    [TestCase(0, 3, 3)]
    [TestCase(3, 3, 33)]
    public void DigitTest(long display, long input, long expected)
    {
        Day05.Press(new Day05.Display(display), new Day05.Digit(input)).Value.Should().Be(expected);
    }

    [Test]
    [TestCase(0, 11, 0)]
    [TestCase(123, 11, 1353)]
    public void MultiplyByTest(long display, long input, long expected)
    {
        Day05.Press(new Day05.Display(display), new Day05.MultiplyBy(input)).Value.Should().Be(expected);
    }

    [Test]
    [TestCase(118, 7, 16)]
    [TestCase(16, 7, 2)]
    public void DivideByTest(long display, long input, long expected)
    {
        Day05.Press(new Day05.Display(display), new Day05.DivideBy(input)).Value.Should().Be(expected);
    }

    [Test]
    [TestCase(101, '1', '8', 808)]
    public void Replace(long display, char from, char to, long expected)
    {
        Day05.Press(new Day05.Display(display), new Day05.Replace(from, to)).Value.Should().Be(expected);
    }

    [Test]
    [TestCase(123, 173)]
    [TestCase(173, 255)]
    public void OctTest(long input, long expected)
    {
        Day05.Press(new Day05.Display(input), new Day05.Oct()).Value.Should().Be(expected);
    }

    [Test]
    [TestCase(26, 2)]
    [TestCase(2, 0)]
    [TestCase(0, 0)]
    public void BkspTest(long input, long expected)
    {
        Day05.Press(new Day05.Display(input), new Day05.Bksp()).Value.Should().Be(expected);
    }

    [Test]
    public void Solve1Test()
    {
        var day = new Day05(_testInput1.Split("\n", StringSplitOptions.TrimEntries));
        _ = day.Solve1().Should().Be(4268);
    }

    [Test]
    public void Solve2Test()
    {
        var day = new Day05(_testInput1.Split("\n", StringSplitOptions.TrimEntries));
        _ = day.Solve2().Should().Be(35332647);
    }
}
