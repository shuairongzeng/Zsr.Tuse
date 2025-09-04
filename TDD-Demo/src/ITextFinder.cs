using OpenCvSharp;

namespace Zsr.Tuse.TDD.Tests;

/// <summary>
/// TDD演示：第1轮 - Refactor阶段
/// 提取接口，为依赖注入和测试Mock做准备
/// </summary>
public interface ITextFinder
{
    /// <summary>
    /// 在指定区域查找文本
    /// </summary>
    /// <param name="region">搜索区域</param>
    /// <param name="textToFind">要查找的文本，支持多选项格式 "A|B|C"</param>
    /// <param name="colorFormat">颜色格式，如 "ffffff-000000"</param>
    /// <param name="similarity">相似度阈值 (0.0-1.0)</param>
    /// <returns>查找结果</returns>
    TextSearchResult FindText(Rect region, string textToFind, string colorFormat, double similarity);
}