using OpenCvSharp;
using Zsr.Tuse.Core.Interfaces;

namespace Zsr.Tuse.Infrastructure.ImageProcessing;

/// <summary>
/// 模板匹配引擎实现
/// </summary>
public class MatchingEngine : IMatchingEngine
{
    private const double MinSimilarity = 0.0;
    private const double MaxSimilarity = 1.0;

    /// <summary>
    /// 在源图像中查找模板
    /// </summary>
    /// <param name="source">源图像</param>
    /// <param name="template">模板图像</param>
    /// <param name="similarity">相似度阈值</param>
    /// <returns>匹配位置，如果未找到则返回(-1, -1)</returns>
    public OpenCvSharp.Point FindTemplate(Mat source, Mat template, double similarity)
    {
        ValidateInputs(source, template, similarity);

        if (source.Width < template.Width || source.Height < template.Height)
        {
            return new OpenCvSharp.Point(-1, -1);
        }

        using var result = new Mat();
        Cv2.MatchTemplate(source, template, result, TemplateMatchModes.CCoeffNormed);
        
        Cv2.MinMaxLoc(result, out _, out double maxVal, out _, out OpenCvSharp.Point maxLoc);

        return maxVal >= similarity ? maxLoc : new OpenCvSharp.Point(-1, -1);
    }

    /// <summary>
    /// 查找所有匹配项
    /// </summary>
    /// <param name="source">源图像</param>
    /// <param name="template">模板图像</param>
    /// <param name="similarity">相似度阈值</param>
    /// <returns>所有匹配位置的数组</returns>
    public OpenCvSharp.Point[] FindAllMatches(Mat source, Mat template, double similarity)
    {
        ValidateInputs(source, template, similarity);

        if (source.Width < template.Width || source.Height < template.Height)
        {
            return Array.Empty<OpenCvSharp.Point>();
        }

        using var result = new Mat();
        Cv2.MatchTemplate(source, template, result, TemplateMatchModes.CCoeffNormed);

        var matches = new List<OpenCvSharp.Point>();
        
        // 使用更直接的方法遍历结果
        for (int y = 0; y < result.Height; y++)
        {
            for (int x = 0; x < result.Width; x++)
            {
                float value = result.At<float>(y, x);
                if (value >= similarity)
                {
                    matches.Add(new OpenCvSharp.Point(x, y));
                }
            }
        }

        return matches.ToArray();
    }

    /// <summary>
    /// 计算匹配分数
    /// </summary>
    /// <param name="source">源图像</param>
    /// <param name="template">模板图像</param>
    /// <returns>匹配分数(0.0-1.0)</returns>
    public double CalculateMatchScore(Mat source, Mat template)
    {
        if (source == null) throw new ArgumentNullException(nameof(source));
        if (template == null) throw new ArgumentNullException(nameof(template));

        if (source.Empty() || template.Empty())
        {
            return 0.0;
        }

        if (source.Width < template.Width || source.Height < template.Height)
        {
            return 0.0;
        }

        using var result = new Mat();
        Cv2.MatchTemplate(source, template, result, TemplateMatchModes.CCoeffNormed);
        
        Cv2.MinMaxLoc(result, out _, out double maxVal, out _, out _);

        return Math.Max(0.0, Math.Min(1.0, maxVal));
    }

    private static void ValidateInputs(Mat source, Mat template, double similarity)
    {
        if (source == null) throw new ArgumentNullException(nameof(source));
        if (template == null) throw new ArgumentNullException(nameof(template));
        if (similarity < MinSimilarity || similarity > MaxSimilarity)
            throw new ArgumentOutOfRangeException(nameof(similarity), 
                $"Similarity must be between {MinSimilarity} and {MaxSimilarity}");

        if (source.Empty()) throw new ArgumentException("Source image cannot be empty", nameof(source));
        if (template.Empty()) throw new ArgumentException("Template image cannot be empty", nameof(template));
    }
}