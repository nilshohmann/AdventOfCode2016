using AdventOfCode2016;
using AdventOfCode2016.Riddles.Day01;
using AdventOfCode2016.Riddles.Day02;
using AdventOfCode2016.Riddles.Day03;
using AdventOfCode2016.Riddles.Day04;
using AdventOfCode2016.Riddles.Day05;
using AdventOfCode2016.Riddles.Day06;
using AdventOfCode2016.Riddles.Day07;
using AdventOfCode2016.Riddles.Day08;
using AdventOfCode2016.Riddles.Day09;
using AdventOfCode2016.Riddles.Day10;
using AdventOfCode2016.Riddles.Day11;
using AdventOfCode2016.Riddles.Day12;
using AdventOfCode2016.Riddles.Day13;
using AdventOfCode2016.Riddles.Day14;
using AdventOfCode2016.Riddles.Day15;
using AdventOfCode2016.Riddles.Day16;
using AdventOfCode2016.Riddles.Day17;
using AdventOfCode2016.Riddles.Day18;
using AdventOfCode2016.Riddles.Day19;
using AdventOfCode2016.Riddles.Day20;
using AdventOfCode2016.Riddles.Day21;
using AdventOfCode2016.Riddles.Day22;
using AdventOfCode2016.Riddles.Day23;
using AdventOfCode2016.Riddles.Day24;
using AdventOfCode2016.Riddles.Day25;

List<IRiddle> riddles =
[
    new Day01(),
    new Day02(),
    new Day03(),
    new Day04(),
    new Day05(),
    new Day06(),
    new Day07(),
    new Day08(),
    new Day09(),
    new Day10(),
    new Day11(),
    new Day12(),
    new Day13(),
    new Day14(),
    new Day15(),
    new Day16(),
    new Day17(),
    new Day18(),
    new Day19(),
    new Day20(),
    new Day21(),
    new Day22(),
    new Day23(),
    new Day24(),
    new Day25(),
];

var day = GetDay();
Console.WriteLine($"Solving day {day}");
Console.WriteLine(riddles[day - 1].Execute());
return;

static int GetDay()
{
    if (int.TryParse(Environment.GetEnvironmentVariable("DAY") ?? "", out var envDay))
    {
        return envDay;
    }

    while (true)
    {
        Console.Write("Which day do you want to solve [1-25]? ");
        if (int.TryParse(Console.ReadLine(), out var day) && day is >= 1 and <= 25)
        {
            return day;
        }

        Console.WriteLine("Please enter a valid day!");
    }
}