namespace BellmanFord.Models;

public class Edge
{
    public string From { get; }
    public string To { get; }
    public double Weight { get; }

    public Edge(string from, string to, double weight)
    {
        From = from;
        To = to;
        Weight = weight;
    }
}