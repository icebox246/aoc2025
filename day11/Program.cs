internal class Program
{
    class Node
    {
        public List<Node> outs = new();

        public Node()
        {
        }
    };

    static Dictionary<string, Node> nodes = new();

    static void EnsureExists(string node_name)
    {
        if (nodes.ContainsKey(node_name))
            return;
        nodes.Add(node_name, new Node());
    }

    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, DAY11!");

        while (Console.ReadLine() is var line && line != null)
        {
            var parts = line.Split(':');
            var node_name = parts[0];
            var connections_names = parts[1].Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            EnsureExists(node_name);
            foreach (var conn in connections_names)
            {
                EnsureExists(conn);
                nodes[node_name].outs.Add(nodes[conn]);
            }
        }

        Part1();
        Part2();
    }

    private static void Part1()
    {
        if (!nodes.ContainsKey("you"))
        {
            Console.WriteLine("Cannot do Part1");
            return;
        }

        Dictionary<Node, long> memo = new();
        memo.Add(nodes["out"], 1);
        long Ways(Node n)
        {
            if (memo.ContainsKey(n))
                return memo[n];

            var total = n.outs.Select(o => Ways(o)).Sum();
            memo.Add(n, total);
            return total;
        }
        var total = Ways(nodes["you"]);

        Console.WriteLine($"Part 1: {total}");
    }

    private static void Part2()
    {
        long NumWays(string from, string to, Node? block)
        {
            Dictionary<Node, long> memo = new();
            memo.Add(nodes[to], 1);
            long Ways(Node n)
            {
                if (n == block)
                    return 0;

                if (memo.ContainsKey(n))
                    return memo[n];

                var t = n.outs.Select(o => Ways(o)).Sum();
                memo.Add(n, t);
                return t;
            }
            return Ways(nodes[from]);
        }

        var total =
          NumWays("svr", "dac", nodes["fft"])
            * NumWays("dac", "fft", null)
            * NumWays("fft", "out", nodes["dac"])
          + NumWays("svr", "fft", nodes["dac"])
            * NumWays("fft", "dac", null)
            * NumWays("dac", "out", nodes["fft"]);

        Console.WriteLine($"Part 2: {total}");
    }
}
