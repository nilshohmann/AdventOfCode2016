namespace AdventOfCode2016.Riddles.Day09;

public class Day09 : Riddle, IRiddle
{
    public override uint Day => 9;

    public bool ValidateFirst() =>
        Expect(Decompress("ADVENT"), 6) &&
        Expect(Decompress("A(1x5)BC"), 7) &&
        Expect(Decompress("(3x3)XYZ"), 9) &&
        Expect(Decompress("A(2x2)BCD(2x2)EFG"), 11) &&
        Expect(Decompress("(6x1)(1x3)A"), 6) &&
        Expect(Decompress("X(8x2)(3x3)ABCY"), 18);

    public string SolveFirst() => SolveFirst("input.txt").ToString();

    private long SolveFirst(string filename)
    {
        var data = ReadInputFile(filename);
        return Decompress(data);
    }

    public bool ValidateSecond() =>
        Expect(Decompress("(3x3)XYZ", true), 9) &&
        Expect(Decompress("X(8x2)(3x3)ABCY", true), 20) &&
        Expect(Decompress("(27x12)(20x12)(13x14)(7x10)(1x12)A", true), 241920) &&
        Expect(Decompress("(25x3)(3x3)ABC(2x3)XY(5x2)PQRSTX(18x9)(3x2)TWO(5x7)SEVEN", true), 445);

    public string SolveSecond() => SolveSecond("input.txt").ToString();

    private long SolveSecond(string filename)
    {
        var data = ReadInputFile(filename);
        return Decompress(data, true);
    }

    private static long Decompress(string data, bool recursive = false)
    {
        var length = 0L;

        var i = 0;
        var next = data.IndexOf('(', i);
        while (next >= 0)
        {
            length += next - i;
            var marker = data[next..(data.IndexOf(')', next) + 1)];
            var (left, right) = marker[1..^1].SplitOnce('x');
            var (count, amount) = (int.Parse(left), int.Parse(right));

            if (recursive)
            {
                length += Decompress(data.Substring(next + marker.Length, count), true) * amount;
            }
            else
            {
                length += count * amount;
            }

            i = next + marker.Length + count;
            next = data.IndexOf('(', i);
        }

        length += data.Length - i;

        return length;
    }
}