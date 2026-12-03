namespace AOC2026.Puzzles;

public class Day03 : CustomBaseProblem<long>
{
    private readonly HashGrid<bool> _input;

    public Day03()
    {
        _input = ParseInput(ReadLinesFromFile());
    }

    public Day03(IEnumerable<string> lines)
    {
        _input = ParseInput(lines);
    }

    private static HashGrid<bool> ParseInput(IEnumerable<string> lines)
    {
        var grid = new HashGrid<bool>();
        var y = 0;
        foreach (var line in lines)
        {
            var x = 0;
            foreach (var c in line)
            {
                if (c == '#')
                {
                    grid[(x, y)] = true;
                }
                x++;
            }
            y++;
        }
        return grid;
    }

    private static IEnumerable<Point2> GetTrueTillEndOfLine(HashGrid<bool> grid, Point2 point)
    {
        var end = grid.MaxX;
        for (var x = point.X + 1; x <= end; x++)
        {
            var p = new Point2(x, point.Y);
            if (!grid[p])
            {
                continue;
            }
            yield return p;
        }
    }

    private static IEnumerable<Point2> GetTrueRightAndDown(HashGrid<bool> grid, Point2 point)
        => grid.Where(p => p.Position.X > point.X && p.Position.Y >= point.Y).Select(p => p.Position);

    public override long Solve1()
    {
        var count = 0;

        foreach (var (p1, _) in _input)
        {
            foreach (var p2 in GetTrueTillEndOfLine(_input, p1))
            {
                var down = new Point2(0, p2.X - p1.X);
                if (_input[p1 + down] && _input[p2 + down])
                {
                    count++;
                }
            }
        }

        return count;
    }

    public override long Solve2()
    {
        var count = 0;

        foreach (var (p1, _) in _input)
        {
            foreach (var p2 in GetTrueRightAndDown(_input, p1))
            {
                var down = new Point2(p1.Y - p2.Y, p2.X - p1.X);
                if (_input[p1 + down] && _input[p2 + down])
                {
                    count++;
                }
            }
        }

        return count;
    }
}
