using OpenCvSharp;

namespace Zsr.TuseApp.Interfaces
{
    /// <summary>
    /// 字体库接口
    /// 负责管理字符模板的加载和获取
    /// </summary>
    public interface IFontLibrary : IDisposable
    {
        /// <summary>
        /// 获取指定字符的模板
        /// </summary>
        /// <param name="character">要获取模板的字符</param>
        /// <returns>字符模板，如果不存在则返回null</returns>
        Mat GetCharTemplate(char character);

        /// <summary>
        /// 从文件加载字体库
        /// </summary>
        /// <param name="fontPath">字体库文件路径</param>
        /// <returns>加载成功返回true，否则返回false</returns>
        bool LoadFont(string fontPath);

        /// <summary>
        /// 检查字体库是否已加载
        /// </summary>
        bool IsLoaded { get; }
    }
}