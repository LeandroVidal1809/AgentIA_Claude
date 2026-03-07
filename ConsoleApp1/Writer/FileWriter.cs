using FrontendAgent.Models;

namespace FrontendAgent.Writer;

public class FileWriter
{
    private readonly string _projectPath;
    private readonly string _backupPath;

    public FileWriter(string projectPath)
    {
        _projectPath = projectPath;
        // Backup en una carpeta oculta dentro del proyecto
        _backupPath = Path.Combine(projectPath, ".agent-backups", DateTime.Now.ToString("yyyyMMdd-HHmmss"));
    }

    public async Task WriteAsync(List<FileChange> files, bool dryRun = false)
    {
        if (!files.Any())
        {
            Console.WriteLine("ℹ️  No hay archivos para escribir.");
            return;
        }

        Console.WriteLine($"\n📝 Archivos a {(dryRun ? "modificar (DRY RUN)" : "modificar")}:");
        foreach (var file in files)
        {
            var icon = file.Action == "create" ? "🆕" : "✏️ ";
            Console.WriteLine($"  {icon} [{file.Action.ToUpper()}] {file.Path}");
            Console.WriteLine($"     → {file.Reason}");
        }

        if (dryRun)
        {
            Console.WriteLine("\n🔍 DRY RUN: No se escribió nada. Revisá los cambios arriba.");
            PrintFileContents(files);
            return;
        }

        // Confirmación antes de tocar archivos reales
        Console.Write($"\n⚡ ¿Aplicar {files.Count} cambio(s)? [s/N]: ");
        var confirm = Console.ReadLine()?.Trim().ToLower();
        if (confirm != "s" && confirm != "si" && confirm != "y" && confirm != "yes")
        {
            Console.WriteLine("❌ Operación cancelada. No se modificó nada.");
            return;
        }

        // Backup de archivos existentes antes de tocarlos
        Directory.CreateDirectory(_backupPath);
        foreach (var file in files.Where(f => f.Action == "modify"))
        {
            var fullPath = Path.Combine(_projectPath, file.Path);
            if (File.Exists(fullPath))
            {
                var backupFile = Path.Combine(_backupPath, file.Path.Replace('/', '_'));
                File.Copy(fullPath, backupFile);
                Console.WriteLine($"💾 Backup: {file.Path}");
            }
        }

        // Escribir cambios
        foreach (var file in files)
        {
            var fullPath = Path.Combine(_projectPath, file.Path);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
            await File.WriteAllTextAsync(fullPath, file.Content);
            Console.WriteLine($"✅ {file.Path}");
        }

        Console.WriteLine($"\n✨ Listo. Backup guardado en: .agent-backups/{Path.GetFileName(_backupPath)}");
    }

    private void PrintFileContents(List<FileChange> files)
    {
        Console.WriteLine("\n--- CONTENIDO GENERADO ---");
        foreach (var file in files)
        {
            Console.WriteLine($"\n### {file.Path}");
            Console.WriteLine(file.Content);
        }
    }
}
