# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This is a C# screen automation tool project (.NET 8.0) consisting of multiple components:
1. **Zsr.Tuse** - Modern CLI application (.NET 8.0-windows) with System.CommandLine for professional command-line interface
2. **Zsr.TuseApp** - Legacy Windows Forms GUI application (.NET 8.0-windows) with OpenCV integration and dependency injection
3. **Zsr.Tuse.UI** - Modern WPF UI layer (.NET 8.0-windows) with MVVM architecture ✅ **Phase 3 Complete**
4. **Zsr.Tuse.Core** - Core domain library (.NET 8.0) with interfaces and business logic
5. **Zsr.Tuse.Services** - Business services layer (.NET 8.0) with FontBuildingService and TextSearchService
6. **Zsr.Tuse.Infrastructure** - Infrastructure layer (.NET 8.0-windows) with concrete implementations
7. **Zsr.Tuse.Application** - Application layer (.NET 8.0-windows) with AutomationApplicationService
8. **Zsr.Tuse.Tests** - Main test project using xUnit, Moq, FluentAssertions, and BenchmarkDotNet
9. **Zsr.Tuse.Application.Tests** - Application layer tests (.NET 8.0-windows required)
10. **Zsr.Tuse.UI.Tests** - UI layer tests (.NET 8.0-windows required) ✅ **TDD Tests Implemented**
11. **TDD-Demo** - Standalone demo project with OpenCV integration (not in solution)

The project implements OCR-like functionality using template matching with OpenCV for screen automation, specifically designed for text recognition and screen region analysis.

## Development Commands

### Quick Commands (PowerShell Tools)
```powershell
# Use the automated dev tools for common tasks
.\scripts\dev-tools.ps1 -Command setup          # Initialize development environment
.\scripts\dev-tools.ps1 -Command build          # Build Debug and Release
.\scripts\dev-tools.ps1 -Command test           # Run all tests
.\scripts\dev-tools.ps1 -Command coverage       # Generate coverage report
.\scripts\dev-tools.ps1 -Command quality-check  # Full quality check
.\scripts\dev-tools.ps1 -Command format         # Format code
.\scripts\dev-tools.ps1 -Command clean          # Clean project files
```

### Build
```bash
dotnet build

# Build specific UI project
dotnet build src/Zsr.Tuse.UI/Zsr.Tuse.UI.csproj
```

### Run Applications
```bash
# Run CLI app with commands
dotnet run --project Zsr.Tuse -- --help
dotnet run --project Zsr.Tuse -- status
dotnet run --project Zsr.Tuse -- search --text "example" --x 0 --y 0 --width 800 --height 600 --color "e6c89b-000000" --font "font.json"
dotnet run --project Zsr.Tuse -- build-font --image "dm_font.png" --chars "例子" --output "output.json"

# Run legacy GUI app with modern architecture
dotnet run --project Zsr.TuseApp

# Run modern WPF UI (Phase 1 complete)
dotnet run --project src/Zsr.Tuse.UI

# Run TDD demo (standalone project)
dotnet run --project TDD-Demo
```

### Testing
```bash
# Run all tests (including new UI tests)
dotnet test

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run specific test projects
dotnet test Zsr.Tuse.Tests
dotnet test tests/Zsr.Tuse.Application.Tests/
dotnet test tests/Zsr.Tuse.UI.Tests/                    # New WPF UI tests

# Run specific test class or method
dotnet test --filter FontBuildingServiceTests
dotnet test --filter TextSearchServiceSimplifiedTests
dotnet test --filter AutomationApplicationServiceTests
dotnet test --filter AsyncImageProcessorTests
dotnet test --filter PerformanceTests
dotnet test --filter ApplicationTests                   # WPF App tests
dotnet test --filter ThemeServiceTests                  # Theme service tests
dotnet test --filter MainWindowTests                    # Main window tests

# Run tests with coverage using runsettings
dotnet test --settings coverlet.runsettings --collect:"XPlat Code Coverage"

# Run performance benchmarks (via BenchmarkDotNet in test project)
dotnet run --project Zsr.Tuse.Tests --configuration Release
```

### Clean and Restore
```bash
dotnet clean
dotnet restore
```

## Architecture

### Layered Architecture (Phase 7 - DevOps Ready)

The project has successfully completed **Phase 7** - Continuous Integration and Deployment Automation, evolving from a monolithic GUI-coupled structure to a modern layered architecture with comprehensive CI/CD pipeline and DevOps practices.

