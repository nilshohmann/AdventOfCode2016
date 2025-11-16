using System.Text;

namespace AdventOfCode2016.Riddles.Day02;

public class Day02 : Riddle, IRiddle
{
    public override uint Day => 2;

    public bool ValidateFirst()
    {
        return Expect(SolveFirst("input_test.txt"), "1985");
    }

    public string SolveFirst()
    {
        return SolveFirst("input.txt");
    }

    public bool ValidateSecond()
    {
        return Expect(SolveSecond("input_test.txt"), "5DB3");
    }

    public string SolveSecond()
    {
        return SolveSecond("input.txt");
    }

    private string SolveFirst(string filename)
    {
        List<List<char>> keypad =
        [
            ['1', '2', '3'],
            ['4', '5', '6'],
            ['7', '8', '9']
        ];

        var position = (x: 1, y: 1);

        var result = new StringBuilder();
        foreach (var instruction in ReadInputFile(filename).Split('\n'))
        {
            foreach (var i in instruction)
            {
                _ = i switch
                {
                    'U' => position.y -= position.y > 0 ? 1 : 0,
                    'L' => position.x -= position.x > 0 ? 1 : 0,
                    'D' => position.y += position.y < 2 ? 1 : 0,
                    'R' => position.x += position.x < 2 ? 1 : 0,
                    _ => throw new Exception($"Invalid instruction: {i}"),
                };
            }

            result.Append(keypad[position.y][position.x]);
        }

        return result.ToString();
    }

    private string SolveSecond(string filename)
    {
        var keypad = new Dictionary<(int, int), char>
        {
            [(2, 0)] = '1',
            [(1, 1)] = '2',
            [(2, 1)] = '3',
            [(3, 1)] = '4',
            [(0, 2)] = '5',
            [(1, 2)] = '6',
            [(2, 2)] = '7',
            [(3, 2)] = '8',
            [(4, 2)] = '9',
            [(1, 3)] = 'A',
            [(2, 3)] = 'B',
            [(3, 3)] = 'C',
            [(2, 4)] = 'D',
        };

        var position = (x: 0, y: 2);

        var result = new StringBuilder();
        foreach (var instruction in ReadInputFile(filename).Split('\n'))
        {
            foreach (var next in instruction.Select(i => i switch
                     {
                         'U' => position with { y = position.y - 1 },
                         'L' => position with { x = position.x - 1 },
                         'D' => position with { y = position.y + 1 },
                         'R' => position with { x = position.x + 1 },
                         _ => throw new Exception($"Invalid instruction: {i}"),
                     }).Where(next => keypad.ContainsKey(next)))
            {
                position = next;
            }

            result.Append(keypad[position]);
        }

        return result.ToString();
    }
}