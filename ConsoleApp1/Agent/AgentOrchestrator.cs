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
    private const int MaxApiRetries = 3;   // reintentos por 529/rate limit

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

        var projectFiles = _scanner.Scan(request.ProjectPath, request.Prompt);
        var systemPrompt = _contextBuilder.BuildSystemPrompt();
        var userPrompt = _contextBuilder.BuildUserPrompt(projectFiles, request.Prompt);

        for (int attempt = 1; attempt <= MaxRetries; attempt++)
        {
            Console.WriteLine($"🧠 Consultando Claude (intento {attempt}/{MaxRetries})...");

            string raw;
            try
            {
                raw = await _claude.SendAsync(systemPrompt, userPrompt, maxTokens: 6000);
            }
            catch (ClaudeOverloadedException)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("  ✗ Claude sigue sobrecargado después de varios intentos. Intentá en unos minutos.");
                Console.ResetColor();
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error de API: {ex.Message}");
                throw;
            }

            if (TryParse(raw, out var response))
            {
                Console.WriteLine($"✅ Respuesta válida recibida");
                return response!;
            }

            Console.WriteLine($"⚠️  JSON inválido en intento {attempt}, reintentando...");
            userPrompt += "\n\nIMPORTANT: Your previous response was not valid JSON. Return ONLY the JSON object, nothing else.";
        }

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