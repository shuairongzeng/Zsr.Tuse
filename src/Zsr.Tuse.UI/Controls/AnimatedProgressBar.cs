using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Zsr.Tuse.UI.Controls
{
    /// <summary>
    /// 支持动画效果的进度条控件
    /// </summary>
    [TemplateVisualState(Name = "Determinate", GroupName = "CommonStates")]
    [TemplateVisualState(Name = "Indeterminate", GroupName = "CommonStates")]
    public class AnimatedProgressBar : Control, INotifyPropertyChanged
    {
        #region 依赖属性
        
        public static readonly DependencyProperty ProgressProperty =
            DependencyProperty.Register(nameof(Progress), typeof(double), typeof(AnimatedProgressBar),
                new PropertyMetadata(0.0, OnProgressChanged, CoerceProgress));
        
        public static readonly DependencyProperty MinProgressProperty =
            DependencyProperty.Register(nameof(MinProgress), typeof(double), typeof(AnimatedProgressBar),
                new PropertyMetadata(0.0, OnRangeChanged));
        
        public static readonly DependencyProperty MaxProgressProperty =
            DependencyProperty.Register(nameof(MaxProgress), typeof(double), typeof(AnimatedProgressBar),
                new PropertyMetadata(1.0, OnRangeChanged));
        
        public static readonly DependencyProperty IsIndeterminateProperty =
            DependencyProperty.Register(nameof(IsIndeterminate), typeof(bool), typeof(AnimatedProgressBar),
                new PropertyMetadata(false, OnIsIndeterminateChanged));
        
        public static readonly DependencyProperty StatusTextProperty =
            DependencyProperty.Register(nameof(StatusText), typeof(string), typeof(AnimatedProgressBar),
                new PropertyMetadata(string.Empty, OnStatusTextChanged));
        
        public static readonly DependencyProperty ShowStatusTextProperty =
            DependencyProperty.Register(nameof(ShowStatusText), typeof(bool), typeof(AnimatedProgressBar),
                new PropertyMetadata(false));
        
        public static readonly DependencyProperty ProgressStyleProperty =
            DependencyProperty.Register(nameof(ProgressStyle), typeof(ProgressBarStyle), typeof(AnimatedProgressBar),
                new PropertyMetadata(ProgressBarStyle.Linear, OnProgressStyleChanged));
        
        public static readonly DependencyProperty AnimationDurationProperty =
            DependencyProperty.Register(nameof(AnimationDuration), typeof(TimeSpan), typeof(AnimatedProgressBar),
                new PropertyMetadata(TimeSpan.FromMilliseconds(300)));
        
        public static readonly DependencyProperty EasingFunctionProperty =
            DependencyProperty.Register(nameof(EasingFunction), typeof(IEasingFunction), typeof(AnimatedProgressBar),
                new PropertyMetadata(new CubicEase { EasingMode = EasingMode.EaseOut }));
        
        public static readonly DependencyProperty ProgressStepsProperty =
            DependencyProperty.Register(nameof(ProgressSteps), typeof(int), typeof(AnimatedProgressBar),
                new PropertyMetadata(0, OnProgressStepsChanged));
        
        public static readonly DependencyProperty ProgressBrushProperty =
            DependencyProperty.Register(nameof(ProgressBrush), typeof(Brush), typeof(AnimatedProgressBar),
                new PropertyMetadata(new SolidColorBrush(Color.FromRgb(0, 120, 215))));
        
        public static readonly DependencyProperty BackgroundBrushProperty =
            DependencyProperty.Register(nameof(BackgroundBrush), typeof(Brush), typeof(AnimatedProgressBar),
                new PropertyMetadata(new SolidColorBrush(Color.FromRgb(230, 230, 230))));
        
        public static readonly DependencyProperty BorderBrushProperty =
            DependencyProperty.Register(nameof(BorderBrush), typeof(Brush), typeof(AnimatedProgressBar),
                new PropertyMetadata(new SolidColorBrush(Color.FromRgb(200, 200, 200))));
        
        #endregion
        
        #region 属性
        
        public double Progress
        {
            get => (double)GetValue(ProgressProperty);
            set => SetValue(ProgressProperty, value);
        }
        
        public double MinProgress
        {
            get => (double)GetValue(MinProgressProperty);
            set => SetValue(MinProgressProperty, value);
        }
        
        public double MaxProgress
        {
            get => (double)GetValue(MaxProgressProperty);
            set => SetValue(MaxProgressProperty, value);
        }
        
        public bool IsIndeterminate
        {
            get => (bool)GetValue(IsIndeterminateProperty);
            set => SetValue(IsIndeterminateProperty, value);
        }
        
        public string StatusText
        {
            get => (string)GetValue(StatusTextProperty);
            set => SetValue(StatusTextProperty, value);
        }
        
        public bool ShowStatusText
        {
            get => (bool)GetValue(ShowStatusTextProperty);
            set => SetValue(ShowStatusTextProperty, value);
        }
        
        public ProgressBarStyle ProgressStyle
        {
            get => (ProgressBarStyle)GetValue(ProgressStyleProperty);
            set => SetValue(ProgressStyleProperty, value);
        }
        
        public TimeSpan AnimationDuration
        {
            get => (TimeSpan)GetValue(AnimationDurationProperty);
            set => SetValue(AnimationDurationProperty, value);
        }
        
        public IEasingFunction EasingFunction
        {
            get => (IEasingFunction)GetValue(EasingFunctionProperty);
            set => SetValue(EasingFunctionProperty, value);
        }
        
        public int ProgressSteps
        {
            get => (int)GetValue(ProgressStepsProperty);
            set => SetValue(ProgressStepsProperty, value);
        }
        
        public Brush ProgressBrush
        {
            get => (Brush)GetValue(ProgressBrushProperty);
            set => SetValue(ProgressBrushProperty, value);
        }
        
        public Brush BackgroundBrush
        {
            get => (Brush)GetValue(BackgroundBrushProperty);
            set => SetValue(BackgroundBrushProperty, value);
        }
        
        public new Brush BorderBrush
        {
            get => (Brush)GetValue(BorderBrushProperty);
            set => SetValue(BorderBrushProperty, value);
        }
        
        /// <summary>
        /// 进度百分比 (0-1)
        /// </summary>
        public double ProgressPercentage
        {
            get
            {
                var range = MaxProgress - MinProgress;
                return range > 0 ? (Progress - MinProgress) / range : 0;
            }
        }
        
        /// <summary>
        /// 是否正在执行进度动画
        /// </summary>
        public bool IsProgressAnimationRunning { get; private set; }
        
        #endregion
        
        #region 事件
        
        public event EventHandler<ProgressChangedEventArgs> ProgressChanged;
        public event EventHandler<EventArgs> ProgressAnimationCompleted;
        public event EventHandler<PropertyChangedEventArgs> StatusTextChanged;
        public event PropertyChangedEventHandler PropertyChanged;
        
        #endregion
        
        #region 私有字段
        
        private Rectangle _progressIndicator;
        private Ellipse _circularProgress;
        private Canvas _segmentedProgress;
        private TextBlock _statusTextBlock;
        private Storyboard _indeterminateStoryboard;
        
        #endregion
        
        #region 构造函数
        
        static AnimatedProgressBar()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(AnimatedProgressBar),
                new FrameworkPropertyMetadata(typeof(AnimatedProgressBar)));
        }
        
        public AnimatedProgressBar()
        {
            Loaded += AnimatedProgressBar_Loaded;
        }
        
        #endregion
        
        #region 模板应用
        
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            
            _progressIndicator = GetTemplateChild("PART_ProgressIndicator") as Rectangle;
            _circularProgress = GetTemplateChild("PART_CircularProgress") as Ellipse;
            _segmentedProgress = GetTemplateChild("PART_SegmentedProgress") as Canvas;
            _statusTextBlock = GetTemplateChild("PART_StatusText") as TextBlock;
            
            UpdateProgressStyle();
            UpdateProgress();
            UpdateIndeterminateState();
        }
        
        #endregion
        
        #region 事件处理
        
        private void AnimatedProgressBar_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateVisualStates();
        }
        
        private static void OnProgressChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is AnimatedProgressBar progressBar)
            {
                progressBar.UpdateProgress();
                progressBar.OnPropertyChanged(nameof(ProgressPercentage));
                progressBar.ProgressChanged?.Invoke(progressBar, new ProgressChangedEventArgs((double)e.NewValue, (double)e.OldValue));
            }
        }
        
        private static object CoerceProgress(DependencyObject d, object value)
        {
            if (d is AnimatedProgressBar progressBar)
            {
                var progress = (double)value;
                
                // 应用步进约束
                if (progressBar.ProgressSteps > 0)
                {
                    var stepSize = (progressBar.MaxProgress - progressBar.MinProgress) / progressBar.ProgressSteps;
                    var step = Math.Round((progress - progressBar.MinProgress) / stepSize);
                    progress = progressBar.MinProgress + step * stepSize;
                }
                
                // 限制在范围内
                return Math.Max(progressBar.MinProgress, Math.Min(progressBar.MaxProgress, progress));
            }
            
            return value;
        }
        
        private static void OnRangeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is AnimatedProgressBar progressBar)
            {
                progressBar.CoerceValue(ProgressProperty);
                progressBar.OnPropertyChanged(nameof(ProgressPercentage));
                progressBar.UpdateProgress();
            }
        }
        
        private static void OnIsIndeterminateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is AnimatedProgressBar progressBar)
            {
                progressBar.UpdateIndeterminateState();
                progressBar.UpdateVisualStates();
            }
        }
        
        private static void OnStatusTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is AnimatedProgressBar progressBar)
            {
                progressBar.StatusTextChanged?.Invoke(progressBar, new PropertyChangedEventArgs(nameof(StatusText)));
            }
        }
        
        private static void OnProgressStyleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is AnimatedProgressBar progressBar)
            {
                progressBar.UpdateProgressStyle();
            }
        }
        
        private static void OnProgressStepsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is AnimatedProgressBar progressBar)
            {
                progressBar.CoerceValue(ProgressProperty);
            }
        }
        
        #endregion
        
        #region 公共方法
        
        /// <summary>
        /// 设置进度值，支持动画
        /// </summary>
        /// <param name="progress">进度值</param>
        /// <param name="animate">是否使用动画</param>
        public void SetProgress(double progress, bool animate = true)
        {
            if (animate && IsLoaded)
            {
                AnimateProgress(progress);
            }
            else
            {
                Progress = progress;
            }
        }
        
        /// <summary>
        /// 重置进度到最小值
        /// </summary>
        public void Reset()
        {
            SetProgress(MinProgress, false);
        }
        
        /// <summary>
        /// 完成进度（设置到最大值）
        /// </summary>
        /// <param name="animate">是否使用动画</param>
        public void Complete(bool animate = true)
        {
            SetProgress(MaxProgress, animate);
        }
        
        #endregion
        
        #region 私有方法
        
        private void UpdateProgress()
        {
            if (_progressIndicator == null) return;
            
            switch (ProgressStyle)
            {
                case ProgressBarStyle.Linear:
                    UpdateLinearProgress();
                    break;
                case ProgressBarStyle.Circular:
                    UpdateCircularProgress();
                    break;
                case ProgressBarStyle.Segmented:
                    UpdateSegmentedProgress();
                    break;
            }
        }
        
        private void UpdateLinearProgress()
        {
            if (_progressIndicator == null) return;
            
            var percentage = ProgressPercentage;
            var width = ActualWidth * percentage;
            
            _progressIndicator.Width = width;
        }
        
        private void UpdateCircularProgress()
        {
            // 圆形进度条的实现
            // 这里可以使用 Path 和 ArcSegment 来创建圆形进度
        }
        
        private void UpdateSegmentedProgress()
        {
            // 分段进度条的实现
            if (_segmentedProgress == null) return;
            
            _segmentedProgress.Children.Clear();
            
            var segments = ProgressSteps > 0 ? ProgressSteps : 10;
            var percentage = ProgressPercentage;
            var completedSegments = (int)(segments * percentage);
            
            var segmentWidth = ActualWidth / segments - 2; // 留出间距
            
            for (int i = 0; i < segments; i++)
            {
                var segment = new Rectangle
                {
                    Width = segmentWidth,
                    Height = ActualHeight,
                    Fill = i < completedSegments ? ProgressBrush : BackgroundBrush,
                    Margin = new Thickness(i * (segmentWidth + 2), 0, 0, 0)
                };
                
                _segmentedProgress.Children.Add(segment);
            }
        }
        
        private void UpdateProgressStyle()
        {
            if (_progressIndicator != null)
                _progressIndicator.Visibility = ProgressStyle == ProgressBarStyle.Linear ? Visibility.Visible : Visibility.Collapsed;
            
            if (_circularProgress != null)
                _circularProgress.Visibility = ProgressStyle == ProgressBarStyle.Circular ? Visibility.Visible : Visibility.Collapsed;
            
            if (_segmentedProgress != null)
                _segmentedProgress.Visibility = ProgressStyle == ProgressBarStyle.Segmented ? Visibility.Visible : Visibility.Collapsed;
            
            UpdateProgress();
        }
        
        private void UpdateIndeterminateState()
        {
            if (IsIndeterminate)
            {
                StartIndeterminateAnimation();
                IsProgressAnimationRunning = true;
            }
            else
            {
                StopIndeterminateAnimation();
                IsProgressAnimationRunning = false;
            }
        }
        
        private void StartIndeterminateAnimation()
        {
            if (_progressIndicator == null) return;
            
            _indeterminateStoryboard = new Storyboard();
            
            var translateAnimation = new DoubleAnimation
            {
                From = -ActualWidth,
                To = ActualWidth * 2,
                Duration = AnimationDuration.Add(TimeSpan.FromMilliseconds(500)),
                RepeatBehavior = RepeatBehavior.Forever,
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseInOut }
            };
            
            var translateTransform = new TranslateTransform();
            _progressIndicator.RenderTransform = translateTransform;
            
            Storyboard.SetTarget(translateAnimation, translateTransform);
            Storyboard.SetTargetProperty(translateAnimation, new PropertyPath(TranslateTransform.XProperty));
            
            _indeterminateStoryboard.Children.Add(translateAnimation);
            _indeterminateStoryboard.Begin();
        }
        
        private void StopIndeterminateAnimation()
        {
            _indeterminateStoryboard?.Stop();
            _indeterminateStoryboard = null;
            
            if (_progressIndicator != null)
            {
                _progressIndicator.RenderTransform = null;
            }
        }
        
        private void AnimateProgress(double targetProgress)
        {
            if (_progressIndicator == null) return;
            
            IsProgressAnimationRunning = true;
            
            var animation = new DoubleAnimation
            {
                From = Progress,
                To = targetProgress,
                Duration = AnimationDuration,
                EasingFunction = EasingFunction
            };
            
            animation.Completed += (s, e) =>
            {
                IsProgressAnimationRunning = false;
                ProgressAnimationCompleted?.Invoke(this, EventArgs.Empty);
            };
            
            BeginAnimation(ProgressProperty, animation);
        }
        
        private void UpdateVisualStates()
        {
            if (IsIndeterminate)
            {
                VisualStateManager.GoToState(this, "Indeterminate", true);
            }
            else
            {
                VisualStateManager.GoToState(this, "Determinate", true);
            }
        }
        
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        
        #endregion
        
        #region 尺寸变化处理
        
        protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
        {
            base.OnRenderSizeChanged(sizeInfo);
            UpdateProgress();
        }
        
        #endregion
    }
    
    /// <summary>
    /// 进度条样式枚举
    /// </summary>
    public enum ProgressBarStyle
    {
        /// <summary>
        /// 线性进度条
        /// </summary>
        Linear,
        
        /// <summary>
        /// 圆形进度条
        /// </summary>
        Circular,
        
        /// <summary>
        /// 分段进度条
        /// </summary>
        Segmented
    }
    
    /// <summary>
    /// 进度变化事件参数
    /// </summary>
    public class ProgressChangedEventArgs : EventArgs
    {
        public double NewProgress { get; }
        public double OldProgress { get; }
        public double ProgressChange => NewProgress - OldProgress;
        
        public ProgressChangedEventArgs(double newProgress, double oldProgress)
        {
            NewProgress = newProgress;
            OldProgress = oldProgress;
        }
    }
}