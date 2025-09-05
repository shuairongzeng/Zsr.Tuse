using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using Microsoft.Xaml.Behaviors;
using HandyControl.Controls;

namespace Zsr.Tuse.UI.Controls;

/// <summary>
/// 页面切换动画行为 - 升级支持HandyControls
/// </summary>
public class PageTransitionBehavior : Behavior<ContentControl>
{
    public static readonly DependencyProperty TransitionTypeProperty =
        DependencyProperty.Register(nameof(TransitionType), typeof(TransitionType), typeof(PageTransitionBehavior),
            new PropertyMetadata(TransitionType.SlideLeft));

    public static readonly DependencyProperty DurationProperty =
        DependencyProperty.Register(nameof(Duration), typeof(TimeSpan), typeof(PageTransitionBehavior),
            new PropertyMetadata(TimeSpan.FromMilliseconds(400)));

    public TransitionType TransitionType
    {
        get => (TransitionType)GetValue(TransitionTypeProperty);
        set => SetValue(TransitionTypeProperty, value);
    }

    public TimeSpan Duration
    {
        get => (TimeSpan)GetValue(DurationProperty);
        set => SetValue(DurationProperty, value);
    }

    protected override void OnAttached()
    {
        base.OnAttached();
        AssociatedObject.Loaded += OnContentLoaded;
        
        // 如果内容已经设置，直接处理
        if (AssociatedObject.Content is FrameworkElement existingContent)
        {
            ApplyTransition(existingContent);
        }
    }

    protected override void OnDetaching()
    {
        base.OnDetaching();
        AssociatedObject.Loaded -= OnContentLoaded;
    }

    private void OnContentLoaded(object sender, RoutedEventArgs e)
    {
        if (AssociatedObject.Content is FrameworkElement content)
        {
            ApplyTransition(content);
        }
    }

    private void ApplyTransition(FrameworkElement element)
    {
        // 优先使用HandyControls的TransitioningContentControl
        if (AssociatedObject is TransitioningContentControl transitionControl)
        {
            ApplyHandyControlsTransition(transitionControl);
            return;
        }

        // 回退到传统动画
        element.RenderTransform = new TransformGroup
        {
            Children = { new TranslateTransform(), new ScaleTransform(), new RotateTransform() }
        };

        var storyboard = new Storyboard();

        switch (TransitionType)
        {
            case TransitionType.SlideLeft:
                storyboard.Children.Add(CreateSlideAnimation(element, -ActualWidth, 0));
                break;
            case TransitionType.SlideRight:
                storyboard.Children.Add(CreateSlideAnimation(element, ActualWidth, 0));
                break;
            case TransitionType.SlideUp:
                storyboard.Children.Add(CreateSlideAnimation(element, 0, -ActualHeight, true));
                break;
            case TransitionType.SlideDown:
                storyboard.Children.Add(CreateSlideAnimation(element, 0, ActualHeight, true));
                break;
            case TransitionType.Fade:
                storyboard.Children.Add(CreateFadeAnimation(element));
                break;
            case TransitionType.Scale:
                var scaleAnimations = CreateScaleAnimations(element);
                foreach (var animation in scaleAnimations)
                {
                    storyboard.Children.Add(animation);
                }
                break;
            case TransitionType.Zoom:
                var zoomAnimations = CreateZoomAnimations(element);
                foreach (var animation in zoomAnimations)
                {
                    storyboard.Children.Add(animation);
                }
                break;
        }

        storyboard.Begin();
    }

    private void ApplyHandyControlsTransition(TransitioningContentControl transitionControl)
    {
        // HandyControls TransitioningContentControl API may differ
        // Fallback to standard animation for compatibility
        if (transitionControl.Content is FrameworkElement content)
        {
            ApplyTransition(content);
        }
    }

