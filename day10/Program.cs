using Microsoft.Z3;

internal class Program
{
    struct Case
    {
        public int num_indicators;
        public int desired;
        public List<int> buttons;
        public List<int> joltages;
    }

    static List<Case> cases = new();

    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, DAY10!");

        while (Console.ReadLine() is var line && line != null)
        {
            var words = line.Split(' ');

            int num_indicators = 0;
            int desired = 0;
            List<int> buttons = new();
            List<int> joltages = new();

            foreach (var word in words)
            {
                if (word.StartsWith('['))
                {
                    foreach (var c in word.Substring(1, word.Length - 2).Reverse())
                    {
                        num_indicators++;
                        desired <<= 1;
                        if (c == '#')
                            desired |= 1;
                    }
                }

                else if (word.StartsWith('('))
                {
                    int button = 0;
                    foreach (var item in word.Substring(1, word.Length - 2).Split(','))
                    {
                        button |= 1 << int.Parse(item);
                    }
                    buttons.Add(button);
                }

                else if (word.StartsWith('{'))
                {
                    joltages = word.Substring(1, word.Length - 2).Split(',').Select(w => int.Parse(w)).ToList();
                }
            }

            cases.Add(new Case()
            {
                num_indicators = num_indicators,
                desired = desired,
                buttons = buttons,
                joltages = joltages,
            });
        }

        Part1();
        Part2();
    }

    static void Part1()
    {
        var total = cases.Select(c =>
        {
            // Console.WriteLine($"Desired: {Convert.ToString(c.desired, 2).PadLeft(c.num_indicators, '0')}");
            // foreach (var button in c.buttons)
            //     Console.WriteLine($"Buttons: {Convert.ToString(button, 2).PadLeft(c.num_indicators, '0')}");
            int best = 1000000;
            for (int i = 0; i < (1 << c.buttons.Count); i++)
            {
                // Console.WriteLine($"Checking: {Convert.ToString(i, 2).PadLeft(c.buttons.Count, '0')}");
                int state = 0;
                int presses = 0;

                for (int j = 0; j < c.buttons.Count; j++)
                {
                    if ((i & (1 << j)) == 0) continue;
                    presses++;
                    state ^= c.buttons[j];
                }

                // Console.WriteLine($"State: {Convert.ToString(state, 2).PadLeft(c.num_indicators, '0')}");

                if (state == c.desired)
                {
                    if (presses < best)
                        best = presses;
                }
            }
            // Console.WriteLine(best);
            return best;
        }).Sum();

        Console.WriteLine($"Part 1: {total}");
    }

    static void Part2()
    {

        var total = cases.Select(c =>
        {
            var ctx = new Context();
            var opt = ctx.MkOptimize();
            List<ArithExpr> counts = new();

            foreach (var (i, b) in c.buttons.Index())
            {
                var item = (ArithExpr)ctx.MkConst(ctx.MkSymbol($"b{i}"), ctx.MkIntSort());
                counts.Add(item);
                opt.Assert(ctx.MkGe(item, ctx.MkInt(0)));
            }

            for (int i = 0; i < c.num_indicators; i++)
            {
                ArithExpr sum = ctx.MkInt(0);
                foreach (var (j, count) in counts.Index())
                {
                    if (((1 << i) & c.buttons[j]) != 0)
                        sum = ctx.MkAdd(sum, count);
                }
                var expr = ctx.MkEq(sum, ctx.MkInt(c.joltages[i]));
                // Console.WriteLine($"{expr}");
                opt.Assert(expr);
            }

            var to_min = ctx.MkAdd(counts.ToArray());
            opt.MkMinimize(to_min);
            var status = opt.Check();
            // Console.WriteLine($"{status}");

            var res = opt.Model.Evaluate(to_min);
            var res_value = ((IntNum)res).Int;
            // Console.WriteLine(res_value);

            return res_value;
        }).Sum();

        Console.WriteLine($"Part 2: {total}");
    }
}
