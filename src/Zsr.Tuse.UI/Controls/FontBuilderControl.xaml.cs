using System.Windows.Controls;
using Zsr.Tuse.UI.ViewModels;
using Zsr.Tuse.UI.Converters;

namespace Zsr.Tuse.UI.Controls;

public partial class FontBuilderControl : UserControl
{
    public FontBuilderControl()
    {
        InitializeComponent();
        
        // 如果没有通过依赖注入设置DataContext，创建默认ViewModel
        if (DataContext == null)
        {
            DataContext = new FontBuilderViewModel();
        }
    }
}