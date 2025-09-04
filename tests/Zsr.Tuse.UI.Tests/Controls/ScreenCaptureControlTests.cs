using FluentAssertions;
using Moq;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Xunit;
using Zsr.Tuse.Application.Services;
using Zsr.Tuse.UI.Controls;
using Zsr.Tuse.UI.Services;
using Zsr.Tuse.UI.ViewModels;

namespace Zsr.Tuse.UI.Tests.Controls;

public class ScreenCaptureControlTests
{
    [Fact]
    public void ScreenCaptureControl_Should_InitializeWithDefaultSettings()
    {
        // Arrange & Act
        var control = new ScreenCaptureControl();
        
        // Assert
        control.Should().NotBeNull();
        var viewModel = control.DataContext as ScreenCaptureViewModel;
        viewModel.Should().NotBeNull();
        viewModel!.DelaySeconds.Should().Be(0);
        viewModel.SelectedCaptureMode.Should().Be("全屏");
    }

    [Fact]
    public void ScreenCaptureControl_Should_ShowCaptureModesCorrectly()
    {
        // Arrange
        var control = new ScreenCaptureControl();
        
        // Act
        control.InitializeComponent();
        
        // Assert
        var fullScreenRadio = control.FindName("FullScreenRadio") as RadioButton;
        var regionRadio = control.FindName("RegionRadio") as RadioButton;
        var windowRadio = control.FindName("WindowRadio") as RadioButton;
        
        fullScreenRadio.Should().NotBeNull();
        regionRadio.Should().NotBeNull();
        windowRadio.Should().NotBeNull();
    }

    [Fact]
    public void ScreenCaptureControl_Should_ShowDelaySettingControl()
    {
        // Arrange
        var control = new ScreenCaptureControl();
        
        // Act
        control.InitializeComponent();
        
        // Assert
        var delayTextBox = control.FindName("DelayTextBox") as TextBox;
        delayTextBox.Should().NotBeNull();
    }

    [Fact]
    public void ScreenCaptureControl_Should_ShowPreviewImageArea()
    {
        // Arrange
        var control = new ScreenCaptureControl();
        
        // Act
        control.InitializeComponent();
        
        // Assert
        var previewImage = control.FindName("PreviewImage") as Image;
        previewImage.Should().NotBeNull();
    }

    [Fact]
    public void ScreenCaptureControl_Should_ShowStartCaptureButton()
    {
        // Arrange
        var control = new ScreenCaptureControl();
        
        // Act
        control.InitializeComponent();
        
        // Assert
        var startButton = control.FindName("StartCaptureButton") as Button;
        startButton.Should().NotBeNull();
        startButton!.Content.Should().Be("开始截图");
    }
}