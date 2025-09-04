using FluentAssertions;
using System.Drawing;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using Xunit;
using Zsr.Tuse.UI.Dialogs;

namespace Zsr.Tuse.UI.Tests.Dialogs;

[Collection("WPF Collection")]
public class RegionSelectorDialogTests
{
    [Fact]
    public void RegionSelectorDialog_Should_InitializeFullScreenOverlay()
    {
        // Arrange & Act
        var dialog = new RegionSelectorDialog();
        
        // Assert
        dialog.Should().NotBeNull();
        dialog.WindowStyle.Should().Be(WindowStyle.None);
        dialog.AllowsTransparency.Should().BeTrue();
        dialog.WindowState.Should().Be(WindowState.Maximized);
        dialog.Topmost.Should().BeTrue();
        dialog.ShowInTaskbar.Should().BeFalse();
    }

    [Fact]
    public void RegionSelectorDialog_Should_InitializeWithNoSelectedRegion()
    {
        // Arrange & Act
        var dialog = new RegionSelectorDialog();
        
        // Assert
        dialog.SelectedRegion.Should().Be(Rectangle.Empty);
    }

    [Fact]
    public void RegionSelectorDialog_Should_SupportMouseCapture()
    {
        // Arrange
        var dialog = new RegionSelectorDialog();
        
        // Act & Assert
        // Test mouse capture functionality
        bool canCapture = dialog.CaptureMouse();
        canCapture.Should().BeTrue();
        dialog.ReleaseMouseCapture();
    }

    [Fact]
    public void RegionSelectorDialog_Should_HandleEscapeKey()
    {
        // Arrange
        var dialog = new RegionSelectorDialog();
        
        // Act - 直接调用方法模拟ESC键功能
        dialog.CancelSelection();
        
        // Assert
        dialog.DialogResult.Should().BeFalse();
        dialog.SelectedRegion.Should().Be(Rectangle.Empty);
    }

    [Fact]
    public void RegionSelectorDialog_Should_UpdateSelectedRegionOnMouseDrag()
    {
        // Arrange
        var dialog = new RegionSelectorDialog();
        var startPoint = new System.Windows.Point(100, 100);
        var endPoint = new System.Windows.Point(200, 200);
        
        // Act
        dialog.StartSelection(startPoint);
        dialog.UpdateSelection(endPoint);
        dialog.FinishSelection();
        
        // Assert
        var expectedRegion = new Rectangle(100, 100, 100, 100);
        dialog.SelectedRegion.Should().Be(expectedRegion);
    }

    [Fact]
    public void RegionSelectorDialog_Should_HandleNegativeDragDirection()
    {
        // Arrange
        var dialog = new RegionSelectorDialog();
        var startPoint = new System.Windows.Point(200, 200);
        var endPoint = new System.Windows.Point(100, 100);
        
        // Act
        dialog.StartSelection(startPoint);
        dialog.UpdateSelection(endPoint);
        dialog.FinishSelection();
        
        // Assert
        var expectedRegion = new Rectangle(100, 100, 100, 100);
        dialog.SelectedRegion.Should().Be(expectedRegion);
    }

    [Fact]
    public void RegionSelectorDialog_Should_ResetSelectionOnCancel()
    {
        // Arrange
        var dialog = new RegionSelectorDialog();
        var startPoint = new System.Windows.Point(100, 100);
        var endPoint = new System.Windows.Point(200, 200);
        
        dialog.StartSelection(startPoint);
        dialog.UpdateSelection(endPoint);
        
        // Act
        dialog.CancelSelection();
        
        // Assert
        dialog.SelectedRegion.Should().Be(Rectangle.Empty);
    }

    [Fact]
    public void RegionSelectorDialog_Should_ReturnTrueOnSuccessfulSelection()
    {
        // Arrange
        var dialog = new RegionSelectorDialog();
        var startPoint = new System.Windows.Point(100, 100);
        var endPoint = new System.Windows.Point(200, 200);
        
        // Act
        dialog.StartSelection(startPoint);
        dialog.UpdateSelection(endPoint);
        var result = dialog.FinishSelection();
        
        // Assert
        result.Should().BeTrue();
        dialog.DialogResult.Should().BeTrue();
    }

    [Fact]
    public void RegionSelectorDialog_Should_ReturnFalseOnCancel()
    {
        // Arrange
        var dialog = new RegionSelectorDialog();
        
        // Act
        dialog.CancelSelection();
        
        // Assert
        dialog.DialogResult.Should().BeFalse();
    }

    [Fact]
    public void RegionSelectorDialog_Should_ShowSelectionRectangle()
    {
        // Arrange
        var dialog = new RegionSelectorDialog();
        
        // Act
        dialog.StartSelection(new System.Windows.Point(50, 50));
        dialog.UpdateSelection(new System.Windows.Point(150, 100));
        
        // Assert
        dialog.IsSelecting.Should().BeTrue();
        dialog.SelectionRectangle.Should().NotBeNull();
    }
}