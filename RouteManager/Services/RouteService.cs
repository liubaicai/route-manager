using System.Diagnostics;
using System.Text.RegularExpressions;
using RouteManager.Models;

namespace RouteManager.Services;

public class RouteService
{
    public async Task<List<RouteEntry>> GetRoutesAsync()
    {
        var output = await RunCommandAsync("route", "print -4");
        return ParseRouteTable(output);
    }

    public async Task<List<RouteEntry>> GetPersistentRoutesAsync()
    {
        var output = await RunCommandAsync("route", "print -4");
        return ParsePersistentRoutes(output);
    }

    public async Task<(bool Success, string Message)> AddRouteAsync(string destination, string mask, string gateway, int metric)
    {
        var args = $"-p add {destination} mask {mask} {gateway} metric {metric}";
        var output = await RunCommandAsync("route", args);
        var success = !output.Contains("失败", StringComparison.OrdinalIgnoreCase)
                   && !output.Contains("failed", StringComparison.OrdinalIgnoreCase)
                   && !output.Contains("错误", StringComparison.OrdinalIgnoreCase)
                   && !output.Contains("error", StringComparison.OrdinalIgnoreCase);
        return (success, output.Trim());
    }

    public async Task<(bool Success, string Message)> DeleteRouteAsync(string destination, string mask, string gateway)
    {
        var args = $"-p delete {destination} mask {mask} {gateway}";
        var output = await RunCommandAsync("route", args);
        var success = !output.Contains("失败", StringComparison.OrdinalIgnoreCase)
                   && !output.Contains("failed", StringComparison.OrdinalIgnoreCase)
                   && !output.Contains("错误", StringComparison.OrdinalIgnoreCase)
                   && !output.Contains("error", StringComparison.OrdinalIgnoreCase);
        return (success, output.Trim());
    }

    private List<RouteEntry> ParseRouteTable(string output)
    {
        var routes = new List<RouteEntry>();
        var lines = output.Split('\n');
        bool inActiveRoutes = false;
        // Persistent routes set
        var persistentSet = new HashSet<string>();
        bool inPersistent = false;

        foreach (var rawLine in lines)
        {
            var line = rawLine.Trim();
            if (line.Contains("永久路由") || line.Contains("Persistent Routes"))
            {
                inPersistent = true;
                continue;
            }
            if (inPersistent)
            {
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("===") || line.StartsWith("网络地址") || line.StartsWith("Network"))
                    continue;
                var pParts = Regex.Split(line, @"\s+");
                if (pParts.Length >= 3)
                {
                    persistentSet.Add($"{pParts[0]}|{pParts[1]}|{pParts[2]}");
                }
            }
        }

        foreach (var rawLine in lines)
        {
            var line = rawLine.Trim();
            if (line.Contains("活动路由") || line.Contains("Active Routes"))
            {
                inActiveRoutes = true;
                continue;
            }
            if (line.Contains("永久路由") || line.Contains("Persistent Routes"))
            {
                inActiveRoutes = false;
                continue;
            }
            if (!inActiveRoutes) continue;
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith("===") || line.StartsWith("网络地址") || line.StartsWith("Network"))
                continue;

            var parts = Regex.Split(line, @"\s+");
            if (parts.Length >= 5)
            {
                var entry = new RouteEntry
                {
                    Destination = parts[0],
                    Mask = parts[1],
                    Gateway = parts[2],
                    Interface = parts[3],
                    Metric = int.TryParse(parts[4], out var m) ? m : 0,
                    IsPersistent = persistentSet.Contains($"{parts[0]}|{parts[1]}|{parts[2]}")
                };
                routes.Add(entry);
            }
        }
        return routes;
    }

    private List<RouteEntry> ParsePersistentRoutes(string output)
    {
        var routes = new List<RouteEntry>();
        var lines = output.Split('\n');
        bool inPersistent = false;

        foreach (var rawLine in lines)
        {
            var line = rawLine.Trim();
            if (line.Contains("永久路由") || line.Contains("Persistent Routes"))
            {
                inPersistent = true;
                continue;
            }
            if (!inPersistent) continue;
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith("===") || line.StartsWith("网络地址") || line.StartsWith("Network"))
                continue;

            var parts = Regex.Split(line, @"\s+");
            if (parts.Length >= 3)
            {
                var entry = new RouteEntry
                {
                    Destination = parts[0],
                    Mask = parts[1],
                    Gateway = parts[2],
                    Interface = "",
                    Metric = parts.Length >= 4 && int.TryParse(parts[3], out var m) ? m : 0,
                    IsPersistent = true
                };
                routes.Add(entry);
            }
        }
        return routes;
    }

    private async Task<string> RunCommandAsync(string fileName, string arguments)
    {
        var psi = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            StandardOutputEncoding = System.Text.Encoding.GetEncoding("gbk"),
            StandardErrorEncoding = System.Text.Encoding.GetEncoding("gbk")
        };

        using var process = new Process { StartInfo = psi };
        process.Start();

        var stdout = await process.StandardOutput.ReadToEndAsync();
        var stderr = await process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();

        return string.IsNullOrEmpty(stderr) ? stdout : $"{stdout}\n{stderr}";
    }
}
