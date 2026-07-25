using IotBorrowing_PRN232.Core.Application.Dtos;

namespace IotBorrowing_PRN232.Core.Application.Interfaces
{
    public interface IReturnAndPenaltyService
    {
        Task ApproveRequestAsync(int requestId, int staffId);
        Task RejectRequestAsync(int requestId, int staffId);
        Task ReturnEquipmentAsync(int requestId, int staffId, ReturnEquipmentDto request);
        Task CreatePenaltyAsync(CreatePenaltyDto dto);
    }
}
