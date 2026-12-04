using System.Net;
using BellmanFord.App.Core;

if (args.Contains("--web", StringComparer.OrdinalIgnoreCase))
{
    await RunWebAsync(args);
    return;
}

RunCli(args);

static void RunCli(string[] args)
{
    if (args.Length == 0 || args.Contains("--help", StringComparer.OrdinalIgnoreCase))
    {
        Console.WriteLine("Usage : dotnet run --project BellmanFord.App -- <fichier> [source]");
        Console.WriteLine("Web   : dotnet run --project BellmanFord.App -- --web");
        Environment.ExitCode = args.Length == 0 ? 1 : 0;
        return;
    }

    try
    {
        var graph = GraphParser.ParseFile(args[0]);
        var result = BellmanFordSolver.Solve(graph, args.Length > 1 ? args[1] : null);
        Console.Write(ResultFormatter.Format(result));
        Environment.ExitCode = result.HasReachableNegativeCycle ? 2 : 0;
    }
    catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or FormatException or ArgumentException or InvalidOperationException)
    {
        Console.Error.WriteLine($"Erreur : {exception.Message}");
        Environment.ExitCode = 1;
    }
}

static async Task RunWebAsync(string[] args)
{
    var webRootCandidates = new[]
    {
        Path.Combine(Directory.GetCurrentDirectory(), "BellmanFord.App", "wwwroot"),
        Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"),
        Path.Combine(AppContext.BaseDirectory, "wwwroot")
    };
    var webRoot = webRootCandidates.FirstOrDefault(Directory.Exists)
        ?? throw new DirectoryNotFoundException("Le dossier de l'interface web (wwwroot) est introuvable.");
    var builder = WebApplication.CreateBuilder(new WebApplicationOptions
    {
        Args = args.Where(a => !a.Equals("--web", StringComparison.OrdinalIgnoreCase)).ToArray(),
        ContentRootPath = Directory.GetCurrentDirectory(),
        WebRootPath = webRoot
    });
    var app = builder.Build();
    app.UseDefaultFiles();
    app.UseStaticFiles();

    app.MapPost("/api/solve", async (HttpRequest request) =>
    {
        try
        {
            var input = await request.ReadFromJsonAsync<SolveRequest>();
            if (input is null || string.IsNullOrWhiteSpace(input.GraphText))
                return Results.BadRequest(new { error = "Le graphe est vide." });
            if (input.GraphText.Length > 1_000_000)
                return Results.BadRequest(new { error = "Le graphe dépasse la limite de 1 Mo." });

            var graph = GraphParser.Parse(input.GraphText);
            var result = BellmanFordSolver.Solve(graph, input.Source);
            return Results.Ok(result);
        }
        catch (Exception exception) when (exception is FormatException or ArgumentException or InvalidOperationException)
        {
            return Results.BadRequest(new { error = WebUtility.HtmlEncode(exception.Message) });
        }
    });

    await app.RunAsync();
}

public sealed record SolveRequest(string GraphText, string? Source);
