namespace AOC2026.Puzzles;

public class Day02 : CustomBaseProblem<long>
{
    private readonly string _program;

    public Day02()
    {
        _program = ReadLinesFromFile().First();
    }

    public Day02(IEnumerable<string> lines)
    {
        _program = lines.First();
    }

    private enum Waypoint : int
    {
        r = 0,
        o,
        y,
        g,
        b,
        v
    }

    private const int N = 6;

    private static IEnumerable<Waypoint> ParseProgram(string input)
    {
        for (var i = 0; i < input.Length; i++)
        {
            if (Enum.TryParse<Waypoint>([input[i]], out var w))
            {
                yield return w;
            }
            else
            {
                throw new InvalidDataException($"Invalid waypoint [{input[i]}]");
            }
        }
    }

    private static long Distance(Waypoint from, Waypoint to)
    {
        var diff = (int)to - (int)from;
        return diff > 0 ? diff : diff + N;
    }

    public override long Solve1()
    {
        var distance = 0L;
        var currentWaypoint = Waypoint.r;

        foreach (var w in ParseProgram(_program))
        {
            distance += Distance(currentWaypoint, w);
            currentWaypoint = w;
        }

        return distance;
    }

    private static Dictionary<Waypoint, long> FrequencyDictionary(IEnumerable<Waypoint> input)
    {
        var dict = new Dictionary<Waypoint, long>();
        foreach (var i in input)
        {
            if (!dict.TryGetValue(i, out long value))
            {
                value = 0;
                dict.Add(i, value);
            }
            dict[i] = ++value;
        }
        return dict;
    }

    public override long Solve2()
    {
        var distance = 0L;
        var currentWaypoint = Waypoint.r;

        var program = FrequencyDictionary(ParseProgram(_program));

        while (program.Count != 0)
        {
            if (program.TryGetValue(currentWaypoint, out var count))
            {
                distance += count * N;
                program.Remove(currentWaypoint);
            }

            if (program.Count == 0)
            {
                break;
            }

            var next = program.Keys.MaxBy(w => Distance(currentWaypoint, w));
            distance += Distance(currentWaypoint, next);
            currentWaypoint = next;

            program[next]--;
            if (program[next] == 0)
            {
                program.Remove(next);
            }
        }

        return distance;
    }
}
