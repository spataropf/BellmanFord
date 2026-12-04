namespace BellmanFord.App.Core;

public static class BellmanFordSolver
{
    public static BellmanFordResult Solve(Graph graph, string? requestedSource = null)
    {
        ArgumentNullException.ThrowIfNull(graph);
        if (graph.Vertices.Count == 0)
            throw new InvalidOperationException("Le graphe est vide : aucune source ne peut être choisie.");

        var source = string.IsNullOrWhiteSpace(requestedSource) ? graph.Vertices.First() : requestedSource;
        if (!graph.Vertices.Contains(source, StringComparer.Ordinal))
            throw new ArgumentException($"Le sommet source '{source}' n'existe pas dans le graphe.", nameof(requestedSource));

        var distances = graph.Vertices.ToDictionary(v => v, _ => (decimal?)null, StringComparer.Ordinal);
        var predecessors = new Dictionary<string, string>(StringComparer.Ordinal);
        distances[source] = 0m;

        for (var pass = 1; pass < graph.Vertices.Count; pass++)
        {
            var changed = false;
            foreach (var edge in graph.Edges)
            {
                if (distances[edge.From] is not decimal fromDistance) continue;
                var candidate = fromDistance + edge.Weight;
                if (distances[edge.To] is null || candidate < distances[edge.To])
                {
                    distances[edge.To] = candidate;
                    predecessors[edge.To] = edge.From;
                    changed = true;
                }
            }
            if (!changed) break;
        }

        var affected = FindNegativeCycleAffectedVertices(graph, distances);
        var results = graph.Vertices.Select(vertex => new VertexResult(
            vertex,
            affected.Contains(vertex) ? null : distances[vertex],
            affected.Contains(vertex) || distances[vertex] is null ? Array.Empty<string>() : BuildPath(vertex, source, predecessors),
            affected.Contains(vertex))).ToArray();

        return new BellmanFordResult(source, results, affected.Count > 0, affected.Order(StringComparer.Ordinal).ToArray());
    }

    private static HashSet<string> FindNegativeCycleAffectedVertices(Graph graph, IReadOnlyDictionary<string, decimal?> distances)
    {
        var affected = new HashSet<string>(StringComparer.Ordinal);
        foreach (var edge in graph.Edges)
        {
            if (distances[edge.From] is decimal fromDistance &&
                (distances[edge.To] is null || fromDistance + edge.Weight < distances[edge.To]))
            {
                affected.Add(edge.From);
                affected.Add(edge.To);
            }
        }

        var changed = true;
        while (changed)
        {
            changed = false;
            foreach (var edge in graph.Edges)
                if (affected.Contains(edge.From) && affected.Add(edge.To)) changed = true;
        }
        return affected;
    }

    private static IReadOnlyList<string> BuildPath(string destination, string source, IReadOnlyDictionary<string, string> predecessors)
    {
        var path = new List<string>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var current = destination;
        while (true)
        {
            if (!seen.Add(current)) throw new InvalidOperationException("Cycle inattendu pendant la reconstruction du chemin.");
            path.Add(current);
            if (current == source) break;
            if (!predecessors.TryGetValue(current, out current!)) return Array.Empty<string>();
        }
        path.Reverse();
        return path;
    }
}
