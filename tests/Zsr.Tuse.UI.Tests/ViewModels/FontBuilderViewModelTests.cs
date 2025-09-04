using FluentAssertions;
using Moq;
using System.IO;
using Xunit;
using CommunityToolkit.Mvvm.Input;
using Zsr.Tuse.Application.DTOs;
using Zsr.Tuse.Application.Services;
using Zsr.Tuse.UI.Services;
using Zsr.Tuse.UI.ViewModels;

namespace Zsr.Tuse.UI.Tests.ViewModels;

public class FontBuilderViewModelTests
{
    private readonly Mock<IAutomationApplicationService> _mockAutomationService;
    private readonly Mock<IDialogService> _mockDialogService;
    private readonly Mock<IFileService> _mockFileService;
    private readonly FontBuilderViewModel _viewModel;
    private readonly string _testImagePath;

    public FontBuilderViewModelTests()
    {
        _mockAutomationService = new Mock<IAutomationApplicationService>();
        _mockDialogService = new Mock<IDialogService>();
        _mockFileService = new Mock<IFileService>();
        _viewModel = new FontBuilderViewModel(_mockAutomationService.Object, _mockDialogService.Object, _mockFileService.Object);

        // Create a temporary test image file
        _testImagePath = Path.GetTempFileName();
        File.WriteAllText(_testImagePath, "test"); // Create a dummy file
        File.Move(_testImagePath, _testImagePath + ".png");
        _testImagePath = _testImagePath + ".png";
    }

    [Fact]
    public void Constructor_ShouldInitializeWithDefaultValues()
    {
        // Assert
        _viewModel.Characters.Should().BeEmpty();
        _viewModel.IsBuilding.Should().BeFalse();
        _viewModel.BuildResult.Should().Be(string.Empty);
        _viewModel.StatusText.Should().Be("准备构建字库");
    }

    [Fact]
    public void Constructor_WithoutDependencies_ShouldStillInitialize()
    {
        // Arrange & Act
        var viewModel = new FontBuilderViewModel();

        // Assert
        viewModel.StatusText.Should().Be("准备构建字库");
        viewModel.BuildResult.Should().Be(string.Empty);
    }

    [Fact]
    public void BrowseImageCommand_WithValidFile_ShouldUpdateImagePath()
    {
        // Act
        _viewModel.BrowseImageCommand.Execute(_testImagePath);

        // Assert
        _viewModel.ImagePath.Should().Be(_testImagePath);
        _viewModel.StatusText.Should().Be("图片已加载");
    }

    [Fact]
    public void BrowseImageCommand_WithInvalidExtension_ShouldShowError()
    {
        // Arrange
        var invalidFile = Path.GetTempFileName() + ".txt";
        File.WriteAllText(invalidFile, "test");

        try
        {
            // Act
            _viewModel.BrowseImageCommand.Execute(invalidFile);

            // Assert
            _viewModel.ImagePath.Should().BeNull();
            _viewModel.StatusText.Should().Be("不支持的图片格式");
        }
        finally
        {
            if (File.Exists(invalidFile))
                File.Delete(invalidFile);
        }
    }

    [Fact]
    public void BrowseImageCommand_WithNonExistentFile_ShouldShowError()
    {
        // Arrange
        var nonExistentFile = "non_existent_file.png";

        // Act
        _viewModel.BrowseImageCommand.Execute(nonExistentFile);

        // Assert
        _viewModel.ImagePath.Should().BeNull();
        _viewModel.StatusText.Should().Be("文件不存在");
    }

    [Fact]
    public void BrowseImageCommand_WithNullOrEmpty_ShouldNotUpdate()
    {
        // Arrange
        var originalPath = _viewModel.ImagePath;

        // Act
        _viewModel.BrowseImageCommand.Execute(null);
        _viewModel.BrowseImageCommand.Execute(string.Empty);

        // Assert
        _viewModel.ImagePath.Should().Be(originalPath);
    }

    [Fact]
    public async Task SelectImageCommand_WhenFileServiceIsNull_ShouldShowError()
    {
        // Arrange
        var viewModelWithoutFileService = new FontBuilderViewModel(_mockAutomationService.Object, _mockDialogService.Object, null);

        // Act
        await ((AsyncRelayCommand)viewModelWithoutFileService.BrowseImageCommand).ExecuteAsync(null);

        // Assert
        viewModelWithoutFileService.StatusText.Should().Be("文件服务未初始化");
    }

