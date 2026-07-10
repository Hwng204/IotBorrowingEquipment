using System.Threading.Tasks;
using IotBorrowing_PRN232.Core.Application.Dtos;

namespace IotBorrowing_PRN232.Core.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> LoginAsync(LoginDto loginDto);

        Task<bool> RegisterAsync(RegisterDto registerDto);
    }
}