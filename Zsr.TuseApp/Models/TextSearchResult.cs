using OpenCvSharp;

namespace Zsr.TuseApp.Models
{
    /// <summary>
    /// 文本搜索结果
    /// 包含搜索是否成功、位置、匹配文本和置信度信息
    /// </summary>
    public class TextSearchResult
    {
        /// <summary>
        /// 是否找到文本
        /// </summary>
        public bool IsFound { get; init; }

        /// <summary>
        /// 找到文本的位置
        /// </summary>
        public OpenCvSharp.Point Position { get; init; }

        /// <summary>
        /// 匹配到的文本
        /// </summary>
        public string MatchedText { get; init; } = string.Empty;

        /// <summary>
        /// 匹配置信度 (0.0-1.0)
        /// </summary>
        public double Confidence { get; init; }

        /// <summary>
        /// 创建"未找到"的结果
        /// </summary>
        public static TextSearchResult NotFound => new() 
        { 
            IsFound = false, 
            Position = new OpenCvSharp.Point(-1, -1),
            Confidence = 0.0
        };

        /// <summary>
        /// 创建"找到"的结果
        /// </summary>
        /// <param name="position">找到的位置</param>
        /// <param name="matchedText">匹配的文本</param>
        /// <param name="confidence">置信度</param>
        /// <returns>搜索结果</returns>
        public static TextSearchResult Found(OpenCvSharp.Point position, string matchedText, double confidence) => new()
        {
            IsFound = true,
            Position = position,
            MatchedText = matchedText,
            Confidence = confidence
        };
    }
}