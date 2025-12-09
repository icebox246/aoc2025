internal class Program
{
    static List<(long, long)> points = new();
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, DAY09!");

        while (Console.ReadLine() is var line && line != null)
        {
            var nums = line.Trim().Split(',').Select(w => long.Parse(w)).ToArray();
            points.Add((nums[0], nums[1]));
        }

        Part1();
        Part2();
    }

    static void Part1()
    {
        long best = 0;
        foreach (var (i, a) in points.Index())
        {
            foreach (var b in points.Skip(i + 1))
            {
                var width = Math.Abs(a.Item1 - b.Item1) + 1;
                var height = Math.Abs(a.Item2 - b.Item2) + 1;
                var area = width * height;
                if (area > best)
                    best = area;
            }
        }

        Console.WriteLine($"Part 1: {best}");
    }

    static Dictionary<long, int> Rescale(List<long> items)
    {
        Dictionary<long, int> xmap = new();

        var xs = items.ToList();
        xs.Sort();

        int renum = 0;
        for (int i = 0; i < xs.Count; i++)
            if (i == 0 || xs[i - 1] != xs[i])
                xmap.Add(xs[i], renum++);

        return xmap;
    }


    static void Part2()
    {
        var xmap = Rescale(points.Select(p => p.Item1).ToList());
        var ymap = Rescale(points.Select(p => p.Item2).ToList());

        int[,] tilemap = new int[ymap.Count, xmap.Count];

        foreach (var (a, b) in points.Zip(points.Skip(1).Append(points.First())))
        {
            tilemap[ymap[a.Item2], xmap[a.Item1]] = 1;
            if (a.Item1 == b.Item1)
                for (var y = ymap[Math.Min(a.Item2, b.Item2)] + 1; y <= ymap[Math.Max(a.Item2, b.Item2)] - 1; y++)
                    tilemap[y, xmap[a.Item1]] = 2;
            else if (a.Item2 == b.Item2)
                for (var x = xmap[Math.Min(a.Item1, b.Item1)] + 1; x <= xmap[Math.Max(a.Item1, b.Item1)] - 1; x++)
                    tilemap[ymap[a.Item2], x] = 2;
            else
                Console.WriteLine($"Wacky line: {a}, {b}");
        }

        void Flood(int x, int y)
        {
            if (x < 0 || y < 0 || y >= tilemap.GetLength(0) || x >= tilemap.GetLength(1))
                return;

            if (tilemap[y, x] != 0)
                return;

            tilemap[y, x] = 3;
            Flood(x - 1, y);
            Flood(x + 1, y);
            Flood(x, y - 1);
            Flood(x, y + 1);
        }

        for (int y = 0; y < tilemap.GetLength(0); y++)
        {
            Flood(0, y);
            Flood(tilemap.GetLength(1) - 1, y);
        }

        for (int x = 0; x < tilemap.GetLength(1); x++)
        {
            Flood(x, 0);
            Flood(x, tilemap.GetLength(0) - 1);
        }

        long best = 0;
        foreach (var (i, a) in points.Index())
        {
            foreach (var b in points.Skip(i + 1))
            {
                var width = Math.Abs(a.Item1 - b.Item1) + 1;
                var height = Math.Abs(a.Item2 - b.Item2) + 1;
                var area = width * height;
                bool IsGoodColor()
                {
                    for (var y = ymap[Math.Min(a.Item2, b.Item2)]; y <= ymap[Math.Max(a.Item2, b.Item2)]; y++)
                        for (var x = xmap[Math.Min(a.Item1, b.Item1)]; x <= xmap[Math.Max(a.Item1, b.Item1)]; x++)
                            if (tilemap[y, x] == 3)
                                return false;

                    return true;
                }
                if (area > best && IsGoodColor())
                {
                    best = area;
                }
            }
        }

        Console.WriteLine($"Part 2: {best}");
    }
}
