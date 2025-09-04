using FluentAssertions;
using Xunit;
using Moq;
using FluentAssertions;
using Zsr.Tuse.UI.Services;

namespace Zsr.Tuse.UI.Tests.Services
{
    public class ThemeServiceTests
    {
        [Fact]
        public void ThemeService_Should_InitializeWithDefaultTheme()
        {
            // Arrange & Act
            var mockConfigService = new Mock<IConfigurationService>();
            var themeService = new ThemeService(mockConfigService.Object);
            
            // Assert
            themeService.IsDarkTheme.Should().BeFalse("Default theme should be light");
        }

        [Fact]
        public void ThemeService_Should_SwitchThemeSuccessfully()
        {
            // Arrange
            var mockConfigService = new Mock<IConfigurationService>();
            var themeService = new ThemeService(mockConfigService.Object);
            var themeChanged = false;
            themeService.ThemeChanged += (s, e) => themeChanged = true;
            
            // Act
            themeService.SetTheme(true);
            
            // Assert
            themeService.IsDarkTheme.Should().BeTrue("Theme should be switched to dark");
            themeChanged.Should().BeTrue("ThemeChanged event should be raised");
        }

        [Fact]
        public void ThemeService_Should_NotRaiseEventWhenSettingSameTheme()
        {
            // Arrange
            var mockConfigService = new Mock<IConfigurationService>();
            var themeService = new ThemeService(mockConfigService.Object);
            var eventRaiseCount = 0;
            themeService.ThemeChanged += (s, e) => eventRaiseCount++;
            
            // Act
            themeService.SetTheme(false); // Same as default
            themeService.SetTheme(false); // Same again
            
            // Assert
            eventRaiseCount.Should().Be(0, "Event should not be raised when setting the same theme");
        }
    }
}