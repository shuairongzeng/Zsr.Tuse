

***

# Zsr.Tuse 屏幕自动化工具 - UI层TDD开发指南

## 1. 文档引言

本文档是《UI设计方案.md》的技术实现配套文档，旨在为UI层的开发提供一套完整的测试驱动开发（TDD）流程和测试用例指南。我们的目标是确保每一个功能模块，特别是视图模型（ViewModel）和服务（Service），在编码前都拥有清晰、可执行的测试规范。

### 1.1 TDD核心流程

所有开发活动应遵循经典的“红-绿-重构”循环：
1.  **红（Red）**：针对一个新功能或需求，编写一个失败的测试用例。此时，由于功能代码尚未实现，测试无法通过。
2.  **绿（Green）**：编写最少的、能让测试用例通过的功能代码。此时，我们的目标是快速让测试变绿，不过度设计。
3.  **重构（Refactor）**：在测试用例的保护下，优化和重构刚刚编写的代码，使其更清晰、更高效，同时确保所有测试依然通过。

### 1.2 技术栈与工具

* **测试框架**：推荐使用 xUnit 或 MSTest。
* **断言库**：推荐使用 FluentAssertions，以提高测试代码的可读性。
* **模拟框架**：推荐使用 Moq 或 NSubstitute 来模拟依赖项（如服务接口）。

---

## 2. 视图模型（ViewModels）TDD 指南

ViewModel 是UI逻辑的核心，也是我们单元测试的重点。对ViewModel的测试应完全独立于UI视图（Views）。

### 2.1 `MainWindowViewModel` 测试用例

**目标**：测试主窗口的整体状态管理、命令分发和视图切换逻辑。

* **初始化测试 (Constructor Tests)**
    * `[Fact] public void Constructor_ShouldSetDefaultWindowTitle()`: 测试窗口标题是否被正确初始化。
    * `[Fact] public void Constructor_ShouldInitializeWithDefaultView()`: 测试`CurrentView`属性在初始化时是否指向一个默认的ViewModel（例如`ScreenCaptureViewModel`）。
    * `[Fact] public void Constructor_ShouldSetDefaultStatusText()`: 测试状态栏的`StatusText`是否为“就绪”或类似的默认值。

* **命令测试 (Command Tests)**
    * `[Fact] public void ScreenCaptureCommand_ShouldSwitchCurrentViewToScreenCaptureViewModel()`: 测试执行“截图”命令后，`CurrentView`属性是否正确切换为`ScreenCaptureViewModel`的实例。
    * `[Fact] public void FontBuilderCommand_ShouldSwitchCurrentViewToFontBuilderViewModel()`: 测试执行“字库”命令后，`CurrentView`属性是否正确切换为`FontBuilderViewModel`的实例。
    * `[Fact] public void TextSearchCommand_ShouldSwitchCurrentViewToTextSearchViewModel()`: 测试执行“搜索”命令后，`CurrentView`属性是否正确切换为`TextSearchViewModel`的实例。
    * `[Fact] public void ExitCommand_ShouldRequestApplicationShutdown()`: 测试执行“退出”命令后，是否调用了相应的应用关闭服务或逻辑。

* **属性绑定测试 (Property Tests)**
    * `[Fact] public void SelectedFunction_WhenSet_ShouldUpdateCurrentView()`: 测试当用户在功能列表中选择一项时（绑定到`SelectedFunction`），`CurrentView`是否会相应地更新。

### 2.2 `ScreenCaptureViewModel` 测试用例

**目标**：测试屏幕截图功能的逻辑，包括模式选择、参数设置、命令执行以及与`IAutomationApplicationService`和`IDialogService`的交互。

* **初始化测试**
    * `[Fact] public void Constructor_ShouldLoadDisplaysAndSetDefaultValues()`: 测试初始化时是否调用服务获取显示器列表，并设置默认截图模式、延迟秒数等。

* **命令测试**
    * `[Fact] public void StartCaptureCommand_WhenDelayIsSet_ShouldWaitBeforeCapturing()`: 测试当设置了延迟时，截图逻辑是否会等待相应的时间。（可以通过注入一个模拟的`Task.Delay`服务来测试）。
    * `[Theory] public void StartCaptureCommand_ShouldCallCorrectServiceMethod_ForSelectedCaptureMode()`: 使用`[Theory]`测试不同的`SelectedCaptureMode`（全屏、区域、窗口）是否会调用`IAutomationApplicationService`中对应的截图方法。
    * `[Fact] public void StartCaptureCommand_OnSuccess_ShouldUpdatePreviewImage()`: 测试截图成功后，返回的图像数据是否被正确转换为`BitmapSource`并赋值给`PreviewImage`属性。
    * `[Fact] public void StartCaptureCommand_OnFailure_ShouldShowErrorDialog()`: 模拟`IAutomationApplicationService`抛出异常，测试是否会调用`IDialogService.ShowErrorAsync`。
    * `[Fact] public void StartCaptureCommand_ShouldToggleIsCapturingProperty()`: 测试在截图执行期间，`IsCapturing`属性是否先变为`true`，结束后再变为`false`。
    * `[Fact] public void SaveImageCommand_WhenPreviewImageExists_ShouldCallFileService()`: 测试在有预览图像的情况下，执行保存命令是否会调用`IFileService`的保存方法。
    * `[Fact] public void SaveImageCommand_WhenNoPreviewImage_ShouldBeDisabled()`: 测试`SaveImageCommand`的`CanExecute`逻辑，确保在没有预览图时命令不可用。

