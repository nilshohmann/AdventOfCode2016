namespace AdventOfCode2016.Riddles.Day18;

public class Day18 : Riddle, IRiddle
{
    public override uint Day => 18;

    public bool ValidateFirst() => Expect(Solve("input_test.txt", 10), 38);

    public string SolveFirst() => Solve("input.txt", 40).ToString();

    public bool ValidateSecond() => true; // No test data available

    public string SolveSecond() => Solve("input.txt", 400000).ToString();

    private int Solve(string filename, int rows)
    {
        var row = ReadInputFile(filename);
        var safeTiles = row.Count(t => t == '.');

        for (var i = 1; i < rows; i++)
        {
            row = '.' + row + '.';
            // ReSharper disable next AccessToModifiedClosure
            row = string.Concat(Enumerable.Range(0, row.Length - 2).Select(t => row[t] == row[t + 2] ? '.' : '^'));
            safeTiles += row.Count(t => t == '.');
        }

        return safeTiles;
    }
}