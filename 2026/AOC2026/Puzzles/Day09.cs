namespace AOC2026.Puzzles;

public class Day09 : CustomBaseProblem<long>
{
    private readonly HashGrid<Tile> _input;

    public Day09()
    {
        _input = ParseGrid(ReadLinesFromFile());
    }

    public Day09(IEnumerable<string> lines)
    {
        _input = ParseGrid(lines);
    }

    private static HashGrid<Tile> ParseGrid(IEnumerable<string> lines)
    {
        var grid = new HashGrid<Tile>();
        var y = 0;
        foreach (var line in lines)
        {
            var x = 0;
            foreach (var c in line)
            {
                var tile = c switch
                {
                    '.' => Tile.Empty,
                    '#' => Tile.Block,
                    '|' => Tile.Vertical,
                    '-' => Tile.Horizontal,
                    'L' => Tile.CornerUpRight,
                    'J' => Tile.CornerUpLeft,
                    'F' => Tile.CornerDownRight,
                    '7' => Tile.CornerDownLeft,
                    _ => throw new InvalidDataException("invalid tile"),
                };
                grid[(x, y)] = tile;
                x++;
            }
            y++;
        }
        return grid;
    }

    private enum Tile
    {
        Block = 0,
        Empty,
        Vertical,
        Horizontal,
        CornerUpRight,
        CornerUpLeft,
        CornerDownRight,
        CornerDownLeft,
    }

    private static long TileCost((Point2 Position, Tile Tile) pair)
    {
        var t = pair.Tile switch
        {
            Tile.Vertical => 2,
            Tile.Horizontal => 3,
            Tile.CornerDownRight => 5,
            Tile.CornerDownLeft => 7,
            Tile.CornerUpRight => 11,
            Tile.CornerUpLeft => 13,
            _ => 0,
        };

        return t * (1 + pair.Position.Y + 1000 * pair.Position.X);
    }

    private static int ToConnectionId(ConnectionType[] connections) =>
        (int)connections[0] + (int)connections[1] * 3 + (int)connections[2] * 9 + (int)connections[3] * 27;

    private static ConnectionType[] FromConnectionId(int id) =>
        [
            (ConnectionType)(id % 3),
            (ConnectionType)(id / 3 % 3),
            (ConnectionType)(id / 9 % 3),
            (ConnectionType)(id / 27 % 3),
        ];

    private enum ConnectionType
    {
        Empty = 0,
        Block,
        Connect,
    }

    private static readonly Dictionary<Direction, HashSet<Tile>> TileConnects = new()
    {
        [Direction.Down] = [Tile.CornerDownLeft, Tile.CornerDownRight, Tile.Vertical],
        [Direction.Up] = [Tile.CornerUpLeft, Tile.CornerUpRight, Tile.Vertical],
        [Direction.Left] = [Tile.CornerDownLeft, Tile.CornerUpLeft, Tile.Horizontal],
        [Direction.Right] = [Tile.CornerDownRight, Tile.CornerUpRight, Tile.Horizontal],
    };

    private static void FillGrid(HashGrid<Tile> grid)
    {
        var empty = grid.Where(static t => t.Tile == Tile.Empty)
            .Select(static t => t.Position)
            .ToHashSet();
        while (true)
        {
            var changed = false;
            foreach (var e in empty)
            {
                ConnectionType[] neighbours = [
                    FindConnection(grid[e + Point2.Up], Direction.Down),
                    FindConnection(grid[e + Point2.Right], Direction.Left),
                    FindConnection(grid[e + Point2.Down], Direction.Up),
                    FindConnection(grid[e + Point2.Left], Direction.Right),
                ];

                var id = ToConnectionId(neighbours);
                var t = ConnectionsFinder[id];

                // Console.WriteLine($"Position={e}, id={id}, t={t}");

                if (t.HasValue)
                {
                    grid[e] = t.Value;
                    changed = true;
                    empty.Remove(e);
                    // grid.Print(TileToColorChar);
                }
            }

            if (!changed)
            {
                break;
            }
        }
    }

    private static void FillGridMore(HashGrid<Tile> grid)
    {
    }

    private static ConnectionType FindConnection(Tile tile, Direction connectDirection) => tile switch
    {
        Tile.Empty => ConnectionType.Empty,
        Tile.Block => ConnectionType.Block,
        var t when TileConnects[connectDirection].Contains(t) => ConnectionType.Connect,
        _ => ConnectionType.Block,
    };

    private static char TileToChar(Tile tile) => tile switch
    {
        Tile.Block => '█',
        Tile.Empty => ' ',
        Tile.Vertical => '│',
        Tile.Horizontal => '─',
        Tile.CornerUpRight => '└',
        Tile.CornerUpLeft => '┘',
        Tile.CornerDownRight => '┌',
        Tile.CornerDownLeft => '┐',
        _ => '?',
    };

