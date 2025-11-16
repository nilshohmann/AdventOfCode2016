namespace AdventOfCode2016.Riddles.Day11;

using Item = (string Material, bool IsGenerator);

public class Day11 : Riddle, IRiddle
{
    public override uint Day => 11;

    public bool ValidateFirst() => Expect(SolveFirst("input_test.txt"), 11);

    public string SolveFirst() => SolveFirst("input.txt").ToString();

    public bool ValidateSecond() => true; // Example is not solvable with extra items

    public string SolveSecond() => SolveSecond("input.txt").ToString();

    private int SolveFirst(string filename)
    {
        var rooms = ReadInputFile(filename).Split('\n').Select(ReadRoom)
            .OrderBy(p => p.Key)
            .Select(p => p.Value)
            .ToList();

        return Solve(rooms);
    }

    private int SolveSecond(string filename)
    {
        var rooms = ReadInputFile(filename).Split('\n').Select(ReadRoom)
            .OrderBy(p => p.Key)
            .Select(p => p.Value)
            .ToList();

        rooms[0].AddRange([
            ("elerium", true),
            ("elerium", false),
            ("dilithium", true),
            ("dilithium", false)
        ]);
        return Solve(rooms);
    }

    private static int Solve(List<List<Item>> rooms)
    {
        var visited = new Dictionary<string, int>();

        var queue = new PriorityQueue<Facility, int>(1000);
        queue.Enqueue(new Facility(rooms, 0, 0), 0);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            var hash = current.Hash;
            if (visited.TryGetValue(hash, out var value) && value <= current.Count)
            {
                continue;
            }

            visited[hash] = current.Count;

            if (current.Rooms[0].Count == 0 && current.Rooms[1].Count == 0 && current.Rooms[2].Count == 0)
            {
                return current.Count;
            }

            if (current.Elevator > 0)
            {
                // Check to move elements down
                var itemCount = current.Rooms[current.Elevator].Count;
                var canMoveOne = false;
                for (var i = 0; i < itemCount; i++)
                {
                    if (current.CanMoveDown(i, i, out var next))
                    {
                        canMoveOne = true;
                        queue.Enqueue(next!.Value, next.Value.Count);
                    }
                }

                // Only move multple items down if it's not possible to move only one
                if (!canMoveOne)
                {
                    for (var i = 0; i < itemCount; i++)
                    {
                        for (var j = i + 1; j < itemCount; j++)
                        {
                            if (current.CanMoveDown(i, j, out var next))
                            {
                                queue.Enqueue(next!.Value, next.Value.Count);
                            }
                        }
                    }
                }
            }

            if (current.Elevator < 3)
            {
                var itemCount = current.Rooms[current.Elevator].Count;
                var canMoveTwo = false;
                for (var i = 0; i < itemCount; i++)
                {
                    for (var j = i; j < itemCount; j++)
                    {
                        if (current.CanMoveUp(i, j, out var next))
                        {
                            canMoveTwo = true;
                            queue.Enqueue(next!.Value, next.Value.Count);
                        }
                    }
                }

                // Only move a single item up if it's not possible to move multiple
                if (!canMoveTwo)
                {
                    for (var i = 0; i < itemCount; i++)
                    {
                        if (current.CanMoveUp(i, i, out var next))
                        {
                            queue.Enqueue(next!.Value, next.Value.Count);
                        }
                    }
                }
            }
        }

        return 0;
    }

    private static KeyValuePair<int, List<Item>> ReadRoom(string line)
    {
        var (left, right) = line.SplitOnce(" floor contains ");
        var room = left.Replace("The ", "") switch
        {
            "first" => 0,
            "second" => 1,
            "third" => 2,
            "fourth" => 3,
            _ => throw new Exception($"Invalid room: {line}"),
        };

        var contents = right == "nothing relevant."
            ? new List<Item>()
            : right.TrimEnd('.').Replace(" and ", ", ").Replace(",,", ",").Split(", ").Select(content =>
                content.EndsWith(" generator")
                    ? (content[2..^10], true)
                    : (content[2..^21], false)
            ).ToList();

        return new KeyValuePair<int, List<Item>>(room, contents);
    }

    private readonly record struct Facility(List<List<Item>> Rooms, int Elevator, int Count)
    {
        public string Hash
        {
            get
            {
                var items = Rooms.Select(r => string.Join("", r.Select(e => e.IsGenerator ? 'G' : 'M').Order()));
                return $"{Elevator}-{string.Join('-', items)}";
            }
        }

        public bool CanMoveDown(int i, int j, out Facility? next)
        {
            var result = CanMove(i, j, -1, out next);
            return result;
        }

        public bool CanMoveUp(int i, int j, out Facility? next)
        {
            var result = CanMove(i, j, 1, out next);
            return result;
        }

        private bool CanMove(int i, int j, int direction, out Facility? next)
        {
            var newRooms = Rooms.Select(r => new List<Item>(r)).ToList();
            var room = newRooms[Elevator];
            var nextRoom = newRooms[Elevator + direction];

            var first = room[i];
            var second = i == j ? (Item?)null : room[j];

            room.Remove(first);
            nextRoom.Add(first);

            if (second.HasValue)
            {
                room.Remove(second.Value);
                nextRoom.Add(second.Value);
            }

            if (IsSafe(room) && IsSafe(nextRoom))
            {
                next = new Facility(newRooms, Elevator + direction, Count + 1);
                return true;
            }

            next = null;
            return false;
        }

        private static bool IsSafe(List<Item> room)
        {
            var containsGenerators = room.Any(e => e.IsGenerator);
            var result = !containsGenerators ||
                         room.All(item => item.IsGenerator || room.Contains((item.Material, true)));
            return result;
        }
    }
}