namespace AdventOfCode2016.Riddles.Day23;

public class Day23 : Riddle, IRiddle
{
    public override uint Day => 23;

    public bool ValidateFirst() => Expect(Solve("input_test.txt", 7), 3);

    public string SolveFirst() => Solve("input.txt", 7).ToString();

    public bool ValidateSecond() => true; // No test data

    public string SolveSecond() => Program(12).ToString();

    // Input instructions translated to code
    private static int Program(int a)
    {
        var b = a - 1;

        // At operation in line 16 (tlg c) c is 2 * b and toggles the operations at lines 36, 34, ..., until operation
        // at line 18 (jnz 1 c) is toggled which breaks the loop.
        while (b > 0)
        {
            a *= b;
            b--;
        }

        // We just need to consider the remaining instructions keeping the toggled ones in mind.
        a += 81 * 94;

        return a;
    }

    private int Solve(string filename, int a)
    {
        var instructions = ReadInstructions(filename);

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
                case "tgl":
                    var target = i + FirstArgument();
                    if (target >= 0 && target < instructions.Count)
                    {
                        if (instructions[target].Length == 2)
                        {
                            instructions[target][0] = instructions[target][0] == "inc" ? "dec" : "inc";
                        }
                        else
                        {
                            instructions[target][0] = instructions[target][0] == "jnz" ? "cpy" : "jnz";
                        }
                    }

                    i++;
                    break;
                default: throw new FormatException($"Invalid instruction: {string.Join(' ', instruction)}");
            }
        }

        return registers['a'];
    }

    private List<string[]> ReadInstructions(string filename)
    {
        return ReadInputFile(filename).Split('\n').Select(line => line.Split(' ')).ToList();
    }
}