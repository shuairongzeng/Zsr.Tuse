using FluentAssertions;
using System.Windows.Controls;
using Xunit;
using Zsr.Tuse.UI.Controls;
using Zsr.Tuse.UI.ViewModels;

namespace Zsr.Tuse.UI.Tests.Controls;

public class TextSearchControlTests
{
    [Fact]
    public void TextSearchControl_Should_InitializeWithDefaultSettings()
    {
        // Arrange & Act
        var control = new TextSearchControl();
        
        // Assert
        control.Should().NotBeNull();
        var viewModel = control.DataContext as TextSearchViewModel;
        viewModel.Should().NotBeNull();
        viewModel!.SearchText.Should().BeEmpty();
        viewModel.FontPath.Should().NotBeEmpty();
    }

    [Fact]
    public void TextSearchControl_Should_ShowSearchInputControls()
    {
        // Arrange
        var control = new TextSearchControl();
        
        // Act
        control.InitializeComponent();
        
        // Assert
        var searchTextBox = control.FindName("SearchTextBox") as TextBox;
        var fontPathTextBox = control.FindName("FontPathTextBox") as TextBox;
        var browseFontButton = control.FindName("BrowseFontButton") as Button;
        
        searchTextBox.Should().NotBeNull();
        fontPathTextBox.Should().NotBeNull();
        browseFontButton.Should().NotBeNull();
        browseFontButton!.Content.Should().Be("浏览字库...");
    }

    [Fact]
    public void TextSearchControl_Should_ShowSearchAreaControls()
    {
        // Arrange
        var control = new TextSearchControl();
        
        // Act
        control.InitializeComponent();
        
        // Assert
        var xTextBox = control.FindName("XTextBox") as TextBox;
        var yTextBox = control.FindName("YTextBox") as TextBox;
        var widthTextBox = control.FindName("WidthTextBox") as TextBox;
        var heightTextBox = control.FindName("HeightTextBox") as TextBox;
        var selectAreaButton = control.FindName("SelectAreaButton") as Button;
        
        xTextBox.Should().NotBeNull();
        yTextBox.Should().NotBeNull();
        widthTextBox.Should().NotBeNull();
        heightTextBox.Should().NotBeNull();
        selectAreaButton.Should().NotBeNull();
        selectAreaButton!.Content.Should().Be("选择区域");
    }

    [Fact]
    public void TextSearchControl_Should_ShowSearchConfigControls()
    {
        // Arrange
        var control = new TextSearchControl();
        
        // Act
        control.InitializeComponent();
        
        // Assert
        var similaritySlider = control.FindName("SimilaritySlider") as Slider;
        var colorTextBox = control.FindName("ColorTextBox") as TextBox;
        
        similaritySlider.Should().NotBeNull();
        colorTextBox.Should().NotBeNull();
    }

    [Fact]
    public void TextSearchControl_Should_ShowSearchButton()
    {
        // Arrange
        var control = new TextSearchControl();
        
        // Act
        control.InitializeComponent();
        
        // Assert
        var searchButton = control.FindName("SearchButton") as Button;
        searchButton.Should().NotBeNull();
        searchButton!.Content.Should().Be("开始搜索");
    }

    [Fact]
    public void TextSearchControl_Should_ShowResultsArea()
    {
        // Arrange
        var control = new TextSearchControl();
        
        // Act
        control.InitializeComponent();
        
        // Assert
        var resultsListView = control.FindName("ResultsListView") as ListView;
        resultsListView.Should().NotBeNull();
    }
}