using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using IotBorrowing_PRN232.Core.Application.Interfaces;

namespace IotBorrowing_PRN232.Core.Application.Services
{
    public class CloudinaryService : ICloudinaryService
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        public CloudinaryService(IConfiguration configuration, HttpClient httpClient)
        {
            _configuration = configuration;
            _httpClient = httpClient;
        }

        public async Task<string> UploadImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("File ảnh tải lên không hợp lệ.");
            }

            var cloudName = _configuration["Cloudinary:CloudName"] ?? "rohm5jjc";
            var apiKey = _configuration["Cloudinary:ApiKey"] ?? "517875321946391";
            var apiSecret = _configuration["Cloudinary:ApiSecret"] ?? "TSCHftZegGgvtGiw39Qv1bRE4Cw";

            var uploadUrl = $"https://api.cloudinary.com/v1_1/{cloudName}/image/upload";
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();

            // Tính chữ ký SHA-1 bảo mật Server-Side theo chuẩn Cloudinary API: "timestamp={timestamp}{apiSecret}"
            var stringToSign = $"timestamp={timestamp}{apiSecret}";
            var signature = ComputeSha1Hash(stringToSign);

            using var content = new MultipartFormDataContent();
            using var stream = file.OpenReadStream();
            var fileContent = new StreamContent(stream);
            fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType ?? "image/png");

            content.Add(fileContent, "file", file.FileName);
            content.Add(new StringContent(apiKey), "api_key");
            content.Add(new StringContent(timestamp), "timestamp");
            content.Add(new StringContent(signature), "signature");

            var response = await _httpClient.PostAsync(uploadUrl, content);
            var responseString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                // Thử gửi dạng unsigned upload_preset nếu tài khoản chưa bật signed api
                using var fallbackContent = new MultipartFormDataContent();
                using var stream2 = file.OpenReadStream();
                var fileContent2 = new StreamContent(stream2);
                fileContent2.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType ?? "image/png");

                fallbackContent.Add(fileContent2, "file", file.FileName);
                fallbackContent.Add(new StringContent("ml_default"), "upload_preset");

                var resp2 = await _httpClient.PostAsync(uploadUrl, fallbackContent);
                var resp2Str = await resp2.Content.ReadAsStringAsync();

                if (resp2.IsSuccessStatusCode)
                {
                    using var doc2 = JsonDocument.Parse(resp2Str);
                    if (doc2.RootElement.TryGetProperty("secure_url", out var urlProp2))
                    {
                        return urlProp2.GetString()!;
                    }
                }

                throw new Exception($"Lỗi upload Cloudinary: {responseString}");
            }

            using var doc = JsonDocument.Parse(responseString);
            if (doc.RootElement.TryGetProperty("secure_url", out var urlProp))
            {
                return urlProp.GetString()!;
            }

            throw new Exception("Không nhận được URL từ phản hồi Cloudinary.");
        }

        private static string ComputeSha1Hash(string input)
        {
            using var sha1 = SHA1.Create();
            var hashBytes = sha1.ComputeHash(Encoding.UTF8.GetBytes(input));
            var sb = new StringBuilder();
            foreach (var b in hashBytes)
            {
                sb.Append(b.ToString("x2"));
            }
            return sb.ToString();
        }
    }
}
