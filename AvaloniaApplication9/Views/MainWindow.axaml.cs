using Avalonia.Controls;
using AvaloniaApplication9.ViewModels;
namespace AvaloniaApplication9.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel();
        }
    }
}