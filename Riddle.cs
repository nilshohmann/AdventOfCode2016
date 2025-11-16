using System.Diagnostics;
using System.Numerics;

namespace AdventOfCode2016
{
    public abstract class Riddle
    {
        public abstract uint Day { get; }

        protected string ReadInputFile(string filename)
        {
            var directory = Directory.GetParent(Directory.GetCurrentDirectory())!.Parent!.Parent!;
            var path = Path.Join(directory.FullName, "Riddles", $"Day{Day:00}");

            var reader = new StreamReader(Path.Join(path, filename));
            return reader.ReadToEnd();
        }

        protected static bool Expect<T>(T result, T expected) where T : IEquatable<T>
        {
            if (expected.Equals(result))
            {
                return true;
            }

            Console.WriteLine($"Expected: {expected}, got: {result}");
            return false;
        }
    }

    public interface IRiddle
    {
        uint Day { get; }

        bool ValidateFirst() => false;

        string SolveFirst() => "";

        bool ValidateSecond() => false;

        string SolveSecond() => "";

        string Execute()
        {
            var (result1, duration1) = ValidateFirst()
                ? Measure(SolveFirst)
                : ("Validation failed", TimeSpan.Zero);
            var (result2, duration2) = ValidateSecond()
                ? Measure(SolveSecond)
                : ("Validation failed", TimeSpan.Zero);

            return string.Join('\n',
                "# Results",
                "| Part | Result | Time |",
                "| --- | --- | --- |",
                $"| 1 | {result1} | {FormatDuration(duration1)} |",
                $"| 2 | {result2} | {FormatDuration(duration2)} |"
            );
        }

        private static (T Result, TimeSpan Duration) Measure<T>(Func<T> action)
        {
            var stopwatch = Stopwatch.StartNew();
            var result = action();
            stopwatch.Stop();
            return (result, stopwatch.Elapsed);
        }

        private static string FormatDuration(TimeSpan duration)
        {
            if (duration < TimeSpan.FromSeconds(1))
            {
                return $"{duration.TotalMilliseconds:0.00}ms";
            }

            return $"{duration.TotalSeconds:0.00}s";
        }
    }
}