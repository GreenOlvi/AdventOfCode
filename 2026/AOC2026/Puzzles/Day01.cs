namespace AOC2026.Puzzles;

public class Day01 : CustomBaseProblem<long>
{
    private readonly int[] _input;

    public Day01()
    {
        _input = [.. ReadLinesFromFile().ParseLines<int>()];
    }

    public Day01(IEnumerable<string> lines)
    {
        _input = [.. lines.ParseLines<int>()];
    }

    private static Dictionary<int, int> FrequencyDictionary(IEnumerable<int> input)
    {
        var dict = new Dictionary<int, int>();
        foreach (var i in input)
        {
            if (!dict.TryGetValue(i, out int value))
            {
                value = 0;
                dict.Add(i, value);
            }
            dict[i] = ++value;
        }
        return dict;
    }

    public override long Solve1() =>
        FrequencyDictionary(_input)
            .OrderByDescending(kv => kv.Value)
            .Select(kv => kv.Key)
            .Take(3)
            .Product();

    public override long Solve2() =>
        FrequencyDictionary(_input)
            .OrderBy(kv => kv.Value)
            .Select(kv => kv.Key)
            .Take(3)
            .Product();
}
