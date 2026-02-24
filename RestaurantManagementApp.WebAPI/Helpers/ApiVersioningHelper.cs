using Microsoft.AspNetCore.Http;
using System.Text.RegularExpressions;

namespace RestaurantManagementApp.WebAPI.Helpers
{
    public static class ApiVersioningHelper
    {
        // Try parse version from path like /v1/users or /api/v2/resource
        public static string? FromPath(HttpContext ctx)
        {
            var segments = ctx.Request.Path.Value?.Split('/', StringSplitOptions.RemoveEmptyEntries) ?? Array.Empty<string>();
            if (segments.Length > 0)
            {
                var first = segments[0];
                var m = Regex.Match(first, "^v(?<ver>\\d+)$", RegexOptions.IgnoreCase);
                if (m.Success)
                    return m.Groups["ver"].Value;
            }
            return null;
        }

        // From query parameter e.g. ?version=1
        public static string? FromQuery(HttpContext ctx, string paramName = "version")
        {
            if (ctx.Request.Query.TryGetValue(paramName, out var v))
                return v.FirstOrDefault();
            return null;
        }

        // From Accept header like application/vnd.example.v1+json OR application/vnd.example+json;version=1
        public static string? FromAcceptHeader(HttpContext ctx)
        {
            var accept = ctx.Request.Headers["Accept"].FirstOrDefault();
            if (string.IsNullOrEmpty(accept)) return null;

            // look for .v{n} in vendor media type
            var m = Regex.Match(accept, @"v(?<ver>\d+)\+json", RegexOptions.IgnoreCase);
            if (m.Success) return m.Groups["ver"].Value;

            // fallback: look for version parameter e.g. application/json;version=1
            m = Regex.Match(accept, @"version=(?<ver>\d+)", RegexOptions.IgnoreCase);
            if (m.Success) return m.Groups["ver"].Value;

            return null;
        }

        // From Content-Type media type header for clients sending a media type version
        public static string? FromContentType(HttpContext ctx)
        {
            var ct = ctx.Request.ContentType;
            if (string.IsNullOrEmpty(ct)) return null;

            var m = Regex.Match(ct, @"version=(?<ver>\d+)", RegexOptions.IgnoreCase);
            if (m.Success) return m.Groups["ver"].Value;

            m = Regex.Match(ct, @"v(?<ver>\d+)\+json", RegexOptions.IgnoreCase);
            if (m.Success) return m.Groups["ver"].Value;

            return null;
        }

        // Convenience: prefer path, then query, then accept, then content-type
        public static string ResolveVersion(HttpContext ctx)
        {
            return FromPath(ctx) ?? FromQuery(ctx) ?? FromAcceptHeader(ctx) ?? FromContentType(ctx) ?? "1";
        }
    }
}
