namespace AOC2026.Puzzles;

public class Day06 : CustomBaseProblem<long, string>
{
    private readonly Dictionary<Node, HashSet<Node>> _neighbours;
    private readonly (Node, Point2)[] _orientationCoords =
        [
            (new Node(1), new Point2(47, 30)),
            (new Node(2), new Point2(29, 59)),
            (new Node(3), new Point2(56, 35)),
        ];

    private readonly int _resultId = 2026;

    public Day06()
    {
        _neighbours = ParseInput(ReadLinesFromFile());
    }

    public Day06(IEnumerable<string> lines)
    {
        _neighbours = ParseInput(lines);
    }

    public Day06(IEnumerable<string> lines, IEnumerable<Point2> orientationCoords, int resultId)
    {
        _neighbours = ParseInput(lines);
        _orientationCoords = [.. orientationCoords.Select((p, i) => (new Node(i + 1), p))];
        _resultId = resultId;
    }

    private static Dictionary<Node, HashSet<Node>> ParseInput(IEnumerable<string> lines)
    {
        var dict = new Dictionary<Node, HashSet<Node>>();

        foreach (var line in lines)
        {
            var pairs = ParseLine(line);
            foreach (var (a, b) in pairs)
            {
                if (!dict.TryGetValue(a, out var set))
                {
                    set = [];
                    dict[a] = set;
                }

                set.Add(b);
            }
        }

        return dict;
    }

    private static IEnumerable<(Node A, Node B)> ParseLine(string line)
    {
        var ids = line.SplitAndParse<int>(['-', ',']).ToArray();

        var node = new Node(ids[0]);
        foreach (var n in ids.Skip(1).Select(i => new Node(i)))
        {
            yield return (node, n);
            yield return (n, node);
        }
    }

    public readonly record struct Node(int Id);

    private static readonly Node EmptyNode = new(0);

    private static Node GetCommonNeighbour(Dictionary<Node, HashSet<Node>> neighbours, HashGrid<Node> grid, Point2 a, Point2 b)
        => GetUnknownNeighbours(neighbours, grid, a).Intersect(GetUnknownNeighbours(neighbours, grid, b)).Single();

    private static IEnumerable<Node> GetUnknownNeighbours(Dictionary<Node, HashSet<Node>> neighbours, HashGrid<Node> grid, Point2 p)
    {
        if (grid[p] == EmptyNode)
        {
            return [];
        }

        var known = new HashSet<Node> {
            grid[p + Point2.Up],
            grid[p + Point2.Left],
            grid[p + Point2.Right],
            grid[p + Point2.Down],
            EmptyNode,
        };
        return neighbours[grid[p]].Where(n => !known.Contains(n));
    }

    private static HashGrid<Node> BuildGrid(Dictionary<Node, HashSet<Node>> neighbours)
    {
        var grid = new HashGrid<Node>();

        var corner = neighbours.First(kv => kv.Value.Count == 2).Key;
        var p = new Point2(0, 0);
        grid[p] = corner;

        var n = neighbours[corner].ToArray();
        grid[p + Point2.Right] = n[0];

        BuildFirstColumnDown(neighbours, grid, p);

        while (true)
        {
            p += Point2.Right;

            var unknownRight = GetUnknownNeighbours(neighbours, grid, p).ToArray();
            if (unknownRight.Length == 0)
            {
                break;
            }

            var right = p + Point2.Right;
            grid[right] = unknownRight[0];

            BuildColumnDown(neighbours, grid, p);
        }

        return grid;
    }

    private static void BuildColumnDown(Dictionary<Node, HashSet<Node>> neighbours, HashGrid<Node> grid, Point2 p)
    {
        while (true)
        {
            var down = p + Point2.Down;
            if (grid[down] == EmptyNode)
            {
                break;
            }

            var right = p + Point2.Right;
            var next = p + Point2.Right + Point2.Down;
            grid[next] = GetCommonNeighbour(neighbours, grid, right, down);
            p = down;
        }
    }

    private static void BuildFirstColumnDown(Dictionary<Node, HashSet<Node>> neighbours, HashGrid<Node> grid, Point2 p)
    {
        while (true)
        {
            var unknownDown = GetUnknownNeighbours(neighbours, grid, p).ToArray();
            if (unknownDown.Length == 0)
            {
                break;
            }

            var down = p + Point2.Down;
            grid[down] = unknownDown[0];

            var right = p + Point2.Right;
            var next = p + Point2.Right + Point2.Down;

            grid[next] = GetCommonNeighbour(neighbours, grid, right, down);

            p = down;
        }
    }

    private static Point2 FindPosition(HashGrid<Node> grid, Node node)
        => grid.FindTiles(t => t == node).Single();

    public static Point2 Rot0(Point2 p, Point2 _) => p;
    public static Point2 Rot90(Point2 p, Point2 o)
    {
        var d = o - p;
        return new Point2(o.X + d.Y, o.Y - d.X);
    }

    public static Point2 Rot180(Point2 p, Point2 o) => o + (o - p);

    public static Point2 Rot270(Point2 p, Point2 o)
    {
        var d = o - p;
        return new Point2(o.X - d.Y, o.Y + d.X);
    }

    public static Point2 FlipH(Point2 p, Point2 o)
    {
        var d = o - p;
        return new Point2(p.X, o.Y + d.Y);
    }

    private static Func<Point2, Point2> FindTransformation(HashGrid<Node> grid, (Node Node, Point2 Position)[] orientationCoords)
    {
        var n1 = FindPosition(grid, orientationCoords[0].Node);
        var translation = orientationCoords[0].Position - n1;
        Point2 trans(Point2 p) => p + translation;

        var o = n1 + translation;

        var rotations = new Func<Point2, Point2>[] {
            p => Rot0(p, o),
            p => Rot90(p, o),
            p => Rot180(p, o),
            p => Rot270(p, o),
            p => Rot0(FlipH(p, o), o),
            p => Rot90(FlipH(p, o), o),
            p => Rot180(FlipH(p, o), o),
            p => Rot270(FlipH(p, o), o),
        };

        var t2 = orientationCoords[1].Position;
        var n2t = trans(FindPosition(grid, orientationCoords[1].Node));
        var rot = rotations.First(f => f(n2t) == t2);

        var t3 = orientationCoords[2].Position;
        var n3tr = rot(trans(FindPosition(grid, orientationCoords[2].Node)));

        return p => rot(trans(p));
    }

    private static void PrintGrid(HashGrid<Node> grid)
    {
        Console.WriteLine(grid.Draw(n => n.Id == 0 ? "    ." : $"{n.Id,5}"));
    }

    public override long Solve1()
    {
        var grid = BuildGrid(_neighbours);
        var middle = grid[(grid.Box.Width / 2, grid.Box.Height / 2)];
        return middle.Id;
    }

    public override string Solve2()
    {
        var grid = BuildGrid(_neighbours);
        var transformation = FindTransformation(grid, _orientationCoords);
        var p = transformation(grid.FindTiles(t => t.Id == _resultId).Single());
        return $"{p.X},{p.Y}";
    }
}
