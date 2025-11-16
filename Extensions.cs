using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode2016;

public static class Extensions
{
    public static (string left, string right) SplitOnce(this string input, char separator)
    {
        var parts = input.Split(separator);
        if (parts.Length != 2)
        {
            throw new Exception($"Invalid input to split once on '{separator}': {input}");
        }

        return (parts[0], parts[1]);
    }

    public static (string left, string right) SplitOnce(this string input, string separator)
    {
        var parts = input.Split(separator);
        if (parts.Length != 2)
        {
            throw new Exception($"Invalid input to split once on '{separator}': {input}");
        }

        return (parts[0], parts[1]);
    }

    public static IEnumerable<(T Item, int Index)> Indexed<T>(this IEnumerable<T> enumerable)
    {
        var i = 0;
        foreach (var e in enumerable) yield return (e, i++);
    }

    public static bool TryMatch(this Regex regex, string input, out Match match)
    {
        match = regex.Match(input);
        return match.Success;
    }

    public static string ToHex(this byte[] bytes, bool upperCase = false)
    {
        var result = new StringBuilder(bytes.Length * 2);

        foreach (var b in bytes)
        {
            result.Append(b.ToString(upperCase ? "X2" : "x2"));
        }

        return result.ToString();
    }
}