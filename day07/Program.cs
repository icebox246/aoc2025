internal class Program
{
    static char[,]? map;
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, DAY07!");

        List<string> lines = new();
        while (Console.ReadLine() is var line && line != null)
        {
            lines.Add(line.Trim());
        }

        map = new char[lines.Count, lines.First().Length];
        for (int y = 0; y < lines.Count; y++)
        {
            for (int x = 0; x < lines.First().Length; x++)
            {
                map[y, x] = lines[y][x];
            }
        }


        BothParts();
    }

    static void BothParts()
    {
        var num_possibs = new long[map!.GetLength(0), map.GetLength(1)];
        var visited = new bool[map!.GetLength(0), map.GetLength(1)];

        var total_splits = 0;

        var queue = new Queue<(int, int)>();

        {
            var starting = 0;
            for (int x = 0; x < map.GetLength(1); x++)
                if (map[0, x] == 'S') { starting = x; break; }

            queue.Enqueue((starting, 0));
            num_possibs[0, starting] = 1;
        }

        while (queue.Count > 0 && queue.Dequeue() is var (cx, cy))
        {
            if (cy + 1 >= map.GetLength(0))
                continue;
            switch (map[cy + 1, cx])
            {
                case '.':
                    num_possibs[cy + 1, cx] += num_possibs[cy, cx];
                    if (!visited[cy + 1, cx])
                    {
                        visited[cy + 1, cx] = true;
                        queue.Enqueue((cx, cy + 1));
                    }
                    break;
                case '^':
                    total_splits++;
                    if (cx - 1 >= 0)
                    {
                        num_possibs[cy + 1, cx - 1] += num_possibs[cy, cx];
                        if (!visited[cy + 1, cx - 1])
                        {
                            visited[cy + 1, cx - 1] = true;
                            queue.Enqueue((cx - 1, cy + 1));
                        }
                    }
                    if (cx + 1 < map.GetLength(1))
                    {
                        num_possibs[cy + 1, cx + 1] += num_possibs[cy, cx];
                        if (!visited[cy + 1, cx + 1])
                        {
                            visited[cy + 1, cx + 1] = true;
                            queue.Enqueue((cx + 1, cy + 1));
                        }
                    }
                    break;
            }
        }

        long total_possibs = 0;
        for (int x = 0; x < map.GetLength(1); x++)
        {
            total_possibs += num_possibs[map.GetLength(0) - 1, x];
        }

        Console.WriteLine($"Part 1: {total_splits}");
        Console.WriteLine($"Part 2: {total_possibs}");
    }
}
