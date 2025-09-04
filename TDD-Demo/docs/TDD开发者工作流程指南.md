# TDD开发者工作流程指南

## 🎯 TDD如何指导真实功能开发

通过上面的4轮TDD演示，我们展示了如何从"纸面上的测试策略"转化为"实际工作中的开发指导"。

## 📋 开发者日常工作清单

### 每次开发新功能的具体步骤

#### 第1阶段：Red - 写失败的测试
```bash
# 1. 创建测试文件
# 文件命名：{功能名}Tests.cs

# 2. 写测试用例，驱动接口设计
[Fact]
public void MethodName_Condition_ExpectedBehavior()
{
    // Arrange - 准备测试数据
    // Act - 执行被测方法
    // Assert - 验证结果
}

# 3. 运行测试，确认失败
dotnet test --logger "console;verbosity=normal"
```

**时间控制：10-15分钟**
- 专注于"what"而不是"how"
- 通过测试定义接口
- 测试必须失败，确认Red状态

#### 第2阶段：Green - 最简实现
```bash
# 4. 写最少代码让测试通过
# 关键原则：不考虑完美，只求通过

# 5. 频繁运行测试
dotnet test

# 6. 确认所有测试通过
```

**时间控制：10-20分钟**
- 抵制过度设计的诱惑
- 允许"丑陋"的代码暂时存在
- 绿色测试是第一优先级

#### 第3阶段：Refactor - 改进设计
```bash
# 7. 重构代码，但保持测试通过
# - 提取接口
# - 分离关注点
# - 优化算法

# 8. 每次重构后运行测试
dotnet test

# 9. 考虑添加新测试用例
```

**时间控制：15-30分钟**
- 在绿色状态下重构
- 每个小改动都要跑测试
- 重构不改变外部行为

### TDD循环的时间控制

| 阶段 | 目标时间 | 最大时间 | 失控信号 |
|------|----------|----------|-----------|
| Red | 10-15分钟 | 25分钟 | 想不出如何测试 |
| Green | 10-20分钟 | 30分钟 | 实现太复杂 |
| Refactor | 15-30分钟 | 45分钟 | 大幅修改架构 |

**总循环时间：35-65分钟**

如果超时，说明步子迈太大，需要拆分任务。

## 🔥 处理测试失败的情况

### Red阶段测试失败（期望的）
```bash
# ✅ 正常情况：编译错误
error CS0246: 找不到类型或命名空间名

# ✅ 正常情况：断言失败
Expected True but was False

# ❌ 异常情况：测试通过了
# 说明：可能已经有实现，或者测试写错了
```

### Green阶段测试失败（需要修复）
```bash
# 🔧 常见原因1：实现有bug
# 解决：修复代码逻辑

# 🔧 常见原因2：测试假设错误
# 解决：重新审视测试用例

# 🔧 常见原因3：依赖未Mock
# 解决：添加Mock设置
```

### Refactor阶段测试失败（严重问题）
```bash
# 🚨 立即停止重构！
# 回滚到最后一个绿色状态
git checkout -- .

# 分析失败原因：
# 1. 重构步子太大？
# 2. 改变了外部行为？
# 3. 依赖注入有问题？
```

## 📝 代码提交和集成的最佳实践

### 提交频率
```bash
# ✅ 推荐：每完成一个TDD循环就提交
git add .
git commit -m "feat: 添加ITextFinder基本接口 [Red-Green-Refactor]"

# ✅ 推荐：在每个Green阶段提交
git commit -m "feat: 实现TextFinder.FindText基础功能 [Green]"

# ✅ 推荐：重构完成后提交
git commit -m "refactor: 提取IScreenCapture接口 [Refactor]"
```

### 提交消息格式
```bash
# 格式：<type>: <description> [TDD阶段]
# 类型：
#   feat: 新功能
#   test: 测试用例
#   refactor: 重构
#   fix: 修复

# 示例：
git commit -m "test: 添加TextFinder多选项查找测试 [Red]"
git commit -m "feat: 实现屏幕截图集成 [Green]"
git commit -m "refactor: 分离图像处理服务 [Refactor]"
```

### 集成前检查清单
```bash
# ✅ 所有测试通过
dotnet test

# ✅ 代码覆盖率符合标准
dotnet test --collect:"XPlat Code Coverage"

# ✅ 静态代码分析通过
dotnet build --configuration Release

# ✅ 集成测试通过（如果有）
dotnet test --filter Category=Integration
```

## 🚀 进阶技巧

### 测试驱动的接口设计
```csharp
// ❌ 先写实现再写测试
public class BadExample 
{
    public string DoSomething(int param) { /* 复杂实现 */ }
}

// ✅ 测试驱动接口设计
[Fact]
public void DoSomething_ValidInput_ReturnsExpectedResult()
{
    // 这个测试驱动我们思考：
    // 1. 方法名应该更具体吗？
    // 2. 参数类型合适吗？
    // 3. 返回值类型表达意图了吗？
    // 4. 需要异常处理吗？
}
```

### 依赖注入的TDD模式
```csharp
// 1. 测试先写，驱动依赖设计
[Fact]
public void FindText_UsesScreenCapture_CallsCaptureRegion()
{
    var mockScreenCapture = new Mock<IScreenCapture>();
    var finder = new TextFinder(mockScreenCapture.Object);
    // ...
    mockScreenCapture.Verify(sc => sc.CaptureRegion(It.IsAny<Rect>()), Times.Once);
}

// 2. 这个测试驱动我们创建：
//    - IScreenCapture接口
//    - TextFinder的构造函数注入
//    - CaptureRegion方法的签名
```

### Mock对象的最佳实践
```csharp
// ✅ 好的Mock：模拟行为，验证交互
var mockService = new Mock<IService>();
mockService.Setup(s => s.Process(It.IsAny<Data>()))
           .Returns(expectedResult);
mockService.Verify(s => s.Process(It.IsAny<Data>()), Times.Once);

// ❌ 避免：过度Mock内部实现细节
// 只Mock直接依赖，不要Mock被测试类的内部方法
```

## 🎯 从演示学到的关键原则

### 1. 渐进式设计
- 第1轮：基本接口
- 第2轮：屏幕截图集成
- 第3轮：图像处理
- 第4轮：模板匹配

每轮都是在前一轮的基础上增加功能，而不是重写。

### 2. 测试驱动架构
```csharp
// 不是先设计架构再写测试
// 而是通过测试需求驱动架构演进

// 测试需要Mock IScreenCapture => 创建接口
// 测试需要验证调用 => 设计方法签名
// 测试需要返回值 => 定义结果类型
```

### 3. 向后兼容的演进
```csharp
// 每次添加新功能，保持旧功能不变
public TextFinder() { }  // 第1轮的构造函数
public TextFinder(IScreenCapture sc, IImageProcessor ip) { }  // 第2轮添加
public TextFinder(IScreenCapture sc, IImageProcessor ip, 
                  ITemplateMatching tm, IFontLibrary fl) { }  // 第3轮添加
```

这就是TDD指导真实开发的完整流程！