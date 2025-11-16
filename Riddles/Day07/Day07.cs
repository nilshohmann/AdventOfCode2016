using System.Text.RegularExpressions;

namespace AdventOfCode2016.Riddles.Day07;

public class Day07 : Riddle, IRiddle
{
    public override uint Day => 7;

    public bool ValidateFirst() => Expect(SolveFirst("input_test_1.txt"), 2);

    public string SolveFirst() => SolveFirst("input.txt").ToString();

    public bool ValidateSecond() => Expect(SolveSecond("input_test_2.txt"), 3);

    public string SolveSecond() => SolveSecond("input.txt").ToString();

    private int SolveFirst(string filename)
    {
        return ReadInputFile(filename).Split('\n').Count(SupportsTls);
    }

    private int SolveSecond(string filename)
    {
        return ReadInputFile(filename).Split('\n').Count(SupportsSsl);
    }

    private static bool SupportsTls(string ip)
    {
        var parts = Regex.Split(ip, @"[\[\]]").Select(ContainsAbba).ToList();

        var containsAbba = false;
        foreach (var (part, index) in parts.Indexed())
        {
            if (index % 2 == 1 && part)
            {
                return false;
            }

            containsAbba = containsAbba || part;
        }

        return containsAbba;
    }

    private static bool ContainsAbba(string part)
    {
        for (var i = 2; i < part.Length - 1; ++i)
        {
            if (part[i] == part[i - 1] && part[i - 2] != part[i] && part[i + 1] == part[i - 2])
            {
                return true;
            }
        }

        return false;
    }

    private static bool SupportsSsl(string ip)
    {
        var parts = Regex.Split(ip, @"[\[\]]");

        var abas = new HashSet<string>();
        var babs = new HashSet<string>();
        foreach (var (part, i) in parts.Indexed())
        {
            if (i % 2 == 0)
            {
                abas.UnionWith(FindAbas(part));
            }
            else
            {
                babs.UnionWith(FindAbas(part));
            }
        }

        foreach (var aba in abas)
        {
            var bab = new string([aba[1], aba[0], aba[1]]) ;
            if (babs.Contains(bab))
            {
                return true;
            }
        }
        return false;
    }

    private static List<string> FindAbas(string part)
    {
        var result = new List<string>();
        for (var i = 1; i < part.Length - 1; ++i)
        {
            if (part[i+1] == part[i -1] && part[i - 1] != part[i])
            {
                result.Add(part[(i-1)..(i+2)]);
            }
        }

        return result;
    }
}