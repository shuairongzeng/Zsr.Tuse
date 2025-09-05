# HandyControls 迁移实施指导文档
## Phase 2-5 详细实施计划

本文档基于 HandyControls-Migration-Plan.md 第1阶段的完成情况，提供后续阶段的详细实施指导。

## Phase 1 完成状态

✅ **已完成的任务**：
- [x] 包依赖迁移：`MaterialDesignThemes 5.1.0` → `HandyControls 3.6.0`
- [x] App.xaml 基础主题配置迁移
- [x] ThemeService.cs 更新为HandyControls API
- [x] XAML命名空间引用更新（临时修复）

⚠️ **临时解决方案**：
- XAML控件使用临时的基础WPF控件确保编译通过
- 需要在后续阶段逐步替换为HandyControls专业控件

## Phase 2: 主窗口迁移（预计2-3天）

### 2.1 优先级任务

#### 高优先级（必须完成）
1. **MainWindow.xaml 迁移**
   - 位置：`src/Zsr.Tuse.UI/Views/MainWindow.xaml`
   - 目标：将所有MaterialDesign控件替换为HandyControls等价控件
   
   **关键映射关系**：
   ```xml
   <!-- 当前临时方案 -->
   <Border>  <!-- 临时替代 -->
   
   <!-- 目标HandyControls方案 -->
   <hc:Card Effect="{StaticResource EffectShadow2}">
   ```

2. **按钮样式迁移**
   - 替换 `materialDesign:ButtonAssist.CornerRadius` 
   - 使用 HandyControls 按钮样式

3. **图标系统迁移**
   - 替换 `materialDesign:PackIcon`
   - 评估HandyControls图标系统或使用Geometry图标

#### 中优先级
1. **工具栏迁移**
   ```xml
   <!-- 当前 -->
   <ToolBar Style="{DynamicResource MaterialDesignToolBar}">
   
   <!-- 目标 -->
   <hc:ButtonGroup Style="{StaticResource ButtonGroupSolid}">
   ```

2. **导航面板优化**
   - 使用HandyControls导航控件
   - 保持现有MVVM绑定逻辑

### 2.2 实施步骤

1. **备份当前工作**
   ```bash
   git add -A
   git commit -m "Phase 1 完成：基础架构迁移"
   ```

2. **逐段迁移MainWindow.xaml**
   - 菜单栏 → 工具栏 → 导航面板 → 内容区域 → 状态栏
   - 每完成一段进行编译测试

3. **样式统一**
   - 建立HandyControls样式规范
   - 确保视觉一致性

## Phase 3: 核心控件迁移（预计3-4天）

### 3.1 控件迁移优先级

#### 第一批：ScreenCaptureControl（1天）
**文件**：`src/Zsr.Tuse.UI/Controls/ScreenCaptureControl.xaml`

**迁移重点**：
```xml
<!-- 当前问题 -->
<Border>  <!-- 临时替代materialDesign:Card -->

<!-- 目标方案 -->
<hc:Card Margin="0,0,0,16" Effect="{StaticResource EffectShadow2}">
    <!-- 显示器选择 -->
    <hc:ComboBox Style="{StaticResource ComboBoxExtend}"
                 hc:InfoElement.Placeholder="选择显示器"/>
    
    <!-- 延迟设置 -->
    <hc:NumericUpDown Value="{Binding DelaySeconds}" 
                      Minimum="0" Maximum="10" 
                      hc:InfoElement.Title="延迟秒数"/>
    
    <!-- 进度显示 -->
    <hc:CircleProgressBar Value="{Binding Progress}" 
                          Maximum="100" 
                          Style="{StaticResource ProgressBarSuccessCircle}"/>
</hc:Card>
```

#### 第二批：ColorPickerControl（1天）
**文件**：`src/Zsr.Tuse.UI/Controls/ColorPickerControl.xaml`

**迁移亮点**：
```xml
<!-- HandyControls专业颜色选择器 -->
<hc:ColorPicker SelectedBrush="{Binding SelectedColor}"
                Style="{StaticResource ColorPickerExtend}"/>

<!-- 坐标显示优化 -->
<hc:UniformSpacingPanel Spacing="8" Orientation="Horizontal">
    <hc:NumericUpDown Value="{Binding MouseX}" hc:InfoElement.Title="X坐标"/>
    <hc:NumericUpDown Value="{Binding MouseY}" hc:InfoElement.Title="Y坐标"/>
</hc:UniformSpacingPanel>
```

#### 第三批：TextSearchControl（1天）
**文件**：`src/Zsr.Tuse.UI/Controls/TextSearchControl.xaml`

**迁移重点**：
```xml
<!-- 搜索输入框 -->
<hc:SearchBar Text="{Binding SearchText}"
              hc:InfoElement.Placeholder="输入要搜索的文本内容"/>

<!-- 相似度滑块 -->
<hc:Slider Value="{Binding SimilarityThreshold}"
           Minimum="0.1" Maximum="1.0"
           Style="{StaticResource SliderExtend}"
           hc:InfoElement.Title="相似度阈值"/>
```

#### 第四批：FontBuilderControl（1天）
**文件**：`src/Zsr.Tuse.UI/Controls/FontBuilderControl.xaml`

**迁移重点**：
```xml
<!-- 文件选择 -->
<hc:TextBox Text="{Binding FontImagePath}"
            hc:InfoElement.Placeholder="选择字体图片文件路径">
    <hc:TextBox.AttachedProperties>
        <hc:InfoElement.ContentTemplate>
            <DataTemplate>
                <Button Style="{StaticResource ButtonIcon}"
                        hc:IconElement.Geometry="{StaticResource FolderGeometry}"
                        Command="{Binding SelectFileCommand}"/>
            </DataTemplate>
        </hc:InfoElement.ContentTemplate>
    </hc:TextBox.AttachedProperties>
</hc:TextBox>

<!-- 进度显示 -->
<hc:ProgressBar Value="{Binding BuildProgress}"
                Style="{StaticResource ProgressBarStripe}"
                hc:InfoElement.Title="构建进度"/>
```

