namespace AdventOfCode2016.Riddles.Day16;

public class Day16 : Riddle, IRiddle
{
    public override uint Day => 16;

    public bool ValidateFirst() => Expect(Solve("10000", 20), "01100");

    public string SolveFirst() => Solve("11011110011011101", 272);

    public bool ValidateSecond() => true; // No test data available

    public string SolveSecond() => Solve("11011110011011101", 35651584);

    private static string Solve(string initial, int length)
    {
        var result = initial.ToCharArray().ToList();

        while (result.Count < length)
        {
            result.Add('0');
            var x = result.Select(c => c == '1' ? '0' : '1').Reverse().Skip(1);
            result.AddRange(x);
        }

        return Checksum(string.Join("", result.Take(length)));
    }

    private static string Checksum(string data)
    {
        if (data.Length % 2 != 0)
        {
            throw new Exception("Can only calculate checksums for even numbers");
        }

        var result = string.Join("", Enumerable.Range(0, data.Length / 2)
            .Select(i => data[2 * i] == data[2 * i + 1] ? '1' : '0'));
        return result.Length % 2 == 0 ? Checksum(result) : result;
    }
}