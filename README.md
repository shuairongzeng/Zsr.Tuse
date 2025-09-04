# Zsr.Tuse - 智能屏幕自动化工具

一个基于 OpenCV 的高性能屏幕自动化工具，专注于图像识别、文字识别和模板匹配。

## 🚀 主要功能

- **找图找色** - 在屏幕指定区域搜索目标图像和颜色
- **区域找图找色** - 支持自定义区域的精确图像匹配
- **智能文字识别** - 基于字库模板的高精度文字识别
- **字库制作** - 可视化字库模板制作工具
- **找图模板制作** - 图像模板创建和管理

## 📦 项目结构

- **Zsr.Tuse** - 现代化命令行工具 (CLI)
- **Zsr.TuseApp** - Windows Forms 图形界面 (Legacy GUI)
- **Zsr.Tuse.UI** - 现代化 WPF 图形界面 (Modern GUI)

## 🛠️ 技术特性

- **.NET 8.0** - 最新的 .NET 框架
- **OpenCV 4.11** - 强大的计算机视觉库
- **模板匹配算法** - 高精度的图像识别
- **多线程处理** - 异步操作提升性能
- **Material Design** - 现代化的用户界面

## 🎯 快速开始

### 环境要求

- Windows 10/11
- .NET 8.0 Runtime
- Visual Studio 2022 (开发)

### 安装

```bash
git clone https://github.com/shuairongzeng/Zsr.Tuse.git
cd Zsr.Tuse
dotnet restore
dotnet build
```

### 使用方法

#### 1. 命令行工具 (CLI)

**文字搜索**
```bash
dotnet run --project Zsr.Tuse -- search --text "目标文字" --x 0 --y 0 --width 800 --height 600 --color "e6c89b-000000" --font "font.json"
```

**制作字库**
```bash
dotnet run --project Zsr.Tuse -- build-font --image "字库图片.png" --chars "例子文字" --output "my_font.json"
```

**系统状态**
```bash
dotnet run --project Zsr.Tuse -- status
```

#### 2. 图形界面工具

**传统界面 (Windows Forms)**
```bash
dotnet run --project Zsr.TuseApp
```

**现代界面 (WPF)**
```bash
dotnet run --project src/Zsr.Tuse.UI
```

## 📋 功能详解

### 🔍 找图找色功能

- 支持全屏或指定区域搜索
- 可调节相似度阈值 (0.0-1.0)
- 支持多种颜色格式
- 实时预览搜索结果

### 📝 文字识别功能

- 基于模板匹配的 OCR 识别
- 支持中英文字符
- 可自定义字库模板
- 多字符串联匹配

### 🎨 字库制作工具

- 可视化字符模板编辑
- 批量字符处理
- 模板预览和验证
- JSON 格式字库导出

### 🖼️ 图像模板功能

- 图像模板创建和编辑
- 模板相似度调节
- 批量模板管理
- 区域选择工具

## ⚙️ 配置选项

### 颜色格式

项目使用自定义颜色格式：`"e6c89b-000000"`
- 前半部分 (e6c89b) - 目标颜色的十六进制值
- 后半部分 (000000) - 颜色容差范围

### 相似度设置

- **推荐值**: 0.9 (90% 相似度)
- **范围**: 0.0 - 1.0
- **精确匹配**: 1.0
- **模糊匹配**: 0.7-0.8

## 🧪 开发测试

```bash
# 运行所有测试
dotnet test

# 代码覆盖率测试
dotnet test --collect:"XPlat Code Coverage"

# 性能基准测试
dotnet run --project Zsr.Tuse.Tests --configuration Release
```

## 🤝 贡献指南

1. Fork 本仓库
2. 创建特性分支 (`git checkout -b feature/新功能`)
3. 提交更改 (`git commit -am '添加新功能'`)
4. 推送分支 (`git push origin feature/新功能`)
5. 创建 Pull Request

## 📄 开源协议

本项目采用 MIT 协议开源 - 查看 [LICENSE](LICENSE) 文件了解详情

## 📞 联系方式

- 项目主页：https://github.com/shuairongzeng/Zsr.Tuse
- 问题反馈：https://github.com/shuairongzeng/Zsr.Tuse/issues

---

⭐ 如果这个项目对你有帮助，请给个 Star 支持一下！