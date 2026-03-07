using System.Text;
using System.Text.Json;

namespace FrontendAgent.Agent;

public class ClaudeClient
{
    private readonly HttpClient _http;
    private const string BaseUrl = "https://api.anthropic.com/v1/messages";
    private const string Model = "claude-haiku-4-5-20251001";

    public ClaudeClient(string apiKey)
    {
        _http = new HttpClient();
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
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _http.PostAsync(BaseUrl, content);
        var responseJson = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new Exception($"Claude API error {response.StatusCode}: {responseJson}");

        using var doc = JsonDocument.Parse(responseJson);
        return doc.RootElement
                  .GetProperty("content")[0]
                  .GetProperty("text")
                  .GetString()!;
    }
}
