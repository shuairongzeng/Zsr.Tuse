using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenCvSharp;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using System.Xml;


namespace Zsr.TuseApp
{
 

    public static class FontBuilder
    {
        // 摘要: 从包含所有字符的单张图片创建字库
        // fontSheetPath: 字库图片路径 (比如 "font_sheet.png")
        // charSet: 图片上从左到右对应的所有字符 (比如 "0123456789")
        // savePath: 生成的字库文件保存路径 (比如 "my_font.json")
        public static void BuildFontFromFile(string fontSheetPath, string charSet, string savePath)
        {
            // 1. 图像预处理
            using Mat fontSheet = Cv2.ImRead(fontSheetPath, ImreadModes.Grayscale );
            using Mat binaryImage = new Mat();
            // 使用THRESH_BINARY_INV将文字变白色(255)，背景变黑色(0)
            Cv2.Threshold(fontSheet, binaryImage, 128, 255, ThresholdTypes.BinaryInv);

            // 2. 字符分割
            Cv2.FindContours(binaryImage, out OpenCvSharp.Point[][] contours, out _, RetrievalModes.External, ContourApproximationModes.ApproxSimple );

            List<Rect> boundingBoxes = new List<Rect>();
            foreach (var contour in contours)
            {
                Rect rect = Cv2.BoundingRect(contour);
                // 过滤掉太小或太大的噪点
                if (rect.Width > 2 && rect.Height > 5)
                {
                    boundingBoxes.Add(rect);
                }
            }

            // 3. 按X坐标排序，确保与charSet顺序一致
            boundingBoxes.Sort((a, b) => a.X.CompareTo(b.X));

            if (boundingBoxes.Count != charSet.Length)
            {
                Console.WriteLine($"错误: 找到的字符数({boundingBoxes.Count})与定义的字符集长度({charSet.Length})不匹配!");
                return;
            }

            // 4. 创建并保存字库
            var fontLibrary = new Dictionary<char, byte[]>();
            for (int i = 0; i < boundingBoxes.Count; i++)
            {
                char character = charSet[i];
                Rect box = boundingBoxes[i];

                // 从二值图中切割出字符的点阵图
                using Mat charMat = new Mat(binaryImage, box);

                // 将Mat转为byte[]以便序列化
                Cv2.ImEncode(".png", charMat, out byte[] imageBytes);
                fontLibrary[character] = imageBytes;
            } 

            // 使用Json.NET序列化字典并保存
            string json = JsonConvert.SerializeObject(fontLibrary, Newtonsoft.Json.Formatting.Indented );
            File.WriteAllText(savePath, json);

            Console.WriteLine($"字库创建成功，已保存至: {savePath}");
        }
    }
}
