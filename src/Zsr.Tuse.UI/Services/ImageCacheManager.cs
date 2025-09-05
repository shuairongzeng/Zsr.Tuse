using System;
using System.Collections.Concurrent;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using System.Diagnostics;
using System.Linq;
using System.Threading;

namespace Zsr.Tuse.UI.Services;

/// <summary>
/// 图像缓存管理器接口
/// </summary>
public interface IImageCacheManager
{
    Task<BitmapImage> GetImageAsync(string imagePath);
    Task<BitmapImage> GetImageAsync(string imagePath, int maxWidth);
    Task<BitmapImage> GetImageAsync(string imagePath, int maxWidth, int maxHeight);
    void ClearCache();
    void SetCachePolicy(TimeSpan slidingExpiration, long maxCacheSize);
    CacheStatistics GetCacheStatistics();
}

/// <summary>
/// 简化的图像缓存管理器
/// </summary>
public class ImageCacheManager : IImageCacheManager, IDisposable
{
    private readonly ConcurrentDictionary<string, BitmapImage> _imageCache;
    private readonly ConcurrentDictionary<string, SemaphoreSlim> _loadingSemaphores;
    private long _maxCacheSize;
    private long _currentCacheSize;
    private readonly object _cacheSizeLock = new object();

    // 性能统计
    private long _cacheHits;
    private long _cacheMisses;
    private long _totalRequests;

    public ImageCacheManager()
    {
        _imageCache = new ConcurrentDictionary<string, BitmapImage>();
        _loadingSemaphores = new ConcurrentDictionary<string, SemaphoreSlim>();
        _maxCacheSize = 200 * 1024 * 1024; // 200MB 默认最大缓存
    }

    public async Task<BitmapImage> GetImageAsync(string imagePath)
    {
        if (string.IsNullOrEmpty(imagePath) || !File.Exists(imagePath))
            return null;

        Interlocked.Increment(ref _totalRequests);
        
        var cacheKey = GetCacheKey(imagePath);
        
        // 检查缓存
        if (_imageCache.TryGetValue(cacheKey, out var cachedImage))
        {
            Interlocked.Increment(ref _cacheHits);
            return cachedImage;
        }

        Interlocked.Increment(ref _cacheMisses);

        // 防止重复加载同一图片
        var semaphore = _loadingSemaphores.GetOrAdd(cacheKey, _ => new SemaphoreSlim(1, 1));
        
        await semaphore.WaitAsync();
        
        try
        {
            // 再次检查缓存（可能在等待期间已加载）
            if (_imageCache.TryGetValue(cacheKey, out var existingImage))
            {
                return existingImage;
            }

            var image = await LoadImageAsync(imagePath);
            
            if (image != null)
            {
                var imageSize = EstimateImageMemorySize(image);
                
                // 检查缓存空间
                EnsureCacheSpace(imageSize);
                
                // 添加到缓存
                _imageCache[cacheKey] = image;
                
                lock (_cacheSizeLock)
                {
                    _currentCacheSize += imageSize;
                }
            }
            
            return image;
        }
        finally
        {
            semaphore.Release();
            
            // 如果没有其他线程在等待，移除信号量
            if (semaphore.CurrentCount == 1)
            {
                _loadingSemaphores.TryRemove(cacheKey, out _);
                semaphore.Dispose();
            }
        }
    }

    public async Task<BitmapImage> GetImageAsync(string imagePath, int maxWidth)
    {
        return await GetImageAsync(imagePath, maxWidth, 0);
    }

    public async Task<BitmapImage> GetImageAsync(string imagePath, int maxWidth, int maxHeight)
    {
        if (string.IsNullOrEmpty(imagePath) || !File.Exists(imagePath))
            return null;

        var cacheKey = GetCacheKey(imagePath, maxWidth, maxHeight);
        
        Interlocked.Increment(ref _totalRequests);
        
        // 检查缓存
        if (_imageCache.TryGetValue(cacheKey, out var cachedImage))
        {
            Interlocked.Increment(ref _cacheHits);
            return cachedImage;
        }

        Interlocked.Increment(ref _cacheMisses);

        var semaphore = _loadingSemaphores.GetOrAdd(cacheKey, _ => new SemaphoreSlim(1, 1));
        
        await semaphore.WaitAsync();
        
        try
        {
            if (_imageCache.TryGetValue(cacheKey, out var existingImage))
            {
                return existingImage;
            }

            var image = await LoadImageAsync(imagePath, maxWidth, maxHeight);
            
            if (image != null)
            {
                var imageSize = EstimateImageMemorySize(image);
                EnsureCacheSpace(imageSize);
                
                _imageCache[cacheKey] = image;
                
                lock (_cacheSizeLock)
                {
                    _currentCacheSize += imageSize;
                }
            }
            
            return image;
        }
        finally
        {
            semaphore.Release();
            
            if (semaphore.CurrentCount == 1)
            {
                _loadingSemaphores.TryRemove(cacheKey, out _);
                semaphore.Dispose();
            }
        }
    }

