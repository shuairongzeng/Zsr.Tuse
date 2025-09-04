using OpenCvSharp;

namespace Zsr.Tuse.Core.Interfaces;

/// <summary>
/// 自动化API接口
/// </summary>
public interface IAutomationAPI
{
    /// <summary>
    /// 在指定区域查找文字
    /// </summary>
    /// <param name="region">搜索区域</param>
    /// <param name="text">要查找的文字（支持多选项，用"|"分隔）</param>
    /// <param name="colorFormat">颜色格式</param>
    /// <param name="similarity">相似度阈值</param>
    /// <returns>找到的位置，未找到返回(-1, -1)</returns>
    Point FindStr(Rect region, string text, string colorFormat, double similarity);

    /// <summary>
    /// 加载字库
    /// </summary>
    /// <param name="fontPath">字库文件路径</param>
    /// <returns>是否加载成功</returns>
    bool LoadFont(string fontPath);

    /// <summary>
    /// 获取字库字典
    /// </summary>
    /// <returns>字符到图像的映射字典</returns>
    Dictionary<char, Mat> GetFontLibrary();
}