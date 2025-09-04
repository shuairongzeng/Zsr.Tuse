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

public class TextSearchViewModelTests : IDisposable
{
    private readonly Mock<IAutomationApplicationService> _mockAutomationService;
    private readonly Mock<IDialogService> _mockDialogService;
    private readonly Mock<IFileService> _mockFileService;
    private readonly TextSearchViewModel _viewModel;
    private readonly string _testFontPath;

    public TextSearchViewModelTests()
    {
        _mockAutomationService = new Mock<IAutomationApplicationService>();
        _mockDialogService = new Mock<IDialogService>();
        _mockFileService = new Mock<IFileService>();
        _viewModel = new TextSearchViewModel(_mockAutomationService.Object, _mockDialogService.Object, _mockFileService.Object);

        // Create a temporary test font file
        _testFontPath = Path.GetTempFileName();
        File.WriteAllText(_testFontPath, "{}"); // Create a dummy JSON file
        File.Move(_testFontPath, _testFontPath + ".json");
        _testFontPath = _testFontPath + ".json";
    }

    [Fact]
    public void Constructor_ShouldInitializeWithDefaultValues()
    {
        // Assert
        _viewModel.SearchTargets.Should().BeEmpty();
        _viewModel.SearchX.Should().Be(0);
        _viewModel.SearchY.Should().Be(0);
        _viewModel.SearchWidth.Should().Be(800);
        _viewModel.SearchHeight.Should().Be(600);
        _viewModel.IsFontLoaded.Should().BeFalse();
        _viewModel.IsRealTimeSearchEnabled.Should().BeFalse();
        _viewModel.ColorFormat.Should().Be("e6c89b-000000");
        _viewModel.Similarity.Should().Be(0.9);
        _viewModel.IsSearching.Should().BeFalse();
        _viewModel.StatusText.Should().Be("准备文字搜索");
        _viewModel.SearchHistory.Should().NotBeNull().And.BeEmpty();
        _viewModel.SearchResults.Should().NotBeNull().And.BeEmpty();
    }

    [Fact]
    public void Constructor_WithoutDependencies_ShouldStillInitialize()
    {
        // Arrange & Act
        var viewModel = new TextSearchViewModel();

        // Assert
        viewModel.StatusText.Should().Be("准备文字搜索");
        viewModel.SearchHistory.Should().NotBeNull();
        viewModel.SearchResults.Should().NotBeNull();
    }

    [Fact]
    public async Task SelectRegionCommand_WhenDialogServiceIsNull_ShouldSetErrorStatus()
    {
        // Arrange
        var viewModelWithoutDialog = new TextSearchViewModel(_mockAutomationService.Object, null, _mockFileService.Object);

        // Act
        await ((AsyncRelayCommand)viewModelWithoutDialog.SelectRegionCommand).ExecuteAsync(null);

        // Assert
        viewModelWithoutDialog.StatusMessage.Should().Be("对话框服务未初始化");
    }

    [Fact]
    public async Task SelectRegionCommand_WithValidInput_ShouldUpdateSearchArea()
    {
        // Arrange
        _mockDialogService.Setup(x => x.ShowInputAsync("选择搜索区域", "请输入搜索区域坐标 (格式: X,Y,Width,Height)", ""))
            .ReturnsAsync("100,200,400,300");

        // Act
        await ((AsyncRelayCommand)_viewModel.SelectRegionCommand).ExecuteAsync(null);

        // Assert
        _viewModel.SearchX.Should().Be(100);
        _viewModel.SearchY.Should().Be(200);
        _viewModel.SearchWidth.Should().Be(400);
        _viewModel.SearchHeight.Should().Be(300);
        _viewModel.StatusMessage.Should().Be("搜索区域已设置: (100,200) 400x300");
    }

    [Fact]
    public async Task SelectRegionCommand_WithInvalidInput_ShouldShowError()
    {
        // Arrange
        _mockDialogService.Setup(x => x.ShowInputAsync("选择搜索区域", "请输入搜索区域坐标 (格式: X,Y,Width,Height)", ""))
            .ReturnsAsync("invalid");

        // Act
        await ((AsyncRelayCommand)_viewModel.SelectRegionCommand).ExecuteAsync(null);

        // Assert
        _mockDialogService.Verify(x => x.ShowErrorAsync("输入错误", "坐标格式不正确"), Times.Once);
    }

