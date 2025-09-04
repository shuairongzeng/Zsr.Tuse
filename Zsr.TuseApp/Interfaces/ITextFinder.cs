using OpenCvSharp;
using Zsr.TuseApp.Models;

namespace Zsr.TuseApp.Interfaces
{
    /// <summary>
    /// 文本查找器接口
    /// 基于TDD演示的接口设计，提供统一的文本查找功能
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
}