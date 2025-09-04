using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Animation;
using FluentAssertions;
using Xunit;
using Zsr.Tuse.UI.Controls;

namespace Zsr.Tuse.UI.Tests.Controls
{
    [Collection("WpfTestCollection")]
    public class AnimatedProgressBarTests
    {
        [Fact]
        public void AnimatedProgressBar_Should_InitializeCorrectly()
        {
            // Arrange & Act
            var progressBar = new AnimatedProgressBar();
            
            // Assert
            progressBar.Should().NotBeNull();
            progressBar.Progress.Should().Be(0.0);
            progressBar.MinProgress.Should().Be(0.0);
            progressBar.MaxProgress.Should().Be(1.0);
            progressBar.AnimationDuration.Should().Be(TimeSpan.FromMilliseconds(300));
            progressBar.ProgressStyle.Should().Be(ProgressBarStyle.Linear);
        }
        
        [Fact]
        public void AnimatedProgressBar_Should_ValidateProgressRange()
        {
            // Arrange
            var progressBar = new AnimatedProgressBar();
            
            // Act & Assert
            progressBar.Progress = -0.1;
            progressBar.Progress.Should().Be(0.0, "Progress should be clamped to minimum");
            
            progressBar.Progress = 1.5;
            progressBar.Progress.Should().Be(1.0, "Progress should be clamped to maximum");
        }
        
        [Fact]
        public void AnimatedProgressBar_Should_SupportCustomRange()
        {
            // Arrange
            var progressBar = new AnimatedProgressBar
            {
                MinProgress = 10.0,
                MaxProgress = 100.0
            };
            
            // Act
            progressBar.Progress = 50.0;
            
            // Assert
            progressBar.Progress.Should().Be(50.0);
            progressBar.ProgressPercentage.Should().BeApproximately(0.444, 0.01); // (50-10)/(100-10) ≈ 0.444
        }
        
        [Fact]
        public async Task AnimatedProgressBar_Should_AnimateProgressChanges()
        {
            // Arrange
            var progressBar = new AnimatedProgressBar
            {
                AnimationDuration = TimeSpan.FromMilliseconds(100)
            };
            
            var animationCompleted = false;
            progressBar.ProgressAnimationCompleted += (s, e) => animationCompleted = true;
            
            // Act
            progressBar.SetProgress(0.5, true);
            
            // Wait for animation to complete
            await Task.Delay(150);
            
            // Assert
            progressBar.Progress.Should().Be(0.5);
            animationCompleted.Should().BeTrue();
        }
        
        [Fact]
        public void AnimatedProgressBar_Should_SetProgressWithoutAnimation()
        {
            // Arrange
            var progressBar = new AnimatedProgressBar();
            
            var animationCompleted = false;
            progressBar.ProgressAnimationCompleted += (s, e) => animationCompleted = true;
            
            // Act
            progressBar.SetProgress(0.75, false);
            
            // Assert
            progressBar.Progress.Should().Be(0.75);
            animationCompleted.Should().BeFalse();
        }
        
        [Fact]
        public void AnimatedProgressBar_Should_SupportDifferentStyles()
        {
            // Arrange & Act
            var linearBar = new AnimatedProgressBar { ProgressStyle = ProgressBarStyle.Linear };
            var circularBar = new AnimatedProgressBar { ProgressStyle = ProgressBarStyle.Circular };
            var segmentedBar = new AnimatedProgressBar { ProgressStyle = ProgressBarStyle.Segmented };
            
            // Assert
            linearBar.ProgressStyle.Should().Be(ProgressBarStyle.Linear);
            circularBar.ProgressStyle.Should().Be(ProgressBarStyle.Circular);
            segmentedBar.ProgressStyle.Should().Be(ProgressBarStyle.Segmented);
        }
        
        [Fact]
        public void AnimatedProgressBar_Should_SupportIndeterminateMode()
        {
            // Arrange
            var progressBar = new AnimatedProgressBar();
            
            // Act
            progressBar.IsIndeterminate = true;
            
            // Assert
            progressBar.IsIndeterminate.Should().BeTrue();
            // In indeterminate mode, progress animation should be running
            progressBar.IsProgressAnimationRunning.Should().BeTrue();
        }
        