    [Fact]
    public async Task SelectImageCommand_WhenFileSelected_ShouldUpdateImagePath()
    {
        // Arrange
        _mockFileService.Setup(x => x.OpenFileAsync("图片文件|*.png;*.jpg;*.jpeg;*.bmp"))
            .ReturnsAsync(_testImagePath);

        // Act
        await ((AsyncRelayCommand)_viewModel.BrowseImageCommand).ExecuteAsync(null);

        // Assert
        _viewModel.ImagePath.Should().Be(_testImagePath);
        _mockFileService.Verify(x => x.OpenFileAsync("图片文件|*.png;*.jpg;*.jpeg;*.bmp"), Times.Once);
    }

    [Fact]
    public async Task SelectOutputCommand_WhenFileSelected_ShouldUpdateOutputPath()
    {
        // Arrange
        var expectedOutputPath = "test_output.json";
        _mockFileService.Setup(x => x.SaveFileAsync("JSON文件|*.json", "my_font.json"))
            .ReturnsAsync(expectedOutputPath);

        // Act
        await ((AsyncRelayCommand)_viewModel.BrowseOutputCommand).ExecuteAsync(null);

        // Assert
        _viewModel.OutputPath.Should().Be(expectedOutputPath);
        _viewModel.StatusText.Should().Be("输出路径已设置");
        _mockFileService.Verify(x => x.SaveFileAsync("JSON文件|*.json", "my_font.json"), Times.Once);
    }

    [Fact]
    public async Task BuildFontCommand_WhenParametersAreMissing_ShouldShowWarningDialog()
    {
        // Arrange - No parameters set

        // Act
        await ((AsyncRelayCommand)_viewModel.BuildFontCommand).ExecuteAsync(null);

        // Assert
        _mockDialogService.Verify(x => x.ShowWarningAsync("参数缺失", "请确保已设置源图片、字符集和输出路径"), Times.Once);
    }

    [Fact]
    public async Task BuildFontCommand_WhenAutomationServiceIsNull_ShouldShowWarningDialog()
    {
        // Arrange
        var viewModelWithoutService = new FontBuilderViewModel(null, _mockDialogService.Object, _mockFileService.Object);
        viewModelWithoutService.BrowseImageCommand.Execute(_testImagePath);
        viewModelWithoutService.Characters = "测试";

        // Act
        await ((AsyncRelayCommand)viewModelWithoutService.BuildFontCommand).ExecuteAsync(null);

        // Assert
        _mockDialogService.Verify(x => x.ShowWarningAsync("参数缺失", "请确保已设置源图片、字符集和输出路径"), Times.Once);
    }

    [Fact]
    public async Task BuildFontCommand_ShouldCallAutomationServiceWithCorrectParameters()
    {
        // Arrange
        _viewModel.BrowseImageCommand.Execute(_testImagePath);
        _viewModel.Characters = "测试字符";
        _viewModel.OutputPath = "output.json";

        var expectedResult = FontBuildResultDto.Success(4, "output.json", 1000);
        _mockAutomationService.Setup(x => x.BuildFontLibraryAsync(It.IsAny<FontBuildRequestDto>()))
            .ReturnsAsync(expectedResult);

        // Act
        await ((AsyncRelayCommand)_viewModel.BuildFontCommand).ExecuteAsync(null);

        // Assert
        _mockAutomationService.Verify(x => x.BuildFontLibraryAsync(It.Is<FontBuildRequestDto>(req =>
            req.ImagePath == _testImagePath &&
            req.CharacterSet == "测试字符" &&
            req.OutputPath == "output.json")), Times.Once);
    }

    [Fact]
    public async Task BuildFontCommand_OnSuccess_ShouldShowSuccessDialogAndUpdateStatus()
    {
        // Arrange
        _viewModel.BrowseImageCommand.Execute(_testImagePath);
        _viewModel.Characters = "测试";
        
        var successResult = FontBuildResultDto.Success(4, "output.json", 1500);
        _mockAutomationService.Setup(x => x.BuildFontLibraryAsync(It.IsAny<FontBuildRequestDto>()))
            .ReturnsAsync(successResult);

        // Act
        await ((AsyncRelayCommand)_viewModel.BuildFontCommand).ExecuteAsync(null);

        // Assert
        _viewModel.BuildResult.Should().Be("构建完成，共处理 4 个字符");
        _viewModel.StatusText.Should().Be("字库构建成功，耗时 1500ms");
        
        _mockDialogService.Verify(x => x.ShowSuccessAsync("构建成功", 
            It.Is<string>(msg => msg.Contains("output.json") && msg.Contains("4 个字符") && msg.Contains("1500ms"))), Times.Once);
    }