    [Fact]
    public async Task LoadFontCommand_WhenFileServiceIsNull_ShouldSetErrorStatus()
    {
        // Arrange
        var viewModelWithoutFileService = new TextSearchViewModel(_mockAutomationService.Object, _mockDialogService.Object, null);

        // Act
        await ((AsyncRelayCommand)viewModelWithoutFileService.LoadFontCommand).ExecuteAsync(null);

        // Assert
        viewModelWithoutFileService.StatusMessage.Should().Be("文件服务未初始化");
    }

    [Fact]
    public async Task LoadFontCommand_WithValidFont_ShouldUpdateFontStatus()
    {
        // Arrange
        _mockFileService.Setup(x => x.OpenFileAsync("JSON文件|*.json"))
            .ReturnsAsync(_testFontPath);
        _mockAutomationService.Setup(x => x.ValidateFontLibraryAsync(_testFontPath))
            .ReturnsAsync(true);

        // Act
        await ((AsyncRelayCommand)_viewModel.LoadFontCommand).ExecuteAsync(null);

        // Assert
        _viewModel.CurrentFontPath.Should().Be(_testFontPath);
        _viewModel.IsFontLoaded.Should().BeTrue();
        _viewModel.StatusMessage.Should().Contain("字库加载成功");
        _mockAutomationService.Verify(x => x.ValidateFontLibraryAsync(_testFontPath), Times.Once);
    }

    [Fact]
    public async Task LoadFontCommand_WithInvalidFont_ShouldShowError()
    {
        // Arrange
        _mockFileService.Setup(x => x.OpenFileAsync("JSON文件|*.json"))
            .ReturnsAsync(_testFontPath);
        _mockAutomationService.Setup(x => x.ValidateFontLibraryAsync(_testFontPath))
            .ReturnsAsync(false);

        // Act
        await ((AsyncRelayCommand)_viewModel.LoadFontCommand).ExecuteAsync(null);

        // Assert
        _viewModel.IsFontLoaded.Should().BeFalse();
        _viewModel.StatusMessage.Should().Be("字库文件格式无效");
        _mockDialogService.Verify(x => x.ShowErrorAsync("字库错误", "所选字库文件格式无效"), Times.Once);
    }

    [Fact]
    public async Task StartSearchCommand_WhenFontNotLoaded_ShouldShowWarning()
    {
        // Arrange
        _viewModel.SearchTargets = "测试";

        // Act
        await ((AsyncRelayCommand)_viewModel.StartSearchCommand).ExecuteAsync(null);

        // Assert
        _mockDialogService.Verify(x => x.ShowWarningAsync("字库未加载", "请先加载字库文件"), Times.Once);
    }

    [Fact]
    public async Task StartSearchCommand_WhenSearchTargetsEmpty_ShouldShowWarning()
    {
        // Arrange
        _viewModel.IsFontLoaded = true;
        _viewModel.SearchTargets = "";

        // Act
        await ((AsyncRelayCommand)_viewModel.StartSearchCommand).ExecuteAsync(null);

        // Assert
        _mockDialogService.Verify(x => x.ShowWarningAsync("搜索目标为空", "请输入要搜索的文字"), Times.Once);
    }

    [Fact]
    public async Task StartSearchCommand_WhenAutomationServiceIsNull_ShouldSetErrorStatus()
    {
        // Arrange
        var viewModelWithoutService = new TextSearchViewModel(null, _mockDialogService.Object, _mockFileService.Object);
        viewModelWithoutService.IsFontLoaded = true;
        viewModelWithoutService.SearchTargets = "测试";

        // Act
        await ((AsyncRelayCommand)viewModelWithoutService.StartSearchCommand).ExecuteAsync(null);

        // Assert
        viewModelWithoutService.StatusMessage.Should().Be("自动化服务未初始化");
    }

