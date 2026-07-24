using Microsoft.AspNetCore.Http;

namespace IotBorrowing_PRN232.Core.Application.Interfaces
{
    public interface ICloudinaryService
    {
        Task<string> UploadImageAsync(IFormFile file);
    }
}
