using OpenCvSharp;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System;

namespace Zsr.Tuse.Tests.Helpers
{
    /// <summary>
    /// 测试数据管理器 - 管理测试图片、字库和期望结果
    /// </summary>
    public static class TestDataManager
    {
        private static readonly string TestDataRoot = 
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestData");

        public static string GetImagePath(string category, string filename)
        {
            return Path.Combine(TestDataRoot, "Images", category, filename);
        }

        public static string GetFontPath(string filename)
        {
            return Path.Combine(TestDataRoot, "Fonts", filename);
        }

        public static string GetExpectedPath(string filename)
        {
            return Path.Combine(TestDataRoot, "Expected", filename);
        }

        public static Mat LoadTestImage(string category, string filename)
        {
            string path = GetImagePath(category, filename);
            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"Test image not found: {path}");
            }
            return Cv2.ImRead(path);
        }

        public static Dictionary<char, Mat> LoadTestFont(string filename)
        {
            string path = GetFontPath(filename);
            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"Test font not found: {path}");
            }

            string json = File.ReadAllText(path);
            var rawData = JsonConvert.DeserializeObject<Dictionary<char, byte[]>>(json);
            var fontLibrary = new Dictionary<char, Mat>();

            foreach (var item in rawData)
            {
                fontLibrary[item.Key] = Cv2.ImDecode(item.Value, ImreadModes.Grayscale);
            }

            return fontLibrary;
        }

        public static void SaveExpectedResult(string filename, object data)
        {
            string expectedDir = Path.Combine(TestDataRoot, "Expected");
            Directory.CreateDirectory(expectedDir);
            string path = Path.Combine(expectedDir, filename);
            
            if (data is Mat mat)
            {
                Cv2.ImWrite(path, mat);
            }
            else
            {
                string json = JsonConvert.SerializeObject(data, Formatting.Indented);
                File.WriteAllText(path, json);
            }
        }

        public static T LoadExpectedResult<T>(string filename) where T : class
        {
            string path = GetExpectedPath(filename);
            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"Expected result file not found: {path}");
            }

            string json = File.ReadAllText(path);
            return JsonConvert.DeserializeObject<T>(json);
        }

        public static void EnsureTestDataDirectories()
        {
            var directories = new[]
            {
                Path.Combine(TestDataRoot, "Images", "StandardText"),
                Path.Combine(TestDataRoot, "Images", "EdgeCases"),
                Path.Combine(TestDataRoot, "Images", "RealWorld"),
                Path.Combine(TestDataRoot, "Fonts"),
                Path.Combine(TestDataRoot, "Expected", "binarized_results")
            };

            foreach (var directory in directories)
            {
                Directory.CreateDirectory(directory);
            }
        }

        public static bool TestImageExists(string category, string filename)
        {
            return File.Exists(GetImagePath(category, filename));
        }

        public static bool TestFontExists(string filename)
        {
            return File.Exists(GetFontPath(filename));
        }

        public static void CleanupTempFiles()
        {
            var tempFiles = Directory.GetFiles(TestDataRoot, "temp_*", SearchOption.AllDirectories);
            foreach (var file in tempFiles)
            {
                try
                {
                    File.Delete(file);
                }
                catch
                {
                    // 忽略删除失败的情况
                }
            }
        }
    }
}