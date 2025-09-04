using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using Xunit;
using Zsr.Tuse.UI;
using Zsr.Tuse.UI.Services;
using Zsr.Tuse.UI.ViewModels;
using Zsr.Tuse.UI.Views;

namespace Zsr.Tuse.UI.Tests
{
    public class ApplicationTests
    {
        [Fact]
        [STAThread]
        public void Application_Should_StartSuccessfully()
        {
            // Arrange & Act
            var app = new App();
            app.InitializeComponent();
            
            // Assert
            app.Should().NotBeNull();
            app.Resources.Should().NotBeNull();
        }

        [Fact]
        [STAThread]
        public void MainWindow_Should_LoadWithCorrectTitle()
        {
            // Arrange
            var mainWindow = new MainWindow();
            
            // Act
            mainWindow.InitializeComponent();
            
            // Assert
            mainWindow.Title.Should().Be("Zsr.Tuse 屏幕自动化工具");
            mainWindow.Height.Should().Be(700);
            mainWindow.Width.Should().Be(1000);
            mainWindow.WindowStartupLocation.Should().Be(WindowStartupLocation.CenterScreen);
        }

        [Fact]
        public void App_Should_RegisterRequiredServices()
        {
            // Arrange
            var serviceCollection = new ServiceCollection();
            var app = new App();
            
            // Act
            app.ConfigureServices(serviceCollection);
            var serviceProvider = serviceCollection.BuildServiceProvider();
            
            // Assert
            serviceProvider.GetService<IDialogService>().Should().NotBeNull();
            serviceProvider.GetService<IThemeService>().Should().NotBeNull();
            serviceProvider.GetService<MainWindowViewModel>().Should().NotBeNull();
        }
    }
}