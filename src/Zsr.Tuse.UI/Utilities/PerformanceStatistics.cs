using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Zsr.Tuse.UI.Utilities;

/// <summary>
/// 性能统计收集器，用于收集和分析应用程序性能数据
/// </summary>
public static class PerformanceStatistics
{
    private static readonly ConcurrentDictionary<string, List<long>> _operationTimes = new();
    private static readonly ConcurrentDictionary<string, long> _operationCounts = new();
    private static readonly object _lock = new object();
    private static readonly Timer _reportTimer;

    static PerformanceStatistics()
    {
        // 每5分钟生成一次性能报告
        _reportTimer = new Timer(GeneratePerformanceReport, null,
            TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5));
    }

    /// <summary>
    /// 记录操作性能数据
    /// </summary>
    /// <param name="operationName">操作名称</param>
    /// <param name="elapsedMs">耗时毫秒</param>
    public static void RecordOperation(string operationName, long elapsedMs)
    {
        lock (_lock)
        {
            // 记录操作时间
            if (!_operationTimes.ContainsKey(operationName))
            {
                _operationTimes[operationName] = new List<long>();
            }
            
            _operationTimes[operationName].Add(elapsedMs);
            
            // 限制每个操作的记录数量，避免内存泄漏
            if (_operationTimes[operationName].Count > 1000)
            {
                _operationTimes[operationName].RemoveRange(0, 500);
            }

            // 记录操作次数
            _operationCounts.AddOrUpdate(operationName, 1, (key, value) => value + 1);
        }
    }

    /// <summary>
    /// 获取操作的统计信息
    /// </summary>
    /// <param name="operationName">操作名称</param>
    /// <returns>操作统计信息</returns>
    public static OperationStatistics? GetOperationStatistics(string operationName)
    {
        lock (_lock)
        {
            if (!_operationTimes.ContainsKey(operationName) || _operationTimes[operationName].Count == 0)
            {
                return null;
            }

            var times = _operationTimes[operationName];
            var count = _operationCounts.GetValueOrDefault(operationName, 0);

            return new OperationStatistics
            {
                OperationName = operationName,
                TotalExecutions = count,
                AverageTimeMs = times.Average(),
                MinTimeMs = times.Min(),
                MaxTimeMs = times.Max(),
                MedianTimeMs = GetMedian(times),
                P95TimeMs = GetPercentile(times, 0.95),
                P99TimeMs = GetPercentile(times, 0.99)
            };
        }
    }

    /// <summary>
    /// 获取所有操作的统计信息
    /// </summary>
    /// <returns>所有操作的统计信息列表</returns>
    public static List<OperationStatistics> GetAllStatistics()
    {
        lock (_lock)
        {
            var results = new List<OperationStatistics>();
            
            foreach (var operationName in _operationTimes.Keys)
            {
                var stats = GetOperationStatistics(operationName);
                if (stats != null)
                {
                    results.Add(stats);
                }
            }

            return results.OrderByDescending(s => s.TotalExecutions).ToList();
        }
    }

    /// <summary>
    /// 清除所有统计数据
    /// </summary>
    public static void ClearStatistics()
    {
        lock (_lock)
        {
            _operationTimes.Clear();
            _operationCounts.Clear();
        }
    }

    /// <summary>
    /// 生成性能报告
    /// </summary>
    /// <param name="state">状态对象</param>
    private static void GeneratePerformanceReport(object? state)
    {
        try
        {
            var statistics = GetAllStatistics();
            if (statistics.Count == 0) return;

            Debug.WriteLine("=== Performance Report ===");
            Debug.WriteLine($"Memory Usage: {MemoryOptimizer.GetCurrentMemoryUsageMB()}MB");
            Debug.WriteLine($"Managed Memory: {MemoryOptimizer.GetManagedMemoryUsageMB()}MB");
            Debug.WriteLine($"Memory Pressure: {MemoryOptimizer.GetMemoryPressure()}");
            Debug.WriteLine("");

            foreach (var stat in statistics.Take(10)) // 显示前10个最频繁的操作
            {
                Debug.WriteLine($"Operation: {stat.OperationName}");
                Debug.WriteLine($"  Executions: {stat.TotalExecutions}");
                Debug.WriteLine($"  Average: {stat.AverageTimeMs:F2}ms");
                Debug.WriteLine($"  Min/Max: {stat.MinTimeMs}ms / {stat.MaxTimeMs}ms");
                Debug.WriteLine($"  P95/P99: {stat.P95TimeMs:F2}ms / {stat.P99TimeMs:F2}ms");
                Debug.WriteLine("");
            }
            Debug.WriteLine("========================");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error generating performance report: {ex.Message}");
        }
    }

    /// <summary>
    /// 计算中位数
    /// </summary>
    /// <param name="values">数值列表</param>
    /// <returns>中位数</returns>
    private static double GetMedian(List<long> values)
    {
        if (values.Count == 0) return 0;
        
        var sorted = values.OrderBy(x => x).ToList();
        var mid = sorted.Count / 2;
        
        if (sorted.Count % 2 == 0)
        {
            return (sorted[mid - 1] + sorted[mid]) / 2.0;
        }
        else
        {
            return sorted[mid];
        }
    }

    /// <summary>
    /// 计算百分位数
    /// </summary>
    /// <param name="values">数值列表</param>
    /// <param name="percentile">百分位（0-1）</param>
    /// <returns>百分位数值</returns>
    private static double GetPercentile(List<long> values, double percentile)
    {
        if (values.Count == 0) return 0;
        
        var sorted = values.OrderBy(x => x).ToList();
        var index = (int)Math.Ceiling(sorted.Count * percentile) - 1;
        index = Math.Max(0, Math.Min(sorted.Count - 1, index));
        
        return sorted[index];
    }

    /// <summary>
    /// 释放资源
    /// </summary>
    public static void Dispose()
    {
        _reportTimer?.Dispose();
        ClearStatistics();
    }
}

/// <summary>
/// 操作统计信息类
/// </summary>
public class OperationStatistics
{
    public string OperationName { get; set; } = string.Empty;
    public long TotalExecutions { get; set; }
    public double AverageTimeMs { get; set; }
    public long MinTimeMs { get; set; }
    public long MaxTimeMs { get; set; }
    public double MedianTimeMs { get; set; }
    public double P95TimeMs { get; set; }
    public double P99TimeMs { get; set; }
}