    [Fact]
    public async Task StartSearchCommand_ShouldCallAutomationServiceWithCorrectSearchParameters()
    {
        // Arrange
        _viewModel.IsFontLoaded = true;
        _viewModel.CurrentFontPath = _testFontPath;
        _viewModel.SearchTargets = "测试文字";
        _viewModel.SearchX = 10;
        _viewModel.SearchY = 20;
        _viewModel.SearchWidth = 300;
        _viewModel.SearchHeight = 200;
        _viewModel.ColorFormat = "ffffff-000000";
        _viewModel.Similarity = 0.85;

        var searchResult = new SearchResultDto
        {
            IsFound = true,
            X = 50,
            Y = 60,
            Confidence = 0.95,
            MatchedText = "测试文字"
        };

        _mockAutomationService.Setup(x => x.SearchTextAsync(It.IsAny<SearchRequestDto>()))
            .ReturnsAsync(searchResult);

        // Act
        await ((AsyncRelayCommand)_viewModel.StartSearchCommand).ExecuteAsync(null);

        // Assert
        _mockAutomationService.Verify(x => x.SearchTextAsync(It.Is<SearchRequestDto>(req =>
            req.X == 10 &&
            req.Y == 20 &&
            req.Width == 300 &&
            req.Height == 200 &&
            req.Text == "测试文字" &&
            req.ColorFormat == "ffffff-000000" &&
            req.Similarity == 0.85 &&
            req.FontPath == _testFontPath)), Times.Once);
    }

    [Fact]
    public async Task StartSearchCommand_ShouldPopulateSearchResultsOnSuccess()
    {
        // Arrange
        _viewModel.IsFontLoaded = true;
        _viewModel.CurrentFontPath = _testFontPath;
        _viewModel.SearchTargets = "测试";

        var searchResult = new SearchResultDto
        {
            IsFound = true,
            X = 100,
            Y = 150,
            Confidence = 0.92,
            MatchedText = "测试"
        };

        _mockAutomationService.Setup(x => x.SearchTextAsync(It.IsAny<SearchRequestDto>()))
            .ReturnsAsync(searchResult);

        // Act
        await ((AsyncRelayCommand)_viewModel.StartSearchCommand).ExecuteAsync(null);

        // Assert
        _viewModel.SearchResults.Should().HaveCount(1);
        var result = _viewModel.SearchResults.First();
        result.Text.Should().Be("测试");
        result.Position.Should().Be("(100, 150)");
        result.Similarity.Should().Be(0.92);
        _viewModel.StatusMessage.Should().Contain("找到文字 '测试' 在 (100, 150)");
    }

    [Fact]
    public async Task StartSearchCommand_ShouldUpdateStatusMessageWithResults()
    {
        // Arrange
        _viewModel.IsFontLoaded = true;
        _viewModel.CurrentFontPath = _testFontPath;
        _viewModel.SearchTargets = "未找到";

        var searchResult = new SearchResultDto
        {
            IsFound = false,
            MatchedText = ""
        };

        _mockAutomationService.Setup(x => x.SearchTextAsync(It.IsAny<SearchRequestDto>()))
            .ReturnsAsync(searchResult);

        // Act
        await ((AsyncRelayCommand)_viewModel.StartSearchCommand).ExecuteAsync(null);

        // Assert
        _viewModel.StatusMessage.Should().Contain("未找到文字 '未找到'");
        _viewModel.StatusMessage.Should().Contain("耗时");
    }

    [Fact]
    public async Task StartSearchCommand_ShouldAddTargetToSearchHistory()
    {
        // Arrange
        _viewModel.IsFontLoaded = true;
        _viewModel.CurrentFontPath = _testFontPath;
        _viewModel.SearchTargets = "历史测试";

        var searchResult = new SearchResultDto
        {
            IsFound = true,
            X = 10,
            Y = 20,
            Confidence = 0.9,
            MatchedText = "历史测试"
        };

        _mockAutomationService.Setup(x => x.SearchTextAsync(It.IsAny<SearchRequestDto>()))
            .ReturnsAsync(searchResult);

        // Act
        await ((AsyncRelayCommand)_viewModel.StartSearchCommand).ExecuteAsync(null);

        // Assert
        _viewModel.SearchHistory.Should().Contain("历史测试");
        _viewModel.SearchHistory[0].Should().Be("历史测试"); // Should be at the beginning
    }

    [Fact]
    public void StartSearchCommand_CanExecute_WhenAllConditionsMet_ShouldReturnTrue()
    {
        // Arrange
        _viewModel.IsFontLoaded = true;
        _viewModel.SearchTargets = "测试";
        _viewModel.IsSearching = false;

        // Act
        bool canExecute = _viewModel.StartSearchCommand.CanExecute(null);

        // Assert
        canExecute.Should().BeTrue();
    }

