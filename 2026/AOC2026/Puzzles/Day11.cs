using System.Text.RegularExpressions;

namespace AOC2026.Puzzles;

public partial class Day11 : CustomBaseProblem<long>
{
    private const int ItemNumber = 2026;
    private readonly IInstruction[] _instructions;

    public Day11()
    {
        _instructions = [.. ParseInput(ReadLinesFromFile())];
    }

    public Day11(IEnumerable<string> lines)
    {
        _instructions = [.. ParseInput(lines)];
    }

    private IEnumerable<IInstruction> ParseInput(IEnumerable<string> lines) => lines.Select(ParseLine);

    [GeneratedRegex(@"^acc = acc \+ (?<a>-?\d+)(?<cond> if acc (?<gtlt>[><]) (?<thresh>-?\d+))?$")]
    private static partial Regex SumPattern { get; }

    [GeneratedRegex(@"^acc = (?<a>-?\d+) - acc(?<cond> if acc (?<gtlt>[><]) (?<thresh>-?\d+))?$")]
    private static partial Regex SubPattern { get; }

    private IInstruction ParseLine(string line)
    {
        var sumMatch = SumPattern.Match(line);
        if (sumMatch.Success)
        {
            var a = sumMatch.Groups["a"].Value.ToLong();
            var i = new Add(a);

            if (sumMatch.Groups["cond"].Success)
            {
                return WrapCondition(i, sumMatch.Groups["gtlt"].Value, sumMatch.Groups["thresh"].Value.ToLong());
            }
            else
            {
                return i;
            }
        }

        var subMatch = SubPattern.Match(line);
        if (subMatch.Success)
        {
            var a = subMatch.Groups["a"].Value.ToLong();
            var i = new SubFrom(a);

            if (subMatch.Groups["cond"].Success)
            {
                return WrapCondition(i, subMatch.Groups["gtlt"].Value, subMatch.Groups["thresh"].Value.ToLong());
            }
            else
            {
                return i;
            }
        }

        throw new InvalidDataException($"Line does not match anything [{line}]");
    }

    private static Conditional WrapCondition(IInstruction i, string gtlt, long threshold) => gtlt switch
    {
        "<" => new Conditional(i, acc => acc < threshold, $"acc < {threshold}"),
        ">" => new Conditional(i, acc => acc > threshold, $"acc > {threshold}"),
        _ => throw new InvalidDataException($"Invalid value of {nameof(gtlt)}: [{gtlt}]"),
    };

    private interface IInstruction
    {
        long Run(long acc);
    }

    private class Add(long A) : IInstruction
    {
        public long Run(long acc) => acc + A;
        public override string ToString() => $"acc = acc + {A}";
    }

    private class SubFrom(long A) : IInstruction
    {
        public long Run(long acc) => A - acc;
        public override string ToString() => $"acc = {A} - acc";
    }

    private class Conditional(IInstruction Instruction, Func<long, bool> Predictate, string Text) : IInstruction
    {
        public long Run(long acc) => Predictate(acc) ? Instruction.Run(acc) : acc;
        public override string ToString() => $"{Instruction} if {Text}";
    }

    public override long Solve1()
    {
        long acc = ItemNumber;
        foreach (var i in _instructions)
        {
            acc = i.Run(acc);
        }
        return acc;
    }

    public override long Solve2()
    {
        return default;
    }
}
