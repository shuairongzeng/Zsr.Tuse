using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using FluentAssertions;
using Xunit;
using Zsr.Tuse.UI.Controls;
using Zsr.Tuse.UI.Models;

namespace Zsr.Tuse.UI.Tests.Controls
{
    [Collection("WpfTestCollection")]
    public class VirtualizedImageListTests
    {
        [Fact]
        public void VirtualizedImageList_Should_InitializeCorrectly()
        {
            // Arrange & Act
            var control = new VirtualizedImageList();
            
            // Assert
            control.Should().NotBeNull();
            control.ItemsSource.Should().NotBeNull();
            control.ItemsSource.Should().BeEmpty();
        }
        
        [Fact]
        public void VirtualizedImageList_Should_HandleEmptyItemsSource()
        {
            // Arrange
            var control = new VirtualizedImageList();
            control.ItemsSource = new ObservableCollection<ImageItem>();
            
            // Act
            control.Measure(new Size(800, 600));
            var desiredSize = control.DesiredSize;
            
            // Assert
            desiredSize.Should().Be(new Size(0, 0));
        }
        
        [Fact]
        public void VirtualizedImageList_Should_HandleLargeItemCount()
        {
            // Arrange
            var itemCount = 10000;
            var items = Enumerable.Range(0, itemCount)
                .Select(i => new ImageItem 
                { 
                    Name = $"Item {i}", 
                    ImagePath = $"image{i}.png",
                    FileSize = 1024 * (i % 100 + 1) // Varying file sizes
                })
                .ToList();
            
            var control = new VirtualizedImageList();
            control.ItemsSource = new ObservableCollection<ImageItem>(items);
            
            // Act
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            control.Measure(new Size(800, 600));
            control.Arrange(new System.Windows.Rect(0, 0, 800, 600));
            stopwatch.Stop();
            
            // Assert
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(100, "Large lists should render quickly");
            
            // Verify only visible items are realized
            var realizedItemsCount = control.GetRealizedItemsCount();
            realizedItemsCount.Should().BeLessThan(50, "Should only realize visible items");
        }
        
        [Fact]
        public void VirtualizedImageList_Should_VirtualizeCorrectly()
        {
            // Arrange
            var items = Enumerable.Range(0, 1000)
                .Select(i => new ImageItem { Name = $"Item {i}", ImagePath = $"image{i}.png" })
                .ToList();
            
            var control = new VirtualizedImageList();
            control.ItemsSource = new ObservableCollection<ImageItem>(items);
            
            // Act - Simulate scrolling to different positions
            control.SetVerticalOffset(0); // Top
            control.Measure(new Size(800, 600));
            var topRealizedCount = control.GetRealizedItemsCount();
            
            control.SetVerticalOffset(5000); // Middle
            control.Measure(new Size(800, 600));
            var middleRealizedCount = control.GetRealizedItemsCount();
            
            control.SetVerticalOffset(50000); // Bottom
            control.Measure(new Size(800, 600));
            var bottomRealizedCount = control.GetRealizedItemsCount();
            
            // Assert
            topRealizedCount.Should().BeLessThan(100, "Should virtualize at top");
            middleRealizedCount.Should().BeLessThan(100, "Should virtualize in middle");
            bottomRealizedCount.Should().BeLessThan(100, "Should virtualize at bottom");
        }
        
        [Fact]
        public void VirtualizedImageList_Should_UpdateOnItemsSourceChange()
        {
            // Arrange
            var control = new VirtualizedImageList();
            var initialItems = new ObservableCollection<ImageItem>();
            control.ItemsSource = initialItems;
            
            // Act
            initialItems.Add(new ImageItem { Name = "New Item", ImagePath = "new.png" });
            control.Measure(new Size(800, 600));
            
            // Assert - Should handle dynamic item addition
            control.ItemsSource.Count.Should().Be(1);
        }
        