    [Theory]
    [InlineData(false, "测试", false, false)] // Font not loaded
    [InlineData(true, "", false, false)]     // Empty search targets
    [InlineData(true, "测试", true, false)]   // Currently searching
    public void StartSearchCommand_CanExecute_WhenConditionsNotMet_ShouldReturnFalse(
        bool isFontLoaded, string searchTargets, bool isSearching, bool expectedCanExecute)
    {
        // Arrange
        _viewModel.IsFontLoaded = isFontLoaded;
        _viewModel.SearchTargets = searchTargets;
        _viewModel.IsSearching = isSearching;

        // Act
        bool canExecute = _viewModel.StartSearchCommand.CanExecute(null);

        // Assert
        canExecute.Should().Be(expectedCanExecute);
    }

    [Fact]
    public async Task StartSearchCommand_ShouldToggleIsSearchingProperty()
    {
        // Arrange
        _viewModel.IsFontLoaded = true;
        _viewModel.CurrentFontPath = _testFontPath;
        _viewModel.SearchTargets = "测试";

        var tcs = new TaskCompletionSource<SearchResultDto>();
        _mockAutomationService.Setup(x => x.SearchTextAsync(It.IsAny<SearchRequestDto>()))
            .Returns(tcs.Task);

        // Act
        var searchTask = ((AsyncRelayCommand)_viewModel.StartSearchCommand).ExecuteAsync(null);

        // Assert - Should be true during execution
        _viewModel.IsSearching.Should().BeTrue();
        _viewModel.StatusMessage.Should().Be("正在搜索...");

        // Complete the task
        tcs.SetResult(SearchResultDto.NotFound);
        await searchTask;

        // Assert - Should be false after completion
        _viewModel.IsSearching.Should().BeFalse();
    }

    [Fact]
    public void ClearResultsCommand_ShouldClearSearchResults()
    {
        // Arrange
        _viewModel.SearchResults.Add(new SearchResultModel { Text = "Test" });

        // Act
        _viewModel.ClearResultsCommand.Execute(null);

        // Assert
        _viewModel.SearchResults.Should().BeEmpty();
        _viewModel.StatusMessage.Should().Be("搜索结果已清空");
    }

    [Fact]
    public void ClearHistoryCommand_ShouldClearSearchHistory()
    {
        // Arrange
        _viewModel.SearchHistory.Add("测试历史");

        // Act
        _viewModel.ClearHistoryCommand.Execute(null);

        // Assert
        _viewModel.SearchHistory.Should().BeEmpty();
        _viewModel.StatusMessage.Should().Be("搜索历史已清空");
    }

    [Fact]
    public void SearchHistory_ShouldNotExceedMaxSize()
    {
        // Arrange
        _viewModel.IsFontLoaded = true;
        _viewModel.CurrentFontPath = _testFontPath;

        var searchResult = new SearchResultDto
        {
            IsFound = true,
            X = 10,
            Y = 20,
            Confidence = 0.9,
            MatchedText = "测试"
        };

        _mockAutomationService.Setup(x => x.SearchTextAsync(It.IsAny<SearchRequestDto>()))
            .ReturnsAsync(searchResult);

        // Act - Add more than 20 search terms
        for (int i = 0; i < 25; i++)
        {
            _viewModel.SearchTargets = $"测试{i}";
            ((AsyncRelayCommand)_viewModel.StartSearchCommand).ExecuteAsync(null).Wait();
        }

        // Assert
        _viewModel.SearchHistory.Count.Should().BeLessOrEqualTo(20);
    }

    [Fact]
    public void OnSearchTargetsChanged_ShouldNotifyCanExecuteChanged()
    {
        // Arrange
        _viewModel.IsFontLoaded = true;
        bool initialCanExecute = _viewModel.StartSearchCommand.CanExecute(null);

        // Act
        _viewModel.SearchTargets = "测试目标";

        // Assert
        bool newCanExecute = _viewModel.StartSearchCommand.CanExecute(null);
        newCanExecute.Should().NotBe(initialCanExecute);
    }

    public void Dispose()
    {
        _viewModel?.Dispose();
        if (File.Exists(_testFontPath))
            File.Delete(_testFontPath);
    }
}