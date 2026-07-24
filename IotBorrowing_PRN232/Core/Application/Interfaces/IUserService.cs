using IotBorrowing_PRN232.Core.Application.Dtos;
using IotBorrowingManagement.DTOs.User;

namespace IotBorrowingManagement.Services.User
{
    public interface IUserService
    {
        Task<PagedResultDto<UserResponseDto>> GetPagedUsersAsync(int pageNumber, int pageSize, string? search, string? role);
        Task<bool> UpdateUserAsync(int id, UpdateUserDto dto);
        Task<UserResponseDto?> GetUserByIdAsync(int id);
        Task<(bool success, string message)> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
        Task<bool> UpdateProfileAsync(int userId, string fullName, string email);
    }
}