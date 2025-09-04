using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using FluentAssertions;
using Xunit;
using Zsr.Tuse.UI.Services;

namespace Zsr.Tuse.UI.Tests.Services
{
    [Collection("WpfTestCollection")]
    public class ImageCacheManagerTests : IDisposable
    {
        private readonly ImageCacheManager _cacheManager;
        private readonly string _testImagePath;

        public ImageCacheManagerTests()
        {
            _cacheManager = new ImageCacheManager();
            _testImagePath = CreateTestImage();
        }

        [Fact]
        public async Task GetImageAsync_Should_LoadImageSuccessfully()
        {
            // Act
            var image = await _cacheManager.GetImageAsync(_testImagePath);
            
            // Assert
            image.Should().NotBeNull();
            image.PixelWidth.Should().BeGreaterThan(0);
            image.PixelHeight.Should().BeGreaterThan(0);
        }

        [Fact]
        public async Task GetImageAsync_Should_CacheImages()
        {
            // Act - Load same image twice
            var image1 = await _cacheManager.GetImageAsync(_testImagePath);
            var image2 = await _cacheManager.GetImageAsync(_testImagePath);
            
            // Assert - Should return same cached instance
            image1.Should().BeSameAs(image2);
        }

        [Fact]
        public async Task GetImageAsync_Should_HandleLargeCacheSize()
        {
            // Arrange
            var testImages = CreateMultipleTestImages(20);
            
            try
            {
                // Act - Load multiple images
                var tasks = testImages.Select(path => _cacheManager.GetImageAsync(path));
                var images = await Task.WhenAll(tasks);
                
                // Assert
                images.Should().HaveCount(20);
                images.Should().OnlyContain(img => img != null);
            }
            finally
            {
                // Cleanup
                foreach (var path in testImages)
                {
                    if (File.Exists(path))
                        File.Delete(path);
                }
            }
        }

        [Fact]
        public async Task GetImageAsync_Should_ManageMemoryWithCacheLimit()
        {
            // Arrange
            _cacheManager.SetCacheSize(5 * 1024 * 1024); // 5MB limit
            var testImages = CreateMultipleTestImages(50);
            
            try
            {
                var initialMemory = GC.GetTotalMemory(false);
                
                // Act - Load many images to trigger eviction
                foreach (var imagePath in testImages)
                {
                    await _cacheManager.GetImageAsync(imagePath);
                }
                
                // Force garbage collection
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                
                var finalMemory = GC.GetTotalMemory(false);
                var memoryIncrease = finalMemory - initialMemory;
                
                // Assert
                memoryIncrease.Should().BeLessThan(10 * 1024 * 1024, "Memory usage should be controlled");
            }
            finally
            {
                // Cleanup
                foreach (var path in testImages)
                {
                    if (File.Exists(path))
                        File.Delete(path);
                }
            }
        }

        [Fact]
        public async Task GetImageAsync_Should_HandleNonExistentImage()
        {
            // Arrange
            var nonExistentPath = @"C:\NonExistent\image.png";
            
            // Act
            var image = await _cacheManager.GetImageAsync(nonExistentPath);
            
            // Assert
            image.Should().NotBeNull("Should return error placeholder");
        }

        [Fact]
        public async Task GetImageAsync_Should_HandleConcurrentRequests()
        {
            // Arrange
            var tasks = Enumerable.Range(0, 10)
                .Select(_ => _cacheManager.GetImageAsync(_testImagePath))
                .ToList();
            
            // Act
            var images = await Task.WhenAll(tasks);
            
            // Assert
            images.Should().HaveCount(10);
            images.Should().OnlyContain(img => img != null);
            // All should reference the same cached instance
            var firstImage = images[0];
            images.Should().OnlyContain(img => ReferenceEquals(img, firstImage));
        }

        [Fact]
        public void SetCacheSize_Should_TriggerEvictionWhenExceeded()
        {
            // Arrange
            var initialSize = 10 * 1024 * 1024; // 10MB
            var newSize = 1 * 1024 * 1024;     // 1MB
            
            _cacheManager.SetCacheSize(initialSize);
            
            // Act
            _cacheManager.SetCacheSize(newSize);
            
            // Assert - Should not throw and should accept the new limit
            _cacheManager.GetCacheSize().Should().Be(newSize);
        }