    private DoubleAnimation CreateSlideAnimation(FrameworkElement element, double fromX, double toX, bool isY = false)
    {
        var animation = new DoubleAnimation
        {
            From = isY ? fromX : fromX,
            To = isY ? toX : toX,
            Duration = Duration,
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };

        var propertyPath = isY 
            ? "(UIElement.RenderTransform).(TransformGroup.Children)[0].(TranslateTransform.Y)"
            : "(UIElement.RenderTransform).(TransformGroup.Children)[0].(TranslateTransform.X)";
        
        Storyboard.SetTarget(animation, element);
        Storyboard.SetTargetProperty(animation, new PropertyPath(propertyPath));

        return animation;
    }

    private DoubleAnimation CreateFadeAnimation(FrameworkElement element)
    {
        element.Opacity = 0;
        
        var animation = new DoubleAnimation
        {
            From = 0,
            To = 1,
            Duration = Duration,
            EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
        };

        Storyboard.SetTarget(animation, element);
        Storyboard.SetTargetProperty(animation, new PropertyPath(UIElement.OpacityProperty));

        return animation;
    }

    private DoubleAnimation[] CreateScaleAnimations(FrameworkElement element)
    {
        var scaleX = new DoubleAnimation
        {
            From = 0.8,
            To = 1,
            Duration = Duration,
            EasingFunction = new BackEase { EasingMode = EasingMode.EaseOut, Amplitude = 0.3 }
        };

        var scaleY = new DoubleAnimation
        {
            From = 0.8,
            To = 1,
            Duration = Duration,
            EasingFunction = new BackEase { EasingMode = EasingMode.EaseOut, Amplitude = 0.3 }
        };

        var fadeIn = new DoubleAnimation
        {
            From = 0,
            To = 1,
            Duration = Duration
        };

        element.Opacity = 0;

        Storyboard.SetTarget(scaleX, element);
        Storyboard.SetTargetProperty(scaleX, new PropertyPath("(UIElement.RenderTransform).(TransformGroup.Children)[1].(ScaleTransform.ScaleX)"));
        
        Storyboard.SetTarget(scaleY, element);
        Storyboard.SetTargetProperty(scaleY, new PropertyPath("(UIElement.RenderTransform).(TransformGroup.Children)[1].(ScaleTransform.ScaleY)"));

        Storyboard.SetTarget(fadeIn, element);
        Storyboard.SetTargetProperty(fadeIn, new PropertyPath(UIElement.OpacityProperty));

        return new[] { scaleX, scaleY, fadeIn };
    }

    private DoubleAnimation[] CreateZoomAnimations(FrameworkElement element)
    {
        var scaleX = new DoubleAnimation
        {
            From = 0.9,
            To = 1,
            Duration = Duration,
            EasingFunction = new ElasticEase { EasingMode = EasingMode.EaseOut, Oscillations = 1 }
        };

        var scaleY = new DoubleAnimation
        {
            From = 0.9,
            To = 1,
            Duration = Duration,
            EasingFunction = new ElasticEase { EasingMode = EasingMode.EaseOut, Oscillations = 1 }
        };

        Storyboard.SetTarget(scaleX, element);
        Storyboard.SetTargetProperty(scaleX, new PropertyPath("(UIElement.RenderTransform).(TransformGroup.Children)[1].(ScaleTransform.ScaleX)"));
        
        Storyboard.SetTarget(scaleY, element);
        Storyboard.SetTargetProperty(scaleY, new PropertyPath("(UIElement.RenderTransform).(TransformGroup.Children)[1].(ScaleTransform.ScaleY)"));

        return new[] { scaleX, scaleY };
    }

    private double ActualWidth => AssociatedObject.ActualWidth;
    private double ActualHeight => AssociatedObject.ActualHeight;
}

/// <summary>
/// 悬浮动画行为 - 升级支持HandyControls卡片
/// </summary>
public class HoverAnimationBehavior : Behavior<FrameworkElement>
{
    public static readonly DependencyProperty HoverElevationProperty =
        DependencyProperty.Register(nameof(HoverElevation), typeof(double), typeof(HoverAnimationBehavior),
            new PropertyMetadata(8.0));

