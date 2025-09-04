using OpenCvSharp;

namespace Zsr.Tuse.Services.Helpers;

/// <summary>
/// Mat和byte[]之间的转换辅助类
/// </summary>
public static class ImageConverter
{
    /// <summary>
    /// 将byte[]转换为Mat
    /// </summary>
    /// <param name="imageData">图像字节数组</param>
    /// <returns>Mat对象</returns>
    public static Mat ByteArrayToMat(byte[] imageData)
    {
        return Cv2.ImDecode(imageData, ImreadModes.Color);
    }

    /// <summary>
    /// 将Mat转换为byte[]
    /// </summary>
    /// <param name="mat">Mat对象</param>
    /// <param name="extension">图像格式扩展名（如.png, .jpg）</param>
    /// <returns>图像字节数组</returns>
    public static byte[] MatToByteArray(Mat mat, string extension = ".png")
    {
        return mat.ToBytes(extension);
    }

    /// <summary>
    /// 将字库字典从byte[]转换为Mat
    /// </summary>
    /// <param name="fontData">byte[]格式的字库数据</param>
    /// <returns>Mat格式的字库数据</returns>
    public static Dictionary<char, Mat> ConvertFontDictionary(Dictionary<char, byte[]> fontData)
    {
        var result = new Dictionary<char, Mat>();
        foreach (var kvp in fontData)
        {
            result[kvp.Key] = ByteArrayToMat(kvp.Value);
        }
        return result;
    }

    /// <summary>
    /// 将字库字典从Mat转换为byte[]
    /// </summary>
    /// <param name="fontData">Mat格式的字库数据</param>
    /// <returns>byte[]格式的字库数据</returns>
    public static Dictionary<char, byte[]> ConvertFontDictionary(Dictionary<char, Mat> fontData)
    {
        var result = new Dictionary<char, byte[]>();
        foreach (var kvp in fontData)
        {
            result[kvp.Key] = MatToByteArray(kvp.Value);
        }
        return result;
    }
}