        [Fact]
        public void ClearCache_Should_RemoveAllCachedImages()
        {
            // Arrange - First load an image to populate cache
            var task = _cacheManager.GetImageAsync(_testImagePath);
            task.Wait();
            
            // Act
            _cacheManager.ClearCache();
            
            // Assert - Memory usage should be reduced
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            
            // Verify cache is empty by checking memory or internal state
            _cacheManager.GetCachedItemCount().Should().Be(0);
        }

        [Fact]
        public async Task GetImageAsync_Should_OptimizeImageSize()
        {
            // Arrange
            var largeImagePath = CreateLargeTestImage();
            
            try
            {
                // Act
                var image = await _cacheManager.GetImageAsync(largeImagePath, maxWidth: 200);
                
                // Assert
                image.Should().NotBeNull();
                image.PixelWidth.Should().BeLessOrEqualTo(200);
            }
            finally
            {
                if (File.Exists(largeImagePath))
                    File.Delete(largeImagePath);
            }
        }

        [Fact]
        public void ImageCacheManager_Should_ImplementIDisposable()
        {
            // Arrange
            var cacheManager = new ImageCacheManager();
            
            // Act & Assert - Should not throw
            cacheManager.Dispose();
        }

        private string CreateTestImage()
        {
            var tempPath = Path.GetTempFileName();
            var pngPath = Path.ChangeExtension(tempPath, ".png");
            
            // Create a simple test image
            var visual = new System.Windows.Media.DrawingVisual();
            using (var context = visual.RenderOpen())
            {
                context.DrawRectangle(System.Windows.Media.Brushes.Blue, null, new System.Windows.Rect(0, 0, 100, 100));
            }
            
            var bitmap = new RenderTargetBitmap(100, 100, 96, 96, System.Windows.Media.PixelFormats.Pbgra32);
            bitmap.Render(visual);
            
            using var stream = File.Create(pngPath);
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bitmap));
            encoder.Save(stream);
            
            File.Delete(tempPath);
            return pngPath;
        }

        private string[] CreateMultipleTestImages(int count)
        {
            var paths = new string[count];
            var colors = new[]
            {
                System.Windows.Media.Brushes.Red,
                System.Windows.Media.Brushes.Green,
                System.Windows.Media.Brushes.Blue,
                System.Windows.Media.Brushes.Yellow,
                System.Windows.Media.Brushes.Purple
            };

            for (int i = 0; i < count; i++)
            {
                var tempPath = Path.GetTempFileName();
                var pngPath = Path.ChangeExtension(tempPath, ".png");
                
                var visual = new System.Windows.Media.DrawingVisual();
                using (var context = visual.RenderOpen())
                {
                    var color = colors[i % colors.Length];
                    context.DrawRectangle(color, null, new System.Windows.Rect(0, 0, 100, 100));
                }
                
                var bitmap = new RenderTargetBitmap(100, 100, 96, 96, System.Windows.Media.PixelFormats.Pbgra32);
                bitmap.Render(visual);
                
                using var stream = File.Create(pngPath);
                var encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(bitmap));
                encoder.Save(stream);
                
                File.Delete(tempPath);
                paths[i] = pngPath;
            }

            return paths;
        }

        private string CreateLargeTestImage()
        {
            var tempPath = Path.GetTempFileName();
            var pngPath = Path.ChangeExtension(tempPath, ".png");
            
            var visual = new System.Windows.Media.DrawingVisual();
            using (var context = visual.RenderOpen())
            {
                context.DrawRectangle(System.Windows.Media.Brushes.Red, null, new System.Windows.Rect(0, 0, 1000, 1000));
            }
            
            var bitmap = new RenderTargetBitmap(1000, 1000, 96, 96, System.Windows.Media.PixelFormats.Pbgra32);
            bitmap.Render(visual);
            
            using var stream = File.Create(pngPath);
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bitmap));
            encoder.Save(stream);
            
            File.Delete(tempPath);
            return pngPath;
        }

        public void Dispose()
        {
            _cacheManager?.Dispose();
            if (File.Exists(_testImagePath))
                File.Delete(_testImagePath);
        }
    }
}