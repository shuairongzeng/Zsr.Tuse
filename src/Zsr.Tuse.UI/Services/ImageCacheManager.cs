using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace Zsr.Tuse.UI.Services
{
    /// <summary>
    /// 图片缓存管理器实现，支持内存管理和异步加载
    /// </summary>
    public class ImageCacheManager : IImageCacheManager
    {
        #region 私有字段
        
        private readonly ConcurrentDictionary<string, WeakReference<BitmapSource>> _cache = 
            new ConcurrentDictionary<string, WeakReference<BitmapSource>>();
        
        private readonly ConcurrentDictionary<string, long> _cacheSizes = 
            new ConcurrentDictionary<string, long>();
        
        private readonly ConcurrentDictionary<string, Task<BitmapSource>> _loadingTasks = 
            new ConcurrentDictionary<string, Task<BitmapSource>>();
        
        private readonly Timer _cleanupTimer;
        private readonly SemaphoreSlim _loadingSemaphore;
        
        private long _maxCacheSize = 100 * 1024 * 1024; // 100MB 默认限制
        private long _currentCacheSize = 0;
        private readonly object _cacheLock = new object();
        
        #endregion
        
        #region 事件
        
        public event EventHandler<CacheStatusChangedEventArgs> CacheStatusChanged;
        
        #endregion
        
        #region 构造函数
        
        public ImageCacheManager()
        {
            // 限制并发加载数量以避免过多线程
            _loadingSemaphore = new SemaphoreSlim(Environment.ProcessorCount * 2);
            
            // 每30秒清理一次过期的弱引用
            _cleanupTimer = new Timer(CleanupExpiredReferences, null, 
                TimeSpan.FromSeconds(30), TimeSpan.FromSeconds(30));
        }
        
        #endregion
        
        #region IImageCacheManager 实现
        
        public async Task<BitmapSource> GetImageAsync(string imagePath, int maxWidth = 0, int maxHeight = 0)
        {
            if (string.IsNullOrEmpty(imagePath))
                return CreateErrorPlaceholder();
            
            var cacheKey = CreateCacheKey(imagePath, maxWidth, maxHeight);
            
            // 检查缓存
            if (_cache.TryGetValue(cacheKey, out var weakRef) && 
                weakRef.TryGetTarget(out var cachedImage))
            {
                return cachedImage;
            }
            
            // 检查是否正在加载
            if (_loadingTasks.TryGetValue(cacheKey, out var existingTask))
            {
                return await existingTask;
            }
            
            // 创建新的加载任务
            var loadingTask = LoadImageFromDiskAsync(imagePath, maxWidth, maxHeight, cacheKey);
            _loadingTasks.TryAdd(cacheKey, loadingTask);
            
            try
            {
                var image = await loadingTask;
                return image;
            }
            finally
            {
                _loadingTasks.TryRemove(cacheKey, out _);
            }
        }
        
        public void ClearCache()
        {
            lock (_cacheLock)
            {
                var oldItemCount = _cache.Count;
                var oldMemoryUsage = _currentCacheSize;
                
                _cache.Clear();
                _cacheSizes.Clear();
                Interlocked.Exchange(ref _currentCacheSize, 0);
                
                OnCacheStatusChanged(new CacheStatusChangedEventArgs
                {
                    Operation = CacheOperation.CacheCleared,
                    ItemCount = 0,
                    MemoryUsage = 0,
                    CacheLimit = _maxCacheSize
                });
            }
            
            // 强制垃圾回收
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
        }
        
        public void SetCacheSize(long maxSizeInBytes)
        {
            if (maxSizeInBytes <= 0)
                throw new ArgumentException("Cache size must be positive", nameof(maxSizeInBytes));
            
            var oldLimit = _maxCacheSize;
            _maxCacheSize = maxSizeInBytes;
            
            // 如果新限制小于当前使用量，触发清理
            if (_currentCacheSize > _maxCacheSize)
            {
                EvictOldEntries(_currentCacheSize - _maxCacheSize);
            }
            
            OnCacheStatusChanged(new CacheStatusChangedEventArgs
            {
                Operation = CacheOperation.CacheLimitChanged,
                ItemCount = _cache.Count,
                MemoryUsage = _currentCacheSize,
                CacheLimit = _maxCacheSize
            });
        }
        
        public long GetCacheSize()
        {
            return _maxCacheSize;
        }
        
        public int GetCachedItemCount()
        {
            return _cache.Count(kvp => kvp.Value.TryGetTarget(out _));
        }
        
        public long GetCurrentCacheMemoryUsage()
        {
            return _currentCacheSize;
        }
        
        #endregion
        
        #region 私有方法
        
        private async Task<BitmapSource> LoadImageFromDiskAsync(string imagePath, int maxWidth, int maxHeight, string cacheKey)
        {
            await _loadingSemaphore.WaitAsync();
            
            try
            {
                BitmapSource image;
                
                if (!File.Exists(imagePath))
                {
                    image = CreateErrorPlaceholder();
                }
                else
                {
                    image = await Task.Run(() => LoadImageSynchronously(imagePath, maxWidth, maxHeight));
                }
                
                // 估算图像大小并检查缓存限制
                var imageSize = EstimateImageSize(image);
                
                // 如果图像太大，直接返回不缓存
                if (imageSize > _maxCacheSize / 4)
                {
                    Debug.WriteLine($"Image too large for cache: {imagePath} ({imageSize} bytes)");
                    return image;
                }
                
                // 确保有足够的缓存空间
                if (_currentCacheSize + imageSize > _maxCacheSize)
                {
                    EvictOldEntries(imageSize);
                }
                
                // 添加到缓存
                _cache.TryAdd(cacheKey, new WeakReference<BitmapSource>(image));
                _cacheSizes.TryAdd(cacheKey, imageSize);
                Interlocked.Add(ref _currentCacheSize, imageSize);
                
                OnCacheStatusChanged(new CacheStatusChangedEventArgs
                {
                    Operation = CacheOperation.ImageAdded,
                    ItemCount = _cache.Count,
                    MemoryUsage = _currentCacheSize,
                    CacheLimit = _maxCacheSize,
                    ImagePath = imagePath
                });
                
                return image;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to load image {imagePath}: {ex.Message}");
                return CreateErrorPlaceholder();
            }
            finally
            {
                _loadingSemaphore.Release();
            }
        }
        
        private BitmapSource LoadImageSynchronously(string imagePath, int maxWidth, int maxHeight)
        {
            using var stream = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.StreamSource = stream;
            
            // 如果指定了最大尺寸，设置解码尺寸以节省内存
            if (maxWidth > 0)
                bitmap.DecodePixelWidth = maxWidth;
            if (maxHeight > 0)
                bitmap.DecodePixelHeight = maxHeight;
            
            bitmap.EndInit();
            bitmap.Freeze(); // 允许跨线程访问
            
            return bitmap;
        }
        
        private string CreateCacheKey(string imagePath, int maxWidth, int maxHeight)
        {
            if (maxWidth <= 0 && maxHeight <= 0)
                return imagePath;
            
            return $"{imagePath}|{maxWidth}x{maxHeight}";
        }
        
        private long EstimateImageSize(BitmapSource image)
        {
            if (image == null) return 0;
            
            var bytesPerPixel = (image.Format.BitsPerPixel + 7) / 8;
            return image.PixelWidth * image.PixelHeight * bytesPerPixel;
        }
        
        private void EvictOldEntries(long requiredSpace)
        {
            lock (_cacheLock)
            {
                var keysToRemove = new List<string>();
                long spaceFreed = 0;
                
                // 首先移除已经被GC回收的弱引用
                foreach (var kvp in _cache.ToList())
                {
                    if (!kvp.Value.TryGetTarget(out _))
                    {
                        keysToRemove.Add(kvp.Key);
                        if (_cacheSizes.TryRemove(kvp.Key, out var size))
                        {
                            spaceFreed += size;
                        }
                    }
                    
                    if (spaceFreed >= requiredSpace)
                        break;
                }
                
                // 如果还不够，按照LRU策略移除更多项
                // 这里简化实现，实际可以维护访问时间戳
                if (spaceFreed < requiredSpace)
                {
                    var additionalKeysToRemove = _cache.Keys
                        .Except(keysToRemove)
                        .Take((int)Math.Ceiling((requiredSpace - spaceFreed) / 1024.0 / 1024.0)) // 估算需要移除的项数
                        .ToList();
                    
                    foreach (var key in additionalKeysToRemove)
                    {
                        keysToRemove.Add(key);
                        if (_cacheSizes.TryRemove(key, out var size))
                        {
                            spaceFreed += size;
                        }
                        
                        if (spaceFreed >= requiredSpace)
                            break;
                    }
                }
                
                // 移除选中的条目
                foreach (var key in keysToRemove)
                {
                    _cache.TryRemove(key, out _);
                }
                
                Interlocked.Add(ref _currentCacheSize, -spaceFreed);
                
                if (keysToRemove.Count > 0)
                {
                    OnCacheStatusChanged(new CacheStatusChangedEventArgs
                    {
                        Operation = CacheOperation.CacheEviction,
                        ItemCount = _cache.Count,
                        MemoryUsage = _currentCacheSize,
                        CacheLimit = _maxCacheSize
                    });
                }
            }
        }
        
        private void CleanupExpiredReferences(object state)
        {
            var keysToRemove = new List<string>();
            long spaceFreed = 0;
            
            foreach (var kvp in _cache.ToList())
            {
                if (!kvp.Value.TryGetTarget(out _))
                {
                    keysToRemove.Add(kvp.Key);
                    if (_cacheSizes.TryRemove(kvp.Key, out var size))
                    {
                        spaceFreed += size;
                    }
                }
            }
            
            foreach (var key in keysToRemove)
            {
                _cache.TryRemove(key, out _);
            }
            
            if (spaceFreed > 0)
            {
                Interlocked.Add(ref _currentCacheSize, -spaceFreed);
                
                Debug.WriteLine($"Cleaned up {keysToRemove.Count} expired cache entries, freed {spaceFreed} bytes");
            }
        }
        
        private static BitmapSource CreateErrorPlaceholder()
        {
            var visual = new DrawingVisual();
            using (var context = visual.RenderOpen())
            {
                context.DrawRectangle(Brushes.LightGray, new Pen(Brushes.Gray, 1), new System.Windows.Rect(0, 0, 80, 80));
                
                var formattedText = new FormattedText("加载失败", 
                    System.Globalization.CultureInfo.CurrentCulture,
                    System.Windows.FlowDirection.LeftToRight, 
                    new Typeface("Microsoft YaHei UI"), 
                    10, 
                    Brushes.Red,
                    VisualTreeHelper.GetDpi(visual).PixelsPerDip);
                
                context.DrawText(formattedText, new System.Windows.Point(10, 35));
            }
            
            var bitmap = new RenderTargetBitmap(80, 80, 96, 96, PixelFormats.Pbgra32);
            bitmap.Render(visual);
            bitmap.Freeze();
            return bitmap;
        }
        
        private void OnCacheStatusChanged(CacheStatusChangedEventArgs args)
        {
            CacheStatusChanged?.Invoke(this, args);
        }
        
        #endregion
        
        #region IDisposable 实现
        
        private bool _disposed = false;
        
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _cleanupTimer?.Dispose();
                    _loadingSemaphore?.Dispose();
                    ClearCache();
                }
                
                _disposed = true;
            }
        }
        
        ~ImageCacheManager()
        {
            Dispose(false);
        }
        
        #endregion
    }
}