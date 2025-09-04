using Xunit;
using FluentAssertions;
using OpenCvSharp;

namespace Zsr.Tuse.TDD.Tests;

/// <summary>
/// TDD演示：第1轮 - Red阶段
/// 我们先写测试，通过测试来设计接口
/// 这个测试会失败，因为我们还没有实现任何代码
/// </summary>
public class TextFinderTddTests
{
    /// <summary>
    /// 测试用例1：基本的文本查找功能
    /// 通过这个测试，我们定义了ITextFinder接口的基本形状
    /// </summary>
    [Fact]
    public void FindText_ValidInput_ShouldReturnExpectedResult()
    {
        // Arrange - 准备测试数据
        // 通过测试来驱动接口设计：我们需要什么参数？返回什么？
        var finder = new TextFinder(); // 这个类还不存在，测试驱动我们创建它
        var searchRegion = new Rect(0, 0, 100, 50);
        var textToFind = "Hello";
        var colorFormat = "ffffff-000000";
        var similarity = 0.8;
        
        // Act - 执行被测试的方法
        // 这里定义了我们期望的方法签名
        var result = finder.FindText(searchRegion, textToFind, colorFormat, similarity);
        
        // Assert - 验证结果
        // 通过断言来定义预期的行为：
        // 1. 返回类型应该是TextSearchResult，包含位置和是否找到
        // 2. 当没有找到时，应该返回明确的"未找到"状态
        result.Should().NotBeNull();
        result.IsFound.Should().BeFalse(); // 第一次运行时预期找不到
        result.Position.Should().Be(new Point(-1, -1)); // 约定：找不到时返回(-1,-1)
    }

    /// <summary>
    /// 测试用例2：测试多选项查找 ("A|B|C")
    /// 这个测试驱动我们思考：如何处理多个查找选项？
    /// </summary>
    [Fact]
    public void FindText_MultipleOptions_ShouldFindFirstMatch()
    {
        // Arrange
        var finder = new TextFinder();
        var searchRegion = new Rect(0, 0, 200, 100);
        var multipleOptions = "Option1|Option2|Option3";
        
        // Act
        var result = finder.FindText(searchRegion, multipleOptions, "ffffff-000000", 0.8);
        
        // Assert
        result.Should().NotBeNull();
        // 现在我们还没有实现，所以预期找不到
        result.IsFound.Should().BeFalse();
    }

    /// <summary>
    /// 测试用例3：边界条件测试
    /// 这个测试驱动我们思考：如何处理异常输入？
    /// </summary>
    [Theory]
    [InlineData(null)]           // 空文本
    [InlineData("")]             // 空字符串
    [InlineData("   ")]          // 空白字符
    public void FindText_InvalidInput_ShouldReturnNotFound(string invalidText)
    {
        // Arrange
        var finder = new TextFinder();
        var searchRegion = new Rect(0, 0, 100, 50);
        
        // Act
        var result = finder.FindText(searchRegion, invalidText, "ffffff-000000", 0.8);
        
        // Assert
        result.Should().NotBeNull();
        result.IsFound.Should().BeFalse();
        result.Position.Should().Be(new Point(-1, -1));
    }
}

/// <summary>
/// 通过测试驱动设计出来的结果类型
/// 这比直接返回Point更具表达性
/// </summary>
public class TextSearchResult
{
    public bool IsFound { get; init; }
    public Point Position { get; init; }
    public string MatchedText { get; init; } = string.Empty;
    public double Confidence { get; init; }

    public static TextSearchResult NotFound => new() 
    { 
        IsFound = false, 
        Position = new Point(-1, -1),
        Confidence = 0.0
    };

    public static TextSearchResult Found(Point position, string matchedText, double confidence) => new()
    {
        IsFound = true,
        Position = position,
        MatchedText = matchedText,
        Confidence = confidence
    };
}