namespace AOC2026.Puzzles;

public class Day04 : CustomBaseProblem<long>
{
    private readonly string[] _lines;

    public Day04()
    {
        _lines = [.. ReadLinesFromFile()];
    }

    public Day04(IEnumerable<string> lines)
    {
        _lines = [.. lines];
    }

    public static long FindCost(string line)
    {
        var lettersAndIndexes = line.Select((c, i) => (c, i))
            .Where(p => p.c != '?')
            .ToArray();

        if (lettersAndIndexes.Length < 2)
        {
            return 1;
        }

        for (var c = 1; c <= line.Length; c++)
        {
            var groups = lettersAndIndexes.GroupBy(p => p.i % c).ToArray();
            if (groups.All(GroupContainsSameLetter))
            {
                return c;
            }
        }

        throw new InvalidOperationException($"Can't find cost for: [{line}]");
    }

    private static bool GroupContainsSameLetter(IGrouping<int, (char c, int i)> grouping)
    {
        if (grouping.Count() == 1)
        {
            return true;
        }

        var first = grouping.First().c;
        foreach (var (c, _) in grouping.Skip(1))
        {
            if (first != c)
            {
                return false;
            }
        }

        return true;
    }

    public override long Solve1() => _lines.Sum(FindCost);

    public override long Solve2() => FindCost(string.Join(string.Empty, _lines));
}
