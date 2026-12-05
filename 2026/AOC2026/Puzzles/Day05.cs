using System.Text.RegularExpressions;

namespace AOC2026.Puzzles;

public partial class Day05 : CustomBaseProblem<long>
{
    private readonly Button[] _buttons;

    public Day05()
    {
        _buttons = [.. ParseInput(ReadLinesFromFile().First())];
    }

    public Day05(IEnumerable<string> lines)
    {
        _buttons = [.. ParseInput(lines.First())];
    }

    public static IEnumerable<Button> ParseInput(string input)
        => input.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.RemoveEmptyEntries)
            .Select(ParseButton);

    [GeneratedRegex(@"^\[(?<digit>\d)\]$")]
    private static partial Regex DigitPattern { get; }

    [GeneratedRegex(@"^\[\*(?<number>\d+)\]$")]
    private static partial Regex MultiplyPattern { get; }

    [GeneratedRegex(@"^\[\/(?<number>\d+)\]$")]
    private static partial Regex DividePattern { get; }

    [GeneratedRegex(@"^\[(?<from>\d)->(?<to>\d)\]$")]
    private static partial Regex ReplacePattern { get; }

    [GeneratedRegex(@"^\[oct\]$")]
    private static partial Regex OctPattern { get; }

    [GeneratedRegex(@"^\[bksp\]$")]
    private static partial Regex BkspPattern { get; }

    private static Button ParseButton(string input)
    {
        var digitMatch = DigitPattern.Match(input);
        if (digitMatch.Success)
        {
            var val = digitMatch.Groups["digit"].Value.ToLong();
            return new Digit(val);
        }

        var multiplyMatch = MultiplyPattern.Match(input);
        if (multiplyMatch.Success)
        {
            var val = multiplyMatch.Groups["number"].Value.ToInt();
            return new MultiplyBy(val);
        }

        var divideMatch = DividePattern.Match(input);
        if (divideMatch.Success)
        {
            var val = divideMatch.Groups["number"].Value.ToInt();
            return new DivideBy(val);
        }

        var replaceMatch = ReplacePattern.Match(input);
        if (replaceMatch.Success)
        {
            var from = replaceMatch.Groups["from"].Value[0];
            var to = replaceMatch.Groups["to"].Value[0];
            return new Replace(from, to);
        }

        if (OctPattern.IsMatch(input))
        {
            return new Oct();
        }

        if (BkspPattern.IsMatch(input))
        {
            return new Bksp();
        }

        throw new InvalidDataException($"Could not parse input '{input}'");
    }

    public record class None;
    public record class Some<T>(T Value);
    public readonly union Option<T>(None, Some<T>);

    public readonly record struct Digit
    {
        public Digit(long value)
        {
            if (value < 0 || value > 9)
            {
                throw new InvalidDataException($"Digit value should be single digit [{value}]");
            }
            Value = value;
        }

        public readonly long Value;
        public override string ToString() => $"[{Value}]";
    };

    public readonly record struct MultiplyBy(long Value)
    {
        public override string ToString() => $"[*{Value}]";
    }

    public readonly record struct DivideBy(long Value)
    {
        public override string ToString() => $"[/{Value}]";
    }

    public readonly record struct Replace(char From, char To)
    {
        public override string ToString() => $"[{From}->{To}]";
    }

    public readonly record struct Oct
    {
        public override string ToString() => "[oct]";
    }

    public readonly record struct Bksp
    {
        public override string ToString() => "[bksp]";
    }

    public readonly union Button(Digit, MultiplyBy, DivideBy, Replace, Oct, Bksp)
    {
        public override string ToString() => Value?.ToString() ?? string.Empty;
    }

    public readonly record struct Display(long Value)
    {
        public override string ToString() => Value.ToString();
    }

    public static Display Press(Display display, Button button)
    {
        var newValue = button switch
        {
            Digit d => display.Value * 10 + d.Value,
            MultiplyBy m => display.Value * m.Value,
            DivideBy d => display.Value / d.Value,
            Replace r => display.Value.ToString().Replace(r.From, r.To).ToLong(),
            Oct => ToOct(display.Value),
            Bksp => DoBksp(display.Value),
        };
        return new Display(newValue);
    }

    private static long ToOct(long value)
    {
        long newValue = 0L;
        long mul = 1;
        while (value > 0)
        {
            newValue += mul * (value % 8);
            value /= 8;
            mul *= 10;
        }
        return newValue;
    }

    private static long DoBksp(long value)
    {
        if (value == 0)
        {
            return 0;
        }
        return value / 10;
    }

    readonly record struct State(Display Display, int Pass);

    public override long Solve1()
    {
        var uniqueValues = new HashSet<Display> { new(0) };

        var visited = new HashSet<State>();
        var queue = new Queue<State>();
        queue.Enqueue(new State(new(0), 0));

        while (queue.Count != 0)
        {
            var state = queue.Dequeue();
            if (visited.Contains(state))
            {
                continue;
            }
            visited.Add(state);

            if (state.Pass >= 3)
            {
                continue;
            }

            foreach (var b in _buttons)
            {
                var newDisplay = Press(state.Display, b);
                uniqueValues.Add(newDisplay);

                var newState = new State(newDisplay, state.Pass + 1);
                queue.Enqueue(newState);
            }
        }

        return uniqueValues.Sum(d => d.Value);
    }

    public override long Solve2()
    {
        var uniqueValues = new HashSet<Display> { new(0) };

        var visited = new HashSet<Display>();
        var queue = new Queue<Display>();
        queue.Enqueue(new(0));

        while (queue.Count != 0)
        {
            var d = queue.Dequeue();
            if (visited.Contains(d))
            {
                continue;
            }
            visited.Add(d);

            foreach (var b in _buttons)
            {
                var newDisplay = Press(d, b);
                if (newDisplay.Value < 10000)
                {
                    uniqueValues.Add(newDisplay);
                    queue.Enqueue(newDisplay);
                }
            }
        }

        return uniqueValues.Sum(d => d.Value);
    }
}
