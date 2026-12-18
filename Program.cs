using BellmanFord.Models;
using BellmanFord.Services;

if (args.Length == 0)
{
    Console.WriteLine("Please enter a file path.");
    return;
}

try
{
    GraphReader reader = new GraphReader();
    Graph graph = reader.ReadFile(args[0]);

    if (graph.Nodes.Count == 0)
    {
        Console.WriteLine("The graph is empty.");
        return;
    }

    string source = graph.Nodes[0];

    if (args.Length > 1)
    {
        source = args[1];
    }

    if (!graph.Nodes.Contains(source))
    {
        Console.WriteLine("Invalid source node.");
        return;
    }

    BellmanFordAlgorithm algorithm = new BellmanFordAlgorithm();
    algorithm.Calculate(graph, source);
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}