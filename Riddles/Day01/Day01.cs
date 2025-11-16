namespace AdventOfCode2016.Riddles.Day01;

public class Day01 : Riddle, IRiddle
{
    public override uint Day => 1;

    public bool ValidateFirst()
    {
        return Expect(SolveFirst("input_test_1.txt"), 12);
    }

    public string SolveFirst()
    {
        return SolveFirst("input.txt").ToString();
    }

    public bool ValidateSecond()
    {
        return Expect(SolveSecond("input_test_2.txt"), 4);
    }

    public string SolveSecond()
    {
        return SolveSecond("input.txt").ToString();
    }

    private int SolveFirst(string filename)
    {
        var direction = 0;
        var position = new Point(0, 0);

        var moves = ReadInputFile(filename).Split(", ");
        foreach (var move in moves)
        {
            direction = move[0] switch
            {
                'R' => (direction + 1) % 4,
                'L' => (direction + 3) % 4,
                _ => throw new Exception($"Invalid move: {move}")
            };

            var distance = int.Parse(move[1..]);
            position.Move(direction, distance);
        }

        return int.Abs(position.X) + int.Abs(position.Y);
    }

    private int SolveSecond(string filename)
    {
        var direction = 0;
        var position = new Point(0, 0);
        var visited = new HashSet<Point> { position };

        var moves = ReadInputFile(filename).Split(", ");
        foreach (var move in moves)
        {
            direction = move[0] switch
            {
                'R' => (direction + 1) % 4,
                'L' => (direction + 3) % 4,
                _ => throw new Exception($"Invalid move: {move}")
            };

            var distance = int.Parse(move[1..]);
            for (var i = 0; i < distance; i++)
            {
                position.Move(direction);
                if (!visited.Add(position))
                {
                    return int.Abs(position.X) + int.Abs(position.Y);
                }
            }
        }

        return -1;
    }

    private record struct Point(int X, int Y)
    {
        public void Move(int direction, int distance = 1)
        {
            switch (direction)
            {
                case 0: Y -= distance; break;
                case 1: X += distance; break;
                case 2: Y += distance; break;
                case 3: X -= distance; break;
                default: throw new Exception($"Invalid direction: {direction}");
            }
        }
    }
}