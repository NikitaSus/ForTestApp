using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using ForTest.ViewModels;

namespace ForTest;

public partial class SettingsWindow : Window
{
    public SettingsWindow()
    {
        InitializeComponent();
    }

    public SettingsWindow(SettingsWindowViewModel viewModel)
    {
        InitializeComponent();

        DataContext = viewModel;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        SettingsWindowViewModel viewModel = DataContext as SettingsWindowViewModel;

        if (viewModel == null)
            return;

        Close(viewModel.GetSettings());
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        Close(null);
    }
}