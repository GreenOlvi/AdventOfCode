namespace AOC2026.Common;

public readonly record struct Point2Double
{
    public double X { get; init; }
    public double Y { get; init; }

    public Point2Double(double x, double y) => (X, Y) = (x, y);

    public Point2Double((double X, double Y) p) : this(p.X, p.Y)
    {
    }

    public void Deconstruct(out double x, out double y) => (x, y) = (X, Y);

    public Point2Double Add(Point2Double p) => new(X + p.X, Y + p.Y);
    public Point2Double Subtract(Point2Double p) => new(X - p.X, Y - p.Y);

    public static Point2Double operator +(Point2Double a, Point2Double b) => a.Add(b);
    public static Point2Double operator -(Point2Double a, Point2Double b) => a.Subtract(b);
    public static Point2Double operator *(Point2Double a, double b) => new(a.X * b, a.Y * b);

    public Point2Double Move(Direction direction) =>
        direction switch
        {
            Direction.Up => Add(Up),
            Direction.Down => Add(Down),
            Direction.Left => Add(Left),
            Direction.Right => Add(Right),
            _ => throw new NotImplementedException(),
        };

    public Point2Double Move(Direction direction, double distance) =>
        direction switch
        {
            Direction.Up => Add(Up * distance),
            Direction.Down => Add(Down * distance),
            Direction.Left => Add(Left * distance),
            Direction.Right => Add(Right * distance),
            _ => throw new NotImplementedException(),
        };

    public override string ToString() => $"({X},{Y})";

    public static readonly Point2Double Zero = new(0, 0);
    public static readonly Point2Double One = new(1, 1);
    public static readonly Point2Double Left = new(-1, 0);
    public static readonly Point2Double Right = new(1, 0);
    public static readonly Point2Double Up = new(0, -1);
    public static readonly Point2Double Down = new(0, 1);
}
