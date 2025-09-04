using OpenCvSharp;
using Zsr.TuseApp.Models;

namespace Zsr.TuseApp.Interfaces
{
    /// <summary>
    /// 模板匹配接口
    /// 负责在图像中查找特定的文本或图案
    /// </summary>
    public interface ITemplateMatching
    {
        /// <summary>
        /// 在图像中查找指定文本
        /// </summary>
        /// <param name="image">要搜索的图像</param>
        /// <param name="text">要查找的文本</param>
        /// <param name="similarity">相似度阈值 (0.0-1.0)</param>
        /// <returns>模板匹配结果</returns>
        TemplateMatchResult FindText(Mat image, string text, double similarity);
    }
}