    public void ClearCache()
    {
        _imageCache.Clear();
        
        lock (_cacheSizeLock)
        {
            _currentCacheSize = 0;
        }
        
        // 清理加载信号量
        foreach (var semaphore in _loadingSemaphores.Values)
        {
            semaphore.Dispose();
        }
        _loadingSemaphores.Clear();
        
        // 重置统计
        Interlocked.Exchange(ref _cacheHits, 0);
        Interlocked.Exchange(ref _cacheMisses, 0);
        Interlocked.Exchange(ref _totalRequests, 0);
    }

    public void SetCachePolicy(TimeSpan slidingExpiration, long maxCacheSize)
    {
        _maxCacheSize = maxCacheSize;
    }

    /// <summary>
    /// 设置缓存大小
    /// </summary>
    public void SetCacheSize(long maxCacheSize)
    {
        _maxCacheSize = maxCacheSize;
        
        // 如果当前缓存超过新的限制，触发清理
        if (_currentCacheSize > maxCacheSize)
        {
            EnsureCacheSpace(0);
        }
    }

    /// <summary>
    /// 获取当前缓存大小限制
    /// </summary>
    public long GetCacheSize()
    {
        return _maxCacheSize;
    }

    /// <summary>
    /// 获取当前缓存的项目数量
    /// </summary>
    public int GetCachedItemCount()
    {
        return _imageCache.Count;
    }

    public CacheStatistics GetCacheStatistics()
    {
        return new CacheStatistics
        {
            CacheHits = _cacheHits,
            CacheMisses = _cacheMisses,
            TotalRequests = _totalRequests,
            HitRatio = _totalRequests > 0 ? (double)_cacheHits / _totalRequests : 0,
            CurrentCacheSize = _currentCacheSize,
            MaxCacheSize = _maxCacheSize,
            CacheUtilization = _maxCacheSize > 0 ? (double)_currentCacheSize / _maxCacheSize : 0
        };
    }

    private async Task<BitmapImage> LoadImageAsync(string imagePath)
    {
        return await Task.Run(() =>
        {
            try
            {
                var image = new BitmapImage();
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.UriSource = new Uri(imagePath, UriKind.Absolute);
                image.EndInit();
                image.Freeze();
                
                return image;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to load image {imagePath}: {ex.Message}");
                return null;
            }
        });
    }

    private async Task<BitmapImage> LoadImageAsync(string imagePath, int maxWidth, int maxHeight)
    {
        return await Task.Run(() =>
        {
            try
            {
                var image = new BitmapImage();
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                
                if (maxWidth > 0)
                    image.DecodePixelWidth = maxWidth;
                if (maxHeight > 0)
                    image.DecodePixelHeight = maxHeight;
                
                image.UriSource = new Uri(imagePath, UriKind.Absolute);
                image.EndInit();
                image.Freeze();
                
                return image;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to load resized image {imagePath}: {ex.Message}");
                return null;
            }
        });
    }

    private void EnsureCacheSpace(long requiredSize)
    {
        lock (_cacheSizeLock)
        {
            while (_currentCacheSize + requiredSize > _maxCacheSize && _imageCache.Count > 0)
            {
                // 简单的清理策略：删除第一个元素
                var firstKey = _imageCache.Keys.FirstOrDefault();
                if (firstKey != null && _imageCache.TryRemove(firstKey, out var removedImage))
                {
                    var removedSize = EstimateImageMemorySize(removedImage);
                    _currentCacheSize -= removedSize;
                }
                else
                {
                    break;
                }
            }
        }
    }

    private long EstimateImageMemorySize(BitmapImage image)
    {
        if (image == null) return 0;
        
        var bytesPerPixel = image.Format.BitsPerPixel / 8;
        return (long)image.PixelWidth * image.PixelHeight * Math.Max(bytesPerPixel, 4);
    }

    private string GetCacheKey(string imagePath)
    {
        var fileInfo = new FileInfo(imagePath);
        return $"{imagePath}|{fileInfo.LastWriteTime:yyyyMMddHHmmss}";
    }

    private string GetCacheKey(string imagePath, int maxWidth, int maxHeight)
    {
        var fileInfo = new FileInfo(imagePath);
        return $"{imagePath}|{fileInfo.LastWriteTime:yyyyMMddHHmmss}|{maxWidth}x{maxHeight}";
    }

    public void Dispose()
    {
        ClearCache();
    }
}

/// <summary>
/// 缓存统计信息
/// </summary>
public class CacheStatistics
{
    public long CacheHits { get; set; }
    public long CacheMisses { get; set; }
    public long TotalRequests { get; set; }
    public double HitRatio { get; set; }
    public long CurrentCacheSize { get; set; }
    public long MaxCacheSize { get; set; }
    public double CacheUtilization { get; set; }
    
    public string FormattedHitRatio => $"{HitRatio:P1}";
    public string FormattedCurrentCacheSize => $"{CurrentCacheSize / (1024 * 1024):F1} MB";
    public string FormattedMaxCacheSize => $"{MaxCacheSize / (1024 * 1024):F1} MB";
    public string FormattedCacheUtilization => $"{CacheUtilization:P1}";
}