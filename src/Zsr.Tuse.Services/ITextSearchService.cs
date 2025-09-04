using Zsr.Tuse.Services.Models;

namespace Zsr.Tuse.Services;

/// <summary>
/// 文本搜索服务接口
/// </summary>
public interface ITextSearchService : IDisposable
{
    /// <summary>
    /// 是否已加载字库
    /// </summary>
    bool IsFontLoaded { get; }

    /// <summary>
    /// 加载字库文件
    /// </summary>
    /// <param name="fontPath">字库文件路径</param>
    /// <returns>是否成功加载</returns>
    Task<bool> LoadFontAsync(string fontPath);

    /// <summary>
    /// 在指定区域查找文本
    /// </summary>
    /// <param name="x">区域起始X坐标</param>
    /// <param name="y">区域起始Y坐标</param>
    /// <param name="width">区域宽度</param>
    /// <param name="height">区域高度</param>
    /// <param name="textToFind">要查找的文本（支持用|分隔的多个选项）</param>
    /// <param name="colorFormat">颜色格式</param>
    /// <param name="similarity">相似度阈值 (0.0 - 1.0)</param>
    /// <returns>搜索结果</returns>
    Task<TextSearchResult> FindTextAsync(
        int x, int y, int width, int height,
        string textToFind, string colorFormat, double similarity);
}