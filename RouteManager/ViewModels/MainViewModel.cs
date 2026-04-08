using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using RouteManager.Models;
using RouteManager.Services;

namespace RouteManager.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly RouteService _routeService = new();

    public ObservableCollection<RouteEntry> Routes { get; } = new();

    private RouteEntry? _selectedRoute;
    public RouteEntry? SelectedRoute
    {
        get => _selectedRoute;
        set { _selectedRoute = value; OnPropertyChanged(); OnPropertyChanged(nameof(CanDelete)); }
    }

    private bool _isLoading;
    public bool IsLoading
    {
        get => _isLoading;
        set { _isLoading = value; OnPropertyChanged(); }
    }

    private string _statusText = "就绪";
    public string StatusText
    {
        get => _statusText;
        set { _statusText = value; OnPropertyChanged(); }
    }

    private bool _showAllRoutes;
    public bool ShowAllRoutes
    {
        get => _showAllRoutes;
        set { _showAllRoutes = value; OnPropertyChanged(); _ = RefreshRoutesAsync(); }
    }

    private bool _autoStart;
    public bool AutoStart
    {
        get => _autoStart;
        set
        {
            _autoStart = value;
            AutoStartService.SetAutoStart(value);
            OnPropertyChanged();
        }
    }

    public bool CanDelete => SelectedRoute != null;

    public MainViewModel()
    {
        _autoStart = AutoStartService.IsAutoStartEnabled();
    }

    public async Task RefreshRoutesAsync()
    {
        IsLoading = true;
        StatusText = "正在加载路由表...";
        try
        {
            var routes = ShowAllRoutes
                ? await _routeService.GetRoutesAsync()
                : await _routeService.GetPersistentRoutesAsync();

            Routes.Clear();
            foreach (var route in routes)
                Routes.Add(route);

            StatusText = $"共 {Routes.Count} 条路由 | 刷新时间: {DateTime.Now:HH:mm:ss}";
        }
        catch (Exception ex)
        {
            StatusText = $"加载失败: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task AddRouteAsync(string destination, string mask, string gateway, int metric)
    {
        IsLoading = true;
        StatusText = "正在添加路由...";
        try
        {
            var (success, message) = await _routeService.AddRouteAsync(destination, mask, gateway, metric);
            if (success)
            {
                StatusText = "路由添加成功";
                await RefreshRoutesAsync();
            }
            else
            {
                StatusText = $"添加失败: {message}";
                MessageBox.Show($"添加路由失败:\n{message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        catch (Exception ex)
        {
            StatusText = $"添加失败: {ex.Message}";
            MessageBox.Show($"添加路由失败:\n{ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task DeleteSelectedRouteAsync()
    {
        if (SelectedRoute == null) return;

        var route = SelectedRoute;
        var result = MessageBox.Show(
            $"确定要删除以下路由吗?\n\n目标: {route.Destination}\n掩码: {route.Mask}\n网关: {route.Gateway}",
            "确认删除",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes) return;

        IsLoading = true;
        StatusText = "正在删除路由...";
        try
        {
            var (success, message) = await _routeService.DeleteRouteAsync(route.Destination, route.Mask, route.Gateway);
            if (success)
            {
                StatusText = "路由删除成功";
                await RefreshRoutesAsync();
            }
            else
            {
                StatusText = $"删除失败: {message}";
                MessageBox.Show($"删除路由失败:\n{message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        catch (Exception ex)
        {
            StatusText = $"删除失败: {ex.Message}";
            MessageBox.Show($"删除路由失败:\n{ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            IsLoading = false;
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
