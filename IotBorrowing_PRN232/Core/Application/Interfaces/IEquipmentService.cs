using IotBorrowing_PRN232.Core.Application.Dtos;

namespace IotBorrowing_PRN232.Core.Application.Interfaces
{
    public interface IEquipmentService
    {
        Task<IEnumerable<EquipmentDto>> GetEquipmentAsync(); 
        IQueryable<EquipmentDto> GetEquipmentQueryable();
        Task<IEnumerable<EquipmentDto>> BulkCreateEquipmentAsync(BulkCreateEquipmentDto request);
        Task<bool> UpdateEquipmentStatusAsync(int id, string status);
        Task<bool> UpdateEquipmentAsync(int id, UpdateEquipmentDto dto);
        Task<bool> DeleteEquipmentAsync(int id);
    }
}

