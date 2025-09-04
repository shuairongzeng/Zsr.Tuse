using FluentAssertions;
using Moq;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Xunit;
using Zsr.Tuse.UI.ViewModels;
using Zsr.Tuse.UI.Views;

namespace Zsr.Tuse.UI.Tests.Views
{
    public class MainWindowTests
    {
        [Fact]
        [STAThread]
        public void MainWindow_Should_HaveCorrectLayout()
        {
            // Arrange
            var mockViewModel = new Mock<MainWindowViewModel>();
            var mainWindow = new MainWindow { DataContext = mockViewModel.Object };
            
            // Act
            mainWindow.InitializeComponent();
            
            // Assert
            var grid = mainWindow.Content as Grid;
            grid.Should().NotBeNull();
            grid.RowDefinitions.Count.Should().Be(4, "Should have menu, toolbar, content, statusbar rows");
            
            var menu = FindChild<Menu>(grid, "MainMenu");
            menu.Should().NotBeNull("Should contain main menu");
            
            var toolBarTray = FindChild<ToolBarTray>(grid);
            toolBarTray.Should().NotBeNull("Should contain toolbar");
            
            var statusBar = FindChild<StatusBar>(grid, "StatusBar");
            statusBar.Should().NotBeNull("Should contain status bar");
        }

        [Fact]
        [STAThread]
        public void MainWindow_Should_BindToViewModel()
        {
            // Arrange
            var mockViewModel = new Mock<MainWindowViewModel>();
            mockViewModel.Setup(x => x.WindowTitle).Returns("Test Title");
            mockViewModel.Setup(x => x.StatusText).Returns("Ready");
            
            // Act
            var mainWindow = new MainWindow { DataContext = mockViewModel.Object };
            mainWindow.InitializeComponent();
            
            // Assert
            mainWindow.Title.Should().Be("Test Title");
        }

        [Fact]
        [STAThread]
        public void NavigationPanel_Should_ShowFunctionList()
        {
            // Arrange
            var mockViewModel = new Mock<MainWindowViewModel>();
            var functions = new ObservableCollection<Zsr.Tuse.UI.ViewModels.FunctionItem>
            {
                new Zsr.Tuse.UI.ViewModels.FunctionItem { Name = "屏幕截图", Tag = "ScreenCapture" },
                new Zsr.Tuse.UI.ViewModels.FunctionItem { Name = "字库构建", Tag = "FontBuilder" }
            };
            mockViewModel.Setup(x => x.Functions).Returns(functions);
            
            var mainWindow = new MainWindow { DataContext = mockViewModel.Object };
            
            // Act
            mainWindow.InitializeComponent();
            
            // Assert
            var functionList = FindChild<ListBox>(mainWindow, "FunctionList");
            functionList.Should().NotBeNull();
        }

        private static T? FindChild<T>(DependencyObject parent, string? childName = null) where T : DependencyObject
        {
            if (parent == null) return null;

            T? foundChild = null;
            int childrenCount = System.Windows.Media.VisualTreeHelper.GetChildrenCount(parent);
            
            for (int i = 0; i < childrenCount; i++)
            {
                var child = System.Windows.Media.VisualTreeHelper.GetChild(parent, i);
                
                if (child is T childType)
                {
                    if (string.IsNullOrEmpty(childName))
                    {
                        foundChild = childType;
                        break;
                    }
                    
                    var frameworkElement = child as FrameworkElement;
                    if (frameworkElement?.Name == childName)
                    {
                        foundChild = childType;
                        break;
                    }
                }

                foundChild = FindChild<T>(child, childName);
                if (foundChild != null) break;
            }

            return foundChild;
        }
    }


}