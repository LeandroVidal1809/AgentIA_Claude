using FrontendAgent;
using FrontendAgent.Agent;
using FrontendAgent.Models;
using FrontendAgent.Writer;

// ============================================================
// FRONTEND AGENT - Entry Point
// ============================================================

var apiKey = Environment.GetEnvironmentVariable("CLAUDE_API_KEY")
             ?? throw new Exception("Falta CLAUDE_API_KEY en variables de entorno");

// Ruta a tu proyecto React (podés pasarla como argumento o hardcodearla para dev)
var projectPath = args.Length > 0
    ? args[0]
    : Environment.GetEnvironmentVariable("REACT_PROJECT_PATH")
      ?? throw new Exception("Pasá la ruta del proyecto como argumento: dotnet run -- /ruta/a/mi-proyecto");

if (!Directory.Exists(projectPath))
    throw new Exception($"No existe el directorio: {projectPath}");

var agent = new AgentOrchestrator(apiKey);

// Banner principal
ConsoleDashboard.ShowBanner();

// Loop interactivo
while (true)
{
    ConsoleDashboard.ShowPromptReady();
    var input = Console.ReadLine()?.Trim();

    if (string.IsNullOrEmpty(input)) continue;
    if (input.ToLower() is "exit" or "quit" or "q") break;

    var dryRun = input.EndsWith("--dry", StringComparison.OrdinalIgnoreCase);
    var prompt = dryRun ? input[..^5].Trim() : input;

    try
    {
        var request = new AgentRequest(prompt, projectPath);
        var response = await agent.RunAsync(request);

        ConsoleDashboard.ShowSuccess(response.Summary);

        foreach (var file in response.Files)
            ConsoleDashboard.ShowFileChange(file.Action, file.Path, file.Reason);

        if (response.Warnings.Any())
            foreach (var w in response.Warnings)
                ConsoleDashboard.ShowWarning(w);

        var writer = new FileWriter(projectPath);
        await writer.WriteAsync(response.Files, dryRun);
    }
    catch (Exception ex)
    {
        ConsoleDashboard.ShowError(ex.Message);
    }

    ConsoleDashboard.ShowDone();
}

ConsoleDashboard.ShowGoodbye();