using System;
using System.Threading;

namespace FrontendAgent
{
    public static class ConsoleDashboard
    {
        // Colores Racing
        private const ConsoleColor RacingBlue = ConsoleColor.Cyan;
        private const ConsoleColor RacingWhite = ConsoleColor.White;
        private const ConsoleColor RacingGray = ConsoleColor.DarkGray;
        private const ConsoleColor RacingSuccess = ConsoleColor.Green;
        private const ConsoleColor RacingWarning = ConsoleColor.Yellow;
        private const ConsoleColor RacingError = ConsoleColor.Red;

        public static void ShowBanner()
        {
            Console.Clear();
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // ── Banner 118 columnas ───────────────────────────────────────
            var top = "  ╔" + new string('═', 114) + "╗";
            var empty = "  ║" + new string(' ', 114) + "║";
            var bottom = "  ╚" + new string('═', 114) + "╝";

            WriteColor(top, RacingBlue); Console.WriteLine();
            WriteColor(empty, RacingBlue); Console.WriteLine();

            // Línea 1 — ASCII art RACING (fuente "Big")
            WriteColorLine(@"  ║    ██████╗  █████╗  ██████╗██╗███╗  ██╗ ██████╗       ████████╗██╗ ██████╗██╗  ██╗███████╗████████╗              ║", RacingBlue);
            WriteColorLine(@"  ║    ██╔══██╗██╔══██╗██╔════╝██║████╗ ██║██╔════╝          ██╔══╝██║██╔════╝██║ ██╔╝██╔════╝╚══██╔══╝              ║", RacingBlue);
            WriteColorLine(@"  ║    ██████╔╝███████║██║     ██║██╔██╗██║██║  ███╗         ██║   ██║██║     █████╔╝ █████╗     ██║                 ║", RacingBlue);
            WriteColorLine(@"  ║    ██╔══██╗██╔══██║██║     ██║██║╚████║██║   ██║         ██║   ██║██║     ██╔═██╗ ██╔══╝     ██║                 ║", RacingBlue);
            WriteColorLine(@"  ║    ██║  ██║██║  ██║╚██████╗██║██║ ╚███║╚██████╔╝         ██║   ██║╚██████╗██║  ██╗███████╗   ██║                 ║", RacingBlue);
            WriteColorLine(@"  ║    ╚═╝  ╚═╝╚═╝  ╚═╝ ╚═════╝╚═╝╚═╝  ╚══╝ ╚═════╝          ╚═╝   ╚═╝ ╚═════╝╚═╝  ╚═╝╚══════╝   ╚═╝                 ║", RacingBlue);

            WriteColor(empty, RacingBlue); Console.WriteLine();

            // Subtítulo centrado
            var subtitle = "A G E N T E   I A   ·                                       ·   R A C I N G   C L U B   D E   A V E L L A N E D A";
            var padding = (114 - subtitle.Length) / 2;
            Console.Write("  ║" + new string(' ', padding));
            WriteColor(subtitle, RacingBlue);
            Console.Write(new string(' ', 114 - padding - subtitle.Length));
            WriteColor("║", RacingBlue); Console.WriteLine();

            WriteColor(empty, RacingBlue); Console.WriteLine();
            WriteColor(bottom, RacingBlue); Console.WriteLine();
            Console.WriteLine();

            Console.WriteLine();

            // Info del sistema
            WriteInfoRow("  modelo  ", "claude-haiku-4-5", RacingGray, RacingWhite);
            WriteInfoRow("  proyecto", "racing-dashboard (React + TypeScript)", RacingGray, RacingWhite);
            WriteInfoRow("  versión ", "1.0.0", RacingGray, RacingWhite);

            Console.WriteLine();
            WriteSeparator();
            Console.WriteLine();

            // Instrucciones
            WriteColor("  COMANDOS DISPONIBLES\n", RacingBlue);
            WriteCommandRow("  prompt --dry", "preview sin modificar archivos");
            WriteCommandRow("  prompt       ", "aplica cambios (pide confirmación)");
            WriteCommandRow("  exit         ", "cerrar el agente");

            Console.WriteLine();
            WriteSeparator();
            Console.WriteLine();
        }

        public static void ShowPromptReady()
        {
            Console.Write("\n  ");
            WriteColor("▶ ", RacingBlue);
            WriteColor("Tu prompt: ", RacingWhite);
        }

