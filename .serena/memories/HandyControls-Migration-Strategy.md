# HandyControls 迁移策略记忆

## 项目背景
Zsr.Tuse WPF 项目当前使用 MaterialDesignThemes 5.1.0，计划迁移到 HandyControls 以获得更好的性能和更丰富的专业控件。

## 当前项目状况
- **架构**: MVVM 模式，使用 CommunityToolkit.Mvvm 8.2.2
- **主要组件**: MainWindow + 4个核心控件 + 对话框 + 自定义主题系统
- **核心控件**: ScreenCaptureControl, FontBuilderControl, TextSearchControl, ColorPickerControl
- **对话框**: RegionSelectorDialog (全屏区域选择)
- **主题**: 自定义动画资源字典 + Material Design 集成

## 迁移核心映射关系
| MaterialDesign | HandyControls | 用途 |
|----------------|---------------|------|
| materialDesign:Card | hc:Card | 卡片容器 |
| materialDesign:PackIcon | hc:UniformSpacingPanel + Path | 图标 |
| MaterialDesignButton | hc:Button | 按钮样式 |
| MaterialDesignTextBox | hc:TextBox | 文本输入 |
| MaterialDesignComboBox | hc:ComboBox | 下拉选择 |
| MaterialDesignToolBar | hc:ButtonGroup | 工具栏 |

## 6阶段迁移计划
1. **Phase 1** (1-2天): 基础架构 - 包依赖 + App.xaml + ThemeService
2. **Phase 2** (2-3天): MainWindow 迁移 - 主窗口布局和基本控件
3. **Phase 3** (3-4天): 核心控件迁移 - 4个主功能控件逐个迁移
4. **Phase 4** (2天): 对话框和动画 - RegionSelectorDialog + 动画系统
5. **Phase 5** (1天): 服务层适配 - DialogService + ThemeService完善
6. **Phase 6** (1-2天): 测试和优化 - 全面测试 + 性能优化

总计: 10-14个工作日

## HandyControls 核心优势
- **控件丰富**: 80+ 专业控件 vs MaterialDesign 基础控件
- **性能优异**: 轻量级设计，更快渲染
- **更新频繁**: 20-30天发布周期
- **专业特色**: 专业颜色选择器、区域选择控件
- **自动化支持**: 内置 UI Automation 支持
- **灵活定制**: 不受 Material Design 规范限制

## 关键实施要点
### App.xaml 配置
```xml
<Application xmlns:hc="https://handyorg.github.io/handycontrol">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <hc:ThemeResources/>
                <hc:Theme/>
            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Application.Resources>
</Application>
```

### ThemeService 更新
```csharp
HandyControls.Themes.ThemeManager.ApplyTheme(
    theme == AppTheme.Dark ? HandyControls.Themes.ApplicationTheme.Dark 
                           : HandyControls.Themes.ApplicationTheme.Light
);
```

## 风险控制
- **高风险**: 控件功能差异、样式兼容性 → 逐个测试 + 映射文档
- **中风险**: 动画效果、性能影响 → 使用内置动画 + 性能监控
- **回滚计划**: 快速回滚到原 MaterialDesign 配置

## 成功标准
- [ ] 所有现有功能正常工作
- [ ] UI 响应性不降低
- [ ] 内存使用不增加超过10%
- [ ] 所有单元测试通过
- [ ] UI 风格统一协调

## 文档状态
- 完整迁移计划文档: `HandyControls-Migration-Plan.md` (已生成)
- 创建日期: 2025-09-04
- 计划状态: 已制定，待实施

## 下一步行动
1. 创建迁移分支 `feature/handycontrols-migration`
2. 开始 Phase 1 基础架构迁移
3. 逐阶段实施并测试验证