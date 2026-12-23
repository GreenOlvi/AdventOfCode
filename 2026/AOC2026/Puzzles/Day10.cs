namespace AOC2026.Puzzles;

public class Day10 : CustomBaseProblem<long>
{
    private readonly GridRow[] _rows;

    public Day10()
    {
        _rows = [.. ParseInput(ReadLinesFromFile())];
    }

    public Day10(IEnumerable<string> lines)
    {
        _rows = [.. ParseInput(lines)];
    }

    private static IEnumerable<GridRow> ParseInput(IEnumerable<string> lines)
    {
        foreach (var row in lines.SplitGroups())
        {
            yield return ParseGridRow(row);
        }
    }

    private static GridRow ParseGridRow(string[] row)
    {
        var grid = new HashGrid<bool>();
        var robots = new List<Point2>();
        var shelters = new List<Point2>();

        var y = -1;
        foreach (var line in row)
        {
            var x = -1;
            foreach (var c in line)
            {
                var p = new Point2(x, y);
                if (c == '.')
                {
                    grid[p] = true;
                }
                else if (c == '@')
                {
                    robots.Add(p);
                    grid[p] = true;
                }
                else if (c == 'S')
                {
                    shelters.Add(p);
                    grid[p] = true;
                }
                x++;
            }
            y++;
        }

        return new GridRow
        {
            Grid = grid,
            Robots = [.. robots],
            Shelters = [.. shelters],
        };
    }

    private class GridRow
    {
        public required HashGrid<bool> Grid { get; init; }
        public required Point2[] Robots { get; init; }
        public required Point2[] Shelters
        {
            get => [.. _shelters.OrderBy(static p => p.X)];
            init => _shelters = [.. value];
        }

        private HashSet<Point2> _shelters = [];

        public bool IsShelter(Point2 position) => _shelters.Contains(position);
    }

    private static readonly Direction[] Directions = [Direction.Up, Direction.Right, Direction.Down, Direction.Left];

    readonly record struct RobotState(Point2 Position, int Steps);

    private static long SolveRobot(GridRow row, int robotId)
    {
        var visited = new HashSet<Point2>();

        var queue = new Queue<RobotState>();
        queue.Enqueue(new RobotState(row.Robots[robotId], 0));

        var found = false;
        RobotState endState = default;

        while (queue.TryDequeue(out var s))
        {
            if (visited.Contains(s.Position))
            {
                continue;
            }

            visited.Add(s.Position);

            if (row.IsShelter(s.Position))
            {
                found = true;
                endState = s;
                break;
            }

            foreach (var d in Directions)
            {
                var newPos = s.Position.Move(d);
                if (row.Grid[newPos])
                {
                    queue.Enqueue(new RobotState(newPos, s.Steps + 1));
                }
            }
        }

        if (found)
        {
            return endState.Steps;
        }

        throw new InvalidOperationException("Shelter not found");
    }

    private static HashGrid<int> BuildShelterDistanceMap(GridRow row)
    {
        var dist = new HashGrid<int>(int.MaxValue);

        foreach (var shelter in row.Shelters)
        {
            var queue = new Queue<(Point2 Position, int Distance)>();
            queue.Enqueue((shelter, 0));

            while (queue.TryDequeue(out var pair))
            {
                if (dist[pair.Position] <= pair.Distance)
                {
                    continue;
                }

                dist[pair.Position] = pair.Distance;

                var newDist = pair.Distance + 1;
                foreach (var d in Directions)
                {
                    var newPos = pair.Position.Move(d);
                    if (row.Grid[newPos] && dist[newPos] > newDist)
                    {
                        queue.Enqueue((newPos, newDist));
                    }
                }
            }
        }

        return dist;
    }

    readonly record struct RobotsState(Point2[] Positions, int Steps, int PositionsKey);

    private static int GetPositionsKey(ReadOnlySpan<Point2> positions)
    {
        var hash = new HashCode();
        for (var i = 0; i < positions.Length; i++)
        {
            hash.Add(positions[i]);
        }

        return hash.ToHashCode();
    }

    private static long SolveRowBroadcast(GridRow row)
    {
        var dist = BuildShelterDistanceMap(row);

        long Heuristics(Point2[] robots, int steps)
        {
            var maxDist = 0;
            for (var i = 0; i < robots.Length; i++)
            {
                var d = dist[robots[i]];
                if (d > maxDist)
                {
                    maxDist = d;
                }
            }
            return steps + maxDist;
        }

        var goal = GetPositionsKey(row.Shelters);
        var visited = new Dictionary<int, long>();

        var queue = new PriorityQueue<RobotsState, long>();
        queue.Enqueue(new RobotsState(row.Robots, 0, GetPositionsKey(row.Robots)), Heuristics(row.Robots, 0));

        var found = false;
        var currentLowestSteps = long.MaxValue;

        while (queue.TryDequeue(out var s, out _))
        {
            if (s.Steps >= currentLowestSteps)
            {
                continue;
            }

            var pos = s.PositionsKey;
            if (visited.TryGetValue(pos, out var lastSteps) && lastSteps <= s.Steps)
            {
                continue;
            }

            visited[pos] = s.Steps;

            if (pos == goal)
            {
                found = true;
                currentLowestSteps = s.Steps;
                break;
            }

            var newSteps = s.Steps + 1;
            foreach (var d in Directions)
            {
                var newPos = new Point2[row.Robots.Length];
                for (var i = 0; i < row.Robots.Length; i++)
                {
                    var newP = s.Positions[i].Move(d);
                    newPos[i] = row.Grid[newP] ? newP : s.Positions[i];
                }

                var newPosKey = GetPositionsKey(newPos);
                if (newPosKey == pos || (visited.TryGetValue(newPosKey, out var newPosLastSteps) && newPosLastSteps <= newSteps))
                {
                    continue;
                }

                queue.Enqueue(new RobotsState(newPos, s.Steps + 1, newPosKey), Heuristics(newPos, newSteps));
            }
        }

        if (found)
        {
            return currentLowestSteps;
        }

        throw new InvalidOperationException("Shelter not found");
    }

    private static long SolveRow(GridRow row) =>
        Enumerable.Range(0, row.Robots.Length)
            .Sum(i => SolveRobot(row, i));

    public override long Solve1() => _rows.Product(SolveRow);

    public override long Solve2() => _rows.Product(SolveRowBroadcast);
}
