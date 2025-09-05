using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using Zsr.Tuse.UI.Configuration;
using Zsr.Tuse.UI.ViewModels;
using Zsr.Tuse.UI.Views;
using Zsr.Tuse.UI.Services;
using System.Threading.Tasks;

namespace Zsr.Tuse.UI
{
    public partial class App : System.Windows.Application
    {
        private ServiceProvider? _serviceProvider;

        protected override void OnStartup(StartupEventArgs e)
        {
            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);
            _serviceProvider = serviceCollection.BuildServiceProvider();

            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();

            base.OnStartup(e);
        }

        public void ConfigureServices(ServiceCollection services)
        {
            // 注册UI服务
            services.AddUIServices();
            
            // 注册窗口和ViewModel
            services.AddTransient<MainWindow>();
            services.AddTransient<MainWindowViewModel>();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _serviceProvider?.Dispose();
            base.OnExit(e);
        }
    }
}