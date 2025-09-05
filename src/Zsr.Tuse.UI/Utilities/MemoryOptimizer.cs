using System;
using System.Diagnostics;
using System.Runtime;
using System.Threading;
using System.Threading.Tasks;

namespace Zsr.Tuse.UI.Utilities;

/// <summary>
/// 内存监控和优化工具类
/// </summary>
public static class MemoryOptimizer
{
    private static readonly Timer _memoryMonitorTimer;
    private static long _lastMemoryUsage = 0;
    private static readonly object _lock = new object();

    static MemoryOptimizer()
    {
        // 每30秒检查一次内存使用情况
        _memoryMonitorTimer = new Timer(MonitorMemoryUsage, null, 
            TimeSpan.FromSeconds(30), TimeSpan.FromSeconds(30));
    }

    /// <summary>
    /// 获取当前内存使用情况（MB）
    /// </summary>
    /// <returns>内存使用量（MB）</returns>
    public static long GetCurrentMemoryUsageMB()
    {
        using var process = Process.GetCurrentProcess();
        return process.WorkingSet64 / (1024 * 1024);
    }

    /// <summary>
    /// 获取GC托管内存使用情况（MB）
    /// </summary>
    /// <returns>GC内存使用量（MB）</returns>
    public static long GetManagedMemoryUsageMB()
    {
        return GC.GetTotalMemory(false) / (1024 * 1024);
    }

    /// <summary>
    /// 强制执行垃圾回收
    /// </summary>
    /// <param name="generation">GC代数，-1表示所有代</param>
    public static void ForceGarbageCollection(int generation = -1)
    {
        using (PerformanceMonitor.BeginMeasure("gc_collection"))
        {
            if (generation == -1)
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }
            else
            {
                GC.Collect(generation);
            }
        }
    }

    /// <summary>
    /// 压缩大对象堆
    /// </summary>
    public static void CompactLargeObjectHeap()
    {
        using (PerformanceMonitor.BeginMeasure("loh_compact"))
        {
            GCSettings.LargeObjectHeapCompactionMode = GCLargeObjectHeapCompactionMode.CompactOnce;
            GC.Collect();
        }
    }

    /// <summary>
    /// 获取内存压力状态
    /// </summary>
    /// <returns>内存压力级别</returns>
    public static MemoryPressure GetMemoryPressure()
    {
        var currentUsage = GetCurrentMemoryUsageMB();
        
        return currentUsage switch
        {
            > 500 => MemoryPressure.High,
            > 200 => MemoryPressure.Medium,
            _ => MemoryPressure.Low
        };
    }

    /// <summary>
    /// 监控内存使用情况的定时器回调
    /// </summary>
    /// <param name="state">状态对象</param>
    private static void MonitorMemoryUsage(object? state)
    {
        lock (_lock)
        {
            var currentUsage = GetCurrentMemoryUsageMB();
            var managedUsage = GetManagedMemoryUsageMB();
            var pressure = GetMemoryPressure();

            Debug.WriteLine($"[Memory Monitor] Total: {currentUsage}MB, Managed: {managedUsage}MB, Pressure: {pressure}");

            // 如果内存使用增长过快，建议垃圾回收
            if (_lastMemoryUsage > 0 && currentUsage > _lastMemoryUsage * 1.5)
            {
                Debug.WriteLine($"[Memory Monitor] High memory growth detected, suggesting GC");
                
                // 在后台执行垃圾回收，避免阻塞UI线程
                Task.Run(() => ForceGarbageCollection());
            }

            // 如果内存压力过高，执行更激进的优化
            if (pressure == MemoryPressure.High)
            {
                Debug.WriteLine($"[Memory Monitor] High memory pressure detected, performing optimization");
                
                Task.Run(() =>
                {
                    ForceGarbageCollection();
                    CompactLargeObjectHeap();
                });
            }

            _lastMemoryUsage = currentUsage;
        }
    }

    /// <summary>
    /// 优化特定对象的内存使用
    /// </summary>
    /// <typeparam name="T">对象类型</typeparam>
    /// <param name="obj">要优化的对象</param>
    /// <param name="action">优化操作</param>
    /// <returns>优化后的对象</returns>
    public static T OptimizeMemoryUsage<T>(T obj, Action<T> action) where T : class
    {
        using (PerformanceMonitor.BeginMeasure("memory_optimization"))
        {
            var beforeMemory = GetManagedMemoryUsageMB();
            
            action(obj);
            
            var afterMemory = GetManagedMemoryUsageMB();
            var memorySaved = beforeMemory - afterMemory;
            
            if (memorySaved > 0)
            {
                Debug.WriteLine($"[Memory Optimization] Saved {memorySaved}MB for {typeof(T).Name}");
            }
            
            return obj;
        }
    }

    /// <summary>
    /// 释放资源并停止监控
    /// </summary>
    public static void Dispose()
    {
        _memoryMonitorTimer?.Dispose();
    }
}

/// <summary>
/// 内存压力级别枚举
/// </summary>
public enum MemoryPressure
{
    Low,
    Medium,
    High
}