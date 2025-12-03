internal class Program
{
    static List<int> moves = new();

    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, DAY01");

        while (true)
        {
            var line = Console.ReadLine();
            if (line == null)
                break;

            var dir = line.First();
            var num = int.Parse(line.Substring(1));
            moves.Add(dir == 'L' ? -num : num);
        }

        Part1();
        Part2();
    }

    static void Part1()
    {
        int position = 50;
        int result = 0;

        foreach (var m in moves)
        {
            position += m;
            position = (position + 100) % 100;
            if (position == 0)
                result++;
        }

        Console.WriteLine($"PART 1: {result}");
    }

    static void Part2()
    {
        int position = 50;
        int result = 0;

        foreach (var m in moves)
        {
            for (int i = 0; i < Math.Abs(m); i++)
            {
                if (m < 0) position--;
                else position++;
                position = (position + 100) % 100;
                if (position == 0)
                    result++;
            }
        }

        Console.WriteLine($"PART 2: {result}");
    }
}
