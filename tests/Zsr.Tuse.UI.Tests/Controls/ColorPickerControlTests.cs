using FluentAssertions;
using System.Windows.Controls;
using Xunit;
using Zsr.Tuse.UI.Controls;
using Zsr.Tuse.UI.ViewModels;

namespace Zsr.Tuse.UI.Tests.Controls;

public class ColorPickerControlTests
{
    [Fact]
    public void ColorPickerControl_Should_InitializeWithDefaultSettings()
    {
        // Arrange & Act
        var control = new ColorPickerControl();
        
        // Assert
        control.Should().NotBeNull();
        var viewModel = control.DataContext as ColorPickerViewModel;
        viewModel.Should().NotBeNull();
        viewModel!.SelectedColor.Should().NotBeEmpty();
    }

    [Fact]
    public void ColorPickerControl_Should_ShowColorInputControls()
    {
        // Arrange
        var control = new ColorPickerControl();
        
        // Act
        control.InitializeComponent();
        
        // Assert
        var colorTextBox = control.FindName("ColorTextBox") as TextBox;
        var pickColorButton = control.FindName("PickColorButton") as Button;
        
        colorTextBox.Should().NotBeNull();
        pickColorButton.Should().NotBeNull();
        pickColorButton!.Content.Should().Be("屏幕取色");
    }

    [Fact]
    public void ColorPickerControl_Should_ShowColorPreview()
    {
        // Arrange
        var control = new ColorPickerControl();
        
        // Act
        control.InitializeComponent();
        
        // Assert
        var colorPreviewRectangle = control.FindName("ColorPreview") as Border;
        colorPreviewRectangle.Should().NotBeNull();
    }

    [Fact]
    public void ColorPickerControl_Should_ShowFormatOptions()
    {
        // Arrange
        var control = new ColorPickerControl();
        
        // Act
        control.InitializeComponent();
        
        // Assert
        var formatComboBox = control.FindName("FormatComboBox") as ComboBox;
        formatComboBox.Should().NotBeNull();
    }

    [Fact]
    public void ColorPickerControl_Should_ShowToleranceSlider()
    {
        // Arrange
        var control = new ColorPickerControl();
        
        // Act
        control.InitializeComponent();
        
        // Assert
        var toleranceSlider = control.FindName("ToleranceSlider") as Slider;
        toleranceSlider.Should().NotBeNull();
    }

    [Fact]
    public void ColorPickerControl_Should_ShowColorHistory()
    {
        // Arrange
        var control = new ColorPickerControl();
        
        // Act
        control.InitializeComponent();
        
        // Assert
        var historyListBox = control.FindName("ColorHistoryListBox") as ListBox;
        historyListBox.Should().NotBeNull();
    }
}