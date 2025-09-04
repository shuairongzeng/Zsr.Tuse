using OpenCvSharp;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System;
using CvPoint = OpenCvSharp.Point;
using CvSize = OpenCvSharp.Size;

namespace Zsr.Tuse.Tests.Helpers
{
    /// <summary>
    /// 字库测试数据生成器 - 为测试用途生成标准字库文件
    /// </summary>
    public static class FontTestDataGenerator
    {
        public static void GenerateStandardTestFonts()
        {
            TestDataManager.EnsureTestDataDirectories();
            
            GenerateNumberFont();
            GenerateLetterFont();
            GenerateChineseFont();
        }

        public static void GenerateNumberFont()
        {
            var fontData = new Dictionary<char, byte[]>();
            
            for (char c = '0'; c <= '9'; c++)
            {
                using var charImage = CreateCharacterImage(c);
                Cv2.ImEncode(".png", charImage, out byte[] data);
                fontData[c] = data;
            }

            string json = JsonConvert.SerializeObject(fontData, Formatting.Indented);
            File.WriteAllText(TestDataManager.GetFontPath("test_numbers.json"), json);
        }

        public static void GenerateLetterFont()
        {
            var fontData = new Dictionary<char, byte[]>();

            // 生成A-Z和a-z
            for (char c = 'A'; c <= 'Z'; c++)
            {
                using var charImage = CreateCharacterImage(c);
                Cv2.ImEncode(".png", charImage, out byte[] data);
                fontData[c] = data;
            }

            for (char c = 'a'; c <= 'z'; c++)
            {
                using var charImage = CreateCharacterImage(c);
                Cv2.ImEncode(".png", charImage, out byte[] data);
                fontData[c] = data;
            }

            string json = JsonConvert.SerializeObject(fontData, Formatting.Indented);
            File.WriteAllText(TestDataManager.GetFontPath("test_letters.json"), json);
        }

        public static void GenerateChineseFont()
        {
            var fontData = new Dictionary<char, byte[]>();
            var chineseChars = new[] { '测', '试', '文', '字', '例', '子' };

            foreach (char c in chineseChars)
            {
                using var charImage = CreateCharacterImage(c, fontSize: 1.2);
                Cv2.ImEncode(".png", charImage, out byte[] data);
                fontData[c] = data;
            }

            string json = JsonConvert.SerializeObject(fontData, Formatting.Indented);
            File.WriteAllText(TestDataManager.GetFontPath("test_chinese.json"), json);
        }

        public static void GenerateCustomFont(string characters, string filename)
        {
            var fontData = new Dictionary<char, byte[]>();

            foreach (char c in characters)
            {
                using var charImage = CreateCharacterImage(c);
                Cv2.ImEncode(".png", charImage, out byte[] data);
                fontData[c] = data;
            }

            string json = JsonConvert.SerializeObject(fontData, Formatting.Indented);
            File.WriteAllText(TestDataManager.GetFontPath(filename), json);
        }

        private static Mat CreateCharacterImage(char character, double fontSize = 0.8)
        {
            var image = new Mat(32, 24, MatType.CV_8UC1, Scalar.Black);
            
            // 计算文字位置（居中）
            var textSize = Cv2.GetTextSize(character.ToString(), HersheyFonts.HersheySimplex, fontSize, 1, out int baseline);
            int x = (image.Width - textSize.Width) / 2;
            int y = (image.Height + textSize.Height) / 2;

            Cv2.PutText(image, character.ToString(), new CvPoint(x, y),
                HersheyFonts.HersheySimplex, fontSize, Scalar.White, 1);
            return image;
        }

        public static void GenerateTestImages()
        {
            GenerateStandardTextImages();
            GenerateEdgeCaseImages();
            GenerateRealWorldImages();
        }

        private static void GenerateStandardTextImages()
        {
            // 生成标准数字图片
            using var numbersImage = new Mat(50, 250, MatType.CV_8UC1, Scalar.White);
            for (int i = 0; i < 10; i++)
            {
                char digit = (char)('0' + i);
                Cv2.PutText(numbersImage, digit.ToString(), new CvPoint(i * 25 + 5, 35),
                    HersheyFonts.HersheySimplex, 1.0, Scalar.Black, 2);
            }
            Cv2.ImWrite(TestDataManager.GetImagePath("StandardText", "numbers_0-9.png"), numbersImage);

            // 生成标准字母图片
            using var lettersImage = new Mat(50, 650, MatType.CV_8UC1, Scalar.White);
            for (int i = 0; i < 26; i++)
            {
                char letter = (char)('A' + i);
                Cv2.PutText(lettersImage, letter.ToString(), new CvPoint(i * 25 + 5, 35),
                    HersheyFonts.HersheySimplex, 1.0, Scalar.Black, 2);
            }
            Cv2.ImWrite(TestDataManager.GetImagePath("StandardText", "letters_A-Z.png"), lettersImage);

            // 生成中文字符图片
            using var chineseImage = new Mat(60, 300, MatType.CV_8UC1, Scalar.White);
            var chineseChars = new[] { "测", "试", "文", "字", "例", "子" };
            for (int i = 0; i < chineseChars.Length; i++)
            {
                Cv2.PutText(chineseImage, chineseChars[i], new CvPoint(i * 50 + 5, 45),
                    HersheyFonts.HersheySimplex, 1.5, Scalar.Black, 2);
            }
            Cv2.ImWrite(TestDataManager.GetImagePath("StandardText", "chinese_common.png"), chineseImage);
        }

