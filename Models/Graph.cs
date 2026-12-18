namespace BellmanFord.Models;

public class Graph
{
    public List<string> Nodes { get; } = new();
    public List<Edge> Edges { get; } = new();

    public void AddNode(string node)
    {
        if (!Nodes.Contains(node))
        {
            Nodes.Add(node);
        }
    }

    public void AddEdge(Edge edge)
    {
        AddNode(edge.From);
        AddNode(edge.To);

        Edges.Add(edge);
    }
}