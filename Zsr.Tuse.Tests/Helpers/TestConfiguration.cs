using Newtonsoft.Json;
using System;
using System.IO;

namespace Zsr.Tuse.Tests.Helpers
{
    /// <summary>
    /// 测试配置管理类
    /// </summary>
    public class TestConfiguration
    {
        public ImageProcessingConfig ImageProcessing { get; set; } = new ImageProcessingConfig();
        public PerformanceConfig Performance { get; set; } = new PerformanceConfig();
        public TestDataConfig TestData { get; set; } = new TestDataConfig();
        public AccuracyConfig Accuracy { get; set; } = new AccuracyConfig();
        public LoggingConfig Logging { get; set; } = new LoggingConfig();

        public static TestConfiguration Load()
        {
            string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "testconfig.json");
            if (File.Exists(configPath))
            {
                try
                {
                    string json = File.ReadAllText(configPath);
                    return JsonConvert.DeserializeObject<TestConfiguration>(json) ?? CreateDefault();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to load test configuration: {ex.Message}");
                    return CreateDefault();
                }
            }
            return CreateDefault();
        }

        public static TestConfiguration CreateDefault()
        {
            return new TestConfiguration
            {
                ImageProcessing = new ImageProcessingConfig(),
                Performance = new PerformanceConfig(),
                TestData = new TestDataConfig(),
                Accuracy = new AccuracyConfig(),
                Logging = new LoggingConfig()
            };
        }

        public void Save(string? path = null)
        {
            path ??= Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "testconfig.json");
            string json = JsonConvert.SerializeObject(this, Formatting.Indented);
            File.WriteAllText(path, json);
        }
    }

    public class ImageProcessingConfig
    {
        public double DefaultSimilarity { get; set; } = 0.8;
        public int ColorTolerance { get; set; } = 30;
        public int MaxSearchTime { get; set; } = 5000;
        public TestSize DefaultImageSize { get; set; } = new TestSize(100, 100);
    }

    public class PerformanceConfig
    {
        public int MaxProcessingTime { get; set; } = 5000;
        public int MaxMemoryUsage { get; set; } = 50;
        public int BenchmarkIterations { get; set; } = 10;
        public ResponseTimeConfig MaxResponseTime { get; set; } = new ResponseTimeConfig();
        public long MaxMemoryUsageBytes { get; set; } = 200 * 1024 * 1024; // 200MB
    }

    public class ResponseTimeConfig
    {
        public int ScreenCapture { get; set; } = 100;
        public int TextSearchSmall { get; set; } = 500;
        public int TextSearchLarge { get; set; } = 5000;
    }

    public class TestDataConfig
    {
        public bool CreateMissingTestImages { get; set; } = true;
        public bool ValidateTestData { get; set; } = true;
        public bool CleanupTempFiles { get; set; } = true;
        public bool AutoGenerateFonts { get; set; } = true;
        public bool FontGenerationEnabled { get; set; } = true;
    }

    public class AccuracyConfig
    {
        public double MinRecognitionAccuracy { get; set; } = 0.85;
        public double StandardTextAccuracy { get; set; } = 0.95;
        public double EdgeCaseAccuracy { get; set; } = 0.70;
        public double RealWorldAccuracy { get; set; } = 0.80;
    }

    public class LoggingConfig
    {
        public bool EnableDebugOutput { get; set; } = false;
        public bool SaveTestImages { get; set; } = true;
        public bool LogPerformanceMetrics { get; set; } = true;
    }

    public class TestSize
    {
        public int Width { get; set; }
        public int Height { get; set; }

        public TestSize() { }

        public TestSize(int width, int height)
        {
            Width = width;
            Height = height;
        }

        public override string ToString()
        {
            return $"{Width}x{Height}";
        }
    }

    /// <summary>
    /// 性能基准数据类
    /// </summary>
    public class PerformanceBaselines
    {
        public PerformanceBaseline ScreenCaptureFullScreen { get; set; } = new PerformanceBaseline();
        public PerformanceBaseline ImageProcessingBinarize { get; set; } = new PerformanceBaseline();
        public PerformanceBaseline TextFindingLargeRegion { get; set; } = new PerformanceBaseline();
    }

    public class PerformanceBaseline
    {
        public int MaxTime { get; set; } // 毫秒
        public long MaxMemory { get; set; } // 字节

        public PerformanceBaseline() { }

        public PerformanceBaseline(int maxTime, long maxMemory)
        {
            MaxTime = maxTime;
            MaxMemory = maxMemory;
        }
    }

    /// <summary>
    /// 预期匹配位置数据类
    /// </summary>
    public class ExpectedMatch
    {
        public char Character { get; set; }
        public TestPoint Position { get; set; } = new TestPoint();
        public double Confidence { get; set; } = 1.0;

        public ExpectedMatch() { }

        public ExpectedMatch(char character, TestPoint position, double confidence = 1.0)
        {
            Character = character;
            Position = position;
            Confidence = confidence;
        }
    }

    public class TestPoint
    {
        public int X { get; set; }
        public int Y { get; set; }

        public TestPoint() { }

        public TestPoint(int x, int y)
        {
            X = x;
            Y = y;
        }

        public override string ToString()
        {
            return $"({X}, {Y})";
        }

        public override bool Equals(object? obj)
        {
            if (obj is TestPoint other)
            {
                return X == other.X && Y == other.Y;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y);
        }
    }
}