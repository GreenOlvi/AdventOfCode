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
                var id = GetConnectionId(grid, e);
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

    private static readonly Direction[] Directions = [Direction.Up, Direction.Right, Direction.Down, Direction.Left];

    private static void FillGridMore(HashGrid<Tile> grid)
    {
        var (groups, highestId) = FindGroups(grid);
        Console.WriteLine(groups.Draw(static g => $"{g,3} "));
        var connectedGroups = Enumerable.Range(1, highestId)
            .Select(static i => (i, new HashSet<int>() { i }))
            .ToDictionary();

        var empty = grid.Where(static t => t.Tile == Tile.Empty)
            .Select(static t => t.Position)
            .ToHashSet();

        while (true)
        {
            var changed = false;
            foreach (var e in empty)
            {
                var id = GetConnectionId(grid, e);

                var t = ConnectionsFinder[id];
                if (t.HasValue)
                {
                    grid[e] = t.Value;
                    ConnectGroups(grid, groups, connectedGroups, e);
                    changed = true;
                    empty.Remove(e);
                    continue;
                }

                var group = groups[e];

                if (grid[e] == Tile.Empty && group == 0)
                {
                    var neighbours = GetNeighbourConnections(grid, e);
                    Console.WriteLine($"Position={e}, id={id}, n=[{string.Join(", ", neighbours)}]");
                    var conn = neighbours.Count(static n => n == ConnectionType.Connect);
                    if (conn == 1)
                    {
                        var i = neighbours.IndexOf(ConnectionType.Connect);
                        var otherPos = e.Move(Directions[i]);
                        var otherGroup = groups[otherPos];
                        groups[e] = otherGroup;
                        changed = true;
                        Console.WriteLine($"\nMoved empty {e} to group {otherGroup} from {otherPos}, tile={grid[otherPos]}");

                        if (otherGroup == 0)
                        {
                            grid.Print(TileToColorChar);
                            throw new InvalidOperationException("Group 0 on connection");
                        }
                    }
                    continue;
                }

                var connectionOptions = new List<Direction>();
                foreach (var d in Directions)
                {
                    var otherPos = e.Move(d);
                    if (empty.Contains(otherPos) && !AreConnected(connectedGroups, groups[e], groups[otherPos]))
                    {
                        connectionOptions.Add(d);
                    }
                }

                // if (e == new Point2(1, 4))
                // {
                //     Console.WriteLine($"{e}: group={group}, id={GetConnectionId(grid, e)}");
                //     foreach (var d in Directions)
                //     {
                //         var otherPos = e.Move(d);
                //         Console.WriteLine($"{d}: {otherPos}, empty={empty.Contains(otherPos)}, otherGroup={groups[otherPos]}, connected={AreConnected(connectedGroups, group, groups[otherPos])}");
                //
                //         //if (empty.Contains(otherPos) && !AreConnected(connectedGroups, groups[e], groups[otherPos]))
                //         //{
                //         //connectionOptions.Add(d);
                //         //}
                //     }
                //     foreach (var g in connectedGroups.Keys.OrderBy(static k => k))
                //     {
                //         Console.WriteLine($"{g}: {string.Join(", ", connectedGroups[g].OrderBy(static i => i))}");
                //     }
                // }

                // if (grid[e.Move(Direction.Up)] == Tile.Empty && groups[e.Move(Direction.Up)] != group)
                // {
                //     connectionOptions.Add(Direction.Up);
                // }
                // if (grid[e.Move(Direction.Right)] == Tile.Empty && groups[e.Move(Direction.Right)] != group)
                // {
                //     connectionOptions.Add(Direction.Right);
                // }
                // if (grid[e.Move(Direction.Down)] == Tile.Empty && groups[e.Move(Direction.Down)] != group)
                // {
                //     connectionOptions.Add(Direction.Down);
                // }
                // if (grid[e.Move(Direction.Left)] == Tile.Empty && groups[e.Move(Direction.Left)] != group)
                // {
                //     connectionOptions.Add(Direction.Left);
                // }

                if (connectionOptions.Count == 1)
                {
                    var connectTo = connectionOptions[0];
                    var otherPos = e.Move(connectTo);
                    // Console.WriteLine($"\tConnecting {e} to: {otherPos}");
                    var newId = AddConnection(id, connectTo);
                    // Console.WriteLine($"NewId={newId}; Tile={ConnectionsFinder[newId]}");
                    var newTile = ConnectionsFinder[newId];
                    if (newTile.HasValue)
                    {
                        grid[e] = newTile.Value;
                        empty.Remove(e);
                        changed = true;
                    }

                    var otherId = GetConnectionId(grid, otherPos);
                    var otherNewId = AddConnection(otherId, connectTo.Opposite());
                    // Console.WriteLine($"OtherNewId={otherNewId}; OtherTile={ConnectionsFinder[otherNewId]}");
                    var otherNewTile = ConnectionsFinder[otherNewId];
                    if (otherNewTile.HasValue)
                    {
                        grid[otherPos] = otherNewTile.Value;
                        empty.Remove(otherPos);
                    }

                    var otherGroup = groups[otherPos];
                    if (otherGroup == 0)
                    {
                        Console.WriteLine($"Added {otherPos} to group {group}");
                        groups[otherPos] = group;
                    }
                    else
                    {
                        ConnectGroups(connectedGroups, group, otherGroup);
                    }
                }
                else
                {
                    Console.WriteLine($"Position={e}, id={id}, group={group}");
                    Console.WriteLine($"\tConnectionOptions={string.Join(", ", connectionOptions)}");
                }
            }

            if (!changed)
            {
                break;
            }
        }

        Console.WriteLine($"Empty count={empty.Count}");
        Console.WriteLine(groups.Draw(static g => $"{g,3} "));
    }

    private static bool AreConnected(Dictionary<int, HashSet<int>> connectedGroups, int a, int b) =>
        a != 0 && b != 0 && connectedGroups[a].Contains(b);

    private static void ConnectGroups(Dictionary<int, HashSet<int>> connectedGroups, int a, int b)
    {
        foreach (var gb in connectedGroups[b])
        {
            connectedGroups[a].Add(gb);
        }
        foreach (var ga in connectedGroups[a])
        {
            connectedGroups[b].Add(ga);
        }
    }

    private static void ConnectGroups(HashGrid<Tile> grid, HashGrid<int> groups, Dictionary<int, HashSet<int>> connectedGroups, Point2 position)
    {
        var connGroups = new HashSet<int>();
        if (groups[position] > 0)
        {
            connGroups.Add(groups[position]);
        }

        Console.WriteLine($"Connecting {position} to:");
        var idx = 0;
        var gs = new List<int>();
        foreach (var n in GetNeighbourConnections(grid, position))
        {
            if (n == ConnectionType.Connect)
            {
                var d = idx switch
                {
                    0 => Direction.Up,
                    2 => Direction.Down,
                    3 => Direction.Left,
                    1 => Direction.Right,
                    _ => throw new InvalidOperationException(),
                };

                var dPos = position.Move(d);
                var group = groups[dPos];
                Console.WriteLine($"\t- {d}: {group}, tile: {grid[dPos]}");
                if (group > 0)
                {
                    gs.Add(group);
                }
            }
            idx++;
        }

        // var gs = GetNeighbourConnections(grid, position)
        //     .Select(static (n, i) => (n, i))
        //     .Where(static p => p.n == ConnectionType.Connect)
        //     .Select(static p =>
        //     {
        //         return p.i switch
        //         {
        //             0 => Direction.Up,
        //             2 => Direction.Down,
        //             3 => Direction.Left,
        //             1 => Direction.Right,
        //             _ => throw new InvalidOperationException(),
        //         };
        //     })
        //     .Select(d => groups[position.Move(d)])
        //     .Where(g => g != 0);

        foreach (var g in gs)
        {
            connGroups.Add(g);
        }

        if (connGroups.Count > 2)
        {
            throw new InvalidOperationException("Connecting more than 2 groups");
        }

        if (connGroups.Count == 0)
        {
            Console.WriteLine($"Trying to connect {position} (id={GetConnectionId(grid, position)}) to groups ({connGroups.Count}) with {grid[position]}");
            return;
        }

        groups[position] = connGroups.First();

        if (connGroups.Count == 2)
        {
            var a = connGroups.First();
            var b = connGroups.Skip(1).First();
            ConnectGroups(connectedGroups, a, b);
        }
    }

    private static int GetConnectionId(HashGrid<Tile> grid, Point2 position) => ToConnectionId(GetNeighbourConnections(grid, position));

    private static ConnectionType[] GetNeighbourConnections(HashGrid<Tile> grid, Point2 position)
    {
        var upN = grid[position + Point2.Up];
        var rightN = grid[position + Point2.Right];
        var downN = grid[position + Point2.Down];
        var leftN = grid[position + Point2.Left];

        ConnectionType[] neighbours = [
            FindConnection(upN, Direction.Down),
            FindConnection(rightN, Direction.Left),
            FindConnection(downN, Direction.Up),
            FindConnection(leftN, Direction.Right),
        ];
        return neighbours;
    }

    private static int AddConnection(int id, Direction connectTo)
    {
        var fromId = FromConnectionId(id);
        var idx = connectTo switch
        {
            Direction.Up => 0,
            Direction.Down => 2,
            Direction.Left => 3,
            Direction.Right => 1,
            _ => throw new InvalidOperationException(),
        };
        fromId[idx] = ConnectionType.Connect;
        return ToConnectionId(fromId);
    }

    private static readonly Dictionary<Tile, Point2[]> ConnectedNeighbours = new()
    {
        [Tile.Block] = [],
        [Tile.Empty] = [],
        [Tile.Horizontal] = [Point2.Left, Point2.Right],
        [Tile.Vertical] = [Point2.Up, Point2.Down],
        [Tile.CornerUpLeft] = [Point2.Up, Point2.Left],
        [Tile.CornerUpRight] = [Point2.Up, Point2.Right],
        [Tile.CornerDownLeft] = [Point2.Down, Point2.Left],
        [Tile.CornerDownRight] = [Point2.Down, Point2.Right],
    };

    private static (HashGrid<int>, int) FindGroups(HashGrid<Tile> grid)
    {
        var groups = new HashGrid<int>();
        var id = 0;
        foreach (var t in grid.Where(static t => (t.Tile != Tile.Empty) && (t.Tile != Tile.Block)))
        {
            if (groups[t.Position] > 0)
            {
                continue;
            }

            id++;
            groups[t.Position] = id;
            var queue = new Queue<(Point2 Position, Tile Tile)>();
            foreach (var c in ConnectedNeighbours[t.Tile])
            {
                var p = t.Position + c;
                queue.Enqueue((p, grid[p]));
            }

            while (queue.TryDequeue(out var pair))
            {
                groups[pair.Position] = id;
                foreach (var c in ConnectedNeighbours[pair.Tile])
                {
                    var p = pair.Position + c;
                    if (groups[p] == 0)
                    {
                        queue.Enqueue((p, grid[p]));
                    }
                }
            }

        }

        return (groups, id);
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
        // grid.Print(TileToColorChar);
        FillGrid(grid);
        // grid.Print(TileToColorChar);
        return PrintCost(grid);
    }

    public override long Solve2()
    {
        var grid = _input.Clone();
        FillGrid(grid);
        grid.Print(TileToColorChar);
        FillGridMore(grid);
        grid.Print(TileToColorChar);
        return PrintCost(grid);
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
