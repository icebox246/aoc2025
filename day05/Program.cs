using System.Diagnostics;

internal class Program
{
    static List<(long, long)> ranges = new();
    static List<long> items = new();

    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, DAY05!");

        while (Console.ReadLine() is var line && line != null)
        {
            if (line.Trim().Length == 0)
                break;

            var words = line.Trim().Split('-');
            Debug.Assert(words.Length == 2);
            var start = long.Parse(words[0]);
            var end = long.Parse(words[1]);

            ranges.Add((start, end));
        }

        while (Console.ReadLine() is var line && line != null)
        {
            var item = long.Parse(line.Trim());
            items.Add(item);
        }

        Part1();
        Part2();
    }

    static void Part1()
    {
        Dictionary<long, int> remapping = new();

        foreach (var (a, b) in ranges)
        {
            remapping.TryAdd(a, 0);
            remapping.TryAdd(b, 0);
        }

        foreach (var i in items)
        {
            remapping.TryAdd(i, 0);
        }

        var keys = remapping.Keys.ToList();
        keys.Sort();

        foreach (var (idx, key) in keys.Index())
        {
            remapping[key] = idx;
        }

        bool[] lut = new bool[keys.Count];

        foreach (var (a, b) in ranges)
        {
            var ma = remapping[a];
            var mb = remapping[b];
            for (int i = ma; i <= mb; i++)
            {
                lut[i] = true;
            }
        }

        int total = items.Count(i => lut[remapping[i]]);

        Console.WriteLine($"Part 1: {total}");
    }

    static void Part2()
    {
        var sortedRanges = ranges.ToList();
        sortedRanges.Sort();

        List<(long, long)> mergedRanges = new();

        var (ca, cb) = sortedRanges.First();
        foreach (var (a, b) in sortedRanges.Skip(1))
        {
            if (a > cb)
            {
                mergedRanges.Add((ca, cb));
                ca = a;
            }
            cb = Math.Max(b, cb);
        }
        mergedRanges.Add((ca, cb));

        var total = mergedRanges.Select((r) => r.Item2 - r.Item1 + 1).Sum();

        Console.WriteLine($"Part 2: {total}");
    }
}
