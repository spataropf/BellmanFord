using System.Globalization;

namespace BellmanFord.App.Core;

public static class GraphParser
{
    public static Graph Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var vertices = new HashSet<string>(StringComparer.Ordinal);
        var edges = new List<Edge>();
        var lines = text.Replace("\r\n", "\n").Split('\n');

        for (var index = 0; index < lines.Length; index++)
        {
            var raw = lines[index].Trim();
            if (raw.Length == 0 || raw.StartsWith('#')) continue;

            var parts = raw.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 2 && parts[0].Equals("VERTEX", StringComparison.OrdinalIgnoreCase))
            {
                ValidateVertex(parts[1], index + 1);
                vertices.Add(parts[1]);
                continue;
            }

            if (parts.Length != 3)
                throw new FormatException($"Ligne {index + 1} : attendu 'départ arrivée poids' ou 'VERTEX nom'.");

            ValidateVertex(parts[0], index + 1);
            ValidateVertex(parts[1], index + 1);
            if (!decimal.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var weight))
                throw new FormatException($"Ligne {index + 1} : poids '{parts[2]}' invalide (utiliser un point pour les décimales).");

            vertices.Add(parts[0]);
            vertices.Add(parts[1]);
            edges.Add(new Edge(parts[0], parts[1], weight));
        }

        return new Graph(vertices, edges);
    }

    public static Graph ParseFile(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Le chemin du fichier est obligatoire.", nameof(path));
        if (!File.Exists(path)) throw new FileNotFoundException("Fichier de graphe introuvable.", path);
        return Parse(File.ReadAllText(path));
    }

    private static void ValidateVertex(string value, int line)
    {
        if (string.IsNullOrWhiteSpace(value)) throw new FormatException($"Ligne {line} : sommet vide.");
        if (value.Length > 100) throw new FormatException($"Ligne {line} : nom de sommet trop long (100 caractères maximum).");
    }
}