    [Fact]
    public async Task BuildFontCommand_OnFailure_ShouldShowErrorDialog()
    {
        // Arrange
        _viewModel.BrowseImageCommand.Execute(_testImagePath);
        _viewModel.Characters = "测试";
        
        var failureResult = FontBuildResultDto.Failure("构建失败的原因");
        _mockAutomationService.Setup(x => x.BuildFontLibraryAsync(It.IsAny<FontBuildRequestDto>()))
            .ReturnsAsync(failureResult);

        // Act
        await ((AsyncRelayCommand)_viewModel.BuildFontCommand).ExecuteAsync(null);

        // Assert
        _viewModel.BuildResult.Should().Be("构建失败");
        _viewModel.StatusText.Should().Be("构建失败: 构建失败的原因");
        
        _mockDialogService.Verify(x => x.ShowErrorAsync("构建失败", "构建失败的原因"), Times.Once);
    }

    [Fact]
    public async Task BuildFontCommand_ShouldToggleIsBuilding()
    {
        // Arrange
        _viewModel.BrowseImageCommand.Execute(_testImagePath);
        _viewModel.Characters = "测试";

        var tcs = new TaskCompletionSource<FontBuildResultDto>();
        _mockAutomationService.Setup(x => x.BuildFontLibraryAsync(It.IsAny<FontBuildRequestDto>()))
            .Returns(tcs.Task);

        // Act
        var buildTask = ((AsyncRelayCommand)_viewModel.BuildFontCommand).ExecuteAsync(null);
        
        // Assert - Should be true during execution
        _viewModel.IsBuilding.Should().BeTrue();
        _viewModel.StatusText.Should().Be("正在构建字库...");

        // Complete the task
        tcs.SetResult(FontBuildResultDto.Success(1, "test.json", 100));
        await buildTask;

        // Assert - Should be false after completion
        _viewModel.IsBuilding.Should().BeFalse();
    }

    [Fact]
    public async Task PreviewSplitCommand_WhenParametersAreMissing_ShouldShowWarning()
    {
        // Act
        await ((AsyncRelayCommand)_viewModel.PreviewSplitCommand).ExecuteAsync(null);

        // Assert
        _mockDialogService.Verify(x => x.ShowWarningAsync("参数缺失", "请设置源图片和字符集"), Times.Once);
    }

    [Fact]
    public async Task PreviewSplitCommand_WhenParametersAreSet_ShouldUpdateStatus()
    {
        // Arrange
        _viewModel.BrowseImageCommand.Execute(_testImagePath);
        _viewModel.Characters = "测试";

        // Act
        await ((AsyncRelayCommand)_viewModel.PreviewSplitCommand).ExecuteAsync(null);

        // Assert
        _viewModel.StatusText.Should().Be("字符预览已生成");
    }

    [Fact]
    public void BuildFontCommand_CanExecute_WhenAllParametersAreSet_ShouldReturnTrue()
    {
        // Arrange
        _viewModel.BrowseImageCommand.Execute(_testImagePath);
        _viewModel.Characters = "测试";

        // Act
        bool canExecute = _viewModel.BuildFontCommand.CanExecute(null);

        // Assert
        canExecute.Should().BeTrue();
    }

    [Fact]
    public void BuildFontCommand_CanExecute_WhenParametersAreMissing_ShouldReturnFalse()
    {
        // Act
        bool canExecute = _viewModel.BuildFontCommand.CanExecute(null);

        // Assert
        canExecute.Should().BeFalse();
    }

    [Fact]
    public void BuildFontCommand_CanExecute_WhenBuilding_ShouldReturnFalse()
    {
        // Arrange
        _viewModel.BrowseImageCommand.Execute(_testImagePath);
        _viewModel.Characters = "测试";
        _viewModel.IsBuilding = true;

        // Act
        bool canExecute = _viewModel.BuildFontCommand.CanExecute(null);

        // Assert
        canExecute.Should().BeFalse();
    }

    // Cleanup
    internal void Dispose()
    {
        if (File.Exists(_testImagePath))
            File.Delete(_testImagePath);
    }
}