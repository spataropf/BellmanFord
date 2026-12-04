namespace BellmanFord.App.Core;

public sealed record VertexResult(string Vertex, decimal? Distance, IReadOnlyList<string> Path, bool AffectedByNegativeCycle);

public sealed record BellmanFordResult(
    string Source,
    IReadOnlyList<VertexResult> Vertices,
    bool HasReachableNegativeCycle,
    IReadOnlyCollection<string> NegativeCycleAffectedVertices);
