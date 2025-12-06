using System.Diagnostics;

internal class Program
{
    static List<string> input_lines = new();

    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, DAY06!");

        while (Console.ReadLine() is var line && line != null)
        {
            input_lines.Add(line);
        }

        Part1();
        Part2();
    }

    static long Calculate(char[] operators, List<List<long>> numbers
        )
    {
        long total = 0;

        foreach (var (x, op) in operators!.Index())
        {
            total += numbers[x].Aggregate(
                (a, b) =>
            {
                switch (op)
                {
                    case '+':
                        return a + b;
                    case '*':
                        return a * b;
                }
                Debug.Assert(false, "Unreachable");
                return 0;
            });
        }

        return total;
    }

    static void Part1()
    {
        char[] operators = new char[0];

        operators = input_lines.Last()
          .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
          .Select(s => s.First())
          .ToArray();

        var numbers = operators.Select(_ => new List<long>()).ToList();

        foreach (var line in input_lines.SkipLast(1))
        {
            foreach (var (x, num) in line
                .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(s => long.Parse(s)).Index())
            {
                numbers[x].Add(num);
            }
        }

        Console.WriteLine($"Part 1: {Calculate(operators, numbers)}");
    }

    static void Part2()
    {
        List<char> operators = new();
        List<List<long>> numbers = input_lines
          .Last()
          .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
          .Select(_ => { return new List<long>(); })
          .ToList();

        foreach (var (x, opc) in input_lines.Last().Index())
        {
            switch (opc)
            {
                case '+':
                    operators.Add(opc);
                    break;
                case '*':
                    operators.Add(opc);
                    break;
                case ' ':
                    break;
            }
            var number = new string(
                input_lines
                .SkipLast(1)
                .Select(row => row[x])
                .ToArray())
              .Trim();
            if (number.Length == 0)
                continue;
            numbers[operators.Count - 1].Add(long.Parse(number));
        }

        Console.WriteLine($"Part 2: {Calculate(operators.ToArray(), numbers)}");
    }
}