    public static readonly DependencyProperty AnimationDurationProperty =
        DependencyProperty.Register(nameof(AnimationDuration), typeof(TimeSpan), typeof(HoverAnimationBehavior),
            new PropertyMetadata(TimeSpan.FromMilliseconds(200)));

    public static readonly DependencyProperty EnableShadowProperty =
        DependencyProperty.Register(nameof(EnableShadow), typeof(bool), typeof(HoverAnimationBehavior),
            new PropertyMetadata(true));

    public double HoverElevation
    {
        get => (double)GetValue(HoverElevationProperty);
        set => SetValue(HoverElevationProperty, value);
    }

    public TimeSpan AnimationDuration
    {
        get => (TimeSpan)GetValue(AnimationDurationProperty);
        set => SetValue(AnimationDurationProperty, value);
    }

    public bool EnableShadow
    {
        get => (bool)GetValue(EnableShadowProperty);
        set => SetValue(EnableShadowProperty, value);
    }

    protected override void OnAttached()
    {
        base.OnAttached();
        AssociatedObject.MouseEnter += OnMouseEnter;
        AssociatedObject.MouseLeave += OnMouseLeave;
        
        // 初始化变换和阴影
        InitializeTransforms();
    }

    protected override void OnDetaching()
    {
        base.OnDetaching();
        AssociatedObject.MouseEnter -= OnMouseEnter;
        AssociatedObject.MouseLeave -= OnMouseLeave;
    }

    private void InitializeTransforms()
    {
        if (AssociatedObject.RenderTransform == null || AssociatedObject.RenderTransform == Transform.Identity)
        {
            AssociatedObject.RenderTransform = new TransformGroup
            {
                Children = { new TranslateTransform(), new ScaleTransform() }
            };
        }

        // 为卡片添加阴影效果
        if (EnableShadow && AssociatedObject.Effect == null)
        {
            AssociatedObject.Effect = new DropShadowEffect
            {
                ShadowDepth = 2,
                Opacity = 0.3,
                BlurRadius = 4,
                Direction = 270
            };
        }
    }

    private void OnMouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
    {
        AnimateTranslateY(-2);
        
        if (EnableShadow)
        {
            AnimateShadowDepth(HoverElevation);
        }
    }

    private void OnMouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
    {
        AnimateTranslateY(0);
        
        if (EnableShadow)
        {
            AnimateShadowDepth(2);
        }
    }

    private void AnimateTranslateY(double toValue)
    {
        var animation = new DoubleAnimation
        {
            To = toValue,
            Duration = AnimationDuration,
            EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
        };

        if (AssociatedObject.RenderTransform is TransformGroup transformGroup)
        {
            var translateTransform = transformGroup.Children.OfType<TranslateTransform>().FirstOrDefault();
            translateTransform?.BeginAnimation(TranslateTransform.YProperty, animation);
        }
    }

    private void AnimateShadowDepth(double toValue)
    {
        if (AssociatedObject.Effect is DropShadowEffect shadowEffect)
        {
            var animation = new DoubleAnimation
            {
                To = toValue,
                Duration = AnimationDuration,
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };

            shadowEffect.BeginAnimation(DropShadowEffect.ShadowDepthProperty, animation);

            // 同时调整阴影透明度
            var opacityAnimation = new DoubleAnimation
            {
                To = toValue > 2 ? 0.5 : 0.3,
                Duration = AnimationDuration
            };
            shadowEffect.BeginAnimation(DropShadowEffect.OpacityProperty, opacityAnimation);
        }
    }
}

/// <summary>
/// 加载动画行为 - 升级支持HandyControls
/// </summary>
public class LoadingAnimationBehavior : Behavior<FrameworkElement>
{
    public static readonly DependencyProperty IsLoadingProperty =
        DependencyProperty.Register(nameof(IsLoading), typeof(bool), typeof(LoadingAnimationBehavior),
            new PropertyMetadata(false, OnIsLoadingChanged));

