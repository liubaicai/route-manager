# Route Manager

Windows 路由管理 GUI 工具，基于 WPF (.NET 8)。

## 功能

- 查看 IPv4 路由表（支持仅永久路由 / 全部路由切换）
- 新增永久路由（`route -p add`）
- 删除永久路由（`route -p delete`）
- 系统托盘图标，最小化到托盘
- 开机自启（写入注册表 `HKCU\...\Run`）
- 自动请求管理员权限（UAC manifest）

## 构建 & 运行

```bash
cd RouteManager
dotnet build
dotnet run
```

## 发布单文件

```bash
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```

## 命令参考

```
route print -4
route -p delete 192.168.51.0 mask 255.255.255.0 10.233.0.5
route -p add 192.168.51.0 mask 255.255.255.0 10.233.0.5 metric 495
```