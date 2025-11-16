namespace AdventOfCode2016.Riddles.Day13;

public class Day13 : Riddle, IRiddle
{
    public override uint Day => 13;

    public bool ValidateFirst() => Expect(SolveFirst(10, (7, 4)), 11);

    public string SolveFirst() => SolveFirst(1358, (31, 39)).ToString();

    public bool ValidateSecond() => Expect(SolveSecond(10), 151);

    public string SolveSecond() => SolveSecond(1358).ToString();

    private static int SolveFirst(int magic, (int x, int y) target)
    {
        var walls = new Dictionary<(int x, int y), bool>();
        var visited = new HashSet<(int x, int y)>();

        var togo = new Queue<(int x, int y, int c)>();
        togo.Enqueue((1, 1, 0));

        while (togo.Count > 0)
        {
            var (x, y, c) = togo.Dequeue();
            if ((x, y) == target)
            {
                return c;
            }

            if (IsWall(x, y, magic, walls) || !visited.Add((x, y)))
            {
                continue;
            }

            togo.Enqueue((x + 1, y, c + 1));
            togo.Enqueue((x, y + 1, c + 1));
            if (x > 0) togo.Enqueue((x - 1, y, c + 1));
            if (y > 0) togo.Enqueue((x, y - 1, c + 1));
        }

        return 0;
    }

    private static int SolveSecond(int magic)
    {
        var walls = new Dictionary<(int x, int y), bool>();
        var visited = new HashSet<(int x, int y)>();

        var togo = new Queue<(int x, int y, int c)>();
        togo.Enqueue((1, 1, 0));

        while (togo.Count > 0)
        {
            var (x, y, c) = togo.Dequeue();
            if (IsWall(x, y, magic, walls) || !visited.Add((x, y)))
            {
                continue;
            }

            if (c >= 50) continue;

            togo.Enqueue((x + 1, y, c + 1));
            togo.Enqueue((x, y + 1, c + 1));
            if (x > 0) togo.Enqueue((x - 1, y, c + 1));
            if (y > 0) togo.Enqueue((x, y - 1, c + 1));
        }

        return visited.Count;
    }

    private static bool IsWall(int x, int y, int magic, Dictionary<(int x, int y), bool> knownWalls)
    {
        if (knownWalls.TryGetValue((x, y), out var wall))
        {
            return wall;
        }

        var value = x * x + 3 * x + 2 * x * y + y + y * y + magic;
        var bits = 0;
        while (value != 0)
        {
            if ((value & 1) == 1) bits++;
            value >>= 1;
        }

        return knownWalls[(x, y)] = (bits & 1) == 1;
    }
}