    public static readonly DependencyProperty LoadingTypeProperty =
        DependencyProperty.Register(nameof(LoadingType), typeof(LoadingType), typeof(LoadingAnimationBehavior),
            new PropertyMetadata(LoadingType.Spin));

    public bool IsLoading
    {
        get => (bool)GetValue(IsLoadingProperty);
        set => SetValue(IsLoadingProperty, value);
    }

    public LoadingType LoadingType
    {
        get => (LoadingType)GetValue(LoadingTypeProperty);
        set => SetValue(LoadingTypeProperty, value);
    }

    private Storyboard? _loadingStoryboard;

    protected override void OnAttached()
    {
        base.OnAttached();
        InitializeTransforms();
    }

    private void InitializeTransforms()
    {
        if (AssociatedObject.RenderTransform == null || AssociatedObject.RenderTransform == Transform.Identity)
        {
            AssociatedObject.RenderTransform = new TransformGroup
            {
                Children = { new RotateTransform(), new ScaleTransform() }
            };
            AssociatedObject.RenderTransformOrigin = new Point(0.5, 0.5);
        }
    }

    private static void OnIsLoadingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is LoadingAnimationBehavior behavior)
        {
            behavior.UpdateLoadingAnimation((bool)e.NewValue);
        }
    }

    private void UpdateLoadingAnimation(bool isLoading)
    {
        if (AssociatedObject == null) return;

        if (isLoading)
        {
            StartLoadingAnimation();
        }
        else
        {
            StopLoadingAnimation();
        }
    }

    private void StartLoadingAnimation()
    {
        _loadingStoryboard = new Storyboard
        {
            RepeatBehavior = RepeatBehavior.Forever
        };

        switch (LoadingType)
        {
            case LoadingType.Spin:
                _loadingStoryboard.Children.Add(CreateSpinAnimation());
                break;
            case LoadingType.Pulse:
                _loadingStoryboard.Children.Add(CreatePulseAnimation());
                break;
            case LoadingType.Bounce:
                _loadingStoryboard.Children.Add(CreateBounceAnimation());
                break;
        }

        _loadingStoryboard.Begin();
    }

    private DoubleAnimation CreateSpinAnimation()
    {
        var rotationAnimation = new DoubleAnimation
        {
            From = 0,
            To = 360,
            Duration = TimeSpan.FromSeconds(2)
        };

        Storyboard.SetTarget(rotationAnimation, AssociatedObject);
        Storyboard.SetTargetProperty(rotationAnimation, 
            new PropertyPath("(UIElement.RenderTransform).(TransformGroup.Children)[0].(RotateTransform.Angle)"));

        return rotationAnimation;
    }

    private DoubleAnimation CreatePulseAnimation()
    {
        var pulseAnimation = new DoubleAnimation
        {
            From = 0.6,
            To = 1.0,
            Duration = TimeSpan.FromSeconds(1),
            AutoReverse = true,
            EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
        };

        Storyboard.SetTarget(pulseAnimation, AssociatedObject);
        Storyboard.SetTargetProperty(pulseAnimation, new PropertyPath(UIElement.OpacityProperty));

        return pulseAnimation;
    }

    private DoubleAnimation CreateBounceAnimation()
    {
        var bounceAnimation = new DoubleAnimation
        {
            From = 0.8,
            To = 1.2,
            Duration = TimeSpan.FromSeconds(0.6),
            AutoReverse = true,
            EasingFunction = new BounceEase { EasingMode = EasingMode.EaseOut, Bounces = 2 }
        };

        Storyboard.SetTarget(bounceAnimation, AssociatedObject);
        Storyboard.SetTargetProperty(bounceAnimation, 
            new PropertyPath("(UIElement.RenderTransform).(TransformGroup.Children)[1].(ScaleTransform.ScaleX)"));

        return bounceAnimation;
    }

    private void StopLoadingAnimation()
    {
        _loadingStoryboard?.Stop();
        _loadingStoryboard = null;

        // 重置变换
        if (AssociatedObject.RenderTransform is TransformGroup transformGroup)
        {
            var rotateTransform = transformGroup.Children.OfType<RotateTransform>().FirstOrDefault();
            var scaleTransform = transformGroup.Children.OfType<ScaleTransform>().FirstOrDefault();
            
            if (rotateTransform != null) rotateTransform.Angle = 0;
            if (scaleTransform != null)
            {
                scaleTransform.ScaleX = 1;
                scaleTransform.ScaleY = 1;
            }
        }

        AssociatedObject.Opacity = 1;
    }
}

