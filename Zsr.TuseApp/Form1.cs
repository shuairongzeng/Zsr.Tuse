using OpenCvSharp;
using Zsr.TuseApp.Adapters;
using Zsr.TuseApp.Factories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Zsr.Tuse.Application.Services;
using Zsr.Tuse.Application.DTOs;
using Zsr.Tuse.Application.Configuration;

namespace Zsr.TuseApp
{
    public partial class Form1 : Form
    {
        private readonly IServiceProvider? _serviceProvider;

        public Form1()
        {
            InitializeComponent();
            _serviceProvider = ConfigureServices();
        }

        private IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();
            
            // 配置日志
            services.AddLogging(builder =>
            {
                builder.AddConsole();
                builder.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Information);
            });
            
            // 添加Zsr.Tuse服务
            services.AddZsrTuseServices();
            
            return services.BuildServiceProvider();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DemoLegacyCompatibility();
            Console.WriteLine();
            DemoModularArchitecture();
            Console.WriteLine();
            DemoApplicationService();
        }

        /// <summary>
        /// 演示向后兼容性：使用适配器保持原有接口
        /// </summary>
        private void DemoLegacyCompatibility()
        {
            Console.WriteLine("=== 演示向后兼容性（使用适配器） ===");
            
            // 准备一个名为 "dm_font.png" 的图片，里面写着 "等待结束"
            // 然后运行下面的代码
            FontBuilder.BuildFontFromFile("dm_font.png", "等", "my_game_font.json");

            // --- 使用适配器，保持原有接口不变 ---
            var finder = new LegacyTextFinderAdapter();
            bool loaded = finder.LoadFont("my_game_font.json");

            if (!loaded)
            {
                Console.WriteLine("加载字库失败!");
                return;
            }

            Console.WriteLine("字库加载成功，开始搜索...");

            // 假设我们在屏幕全模式下搜索大漠的登录
            Rect searchArea = new Rect(0, 0, 800, 600);
            string targetString = "等";
            string color = "e6c89b-000000"; // 这里是对应的颜色条件
            double similarity = 0.9;

            // 执行搜索 - 接口保持不变，但内部使用新架构
            OpenCvSharp.Point result = finder.FindStr(searchArea, targetString, color, similarity);

            // 输出结果
            if (result.X != -1)
            {
                Console.WriteLine($"找到了! 位置: X={result.X}, Y={result.Y}");
                // 这里可以做进一步移动鼠标或其它操作
            }
            else
            {
                Console.WriteLine("未找到指定的字符串");
            }
        }

        /// <summary>
        /// 演示新的模块化架构使用方式
        /// </summary>
        private void DemoModularArchitecture()
        {
            Console.WriteLine("=== 演示新的模块化架构 ===");
            
            // 使用工厂创建TextFinder实例
            var textFinder = TextFinderFactory.CreateDefault("my_game_font.json");
            if (textFinder == null)
            {
                Console.WriteLine("创建TextFinder失败!");
                return;
            }

            // 使用新的接口进行搜索
            var searchResult = textFinder.FindText(
                new Rect(0, 0, 800, 600), 
                "等", 
                "e6c89b-000000", 
                0.9);

            if (searchResult.IsFound)
            {
                Console.WriteLine($"找到了! 位置: X={searchResult.Position.X}, Y={searchResult.Position.Y}");
                Console.WriteLine($"匹配文本: {searchResult.MatchedText}");
                Console.WriteLine($"置信度: {searchResult.Confidence:F2}");
            }
            else
            {
                Console.WriteLine("未找到指定的字符串");
            }
        }

        /// <summary>
        /// 演示第5阶段：使用应用层服务的高级功能
        /// </summary>
        private async void DemoApplicationService()
        {
            Console.WriteLine("=== 演示第5阶段：应用层服务 ===");

            if (_serviceProvider == null)
            {
                Console.WriteLine("服务提供者未初始化！");
                return;
            }

            try
            {
                var automationService = _serviceProvider.GetRequiredService<IAutomationApplicationService>();

                // 1. 演示字库构建功能
                Console.WriteLine("1. 构建字库...");
                var buildRequest = new FontBuildRequestDto
                {
                    ImagePath = "dm_font.png",
                    CharacterSet = "等待结束",
                    OutputPath = "my_application_font.json"
                };

                var buildResult = await automationService.BuildFontLibraryAsync(buildRequest);
                if (buildResult.IsSuccess)
                {
                    Console.WriteLine($"字库构建成功! 字符数: {buildResult.CharacterCount}, 耗时: {buildResult.ProcessingTimeMs}ms");
                }
                else
                {
                    Console.WriteLine($"字库构建失败: {buildResult.ErrorMessage}");
                    return;
                }

                // 2. 演示文本搜索功能
                Console.WriteLine("2. 搜索文本...");
                var searchRequest = new SearchRequestDto
                {
                    X = 0,
                    Y = 0,
                    Width = 800,
                    Height = 600,
                    Text = "等",
                    ColorFormat = "e6c89b-000000",
                    Similarity = 0.9,
                    FontPath = "my_application_font.json"
                };

                var searchResult = await automationService.SearchTextAsync(searchRequest);
                if (string.IsNullOrEmpty(searchResult.ErrorMessage) && searchResult.IsFound)
                {
                    Console.WriteLine($"文本搜索成功! 位置: ({searchResult.X}, {searchResult.Y})");
                    Console.WriteLine($"匹配的文本: {searchResult.MatchedText}");
                    Console.WriteLine($"置信度: {searchResult.Confidence:F2}");
                }
                else if (string.IsNullOrEmpty(searchResult.ErrorMessage))
                {
                    Console.WriteLine("未找到指定文本");
                }
                else
                {
                    Console.WriteLine($"搜索失败: {searchResult.ErrorMessage}");
                }

                // 3. 演示系统状态查询
                Console.WriteLine("3. 查询系统状态...");
                var systemStatus = await automationService.GetSystemStatusAsync();
                Console.WriteLine($"系统版本: {systemStatus.Version}");
                Console.WriteLine($"字库已加载: {systemStatus.IsFontLoaded}");
                Console.WriteLine($"系统就绪: {systemStatus.IsReady}");
                if (!string.IsNullOrEmpty(systemStatus.LoadedFontPath))
                {
                    Console.WriteLine($"当前字库: {systemStatus.LoadedFontPath}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"应用服务演示出错: {ex.Message}");
            }
        }
    }
}