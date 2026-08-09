using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Spectre.Console;
using SysPulse.Core.Models;

namespace SysPulse.Core.Services;

public class BenchmarkSuite
{
    public async Task RunExtremeCpuStressTestAsync()
    {
        int coreCount = Environment.ProcessorCount;
        AnsiConsole.MarkupLine($"[bold yellow]Multi-Thread CPU Matris Testi Başlatılıyor ({coreCount} Threads)[/]\n");

        long totalOperations = 0;
        var sw = Stopwatch.StartNew();

        await AnsiConsole.Progress()
            .AutoClear(false)
            .Columns(new TaskDescriptionColumn(), new ProgressBarColumn(), new PercentageColumn(), new SpinnerColumn())
            .StartAsync(async ctx =>
            {
                var task = ctx.AddTask("[green]Kayan Noktalı Sayı (Floating-Point) Hesaplanıyor...[/]", new ProgressTaskSettings { MaxValue = 100 });

                await Task.Run(() =>
                {
                    Parallel.For(0, coreCount, i =>
                    {
                        double mathSeed = 1.0;
                        for (int j = 0; j < 25_000_000; j++)
                        {
                            mathSeed = Math.Sqrt(j) * Math.Sin(j) / Math.Cos(j + 1);
                            Interlocked.Add(ref totalOperations, 1);
                            
                            if (j % 250_000 == 0 && i == 0)
                            {
                                task.Increment(1);
                            }
                        }
                    });
                });
                task.Value = 100;
            });

        sw.Stop();
        double score = Math.Round((totalOperations / 1_000_000.0) / sw.Elapsed.TotalSeconds, 2);

        var panel = new Panel(
            $"[bold white]Toplam İşlem:[/] {totalOperations:N0} Ops\n" +
            $"[bold white]Geçen Süre:[/] {sw.ElapsedMilliseconds} ms\n" +
            $"[bold cyan]SysPulse CPU Skoru:[/] {score} MOP/s"
        ) { Header = new PanelHeader("[bold green] Benchmark Sonucu [/]"), Border = BoxBorder.Double };

        AnsiConsole.Write(panel);
    }

    public async Task RunGamingLatencySimulationAsync()
    {
        AnsiConsole.MarkupLine("[bold magenta]Taktiksel Nişancı (Valorant / CS2) Tickrate Simülasyonu...[/]\n");
        var sw = new Stopwatch();
        var latencies = new List<double>();

        await AnsiConsole.Status()
            .StartAsync("Motor Gecikmesi Hesaplanıyor...", async ctx =>
            {
                for (int i = 0; i < 128; i++)
                {
                    sw.Restart();
                    double temp = 0;
                    for (int j = 0; j < 50_000; j++) temp += Math.Sqrt(j);
                    sw.Stop();
                    latencies.Add(sw.Elapsed.TotalMilliseconds);
                    await Task.Delay(2);
                }
            });

        double avgLatency = 0;
        double maxLatency = 0;
        foreach (var l in latencies)
        {
            avgLatency += l;
            if (l > maxLatency) maxLatency = l;
        }
        avgLatency /= latencies.Count;

        string performanceTier = avgLatency < 1.0 ? "[bold green]Kusursuz (Pro-Level E-Spor)[/]" : 
                                 avgLatency < 2.5 ? "[bold yellow]İyi (Rekabetçi)[/]" : "[bold red]Zayıf (Darboğaz Tehlikesi)[/]";

        var table = new Table().Border(TableBorder.Rounded);
        table.AddColumn("[bold cyan]Simülasyon Metriği[/]");
        table.AddColumn("[bold yellow]Sonuç[/]");

        table.AddRow("Ortalama Çerçeve/Tick Gecikmesi", $"{Math.Round(avgLatency, 4)} ms");
        table.AddRow("Maksimum Gecikme (1% Lows)", $"{Math.Round(maxLatency, 4)} ms");
        table.AddRow("Oyun İçi Performans Derecesi", performanceTier);

        AnsiConsole.Write(table);
    }
}