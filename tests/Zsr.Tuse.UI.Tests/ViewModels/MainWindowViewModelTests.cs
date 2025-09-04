using FluentAssertions;
using Moq;
using Xunit;
using CommunityToolkit.Mvvm.Input;
using Zsr.Tuse.UI.Services;
using Zsr.Tuse.UI.ViewModels;

namespace Zsr.Tuse.UI.Tests.ViewModels;

public class MainWindowViewModelTests
{
    private readonly Mock<IDialogService> _mockDialogService;
    private readonly MainWindowViewModel _viewModel;

    public MainWindowViewModelTests()
    {
        _mockDialogService = new Mock<IDialogService>();
        _viewModel = new MainWindowViewModel(_mockDialogService.Object);
    }

    [Fact]
    public void Constructor_ShouldSetDefaultWindowTitle()
    {
        // Arrange & Act (done in constructor)
        
        // Assert
        _viewModel.WindowTitle.Should().Be("屏幕自动化工具 - Zsr.Tuse");
    }

    [Fact]
    public void Constructor_ShouldInitializeWithDefaultView()
    {
        // Arrange & Act (done in constructor)
        
        // Assert
        _viewModel.CurrentView.Should().NotBeNull();
        _viewModel.CurrentView.Should().BeOfType<ScreenCaptureViewModel>();
    }

    [Fact]
    public void Constructor_ShouldSetDefaultStatusText()
    {
        // Arrange & Act (done in constructor)
        
        // Assert
        _viewModel.StatusText.Should().Be("就绪");
    }

    [Fact]
    public void ScreenCaptureCommand_ShouldSwitchCurrentViewToScreenCaptureViewModel()
    {
        // Arrange
        _viewModel.CurrentView = null;
        
        // Act
        _viewModel.ScreenCaptureCommand.Execute(null);
        
        // Assert
        _viewModel.CurrentView.Should().NotBeNull();
        _viewModel.CurrentView.Should().BeOfType<ScreenCaptureViewModel>();
        _viewModel.StatusText.Should().Be("切换到屏幕截图");
    }

    [Fact]
    public void FontBuilderCommand_ShouldSwitchCurrentViewToFontBuilderViewModel()
    {
        // Arrange
        _viewModel.CurrentView = null;
        
        // Act
        _viewModel.FontBuilderCommand.Execute(null);
        
        // Assert
        _viewModel.CurrentView.Should().NotBeNull();
        _viewModel.CurrentView.Should().BeOfType<FontBuilderViewModel>();
        _viewModel.StatusText.Should().Be("切换到字库构建");
    }

    [Fact]
    public void TextSearchCommand_ShouldSwitchCurrentViewToTextSearchViewModel()
    {
        // Arrange
        _viewModel.CurrentView = null;
        
        // Act
        _viewModel.TextSearchCommand.Execute(null);
        
        // Assert
        _viewModel.CurrentView.Should().NotBeNull();
        _viewModel.CurrentView.Should().BeOfType<TextSearchViewModel>();
        _viewModel.StatusText.Should().Be("切换到文字搜索");
    }

    [Fact]
    public async Task ExitCommand_WhenConfirmed_ShouldCallDialogService()
    {
        // Arrange
        _mockDialogService.Setup(x => x.ShowConfirmationAsync("确定要退出应用程序吗？"))
            .ReturnsAsync(true);
        
        // Act
        await ((IAsyncRelayCommand)_viewModel.ExitCommand).ExecuteAsync(null);
        
        // Assert
        _mockDialogService.Verify(x => x.ShowConfirmationAsync("确定要退出应用程序吗？"), Times.Once);
    }

    [Fact]
    public async Task ExitCommand_WhenNotConfirmed_ShouldCallDialogServiceButNotExit()
    {
        // Arrange
        _mockDialogService.Setup(x => x.ShowConfirmationAsync("确定要退出应用程序吗？"))
            .ReturnsAsync(false);
        
        // Act
        await ((IAsyncRelayCommand)_viewModel.ExitCommand).ExecuteAsync(null);
        
        // Assert
        _mockDialogService.Verify(x => x.ShowConfirmationAsync("确定要退出应用程序吗？"), Times.Once);
        // Note: We removed System.Environment.Exit for testability
    }

    [Theory]
    [InlineData("ScreenCapture", typeof(ScreenCaptureViewModel))]
    [InlineData("FontBuilder", typeof(FontBuilderViewModel))]
    [InlineData("TextSearch", typeof(TextSearchViewModel))]
    public void SelectedFunction_WhenSet_ShouldUpdateCurrentView(string functionName, Type expectedViewModelType)
    {
        // Arrange
        _viewModel.CurrentView = null;
        
        // Act
        _viewModel.SelectedFunction = functionName;
        
        // Assert
        _viewModel.CurrentView.Should().NotBeNull();
        _viewModel.CurrentView.Should().BeOfType(expectedViewModelType);
    }

    [Fact]
    public void SelectedFunction_WhenSetToNullOrEmpty_ShouldNotUpdateCurrentView()
    {
        // Arrange
        var originalView = _viewModel.CurrentView;
        
        // Act
        _viewModel.SelectedFunction = null;
        
        // Assert
        _viewModel.CurrentView.Should().Be(originalView);
        
        // Act
        _viewModel.SelectedFunction = string.Empty;
        
        // Assert
        _viewModel.CurrentView.Should().Be(originalView);
    }
}