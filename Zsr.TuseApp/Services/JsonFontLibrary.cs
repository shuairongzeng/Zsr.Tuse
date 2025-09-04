using OpenCvSharp;
using Newtonsoft.Json;
using Zsr.TuseApp.Interfaces;

namespace Zsr.TuseApp.Services
{
    /// <summary>
    /// 基于JSON文件的字体库服务实现
    /// 支持从JSON文件加载字符模板，与FontBuilder生成的格式兼容
    /// </summary>
    public class JsonFontLibrary : IFontLibrary
    {
        private readonly Dictionary<char, Mat> _fontLibrary = new();
        private bool _isDisposed = false;

        public bool IsLoaded => _fontLibrary.Count > 0;

        public Mat GetCharTemplate(char character)
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(nameof(JsonFontLibrary));
            }

            return _fontLibrary.TryGetValue(character, out var template) ? template : null;
        }

        public bool LoadFont(string fontPath)
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(nameof(JsonFontLibrary));
            }

            try
            {
                if (!File.Exists(fontPath)) return false;

                string json = File.ReadAllText(fontPath);
                var rawLibrary = JsonConvert.DeserializeObject<Dictionary<char, byte[]>>(json);

                // 清理之前的模板
                ClearTemplates();

                if (rawLibrary != null)
                {
                    foreach (var item in rawLibrary)
                    {
                        // 将byte[]解码回Mat对象
                        var template = Cv2.ImDecode(item.Value, ImreadModes.Grayscale);
                        if (template != null)
                        {
                            _fontLibrary[item.Key] = template;
                        }
                    }
                }
                return true;
            }
            catch (Exception)
            {
                // 加载失败时清理已加载的模板
                ClearTemplates();
                return false;
            }
        }

        private void ClearTemplates()
        {
            foreach (var mat in _fontLibrary.Values)
            {
                mat?.Dispose();
            }
            _fontLibrary.Clear();
        }

        public void Dispose()
        {
            if (!_isDisposed)
            {
                ClearTemplates();
                _isDisposed = true;
            }
        }
    }
}