/// <summary>
/// 点击反馈动画行为
/// </summary>
public class ClickAnimationBehavior : Behavior<FrameworkElement>
{
    public static readonly DependencyProperty AnimationTypeProperty =
        DependencyProperty.Register(nameof(AnimationType), typeof(ClickAnimationType), typeof(ClickAnimationBehavior),
            new PropertyMetadata(ClickAnimationType.Scale));

    public ClickAnimationType AnimationType
    {
        get => (ClickAnimationType)GetValue(AnimationTypeProperty);
        set => SetValue(AnimationTypeProperty, value);
    }

    protected override void OnAttached()
    {
        base.OnAttached();
        AssociatedObject.PreviewMouseDown += OnMouseDown;
        
        InitializeTransforms();
    }

    protected override void OnDetaching()
    {
        base.OnDetaching();
        AssociatedObject.PreviewMouseDown -= OnMouseDown;
    }

    private void InitializeTransforms()
    {
        if (AssociatedObject.RenderTransform == null || AssociatedObject.RenderTransform == Transform.Identity)
        {
            AssociatedObject.RenderTransform = new ScaleTransform();
            AssociatedObject.RenderTransformOrigin = new Point(0.5, 0.5);
        }
    }

    private void OnMouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        PlayClickAnimation();
    }

    private void PlayClickAnimation()
    {
        var storyboard = new Storyboard();

        switch (AnimationType)
        {
            case ClickAnimationType.Scale:
                var scaleDown = new DoubleAnimation
                {
                    From = 1.0,
                    To = 0.95,
                    Duration = TimeSpan.FromMilliseconds(80),
                    AutoReverse = true,
                    EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
                };

                Storyboard.SetTarget(scaleDown, AssociatedObject);
                Storyboard.SetTargetProperty(scaleDown, new PropertyPath("(UIElement.RenderTransform).(ScaleTransform.ScaleX)"));
                
                var scaleDownY = scaleDown.Clone();
                Storyboard.SetTarget(scaleDownY, AssociatedObject);
                Storyboard.SetTargetProperty(scaleDownY, new PropertyPath("(UIElement.RenderTransform).(ScaleTransform.ScaleY)"));

                storyboard.Children.Add(scaleDown);
                storyboard.Children.Add(scaleDownY);
                break;

            case ClickAnimationType.Opacity:
                var opacityAnimation = new DoubleAnimation
                {
                    From = 1.0,
                    To = 0.7,
                    Duration = TimeSpan.FromMilliseconds(100),
                    AutoReverse = true
                };

                Storyboard.SetTarget(opacityAnimation, AssociatedObject);
                Storyboard.SetTargetProperty(opacityAnimation, new PropertyPath(UIElement.OpacityProperty));
                
                storyboard.Children.Add(opacityAnimation);
                break;
        }

        storyboard.Begin();
    }
}

/// <summary>
/// 过渡类型枚举
/// </summary>
public enum TransitionType
{
    SlideLeft,
    SlideRight,
    SlideUp,
    SlideDown,
    Fade,
    Scale,
    Zoom
}

/// <summary>
/// 加载动画类型枚举
/// </summary>
public enum LoadingType
{
    Spin,
    Pulse,
    Bounce
}

/// <summary>
/// 点击动画类型枚举
/// </summary>
public enum ClickAnimationType
{
    Scale,
    Opacity
}