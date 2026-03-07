using System.Text;
using System.Text.Json;

namespace FrontendAgent.Agent;

// Excepción específica para cuando Claude está sobrecargado
public class ClaudeOverloadedException : Exception
{
    public ClaudeOverloadedException() : base("Claude está sobrecargado (529).") { }
}

public class ClaudeClient
{
    private readonly HttpClient _http;
    private const string BaseUrl = "https://api.anthropic.com/v1/messages";
    private const string Model = "claude-haiku-4-5-20251001";

    // Esperas para reintentos: 5s, 15s, 30s
    private static readonly int[] RetryDelays = [5, 15, 30];

    public ClaudeClient(string apiKey)
    {
        _http = new HttpClient { Timeout = TimeSpan.FromSeconds(120) };
        _http.DefaultRequestHeaders.Add("x-api-key", apiKey);
        _http.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");
    }

    public async Task<string> SendAsync(string systemPrompt, string userMessage, int maxTokens = 4096)
    {
        var body = new
        {
            model = Model,
            max_tokens = maxTokens,
            system = systemPrompt,
            messages = new[] { new { role = "user", content = userMessage } }
        };

        var json = JsonSerializer.Serialize(body);

        for (int attempt = 0; attempt <= RetryDelays.Length; attempt++)
        {
            // Recreamos el contenido en cada intento (no se puede reusar StringContent)
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _http.PostAsync(BaseUrl, content);
            var responseJson = await response.Content.ReadAsStringAsync();

            // 529 overloaded → esperar y reintentar
            if ((int)response.StatusCode == 529 || responseJson.Contains("overloaded_error"))
            {
                if (attempt == RetryDelays.Length)
                    throw new ClaudeOverloadedException();

                var wait = RetryDelays[attempt];
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n  ⏳ Claude sobrecargado. Reintentando en {wait}s... ({attempt + 1}/{RetryDelays.Length})");
                Console.ResetColor();
                await Task.Delay(TimeSpan.FromSeconds(wait));
                continue;
            }

            // Otro error HTTP
            if (!response.IsSuccessStatusCode)
                throw new Exception($"Claude API error {response.StatusCode}: {responseJson}");

            // Éxito
            using var doc = JsonDocument.Parse(responseJson);
            return doc.RootElement
                      .GetProperty("content")[0]
                      .GetProperty("text")
                      .GetString()!;
        }

        throw new ClaudeOverloadedException();
    }
}