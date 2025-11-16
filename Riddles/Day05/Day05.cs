using System.Security.Cryptography;
using System.Text;

namespace AdventOfCode2016.Riddles.Day05;

public class Day05 : Riddle, IRiddle
{
    public override uint Day => 5;

    public bool ValidateFirst() => Expect(SolveFirst("abc"), "18f47a30");

    public string SolveFirst() => SolveFirst("reyedfim");

    public bool ValidateSecond() => Expect(SolveSecond("abc"), "05ace8e3");

    public string SolveSecond() => SolveSecond("reyedfim");

    private static string SolveFirst(string doorId)
    {
        var passwordBuilder = new StringBuilder();

        Console.Write($"Hacking first door ({doorId}): ________");
        for (var i = 0; passwordBuilder.Length < 8; i++)
        {
            var hash = MD5.HashData(Encoding.UTF8.GetBytes(doorId + i));
            if (hash[0] == 0 && hash[1] == 0 && hash[2] < 0x10)
            {
                passwordBuilder.Append(hash[2].ToString("x2")[1..]);
                Console.Write($"\rHacking first door ({doorId}): {passwordBuilder.ToString().PadRight(8, '_')}");
            }
        }

        Console.WriteLine($"\rHacking first door ({doorId}): {passwordBuilder} success!");
        return passwordBuilder.ToString();
    }

    private static string SolveSecond(string doorId)
    {
        var password = "________".ToList();
        var foundDigits = 0;

        Console.Write($"Hacking second door ({doorId}): ________");
        for (var i = 0; foundDigits < 8; i++)
        {
            var hash = MD5.HashData(Encoding.UTF8.GetBytes(doorId + i));
            if (hash[0] == 0 && hash[1] == 0 && hash[2] < 0x08 && password[hash[2]] == '_')
            {
                password[hash[2]] = hash[3].ToString("x2").ToCharArray()[0];
                foundDigits++;
                Console.Write($"\rHacking second door ({doorId}): {string.Join("", password)}");
            }
        }

        Console.WriteLine($"\rHacking second door ({doorId}): {string.Join("", password)} success!");
        return string.Join("", password);
    }
}