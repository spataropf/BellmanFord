using System.Globalization;
using System.Text;

namespace BellmanFord.App.Core;

public static class ResultFormatter
{
    public static string Format(BellmanFordResult result)
    {
        var output = new StringBuilder($"Plus courts chemins depuis le nœud {result.Source} :{Environment.NewLine}");
        if (result.HasReachableNegativeCycle)
            output.AppendLine($"ALERTE : cycle négatif accessible ; distances indéfinies pour : {string.Join(", ", result.NegativeCycleAffectedVertices)}");

        foreach (var item in result.Vertices.Where(v => v.Vertex != result.Source))
        {
            if (item.AffectedByNegativeCycle)
                output.AppendLine($"Vers {item.Vertex} : distance indéfinie (cycle négatif accessible)");
            else if (item.Distance is null)
                output.AppendLine($"Vers {item.Vertex} : inaccessible");
            else
                output.AppendLine($"Vers {item.Vertex} : distance = {item.Distance.Value.ToString(CultureInfo.InvariantCulture)}, chemin : {string.Join(" → ", item.Path)}");
        }
        return output.ToString();
    }
}
