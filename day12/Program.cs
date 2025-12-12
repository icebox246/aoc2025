internal class Program
{
    class Case
    {
        public int w, h;
        public int[] reqs = new int[6];
    }

    static List<Case> cases = new();

    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, DAY12!");

        for (int i = 0; i < 6 * 5; i++)
            Console.ReadLine();

        while (Console.ReadLine() is var line && line != null)
        {
            var parts = line.Split(':');
            var dims = parts[0].Split('x');

            Case c = new()
            {
                w = int.Parse(dims[0]),
                h = int.Parse(dims[1]),
                reqs = parts[1].Trim().Split(' ').Select(r => int.Parse(r)).ToArray()
            };

            cases.Add(c);
        }

        Part1();
    }

    static void Part1()
    {
        var total = 0;
        foreach (var c in cases)
        {
            if ((c.w / 3) * (c.h / 3) >= c.reqs.Sum())
            {
                total++;
                continue;
            }
        }

        Console.WriteLine($"Part 1: {total}");
    }
}
