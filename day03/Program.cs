internal class Program
{
    static List<List<int>> banks = new();
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, DAY03!");

        while (Console.ReadLine() is var s && s != null)
        {
            banks.Add(s.Select(c => int.Parse(c.ToString())).ToList());
        }

        Part1();
        Part2();
    }

    static void Part1()
    {
        int total = 0;
        foreach (var bank in banks)
        {
            int first_digit = bank.SkipLast(1).Max();
            int second_digit = bank.Skip(bank.IndexOf(first_digit) + 1).Max();
            int joltage = first_digit * 10 + second_digit;
            total += joltage;
        }

        Console.WriteLine($"Part 1: {total}");
    }

    static void Part2()
    {
        long total = 0;
        foreach (var bank in banks)
        {
            int eaten = 0;
            long joltage = 0;
            for (int d = 1; d <= 12; d++)
            {
                int digit = bank.Skip(eaten).SkipLast(12 - d).Max();
                eaten += bank.Skip(eaten).ToList().IndexOf(digit) + 1;
                joltage *= 10;
                joltage += digit;
            }
            total += joltage;
        }

        Console.WriteLine($"Part 2: {total}");
    }
}
