using System.Text.RegularExpressions;

namespace AdventOfCode2016.Riddles.Day22;

using Point = (int X, int Y);

public class Day22 : Riddle, IRiddle
{
    public override uint Day => 22;

    public bool ValidateFirst() => Expect(SolveFirst("input_test.txt"), 7);

    public string SolveFirst() => SolveFirst("input.txt").ToString();

    public bool ValidateSecond() => Expect(SolveSecond("input_test.txt"), 7);

    public string SolveSecond() => SolveSecond("input.txt").ToString();

    private int SolveFirst(string filename)
    {
        var nodes = ReadInputFile(filename).Split('\n').Skip(2).Select(Node.FromRaw).ToList();

        var result = 0;
        for (var i = 0; i < nodes.Count; i++)
        {
            var node = nodes[i];
            if (node.Used == 0) continue;

            for (var j = 0; j < nodes.Count; j++)
            {
                if (i == j) continue;

                if (nodes[j].Available >= node.Used) result++;
            }
        }

        return result;
    }

    private int SolveSecond(string filename)
    {
        var nodes = ReadInputFile(filename).Split('\n').Skip(2).Select(Node.FromRaw).ToList();
        var (width, height) = (0, 0);
        foreach (var node in nodes)
        {
            if (node.X >= width) width = node.X + 1;
            if (node.Y >= height) height = node.Y + 1;
        }

        // The puzzle is set up in a way so that every node has enough space to fit the data of every other nodes
        // (except the few with a much bigger size).
        // Our first goal is to "move" the empty space in the node left of our target node (y=0, x=xmax-1).
        // From there on we always need 5 steps to move the target data one node further to the left.
        // Plus one additional step to move the data to the desired position.

        var emptyNode = nodes.Single(n => n.Used == 0);
        var target = (X: width - 2, Y: 0);
        var dist = FindShortestDistance((emptyNode.X, emptyNode.Y), target, nodes.ToDictionary(n => (n.X, n.Y)));

        return dist + target.X * 5 + 1;
    }

    private static int FindShortestDistance(Point start, Point target, Dictionary<Point, Node> nodes)
    {
        var visited = new HashSet<Point>();

        var states = new Queue<(Point, int)>([(start, 0)]);
        while (states.Count > 0)
        {
            var (pos, dist) = states.Dequeue();
            if (!visited.Add(pos)) continue;

            if (pos == target) return dist;

            var node = nodes[pos];
            Point[] neighbors = [(pos.X, pos.Y + 1), (pos.X, pos.Y - 1), (pos.X + 1, pos.Y), (pos.X - 1, pos.Y)];
            foreach (var next in neighbors)
            {
                if (!nodes.TryGetValue(next, out var nextNode) || nextNode.Used > node.Size) continue;
                states.Enqueue((next, dist + 1));
            }
        }

        return -1;
    }

    private struct Node(int x, int y, int size, int used, int available)
    {
        private static readonly Regex RawRegex =
            new Regex(@"/dev/grid/node-x(\d+)-y(\d+)\s+(\d+)T\s+(\d+)T\s+(\d+)T\s+(\d+)%");

        public int X = x;
        public int Y = y;
        public int Size = size;
        public int Used = used;
        public int Available = available;

        public static Node FromRaw(string line)
        {
            if (!RawRegex.TryMatch(line, out var match))
            {
                throw new Exception($"Invalid input: {line}");
            }

            var values = match.Groups.Values.Skip(1).Select(g => int.Parse(g.Value)).ToList();
            return new Node(values[0], values[1], values[2], values[3], values[4]);
        }

        public override string ToString()
        {
            return $"Node-x{X}-y{Y}: used: {Used}, available: {Available}";
        }
    }
}