**Current Status**: Enterprise-ready with full CI/CD pipeline, automated quality gates, deployment automation, and production-ready DevOps workflow. **110+ tests passing** including new WPF UI tests.

#### Layer Structure

- **Core Layer** (`src/Zsr.Tuse.Core`) - Domain interfaces and business entities
  - **Interfaces**: IScreenCapture, IImageProcessor, IFontRepository with byte[] data contracts for layer separation
  - **Exceptions**: ZsrTuseException hierarchy with structured error handling and user-friendly messages
  - **Results**: OperationResult<T> wrapper for structured error handling without exceptions
  
- **Services Layer** (`src/Zsr.Tuse.Services`) - Business logic services
  - **ITextSearchService/TextSearchService** - Text search with single/multi-character matching and "|" separator support
  - **IFontBuildingService/FontBuildingService** - Font library creation with validation and error handling
  - **ImageConverter** - Helper class for Mat and byte[] conversions to maintain efficiency across layers
  
- **Infrastructure Layer** (`src/Zsr.Tuse.Infrastructure`) - Concrete implementations
  - **WindowsScreenCaptureService** - Screen capture implementation
  - **OpenCvImageProcessor** - OpenCV-based image processing with async byte[] operations
  - **JsonFontRepository** - JSON font storage with backward compatibility
  
- **Application Layer** (`src/Zsr.Tuse.Application`) - High-level coordination
  - **IAutomationApplicationService/AutomationApplicationService** - Orchestrates complex workflows
  - **DTOs** - SearchRequestDto, SearchResultDto, FontBuildRequestDto, FontBuildResultDto, SystemStatusDto
  - **ServiceCollectionExtensions** - Complete dependency injection configuration
  - **SearchResultMapper** - Domain model to DTO conversion

- **UI Layer** (`src/Zsr.Tuse.UI`) - Modern WPF presentation layer ✅ **Phase 3 Complete**
  - **Dependencies**: CommunityToolkit.Mvvm (8.2.2), Microsoft.Extensions.DependencyInjection
  - **Architecture**: MVVM pattern with clean WPF styling
  - **Target Framework**: .NET 8.0-windows with WPF enabled
  - **ViewModels**: MainWindowViewModel (✅), ScreenCaptureViewModel (✅), FontBuilderViewModel (✅), TextSearchViewModel (✅), ColorPickerViewModel (✅) with full dependency injection
  - **Controls**: ScreenCaptureControl, FontBuilderControl, TextSearchControl, ColorPickerControl (✅)
  - **Dialogs**: RegionSelectorDialog (✅) - Full-screen interactive region selection with multi-monitor support
  - **Services**: IDialogService, IFileService, IScreenService, IThemeService, IConfigurationService for UI operations
  - **Views**: MainWindow.xaml with complete layout and DataTemplate-based control switching
  - **Configuration**: `ServiceCollectionExtensions.AddUIServices()` for complete DI setup
  - **TDD Status**: Red-Green-Refactor cycle completed for Phase 3 dialogs and tools

### WPF UI Development Status

**Phase 1 Complete (✅)**: Basic Architecture Implementation
- ✅ App.xaml and App.xaml.cs with Material Design integration
- ✅ MainWindow.xaml with complete responsive layout
- ✅ MainWindowViewModel with MVVM binding and command handling
- ✅ Service layer: IConfigurationService, IThemeService implementations
- ✅ Dependency injection container configuration
- ✅ TDD test coverage: ApplicationTests, ThemeServiceTests, MainWindowTests
- ✅ Code successfully compiles (0 errors, 64 warnings - nullable related)

**Phase 3 Complete (✅)**: Dialogs and Tool Windows Implementation
- ✅ RegionSelectorDialog.xaml/cs with full-screen overlay and interactive selection
- ✅ Multi-monitor support with virtual screen bounds detection  
- ✅ Mouse drag selection with real-time visual feedback
- ✅ Keyboard shortcuts (ESC to cancel, Enter to confirm)
- ✅ Comprehensive test suite: RegionSelectorDialogTests.cs with 9 unit tests
- ✅ WPF testing infrastructure: WpfTestCollection for STA thread support
- ✅ TDD methodology: Complete Red-Green-Refactor cycle implementation
- ✅ Code successfully compiles (0 errors) with robust error handling

**Next Phases**: Advanced Controls (Phase 4), Integration and Polish (Phase 5)

### Key Dependencies

