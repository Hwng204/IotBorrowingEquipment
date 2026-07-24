using IotBorrowing_PRN232.Core.Application.Dtos;

namespace IotBorrowing_PRN232.Core.Application.Interfaces
{
    public interface IBorrowRequestService
    {
        Task<BorrowRequestDto> CreateBorrowRequestAsync(int userId, string userRole, CreateBorrowRequestDto request);
        Task<IEnumerable<BorrowRequestDto>> GetMyBorrowRequestsAsync(int userId);
        Task<IEnumerable<BorrowRequestDto>> GetAllBorrowRequestsAsync(string? status = null);
        Task CancelBorrowRequestAsync(int requestId, int userId);
    }
}
