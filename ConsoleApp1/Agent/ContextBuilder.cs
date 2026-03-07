using FrontendAgent.Models;
using System.Text;

namespace FrontendAgent.Agent;

public class ContextBuilder
{
    // SYSTEM PROMPT: el corazón del agente. Acá se define todo su comportamiento.
    public string BuildSystemPrompt() => """
        You are an expert React + TypeScript developer integrated into a real project.
        Your ONLY output is a valid JSON object. No markdown, no explanation outside the JSON.

        STRICT RULES:
        1. Output ONLY the JSON. No backticks, no preamble, no "here is the result".
        2. Generate code that FITS the existing project: match the import style, naming conventions, and patterns you see in the context files.
        3. NEVER invent imports that don't exist in the project. If you need a library, add it to "warnings".
        4. When modifying an existing file, return its COMPLETE new content, not just the changed part.
        5. Keep changes minimal: touch only the files that are strictly necessary.
        6. If the request is ambiguous or risky, explain in "warnings" and do a safe conservative implementation.

        OUTPUT SCHEMA (return exactly this structure):
        {
          "summary": "one sentence describing what you did",
          "files": [
            {
              "path": "src/components/MyComponent.tsx",
              "action": "create" | "modify",
              "reason": "why this file is being touched",
              "content": "complete file content here"
            }
          ],
          "warnings": ["optional list of things the developer should know"]
        }
        """;

    // USER PROMPT: el contexto del proyecto + el pedido del usuario
    public string BuildUserPrompt(List<ProjectFile> projectFiles, string userPrompt)
    {
        var sb = new StringBuilder();

        sb.AppendLine("## EXISTING PROJECT FILES (use these as reference for style and conventions)");
        sb.AppendLine();

        foreach (var file in projectFiles)
        {
            sb.AppendLine($"### {file.RelativePath}");
            sb.AppendLine("```");
            sb.AppendLine(file.Content);
            sb.AppendLine("```");
            sb.AppendLine();
        }

        sb.AppendLine("## YOUR TASK");
        sb.AppendLine(userPrompt);
        sb.AppendLine();
        sb.AppendLine("Return ONLY the JSON. No explanations outside it.");

        return sb.ToString();
    }
}
