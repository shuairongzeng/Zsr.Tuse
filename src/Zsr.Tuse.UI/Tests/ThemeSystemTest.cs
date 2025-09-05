using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows;
using Zsr.Tuse.UI.Configuration;
using Zsr.Tuse.UI.Services;

namespace Zsr.Tuse.UI.Tests
{
    /// <summary>
    /// HandyControls主题系统测试
    /// </summary>
    public class ThemeSystemTest
    {
        private readonly IThemeService _themeService;
        private readonly IDialogService _dialogService;

        public ThemeSystemTest()
        {
            // 设置测试环境
            var services = new ServiceCollection();
            services.AddUIServices();
            var provider = services.BuildServiceProvider();
            
            _themeService = provider.GetRequiredService<IThemeService>();
            _dialogService = provider.GetRequiredService<IDialogService>();
        }

        /// <summary>
        /// 测试主题切换功能
        /// </summary>
        public async Task TestThemeSwitch()
        {
            try
            {
                Console.WriteLine("开始测试HandyControls主题切换...");
                
                // 测试明亮主题
                Console.WriteLine("切换到明亮主题...");
                _themeService.SetTheme(false);
                await Task.Delay(1000); // 等待主题应用
                
                // 显示成功通知
                await _dialogService.ShowSuccessGrowlAsync("明亮主题应用成功！");
                
                // 等待用户查看效果
                await Task.Delay(2000);
                
                // 测试暗黑主题
                Console.WriteLine("切换到暗黑主题...");
                _themeService.SetTheme(true);
                await Task.Delay(1000); // 等待主题应用
                
                // 显示成功通知
                await _dialogService.ShowSuccessGrowlAsync("暗黑主题应用成功！");
                
                Console.WriteLine("主题切换测试完成!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"主题测试失败: {ex.Message}");
                await _dialogService.ShowErrorGrowlAsync($"主题测试失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 测试Growl通知系统
        /// </summary>
        public async Task TestGrowlNotifications()
        {
            try
            {
                Console.WriteLine("开始测试Growl通知系统...");
                
                // 测试不同类型的通知
                await _dialogService.ShowInfoGrowlAsync("这是一个信息通知");
                await Task.Delay(1000);
                
                await _dialogService.ShowSuccessGrowlAsync("这是一个成功通知");
                await Task.Delay(1000);
                
                await _dialogService.ShowWarningGrowlAsync("这是一个警告通知");
                await Task.Delay(1000);
                
                await _dialogService.ShowErrorGrowlAsync("这是一个错误通知");
                await Task.Delay(1000);
                
                Console.WriteLine("Growl通知测试完成!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Growl测试失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 测试对话框功能
        /// </summary>
        public async Task TestDialogs()
        {
            try
            {
                Console.WriteLine("开始测试对话框功能...");
                
                // 测试不同类型的对话框
                await _dialogService.ShowMessageAsync("测试", "这是一个普通消息对话框");
                await Task.Delay(500);
                
                await _dialogService.ShowSuccessAsync("成功", "这是一个成功对话框");
                await Task.Delay(500);
                
                await _dialogService.ShowWarningAsync("警告", "这是一个警告对话框");  
                await Task.Delay(500);
                
                await _dialogService.ShowErrorAsync("错误", "这是一个错误对话框");
                await Task.Delay(500);
                
                // 测试确认对话框
                var confirmed = await _dialogService.ShowConfirmationAsync("你确定要继续测试吗？");
                Console.WriteLine($"确认结果: {confirmed}");
                
                Console.WriteLine("对话框测试完成!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"对话框测试失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 运行完整测试套件
        /// </summary>
        public async Task RunFullTest()
        {
            Console.WriteLine("===== HandyControls功能测试开始 =====");
            
            await TestThemeSwitch();
            await Task.Delay(1000);
            
            await TestGrowlNotifications();
            await Task.Delay(1000);
            
            await TestDialogs();
            
            Console.WriteLine("===== HandyControls功能测试完成 =====");
        }
    }
}