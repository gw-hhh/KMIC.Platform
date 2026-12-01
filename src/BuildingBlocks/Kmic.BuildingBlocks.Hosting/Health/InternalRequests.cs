using System.Net;
using System.Net.Sockets;

namespace Kmic.BuildingBlocks.Hosting.Health;

// 判断是否内网直连；经反向代理转发的一律不算直连
internal static class InternalRequests
{
    // 代理中间件剥离 X-Forwarded-For 后会留 X-Original-For，须一并拦截
    private static readonly string[] _forwardingHeaders = ["X-Forwarded-For", "Forwarded", "X-Real-IP", "X-Original-For"];

    public static bool IsInternal(HttpContext http)
    {
        ArgumentNullException.ThrowIfNull(http);

        if (_forwardingHeaders.Any(http.Request.Headers.ContainsKey))
        {
            return false;
        }

        // 无远端地址为非 TCP 连接（如 Unix 套接字或 TestServer），按本地放行
        // IPv4-mapped IPv6 先转回 IPv4 再判网段，防 ::ffff:x.x.x.x 绕过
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