    private static (ConsoleColor?, string) TileToColorChar(Point2 _, Tile tile) => tile switch
    {
        Tile.Block => (null, "█"),
        Tile.Empty => (null, " "),
        Tile.Vertical => (ConsoleColor.Yellow, "│"),
        Tile.Horizontal => (ConsoleColor.Yellow, "─"),
        Tile.CornerUpRight => (ConsoleColor.Yellow, "└"),
        Tile.CornerUpLeft => (ConsoleColor.Yellow, "┘"),
        Tile.CornerDownRight => (ConsoleColor.Yellow, "┌"),
        Tile.CornerDownLeft => (ConsoleColor.Yellow, "┐"),
        _ => (ConsoleColor.Red, "?"),
    };

    private static void PrintId(int id)
    {
        var conn = FromConnectionId(id);
        var up = conn[0] == ConnectionType.Empty ? ' ' :
            conn[0] == ConnectionType.Block ? '█' : '│';

        var right = conn[1] == ConnectionType.Empty ? ' ' :
            conn[1] == ConnectionType.Block ? '█' : '─';

        var down = conn[2] == ConnectionType.Empty ? ' ' :
            conn[2] == ConnectionType.Block ? '█' : '│';

        var left = conn[3] == ConnectionType.Empty ? ' ' :
            conn[3] == ConnectionType.Block ? '█' : '─';

        Console.WriteLine($"// id={id}");
        Console.WriteLine($"//  {up}");
        Console.WriteLine($"// {left}◦{right}");
        Console.WriteLine($"//  {down}");
        Console.WriteLine($"[{id}] = null,");
        Console.WriteLine();
    }

    private static long PrintCost(HashGrid<Tile> grid) => grid.Sum(TileCost);

    public override long Solve1()
    {
        var grid = _input.Clone();
        FillGrid(grid);
        return PrintCost(grid);
    }

    public override long Solve2()
    {
        var grid = _input.Clone();
        FillGrid(grid);
        // grid.Print(TileToColorChar);
        FillGridMore(grid);
        // grid.Print(TileToColorChar);
        // return PrintCost(grid);
        return 0;
    }

