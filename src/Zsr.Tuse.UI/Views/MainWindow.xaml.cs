using System.Windows;
using Zsr.Tuse.UI.ViewModels;

namespace Zsr.Tuse.UI.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        public MainWindow(MainWindowViewModel viewModel) : this()
        {
            DataContext = viewModel;
        }
    }
}
