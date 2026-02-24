using System.Linq;
using Microsoft.AspNetCore.Http;

namespace RestaurantManagementApp.WebAPI.Helpers
{
        public static class IpAddressHelper
    {
        public static string GetClientIpAddress(HttpContext context)
        {
            // X-Forwarded-For header dùng để lấy IP gốc khi request đi qua proxy/load balancers
            // Header này có thể chứa nhiều IP, lấy IP đầu tiên nếu có
            var xForwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(xForwardedFor))
            {
                var first = xForwardedFor.Split(',').Select(s => s.Trim()).FirstOrDefault(s => !string.IsNullOrEmpty(s));
                if (!string.IsNullOrEmpty(first))
                    return NormalizeIp(first);
            }

            // X-Real-IP header cũng có thể được sử dụng để truyền IP gốc, một số proxy/load balancers có sử dụng
            var xRealIp = context.Request.Headers["X-Real-IP"].FirstOrDefault();
            if (!string.IsNullOrEmpty(xRealIp))
            {
                return NormalizeIp(xRealIp);
            }

            var remote = context.Connection.RemoteIpAddress?.ToString();
            return NormalizeIp(remote ?? "Unknown");
        }

        private static string NormalizeIp(string ip)
        {
            if (string.IsNullOrEmpty(ip))
                return "Unknown";

            // Convert IPv4-mapped IPv6 (eg. ::ffff:192.168.0.1) sang thành IPv4 chuẩn (eg. 192.168.0.1)
            if (ip.StartsWith("::ffff:", System.StringComparison.OrdinalIgnoreCase))
                return ip.Substring(7);

            return ip;
        }
    }
}
