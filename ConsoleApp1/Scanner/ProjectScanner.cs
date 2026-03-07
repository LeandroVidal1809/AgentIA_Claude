using FrontendAgent.Models;

namespace FrontendAgent.Scanner;

public class ProjectScanner
{
    // Archivos que SÍ le mandamos a Claude como contexto
    private static readonly string[] RelevantExtensions = [".tsx", ".ts", ".jsx", ".js", ".css", ".json"];

    // Carpetas que NUNCA escaneamos (anti-tokens-infinitos)
    private static readonly string[] IgnoredFolders = ["node_modules", ".git", "dist", "build", ".next", "coverage", ".angular"];

    // Archivos que SIEMPRE incluimos (son críticos para entender el proyecto)
    private static readonly string[] AlwaysInclude = ["package.json"];

    private const int MaxFileSizeBytes = 8_000;   // reducido: ~2k tokens por archivo
    private const int MaxTotalFiles = 8;           // reducido: máximo 8 archivos de contexto

    public List<ProjectFile> Scan(string projectPath, string userPrompt)
    {
        var result = new List<ProjectFile>();

        // 1. Siempre incluir archivos de configuración raíz
        foreach (var fileName in AlwaysInclude)
        {
            var fullPath = Path.Combine(projectPath, fileName);
            if (File.Exists(fullPath))
                result.Add(ReadFile(projectPath, fullPath));
        }

        // 2. Escanear src/ priorizando archivos relevantes al prompt
        var srcPath = Path.Combine(projectPath, "src");
        if (!Directory.Exists(srcPath)) srcPath = projectPath;

        var allFiles = GetRelevantFiles(srcPath)
            .OrderByDescending(f => ScoreRelevance(f, userPrompt))  // más relevantes primero
            .Take(MaxTotalFiles - result.Count)
            .ToList();

        foreach (var file in allFiles)
            result.Add(ReadFile(projectPath, file));

        Console.WriteLine($"📂 Contexto: {result.Count} archivos cargados ({result.Sum(f => f.Content.Length) / 1000}KB aprox)");
        return result;
    }

    private IEnumerable<string> GetRelevantFiles(string basePath)
    {
        return Directory.EnumerateFiles(basePath, "*", SearchOption.AllDirectories)
            .Where(f => RelevantExtensions.Contains(Path.GetExtension(f).ToLower()))
            .Where(f => !IgnoredFolders.Any(ignored => f.Contains($"{Path.DirectorySeparatorChar}{ignored}{Path.DirectorySeparatorChar}")))
            .Where(f => new FileInfo(f).Length < MaxFileSizeBytes);
    }

    // Heurística simple: archivos cuyo nombre aparece en el prompt son más relevantes
    private int ScoreRelevance(string filePath, string prompt)
    {
        var fileName = Path.GetFileNameWithoutExtension(filePath).ToLower();
        var promptLower = prompt.ToLower();

        // Componentes mencionados en el prompt tienen prioridad
        if (promptLower.Contains(fileName)) return 100;

        // Archivos de routing y App siempre son útiles
        if (fileName is "app" or "router" or "routes" or "index") return 50;

        // Componentes y hooks antes que utilidades
        if (filePath.Contains("components")) return 30;
        if (filePath.Contains("hooks")) return 20;
        if (filePath.Contains("services") || filePath.Contains("api")) return 20;

        return 10;
    }

    private ProjectFile ReadFile(string projectRoot, string fullPath)
    {
        var relativePath = Path.GetRelativePath(projectRoot, fullPath).Replace('\\', '/');
        var content = File.ReadAllText(fullPath);
        return new ProjectFile(relativePath, content);
    }
}
