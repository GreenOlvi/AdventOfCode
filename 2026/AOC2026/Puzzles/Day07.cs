using System.Text.RegularExpressions;

namespace AOC2026.Puzzles;

public partial class Day07 : CustomBaseProblem<string>
{
    private readonly Dictionary<Label, Location[]> _locations;

    public Day07()
    {
        _locations = ParseInput(ReadLinesFromFile());
    }

    public Day07(IEnumerable<string> lines)
    {
        _locations = ParseInput(lines);
    }

    private static Dictionary<Label, Location[]> ParseInput(IEnumerable<string> lines)
    {
        var dict = new Dictionary<Label, List<Location>>();
        foreach (var (label, location) in lines.SelectMany(ParseLine))
        {
            if (!dict.TryGetValue(label, out var locs))
            {
                locs = [location];
                dict[label] = locs;
            }
            else
            {
                locs.Add(location);
            }
        }
        return dict.Select(static kv => (kv.Key, kv.Value.ToArray()))
            .ToDictionary();
    }

    [GeneratedRegex(@"^(?<label>\w+) is at (?<x>[+-]?\d+),(?<y>[+-]?\d+)$")]
    private static partial Regex DirectPattern { get; }

    [GeneratedRegex(@"^(?<label>\w+) is (?<x>[+-]?\d+),(?<y>[+-]?\d+) from (?<other_label>\w+)$")]
    private static partial Regex RelativePattern { get; }

    [GeneratedRegex(@"^(?<label>\w+) is between (?<label_a>\w+) and (?<label_b>\w+)$")]
    private static partial Regex BetweenPattern { get; }

    private static (Label Label, Location Location)[] ParseLine(string line)
    {
        var directMatch = DirectPattern.Match(line);
        if (directMatch.Success)
        {
            var label = directMatch.Groups["label"].Value;
            var x = directMatch.Groups["x"].Value.ToLong();
            var y = directMatch.Groups["y"].Value.ToLong();
            return [(new Label(label), new DirectLocation(new Point2Double(x, y)))];
        }

        var relativeMatch = RelativePattern.Match(line);
        if (relativeMatch.Success)
        {
            var label = new Label(relativeMatch.Groups["label"].Value);
            var x = relativeMatch.Groups["x"].Value.ToLong();
            var y = relativeMatch.Groups["y"].Value.ToLong();
            var offset = new Point2Double(x, y);
            var otherLabel = new Label(relativeMatch.Groups["other_label"].Value);
            return [
                (label, new RelativeLocation(offset, otherLabel)),
                (otherLabel, new RelativeLocation(offset * -1, label)),
            ];
        }

        var betweenMatch = BetweenPattern.Match(line);
        if (betweenMatch.Success)
        {
            var label = new Label(betweenMatch.Groups["label"].Value);
            var labelA = new Label(betweenMatch.Groups["label_a"].Value);
            var labelB = new Label(betweenMatch.Groups["label_b"].Value);
            return [
                (label, new BetweenLocation(labelA, labelB)),
                (labelA, new ThirdInLine(label, labelB)),
                (labelB, new ThirdInLine(label, labelA)),
            ];
        }

        throw new InvalidDataException($"Could not match line [{line}]");
    }

    public readonly record struct Label(string Name)
    {
        public override string ToString() => $"[{Name}]";
    }

    public readonly record struct DirectLocation(Point2Double Position);
    public readonly record struct RelativeLocation(Point2Double Offset, Label Label);
    public readonly record struct BetweenLocation(Label A, Label B);
    public readonly record struct ThirdInLine(Label M, Label A);
    public readonly union Location(DirectLocation, RelativeLocation, BetweenLocation, ThirdInLine)
    {
        public override string ToString() => Value?.ToString() ?? string.Empty;
    }

    private class LocationSolver(Dictionary<Label, Location[]> Locations)
    {
        private readonly record struct Unknown;
        private readonly record struct CantSolve;
        private readonly record struct Waiting;
        private readonly record struct Solved(Point2Double Postion);
        private readonly union SolveStatus(Unknown, CantSolve, Waiting, Solved)
        {
            public override string ToString() => Value?.ToString() ?? string.Empty;
        }

        private readonly Dictionary<Label, Location[]> _locations = Locations;
        private readonly Dictionary<Label, SolveStatus> _labelPositions = [];

