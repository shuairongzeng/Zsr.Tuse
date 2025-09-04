namespace Zsr.Tuse.Services.Models;

/// <summary>
/// 文本搜索结果
/// </summary>
public class TextSearchResult
{
    /// <summary>
    /// 表示未找到的结果
    /// </summary>
    public static TextSearchResult NotFound => new(-1, -1, false, 0.0);

    /// <summary>
    /// X坐标
    /// </summary>
    public int X { get; }

    /// <summary>
    /// Y坐标
    /// </summary>
    public int Y { get; }

    /// <summary>
    /// 是否找到
    /// </summary>
    public bool IsFound { get; }

    /// <summary>
    /// 匹配的相似度得分 (0.0 - 1.0)
    /// </summary>
    public double Confidence { get; }

    /// <summary>
    /// 实际找到的文本（用于多选项搜索）
    /// </summary>
    public string SearchedText { get; }

    public TextSearchResult(int x, int y, bool isFound, double confidence, string searchedText = "")
    {
        X = x;
        Y = y;
        IsFound = isFound;
        Confidence = Math.Max(0.0, Math.Min(1.0, confidence)); // 确保在0-1范围内
        SearchedText = searchedText ?? "";
    }

    public override string ToString()
    {
        if (IsFound)
        {
            return $"Found '{SearchedText}' at ({X}, {Y}) with confidence {Confidence:F2}";
        }
        return "Not found";
    }
}