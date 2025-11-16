namespace AdventOfCode2016.Riddles.Day04;

public class Day04 : Riddle, IRiddle
{
    public override uint Day => 4;

    public bool ValidateFirst() => Expect(SolveFirst("input_test_1.txt"), 1514);

    public string SolveFirst() => SolveFirst("input.txt").ToString();

    // Can be tested with 'qzmt-zixmtkozy-ivhz-343[zimto]' -> 'very encrypted name'
    public bool ValidateSecond() => Expect(SolveSecond("input_test_2.txt"), 324);

    public string SolveSecond() => SolveSecond("input.txt").ToString();

    private int SolveFirst(string filename)
    {
        return ReadRooms(filename).Select(room => room.IsReal() ? room.Id : 0).Sum();
    }

    private int SolveSecond(string filename)
    {
        foreach (var room in ReadRooms(filename).Where(room => room.IsReal()))
        {
            var message = room.Decrypt();
            if (message.Contains("north") && message.Contains("pole"))
            {
                return room.Id;
            }
        }

        return -1;
    }

    private IEnumerable<Room> ReadRooms(string filename)
    {
        return ReadInputFile(filename).Split('\n').Select(line =>
        {
            var (data, checksum) = line.SplitOnce('[');
            checksum = checksum[..^1];

            var i = data.LastIndexOf('-');
            var id = int.Parse(data[(i + 1)..]);

            return new Room(id, data[..i], checksum);
        });
    }

    private readonly record struct Room(int Id, string Content, string Checksum)
    {
        public bool IsReal()
        {
            var counts = new Dictionary<char, int>();

            foreach (var c in Content.Where(c => c != '-'))
            {
                if (!counts.TryAdd(c, 1))
                {
                    counts[c]++;
                }
            }

            var expected = counts.Values.OrderDescending().Take(Checksum.Length).ToList();
            var actual = Checksum.Select(c => counts.GetValueOrDefault(c, 0)).ToList();

            return actual.SequenceEqual(expected);
        }

        public string Decrypt()
        {
            var id = Id;
            return string.Join("", Content.Select(c => c == '-' ? ' ' : Shift(c, id)));
        }
    }

    private static List<char> Alphabet = "abcdefghijklmnopqrstuvwxyz".ToList();

    private static char Shift(char c, int count)
    {
        return Alphabet[(Alphabet.IndexOf(c) + count) % Alphabet.Count];
    }
}