        public Point2Double GetPosition(Label label)
        {
            var status = GetSolveStatus(label);
            if (status is Solved s)
            {
                return s.Postion;
            }

            var result = SolveFor(label);

            if (result is Solved rs)
            {
                return rs.Postion;
            }

            throw new InvalidOperationException($"Could not solve {label}");
        }

        private SolveStatus GetSolveStatus(Label label)
        {
            if (!_labelPositions.TryGetValue(label, out var status))
            {
                status = new Unknown();
                _labelPositions[label] = status;
            }
            return status;
        }

        public void PrintStatus(int depth = 0)
        {
            Console.WriteLine($"{Indent(depth)}Solve status:");
            foreach (var kv in _labelPositions.OrderBy(static p => p.Key.Name))
            {
                Console.WriteLine($"{Indent(depth)}  {kv.Key} => {kv.Value}");
            }
            Console.WriteLine();
        }

        private SolveStatus SolveFor(Label label, int depth = 0)
        {
            var status = GetSolveStatus(label);
            Console.WriteLine($"{Indent(depth)}Label {label}: {status}");

            if (status is Solved or CantSolve)
            {
                return status;
            }

            if (status is Waiting)
            {
                return new CantSolve();
            }

            _labelPositions[label] = new Waiting();

            var locations = _locations[label];
            Console.WriteLine($"{Indent(depth)} {string.Join(" or ", locations)}");

            foreach (var loc in locations)
            {
                Console.WriteLine($"{Indent(depth)} {loc}");

                if (loc is DirectLocation d)
                {
                    Console.WriteLine($"{Indent(depth)} {d}");
                    _labelPositions[label] = new Solved(d.Position);
                    return _labelPositions[label];
                }

                if (loc is RelativeLocation r)
                {
                    var rStatus = SolveFor(r.Label, depth + 1);
                    Console.WriteLine($"{Indent(depth)}  {r.Label} - {rStatus}");

                    if (rStatus is Solved s)
                    {
                        _labelPositions[label] = new Solved(s.Postion + r.Offset);
                        return _labelPositions[label];
                    }
                    else if (rStatus is CantSolve)
                    {
                        continue;
                    }
                    else
                    {
                        throw new NotImplementedException();
                    }
                }

                if (loc is BetweenLocation b)
                {
                    var aS = SolveFor(b.A, depth + 1);
                    Console.WriteLine($"{Indent(depth)}  {b.A} - {aS}");

                    var bS = SolveFor(b.B, depth + 1);
                    Console.WriteLine($"{Indent(depth)}  {b.B} - {bS}");

                    if (aS is Solved aSolved && bS is Solved bSolved)
                    {
                        var pos = (aSolved.Postion + bSolved.Postion) * .5;
                        _labelPositions[label] = new Solved(pos);
                        return _labelPositions[label];
                    }
                    else if (aS is CantSolve || bS is CantSolve)
                    {
                        continue;
                    }
                    else
                    {
                        throw new NotImplementedException();
                    }
                }

                if (loc is ThirdInLine t)
                {
                    var mS = SolveFor(t.M);
                    Console.WriteLine($"{Indent(depth)}  {t.M} - {mS}");

                    var aS = SolveFor(t.A);
                    Console.WriteLine($"{Indent(depth)}  {t.A} - {aS}");

                    if (aS is Solved aSolved && mS is Solved mSolved)
                    {
                        var pos = (mSolved.Postion * 2) - aSolved.Postion;
                        _labelPositions[label] = new Solved(pos);
                        return _labelPositions[label];
                    }
                    else if (aS is CantSolve || mS is CantSolve)
                    {
                        continue;
                    }
                    else
                    {
                        throw new NotImplementedException();
                    }
                }
            }

            var newStatus = new CantSolve();
            // _labelPositions[label] = new Unknown();
            return newStatus;
        }

        private static string Indent(int depth) => Enumerable.Range(0, depth).Aggregate(string.Empty, static (s, _) => s + "\t");
    }

    public override string Solve1()
    {
        var solver = new LocationSolver(_locations);
        var pos = solver.GetPosition(new Label("SHOVEL"));

        return $"{pos.X},{pos.Y}";
    }

    public override string Solve2()
    {
        var solver = new LocationSolver(_locations);
        var pos = solver.GetPosition(new Label("X"));

        return $"{pos.X},{pos.Y}";
    }
}