    private static readonly Dictionary<int, Tile?> ConnectionsFinder = new()
    {
        // id=0
        // 
        //  ◦
        // 
        [0] = null,

        // id=1
        //  █
        //  ◦
        // 
        [1] = null,

        // id=2
        //  │
        //  ◦
        // 
        [2] = null,

        // id=3
        // 
        //  ◦█
        // 
        [3] = null,

        // id=4
        //  █
        //  ◦█
        // 
        [4] = Tile.CornerDownLeft,

        // id=5
        //  │
        //  ◦█
        // 
        [5] = null,

        // id=6
        // 
        //  ◦─
        // 
        [6] = null,

        // id=7
        //  █
        //  ◦─
        // 
        [7] = null,

        // id=8
        //  │
        //  ◦─
        // 
        [8] = Tile.CornerUpRight,

        // id=9
        // 
        //  ◦
        //  █
        [9] = null,

        // id=10
        //  █
        //  ◦
        //  █
        [10] = Tile.Horizontal,

        // id=11
        //  │
        //  ◦
        //  █
        [11] = null,

        // id=12
        // 
        //  ◦█
        //  █
        [12] = Tile.CornerUpLeft,

        // id=13
        //  █
        //  ◦█
        //  █
        [13] = null,

        // id=14
        //  │
        //  ◦█
        //  █
        [14] = Tile.CornerUpLeft,

        // id=15
        // 
        //  ◦─
        //  █
        [15] = null,

        // id=16
        //  █
        //  ◦─
        //  █
        [16] = Tile.Horizontal,

        // id=17
        //  │
        //  ◦─
        //  █
        [17] = Tile.CornerUpRight,

        // id=18
        //
        //  ◦
        //  │
        [18] = null,

        // id=19
        //  █
        //  ◦
        //  │
        [19] = null,

        // id=20
        //  │
        //  ◦
        //  │
        [20] = Tile.Vertical,

        // id=21
        //
        //  ◦█
        //  │
        [21] = null,

        // id=22
        //  █
        //  ◦█
        //  │
        [22] = Tile.CornerDownLeft,

        // id=23
        //  │
        //  ◦█
        //  │
        [23] = Tile.Vertical,

        // id=24
        //
        //  ◦─
        //  │
        [24] = Tile.CornerDownRight,

        // id=25
        //  █
        //  ◦─
        //  │
        [25] = Tile.CornerDownRight,

        // id=26
        //  │
        //  ◦─
        //  │
        [26] = null,

        // id=27
        //
        // █◦
        //
        [27] = null,

        // id=28
        //  █
        // █◦
        //
        [28] = Tile.CornerDownRight,

        // id=29
        //  │
        // █◦
        //
        [29] = null,

        // id=30
        //
        // █◦█
        //
        [30] = Tile.Vertical,

        // id=31
        //  █
        // █◦█
        //
        [31] = null,

        // id=32
        //  │
        // █◦█
        //
        [32] = Tile.Vertical,

        // id=33
        //
        // █◦─
        //
        [33] = null,

        // id=34
        //  █
        // █◦─
        //
        [34] = Tile.CornerDownRight,

        // id=35
        //  │
        // █◦─
        //
        [35] = Tile.CornerUpRight,

        // id=36
        //
        // █◦
        //  █
        [36] = Tile.CornerUpRight,

        // id=37
        //  █
        // █◦
        //  █
        [37] = null,

        // id=38
        //  │
        // █◦
        //  █
        [38] = Tile.CornerUpRight,

        // id=39
        //
        // █◦█
        //  █
        [39] = null,

        // id=40
        //  █
        // █◦█
        //  █
        [40] = null,

        // id=41
        //  │
        // █◦█
        //  █
        [41] = null,

        // id=42
        //
        // █◦─
        //  █
        [42] = Tile.CornerUpRight,

        // id=43
        //  █
        // █◦─
        //  █
        [43] = null,

        // id=44
        //  │
        // █◦─
        //  █
        [44] = Tile.CornerUpRight,

        // id=45
        //
        // █◦
        //  │
        [45] = null,

        // id=46
        //  █
        // █◦
        //  │
        [46] = Tile.CornerDownRight,

        // id=47
        //  │
        // █◦
        //  │
        [47] = Tile.Vertical,

        // id=48
        //
        // █◦█
        //  │
        [48] = Tile.Vertical,

        // id=49
        //  █
        // █◦█
        //  │
        [49] = null,

        // id=50
        //  │
        // █◦█
        //  │
        [50] = Tile.Vertical,

        // id=51
        //
        // █◦─
        //  │
        [51] = Tile.CornerDownRight,

        // id=52
        //  █
        // █◦─
        //  │
        [52] = Tile.CornerDownRight,

        // id=53
        //  │
        // █◦─
        //  │
        [53] = null,

        // id=54
        //
        // ─◦
        //
        [54] = null,

        // id=55
        //  █
        // ─◦
        //
        [55] = null,

        // id=56
        //  │
        // ─◦
        //
        [56] = Tile.CornerUpLeft,

        // id=57
        //
        // ─◦█
        //
        [57] = null,

        // id=58
        //  █
        // ─◦█
        //
        [58] = Tile.CornerDownLeft,

        // id=59
        //  │
        // ─◦█
        //
        [59] = Tile.CornerUpLeft,

        // id=60
        //
        // ─◦─
        //
        [60] = Tile.Horizontal,

        // id=61
        //  █
        // ─◦─
        //
        [61] = Tile.Horizontal,

        // id=62
        //  │
        // ─◦─
        //
        [62] = null,

        // id=63
        //
        // ─◦
        //  █
        [63] = null,

        // id=64
        //  █
        // ─◦
        //  █
        [64] = Tile.Horizontal,

        // id=65
        //  │
        // ─◦
        //  █
        [65] = Tile.CornerUpLeft,

        // id=66
        //
        // ─◦█
        //  █
        [66] = Tile.CornerUpLeft,

        // id=67
        //  █
        // ─◦█
        //  █
        [67] = null,

        // id=68
        //  │
        // ─◦█
        //  █
        [68] = Tile.CornerUpLeft,

        // id=69
        //
        // ─◦─
        //  █
        [69] = Tile.Horizontal,

        // id=70
        //  █
        // ─◦─
        //  █
        [70] = Tile.Horizontal,

        // id=71
        //  │
        // ─◦─
        //  █
        [71] = null,

        // id=72
        //
        // ─◦
        //  │
        [72] = Tile.CornerDownLeft,

        // id=73
        //  █
        // ─◦
        //  │
        [73] = Tile.CornerDownLeft,

        // id=74
        //  │
        // ─◦
        //  │
        [74] = null,

        // id=75
        //
        // ─◦█
        //  │
        [75] = Tile.CornerDownLeft,

        // id=76
        //  █
        // ─◦█
        //  │
        [76] = Tile.CornerDownLeft,

        // id=77
        //  │
        // ─◦█
        //  │
        [77] = null,

        // id=78
        //
        // ─◦─
        //  │
        [78] = null,

        // id=79
        //  █
        // ─◦─
        //  │
        [79] = null,

        // id=80
        //  │
        // ─◦─
        //  │
        [80] = null,
    };
}
