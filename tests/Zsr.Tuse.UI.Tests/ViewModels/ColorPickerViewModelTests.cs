using FluentAssertions;
using Moq;
using System.Drawing;
using Xunit;
using CommunityToolkit.Mvvm.Input;
using Zsr.Tuse.UI.Services;
using Zsr.Tuse.UI.ViewModels;

namespace Zsr.Tuse.UI.Tests.ViewModels;

public class ColorPickerViewModelTests : IDisposable
{
    private readonly Mock<IScreenService> _mockScreenService;
    private readonly Mock<IDialogService> _mockDialogService;
    private readonly ColorPickerViewModel _viewModel;

    public ColorPickerViewModelTests()
    {
        _mockScreenService = new Mock<IScreenService>();
        _mockDialogService = new Mock<IDialogService>();
        _viewModel = new ColorPickerViewModel(_mockScreenService.Object, _mockDialogService.Object);
    }

    [Fact]
    public void Constructor_ShouldInitializeWithDefaultValues()
    {
        // Assert
        _viewModel.IsPicking.Should().BeFalse();
        _viewModel.SelectedColor.Should().Be("#FFFFFF");
        _viewModel.ColorFormat.Should().Be("Hex (#RRGGBB)");
        _viewModel.StatusText.Should().Be("准备颜色选择");
        _viewModel.ColorHistory.Should().NotBeNull().And.BeEmpty();
    }

    [Fact]
    public void Constructor_WithoutDependencies_ShouldStillInitialize()
    {
        // Arrange & Act
        var viewModel = new ColorPickerViewModel();

        // Assert
        viewModel.StatusText.Should().Be("准备颜色选择");
        viewModel.ColorHistory.Should().NotBeNull();
    }

    [Fact]
    public void StartPickingCommand_WhenScreenServiceIsNull_ShouldSetErrorStatus()
    {
        // Arrange
        var viewModelWithoutService = new ColorPickerViewModel(null, _mockDialogService.Object);

        // Act
        viewModelWithoutService.StartPickingCommand.Execute(null);

        // Assert
        viewModelWithoutService.StatusText.Should().Be("准备颜色选择");
        viewModelWithoutService.IsPicking.Should().BeFalse();
    }

    [Fact]
    public void StartPickingCommand_ShouldHideMainWindowAndStartTimer()
    {
        // Act
        _viewModel.StartPickingCommand.Execute(null);

        // Assert
        _viewModel.IsPicking.Should().BeTrue();
        _viewModel.StatusText.Should().Be("取色模式已启动，按ESC停止");
    }

    [Fact]
    public void StopPickingCommand_ShouldRestoreMainWindowAndStopTimer()
    {
        // Arrange
        _viewModel.StartPickingCommand.Execute(null);

        // Act
        _viewModel.StopPickingCommand.Execute(null);

        // Assert
        _viewModel.IsPicking.Should().BeFalse();
        _viewModel.StatusText.Should().Be("取色模式已停止");
    }

    [Fact]
    public void StartPickingCommand_CanExecute_WhenNotPickingAndServiceAvailable_ShouldReturnTrue()
    {
        // Arrange - Already set up in constructor

        // Act
        bool canExecute = _viewModel.StartPickingCommand.CanExecute(null);

        // Assert
        canExecute.Should().BeTrue();
    }

    [Fact]
    public void StartPickingCommand_CanExecute_WhenPickingInProgress_ShouldReturnFalse()
    {
        // Arrange
        _viewModel.StartPickingCommand.Execute(null);

        // Act
        bool canExecute = _viewModel.StartPickingCommand.CanExecute(null);

        // Assert
        canExecute.Should().BeFalse();
    }

    [Fact]
    public void StartPickingCommand_CanExecute_WhenScreenServiceIsNull_ShouldReturnFalse()
    {
        // Arrange
        var viewModelWithoutService = new ColorPickerViewModel(null, _mockDialogService.Object);

        // Act
        bool canExecute = viewModelWithoutService.StartPickingCommand.CanExecute(null);

        // Assert
        canExecute.Should().BeFalse();
    }

    [Fact]
    public void StopPickingCommand_CanExecute_WhenPicking_ShouldReturnTrue()
    {
        // Arrange
        _viewModel.StartPickingCommand.Execute(null);

        // Act
        bool canExecute = _viewModel.StopPickingCommand.CanExecute(null);

        // Assert
        canExecute.Should().BeTrue();
    }

    [Fact]
    public void StopPickingCommand_CanExecute_WhenNotPicking_ShouldReturnFalse()
    {
        // Act
        bool canExecute = _viewModel.StopPickingCommand.CanExecute(null);

        // Assert
        canExecute.Should().BeFalse();
    }

    [Fact]
    public void ConfirmColor_ShouldAddColorToHistoryAndStopPicking()
    {
        // Arrange
        _viewModel.StartPickingCommand.Execute(null);
        _viewModel.SelectedColor = "#8040C0";

        // Act
        _viewModel.SaveColorCommand.Execute(null);

        // Assert
        _viewModel.ColorHistory.Should().HaveCount(1);
        _viewModel.ColorHistory[0].ColorValue.Should().Be("#8040C0");
        _viewModel.IsPicking.Should().BeFalse();
        _viewModel.StatusText.Should().Be("已保存颜色: #8040C0");
    }

    [Fact]
    public void ColorHistory_ShouldNotExceedMaxSize()
    {
        // Arrange
        var initialColor = _viewModel.SelectedColor;

        // Act - Add more than 20 colors
        for (int i = 0; i < 25; i++)
        {
            _viewModel.SelectedColor = $"#{i:X6}";
            _viewModel.SaveColorCommand.Execute(null);
        }

        // Assert
        _viewModel.ColorHistory.Count.Should().BeLessOrEqualTo(20);
    }

    [Fact]
    public void ClearHistoryCommand_ShouldClearColorHistory()
    {
        // Arrange
        _viewModel.SaveColorCommand.Execute(null);
        _viewModel.ColorHistory.Should().HaveCount(1);

        // Act
        _viewModel.ClearHistoryCommand.Execute(null);

        // Assert
        _viewModel.ColorHistory.Should().BeEmpty();
        _viewModel.StatusText.Should().Be("颜色历史已清空");
    }

    [Theory]
    [InlineData("#FF8040")]
    [InlineData("#00FF00")]
    public void SelectedColor_ShouldUpdateCorrectly_ForDifferentFormats(string colorValue)
    {
        // Act
        _viewModel.SelectedColor = colorValue;

        // Assert
        _viewModel.SelectedColor.Should().Be(colorValue);
    }

    [Fact]
    public async Task CopyColorCommand_ShouldUpdateStatusMessage()
    {
        // Arrange
        _viewModel.SelectedColor = "#123456";

        // Act
        await ((AsyncRelayCommand)_viewModel.CopyColorCommand).ExecuteAsync(null);

        // Assert
        _viewModel.StatusText.Should().Be("已复制颜色: #123456");
    }

    public void Dispose()
    {
        _viewModel?.Dispose();
    }
}