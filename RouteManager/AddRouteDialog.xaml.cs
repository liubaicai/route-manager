using System.Net;
using System.Windows;

namespace RouteManager;

public partial class AddRouteDialog : Window
{
    public string Destination { get; private set; } = string.Empty;
    public string SubnetMask { get; private set; } = string.Empty;
    public string Gateway { get; private set; } = string.Empty;
    public int Metric { get; private set; }

    public AddRouteDialog()
    {
        InitializeComponent();
        txtGateway.Focus();
    }

    private void BtnOk_Click(object sender, RoutedEventArgs e)
    {
        if (!IPAddress.TryParse(txtDestination.Text.Trim(), out _))
        {
            MessageBox.Show("请输入有效的目标网络地址", "验证错误", MessageBoxButton.OK, MessageBoxImage.Warning);
            txtDestination.Focus();
            return;
        }
        if (!IPAddress.TryParse(txtMask.Text.Trim(), out _))
        {
            MessageBox.Show("请输入有效的子网掩码", "验证错误", MessageBoxButton.OK, MessageBoxImage.Warning);
            txtMask.Focus();
            return;
        }
        if (!IPAddress.TryParse(txtGateway.Text.Trim(), out _))
        {
            MessageBox.Show("请输入有效的网关地址", "验证错误", MessageBoxButton.OK, MessageBoxImage.Warning);
            txtGateway.Focus();
            return;
        }
        if (!int.TryParse(txtMetric.Text.Trim(), out var metric) || metric < 1)
        {
            MessageBox.Show("请输入有效的跃点数 (≥1)", "验证错误", MessageBoxButton.OK, MessageBoxImage.Warning);
            txtMetric.Focus();
            return;
        }

        Destination = txtDestination.Text.Trim();
        SubnetMask = txtMask.Text.Trim();
        Gateway = txtGateway.Text.Trim();
        Metric = metric;
        DialogResult = true;
    }

    private void BtnCancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
