using FluentAssertions;
using System.Windows.Controls;
using Xunit;
using Zsr.Tuse.UI.Controls;
using Zsr.Tuse.UI.ViewModels;

namespace Zsr.Tuse.UI.Tests.Controls;

public class FontBuilderControlTests
{
    [Fact]
    public void FontBuilderControl_Should_InitializeWithDefaultSettings()
    {
        // Arrange & Act
        var control = new FontBuilderControl();
        
        // Assert
        control.Should().NotBeNull();
        var viewModel = control.DataContext as FontBuilderViewModel;
        viewModel.Should().NotBeNull();
        viewModel!.Characters.Should().BeEmpty();
        viewModel.OutputPath.Should().NotBeEmpty();
    }

    [Fact]
    public void FontBuilderControl_Should_ShowImageSelectionControls()
    {
        // Arrange
        var control = new FontBuilderControl();
        
        // Act
        control.InitializeComponent();
        
        // Assert
        var imagePathTextBox = control.FindName("ImagePathTextBox") as TextBox;
        var browseImageButton = control.FindName("BrowseImageButton") as Button;
        
        imagePathTextBox.Should().NotBeNull();
        browseImageButton.Should().NotBeNull();
        browseImageButton!.Content.Should().Be("浏览图片...");
    }

    [Fact]
    public void FontBuilderControl_Should_ShowCharacterInputControls()
    {
        // Arrange
        var control = new FontBuilderControl();
        
        // Act
        control.InitializeComponent();
        
        // Assert
        var charactersTextBox = control.FindName("CharactersTextBox") as TextBox;
        charactersTextBox.Should().NotBeNull();
    }

    [Fact]
    public void FontBuilderControl_Should_ShowOutputControls()
    {
        // Arrange
        var control = new FontBuilderControl();
        
        // Act
        control.InitializeComponent();
        
        // Assert
        var outputPathTextBox = control.FindName("OutputPathTextBox") as TextBox;
        var browseOutputButton = control.FindName("BrowseOutputButton") as Button;
        var buildFontButton = control.FindName("BuildFontButton") as Button;
        
        outputPathTextBox.Should().NotBeNull();
        browseOutputButton.Should().NotBeNull();
        buildFontButton.Should().NotBeNull();
        buildFontButton!.Content.Should().Be("构建字库");
    }

    [Fact]
    public void FontBuilderControl_Should_ShowImagePreviewArea()
    {
        // Arrange
        var control = new FontBuilderControl();
        
        // Act
        control.InitializeComponent();
        
        // Assert
        var previewImage = control.FindName("PreviewImage") as Image;
        previewImage.Should().NotBeNull();
    }

    [Fact]
    public void FontBuilderControl_Should_ShowProgressIndicator()
    {
        // Arrange
        var control = new FontBuilderControl();
        
        // Act
        control.InitializeComponent();
        
        // Assert
        var progressBar = control.FindName("ProgressBar") as ProgressBar;
        progressBar.Should().NotBeNull();
    }
}