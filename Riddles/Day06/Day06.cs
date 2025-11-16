namespace AdventOfCode2016.Riddles.Day06;

public class Day06 : Riddle, IRiddle
{
    public override uint Day => 6;

    public bool ValidateFirst() => Expect(Decode("input_test.txt", true), "easter");

    public string SolveFirst() => Decode("input.txt", true);

    public bool ValidateSecond() => Expect(Decode("input_test.txt", false), "advent");

    public string SolveSecond() => Decode("input.txt", false);

    private string Decode(string filename, bool descending)
    {
        List<Dictionary<char, int>> counts = [];

        foreach (var line in ReadInputFile(filename).Split('\n'))
        {
            if (counts.Count == 0)
            {
                for (var _ = 0; _ < line.Length; _++)
                {
                    counts.Add(new Dictionary<char, int>());
                }
            }

            var i = 0;
            foreach (var c in line)
            {
                if (!counts[i].TryAdd(c, 1))
                {
                    counts[i][c]++;
                }

                i++;
            }
        }

        return string.Join("",
            counts.Select(c => (descending ? c.OrderByDescending(p => p.Value) : c.OrderBy(p => p.Value)).First().Key));
    }
}