- **OpenCvSharp4.Windows** (4.11.0.20250507) - Computer vision operations
- **OpenCvSharp4.Extensions** (4.11.0.20250507) - Bitmap/Mat conversion utilities  
- **Newtonsoft.Json** (13.0.3) - JSON serialization for font libraries
- **System.Drawing.Common** (9.0.8) - Screen capture functionality
- **CommunityToolkit.Mvvm** (8.2.2) - MVVM framework for WPF UI
- **MaterialDesignThemes** (5.1.0) - Material Design theming for WPF

### Color Format

The system uses a custom color format: `"e6c89b-000000"` where:
- First part (e6c89b) is the target color in hex
- Second part represents color tolerance/offset (currently simplified)

### Template Matching Workflow

1. Capture screen region using `Graphics.CopyFromScreen`
2. Convert to grayscale and apply color filtering via ImageProcessor
3. Load character templates from JSON font library as byte arrays
4. Use OpenCV template matching with configurable similarity threshold
5. Support multi-character string matching with position validation

## Key Files

- `Zsr.TuseApp/TextFinder.cs` - Legacy text recognition engine (maintained for compatibility)
- `Zsr.TuseApp/FontBuilder.cs` - Legacy character template creation utility
- `Zsr.TuseApp/Form1.cs` - Main GUI application with modern architecture integration
- `src/Zsr.Tuse.UI/App.xaml` - WPF application entry point with Material Design
- `src/Zsr.Tuse.UI/Views/MainWindow.xaml` - Main WPF window with complete UI layout
- `src/Zsr.Tuse.UI/ViewModels/MainWindowViewModel.cs` - MVVM ViewModel for main window
- `src/Zsr.Tuse.UI/Dialogs/RegionSelectorDialog.xaml` - Full-screen region selection dialog
- `tests/Zsr.Tuse.UI.Tests/Dialogs/RegionSelectorDialogTests.cs` - Dialog test suite
- `WPF-UI-TDD-Development-Guide.md` - Detailed WPF UI development guide with TDD approach
- `设计方案.md` - Detailed project design specification (in Chinese)
- `重构实施文档.md` - Complete refactoring implementation plan
- `TDD-Implementation-Guide.md` - Comprehensive TDD development workflow and testing strategies

## Testing Framework

The project includes comprehensive testing infrastructure with **110+ passing tests** (100% pass rate):

- **Test Framework**: xUnit 2.4.2 with FluentAssertions 6.12.0 for readable assertions
- **Mocking**: Moq 4.18.4 for dependency isolation  
- **Performance Testing**: BenchmarkDotNet 0.13.5 for performance analysis
- **Code Coverage**: Coverlet collector for test coverage reporting

### Test Structure

- `Zsr.Tuse.Tests/` - Main test project (.NET 8.0-windows)
  - `UnitTests/AsyncImageProcessorTests.cs` - 20 tests for async image processing operations
  - `UnitTests/PerformanceTests.cs` - 10 performance and memory tests
  - `UnitTests/FontBuildingServiceTests.cs` - 12 tests for font library creation
  - `UnitTests/TextSearchServiceTests.simplified.cs` - 10 tests for text search functionality
  - `UnitTests/ImageProcessorTests.cs` - Tests for synchronous image processing
  - `UnitTests/ScreenCaptureTests.cs` - Tests for screen capture functionality
  - `UnitTests/MatchingEngineTests.cs` - Tests for template matching algorithms
  - `UnitTests/AutomationAPITests.cs` - Integration tests for automation API
  - `Helpers/ImageTestHelper.cs` - OpenCV image processing test utilities
  - `Helpers/MockExtensions.cs` - Mock object extension methods for simplified testing
  - `Helpers/TestDataManager.cs` - Unified test data management with automatic directory creation and cleanup
  - `Helpers/FontTestDataGenerator.cs` - Automated generation of test fonts and images for various scenarios
  - `Helpers/TestConfiguration.cs` - Configuration management with JSON support for test parameters
  - `TestData/` - Organized test data structure with Images, Fonts, and Expected result directories
  
- `tests/Zsr.Tuse.Application.Tests/` - Application layer tests (.NET 8.0-windows required)
  - `AutomationApplicationServiceTests.cs` - Application service coordination tests

