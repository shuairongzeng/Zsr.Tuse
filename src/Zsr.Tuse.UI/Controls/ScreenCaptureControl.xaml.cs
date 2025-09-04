using System.Windows.Controls;
using Zsr.Tuse.UI.ViewModels;

namespace Zsr.Tuse.UI.Controls;

public partial class ScreenCaptureControl : UserControl
{
    public ScreenCaptureControl()
    {
        InitializeComponent();
        
        // 如果没有通过依赖注入设置DataContext，创建默认ViewModel
        if (DataContext == null)
        {
            DataContext = new ScreenCaptureViewModel();
        }
    }
}