### 3.2 通用迁移模式

#### 卡片容器迁移
```xml
<!-- 前 -->
<Border Background="White" CornerRadius="4" Margin="8">

<!-- 后 -->
<hc:Card Margin="8" Effect="{StaticResource EffectShadow2}">
```

#### 输入控件迁移
```xml
<!-- 文本输入 -->
<!-- 前 -->
<TextBox materialDesign:HintAssist.Hint="提示文字"/>

<!-- 后 -->
<hc:TextBox hc:InfoElement.Placeholder="提示文字"/>

<!-- 数值输入 -->
<!-- 后 -->
<hc:NumericUpDown Value="{Binding NumericValue}"
                  hc:InfoElement.Title="标题"/>
```

## Phase 4: 对话框和动画迁移（预计2天）

### 4.1 RegionSelectorDialog 迁移

**文件**：`src/Zsr.Tuse.UI/Dialogs/RegionSelectorDialog.xaml`

**迁移方案**：
```xml
<!-- 使用HandyControls全屏窗口 -->
<hc:Window x:Class="Zsr.Tuse.UI.Dialogs.RegionSelectorDialog"
           WindowState="Maximized"
           WindowStyle="None"
           AllowsTransparency="True"
           Background="Transparent">
    <!-- 使用HandyControls的遮罩层 -->
    <hc:Interaction.Behaviors>
        <hc:BlurWindowBehavior/>
    </hc:Interaction.Behaviors>
</hc:Window>
```

### 4.2 动画系统迁移

**文件**：`src/Zsr.Tuse.UI/Themes/Animations.xaml`

**当前问题**：
```xml
<!-- 编译错误 -->
<Style x:Key="AnimatedCardStyle" TargetType="materialDesign:Card">
```

**迁移方案**：
```xml
<!-- 使用HandyControls内置动画 -->
<Style x:Key="AnimatedCardStyle" TargetType="hc:Card">
    <Style.Triggers>
        <EventTrigger RoutedEvent="MouseEnter">
            <BeginStoryboard>
                <Storyboard>
                    <hc:ThicknessAnimation Storyboard.TargetProperty="Margin"
                                           From="8" To="4" Duration="0:0:0.2"/>
                </Storyboard>
            </BeginStoryboard>
        </EventTrigger>
    </Style.Triggers>
</Style>
```

## Phase 5: 服务层适配（预计1天）

### 5.1 DialogService 更新

**文件**：`src/Zsr.Tuse.UI/Services/DialogService.cs`

**迁移目标**：
```csharp
public class DialogService : IDialogService
{
    public async Task<bool> ShowConfirmationAsync(string message)
    {
        // 使用HandyControls对话框
        var result = MessageBox.Show(message, "确认", MessageBoxButton.YesNo, MessageBoxImage.Question);
        return result == MessageBoxResult.Yes;
    }

    public async Task<string?> ShowFileDialogAsync(string filter)
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Filter = filter
        };
        
        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }
}
```

### 5.2 ThemeService 完善

**当前状态**：✅ 已完成基础HandyControls API集成

**后续优化**：
```csharp
public void ApplyAccentColor(Color color)
{
    // HandyControls主题色彩应用
    ThemeManager.Current.AccentColor = new SolidColorBrush(color);
}

public void EnableSystemTheme(bool enable)
{
    // 系统主题跟随
    ThemeManager.Current.UsingSystemTheme = enable;
}
```

## 实施检查清单

### Phase 2 完成标准
- [ ] MainWindow.xaml 编译无错误
- [ ] 所有按钮正常显示和响应
- [ ] 主题切换功能正常
- [ ] 导航功能完整

### Phase 3 完成标准
- [ ] 所有4个核心控件迁移完成
- [ ] 控件功能与原版一致
- [ ] UI风格统一协调
- [ ] 数据绑定正常工作

### Phase 4 完成标准
- [ ] RegionSelectorDialog 正常工作
- [ ] 动画效果流畅
- [ ] 无编译错误或警告

### Phase 5 完成标准
- [ ] 所有服务层适配完成
- [ ] 主题系统功能完整
- [ ] 对话框服务正常

## 风险控制

### 高风险点
1. **控件行为差异**
   - 缓解措施：逐个控件测试，建立行为对比文档
   
2. **性能影响**
   - 缓解措施：每阶段完成后进行性能基准测试

3. **样式兼容性**
   - 缓解措施：保留关键自定义样式，渐进替换

### 回滚策略
```bash
# 每个Phase完成后创建标签
git tag "phase-2-complete"
git tag "phase-3-complete"

# 如需回滚
git checkout phase-1-complete
```

## 后续任务优化建议

### 开发效率提升
1. **创建迁移工具**
   - 自动化MaterialDesign → HandyControls转换
   - 减少手动修改工作量

2. **建立测试流程**
   - 每个控件迁移后立即测试
   - 确保功能不退化

3. **文档同步更新**
   - 同步更新开发者文档
   - 建立HandyControls使用规范

## 总结

Phase 1 已成功完成基础架构迁移，后续Phase 2-5 的工作量预计10-12天。建议按照本指导文档的优先级和步骤进行，确保每个阶段都能编译成功并保持功能完整性。

---
**文档版本**: v1.0  
**创建日期**: 2025-09-04  
**Phase 1 完成日期**: 2025-09-04  
**预计完成时间**: 2025-09-16