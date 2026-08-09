using System;
using System.Collections.Generic;
using System.IO;
using System.Management;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading.Tasks;
using Spectre.Console;

namespace SysPulse.Core.Services;

public class DiagnosticsEngine
{
    [DllImport("kernel32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetPhysicallyInstalledSystemMemory(out long TotalMemoryInKilobytes);

    public void DisplayDeepHardwareInfo()
    {
        var rootTable = new Table().Border(TableBorder.Rounded).Expand();
        rootTable.AddColumn("[bold cyan]Donanım Sınıfı[/]");
        rootTable.AddColumn("[bold yellow]Teknik Detaylar[/]");

        AnsiConsole.Status()
            .Start("Donanım metrikleri okunuyor (WMI Query)...", ctx =>
            {
                ctx.Spinner(Spinner.Known.Aesthetic);
                
                string cpuName = GetWmiProperty("Win32_Processor", "Name");
                string cpuCores = GetWmiProperty("Win32_Processor", "NumberOfCores");
                string cpuThreads = GetWmiProperty("Win32_Processor", "ThreadCount");
                
                string gpuName = GetWmiProperty("Win32_VideoController", "Name");
                string gpuDriver = GetWmiProperty("Win32_VideoController", "DriverVersion");

                GetPhysicallyInstalledSystemMemory(out long ramKb);
                double ramGb = Math.Round(ramKb / 1024.0 / 1024.0, 2);

                rootTable.AddRow(
                    "[bold white]İşlemci (CPU)[/]", 
                    $"[green]{cpuName}[/]\nÇekirdek: {cpuCores} Cores / {cpuThreads} Threads"
                );
                
                rootTable.AddRow(
                    "[bold white]Grafik Kartı (GPU)[/]", 
                    $"[green]{gpuName}[/]\nSürücü: {gpuDriver}"
                );

                rootTable.AddRow(
                    "[bold white]Sistem Belleği (RAM)[/]", 
                    $"[green]{ramGb} GB (Fiziksel Yüklü)[/]\nMimari: {RuntimeInformation.OSArchitecture}"
                );
            });

        AnsiConsole.Write(rootTable);
    }

    public async Task RunNetworkDiagnosticsAsync()
    {
        AnsiConsole.MarkupLine("[bold yellow]Ağ İstikrarı ve Gecikme (Ping) Testi Başlatıldı...[/]");
        string[] targets = { "8.8.8.8", "1.1.1.1", "discord.com" };
        var pingSender = new Ping();

        var table = new Table().Border(TableBorder.Square);
        table.AddColumn("Hedef Sunucu");
        table.AddColumn("Durum");
        table.AddColumn("Gecikme (ms)");

        await AnsiConsole.Live(table)
            .StartAsync(async ctx =>
            {
                foreach (var target in targets)
                {
                    try
                    {
                        var reply = await pingSender.SendPingAsync(target, 2000);
                        if (reply.Status == IPStatus.Success)
                        {
                            string latencyColor = reply.RoundtripTime < 50 ? "green" : (reply.RoundtripTime < 100 ? "yellow" : "red");
                            table.AddRow($"[cyan]{target}[/]", "[green]Başarılı[/]", $"[{latencyColor}]{reply.RoundtripTime} ms[/]");
                        }
                        else
                        {
                            table.AddRow($"[cyan]{target}[/]", "[red]Zaman Aşımı[/]", "[red]N/A[/]");
                        }
                    }
                    catch
                    {
                        table.AddRow($"[cyan]{target}[/]", "[red]Hata[/]", "[red]N/A[/]");
                    }
                    ctx.Refresh();
                    await Task.Delay(500);
                }
            });
    }

    public void ExportSystemReport()
    {
        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"SysPulse_Report_{DateTime.Now:yyyyMMdd_HHmmss}.json");
        
        var reportData = new
        {
            Timestamp = DateTime.UtcNow,
            Machine = Environment.MachineName,
            OS = RuntimeInformation.OSDescription,
            CPU = GetWmiProperty("Win32_Processor", "Name"),
            GPU = GetWmiProperty("Win32_VideoController", "Name")
        };

        File.WriteAllText(path, JsonSerializer.Serialize(reportData, new JsonSerializerOptions { WriteIndented = true }));
        AnsiConsole.MarkupLine($"[bold green]✔ Sistem raporu başarıyla dışa aktarıldı:[/] [dim]{path}[/]");
    }

    private string GetWmiProperty(string wmiClass, string property)
    {
        try
        {
            using var searcher = new ManagementObjectSearcher($"SELECT {property} FROM {wmiClass}");
            foreach (var item in searcher.Get())
            {
                if (item[property] != null) return item[property].ToString();
            }
        }
        catch { return "Algılanamadı veya Erişim Reddedildi"; }
        return "Bilinmiyor";
    }
}