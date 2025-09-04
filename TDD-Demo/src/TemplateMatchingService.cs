using OpenCvSharp;

namespace Zsr.Tuse.TDD.Tests;

/// <summary>
/// TDD演示：第4轮 - 完整的模板匹配实现
/// 基于OpenCV的模板匹配算法
/// </summary>
public class OpenCvTemplateMatchingService : ITemplateMatching
{
    private readonly IFontLibrary _fontLibrary;

    public OpenCvTemplateMatchingService(IFontLibrary fontLibrary)
    {
        _fontLibrary = fontLibrary ?? throw new ArgumentNullException(nameof(fontLibrary));
    }

    public TemplateMatchResult FindText(Mat image, string text, double similarity)
    {
        if (image == null || string.IsNullOrEmpty(text))
        {
            return TemplateMatchResult.NotFound;
        }

        try
        {
            return FindSingleString(image, text, similarity);
        }
        catch (Exception)
        {
            return TemplateMatchResult.NotFound;
        }
    }

    /// <summary>
    /// 查找单个字符串的核心逻辑
    /// 这是从原始TextFinder.cs中提取出来的算法
    /// </summary>
    private TemplateMatchResult FindSingleString(Mat binaryImage, string text, double similarity)
    {
        if (string.IsNullOrEmpty(text))
        {
            return TemplateMatchResult.NotFound;
        }

        // 获取第一个字符的模板
        var firstCharTemplate = _fontLibrary.GetCharTemplate(text[0]);
        if (firstCharTemplate == null)
        {
            return TemplateMatchResult.NotFound;
        }

        // 匹配第一个字符，找到所有可能的位置
        using var result = new Mat();
        Cv2.MatchTemplate(binaryImage, firstCharTemplate, result, TemplateMatchModes.CCoeffNormed);

        while (true)
        {
            Cv2.MinMaxLoc(result, out _, out double maxVal, out _, out Point maxLoc);
            if (maxVal >= similarity)
            {
                // 找到了一个可能的起始点，现在验证后续字符
                bool sequenceMatch = true;
                Point currentPos = maxLoc;
                int searchOffsetX = firstCharTemplate.Width;

                for (int i = 1; i < text.Length; i++)
                {
                    var nextCharTemplate = _fontLibrary.GetCharTemplate(text[i]);
                    if (nextCharTemplate == null)
                    {
                        sequenceMatch = false;
                        break;
                    }

                    // 在预期的位置附近划定一个小范围进行搜索
                    var searchRoi = new Rect(
                        currentPos.X + searchOffsetX, 
                        currentPos.Y - 5, 
                        nextCharTemplate.Width + 10, 
                        nextCharTemplate.Height + 10);

                    // 保证ROI不越界
                    searchRoi = searchRoi.Intersect(new Rect(0, 0, binaryImage.Width, binaryImage.Height));
                    if (searchRoi.Width <= 0 || searchRoi.Height <= 0) 
                    { 
                        sequenceMatch = false; 
                        break; 
                    }

                    using var roiMat = new Mat(binaryImage, searchRoi);
                    using var nextResult = new Mat();
                    Cv2.MatchTemplate(roiMat, nextCharTemplate, nextResult, TemplateMatchModes.CCoeffNormed);
                    Cv2.MinMaxLoc(nextResult, out _, out double nextMaxVal, out _, out Point nextMaxLoc);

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
                    // 整个字符串都匹配成功！
                    return TemplateMatchResult.Found(maxLoc, text, maxVal);
                }

                // 如果序列不匹配，把当前找到的最大值位置涂黑，继续找下一个最大值
                Cv2.FloodFill(result, maxLoc, new Scalar(0), out _, new Scalar(0.01), new Scalar(0.01));
            }
            else
            {
                break; // 没有更多高于阈值的位置了
            }
        }

        return TemplateMatchResult.NotFound;
    }
}

/// <summary>
/// TDD演示：简单的字体库实现
/// 支持从JSON文件加载字符模板
/// </summary>
public class JsonFontLibrary : IFontLibrary
{
    private readonly Dictionary<char, Mat> _fontLibrary = new();

    public Mat GetCharTemplate(char character)
    {
        return _fontLibrary.TryGetValue(character, out var template) ? template : null;
    }

    public bool LoadFont(string fontPath)
    {
        try
        {
            if (!File.Exists(fontPath)) return false;

            string json = File.ReadAllText(fontPath);
            var rawLibrary = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<char, byte[]>>(json);

            _fontLibrary.Clear();
            if (rawLibrary != null)
            {
                foreach (var item in rawLibrary)
                {
                    // 将byte[]解码回Mat对象
                    _fontLibrary[item.Key] = Cv2.ImDecode(item.Value, ImreadModes.Grayscale);
                }
            }
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public void Dispose()
    {
        foreach (var mat in _fontLibrary.Values)
        {
            mat?.Dispose();
        }
        _fontLibrary.Clear();
    }
}