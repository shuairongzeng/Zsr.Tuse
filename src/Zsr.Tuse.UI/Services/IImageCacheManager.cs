using System;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace Zsr.Tuse.UI.Services
{
    /// <summary>
    /// 图片缓存管理器接口
    /// </summary>
    public interface IImageCacheManager : IDisposable
    {
        /// <summary>
        /// 异步获取图片，支持缓存和优化
        /// </summary>
        /// <param name="imagePath">图片路径</param>
        /// <param name="maxWidth">最大宽度，用于优化内存使用</param>
        /// <param name="maxHeight">最大高度，用于优化内存使用</param>
        /// <returns>图片对象</returns>
        Task<BitmapSource> GetImageAsync(string imagePath, int maxWidth = 0, int maxHeight = 0);
        
        /// <summary>
        /// 清空所有缓存
        /// </summary>
        void ClearCache();
        
        /// <summary>
        /// 设置缓存大小限制
        /// </summary>
        /// <param name="maxSizeInBytes">最大缓存大小（字节）</param>
        void SetCacheSize(long maxSizeInBytes);
        
        /// <summary>
        /// 获取当前缓存大小限制
        /// </summary>
        /// <returns>缓存大小限制（字节）</returns>
        long GetCacheSize();
        
        /// <summary>
        /// 获取当前缓存的项目数量
        /// </summary>
        /// <returns>缓存项目数量</returns>
        int GetCachedItemCount();
        
        /// <summary>
        /// 获取当前缓存使用的内存大小
        /// </summary>
        /// <returns>缓存内存使用量（字节）</returns>
        long GetCurrentCacheMemoryUsage();
        
        /// <summary>
        /// 缓存状态变化事件
        /// </summary>
        event EventHandler<CacheStatusChangedEventArgs> CacheStatusChanged;
    }
    
    /// <summary>
    /// 缓存状态变化事件参数
    /// </summary>
    public class CacheStatusChangedEventArgs : EventArgs
    {
        /// <summary>
        /// 缓存项目数量
        /// </summary>
        public int ItemCount { get; set; }
        
        /// <summary>
        /// 内存使用量（字节）
        /// </summary>
        public long MemoryUsage { get; set; }
        
        /// <summary>
        /// 缓存大小限制（字节）
        /// </summary>
        public long CacheLimit { get; set; }
        
        /// <summary>
        /// 内存使用率（0-1）
        /// </summary>
        public double MemoryUsageRatio => CacheLimit > 0 ? (double)MemoryUsage / CacheLimit : 0;
        
        /// <summary>
        /// 操作类型
        /// </summary>
        public CacheOperation Operation { get; set; }
        
        /// <summary>
        /// 相关的图片路径
        /// </summary>
        public string ImagePath { get; set; }
    }
    
    /// <summary>
    /// 缓存操作类型
    /// </summary>
    public enum CacheOperation
    {
        /// <summary>
        /// 图片已添加到缓存
        /// </summary>
        ImageAdded,
        
        /// <summary>
        /// 图片已从缓存中移除
        /// </summary>
        ImageRemoved,
        
        /// <summary>
        /// 缓存已清空
        /// </summary>
        CacheCleared,
        
        /// <summary>
        /// 缓存大小限制已更改
        /// </summary>
        CacheLimitChanged,
        
        /// <summary>
        /// 缓存已满，触发清理
        /// </summary>
        CacheEviction
    }
}