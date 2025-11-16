namespace AdventOfCode2016.Riddles.Day24;

using Point = (int X, int Y);

public class Day24 : Riddle, IRiddle
{
    public override uint Day => 24;

    public bool ValidateFirst() => Expect(SolveFirst("input_test.txt", false), 14);

    public string SolveFirst() => SolveFirst("input.txt", false).ToString();

    public bool ValidateSecond() => Expect(SolveFirst("input_test.txt", true), 20);

    public string SolveSecond() => SolveFirst("input.txt", true).ToString();

    private int SolveFirst(string filename, bool goBack)
    {
        var fields = new HashSet<Point>();
        var points = new Dictionary<char, Point>();

        foreach (var (line, y) in ReadInputFile(filename).Split('\n').Indexed())
        {
            foreach (var (c, x) in line.Indexed())
            {
                if (c == '#') continue;
                fields.Add((x, y));
                if (char.IsDigit(c)) points[c] = (x, y);
            }
        }

        var keys = points.Keys.Order().ToArray();
        var shortestPaths = new Dictionary<(char, char), int>();

        for (var i = 0; i < keys.Length; i++)
        {
            var s = keys[i];
            for (var j = i + 1; j < keys.Length; j++)
            {
                var t = keys[j];

                var d = ShortestPath(points[s], points[t], fields);
                shortestPaths[(s, t)] = d;
                shortestPaths[(t, s)] = d;
            }
        }

        return FindShortestRoute('0', 0, keys.Except(['0']).ToArray(), shortestPaths, goBack);
    }

    private static int ShortestPath(Point start, Point end, HashSet<Point> fields)
    {
        var visited = new HashSet<Point>();
        var states = new Queue<(Point, int)>([(start, 0)]);

        while (states.Count > 0)
        {
            var (p, d) = states.Dequeue();
            if (!visited.Add(p)) continue;

            if (p == end) return d;
            Point[] neighbors = [(p.X, p.Y + 1), (p.X, p.Y - 1), (p.X + 1, p.Y), (p.X - 1, p.Y)];
            foreach (var next in neighbors)
            {
                if (fields.Contains(next))
                {
                    states.Enqueue((next, d + 1));
                }
            }
        }

        throw new Exception("No path found!");
    }

    private static int FindShortestRoute(
        char prev,
        int distance,
        char[] remaining,
        Dictionary<(char, char), int> shortest,
        bool goBack)
    {
        if (remaining.Length == 1)
        {
            var next = remaining[0];
            distance += shortest[(prev, next)];
            return goBack ? distance + shortest[(next, '0')] : distance;
        }

        return remaining.Select(next =>
        {
            var d = shortest[(prev, next)];
            return FindShortestRoute(next, distance + d, remaining.Except([next]).ToArray(), shortest, goBack);
        }).Min();
    }
}