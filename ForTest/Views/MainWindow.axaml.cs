using Avalonia.Controls;
using ForTest.Services;
using ForTest.ViewModels;

namespace ForTest.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            DialogService dialogService = new DialogService(this);

            DataContext = new MainWindowViewModel(dialogService);
        }
    }
}