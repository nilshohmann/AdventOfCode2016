using System.Text.RegularExpressions;

namespace AdventOfCode2016.Riddles.Day21;

public class Day21 : Riddle, IRiddle
{
    public override uint Day => 21;

    public bool ValidateFirst() => Expect(SolveFirst("input_test.txt", "abcde"), "decab");

    public string SolveFirst() => SolveFirst("input.txt", "abcdefgh");

    public bool ValidateSecond() => true; // No test data

    public string SolveSecond() => SolveSecond("input.txt", "fbgdceah");

    private string SolveFirst(string filename, string input)
    {
        var operations = ReadInputFile(filename).Split('\n');
        var chars = input.ToList();

        var rotationMap = RotationMap(input.Length);

        foreach (var operation in operations)
        {
            if (SwapPositionRegex.TryMatch(operation, out var swapPositionMatch))
            {
                var values = swapPositionMatch.Groups.Values.Skip(1).Select(g => int.Parse(g.Value)).ToList();
                (chars[values[0]], chars[values[1]]) = (chars[values[1]], chars[values[0]]);
            }
            else if (SwapLetterRegex.TryMatch(operation, out var swapLetterMatch))
            {
                var values = swapLetterMatch.Groups.Values.Skip(1).Select(g => g.Value.First()).ToList();
                for (var i = 0; i < chars.Count; i++)
                {
                    if (chars[i] == values[0]) chars[i] = values[1];
                    else if (chars[i] == values[1]) chars[i] = values[0];
                }
            }
            else if (RotateStepsRegex.TryMatch(operation, out var rotateStepsMatch))
            {
                var values = rotateStepsMatch.Groups.Values.Skip(1).Select(g => g.Value).ToList();
                var count = int.Parse(values[1]);
                if (values[0] == "right") count = chars.Count - count;
                chars = [..chars.Skip(count), ..chars.Take(count)];
            }
            else if (RotatePositionRegex.TryMatch(operation, out var rotatePositionMatch))
            {
                var c = rotatePositionMatch.Groups.Values.Skip(1).Select(g => g.Value).First().First();
                var from = chars.IndexOf(c);
                var to = rotationMap[from];
                var count = from - to;
                if (count < 0) count += chars.Count;
                chars = [..chars.Skip(count), ..chars.Take(count)];
            }
            else if (ReversePositionsRegex.TryMatch(operation, out var reversePositionsMatch))
            {
                var values = reversePositionsMatch.Groups.Values.Skip(1).Select(g => int.Parse(g.Value)).ToList();
                chars =
                [
                    ..chars.Take(values[0]),
                    ..chars.Skip(values[0]).Take(values[1] - values[0] + 1).Reverse(),
                    ..chars.Skip(values[1] + 1),
                ];
            }
            else if (MovePositionsRegex.TryMatch(operation, out var movePositionsMatch))
            {
                var values = movePositionsMatch.Groups.Values.Skip(1).Select(g => int.Parse(g.Value)).ToList();
                var temp = chars[values[0]];
                chars.RemoveAt(values[0]);
                chars.Insert(values[1], temp);
            }
        }

        return string.Join("", chars);
    }

    private string SolveSecond(string filename, string input)
    {
        var operations = ReadInputFile(filename).Split('\n');
        var chars = input.ToList();

        var rotationMap = new Dictionary<int, int>(RotationMap(input.Length)
            .Select(pair => new KeyValuePair<int, int>(pair.Value, pair.Key)));

        foreach (var operation in operations.Reverse())
        {
            if (SwapPositionRegex.TryMatch(operation, out var swapPositionMatch))
            {
                var values = swapPositionMatch.Groups.Values.Skip(1).Select(g => int.Parse(g.Value)).ToList();
                (chars[values[0]], chars[values[1]]) = (chars[values[1]], chars[values[0]]);
            }
            else if (SwapLetterRegex.TryMatch(operation, out var swapLetterMatch))
            {
                var values = swapLetterMatch.Groups.Values.Skip(1).Select(g => g.Value.First()).ToList();
                for (var i = 0; i < chars.Count; i++)
                {
                    if (chars[i] == values[0]) chars[i] = values[1];
                    else if (chars[i] == values[1]) chars[i] = values[0];
                }
            }
            else if (RotateStepsRegex.TryMatch(operation, out var rotateStepsMatch))
            {
                var values = rotateStepsMatch.Groups.Values.Skip(1).Select(g => g.Value).ToList();
                var count = int.Parse(values[1]);
                if (values[0] == "left") count = chars.Count - count;
                chars = [..chars.Skip(count), ..chars.Take(count)];
            }
            else if (RotatePositionRegex.TryMatch(operation, out var rotatePositionMatch))
            {
                var c = rotatePositionMatch.Groups.Values.Skip(1).Select(g => g.Value).First().First();
                var from = chars.IndexOf(c);
                var to = rotationMap[from];
                var count = from - to;
                if (count < 0) count += chars.Count;
                chars = [..chars.Skip(count), ..chars.Take(count)];
            }
            else if (ReversePositionsRegex.TryMatch(operation, out var reversePositionsMatch))
            {
                var values = reversePositionsMatch.Groups.Values.Skip(1).Select(g => int.Parse(g.Value)).ToList();
                chars =
                [
                    ..chars.Take(values[0]),
                    ..chars.Skip(values[0]).Take(values[1] - values[0] + 1).Reverse(),
                    ..chars.Skip(values[1] + 1),
                ];
            }
            else if (MovePositionsRegex.TryMatch(operation, out var movePositionsMatch))
            {
                var values = movePositionsMatch.Groups.Values.Skip(1).Select(g => int.Parse(g.Value)).ToList();
                var temp = chars[values[1]];
                chars.RemoveAt(values[1]);
                chars.Insert(values[0], temp);
            }
        }

        if (SolveFirst(filename, string.Join("", chars)) != input)
        {
            throw new Exception("Validation failed");
        }

        return string.Join("", chars);
    }

    private static Dictionary<int, int> RotationMap(int count)
    {
        return new Dictionary<int, int>(Enumerable.Range(0, count).Select(i =>
        {
            var t = i + (i >= 4 ? i + 2 : i + 1) % count;
            if (t >= count) t -= count;
            return new KeyValuePair<int, int>(i, t);
        }));
    }

    private static readonly Regex SwapPositionRegex =
        new Regex(@"swap position (\d+) with position (\d+)", RegexOptions.Compiled);

    private static readonly Regex SwapLetterRegex =
        new Regex(@"swap letter (\S) with letter (\S)", RegexOptions.Compiled);

    private static readonly Regex RotateStepsRegex =
        new Regex(@"rotate (left|right) (\d+) steps?", RegexOptions.Compiled);

    private static readonly Regex RotatePositionRegex =
        new Regex(@"rotate based on position of letter (\S)", RegexOptions.Compiled);

    private static readonly Regex ReversePositionsRegex =
        new Regex(@"reverse positions (\d+) through (\d+)", RegexOptions.Compiled);

    private static readonly Regex MovePositionsRegex =
        new Regex(@"move position (\d+) to position (\d+)", RegexOptions.Compiled);
}