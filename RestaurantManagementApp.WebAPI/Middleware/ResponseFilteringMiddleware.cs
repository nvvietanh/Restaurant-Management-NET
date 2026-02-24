using System.Text;
using System.Text.Json;

namespace RestaurantManagementApp.WebAPI.Middleware
{
    public class ResponseFilteringMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ResponseFilteringMiddleware> _logger;
        private readonly IConfiguration _configuration;
        private readonly HashSet<string> _sensitiveFields;
        private readonly HashSet<string> _enabledPaths;

        public ResponseFilteringMiddleware(RequestDelegate next, ILogger<ResponseFilteringMiddleware> logger, IConfiguration configuration)
        {
            _next = next;
            _logger = logger;
            _configuration = configuration;
            
            // các trường nhạy cảm cần lọc bỏ
            var sensitiveFieldsConfig = _configuration.GetSection("SensitiveFields").Get<string[]>() ?? 
                new[] { "password", "creditCard", "ssn", "bankAccount", "secretKey", "privateKey", "token", "apiKey" };
            _sensitiveFields = new HashSet<string>(sensitiveFieldsConfig, StringComparer.OrdinalIgnoreCase);
            
            // Danh sách các đường dẫn cần áp dụng response filtering
            var enabledPathsConfig = _configuration.GetSection("ResponseFilteringPaths").Get<string[]>() ?? 
                new[] { 
                    "/api/user", 
                    "/api/account", 
                    "/api/profile", 
                    "/api/admin" 
                };
            _enabledPaths = new HashSet<string>(enabledPathsConfig, StringComparer.OrdinalIgnoreCase);
        }
        
        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLower() ?? "";
            
            // nếu URL ko nằm trong danh sách cần filter thì cả trước và sau ko làm gì ở middleware này
            if (!ShouldFilterResponse(path))
            {
                await _next(context);
                return;
            }

            var originalResponseBody = context.Response.Body; // gán tham chiếu tới object trỏ bởi context.Response.Body vào originalResponseBody
            using var responseBodyStream = new MemoryStream(); // dùng using để tự động dispose sau khi ra khỏi scope (eg. kết thúc InvokeAsync()) thay vì chờ GC giải phóng
            context.Response.Body = responseBodyStream; // gán tham chiếu tới responseBodyStream vào field phía sau property Body -> bất kỳ data do middleware hoặc endpoint ghi vào response sẽ được ghi vào responseBodyStream

            await _next(context);

