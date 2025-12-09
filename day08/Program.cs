using Point = (long, long, long);

class UnionSet
{
    int[] repr;

    public UnionSet(int size)
    {
        repr = new int[size].Index()
            .Select((v) => v.Index)
            .ToArray();
    }

    public int Find(int id)
    {
        if (repr[id] == id)
            return id;
        else
            return repr[id] = Find(repr[id]);

    }

    public void Union(int a, int b)
    {
        int ra = Find(a);
        int rb = Find(b);
        repr[ra] = rb;
    }

    public bool Connected(int a, int b)
    {
        int ra = Find(a);
        int rb = Find(b);
        return ra == rb;
    }
}

internal class Program
{
    static int pair_count = 0;
    static List<Point> junctions = new();

    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, DAY08!");
        if (args.Length < 1)
        {
            Console.WriteLine("Missing args");
            return;
        }

        pair_count = int.Parse(args[0]);

        while (Console.ReadLine() is var line && line != null)
        {
            var coords = line!.Trim()
                .Split(',')
                .Select(word => long.Parse(word))
                .ToArray();
            junctions.Add((coords[0], coords[1], coords[2]));
        }

        Part1();
    }

    static long Distance2(Point a, Point b)
    {
        return (long)(Math.Pow(a.Item1 - b.Item1, 2) + Math.Pow(a.Item2 - b.Item2, 2) + Math.Pow(a.Item3 - b.Item3, 2));
    }

    static void Part1()
    {
        List<(long, int, int)> distances = new();
        long x_dist = 0;

        for (int i = 0; i < junctions.Count; i++)
            for (int j = i + 1; j < junctions.Count; j++)
                distances.Add((Distance2(junctions[i], junctions[j]), i, j));

        distances.Sort();

        var us = new UnionSet(junctions.Count);

        foreach (var (_, i, j) in distances.Take(pair_count))
        {
            if (us.Connected(i, j))
                continue;

            us.Union(i, j);
            x_dist = junctions[i].Item1 * junctions[j].Item1;
        }

        Dictionary<int, int> counts = new();

        for (int i = 0; i < junctions.Count; i++)
        {
            var ri = us.Find(i);
            if (counts.ContainsKey(ri))
                counts[ri]++;
            else
                counts.Add(ri, 1);
        }

        var values = counts.Values.ToList();
        values.Sort();
        var total = values.TakeLast(3).Aggregate((a, b) => a * b);
        Console.WriteLine($"Part 1: {total}");
        Console.WriteLine($"Part 2: {x_dist}");
    }
}
