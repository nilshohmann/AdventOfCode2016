namespace AdventOfCode2016.Riddles.Day03;

public class Day03 : Riddle, IRiddle
{
    public override uint Day => 3;

    public bool ValidateFirst() => true; // No example data given

    public string SolveFirst()
    {
        return SolveFirst("input.txt").ToString();
    }

    public bool ValidateSecond() => true; // No example data given

    public string SolveSecond()
    {
        return SolveSecond("input.txt").ToString();
    }

    private int SolveFirst(string filename)
    {
        return ReadInputFile(filename).Split('\n').Count(line =>
            IsValidTriangle(line.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray()));
    }

    private int SolveSecond(string filename)
    {
        var lines = ReadInputFile(filename).Split('\n');

        var result = 0;
        for (var i = 0; i < lines.Length; i += 3)
        {
            var data = lines.Skip(i).Take(3).Select(line =>
                line.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray()).ToArray();
            if (IsValidTriangle(data[0][0], data[1][0], data[2][0])) result++;
            if (IsValidTriangle(data[0][1], data[1][1], data[2][1])) result++;
            if (IsValidTriangle(data[0][2], data[1][2], data[2][2])) result++;
        }

        return result;
    }

    private static bool IsValidTriangle(params int[] numbers)
    {
        return numbers.Length == 3 &&
               numbers[0] + numbers[1] > numbers[2] &&
               numbers[0] + numbers[2] > numbers[1] &&
               numbers[1] + numbers[2] > numbers[0];
    }
}