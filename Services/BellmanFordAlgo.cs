using BellmanFord.Models;

namespace BellmanFord.Services;

public class BellmanFordAlgorithm
{
    public void Calculate(Graph graph, string source)
    {
        Dictionary<string, double> distances = new();
        Dictionary<string, string> predecessors = new();

        // Initialize distances
        foreach (string node in graph.Nodes)
        {
            distances[node] = double.PositiveInfinity;
        }

        distances[source] = 0;

        // Calculate shortest distances
        for (int i = 0; i < graph.Nodes.Count - 1; i++)
        {
            foreach (Edge edge in graph.Edges)
            {
                double newDistance = distances[edge.From] + edge.Weight;

                if (newDistance < distances[edge.To])
                {
                    distances[edge.To] = newDistance;
                    predecessors[edge.To] = edge.From;
                }
            }
        }

        // Detect negative cycles
        foreach (Edge edge in graph.Edges)
        {
            double newDistance = distances[edge.From] + edge.Weight;

            if (newDistance < distances[edge.To])
            {
                Console.WriteLine("Negative cycle detected.");
                return;
            }
        }

        // Display results
        Console.WriteLine($"Shortest paths from {source}:");

        foreach (string node in graph.Nodes)
        {
            if (node == source)
            {
                continue;
            }

            if (distances[node] == double.PositiveInfinity)
            {
                Console.WriteLine($"{node}: Unreachable");
            }
            else
            {
                string path = GetPath(node, predecessors);

                Console.WriteLine($"{node}: Distance = {distances[node]}, Path = {path}");
            }
        }
    }

    // Reconstruct the path
    private string GetPath(string node, Dictionary<string, string> predecessors)
    {
        List<string> path = new();

        path.Add(node);

        while (predecessors.ContainsKey(node))
        {
            node = predecessors[node];
            path.Add(node);
        }

        path.Reverse();

        return string.Join(" -> ", path);
    }
}