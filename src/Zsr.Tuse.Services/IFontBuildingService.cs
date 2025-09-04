namespace Zsr.Tuse.Services;

/// <summary>
/// 字库构建服务接口
/// </summary>
public interface IFontBuildingService : IDisposable
{
    /// <summary>
    /// 从图片文件构建字库
    /// </summary>
    /// <param name="imagePath">字库图片文件路径</param>
    /// <param name="charSet">字符集字符串</param>
    /// <param name="savePath">输出字库文件路径</param>
    /// <returns>是否构建成功</returns>
    Task<bool> BuildFontFromImageAsync(string imagePath, string charSet, string savePath);

    /// <summary>
    /// 验证字库图像是否有效
    /// </summary>
    /// <param name="imagePath">图像路径</param>
    /// <returns>是否有效</returns>
    Task<bool> ValidateFontImageAsync(string imagePath);

    /// <summary>
    /// 获取图像中检测到的字符数量
    /// </summary>
    /// <param name="imagePath">图像路径</param>
    /// <returns>字符数量</returns>
    Task<int> GetCharacterCountAsync(string imagePath);
}