using System.Text.Json;
using FrontendAgent.Models;
using FrontendAgent.Scanner;

namespace FrontendAgent.Agent;

public class AgentOrchestrator
{
    private readonly ClaudeClient _claude;
    private readonly ContextBuilder _contextBuilder;
    private readonly ProjectScanner _scanner;
    private const int MaxRetries = 2;

    public AgentOrchestrator(string apiKey)
    {
        _claude = new ClaudeClient(apiKey);
        _contextBuilder = new ContextBuilder();
        _scanner = new ProjectScanner();
    }

    public async Task<AgentResponse> RunAsync(AgentRequest request)
    {
        Console.WriteLine($"\n🤖 Agente iniciado");
        Console.WriteLine($"📋 Tarea: {request.Prompt}");
        Console.WriteLine($"📁 Proyecto: {request.ProjectPath}\n");

        // PASO 1: Leer el proyecto (esto es lo que faltaba en tu agente anterior)
        var projectFiles = _scanner.Scan(request.ProjectPath, request.Prompt);

        // PASO 2: Construir prompts con contexto real
        var systemPrompt = _contextBuilder.BuildSystemPrompt();
        var userPrompt = _contextBuilder.BuildUserPrompt(projectFiles, request.Prompt);

        // PASO 3: Llamar a Claude con reintentos
        for (int attempt = 1; attempt <= MaxRetries; attempt++)
        {
            Console.WriteLine($"🧠 Consultando Claude (intento {attempt}/{MaxRetries})...");
            var raw = await _claude.SendAsync(systemPrompt, userPrompt);

            if (TryParse(raw, out var response))
            {
                Console.WriteLine($"✅ Respuesta válida recibida");
                return response!;
            }

            Console.WriteLine($"⚠️  JSON inválido en intento {attempt}, reintentando...");
            // En el reintento, recordamos el formato esperado
            userPrompt += "\n\nIMPORTANT: Your previous response was not valid JSON. Return ONLY the JSON object, nothing else.";
        }

        // Fallback seguro: nunca explotar, siempre devolver algo
        return new AgentResponse(
            Summary: "No se pudo procesar la solicitud.",
            Files: [],
            Warnings: ["El modelo no devolvió un formato válido después de varios intentos. Intentá reformular el prompt."]
        );
    }

    private static bool TryParse(string raw, out AgentResponse? response)
    {
        response = null;
        try
        {
            var clean = raw.Trim();

            // Limpieza defensiva por si el modelo manda backticks igual
            if (clean.StartsWith("```"))
            {
                var start = clean.IndexOf('\n') + 1;
                var end = clean.LastIndexOf("```");
                if (end > start) clean = clean[start..end].Trim();
            }

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            response = JsonSerializer.Deserialize<AgentResponse>(clean, options);
            return response?.Files != null;
        }
        catch
        {
            return false;
        }
    }
}
