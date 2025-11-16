using System.Drawing;
using System.Security.Cryptography;
using System.Text;

namespace AdventOfCode2016.Riddles.Day17;

public class Day17 : Riddle, IRiddle
{
    public override uint Day => 17;

    public bool ValidateFirst() =>
        Expect(SolveFirst("ihgpwlah"), "DDRRRD") &&
        Expect(SolveFirst("kglvqrro"), "DDUDRLRRUDRD") &&
        Expect(SolveFirst("ulqzkmiv"), "DRURDRUDDLLDLUURRDULRLDUUDDDRR");

    public string SolveFirst() => SolveFirst("vkjiggvb");

    public bool ValidateSecond() =>
        Expect(SolveSecond("ihgpwlah"), 370) &&
        Expect(SolveSecond("kglvqrro"), 492) &&
        Expect(SolveSecond("ulqzkmiv"), 830);

    public string SolveSecond() => SolveSecond("vkjiggvb").ToString();

    private static string SolveFirst(string passcode)
    {
        var bestPath = "-";

        Solve(passcode, path =>
        {
            bestPath = path;
            return true;
        });

        return bestPath;
    }

    private static int SolveSecond(string passcode)
    {
        var worstPathLength = 0;

        Solve(passcode, path =>
        {
            worstPathLength = path.Length;
            return false;
        });

        return worstPathLength;
    }

    private static void Solve(string passcode, Func<string, bool> onFound)
    {
        var states = new Queue<(Point Position, string Path)>();
        states.Enqueue((new Point(0, 0), ""));

        while (states.Count > 0)
        {
            var (position, path) = states.Dequeue();
            if (position is { X: 3, Y: 3 })
            {
                if (onFound(path)) return;
                continue;
            }

            var canMove = PossibleMoves(passcode + path);
            if (position.Y > 0 && canMove.Top) states.Enqueue((position with { Y = position.Y - 1 }, path + "U"));
            if (position.Y < 3 && canMove.Bottom) states.Enqueue((position with { Y = position.Y + 1 }, path + "D"));
            if (position.X > 0 && canMove.Left) states.Enqueue((position with { X = position.X - 1 }, path + "L"));
            if (position.X < 3 && canMove.Right) states.Enqueue((position with { X = position.X + 1 }, path + "R"));
        }
    }

    private static (bool Top, bool Bottom, bool Left, bool Right) PossibleMoves(string passcode)
    {
        var hash = MD5.HashData(Encoding.UTF8.GetBytes(passcode));
        var top = (hash[0] >> 4) > 10;
        var bottom = (hash[0] & 0xF) > 10;
        var left = (hash[1] >> 4) > 10;
        var right = (hash[1] & 0xF) > 10;
        return (Top: top, Bottom: bottom, Left: left, Right: right);
    }
}