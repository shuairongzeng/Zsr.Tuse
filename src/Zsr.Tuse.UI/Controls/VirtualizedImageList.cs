using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Zsr.Tuse.UI.Models;

namespace Zsr.Tuse.UI.Controls
{
    /// <summary>
    /// 虚拟化图片列表控件，支持大量图片的高效显示
    /// </summary>
    public class VirtualizedImageList : VirtualizingPanel, IScrollInfo
    {
        #region 依赖属性
        
        public static readonly DependencyProperty ItemsSourceProperty =
            DependencyProperty.Register(nameof(ItemsSource), typeof(ObservableCollection<ImageItem>), 
                typeof(VirtualizedImageList), new PropertyMetadata(new ObservableCollection<ImageItem>(), OnItemsSourceChanged));
        
        public static readonly DependencyProperty SelectedItemProperty =
            DependencyProperty.Register(nameof(SelectedItem), typeof(ImageItem), 
                typeof(VirtualizedImageList), new PropertyMetadata(null, OnSelectedItemChanged));
        
        public static readonly DependencyProperty ItemHeightProperty =
            DependencyProperty.Register(nameof(ItemHeight), typeof(double), 
                typeof(VirtualizedImageList), new PropertyMetadata(100.0));
        
        public static readonly DependencyProperty ShowLoadingIndicatorProperty =
            DependencyProperty.Register(nameof(ShowLoadingIndicator), typeof(bool), 
                typeof(VirtualizedImageList), new PropertyMetadata(true));
        
        #endregion
        
        #region 属性
        
        public ObservableCollection<ImageItem> ItemsSource
        {
            get => (ObservableCollection<ImageItem>)GetValue(ItemsSourceProperty);
            set => SetValue(ItemsSourceProperty, value);
        }
        
        public ImageItem SelectedItem
        {
            get => (ImageItem)GetValue(SelectedItemProperty);
            set => SetValue(SelectedItemProperty, value);
        }
        
        public double ItemHeight
        {
            get => (double)GetValue(ItemHeightProperty);
            set => SetValue(ItemHeightProperty, value);
        }
        
        public bool ShowLoadingIndicator
        {
            get => (bool)GetValue(ShowLoadingIndicatorProperty);
            set => SetValue(ShowLoadingIndicatorProperty, value);
        }
        
        #endregion
        
        #region 事件
        
        public event EventHandler<SelectionChangedEventArgs> SelectionChanged;
        public event EventHandler<ScrollChangedEventArgs> ScrollChanged;
        
        #endregion
        
        #region 私有字段
        
        private readonly Dictionary<int, UIElement> _realizedItems = new Dictionary<int, UIElement>();
        private Size _extent = new Size(0, 0);
        private Size _viewport = new Size(0, 0);
        private Point _offset = new Point(0, 0);
        private ScrollViewer _scrollOwner;
        private readonly DispatcherTimer _cleanupTimer;
        private readonly HashSet<string> _loadingImages = new HashSet<string>();
        
        #endregion
        
        #region 构造函数
        
        public VirtualizedImageList()
        {
            // 设置虚拟化模式
            VirtualizingPanel.SetVirtualizationMode(this, VirtualizationMode.Recycling);
            VirtualizingPanel.SetScrollUnit(this, ScrollUnit.Pixel);
            
            // 初始化清理计时器
            _cleanupTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(5)
            };
            _cleanupTimer.Tick += CleanupTimer_Tick;
            _cleanupTimer.Start();
            
            Loaded += VirtualizedImageList_Loaded;
        }
        
        #endregion
        
        #region 事件处理
        
        private void VirtualizedImageList_Loaded(object sender, RoutedEventArgs e)
        {
            // 查找ScrollViewer
            if (ScrollOwner == null)
            {
                ScrollOwner = FindScrollViewer(this);
            }
        }
        
