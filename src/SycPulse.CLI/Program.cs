using System;
using System.Threading.Tasks;
using Spectre.Console;
using SysPulse.Core.Services;

namespace SysPulse.CLI;

public static class Program
{
    public static async Task Main(string[] args)
    {
        Console.Title = "SysPulse Enterprise - Hardware & Benchmark Suite";
        RenderBootSequence();

        var engine = new DiagnosticsEngine();
        var benchmark = new BenchmarkSuite();
        bool isRunning = true;

        while (isRunning)
        {
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("\n[bold cyan]SysPulse Ana Komuta Merkezi | Lütfen bir işlem seçin:[/]")
                    .PageSize(10)
                    .HighlightStyle(new Style(foreground: Color.Yellow, decoration: Decoration.Bold))
                    .AddChoices(
                        "🔍 Derin Donanım Analizi (WMI & P/Invoke)",
                        "⚡ Multi-Thread CPU Stres & Matris Testi",
                        "🎮 Rekabetçi Oyun Performans & Gecikme Analizi",
                        "🌐 Ağ Gecikme & Paket Kaybı Testi",
                        "💾 Sistem Raporunu JSON Olarak Dışa Aktar",
                        "❌ Sistemi Kapat"
                    ));

            Console.Clear();
            RenderHeader();

            try
            {
                switch (choice)
                {
                    case "🔍 Derin Donanım Analizi (WMI & P/Invoke)":
                        engine.DisplayDeepHardwareInfo();
                        break;
                    case "⚡ Multi-Thread CPU Stres & Matris Testi":
                        await benchmark.RunExtremeCpuStressTestAsync();
                        break;
                    case "🎮 Rekabetçi Oyun Performans & Gecikme Analizi":
                        await benchmark.RunGamingLatencySimulationAsync();
                        break;
                    case "🌐 Ağ Gecikme & Paket Kaybı Testi":
                        await engine.RunNetworkDiagnosticsAsync();
                        break;
                    case "💾 Sistem Raporunu JSON Olarak Dışa Aktar":
                        engine.ExportSystemReport();
                        break;
                    case "❌ Sistemi Kapat":
                        isRunning = false;
                        AnsiConsole.MarkupLine("[bold red]SysPulse Core kapatılıyor...[/]");
                        break;
                }
            }
            catch (Exception ex)
            {
                AnsiConsole.WriteException(ex, ExceptionFormats.ShortenEverything);
            }

            if (isRunning)
            {
                AnsiConsole.MarkupLine("\n[dim italic]Ana menüye dönmek için herhangi bir tuşa basın...[/]");
                Console.ReadKey(true);
                Console.Clear();
                RenderHeader();
            }
        }
    }

    private static void RenderBootSequence()
    {
        AnsiConsole.Write(
            new FigletText("SysPulse PRO")
                .LeftAligned()
                .Color(Color.DeepSkyBlue1));

        AnsiConsole.MarkupLine("[bold white] Advanced System Diagnostics & Benchmark Utility v3.0[/]");
        AnsiConsole.MarkupLine("[bold green] Author:[/] [bold yellow]Omar Yiğitcan Mengü[/] | Architecture: x64/AMD64\n");
    }

    private static void RenderHeader()
    {
        AnsiConsole.MarkupLine("[bold deepskyblue1]SysPulse[/] [white]Enterprise Edition[/] | [dim]Modül Çalıştırılıyor...[/]\n");
    }
}