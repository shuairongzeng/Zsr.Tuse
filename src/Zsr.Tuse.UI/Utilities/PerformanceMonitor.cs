using System;
using System.Collections.Concurrent;
using System.Diagnostics;

namespace Zsr.Tuse.UI.Utilities;

/// <summary>
/// 性能监控工具类，用于跟踪应用程序性能指标
/// </summary>
public static class PerformanceMonitor
{
    private static readonly ConcurrentDictionary<string, PerformanceCounter> _counters = new();
    private static readonly ConcurrentDictionary<string, Stopwatch> _stopwatches = new();
    private static readonly object _lock = new object();

    /// <summary>
    /// 开始性能测量
    /// </summary>
    /// <param name="operationName">操作名称</param>
    /// <returns>返回可释放对象，自动结束测量</returns>
    public static IDisposable BeginMeasure(string operationName)
    {
        return new PerformanceMeasurement(operationName);
    }

    /// <summary>
    /// 手动开始计时
    /// </summary>
    /// <param name="operationName">操作名称</param>
    public static void StartTimer(string operationName)
    {
        lock (_lock)
        {
            if (!_stopwatches.ContainsKey(operationName))
            {
                _stopwatches[operationName] = new Stopwatch();
            }
            _stopwatches[operationName].Restart();
        }
    }

    /// <summary>
    /// 停止计时并记录结果
    /// </summary>
    /// <param name="operationName">操作名称</param>
    /// <returns>返回耗时毫秒数</returns>
    public static long StopTimer(string operationName)
    {
        lock (_lock)
        {
            if (_stopwatches.TryGetValue(operationName, out var stopwatch))
            {
                stopwatch.Stop();
                var elapsed = stopwatch.ElapsedMilliseconds;
                LogPerformance(operationName, elapsed);
                return elapsed;
            }
        }
        return -1;
    }

    /// <summary>
    /// 记录性能数据
    /// </summary>
    /// <param name="operationName">操作名称</param>
    /// <param name="elapsedMs">耗时毫秒</param>
    public static void LogPerformance(string operationName, long elapsedMs)
    {
        // 记录到统计收集器
        PerformanceStatistics.RecordOperation(operationName, elapsedMs);
        
        // 输出到调试窗口
        Debug.WriteLine($"[Performance] {operationName}: {elapsedMs}ms");
        
        // 如果超过阈值，输出警告
        if (elapsedMs > GetThreshold(operationName))
        {
            Debug.WriteLine($"[Performance Warning] {operationName} took {elapsedMs}ms (threshold: {GetThreshold(operationName)}ms)");
        }
    }

    /// <summary>
    /// 获取操作的性能阈值
    /// </summary>
    /// <param name="operationName">操作名称</param>
    /// <returns>阈值毫秒数</returns>
    private static long GetThreshold(string operationName)
    {
        return operationName.ToLower() switch
        {
            "theme_change" => 500,
            "dialog_show" => 200,
            "image_load" => 1000,
            "screen_capture" => 100,
            "text_search" => 2000,
            _ => 1000
        };
    }

    /// <summary>
    /// 清理所有计时器
    /// </summary>
    public static void ClearAll()
    {
        lock (_lock)
        {
            _stopwatches.Clear();
            _counters.Clear();
        }
    }

    /// <summary>
    /// 性能测量的可释放对象
    /// </summary>
    private class PerformanceMeasurement : IDisposable
    {
        private readonly string _operationName;
        private readonly Stopwatch _stopwatch;

        public PerformanceMeasurement(string operationName)
        {
            _operationName = operationName;
            _stopwatch = Stopwatch.StartNew();
        }

        public void Dispose()
        {
            _stopwatch.Stop();
            LogPerformance(_operationName, _stopwatch.ElapsedMilliseconds);
        }
    }
}