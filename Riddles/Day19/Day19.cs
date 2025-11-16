namespace AdventOfCode2016.Riddles.Day19;

public class Day19 : Riddle, IRiddle
{
    public override uint Day => 19;

    public bool ValidateFirst() => Expect(SolveFirst(5), 3) && Expect(SolveFirst(6), 5);

    public string SolveFirst() => SolveFirst(3005290).ToString();

    public bool ValidateSecond() => Expect(SolveSecond(10), 1) && Expect(SolveSecond(6), 3);

    public string SolveSecond() => SolveSecond(3005290).ToString();

    private static int SolveFirst(int count)
    {
        var i = 0;
        var step = 1;

        while (count > 1)
        {
            step *= 2;
            if (count % 2 != 0)
            {
                i += step;
            }

            count /= 2;
        }

        return i + 1;
    }

    private static int SolveSecond(ulong count)
    {
        var bits = new NumberBits(count);

        ulong i = 0;
        ulong target = count / 2;

        while (count > 1)
        {
            bits[target] = true;

            target = bits.Next(target);
            if (count % 2 != 0)
            {
                target = bits.Next(target);
            }

            i = bits.Next(i);
            count--;
        }

        return (int)(i + 1);
    }
}

internal class NumberBits(ulong length)
{
    private readonly ulong[] _storage = new ulong[(length + 63) / 64];

    public bool this[ulong bit]
    {
        get
        {
            var bank = bit / 64;
            var mask = 1ul << (int)(bit % 64);

            return (_storage[bank] & mask) != 0;
        }
        set
        {
            var bank = bit / 64;
            var mask = 1ul << (int)(bit % 64);

            if (value)
            {
                _storage[bank] |= mask;
            }
            else
            {
                _storage[bank] &= ~mask;
            }
        }
    }

    public ulong Next(ulong index)
    {
        index = (index + 1) % length;
        while (this[index])
        {
            index = (index + 1) % length;
        }

        return index;
    }
}