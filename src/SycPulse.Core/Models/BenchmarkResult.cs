using System;

namespace SysPulse.Core.Models;

public class BenchmarkResult
{
    public string TestName { get; set; } = string.Empty;
    public long ElapsedMilliseconds { get; set; }
    public double PerformanceScore { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}