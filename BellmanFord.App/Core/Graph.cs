namespace BellmanFord.App.Core;

public sealed class Graph
{
    public IReadOnlyCollection<string> Vertices { get; }
    public IReadOnlyList<Edge> Edges { get; }

    public Graph(IEnumerable<string> vertices, IEnumerable<Edge> edges)
    {
        Vertices = vertices.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
        Edges = edges.ToArray();
    }
}