### 2.3 `FontBuilderViewModel` 测试用例

**目标**：测试字库构建功能的完整流程，包括参数配置、文件拖拽、构建过程的进度反馈和结果处理。

* **属性与状态测试**
    * `[Fact] public void SourceImagePath_WhenSet_ShouldLoadSourceImagePreview()`: 测试当`SourceImagePath`属性被设置时，是否会异步加载图片并更新`SourceImage`属性。
    * `[Fact] public void DropImageCommand_WithValidFile_ShouldUpdateSourceImagePath()`: 模拟文件拖拽事件，测试`SourceImagePath`是否被正确更新。

* **命令测试**
    * `[Fact] public void StartBuildCommand_WhenParametersAreMissing_ShouldShowWarningDialog()`: 测试在未设置源图像或字符集时执行构建，是否会调用`IDialogService.ShowWarningAsync`。
    * `[Fact] public void StartBuildCommand_ShouldCallAutomationServiceWithCorrectParameters()`: 测试执行构建时，是否使用ViewModel中的所有配置（二值化、降噪等）创建了正确的`FontBuildRequestDto`对象，并传递给`_automationService.BuildFontLibraryAsync`。
    * `[Fact] public void StartBuildCommand_ShouldUpdateProgressDuringBuild()`: 模拟`IProgress<FontBuildProgressDto>`的回调，测试`BuildProgress`和`BuildStatus`属性能否被正确更新。
    * `[Fact] public void StartBuildCommand_OnSuccess_ShouldShowSuccessDialogAndLoadPreviews()`: 模拟构建成功，测试是否调用`IDialogService.ShowSuccessAsync`并加载了字符预览。
    * `[Fact] public void StartBuildCommand_OnFailure_ShouldShowErrorDialog()`: 模拟构建失败，测试是否调用`IDialogService.ShowErrorAsync`。
    * `[Fact] public void StartBuildCommand_ShouldToggleIsBuildingInProgress()`: 测试在构建期间`IsBuildingInProgress`属性是否被正确管理。

### 2.4 `TextSearchViewModel` 测试用例

**目标**：测试文字搜索功能的逻辑，包括搜索参数的配置、实时搜索的触发、搜索结果的解析和历史记录的管理。

* **命令测试**
    * `[Fact] public void SelectRegionCommand_ShouldOpenDialogAndUpdateSearchArea()`: 测试执行“选择区域”命令时，是否调用`IDialogService`打开区域选择对话框，并用其返回值更新`SearchX`, `SearchY`, `SearchWidth`, `SearchHeight`属性。
    * `[Fact] public void LoadFontCommand_ShouldOpenFileAndSetFontStatus()`: 测试加载字库命令是否调用`IFileService`，并根据结果更新`CurrentFontPath`和`IsFontLoaded`状态。
    * `[Fact] public void StartSearchCommand_WhenFontNotLoaded_ShouldShowWarning()`: 测试在字库未加载时执行搜索，应显示警告。
    * `[Fact] public void StartSearchCommand_ShouldCallAutomationServiceWithCorrectSearchParameters()`: 测试是否基于ViewModel的属性（区域、目标文字、颜色、相似度等）构建了正确的`SearchRequestDto`并调用了搜索服务。
    * `[Fact] public void StartSearchCommand_ShouldPopulateSearchResultsOnSuccess()`: 模拟搜索服务返回多个结果，测试`SearchResults`集合是否被正确填充为`SearchResultModel`列表。
    * `[Fact] public void StartSearchCommand_ShouldUpdateStatusMessageWithResults()`: 测试搜索结束后，`StatusMessage`是否能正确反映搜索耗时和结果数量。
    * `[Fact] public void StartSearchCommand_ShouldAddTargetToSearchHistory()`: 测试搜索成功后，`SearchTargets`是否被添加到了`SearchHistory`集合中。

* **实时搜索逻辑测试**
    * `[Fact] public void RealTimeSearch_WhenEnabled_ShouldTriggerSearchOnTargetChange()`: 测试当`IsRealTimeSearchEnabled`为`true`时，修改`SearchTargets`属性是否会在短暂延迟后触发`StartSearchAsync`方法。（可使用模拟的`Timer`进行测试）。
    * `[Fact] public void RealTimeSearch_WhenDisabled_ShouldNotTriggerSearchOnTargetChange()`: 测试当`IsRealTimeSearchEnabled`为`false`时，修改`SearchTargets`属性不会触发搜索。

### 2.5 `ColorPickerViewModel` 测试用例

**目标**：测试屏幕取色器的核心逻辑，包括启动/停止、颜色信息的实时更新、格式转换和历史记录功能。

