internal class Program
{
    static bool[,]? map;

    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        List<string> input_lines = new();

        while (Console.ReadLine() is var line && line != null)
        {
            input_lines.Add(line!.Trim());
        }

        map = new bool[input_lines.Count, input_lines.First().Length];

        foreach (var (y, line) in input_lines.Index())
        {
            foreach (var (x, c) in line.Index())
            {
                if (c == '@') map[y, x] = true;
            }
        }

        Part1();
        Part2();
    }

    static void Part1()
    {
        int total = 0;
        for (int y = 0; y < map!.GetLength(0); y++)
        {
            for (int x = 0; x < map.GetLength(1); x++)
            {
                if (!map[y, x]) continue;

                int nbors = 0;
                for (int y1 = Math.Max(0, y - 1); y1 <= Math.Min(y + 1, map.GetLength(1) - 1); y1++)
                {
                    for (int x1 = Math.Max(0, x - 1); x1 <= Math.Min(x + 1, map.GetLength(1) - 1); x1++)
                    {
                        if (x1 == x && y1 == y) continue;
                        if (map[y1, x1]) nbors++;
                    }
                }

                if (nbors < 4)
                {
                    total++;
                }
            }
        }

        Console.WriteLine($"Part 1: {total}");
    }

    static void Part2()
    {
        int total = 0;
        int numremoved = 1;
        while (numremoved > 0)
        {
            numremoved = 0;
            for (int y = 0; y < map!.GetLength(0); y++)
            {
                for (int x = 0; x < map.GetLength(1); x++)
                {
                    if (!map[y, x]) continue;

                    int nbors = 0;
                    for (int y1 = Math.Max(0, y - 1); y1 <= Math.Min(y + 1, map.GetLength(1) - 1); y1++)
                    {
                        for (int x1 = Math.Max(0, x - 1); x1 <= Math.Min(x + 1, map.GetLength(1) - 1); x1++)
                        {
                            if (x1 == x && y1 == y) continue;
                            if (map[y1, x1]) nbors++;
                        }
                    }

                    if (nbors < 4)
                    {
                        total++;
                        map[y, x] = false;
                        numremoved++;
                    }
                }
            }
        }

        Console.WriteLine($"Part 2: {total}");
    }
}