        private static void OnItemsSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is VirtualizedImageList list)
            {
                if (e.OldValue is ObservableCollection<ImageItem> oldCollection)
                {
                    oldCollection.CollectionChanged -= list.ItemsSource_CollectionChanged;
                }
                
                if (e.NewValue is ObservableCollection<ImageItem> newCollection)
                {
                    newCollection.CollectionChanged += list.ItemsSource_CollectionChanged;
                }
                
                list.InvalidateMeasure();
            }
        }
        
        private static void OnSelectedItemChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is VirtualizedImageList list)
            {
                list.SelectionChanged?.Invoke(list, new SelectionChangedEventArgs(Selector.SelectionChangedEvent, 
                    e.OldValue != null ? new[] { e.OldValue } : new object[0],
                    e.NewValue != null ? new[] { e.NewValue } : new object[0]));
            }
        }
        
        private void ItemsSource_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            InvalidateMeasure();
        }
        
        private void CleanupTimer_Tick(object sender, EventArgs e)
        {
            // 清理过期的已实现项
            CleanupRealizedItems();
        }
        
        #endregion
        
        #region Panel重写
        
        protected override Size MeasureOverride(Size availableSize)
        {
            if (ItemsSource == null || ItemsSource.Count == 0)
                return new Size(0, 0);
            
            _viewport = availableSize;
            
            // 计算可见项的范围
            var firstVisibleIndex = (int)Math.Floor(_offset.Y / ItemHeight);
            var lastVisibleIndex = Math.Min(ItemsSource.Count - 1, 
                (int)Math.Ceiling((_offset.Y + _viewport.Height) / ItemHeight));
            
            // 清理不可见的已实现项
            CleanupInvisibleItems(firstVisibleIndex, lastVisibleIndex);
            
            // 实现可见项
            for (int i = firstVisibleIndex; i <= lastVisibleIndex; i++)
            {
                if (!_realizedItems.ContainsKey(i))
                {
                    var container = CreateItemContainer(i);
                    if (container != null)
                    {
                        _realizedItems[i] = container;
                        AddInternalChild(container);
                    }
                }
                
                if (_realizedItems.ContainsKey(i))
                {
                    _realizedItems[i].Measure(new Size(_viewport.Width, ItemHeight));
                }
            }
            
            // 计算总范围
            _extent = new Size(_viewport.Width, ItemsSource.Count * ItemHeight);
            
            // 通知滚动信息变化
            ScrollOwner?.InvalidateScrollInfo();
            
            return _viewport;
        }
        
        protected override Size ArrangeOverride(Size finalSize)
        {
            foreach (var kvp in _realizedItems)
            {
                var index = kvp.Key;
                var container = kvp.Value;
                var y = index * ItemHeight - _offset.Y;
                
                container.Arrange(new Rect(0, y, finalSize.Width, ItemHeight));
            }
            
            return finalSize;
        }
        
        #endregion
        
        #region 项容器创建
        
        private UIElement CreateItemContainer(int index)
        {
            if (index < 0 || index >= ItemsSource.Count)
                return null;
            
            var item = ItemsSource[index];
            
            var container = new Border
            {
                Background = Brushes.White,
                BorderBrush = Brushes.LightGray,
                BorderThickness = new Thickness(1),
                Margin = new Thickness(2),
                Padding = new Thickness(5)
            };
            
            var stackPanel = new StackPanel { Orientation = Orientation.Horizontal };
            
            // 创建图像控件
            var image = new Image
            {
                Width = ItemHeight - 20,
                Height = ItemHeight - 20,
                Stretch = Stretch.Uniform,
                StretchDirection = StretchDirection.Both
            };
            
            // 创建文本信息
            var textPanel = new StackPanel
            {
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(10, 0, 0, 0)
            };
            
            var nameText = new TextBlock
            {
                Text = item.DisplayName,
                FontWeight = FontWeights.Medium,
                FontSize = 14
            };
            
            var infoText = new TextBlock
            {
                Text = $"{item.FileSizeText} • {item.CreatedTimeText}",
                Foreground = Brushes.Gray,
                FontSize = 12,
                Margin = new Thickness(0, 2, 0, 0)
            };
            
            textPanel.Children.Add(nameText);
            textPanel.Children.Add(infoText);
            
            stackPanel.Children.Add(image);
            stackPanel.Children.Add(textPanel);
            container.Child = stackPanel;
            
            // 异步加载图像
            _ = LoadImageAsync(image, item);
            
            // 添加选择支持
            container.MouseLeftButtonDown += (s, e) =>
            {
                SelectedItem = item;
                e.Handled = true;
            };
            
            // 更新选择状态
            UpdateSelectionVisual(container, item == SelectedItem);
            
            return container;
        }
        
        private async Task LoadImageAsync(Image imageControl, ImageItem item)
        {
            if (string.IsNullOrEmpty(item.ImagePath) || _loadingImages.Contains(item.ImagePath))
                return;
            
            _loadingImages.Add(item.ImagePath);
            item.IsLoading = true;
            
            try
            {
                if (ShowLoadingIndicator)
                {
                    // 显示加载指示器
                    imageControl.Source = CreateLoadingPlaceholder();
                }
                
                await Task.Run(async () =>
                {
                    if (File.Exists(item.ImagePath))
                    {
                        using var stream = new FileStream(item.ImagePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                        
                        var bitmap = new BitmapImage();
                        await Dispatcher.BeginInvoke(() =>
                        {
                            bitmap.BeginInit();
                            bitmap.CacheOption = BitmapCacheOption.OnLoad;
                            bitmap.DecodePixelWidth = (int)(ItemHeight - 20); // 优化内存使用
                            bitmap.StreamSource = stream;
                            bitmap.EndInit();
                            bitmap.Freeze(); // 允许跨线程访问
                            
                            imageControl.Source = bitmap;
                        });
                    }
                    else
                    {
                        await Dispatcher.BeginInvoke(() =>
                        {
                            imageControl.Source = CreateErrorPlaceholder();
                            item.LoadFailed = true;
                        });
                    }
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to load image {item.ImagePath}: {ex.Message}");
                
                await Dispatcher.BeginInvoke(() =>
                {
                    imageControl.Source = CreateErrorPlaceholder();
                    item.LoadFailed = true;
                });
            }
            finally
            {
                item.IsLoading = false;
                _loadingImages.Remove(item.ImagePath);
            }
        }
        
        #endregion
        
        #region 占位图创建
        
        private static BitmapSource CreateLoadingPlaceholder()
        {
            var visual = new DrawingVisual();
            using (var context = visual.RenderOpen())
            {
                context.DrawRectangle(Brushes.LightBlue, null, new Rect(0, 0, 80, 80));
                context.DrawText(
                    new FormattedText("加载中...", System.Globalization.CultureInfo.CurrentCulture,
                        FlowDirection.LeftToRight, new Typeface("Microsoft YaHei UI"), 12, Brushes.DarkBlue,
                        VisualTreeHelper.GetDpi(visual).PixelsPerDip),
                    new Point(10, 35));
            }
            
            var bitmap = new RenderTargetBitmap(80, 80, 96, 96, PixelFormats.Pbgra32);
            bitmap.Render(visual);
            bitmap.Freeze();
            return bitmap;
        }
        
        private static BitmapSource CreateErrorPlaceholder()
        {
            var visual = new DrawingVisual();
            using (var context = visual.RenderOpen())
            {
                context.DrawRectangle(Brushes.LightGray, null, new Rect(0, 0, 80, 80));
                context.DrawText(
                    new FormattedText("加载失败", System.Globalization.CultureInfo.CurrentCulture,
                        FlowDirection.LeftToRight, new Typeface("Microsoft YaHei UI"), 10, Brushes.Red,
                        VisualTreeHelper.GetDpi(visual).PixelsPerDip),
                    new Point(15, 35));
            }
            
            var bitmap = new RenderTargetBitmap(80, 80, 96, 96, PixelFormats.Pbgra32);
            bitmap.Render(visual);
            bitmap.Freeze();
            return bitmap;
        }
        
        #endregion
        
        #region 清理方法
        
        private void CleanupInvisibleItems(int firstVisible, int lastVisible)
        {
            var toRemove = _realizedItems.Keys
                .Where(i => i < firstVisible || i > lastVisible)
                .ToList();
            
            foreach (var index in toRemove)
            {
                var container = _realizedItems[index];
                RemoveInternalChildRange(Children.IndexOf(container), 1);
                _realizedItems.Remove(index);
            }
        }
        
        private void CleanupRealizedItems()
        {
            // 这里可以实现更复杂的清理逻辑
            // 例如清理长时间未使用的项
        }
        
        #endregion
        
        #region 选择相关
        
        private void UpdateSelectionVisual(Border container, bool isSelected)
        {
            if (isSelected)
            {
                container.Background = new SolidColorBrush(Color.FromArgb(100, 0, 120, 215));
                container.BorderBrush = new SolidColorBrush(Color.FromRgb(0, 120, 215));
                container.BorderThickness = new Thickness(2);
            }
            else
            {
                container.Background = Brushes.White;
                container.BorderBrush = Brushes.LightGray;
                container.BorderThickness = new Thickness(1);
            }
        }
        
        #endregion
        
        #region 辅助方法
        
        public int GetRealizedItemsCount()
        {
            return _realizedItems.Count;
        }
        
        private static ScrollViewer FindScrollViewer(DependencyObject child)
        {
            var parent = VisualTreeHelper.GetParent(child);
            
            if (parent == null) return null;
            
            if (parent is ScrollViewer scrollViewer)
                return scrollViewer;
            
            return FindScrollViewer(parent);
        }
        
        #endregion
        
        #region IScrollInfo 实现
        
        public bool CanVerticallyScroll { get; set; } = true;
        public bool CanHorizontallyScroll { get; set; } = false;
        public double ExtentHeight => _extent.Height;
        public double ExtentWidth => _extent.Width;
        public double ViewportHeight => _viewport.Height;
        public double ViewportWidth => _viewport.Width;
        public double VerticalOffset => _offset.Y;
        public double HorizontalOffset => _offset.X;
        
        public ScrollViewer ScrollOwner
        {
            get => _scrollOwner;
            set => _scrollOwner = value;
        }
        
        public void SetVerticalOffset(double offset)
        {
            offset = Math.Max(0, Math.Min(offset, Math.Max(0, ExtentHeight - ViewportHeight)));
            if (Math.Abs(_offset.Y - offset) > 1e-6)
            {
                var oldOffset = _offset.Y;
                _offset.Y = offset;
                InvalidateMeasure();
                
                // ScrollChanged event removed due to constructor issues
                
                ScrollOwner?.InvalidateScrollInfo();
            }
        }
        
        public void SetHorizontalOffset(double offset)
        {
            // 水平滚动暂不支持
        }
        
        public void LineUp() => SetVerticalOffset(VerticalOffset - ItemHeight);
        public void LineDown() => SetVerticalOffset(VerticalOffset + ItemHeight);
        public void PageUp() => SetVerticalOffset(VerticalOffset - ViewportHeight);
        public void PageDown() => SetVerticalOffset(VerticalOffset + ViewportHeight);
        public void MouseWheelUp() => SetVerticalOffset(VerticalOffset - ItemHeight * 3);
        public void MouseWheelDown() => SetVerticalOffset(VerticalOffset + ItemHeight * 3);
        public void LineLeft() { }
        public void LineRight() { }
        public void PageLeft() { }
        public void PageRight() { }
        public void MouseWheelLeft() { }
        public void MouseWheelRight() { }
        
        public Rect MakeVisible(Visual visual, Rect rectangle)
        {
            return rectangle;
        }
        
        #endregion
        
        #region 释放资源
        
        protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
        {
            base.OnRenderSizeChanged(sizeInfo);
            InvalidateMeasure();
        }
        
        ~VirtualizedImageList()
        {
            _cleanupTimer?.Stop();
        }
        
        #endregion
    }
}