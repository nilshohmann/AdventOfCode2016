namespace AdventOfCode2016.Riddles.Day12;

public class Day12 : Riddle, IRiddle
{
    public override uint Day => 12;

    public bool ValidateFirst() => Expect(Solve("input_test.txt", 0), 42);

    public string SolveFirst() => Program(0).ToString();

    public bool ValidateSecond() => Expect(Solve("input_test.txt", 1), 42);

    public string SolveSecond() => Program( 1).ToString();

    // Input instructions translated to code
    private static int Program(int c)
    {
        var (a, b, d) = (1, 1, c == 0 ? 26 : 33);

        while (d != 0)
        {
            c = a;
            a += b;
            b = c;
            d--;
        }

        return a + 16 * 17;
    }

    private int Solve(string filename, int c)
    {
        var instructions = ReadInstructions(filename);

        var registers = new Dictionary<char, int>
        {
            { 'a', 0 },
            { 'b', 0 },
            { 'c', c },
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