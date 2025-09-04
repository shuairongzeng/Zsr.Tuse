using OpenCvSharp;
using Zsr.TuseApp.Interfaces;
using Zsr.TuseApp.Models;

namespace Zsr.TuseApp.Services
{
    /// <summary>
    /// 模块化的文本查找器实现
    /// 基于TDD设计，支持依赖注入和完整的测试覆盖
    /// </summary>
    public class ModularTextFinder : ITextFinder
    {
        private readonly IScreenCapture _screenCapture;
        private readonly IImageProcessor _imageProcessor;
        private readonly ITemplateMatching _templateMatching;

        /// <summary>
        /// 构造函数，支持依赖注入
        /// </summary>
        /// <param name="screenCapture">屏幕截图服务</param>
        /// <param name="imageProcessor">图像处理服务</param>
        /// <param name="templateMatching">模板匹配服务</param>
        public ModularTextFinder(
            IScreenCapture screenCapture, 
            IImageProcessor imageProcessor, 
            ITemplateMatching templateMatching)
        {
            _screenCapture = screenCapture ?? throw new ArgumentNullException(nameof(screenCapture));
            _imageProcessor = imageProcessor ?? throw new ArgumentNullException(nameof(imageProcessor));
            _templateMatching = templateMatching ?? throw new ArgumentNullException(nameof(templateMatching));
        }

        public TextSearchResult FindText(Rect region, string textToFind, string colorFormat, double similarity)
        {
            // 处理无效输入
            if (string.IsNullOrWhiteSpace(textToFind))
            {
                return TextSearchResult.NotFound;
            }

            // 截取屏幕图像
            var screenImage = _screenCapture.CaptureRegion(region);
            if (screenImage == null)
            {
                return TextSearchResult.NotFound;
            }

            try
            {
                // 处理图像（颜色过滤、二值化）
                var processedImage = _imageProcessor.ProcessImage(screenImage, colorFormat);
                if (processedImage == null)
                {
                    return TextSearchResult.NotFound;
                }

                try
                {
                    // 支持多选项文本查找 "A|B|C"
                    var textOptions = textToFind.Split('|');

                    foreach (var option in textOptions)
                    {
                        var trimmedOption = option.Trim();
                        if (string.IsNullOrEmpty(trimmedOption)) continue;

                        var matchResult = _templateMatching.FindText(processedImage, trimmedOption, similarity);
                        if (matchResult.IsFound)
                        {
                            // 转换相对位置为绝对位置
                            var absolutePosition = new OpenCvSharp.Point(
                                matchResult.Position.X + region.X,
                                matchResult.Position.Y + region.Y);

                            return TextSearchResult.Found(absolutePosition, matchResult.MatchedText, matchResult.Confidence);
                        }
                    }
                }
                finally
                {
                    // 清理处理后的图像资源（如果不是原图）
                    if (processedImage != screenImage)
                    {
                        processedImage?.Dispose();
                    }
                }
            }
            finally
            {
                // 清理屏幕图像资源
                screenImage?.Dispose();
            }

            return TextSearchResult.NotFound;
        }
    }
}