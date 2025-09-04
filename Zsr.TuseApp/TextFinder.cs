using OpenCvSharp;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Newtonsoft.Json;
using System.Linq;


namespace Zsr.TuseApp
{
   

    public class TextFinder
    {
        private Dictionary<char, Mat> _fontLibrary = new Dictionary<char, Mat>();

        // 加载之前创建的字库文件
        public bool LoadFont(string fontPath)
        {
            if (!File.Exists(fontPath)) return false;

            string json = File.ReadAllText(fontPath);
            var rawLibrary = JsonConvert.DeserializeObject<Dictionary<char, byte[]>>(json);

            _fontLibrary.Clear();
            foreach (var item in rawLibrary)
            {
                // 将byte[]解码回Mat对象
                _fontLibrary[item.Key] = Cv2.ImDecode(item.Value, ImreadModes.Grayscale);
            }
            return true;
        }

        // 这就是我们要实现的FindStr
        public OpenCvSharp.Point FindStr(Rect region, string textToFind, string colorFormat, double similarity)
        {
            // 1. 截取屏幕指定区域
            using Mat screen = CaptureRegion(region);
            using Mat grayScreen = screen.CvtColor(ColorConversionCodes.BGR2GRAY);

            // 2. 颜色处理（这是模拟大漠color_format的关键）
            using Mat binaryScreen = BinarizeByColor(screen, colorFormat);

            // 3. 分割要查找的字符串，支持 "A|B" 格式
            string[] textOptions = textToFind.Split('|');

            foreach (var option in textOptions)
            {
                OpenCvSharp. Point result = FindSingleString(binaryScreen, option, similarity);
                if (result.X != -1)
                {
                    // 找到了，返回绝对坐标
                    return new OpenCvSharp.Point(result.X + region.X, result.Y + region.Y);
                }
            }

            return new OpenCvSharp.Point(-1, -1); // 没找到
        }

        // 查找单个字符串的核心逻辑
        private OpenCvSharp.Point FindSingleString(Mat binaryScreen, string text, double similarity)
        {
            if (string.IsNullOrEmpty(text) || !_fontLibrary.ContainsKey(text[0]))
            {
                return new OpenCvSharp.Point(-1, -1);
            }

            // 获取第一个字符的模板
            Mat firstCharTemplate = _fontLibrary[text[0]];

            // 匹配第一个字符，找到所有可能的位置
            using Mat result = new Mat();
            Cv2.MatchTemplate(binaryScreen, firstCharTemplate, result, TemplateMatchModes.CCoeffNormed);

            while (true)
            {
                Cv2.MinMaxLoc(result, out _, out double maxVal, out _, out OpenCvSharp.Point maxLoc);
                if (maxVal >= similarity)
                {
                    // 找到了一个可能的起始点，现在验证后续字符
                    bool sequenceMatch = true;
                    OpenCvSharp.Point currentPos = maxLoc;
                    int searchOffsetX = firstCharTemplate.Width;

                    for (int i = 1; i < text.Length; i++)
                    {
                        if (!_fontLibrary.ContainsKey(text[i]))
                        {
                            sequenceMatch = false;
                            break;
                        }

                        Mat nextCharTemplate = _fontLibrary[text[i]];

                        // 在预期的位置附近划定一个小范围进行搜索，这是极大的优化！
                        Rect searchRoi = new Rect(currentPos.X + searchOffsetX, currentPos.Y - 5, nextCharTemplate.Width + 10, nextCharTemplate.Height + 10);

                        // 保证ROI不越界
                        searchRoi.Intersect(new Rect(0, 0, binaryScreen.Width, binaryScreen.Height));
                        if (searchRoi.Width <= 0 || searchRoi.Height <= 0) { sequenceMatch = false; break; }

                        using Mat roiMat = new Mat(binaryScreen, searchRoi);
                        using Mat nextResult = new Mat();
                        Cv2.MatchTemplate(roiMat, nextCharTemplate, nextResult, TemplateMatchModes.CCoeffNormed);
                        Cv2.MinMaxLoc(nextResult, out _, out double nextMaxVal, out _, out OpenCvSharp.Point nextMaxLoc);

                        if (nextMaxVal >= similarity)
                        {
                            // 找到了，更新下一次的搜索起点
                            searchOffsetX += nextMaxLoc.X + nextCharTemplate.Width;
                        }
                        else
                        {
                            sequenceMatch = false;
                            break;
                        }
                    }

                    if (sequenceMatch)
                    {
                        return maxLoc; // 整个字符串都匹配成功！
                    }

                    // 如果序列不匹配，把当前找到的最大值位置涂黑，继续找下一个最大值
                    Cv2.FloodFill(result, maxLoc, new Scalar(0), out _, new Scalar(0.01), new Scalar(0.01));
                }
                else
                {
                    break; // 没有更多高于阈值的位置了
                }
            }

            return new OpenCvSharp.Point(-1, -1);
        }

        // 屏幕截图功能
        private Mat CaptureRegion(Rect region)
        {
            using (var bmp = new Bitmap(region.Width, region.Height, PixelFormat.Format32bppArgb))
            {
                using (var g = Graphics.FromImage(bmp))
                {
                    var drawingSize = new System.Drawing.Size(region.Width, region.Height);
                    g.CopyFromScreen(region.X, region.Y, 0, 0, drawingSize, CopyPixelOperation.SourceCopy);
                }
                return OpenCvSharp.Extensions.BitmapConverter.ToMat(bmp);
            }
        }

        // 颜色处理，模拟 "e6c89b-000000"
        private Mat BinarizeByColor(Mat bgrImage, string colorFormat)
        {
            // 解析颜色 e.g., "e6c89b-000000"
            string mainColorHex = colorFormat.Split('-')[0];
            // 这里为了简化，我们只使用主颜色进行范围过滤，实际大漠的偏色算法更复杂
            // 但对于大多数场景，InRange已经足够好用
            Color mainColor = ColorTranslator.FromHtml($"#{mainColorHex}");

            // 定义颜色的上下限，允许一定的容差
            int tolerance = 30;
            var lowerBound = new Scalar(
                Math.Max(0, mainColor.B - tolerance),
                Math.Max(0, mainColor.G - tolerance),
                Math.Max(0, mainColor.R - tolerance));
            var upperBound = new Scalar(
                Math.Min(255, mainColor.B + tolerance),
                Math.Min(255, mainColor.G + tolerance),
                Math.Min(255, mainColor.R + tolerance));

            Mat mask = new Mat();
            Cv2.InRange(bgrImage, lowerBound, upperBound, mask);
            return mask;
        }
    }
}
