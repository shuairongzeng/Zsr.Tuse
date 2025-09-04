using System.Windows.Controls;
using Zsr.Tuse.UI.ViewModels;

namespace Zsr.Tuse.UI.Controls;

public partial class TextSearchControl : UserControl
{
    public TextSearchControl()
    {
        InitializeComponent();
        
        // 如果没有通过依赖注入设置DataContext，创建默认ViewModel
        if (DataContext == null)
        {
            DataContext = new TextSearchViewModel();
        }
    }
}