            // kiểm tra xem response có là JSON
            if (context.Response.ContentType?.Contains("application/json") == true && responseBodyStream.Length > 0)
            {
                responseBodyStream.Seek(0, SeekOrigin.Begin);
                
                var responseBody = await new StreamReader(responseBodyStream).ReadToEndAsync();
                
                var filteredResponse = FilterSensitiveData(responseBody, context);
                var filteredBytes = Encoding.UTF8.GetBytes(filteredResponse);
                
                context.Response.ContentLength = filteredBytes.Length;
                context.Response.Body = originalResponseBody;
                await context.Response.Body.WriteAsync(filteredBytes);
                
                // ghi log
                _logger.LogInformation("Filtered sensitive data from response for {Path}", context.Request.Path);
            }
            else
            {
                // sau khi endpoint và các middleware khác xử lý, nếu ko phải JSON thì ko làm gì ở middleware này
                // copy nguyên gốc từ responseBodyStream sang originalResponseBody
                responseBodyStream.Seek(0, SeekOrigin.Begin);
                context.Response.Body = originalResponseBody; // để field phía sau property Body trỏ lại về originalResponseBody
                await responseBodyStream.CopyToAsync(originalResponseBody);
            }
        }

        /// <summary>
        /// Return true nếu URL nằm trong danh sách cần lọc response
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        private bool ShouldFilterResponse(string path)
        {
            return _enabledPaths.Any(enabledPath => path.StartsWith(enabledPath.ToLower()));
        }

        /// <summary>
        /// Lọc bỏ hoặc mask các trường nhạy cảm trong JSON response
        /// </summary>
        /// <remarks>
        /// phân tích JSON response, tìm các trường nhạy cảm dựa trên tên trường, và thay thế giá trị của chúng
        /// </remarks>
        /// <param name="jsonResponse"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        private string FilterSensitiveData(string jsonResponse, HttpContext context)
        {
            try
            {
                var jsonDocument = JsonDocument.Parse(jsonResponse);
                var filteredJson = FilterJsonElement(jsonDocument.RootElement, context);

                return JsonSerializer.Serialize(filteredJson, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    WriteIndented = false
                });
            }
            catch (JsonException ex)
            {
                _logger.LogWarning("Failed to parse JSON response for filtering: {Error}", ex.Message);
                return jsonResponse; // Return original if parsing fails
            }
        }

        /// <summary>
        /// đệ quy để duyệt qua các phần tử của JSON và lọc các trường nhạy cảm
        /// </summary>
        /// <param name="element"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        private object? FilterJsonElement(JsonElement element, HttpContext context)
        {
            switch (element.ValueKind)
            {
                case JsonValueKind.Object:
                    var filteredObject = new Dictionary<string, object?>();
                    foreach (var property in element.EnumerateObject())
                    {
                        var propertyName = property.Name;
                        var propertyValue = property.Value;
                        
                        if (IsSensitiveField(propertyName))
                        {
                            // Thay thế bằng giá trị đã được mask
                            filteredObject[propertyName] = MaskSensitiveValue(propertyValue, propertyName);

                            // ghi log
                            _logger.LogDebug("Masked sensitive field: {FieldName} for {Path}", propertyName, context.Request.Path);
                        }
                        else
                        {
                            // Recursively filter nested objects
                            filteredObject[propertyName] = FilterJsonElement(propertyValue, context);
                        }
                    }
                    return filteredObject;

                // Nếu là mảng, lọc từng phần tử trong mảng, 
                case JsonValueKind.Array:
                    var filteredArray = new List<object?>();
                    foreach (var item in element.EnumerateArray())
                    {
                        filteredArray.Add(FilterJsonElement(item, context));
                    }
                    return filteredArray;

                case JsonValueKind.String:
                    return element.GetString();
                
                case JsonValueKind.Number:
                    if (element.TryGetInt64(out var longValue))
                        return longValue;
                    return element.GetDouble();
                
                case JsonValueKind.True:
                    return true;
                
                case JsonValueKind.False:
                    return false;
                
                case JsonValueKind.Null:
                    return null;
                
                default:
                    return element.ToString();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        private bool IsSensitiveField(string fieldName)
        {
            return _sensitiveFields.Any(sensitiveField => 
                fieldName.IndexOf(sensitiveField, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        private string MaskSensitiveValue(JsonElement value, string fieldName)
        {
            if (value.ValueKind != JsonValueKind.String)
            {
                return "***";
            }

            var stringValue = value.GetString() ?? "";

            if (fieldName.IndexOf("email", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return MaskEmail(stringValue);
            }
            
            if (fieldName.IndexOf("phone", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return MaskPhoneNumber(stringValue);
            }
            
            if (fieldName.IndexOf("card", StringComparison.OrdinalIgnoreCase) >= 0 ||
                fieldName.IndexOf("account", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return MaskCardNumber(stringValue);
            }
            
            // Default masking
            return stringValue.Length > 0 ? new string('*', Math.Min(stringValue.Length, 8)) : "***";
        }

        /// <summary>
        /// Nếu là email, chỉ hiển thị ký tự đầu và cuối của phần username, phần domain giữ nguyên
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        private string MaskEmail(string email)
        {
            // case 1: email rỗng/ko đúng định dạng -> return default mask là ***@***.***
            if (string.IsNullOrEmpty(email) || !email.Contains('@'))
                return "***@***.***";
            
            var parts = email.Split('@');
            if (parts.Length != 2)
                return "***@***.***";

            // case 2: email đúng định dạng -> mask phần username
            var username = parts[0];
            var domain = parts[1];

            // Mask phần username, giữ nguyên phần domain
            var maskedUsername = username.Length > 2 
                ? username[0] + new string('*', username.Length - 2) + username[^1]
                : new string('*', username.Length);
            
            return $"{maskedUsername}@{domain}";
        }

        private string MaskPhoneNumber(string phone)
        {
            // case 1: phone rỗng -> return default mask
            if (string.IsNullOrEmpty(phone))
                return "***-***-****";

            // case 2: phone không rỗng -> Giữ tối đa 3 số đầu và tối đa 2 số cuối, mask phần giữa
            if (phone.Length > 5)
            {
                return phone[..3] + new string('*', phone.Length - 5) + phone[^2..];
            }
            
            return new string('*', phone.Length);
        }

        private string MaskCardNumber(string cardNumber)
        {
            // case 1: cardNumber rỗng -> return default mask
            if (string.IsNullOrEmpty(cardNumber))
                return "****";
            
            var digits = new string(cardNumber.Where(char.IsDigit).ToArray());

            // case 2: cardNumber có <=4 chữ số -> mask toàn bộ
            if (digits.Length <= 4)
                return digits.PadLeft(4, '*');

            // case 3: cardNumber có >4 chữ số -> giữ 4 số cuối, mask còn lại
            var masked = new string('*', digits.Length - 4) + digits[^4..];

            // hiện thị theo định dạng nhóm 4 số
            return string.Join("-", Enumerable.Range(0, masked.Length / 4 + (masked.Length % 4 == 0 ? 0 : 1))
                                              .Select(i => masked.Substring(i * 4, Math.Min(4, masked.Length - i * 4))));
        }
    }

    // Extension method để register middleware
    public static class ResponseFilteringMiddlewareExtensions
    {
        public static IApplicationBuilder UseResponseFiltering(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ResponseFilteringMiddleware>();
        }
    }
}