        private static void GenerateEdgeCaseImages()
        {
            // 生成低对比度图片
            using var lowContrastImage = new Mat(100, 200, MatType.CV_8UC1, new Scalar(128));
            Cv2.PutText(lowContrastImage, "TEST", new CvPoint(50, 60),
                HersheyFonts.HersheySimplex, 1.0, new Scalar(100), 2);
            Cv2.ImWrite(TestDataManager.GetImagePath("EdgeCases", "low_contrast.png"), lowContrastImage);

            // 生成噪声背景图片
            using var noisyImage = new Mat(100, 200, MatType.CV_8UC1);
            Cv2.Randu(noisyImage, Scalar.All(0), Scalar.All(255));
            Cv2.PutText(noisyImage, "NOISE", new CvPoint(30, 60),
                HersheyFonts.HersheySimplex, 1.2, Scalar.White, 3);
            Cv2.ImWrite(TestDataManager.GetImagePath("EdgeCases", "noisy_background.png"), noisyImage);

            // 生成旋转文字图片
            using var rotatedImage = new Mat(150, 150, MatType.CV_8UC1, Scalar.White);
            var center = new Point2f(75, 75);
            var rotationMatrix = Cv2.GetRotationMatrix2D(center, 45, 1.0);
            using var tempImage = new Mat(150, 150, MatType.CV_8UC1, Scalar.White);
            Cv2.PutText(tempImage, "ROTATE", new CvPoint(25, 80),
                HersheyFonts.HersheySimplex, 1.0, Scalar.Black, 2);
            Cv2.WarpAffine(tempImage, rotatedImage, rotationMatrix, rotatedImage.Size());
            Cv2.ImWrite(TestDataManager.GetImagePath("EdgeCases", "rotated_text.png"), rotatedImage);
        }

        private static void GenerateRealWorldImages()
        {
            // 生成模拟UI元素图片
            using var uiImage = new Mat(200, 300, MatType.CV_8UC1, Scalar.White);
            
            // 模拟按钮
            Cv2.Rectangle(uiImage, new CvPoint(20, 20), new CvPoint(120, 60), Scalar.Black, 2);
            Cv2.PutText(uiImage, "Button", new CvPoint(35, 45),
                HersheyFonts.HersheySimplex, 0.8, Scalar.Black, 1);
            
            // 模拟文本框
            Cv2.Rectangle(uiImage, new CvPoint(20, 80), new CvPoint(250, 120), Scalar.Black, 1);
            Cv2.PutText(uiImage, "Input Text", new CvPoint(30, 105),
                HersheyFonts.HersheySimplex, 0.6, Scalar.Black, 1);
            
            // 模拟标签
            Cv2.PutText(uiImage, "Label: Value", new CvPoint(20, 150),
                HersheyFonts.HersheySimplex, 0.7, Scalar.Black, 1);
            
            Cv2.ImWrite(TestDataManager.GetImagePath("RealWorld", "ui_elements.png"), uiImage);
        }

        public static void GeneratePerformanceBaselines()
        {
            var baselines = new
            {
                ScreenCaptureFullScreen = new { MaxTime = 100, MaxMemory = 10 * 1024 * 1024 },
                ImageProcessingBinarize = new { MaxTime = 50, MaxMemory = 5 * 1024 * 1024 },
                TextFindingLargeRegion = new { MaxTime = 5000, MaxMemory = 50 * 1024 * 1024 }
            };

            TestDataManager.SaveExpectedResult("performance_baselines.json", baselines);
        }

        public static void GenerateMatchPositions()
        {
            var positions = new List<object>
            {
                new { Character = '0', Position = new { X = 5, Y = 15 } },
                new { Character = '1', Position = new { X = 30, Y = 15 } },
                new { Character = '2', Position = new { X = 55, Y = 15 } },
                new { Character = 'A', Position = new { X = 5, Y = 15 } },
                new { Character = 'B', Position = new { X = 30, Y = 15 } }
            };

            TestDataManager.SaveExpectedResult("match_positions.json", positions);
        }
    }
}