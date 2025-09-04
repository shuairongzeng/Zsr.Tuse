using OpenCvSharp;

namespace Zsr.Tuse.Core.Interfaces;

/// <summary>
/// 匹配引擎接口
/// </summary>
public interface IMatchingEngine
{
    /// <summary>
    /// 在源图像中查找模板
    /// </summary>
    /// <param name="source">源图像</param>
    /// <param name="template">模板图像</param>
    /// <param name="similarity">相似度阈值</param>
    /// <returns>匹配位置，如果未找到则返回(-1, -1)</returns>
    Point FindTemplate(Mat source, Mat template, double similarity);

    /// <summary>
    /// 查找所有匹配项
    /// </summary>
    /// <param name="source">源图像</param>
    /// <param name="template">模板图像</param>
    /// <param name="similarity">相似度阈值</param>
    /// <returns>所有匹配位置的数组</returns>
    Point[] FindAllMatches(Mat source, Mat template, double similarity);

    /// <summary>
    /// 计算匹配分数
    /// </summary>
    /// <param name="source">源图像</param>
    /// <param name="template">模板图像</param>
    /// <returns>匹配分数(0.0-1.0)</returns>
    double CalculateMatchScore(Mat source, Mat template);
}