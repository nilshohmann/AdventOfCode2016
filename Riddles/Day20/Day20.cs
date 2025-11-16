namespace AdventOfCode2016.Riddles.Day20;

public class Day20 : Riddle, IRiddle
{
    public override uint Day => 20;

    public bool ValidateFirst() => Expect(SolveFirst("input_test.txt"), 3u);

    public string SolveFirst() => SolveFirst("input.txt").ToString();

    public bool ValidateSecond() => true; // No test data

    public string SolveSecond() => SolveSecond("input.txt").ToString();

    private uint SolveFirst(string filename)
    {
        var ranges = ReadInputFile(filename).Split('\n')
            .Select(line => line.SplitOnce('-'))
            .Select(r => (start: uint.Parse(r.left), end: uint.Parse(r.right)))
            .OrderBy(r => r.start)
            .ToList();

        var min = 0u;
        foreach (var range in ranges.Where(range => range.start <= min && range.end > min))
        {
            min = range.end + 1;
        }

        return min;
    }

    private uint SolveSecond(string filename)
    {
        var ranges = ReadInputFile(filename).Split('\n')
            .Select(line => line.SplitOnce('-'))
            .Select(r => (start: uint.Parse(r.left), end: uint.Parse(r.right)))
            .OrderBy(r => r.start)
            .ToList();

        var cleanRanges = ranges.Take(1).ToList();

        foreach (var range in ranges.Skip(1))
        {
            var lastRange = cleanRanges.Last();
            if (range.start <= lastRange.end)
            {
                lastRange = (start: Math.Min(lastRange.start, range.start), end: Math.Max(lastRange.end, range.end));
                cleanRanges[^1] = lastRange;
            }
            else
            {
                cleanRanges.Add(range);
            }
        }

        var result = uint.MaxValue;
        foreach (var (start, end) in cleanRanges)
        {
            result -= end - start + 1;
        }

        return result + 1;
    }
}