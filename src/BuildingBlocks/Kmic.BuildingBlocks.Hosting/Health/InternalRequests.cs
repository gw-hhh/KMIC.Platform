using System.Net;
using System.Net.Sockets;

namespace Kmic.BuildingBlocks.Hosting.Health;

// 判断是否为内网直连请求；只要经过反向代理转发，即使最后一跳来自内网代理节点也不视为直连
internal static class InternalRequests
{
    // ForwardedHeadersMiddleware 处理可信代理请求后会剥离 X-Forwarded-For 并保留 X-Original-For，须一并拦截
    private static readonly string[] _forwardingHeaders = ["X-Forwarded-For", "Forwarded", "X-Real-IP", "X-Original-For"];

    public static bool IsInternal(HttpContext http)
    {
        ArgumentNullException.ThrowIfNull(http);

        if (_forwardingHeaders.Any(http.Request.Headers.ContainsKey))
        {
            return false;
        }

        // 无远端地址代表非 TCP 网络连接（如本机 Unix 套接字或进程内 TestServer），按本地调用放行；
        // IPv4-mapped IPv6 地址先还原为 IPv4 再校验网段，防止以 ::ffff:x.x.x.x 形式绕过判断
        return http.Connection.RemoteIpAddress is not { } address || IsPrivate(address.IsIPv4MappedToIPv6 ? address.MapToIPv4() : address);
    }

    private static bool IsPrivate(IPAddress address)
    {
        if (IPAddress.IsLoopback(address))
        {
            return true;
        }

        var bytes = address.GetAddressBytes();
        return address.AddressFamily switch
        {
            AddressFamily.InterNetwork => bytes is [10, ..] or [172, >= 16 and <= 31, ..] or [192, 168, ..] or [169, 254, ..],
            AddressFamily.InterNetworkV6 => address.IsIPv6LinkLocal || (bytes[0] & 0xFE) == 0xFC,
            _ => false,
        };
    }
}
