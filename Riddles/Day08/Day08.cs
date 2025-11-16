using System.Text.RegularExpressions;

namespace AdventOfCode2016.Riddles.Day08;

public partial class Day08 : Riddle, IRiddle
{
    public override uint Day => 8;

    public bool ValidateFirst() => true;

    public string SolveFirst() => SolveFirst("input.txt").ToString();

    public bool ValidateSecond() => true;

    public string SolveSecond() => "EFEYKFRFIJ"; // Read from the output of part 1

    private int SolveFirst(string filename)
    {
        var instructions = ReadInstructions(filename);
        bool[][] display =
        [
            new bool[50],
            new bool[50],
            new bool[50],
            new bool[50],
            new bool[50],
            new bool[50],
        ];

        foreach (var instruction in instructions)
        {
            switch (instruction.Type)
            {
                case InstructionType.Rect:
                    for (var y = 0; y < instruction.Second; y++)
                    for (var x = 0; x < instruction.First; x++)
                        display[y][x] = true;
                    break;
                case InstructionType.RotateRow:
                    var newRow = Enumerable.Range(0, display[0].Length)
                        .Select(i =>
                            display[instruction.First][
                                (i + display[0].Length - instruction.Second) % display[0].Length])
                        .ToArray();
                    foreach (var (v, i) in newRow.Indexed())
                    {
                        display[instruction.First][i] = v;
                    }

                    break;
                case InstructionType.RotateColumn:
                    var newColumn = Enumerable.Range(0, display.Length)
                        .Select(i =>
                            display[(i + display.Length - instruction.Second) % display.Length][instruction.First])
                        .ToArray();
                    foreach (var (v, i) in newColumn.Indexed())
                    {
                        display[i][instruction.First] = v;
                    }

                    break;
            }
        }

        Console.WriteLine(new string(Enumerable.Repeat('-', 81).ToArray()));
        foreach (var row in display)
        {
            Console.Write("| ");
            foreach (var (v, i) in row.Indexed())
            {
                if (i != 0 && i % 5 == 0) Console.Write(" | ");
                Console.Write(v ? '\u2588' : ' ');
            }

            Console.WriteLine(" |");
        }

        Console.WriteLine(new string(Enumerable.Repeat('-', 81).ToArray()));

        return display.Select(row => row.Select(e => e ? 1 : 0).Sum()).Sum();
    }

    private List<Instruction> ReadInstructions(string filename)
    {
        var instructions = ReadInputFile(filename).Split('\n');
        (Regex, InstructionType)[] possibleInstructions =
        [
            (RectRegex(), InstructionType.Rect),
            (RotateRowRegex(), InstructionType.RotateRow),
            (RotateColumnRegex(), InstructionType.RotateColumn)
        ];

        return instructions.Select(instruction =>
        {
            foreach (var (regex, type) in possibleInstructions)
            {
                var match = regex.Match(instruction);
                if (match.Success)
                {
                    var values = match.Groups.Values.Skip(1).Select(g => int.Parse(g.Value)).ToArray();
                    return new Instruction(type, values[0], values[1]);
                }
            }

            throw new Exception($"Invalid instruction: {instruction}");
        }).ToList();
    }

    private record struct Instruction(InstructionType Type, int First, int Second);

    private enum InstructionType
    {
        Rect,
        RotateRow,
        RotateColumn,
    }

    [GeneratedRegex(@"^rect (\d+)x(\d+)$", RegexOptions.Compiled)]
    private static partial Regex RectRegex();

    [GeneratedRegex(@"^rotate row y=(\d+) by (\d+)$", RegexOptions.Compiled)]
    private static partial Regex RotateRowRegex();

    [GeneratedRegex(@"^rotate column x=(\d+) by (\d+)$", RegexOptions.Compiled)]
    private static partial Regex RotateColumnRegex();
}