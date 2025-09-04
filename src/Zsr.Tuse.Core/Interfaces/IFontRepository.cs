namespace Zsr.Tuse.Core.Interfaces;

/// <summary>
/// 字库存储服务接口
/// </summary>
public interface IFontRepository
{
    /// <summary>
    /// 加载字库
    /// </summary>
    /// <param name="fontPath">字库文件路径</param>
    /// <returns>字库字典</returns>
    Task<Dictionary<char, byte[]>> LoadFontAsync(string fontPath);

    /// <summary>
    /// 保存字库
    /// </summary>
    /// <param name="fontPath">保存路径</param>
    /// <param name="fontData">字库字典</param>
    /// <returns>无返回值</returns>
    Task SaveFontAsync(string fontPath, Dictionary<char, byte[]> fontData);

    /// <summary>
    /// 检查字库文件是否存在
    /// </summary>
    /// <param name="fontPath">字库文件路径</param>
    /// <returns>是否存在</returns>
    Task<bool> FontExistsAsync(string fontPath);

    /// <summary>
    /// 从图像构建字库
    /// </summary>
    /// <param name="imagePath">图像文件路径</param>
    /// <param name="characterSet">字符集</param>
    /// <returns>字库字典</returns>
    Task<Dictionary<char, byte[]>> BuildFontFromImageAsync(string imagePath, string characterSet);
}