        public static void ShowThinking()
        {
            Console.WriteLine();
            Console.Write("  ");
            WriteColor("⟳ ", RacingBlue);
            WriteColor("Analizando proyecto...", RacingGray);

            // Animación simple de puntos
            for (int i = 0; i < 3; i++)
            {
                Thread.Sleep(400);
                WriteColor(".", RacingBlue);
            }
            Console.WriteLine();
        }

        public static void ShowScanResult(int fileCount, int sizeKb)
        {
            Console.Write("  ");
            WriteColor("📂 ", RacingWhite);
            WriteColor($"Contexto cargado: ", RacingGray);
            WriteColor($"{fileCount} archivos", RacingBlue);
            WriteColor($" (~{sizeKb}KB)\n", RacingGray);
        }

        public static void ShowCallingClaude(int attempt, int max)
        {
            Console.Write("  ");
            WriteColor("🧠 ", RacingWhite);
            WriteColor($"Consultando Claude", RacingGray);
            WriteColor($" (intento {attempt}/{max})", RacingBlue);
            WriteColor("...\n", RacingGray);
        }

        public static void ShowSuccess(string summary)
        {
            Console.WriteLine();
            WriteColor("  ╔─ RESULTADO ──────────────────────────────────────────────\n", RacingSuccess);
            Console.Write("  │  ");
            WriteColor("✓ ", RacingSuccess);
            WriteColor(summary + "\n", RacingWhite);
            WriteColor("  ╚──────────────────────────────────────────────────────────\n", RacingSuccess);
        }

        public static void ShowFileChange(string action, string path, string reason)
        {
            var icon = action == "create" ? "🆕" : "✏️ ";
            var color = action == "create" ? RacingSuccess : RacingWarning;

            Console.Write("  │  ");
            WriteColor($"{icon} ", RacingWhite);
            WriteColor($"[{action.ToUpper()}] ", color);
            WriteColor(path + "\n", RacingWhite);
            Console.Write("  │     ");
            WriteColor("→ " + reason + "\n", RacingGray);
        }

        public static void ShowWarning(string warning)
        {
            Console.Write("  ");
            WriteColor("⚠  ", RacingWarning);
            WriteColor(warning + "\n", RacingGray);
        }

        public static void ShowError(string message)
        {
            Console.WriteLine();
            Console.Write("  ");
            WriteColor("✗ Error: ", RacingError);
            WriteColor(message + "\n", RacingWhite);
        }

        public static void ShowConfirmPrompt(int fileCount)
        {
            Console.WriteLine();
            Console.Write("  ");
            WriteColor($"⚡ ¿Aplicar {fileCount} cambio(s)? ", RacingWhite);
            WriteColor("[s/N]: ", RacingBlue);
        }

        public static void ShowCancelled()
        {
            Console.Write("  ");
            WriteColor("✗ Operación cancelada.\n", RacingGray);
        }

        public static void ShowBackupCreated(string backupName)
        {
            Console.Write("  ");
            WriteColor("💾 Backup: ", RacingGray);
            WriteColor(backupName + "\n", RacingGray);
        }

        public static void ShowDone()
        {
            Console.WriteLine();
            WriteSeparator();
            Console.WriteLine();
        }

        public static void ShowGoodbye()
        {
            Console.WriteLine();
            WriteColor("  ╔══════════════════════════════════════════════════════════╗\n", RacingBlue);
            Console.Write("  ║  ");
            WriteColor("  👋  Hasta la próxima. ¡Arriba Racing!  🏆              ", RacingBlue);
            WriteColor("║\n", RacingBlue);
            WriteColor("  ╚══════════════════════════════════════════════════════════╝\n", RacingBlue);
            Console.WriteLine();
        }

        // ── Helpers ───────────────────────────────────────────────

        private static void WriteColor(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.Write(text);
            Console.ResetColor();
        }

        private static void WriteColorLine(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        private static void WriteSeparator()
        {
            WriteColor("  ──────────────────────────────────────────────────────────\n", RacingGray);
        }

        private static void WriteInfoRow(string label, string value, ConsoleColor labelColor, ConsoleColor valueColor)
        {
            Console.Write("  ");
            WriteColor($" {label} ", labelColor);
            WriteColor("  ", RacingGray);
            WriteColor(value + "\n", valueColor);
        }

        private static void WriteCommandRow(string command, string description)
        {
            Console.Write("  ");
            WriteColor($"  {command}", RacingBlue);
            WriteColor($"  →  {description}\n", RacingGray);
        }
    }
}