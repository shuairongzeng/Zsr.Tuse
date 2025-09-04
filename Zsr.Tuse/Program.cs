using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.CommandLine;
using Zsr.Tuse.Application.Configuration;
using Zsr.Tuse.Application.DTOs;
using Zsr.Tuse.Application.Services;

namespace Zsr.Tuse.Console;

/// <summary>
/// Zsr.Tuse 屏幕自动化工具 - 第5阶段控制台应用实现
/// 基于 System.CommandLine 的现代命令行工具
/// </summary>
internal class Program
{
    static async Task<int> Main(string[] args)
    {
        // 创建根命令
        var rootCommand = new RootCommand("Zsr.Tuse - 屏幕自动化工具控制台版本")
        {
            CreateSearchCommand(),
            CreateBuildFontCommand(),
            CreateStatusCommand()
        };

        return await rootCommand.InvokeAsync(args);
    }

    /// <summary>
    /// 创建文本搜索命令
    /// </summary>
    private static Command CreateSearchCommand()
    {
        var searchCommand = new Command("search", "在屏幕上搜索指定文本");

        var textOption = new Option<string>("--text", "要搜索的文本") { IsRequired = true };
        var xOption = new Option<int>("--x", "搜索区域左上角X坐标") { IsRequired = true };
        var yOption = new Option<int>("--y", "搜索区域左上角Y坐标") { IsRequired = true };
        var widthOption = new Option<int>("--width", "搜索区域宽度") { IsRequired = true };
        var heightOption = new Option<int>("--height", "搜索区域高度") { IsRequired = true };
        var colorOption = new Option<string>("--color", "颜色格式 (如: e6c89b-000000)") { IsRequired = true };
        var similarityOption = new Option<double>("--similarity", () => 0.9, "相似度阈值 (0.0-1.0)");
        var fontOption = new Option<string>("--font", "字库文件路径") { IsRequired = true };

        searchCommand.AddOption(textOption);
        searchCommand.AddOption(xOption);
        searchCommand.AddOption(yOption);
        searchCommand.AddOption(widthOption);
        searchCommand.AddOption(heightOption);
        searchCommand.AddOption(colorOption);
        searchCommand.AddOption(similarityOption);
        searchCommand.AddOption(fontOption);

        searchCommand.SetHandler(async (text, x, y, width, height, color, similarity, font) =>
        {
            var serviceProvider = CreateServiceProvider();
            var automationService = serviceProvider.GetRequiredService<IAutomationApplicationService>();

            var request = new SearchRequestDto
            {
                Text = text,
                X = x,
                Y = y,
                Width = width,
                Height = height,
                ColorFormat = color,
                Similarity = similarity,
                FontPath = font
            };

            System.Console.WriteLine($"开始搜索文本: '{text}'");
            System.Console.WriteLine($"搜索区域: ({x}, {y}, {width}, {height})");
            System.Console.WriteLine($"相似度: {similarity:F2}");

            try
            {
                var result = await automationService.SearchTextAsync(request);

                if (string.IsNullOrEmpty(result.ErrorMessage) && result.IsFound)
                {
                    System.Console.WriteLine("✓ 搜索成功!");
                    System.Console.WriteLine($"  位置: ({result.X}, {result.Y})");
                    System.Console.WriteLine($"  匹配文本: {result.MatchedText}");
                    System.Console.WriteLine($"  置信度: {result.Confidence:F2}");
                }
                else if (string.IsNullOrEmpty(result.ErrorMessage))
                {
                    System.Console.WriteLine("× 未找到指定文本");
                }
                else
                {
                    System.Console.WriteLine($"× 搜索失败: {result.ErrorMessage}");
                }
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"× 发生错误: {ex.Message}");
            }
        }, textOption, xOption, yOption, widthOption, heightOption, colorOption, similarityOption, fontOption);

        return searchCommand;
    }

    /// <summary>
    /// 创建字库构建命令
    /// </summary>
    private static Command CreateBuildFontCommand()
    {
        var buildCommand = new Command("build-font", "从图片构建字库文件");

        var imageOption = new Option<string>("--image", "源图片文件路径") { IsRequired = true };
        var charsOption = new Option<string>("--chars", "字符集") { IsRequired = true };
        var outputOption = new Option<string>("--output", "输出字库文件路径") { IsRequired = true };

        buildCommand.AddOption(imageOption);
        buildCommand.AddOption(charsOption);
        buildCommand.AddOption(outputOption);

        buildCommand.SetHandler(async (image, chars, output) =>
        {
            var serviceProvider = CreateServiceProvider();
            var automationService = serviceProvider.GetRequiredService<IAutomationApplicationService>();

            var request = new FontBuildRequestDto
            {
                ImagePath = image,
                CharacterSet = chars,
                OutputPath = output
            };

            System.Console.WriteLine($"开始构建字库...");
            System.Console.WriteLine($"源图片: {image}");
            System.Console.WriteLine($"字符集: {chars} (共 {chars.Length} 个字符)");
            System.Console.WriteLine($"输出路径: {output}");

            try
            {
                var result = await automationService.BuildFontLibraryAsync(request);

                if (result.IsSuccess)
                {
                    System.Console.WriteLine("✓ 字库构建成功!");
                    System.Console.WriteLine($"  字符数: {result.CharacterCount}");
                    System.Console.WriteLine($"  耗时: {result.ProcessingTimeMs} ms");
                    System.Console.WriteLine($"  输出文件: {result.OutputPath}");
                }
                else
                {
                    System.Console.WriteLine($"× 字库构建失败: {result.ErrorMessage}");
                }
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"× 发生错误: {ex.Message}");
            }
        }, imageOption, charsOption, outputOption);

        return buildCommand;
    }

    /// <summary>
    /// 创建状态查询命令
    /// </summary>
    private static Command CreateStatusCommand()
    {
        var statusCommand = new Command("status", "查询系统状态");

        statusCommand.SetHandler(async () =>
        {
            var serviceProvider = CreateServiceProvider();
            var automationService = serviceProvider.GetRequiredService<IAutomationApplicationService>();

            try
            {
                var status = await automationService.GetSystemStatusAsync();

                System.Console.WriteLine("=== Zsr.Tuse 系统状态 ===");
                System.Console.WriteLine($"版本: {status.Version}");
                System.Console.WriteLine($"系统就绪: {(status.IsReady ? "✓" : "×")}");
                System.Console.WriteLine($"字库已加载: {(status.IsFontLoaded ? "✓" : "×")}");
                
                if (!string.IsNullOrEmpty(status.LoadedFontPath))
                {
                    System.Console.WriteLine($"当前字库: {status.LoadedFontPath}");
                }

                if (status.CharacterCount > 0)
                {
                    System.Console.WriteLine($"字符数量: {status.CharacterCount}");
                }

                System.Console.WriteLine($"最后更新: {status.LastUpdated:yyyy-MM-dd HH:mm:ss}");
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"× 获取状态失败: {ex.Message}");
            }
        });

        return statusCommand;
    }

    /// <summary>
    /// 创建服务提供者
    /// </summary>
    private static IServiceProvider CreateServiceProvider()
    {
        var services = new ServiceCollection();

        // 配置日志
        services.AddLogging(builder =>
        {
            builder.AddConsole();
            builder.SetMinimumLevel(LogLevel.Information);
        });

        // 添加Zsr.Tuse服务
        services.AddZsrTuseServices(options =>
        {
            options.DefaultSimilarity = 0.9;
            options.DefaultColorFormat = "ffffff-000000";
        });

        return services.BuildServiceProvider();
    }
}