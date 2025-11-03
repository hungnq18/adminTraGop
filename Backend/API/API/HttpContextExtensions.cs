using Microsoft.AspNetCore.Http;
using System.Net;

public static class HttpContextExtensions
{
    public static bool IsLocal(this HttpContext context)
    {
        if (context == null) return false;

        var connection = context.Connection;
        if (connection.RemoteIpAddress != null)
        {
            // Nếu remote IP là loopback (127.0.0.1 hoặc ::1)
            if (IPAddress.IsLoopback(connection.RemoteIpAddress)) return true;

            // Nếu remote IP == local IP (trong trường hợp chạy LAN)
            if (connection.LocalIpAddress != null &&
                connection.RemoteIpAddress.Equals(connection.LocalIpAddress))
            {
                return true;
            }
        }

        // Nếu không có thông tin (trường hợp đặc biệt)
        return false;
    }
}
