using BellmanFord.Models;

namespace BellmanFord.Services;

public class GraphReader
{
    public Graph ReadFile(string filePath)
    {
        Graph graph = new Graph();

        foreach (string line in File.ReadLines(filePath))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            string[] parts = line.Split(' ', '\t',
                StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 1)
            {
                graph.AddNode(parts[0]);
                continue;
            }

            if (parts.Length != 3)
            {
                throw new FormatException("Invalid line.");
            }

            string from = parts[0];
            string to = parts[1];
            double weight = double.Parse(parts[2],
                System.Globalization.CultureInfo.InvariantCulture);

            Edge edge = new Edge(from, to, weight);

            graph.AddEdge(edge);
        }

        return graph;
    }
}