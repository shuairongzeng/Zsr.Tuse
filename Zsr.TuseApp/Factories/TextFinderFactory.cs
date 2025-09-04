using Zsr.TuseApp.Interfaces;
using Zsr.TuseApp.Services;

namespace Zsr.TuseApp.Factories
{
    /// <summary>
    /// TextFinder工厂类
    /// 简化创建过程，提供默认实现组合
    /// </summary>
    public static class TextFinderFactory
    {
        /// <summary>
        /// 创建默认的文本查找器实例
        /// 使用Windows屏幕截图、颜色处理和OpenCV模板匹配
        /// </summary>
        /// <param name="fontPath">字体库文件路径</param>
        /// <returns>配置好的文本查找器，如果字体库加载失败则返回null</returns>
        public static ITextFinder CreateDefault(string fontPath)
        {
            // 创建字体库并加载
            var fontLibrary = new JsonFontLibrary();
            if (!fontLibrary.LoadFont(fontPath))
            {
                fontLibrary.Dispose();
                return null;
            }

            // 创建服务实例
            var screenCapture = new WindowsScreenCapture();
            var imageProcessor = new ColorBasedImageProcessor();
            var templateMatching = new OpenCvTemplateMatchingService(fontLibrary);

            return new ModularTextFinder(screenCapture, imageProcessor, templateMatching);
        }

        /// <summary>
        /// 创建自定义的文本查找器实例
        /// </summary>
        /// <param name="screenCapture">屏幕截图服务</param>
        /// <param name="imageProcessor">图像处理服务</param>
        /// <param name="templateMatching">模板匹配服务</param>
        /// <returns>配置好的文本查找器</returns>
        public static ITextFinder CreateCustom(
            IScreenCapture screenCapture,
            IImageProcessor imageProcessor,
            ITemplateMatching templateMatching)
        {
            return new ModularTextFinder(screenCapture, imageProcessor, templateMatching);
        }
    }
}