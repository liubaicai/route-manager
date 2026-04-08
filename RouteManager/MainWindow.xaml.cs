using System.Windows;
using RouteManager.ViewModels;

namespace RouteManager;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _viewModel;
        Loaded += async (_, _) => await _viewModel.RefreshRoutesAsync();
    }

    private async void BtnRefresh_Click(object sender, RoutedEventArgs e)
    {
        await _viewModel.RefreshRoutesAsync();
    }

    private async void BtnAdd_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new AddRouteDialog { Owner = this };
        if (dialog.ShowDialog() == true)
        {
            await _viewModel.AddRouteAsync(
                dialog.Destination, dialog.SubnetMask,
                dialog.Gateway, dialog.Metric);
        }
    }

    private async void BtnDelete_Click(object sender, RoutedEventArgs e)
    {
        await _viewModel.DeleteSelectedRouteAsync();
    }

    private void Window_StateChanged(object sender, System.EventArgs e)
    {
        if (WindowState == WindowState.Minimized)
        {
            Hide();
        }
    }

    private void Window_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        e.Cancel = true;
        Hide();
    }

    public void ForceClose()
    {
        Closing -= Window_Closing;
        Close();
    }
}