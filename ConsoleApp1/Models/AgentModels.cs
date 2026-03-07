using System.Text.Json.Serialization;

namespace FrontendAgent.Models;

// Lo que el agente recibe del usuario
public record AgentRequest(
    string Prompt,          // "agregá un botón que llame a /api/users"
    string ProjectPath      // ruta absoluta a tu proyecto React
);

// Un archivo que el agente quiere crear o modificar
public record FileChange(
    [property: JsonPropertyName("path")]        string Path,       // relativo al proyecto: "src/components/UserButton.tsx"
    [property: JsonPropertyName("content")]     string Content,    // contenido completo del archivo
    [property: JsonPropertyName("action")]      string Action,     // "create" | "modify"
    [property: JsonPropertyName("reason")]      string Reason      // por qué toca este archivo
);

// La respuesta completa del agente
public record AgentResponse(
    [property: JsonPropertyName("summary")]     string Summary,         // qué hizo en lenguaje humano
    [property: JsonPropertyName("files")]       List<FileChange> Files, // archivos a tocar
    [property: JsonPropertyName("warnings")]    List<string> Warnings   // cosas a tener en cuenta
);

// Un archivo del proyecto que se le manda como contexto a Claude
public record ProjectFile(
    string RelativePath,
    string Content
);
