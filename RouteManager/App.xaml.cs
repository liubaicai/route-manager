using System.Drawing;
using System.Text;
using System.Windows;
using Forms = System.Windows.Forms;

namespace RouteManager;

public partial class App : System.Windows.Application
{
    private Forms.NotifyIcon? _trayIcon;
    private MainWindow? _mainWindow;

    private void Application_Startup(object sender, StartupEventArgs e)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        _mainWindow = new MainWindow();

        SetupTrayIcon();

        bool startMinimized = e.Args.Contains("--minimized");
        if (!startMinimized)
        {
            _mainWindow.Show();
        }
    }

    private void SetupTrayIcon()
    {
        _trayIcon = new Forms.NotifyIcon
        {
            Text = "路由管理器",
            Visible = true
        };

        // Try to load the icon from resources, fallback to system icon
        try
        {
            var iconUri = new Uri("pack://application:,,,/route.ico", UriKind.Absolute);
            var stream = GetResourceStream(iconUri)?.Stream;
            _trayIcon.Icon = stream != null ? new Icon(stream) : SystemIcons.Application;
        }
        catch
        {
            _trayIcon.Icon = SystemIcons.Application;
        }

        var contextMenu = new Forms.ContextMenuStrip();
        contextMenu.Items.Add("显示主窗口", null, (_, _) => ShowMainWindow());
        contextMenu.Items.Add(new Forms.ToolStripSeparator());
        contextMenu.Items.Add("退出", null, (_, _) => ExitApplication());
        _trayIcon.ContextMenuStrip = contextMenu;

        _trayIcon.DoubleClick += (_, _) => ShowMainWindow();
    }

    private void ShowMainWindow()
    {
        if (_mainWindow == null) return;
        _mainWindow.Show();
        _mainWindow.WindowState = WindowState.Normal;
        _mainWindow.Activate();
    }

    private void ExitApplication()
    {
        _trayIcon?.Dispose();
        _trayIcon = null;
        _mainWindow?.ForceClose();
        Shutdown();
    }
}