- `tests/Zsr.Tuse.UI.Tests/` - UI layer tests (.NET 8.0-windows required) ✅ **Phase 3 TDD Tests**
  - **ApplicationTests.cs** - WPF application startup and service registration tests ✅
  - **Services/ThemeServiceTests.cs** - Theme switching and Material Design integration tests ✅
  - **Views/MainWindowTests.cs** - Main window layout and MVVM binding tests ✅
  - **Dialogs/RegionSelectorDialogTests.cs** - Region selection dialog with 9 comprehensive tests ✅
  - **WpfTestCollection.cs** - STA thread testing configuration for WPF components ✅
  - **ViewModels/** - Complete MVVM ViewModel testing with 94+ existing tests
    - `MainWindowViewModelTests.cs` - View navigation and command testing
    - `ScreenCaptureViewModelTests.cs` - Screen capture workflow and async operations
    - `FontBuilderViewModelTests.cs` - Font library creation with file I/O and progress tracking
    - `TextSearchViewModelTests.cs` - Text search with real-time features and history
    - `ColorPickerViewModelTests.cs` - Color picking with multiple format support

**Test Coverage**: Comprehensive coverage of async operations, performance benchmarks, memory leak detection, parameter validation, mock-based dependency isolation, coordinate transformation logic, and new WPF UI components.

## TDD Development Workflow

The entire architecture was developed using Test-Driven Development (TDD) with the red-green-refactor cycle:

1. **Red Phase**: Write failing tests that define the expected API and behavior
2. **Green Phase**: Implement minimal functionality to make tests pass
3. **Refactor Phase**: Optimize code structure while maintaining test coverage

**WPF UI TDD Implementation Status**: Successfully completed Phase 3 following TDD methodology:
- ✅ Red Phase: Created failing tests for RegionSelectorDialog defining expected UI behavior
- ✅ Green Phase: Implemented minimal functionality to pass dialog interaction tests
- ✅ Refactor Phase: Optimized dialog code structure while maintaining full test coverage
- ✅ Result: 0 compilation errors, RegionSelectorDialog ready for integration

**Key TDD Patterns Used**:
- Dependency injection with interfaces for all external dependencies
- Mock-based testing using Moq for isolation from external dependencies
- FluentAssertions for readable test assertions
- Comprehensive parameter validation and error handling testing
- Async/await testing patterns for asynchronous operations
- Performance benchmarking with BenchmarkDotNet integration
- Memory leak detection and concurrent operation testing
- WPF-specific testing patterns for UI components and MVVM binding

**Service Interface Requirement**: All new services must implement corresponding interfaces to support dependency injection and testing isolation.

## Dependency Injection Configuration

The application layer provides comprehensive dependency injection setup:

```csharp
// Application layer services only
services.AddZsrTuseServices();

// UI layer services (includes Application layer) - New WPF UI
services.AddUIServices();

// With custom configuration
services.AddUIServices(options =>
{
    options.DefaultFontPath = "custom_font.json";
    options.DefaultSimilarity = 0.95;
    options.DefaultColorFormat = "ffffff-000000";
});
```

**Key Service Registrations**:
- `IAutomationApplicationService` -> `AutomationApplicationService` (Scoped)
- `ITextSearchService` -> `TextSearchService` (Scoped)  
- `IFontBuildingService` -> `FontBuildingService` (Scoped)
- `IScreenCapture` -> `WindowsScreenCaptureService` (Singleton)
- `IImageProcessor` -> `OpenCvImageProcessor` (Singleton)
- `IFontRepository` -> `JsonFontRepository` (Singleton)

**UI Service Registrations** ✅ **New WPF Services**:
- `IConfigurationService` -> `ConfigurationService` (Singleton) - App configuration and user settings
- `IDialogService` -> `DialogService` (Singleton) - WPF message boxes and file dialogs
- `IFileService` -> `FileService` (Singleton) - Async file operations
- `IScreenService` -> `ScreenService` (Singleton) - Screen capture and pixel color detection
- `IThemeService` -> `ThemeService` (Singleton) - Material Design theme management
- All ViewModels registered as Transient with factory pattern for dependency injection

**Framework Compatibility Notes**:
- Application, Infrastructure, and UI layers require `net8.0-windows` target framework
- Test projects must use `net8.0-windows` when referencing Application or UI layers
- Core and Services layers use `net8.0` for broader compatibility
- UI layer requires WPF (`<UseWPF>true</UseWPF>`) for Material Design integration

## Exception Handling System

The project implements a comprehensive exception handling system:

- **ZsrTuseException** - Base exception with error codes and user-friendly messages
- **Specialized Exceptions** - FontException, TextSearchException, ImageProcessingException, ScreenCaptureException
- **OperationResult<T>** - Wrapper for structured error handling without exceptions
- **Error Details** - Comprehensive context information for debugging and user feedback

## CLI Application Usage

The console application provides three main commands:

### Search Command
```bash
dotnet run --project Zsr.Tuse -- search --text "example" --x 0 --y 0 --width 800 --height 600 --color "e6c89b-000000" --similarity 0.9 --font "font.json"
```

### Build Font Command  
```bash
dotnet run --project Zsr.Tuse -- build-font --image "dm_font.png" --chars "例子文字" --output "my_font.json"
```

### Status Command
```bash
dotnet run --project Zsr.Tuse -- status
```

## GUI Application Features

The GUI demonstrates three architectures:
1. **Legacy Compatibility** - Original TextFinder API in Zsr.TuseApp (adapter pattern)
2. **Modular Architecture** - Factory-based component creation  
3. **Modern WPF Application** - Clean MVVM with dependency injection in Zsr.Tuse.UI ✅ **Phase 3 Complete**

### WPF UI Features ✅ **Phase 3 Complete**
- **Material Design Integration**: Modern, responsive UI with MaterialDesignThemes
- **MVVM Architecture**: Clean separation of concerns with proper data binding
- **Complete Layout**: Menu bar, toolbar, navigation panel, content area, status bar
- **Theme Support**: Light/dark theme switching with IThemeService
- **Dependency Injection**: Full DI container integration for all services and ViewModels
- **Function Navigation**: Dynamic content switching between different automation features
- **Configuration Management**: Persistent user settings with IConfigurationService
- **Region Selection**: Full-screen RegionSelectorDialog with multi-monitor support and interactive selection

## Important Development Notes

- **DevOps Workflow**: Use `.\scripts\dev-tools.ps1 -Command setup` for new developers, includes Git hooks setup
- **Quality Gates**: All PRs must pass code format, security scan, and 80% coverage requirements  
- **Test Projects**: Application, Infrastructure, and UI test projects require `net8.0-windows` target framework
- **Dependency Injection**: 
  - Use `services.AddZsrTuseServices()` for Application layer only
  - Use `services.AddUIServices()` for complete UI application setup ✅ **Newly Implemented**
- **TDD Approach**: Always write tests first when extending Services, Application, or UI layers ✅ **Applied to WPF UI**
- **WPF UI Development** ✅ **Phase 3 Guidelines**:
  - All ViewModels inherit from `ViewModelBase` and implement `IDisposable`
  - Use factory pattern for ViewModel dependencies in MainWindowViewModel
  - UI services support async operations with proper Dispatcher handling
  - Material Design theming integrated with `IThemeService`
  - Follow WPF-UI-TDD-Development-Guide.md for structured development phases
  - Maintain red-green-refactor TDD cycle for all new UI components
- **Async Patterns**: All service methods are async and return DTOs with structured error handling
- **Interface Contracts**: Services layer uses byte[] for cross-layer data transfer, with Mat conversion handled internally
- **Performance Testing**: Use BenchmarkDotNet for performance baselines and memory leak detection
- **Mock Testing**: Utilize MockExtensions for simplified test setup and improved test readability
- **Test Data**: Use TestDataManager for consistent test data access and FontTestDataGenerator for creating test scenarios
- **Test Configuration**: Leverage testconfig.json for configurable test parameters including performance thresholds and accuracy requirements
- **Type Conflicts**: Be aware of OpenCV type conflicts (Point, Size) - use OpenCvSharp.Point explicitly or TestPoint/TestSize classes in test helpers
- **Compatibility**: Legacy components remain functional alongside new architecture
- **Exception Handling**: Use OperationResult<T> pattern for structured error handling in new code

## Project Evolution

The project has evolved through 7 TDD implementation phases + WPF UI Phase 1:
1. **Phase 1-2**: TDD strategy and core module design
2. **Phase 3**: Concrete test implementation  
3. **Phase 4**: Test data and environment management
4. **Phase 5**: Specialized testing strategies
5. **Phase 6**: Quality gates and implementation checklists
6. **Phase 7**: CI/CD automation and DevOps practices ✅ **Completed**
7. **WPF UI Phase 3**: Dialogs and Tool Windows with TDD ✅ **Completed**

**WPF UI Development Roadmap**:
- ✅ Phase 1: Basic Architecture (App, MainWindow, Services, TDD foundation)
- ✅ Phase 2: Core Controls (ScreenCapture, FontBuilder, TextSearch, ColorPicker)
- ✅ Phase 3: Dialogs and Tools (RegionSelectorDialog with comprehensive testing)
- ⏳ Phase 4: Advanced Controls (Custom controls, animations, advanced dialogs)
- ⏳ Phase 5: Integration and Polish (Performance optimization, accessibility)

Each phase builds upon the previous one, with Phase 1 establishing the foundation for a production-ready WPF application with enterprise-grade development practices.