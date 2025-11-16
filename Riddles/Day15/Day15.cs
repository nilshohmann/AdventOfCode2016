using System.Text.RegularExpressions;

namespace AdventOfCode2016.Riddles.Day15;

public partial class Day15 : Riddle, IRiddle
{
    public override uint Day => 15;

    public bool ValidateFirst() => Expect(Solve("input_test.txt"), 5);

    public string SolveFirst() => Solve("input.txt").ToString();

    public bool ValidateSecond() => Expect(Solve("input_test.txt", withAdditionalDisk: true), 85);

    public string SolveSecond() => Solve("input.txt", withAdditionalDisk: true).ToString();

    private int Solve(string filename, bool withAdditionalDisk = false)
    {
        var regex = DiscRegex();

        var discs = ReadInputFile(filename).Split('\n').Select(line =>
        {
            var match = regex.Match(line);
            return (
                Count: int.Parse(match.Groups[1].Value),
                Start: int.Parse(match.Groups[2].Value)
            );
        }).ToList();

        if (withAdditionalDisk)
        {
            discs.Add((Count: 11, Start: 0));
        }

        var time = 0;
        while (true)
        {
            if (Enumerable.Range(0, discs.Count).All(i => (discs[i].Start + time + i + 1) % discs[i].Count == 0))
            {
                return time;
            }

            time++;
        }
    }

    [GeneratedRegex(@"Disc #\d has (\d+) positions; at time=\d+, it is at position (\d+).", RegexOptions.Compiled)]
    private static partial Regex DiscRegex();
}