        [Fact]
        public void AnimatedProgressBar_Should_HandleStatusTextBinding()
        {
            // Arrange
            var progressBar = new AnimatedProgressBar();
            
            // Act
            progressBar.StatusText = "Loading...";
            progressBar.ShowStatusText = true;
            
            // Assert
            progressBar.StatusText.Should().Be("Loading...");
            progressBar.ShowStatusText.Should().BeTrue();
        }
        
        [Fact]
        public void AnimatedProgressBar_Should_SupportCustomEasing()
        {
            // Arrange
            var progressBar = new AnimatedProgressBar();
            var customEasing = new CubicEase { EasingMode = EasingMode.EaseInOut };
            
            // Act
            progressBar.EasingFunction = customEasing;
            
            // Assert
            progressBar.EasingFunction.Should().BeSameAs(customEasing);
        }
        
        [Fact]
        public void AnimatedProgressBar_Should_CalculateProgressPercentageCorrectly()
        {
            // Arrange
            var progressBar = new AnimatedProgressBar
            {
                MinProgress = 0.0,
                MaxProgress = 100.0
            };
            
            // Test different progress values
            var testCases = new[]
            {
                (progress: 0.0, expected: 0.0),
                (progress: 25.0, expected: 0.25),
                (progress: 50.0, expected: 0.5),
                (progress: 75.0, expected: 0.75),
                (progress: 100.0, expected: 1.0)
            };
            
            foreach (var (progress, expected) in testCases)
            {
                // Act
                progressBar.Progress = progress;
                
                // Assert
                progressBar.ProgressPercentage.Should().BeApproximately(expected, 0.001, 
                    $"Progress {progress} should result in {expected} percentage");
            }
        }
        
        [Fact]
        public void AnimatedProgressBar_Should_RaisePropertyChangedEvents()
        {
            // Arrange
            var progressBar = new AnimatedProgressBar();
            var progressChanged = false;
            var statusChanged = false;
            
            progressBar.ProgressChanged += (s, e) => progressChanged = true;
            progressBar.StatusTextChanged += (s, e) => statusChanged = true;
            
            // Act
            progressBar.Progress = 0.5;
            progressBar.StatusText = "50% Complete";
            
            // Assert
            progressChanged.Should().BeTrue();
            statusChanged.Should().BeTrue();
        }
        
        [Fact]
        public void AnimatedProgressBar_Should_SupportProgressSteps()
        {
            // Arrange
            var progressBar = new AnimatedProgressBar
            {
                ProgressSteps = 10
            };
            
            // Act
            progressBar.Progress = 0.33; // Should snap to nearest step
            
            // Assert
            // With 10 steps, 0.33 should snap to 0.3 (3/10)
            progressBar.Progress.Should().BeApproximately(0.3, 0.01);
        }
        
        [Fact]
        public async Task AnimatedProgressBar_Should_HandleRapidProgressUpdates()
        {
            // Arrange
            var progressBar = new AnimatedProgressBar
            {
                AnimationDuration = TimeSpan.FromMilliseconds(50)
            };
            
            // Act - Rapid updates
            for (int i = 0; i <= 10; i++)
            {
                progressBar.SetProgress(i / 10.0, true);
                await Task.Delay(10); // Faster than animation duration
            }
            
            // Wait for final animation
            await Task.Delay(100);
            
            // Assert
            progressBar.Progress.Should().Be(1.0);
        }
        
        [Fact]
        public void AnimatedProgressBar_Should_SupportThemeCustomization()
        {
            // Arrange
            var progressBar = new AnimatedProgressBar();
            
            // Act
            progressBar.ProgressBrush = System.Windows.Media.Brushes.Blue;
            progressBar.BackgroundBrush = System.Windows.Media.Brushes.LightGray;
            progressBar.BorderBrush = System.Windows.Media.Brushes.DarkGray;
            
            // Assert
            progressBar.ProgressBrush.Should().Be(System.Windows.Media.Brushes.Blue);
            progressBar.BackgroundBrush.Should().Be(System.Windows.Media.Brushes.LightGray);
            progressBar.BorderBrush.Should().Be(System.Windows.Media.Brushes.DarkGray);
        }
    }
}