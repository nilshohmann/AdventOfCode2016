namespace AdventOfCode2016.Riddles.Day25;

public class Day25 : Riddle, IRiddle
{
    public override uint Day => 25;

    public bool ValidateFirst() => true; // No test data

    public string SolveFirst()
    {
        var instructions = ReadInstructions("input.txt");

        for (var a = 0;; a++)
        {
            var prev = '1';
            var count = 0;

            var registers = new Dictionary<char, int>
            {
                { 'a', a },
                { 'b', 0 },
                { 'c', 0 },
                { 'd', 0 },
            };

            var i = 0;
            while (i < instructions.Count)
            {
                var instruction = instructions[i];

                int FirstArgument() => char.IsDigit(instruction[1][0]) || instruction[1][0] == '-'
                    ? int.Parse(instruction[1])
                    : registers[instruction[1][0]];

                int SecondArgument() => char.IsDigit(instruction[2][0]) || instruction[2][0] == '-'
                    ? int.Parse(instruction[2])
                    : registers[instruction[2][0]];

                switch (instruction[0])
                {
                    case "out":
                        var value = FirstArgument();
                        if ((prev == '0' && value != 1) || (prev == '1' && value != 0))
                        {
                            prev = 'X';
                            break;
                        }

                        count++;
                        prev = (char)('0' + value);
                        i++;
                        break;
                    case "cpy":
                        registers[instruction[2][0]] = FirstArgument();
                        i++;
                        break;
                    case "inc":
                        registers[instruction[1][0]]++;
                        i++;
                        break;
                    case "dec":
                        registers[instruction[1][0]]--;
                        i++;
                        break;
                    case "jnz":
                        i += FirstArgument() == 0 ? 1 : SecondArgument();
                        break;
                    default: throw new FormatException($"Invalid instruction: {string.Join(' ', instruction)}");
                }

                if (prev == 'X')
                {
                    break;
                }

                if (count > 100)
                {
                    return a.ToString();
                }
            }
        }
    }

    public bool ValidateSecond() => true; // No test data

    public string SolveSecond() => "FINISHED";

    private List<string[]> ReadInstructions(string filename)
    {
        return ReadInputFile(filename).Split('\n').Select(line => line.Split(' ')).ToList();
    }
}