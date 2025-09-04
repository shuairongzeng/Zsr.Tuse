using Xunit;
using FluentAssertions;
using OpenCvSharp;
using Zsr.TuseApp;
using System.IO;
using Newtonsoft.Json;

namespace Zsr.Tuse.Tests.UnitTests;

public class TextFinderTests : IDisposable
{
    private readonly TextFinder _textFinder;
    private readonly string _testFontPath;

    public TextFinderTests()
    {
        _textFinder = new TextFinder();
        _testFontPath = CreateTestFontFile();
    }

    [Fact]
    public void LoadFont_ValidFontFile_ReturnsTrue()
    {
        // Act
        var result = _textFinder.LoadFont(_testFontPath);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void LoadFont_InvalidPath_ReturnsFalse()
    {
        // Act
        var result = _textFinder.LoadFont("nonexistent.json");

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void FindStr_TextNotFound_ReturnsNegativeOne()
    {
        // Arrange
        _textFinder.LoadFont(_testFontPath);
        var region = new Rect(0, 0, 100, 100);

        // Act
        var result = _textFinder.FindStr(region, "NonExistentText", "ffffff-000000", 0.8);

        // Assert
        result.Should().Be(new Point(-1, -1));
    }

    [Theory]
    [InlineData("A")]
    [InlineData("B")]
    [InlineData("C")]
    public void FindStr_ValidSingleCharacter_FindsCorrectly(string character)
    {
        // Arrange
        _textFinder.LoadFont(_testFontPath);
        var region = new Rect(0, 0, 200, 100);

        // Act
        var result = _textFinder.FindStr(region, character, "ffffff-000000", 0.8);

        // Assert - 具体的位置依赖于实际实现，这里主要验证不返回(-1, -1)
        result.Should().NotBe(new Point(-1, -1));
    }

    private string CreateTestFontFile()
    {
        var fontData = new Dictionary<char, byte[]>
        {
            ['A'] = CreateTestCharacterData(),
            ['B'] = CreateTestCharacterData(),
            ['C'] = CreateTestCharacterData()
        };

        string json = JsonConvert.SerializeObject(fontData);
        string path = Path.GetTempFileName() + ".json";
        File.WriteAllText(path, json);
        return path;
    }

    private byte[] CreateTestCharacterData()
    {
        using var mat = new Mat(20, 20, MatType.CV_8UC1, new Scalar(255));
        Cv2.ImEncode(".png", mat, out byte[] data);
        return data;
    }

    public void Dispose()
    {
        if (File.Exists(_testFontPath))
        {
            File.Delete(_testFontPath);
        }
    }
}