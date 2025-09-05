using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Zsr.Tuse.UI.Services;
using Zsr.Tuse.UI.Utilities;

namespace Zsr.Tuse.UI.Testing;

/// <summary>
/// 功能完整性测试类，用于验证应用程序的核心功能
/// </summary>
public static class FunctionalityTester
{
    /// <summary>
    /// 运行所有功能测试
    /// </summary>
    /// <returns>测试结果报告</returns>
    public static async Task<TestResults> RunAllTestsAsync()
    {
        var results = new TestResults();
        
        Debug.WriteLine("=== 开始功能完整性测试 ===");
        
        // 测试性能监控系统
        await TestPerformanceMonitoring(results);
        
        // 测试内存优化系统
        await TestMemoryOptimization(results);
        
        Debug.WriteLine("=== 功能完整性测试完成 ===");
        Debug.WriteLine($"总计: {results.TotalTests} 项测试");
        Debug.WriteLine($"通过: {results.PassedTests} 项");
        Debug.WriteLine($"失败: {results.FailedTests} 项");
        Debug.WriteLine($"成功率: {results.SuccessRate:P2}");
        
        return results;
    }

    /// <summary>
    /// 测试性能监控系统
    /// </summary>
    private static async Task TestPerformanceMonitoring(TestResults results)
    {
        try
        {
            Debug.WriteLine("测试性能监控系统...");
            
            // 测试性能计时
            using (PerformanceMonitor.BeginMeasure("test_operation"))
            {
                await Task.Delay(100);
            }
            
            // 测试手动计时
            PerformanceMonitor.StartTimer("manual_test");
            await Task.Delay(50);
            var elapsed = PerformanceMonitor.StopTimer("manual_test");
            
            if (elapsed >= 40 && elapsed <= 200) // 允许一定的时间误差
            {
                results.AddPass("性能监控系统 - 计时功能");
            }
            else
            {
                results.AddFail("性能监控系统 - 计时功能", $"期望40-200ms，实际{elapsed}ms");
            }
            
            // 测试统计收集
            var stats = PerformanceStatistics.GetOperationStatistics("test_operation");
            if (stats != null && stats.TotalExecutions > 0)
            {
                results.AddPass("性能监控系统 - 统计收集");
            }
            else
            {
                results.AddFail("性能监控系统 - 统计收集", "未能收集到统计数据");
            }
        }
        catch (Exception ex)
        {
            results.AddFail("性能监控系统", $"异常: {ex.Message}");
        }
    }

    /// <summary>
    /// 测试内存优化系统
    /// </summary>
    private static async Task TestMemoryOptimization(TestResults results)
    {
        try
        {
            Debug.WriteLine("测试内存优化系统...");
            
            // 测试内存使用量获取
            var memoryUsage = MemoryOptimizer.GetCurrentMemoryUsageMB();
            var managedMemory = MemoryOptimizer.GetManagedMemoryUsageMB();
            
            if (memoryUsage > 0 && managedMemory > 0)
            {
                results.AddPass("内存优化系统 - 内存监控");
            }
            else
            {
                results.AddFail("内存优化系统 - 内存监控", "无法获取内存使用量");
            }
            
            // 测试内存压力检测
            var pressure = MemoryOptimizer.GetMemoryPressure();
            if (Enum.IsDefined(typeof(MemoryPressure), pressure))
            {
                results.AddPass("内存优化系统 - 压力检测");
            }
            else
            {
                results.AddFail("内存优化系统 - 压力检测", "压力检测返回无效值");
            }
            
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            results.AddFail("内存优化系统", $"异常: {ex.Message}");
        }
    }
}

/// <summary>
/// 测试结果类
/// </summary>
public class TestResults
{
    public int TotalTests { get; private set; }
    public int PassedTests { get; private set; }
    public int FailedTests { get; private set; }
    public double SuccessRate => TotalTests == 0 ? 0 : (double)PassedTests / TotalTests;
    
    private readonly List<string> _failures = new();
    
    public void AddPass(string testName)
    {
        TotalTests++;
        PassedTests++;
        Debug.WriteLine($"✓ {testName}");
    }
    
    public void AddFail(string testName, string reason = "")
    {
        TotalTests++;
        FailedTests++;
        var failure = string.IsNullOrEmpty(reason) ? testName : $"{testName}: {reason}";
        _failures.Add(failure);
        Debug.WriteLine($"✗ {failure}");
    }
    
    public IReadOnlyList<string> GetFailures()
    {
        return _failures;
    }
}