        [Fact]
        public void VirtualizedImageList_Should_ImplementIScrollInfo()
        {
            // Arrange
            var items = Enumerable.Range(0, 100)
                .Select(i => new ImageItem { Name = $"Item {i}", ImagePath = $"image{i}.png" })
                .ToList();
            
            var control = new VirtualizedImageList();
            control.ItemsSource = new ObservableCollection<ImageItem>(items);
            control.Measure(new Size(800, 600));
            
            // Act & Assert
            control.CanVerticallyScroll.Should().BeTrue();
            control.CanHorizontallyScroll.Should().BeFalse();
            control.ExtentHeight.Should().BeGreaterThan(0);
            control.ViewportHeight.Should().Be(600);
            
            // Test scrolling methods
            var initialOffset = control.VerticalOffset;
            control.LineDown();
            control.VerticalOffset.Should().BeGreaterThan(initialOffset);
            
            control.LineUp();
            control.VerticalOffset.Should().Be(initialOffset);
        }
        
        [Fact]
        public async Task VirtualizedImageList_Should_HandleAsyncImageLoading()
        {
            // Arrange
            var items = new ObservableCollection<ImageItem>
            {
                new ImageItem { Name = "Test Image", ImagePath = "test.png" }
            };
            
            var control = new VirtualizedImageList();
            control.ItemsSource = items;
            
            // Act
            control.Measure(new Size(800, 600));
            control.Arrange(new System.Windows.Rect(0, 0, 800, 600));
            
            // Wait for async loading to complete
            await Task.Delay(500);
            
            // Assert - Should not throw exceptions during async loading
            control.GetRealizedItemsCount().Should().BeGreaterOrEqualTo(1);
        }
        
        [Fact]
        public void VirtualizedImageList_Should_HandleScrollingEvents()
        {
            // Arrange
            var items = Enumerable.Range(0, 100)
                .Select(i => new ImageItem { Name = $"Item {i}", ImagePath = $"image{i}.png" })
                .ToList();
            
            var control = new VirtualizedImageList();
            control.ItemsSource = new ObservableCollection<ImageItem>(items);
            control.Measure(new Size(800, 600));
            
            var scrollEventRaised = false;
            control.ScrollChanged += (s, e) => scrollEventRaised = true;
            
            // Act
            control.MouseWheelDown();
            
            // Assert
            scrollEventRaised.Should().BeTrue();
            control.VerticalOffset.Should().BeGreaterThan(0);
        }
        
        [Fact]
        public void VirtualizedImageList_Should_ManageMemoryEfficiently()
        {
            // Arrange
            var initialMemory = GC.GetTotalMemory(false);
            var items = Enumerable.Range(0, 5000)
                .Select(i => new ImageItem { Name = $"Item {i}", ImagePath = $"image{i}.png" })
                .ToList();
            
            var control = new VirtualizedImageList();
            control.ItemsSource = new ObservableCollection<ImageItem>(items);
            
            // Act
            control.Measure(new Size(800, 600));
            control.Arrange(new System.Windows.Rect(0, 0, 800, 600));
            
            // Scroll through all items to test memory management
            for (int i = 0; i < 10; i++)
            {
                control.SetVerticalOffset(i * 1000);
                control.Measure(new Size(800, 600));
            }
            
            // Force garbage collection
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            
            var finalMemory = GC.GetTotalMemory(false);
            var memoryIncrease = finalMemory - initialMemory;
            
            // Assert
            memoryIncrease.Should().BeLessThan(50 * 1024 * 1024, "Memory usage should be controlled");
        }
        
        [Fact]
        public void VirtualizedImageList_Should_SupportSelection()
        {
            // Arrange
            var items = new ObservableCollection<ImageItem>
            {
                new ImageItem { Name = "Item 1", ImagePath = "image1.png" },
                new ImageItem { Name = "Item 2", ImagePath = "image2.png" }
            };
            
            var control = new VirtualizedImageList();
            control.ItemsSource = items;
            control.Measure(new Size(800, 600));
            
            var selectionChanged = false;
            control.SelectionChanged += (s, e) => selectionChanged = true;
            
            // Act
            control.SelectedItem = items[0];
            
            // Assert
            control.SelectedItem.Should().Be(items[0]);
            selectionChanged.Should().BeTrue();
        }
    }
}