* **命令与状态测试**
    * `[Fact] public void StartPickingCommand_ShouldHideMainWindowAndStartTimer()`: 测试启动取色时，是否请求最小化主窗口并启动了用于更新颜色信息的`Timer`。
    * `[Fact] public void StopPickingCommand_ShouldRestoreMainWindowAndStopTimer()`: 测试停止取色时，是否恢复主窗口并停止了`Timer`。

* **颜色更新逻辑测试 (`UpdateColorInfo` method)**
    * `[Fact] public void UpdateColorInfo_ShouldFetchColorAndPositionFromScreenService()`: 模拟`Timer`回调，测试是否调用了`IScreenService.GetPixelColor`和获取鼠标位置的方法。
    * `[Fact] public void UpdateColorInfo_ShouldUpdateColorProperties()`: 基于模拟的`IScreenService`返回的颜色，验证`CurrentColor`、`RedValue`、`GreenValue`、`BlueValue`等属性是否正确更新。
    * `[Fact] public void UpdateColorInfo_ShouldCalculateHsvAndLabValues()`: 提供一个已知的RGB颜色，验证转换后的HSV和Lab值是否在预期范围内。
    * `[Fact] public void UpdateColorInfo_ShouldUpdateFormattedColorString()`: 切换`SelectedColorFormat`，验证`FormattedColor`属性是否生成了对应格式的字符串（HEX, RGB等）。

* **功能逻辑测试**
    * `[Fact] public void ConfirmColor_ShouldAddColorToHistoryAndStopPicking()`: 模拟用户点击确认颜色，测试`CurrentColor`是否被添加到`ColorHistory`的开头，并且是否调用了`StopPicking`逻辑。
    * `[Fact] public void ColorHistory_ShouldNotExceedMaxSize()`: 测试当颜色历史记录超过预设上限时，最早的记录是否被移除。

---

## 3. UI服务（Services） TDD 指南

对于UI服务，我们的目标是测试其实现的正确性，或者为ViewModel测试提供可靠的模拟实现。

* **`DialogService` 测试**
    * 由于`DialogService`直接操作UI窗口，单元测试其实现较为困难。开发时应依赖`IDialogService`接口，在ViewModel测试中对其进行模拟，验证**是否在正确的时机调用了正确的方法**（如`ShowErrorAsync`）。

* **`FileService` 测试**
    * 与`DialogService`类似，在ViewModel测试中模拟`IFileService`接口，验证是否调用了`OpenFile`或`SaveFile`等方法。

* **`ThemeService` 测试**
    * `[Fact] public void SetTheme_WhenCalledWithDarkTheme_ShouldUpdatePaletteHelper()`: 测试调用`SetTheme(true)`时，是否正确调用了`MaterialDesign`的`PaletteHelper`来切换到深色主题。
    * `[Fact] public void SetTheme_ShouldUpdateCustomColorResources()`: 测试切换主题时，是否更新了`Application.Current.Resources`中的自定义颜色画刷（如`BackgroundBrush`）。
    * `[Fact] public void SetTheme_ShouldRaiseThemeChangedEvent()`: 测试切换主题后，是否正确触发了`ThemeChanged`事件。

---

## 4. 自定义控件（Custom Controls） TDD 指南

对自定义控件的逻辑进行单元测试是保证其可靠性的关键。

* **`ImagePreviewControl` 逻辑测试**
    * `[Fact] public void MouseWheel_ShouldChangeZoomFactor()`: 模拟鼠标滚轮事件，测试`ZoomFactor`属性是否按预期缩放。
    * `[Fact] public void MouseDrag_ShouldChangeTranslateTransform()`: 模拟鼠标拖拽事件，测试`TranslateTransform`的X和Y值是否正确改变。
    * `[Fact] public void FitToWindow_ShouldCalculateCorrectScaleAndResetTranslation()`: 给定控件尺寸和图像尺寸，测试`FitToWindow`方法计算出的`ZoomFactor`是否正确，并且位移是否归零。
    * `[Fact] public void AddAnnotation_ShouldRenderAnnotationOnCanvas()`: 测试添加标注对象后，控件的渲染逻辑是否包含了该标注的绘制指令。

---

## 5. 开发流程建议

1.  **选择任务**：从一个小的功能点开始，例如“实现截图VM的初始化逻辑”。
2.  **编写测试**：在测试项目中，为`ScreenCaptureViewModel`编写`Constructor_ShouldLoadDisplaysAndSetDefaultValues`测试。此时该测试会失败。
3.  **实现功能**：在`ScreenCaptureViewModel`的构造函数中，编写代码调用服务获取显示器列表并设置默认值，直到测试通过。
4.  **重构代码**：检查构造函数中的代码，看是否有可以优化的地方，例如提取方法、简化逻辑等。确保重构后所有测试依然通过。
5.  **重复循环**：继续下一个测试用例，例如“测试‘开始截图’命令”，重复“红-绿-重构”的循环，逐步完成整个ViewModel的开发。

遵循本指南，开发团队可以系统性地、高质量地完成UI层的重构工作，最终交付一个稳定、可维护且易于扩展的现代化桌面应用程序。