using System.Security.Cryptography;
using System.Text;

namespace AdventOfCode2016.Riddles.Day14;

public class Day14 : Riddle, IRiddle
{
    public override uint Day => 14;

    public bool ValidateFirst() => Expect(Solve("abc", false), 22728);

    public string SolveFirst() => Solve("yjdafjpo", false).ToString();

    public bool ValidateSecond() => Expect(Solve("abc", true), 22551);

    public string SolveSecond() => Solve("yjdafjpo", true).ToString();

    private static int Solve(string salt, bool extended)
    {
        var keys = new List<int>();

        var pendingTriplets = new Queue<(int, byte)>();
        var foundQuintuples = new Dictionary<byte, List<int>>();
        for (byte i = 0; i <= 0xF; i++)
        {
            foundQuintuples[i] = [];
        }

        var index = 0;
        while (keys.Count < 64)
        {
            var hash = Hash(salt + index, extended);

            var prev = 0xFF;
            var count = 0;

            foreach (var b in hash)
            {
                if (b != prev)
                {
                    prev = b;
                    count = 1;
                    continue;
                }

                count++;
                if (count == 3)
                {
                    pendingTriplets.Enqueue((index, b));
                }

                if (count == 5)
                {
                    foundQuintuples[b].Add(index);
                    break;
                }
            }

            while (pendingTriplets.Count > 0)
            {
                var (pendingIndex, pendingByte) = pendingTriplets.Peek();
                if (pendingIndex + 1000 < index)
                {
                    pendingTriplets.Dequeue();
                    continue;
                }

                if (foundQuintuples[pendingByte].Any(quintupleIndex => quintupleIndex > pendingIndex))
                {
                    pendingTriplets.Dequeue();
                    keys.Add(pendingIndex);
                    continue;
                }

                break;
            }

            index++;
        }

        keys.Sort();

        return keys[63];
    }

    private static byte[] Hash(string s, bool extended = false)
    {
        if (extended)
        {
            for (var i = 0; i < 2016; i++)
            {
                s = MD5.HashData(Encoding.UTF8.GetBytes(s)).ToHex();
            }
        }

        var hash = MD5.HashData(Encoding.UTF8.GetBytes(s));
        var result = new byte[hash.Length * 2];
        for (var i = 0; i < hash.Length; i++)
        {
            result[i * 2] = (byte)(hash[i] >> 4);
            result[i * 2 + 1] = (byte)(hash[i] & 0xF);
        }

        return result;
    }
}