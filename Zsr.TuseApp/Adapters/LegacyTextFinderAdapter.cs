using OpenCvSharp;
using Zsr.TuseApp.Factories;
using Zsr.TuseApp.Interfaces;

namespace Zsr.TuseApp.Adapters
{
    /// <summary>
    /// 兼容性适配器
    /// 为现有代码提供原有的TextFinder接口，内部使用新的模块化架构
    /// </summary>
    public class LegacyTextFinderAdapter
    {
        private ITextFinder? _modularTextFinder;
        private string? _loadedFontPath;

        /// <summary>
        /// 加载字体库（兼容原有接口）
        /// </summary>
        /// <param name="fontPath">字体库文件路径</param>
        /// <returns>是否加载成功</returns>
        public bool LoadFont(string fontPath)
        {
            try
            {
                _modularTextFinder = TextFinderFactory.CreateDefault(fontPath);
                if (_modularTextFinder != null)
                {
                    _loadedFontPath = fontPath;
                    return true;
                }
                return false;
            }
            catch
            {
                _modularTextFinder = null;
                _loadedFontPath = null;
                return false;
            }
        }

        /// <summary>
        /// 查找文本（兼容原有接口）
        /// </summary>
        /// <param name="region">搜索区域</param>
        /// <param name="textToFind">要查找的文本</param>
        /// <param name="colorFormat">颜色格式</param>
        /// <param name="similarity">相似度</param>
        /// <returns>找到的位置，未找到返回(-1,-1)</returns>
        public OpenCvSharp.Point FindStr(Rect region, string textToFind, string colorFormat, double similarity)
        {
            if (_modularTextFinder == null)
            {
                return new OpenCvSharp.Point(-1, -1);
            }

            var result = _modularTextFinder.FindText(region, textToFind, colorFormat, similarity);
            return result.IsFound ? result.Position : new OpenCvSharp.Point(-1, -1);
        }

        /// <summary>
        /// 检查字体库是否已加载
        /// </summary>
        public bool IsLoaded => _modularTextFinder != null;

        /// <summary>
        /// 获取已加载的字体路径
        /// </summary>
        public string? LoadedFontPath => _loadedFontPath;
    }
}