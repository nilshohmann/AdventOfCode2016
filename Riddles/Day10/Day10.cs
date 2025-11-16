using System.Text.RegularExpressions;

namespace AdventOfCode2016.Riddles.Day10;

public partial class Day10 : Riddle, IRiddle
{
    public override uint Day => 10;

    public bool ValidateFirst() => Expect(SolveFirst("input_test.txt", [2, 5]), 2);

    public string SolveFirst() => SolveFirst("input.txt", [17, 61]).ToString();

    public bool ValidateSecond() => Expect(SolveSecond("input_test.txt"), 30);

    public string SolveSecond() => SolveSecond("input.txt").ToString();

    private int SolveFirst(string filename, int[] target)
    {
        var bots = ReadBots(filename);

        var bot = bots.FirstOrDefault(g => g.Value.Chips.Count == 2);
        while (bot.Value.Chips != null)
        {
            var chips = bot.Value.Chips.Order().ToArray();
            if (chips[0] == target[0] && chips[1] == target[1])
            {
                return bot.Key;
            }

            var (lowTarget, lowId) = bot.Value.Low.SplitOnce(' ');
            if (lowTarget == "bot")
                bots[int.Parse(lowId)].Chips.Add(chips[0]);

            var (highTarget, highId) = bot.Value.High.SplitOnce(' ');
            if (highTarget == "bot")
                bots[int.Parse(highId)].Chips.Add(chips[1]);

            bot.Value.Chips.Clear();
            bot = bots.FirstOrDefault(g => g.Value.Chips.Count == 2);
        }

        return 0;
    }

    private int SolveSecond(string filename)
    {
        var bots = ReadBots(filename);
        var outputs = new Dictionary<int, int>();

        var bot = bots.FirstOrDefault(g => g.Value.Chips.Count == 2);
        while (bot.Value.Chips != null)
        {
            var chips = bot.Value.Chips.Order().ToArray();

            var (lowTarget, lowId) = bot.Value.Low.SplitOnce(' ');
            if (lowTarget == "bot")
                bots[int.Parse(lowId)].Chips.Add(chips[0]);
            else
                outputs[int.Parse(lowId)] = chips[0];

            var (highTarget, highId) = bot.Value.High.SplitOnce(' ');
            if (highTarget == "bot")
                bots[int.Parse(highId)].Chips.Add(chips[1]);
            else
                outputs[int.Parse(highId)] = chips[1];

            bot.Value.Chips.Clear();
            bot = bots.FirstOrDefault(g => g.Value.Chips.Count == 2);
        }

        return outputs[0] * outputs[1] * outputs[2];
    }

    private Dictionary<int, Bot> ReadBots(string filename)
    {
        var valueRegex = ValueRegex();
        var botRegex = BotRegex();

        var bots = new Dictionary<int, Bot>();
        foreach (var line in ReadInputFile(filename).Split('\n').Order())
        {
            if (botRegex.TryMatch(line, out var botMatch))
            {
                var values = botMatch.Groups.Values.Skip(1).Select(g => g.Value).ToList();
                bots.Add(int.Parse(values[0]), new Bot(values[1], values[2], []));
            }
            else if (valueRegex.TryMatch(line, out var valueMatch))
            {
                var values = valueMatch.Groups.Values.Skip(1).Select(g => int.Parse(g.Value)).ToList();
                bots[values[1]].Chips.Add(values[0]);
            }
            else
            {
                throw new ArgumentException($"Invalid input: {line}");
            }
        }

        return bots;
    }

    [GeneratedRegex(@"^value (\d+) goes to bot (\d+)$", RegexOptions.Compiled)]
    private static partial Regex ValueRegex();

    [GeneratedRegex(@"^bot (\d+) gives low to (\S+ \d+) and high to (\S+ \d+)$",
        RegexOptions.Compiled)]
    private static partial Regex BotRegex();

    private readonly record struct Bot(string Low, string High, List<int> Chips)
    {
        public override string ToString()
        {
            return $"Bot('{Low}', '{High}', [{string.Join(", ", Chips)}])";
        }
    }
}