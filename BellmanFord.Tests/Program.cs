using BellmanFord.App.Core;

var tests = new (string Name, Action Run)[]
{
    ("Exemple PDF", ExamplePdf),
    ("Cycle négatif accessible", ReachableNegativeCycle),
    ("Cycle négatif inaccessible", UnreachableNegativeCycle),
    ("Sommet isolé et inaccessible", IsolatedVertex),
    ("Graphe vide", EmptyGraph),
    ("Entrée invalide", InvalidInput)
};

var failed = 0;
foreach (var test in tests)
{
    try { test.Run(); Console.WriteLine($"OK  {test.Name}"); }
    catch (Exception e) { failed++; Console.WriteLine($"ECHEC  {test.Name} : {e.Message}"); }
}
Console.WriteLine($"{tests.Length - failed}/{tests.Length} tests réussis.");
return failed == 0 ? 0 : 1;

static void ExamplePdf()
{
    var r = BellmanFordSolver.Solve(GraphParser.Parse("A B 4\nA C 2\nB C -3\nB D 2\nC D 3\nD B 1"), "A");
    Equal(4m, Item(r, "B").Distance); Equal(1m, Item(r, "C").Distance); Equal(4m, Item(r, "D").Distance);
    Equal("A,B,C,D", string.Join(',', Item(r, "D").Path)); False(r.HasReachableNegativeCycle);
}
static void ReachableNegativeCycle()
{
    var r = BellmanFordSolver.Solve(GraphParser.Parse("A B 1\nB C -2\nC B -1\nC D 2"), "A");
    True(r.HasReachableNegativeCycle); True(Item(r, "D").AffectedByNegativeCycle);
}
static void UnreachableNegativeCycle()
{
    var r = BellmanFordSolver.Solve(GraphParser.Parse("A B 1\nX Y -2\nY X -2"), "A");
    False(r.HasReachableNegativeCycle); Equal(null, Item(r, "X").Distance);
}
static void IsolatedVertex()
{
    var r = BellmanFordSolver.Solve(GraphParser.Parse("A B 2\nVERTEX Z"), "A");
    Equal(null, Item(r, "Z").Distance); Equal(0, Item(r, "Z").Path.Count);
}
static void EmptyGraph() => Throws<InvalidOperationException>(() => BellmanFordSolver.Solve(GraphParser.Parse("# vide")));
static void InvalidInput() => Throws<FormatException>(() => GraphParser.Parse("A B pas-un-nombre"));
static VertexResult Item(BellmanFordResult r, string v) => r.Vertices.Single(x => x.Vertex == v);
static void Equal<T>(T expected, T actual) { if (!EqualityComparer<T>.Default.Equals(expected, actual)) throw new Exception($"attendu {expected}, obtenu {actual}"); }
static void True(bool value) { if (!value) throw new Exception("attendu vrai"); }
static void False(bool value) { if (value) throw new Exception("attendu faux"); }
static void Throws<T>(Action action) where T : Exception { try { action(); } catch (T) { return; } throw new Exception($"exception {typeof(T).Name} attendue"); }
