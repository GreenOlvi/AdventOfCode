using System.Text.RegularExpressions;

namespace AOC2026.Puzzles;

public class Day08 : CustomBaseProblem<string>
{
    private readonly Input _input;

    public Day08()
    {
        _input = ParseInput(ReadLinesFromFile());
    }

    public Day08(IEnumerable<string> lines)
    {
        _input = ParseInput(lines);
    }

    private static readonly Regex InputPattern = new(@"^Seed: (?<seed>\w+)\nPassword start: (?<start>\d+)\nPassword length: (?<length>\d+)$", RegexOptions.Multiline);

    private static Input ParseInput(IEnumerable<string> lines)
    {
        var match = InputPattern.Match(string.Join("\n", lines));
        if (!match.Success)
        {
            throw new InvalidDataException("Input does not match the pattern");
        }

        var seed = match.Groups["seed"].Value;
        var start = match.Groups["start"].Value.ToLong();
        var length = match.Groups["length"].Value.ToLong();

        return new Input
        {
            Seed = seed,
            PasswordStart = start,
            PasswordLength = length,
        };
    }

    private record Input
    {
        public required string Seed { get; init; }
        public required long PasswordStart { get; init; }
        public required long PasswordLength { get; init; }
    }

    private static long LengthAfterStep(int n, int s) => (n * (n + 1) / 2) + s;

    private static StringBuilder ExtendSeed(StringBuilder seed, int step)
    {
        if (step < 1)
        {
            return seed;
        }

        if (seed.Length < 2 * step)
        {
            throw new InvalidOperationException("Not enough seed letters");
        }

        for (var i = 0; i < step; i++)
        {
            var idx = 2 * (step - 1) - i;
            var c = seed[idx];
            seed.Append(c);
        }

        return seed;
    }

    private static string ExtendSeedMultipleSteps(string seed, int steps)
    {
        var sb = new StringBuilder(seed);
        for (var i = 1; i <= steps; i++)
        {
            sb = ExtendSeed(sb, i);
        }
        return sb.ToString();
    }

    private static string GetPassword(string seed, int start, int length)
    {
        var end = start + length;
        var steps = Enumerable.Range(1, start).First(n => LengthAfterStep(n, seed.Length) > end);
        var seedExt = ExtendSeedMultipleSteps(seed, steps);

        // Console.WriteLine($"Seed={seed}; Start={start}; Length={length}; Steps={steps}; LAS={LengthAfterStep(steps, seed.Length)}; End={end}");
        // Console.WriteLine($"SeedExt={seedExt} ({seedExt.Length})");

        var password = seedExt[(start - 1)..(end - 1)];

        return password;
    }

    private static string GetPassword(string seed, long start, long length)
    {
        return string.Empty;
    }

    public override string Solve1() =>
        GetPassword(_input.Seed, (int)_input.PasswordStart, (int)_input.PasswordLength);

    public override string Solve2() =>
        GetPassword(_input.Seed, _input.PasswordStart + 100_000_000_000_000, _input.PasswordLength);
}
