using System.Diagnostics;

internal class Program
{
    static List<(long, long)> ranges = new();

    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, DAY02!");

        var line = Console.ReadLine();

        foreach (var range_string in line!.Split(','))
        {
            var elems = range_string.Split('-');
            Debug.Assert(elems.Length == 2);

            var begin = long.Parse(elems[0]);
            var end = long.Parse(elems[1]);

            ranges.Add((begin, end));
        }

        Part1();
        Part2();
    }

    static List<long> FindDoubled(long begin, long end)
    {
        List<long> nums = new();
        for (var i = begin; i <= end; i++)
        {
            var s = i.ToString();
            if (s.Length % 2 == 1) continue;
            if (s.Substring(0, s.Length / 2) == s.Substring(s.Length / 2))
                nums.Add(i);
        }
        return nums;
    }

    static void Part1()
    {
        long total =
        ranges.Select((r) =>
        {
            return FindDoubled(r.Item1, r.Item2).Sum();
        }).Sum();

        Console.WriteLine($"Part 1: {total}");
    }

    static List<long> FindMultipped(long begin, long end)
    {
        List<long> nums = new();
        for (var i = begin; i <= end; i++)
        {
            if (i < 10)
                continue;
            var s = i.ToString();
            if (s.All(c => c == s[0]))
            {
                nums.Add(i);
                continue;
            }
            for (int d = 2; d <= s.Length / 2; d++)
            {
                if (s.Length % d != 0) continue;
                var pattern = s.Substring(0, s.Length / d).ToCharArray();
                if (s.Chunk(s.Length / d).All(c => c.SequenceEqual(pattern)))
                {
                    nums.Add(i);
                    break;
                }
            }
        }
        return nums;
    }

    static void Part2()
    {
        long total =
        ranges.Select((r) =>
        {
            var ress = FindMultipped(r.Item1, r.Item2);
            // Console.WriteLine($"{r} -> {String.Join(',', ress.Select(x => x.ToString()))}");
            return ress.Sum();
        }).Sum();

        Console.WriteLine($"Part 2: {total}");
    }
}
