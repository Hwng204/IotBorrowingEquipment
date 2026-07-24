using System.Text.RegularExpressions;
using IotBorrowing_PRN232.Core.Application.Dtos;
using IotBorrowing_PRN232.Core.Application.Interfaces;
using IotBorrowing_PRN232.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace IotBorrowing_PRN232.Core.Application.Services
{
    public class EquipmentService: IEquipmentService
    {
        private readonly IotBorrowingContext _context;

        public EquipmentService(IotBorrowingContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EquipmentDto>> GetEquipmentAsync()
        {
            return await GetEquipmentQueryable().ToListAsync();
        }

        public IQueryable<EquipmentDto> GetEquipmentQueryable()
        {
            return _context.Equipment
                .Include(e => e.EquipmentType)
                    .ThenInclude(t => t.Category)
                .Select(e => new EquipmentDto {
                    Id = e.Id,
                    AssetCode = e.AssetCode,
                    Name = e.Name,
                    Status = e.Status,
                    EquipmentTypeId = e.EquipmentTypeId,
                    EquipmentTypeName = e.EquipmentType != null ? e.EquipmentType.Name : "",
                    CategoryId = e.EquipmentType != null ? e.EquipmentType.CategoryId : 0,
                    CategoryName = e.EquipmentType != null && e.EquipmentType.Category != null ? e.EquipmentType.Category.Name : "",
                });
        }

        public async Task<IEnumerable<EquipmentDto>> BulkCreateEquipmentAsync(BulkCreateEquipmentDto request)
        {
            if (request.Count <= 0 || request.Count > 100)
            {
                throw new ArgumentException("Số lượng tạo mỗi lần phải nằm trong khoảng từ 1 đến 100.");
            }

            var typeId = request.CategoryId;
            var equipmentType = await _context.EquipmentTypes
                .Include(t => t.Category)
                .Include(t => t.Equipment)
                .FirstOrDefaultAsync(t => t.Id == typeId);
            
            if (equipmentType == null)
            {
                equipmentType = await _context.EquipmentTypes
                    .Include(t => t.Category)
                    .Include(t => t.Equipment)
                    .FirstOrDefaultAsync(t => t.CategoryId == request.CategoryId);
            }

            if (equipmentType == null) throw new ArgumentException("Không tìm thấy loại thiết bị được chọn.");

            var existingEquipments = equipmentType.Equipment.ToList();

            string prefix;
            int lastNumber;

            if (!string.IsNullOrWhiteSpace(request.Prefix))
            {
                prefix = request.Prefix;
                lastNumber = request.StartNumber - 1;
            }
            else
            {
                (prefix, lastNumber) = DeterminePrefixAndLastNumber(existingEquipments, equipmentType);
            }

            var nameToUse = !string.IsNullOrWhiteSpace(request.Name) ? request.Name.Trim() : equipmentType.Name;

            var newEquipments = new List<Equipment>();
            int currentNum = lastNumber;

            for (int i = 1; i <= request.Count; i++)
            {
                currentNum++;
                string codeCandidate;
                
                // Tự động nhảy số nếu phát hiện trùng mã AssetCode đã có sẵn trong cơ sở dữ liệu
                do
                {
                    var numStr = currentNum.ToString("D3");
                    codeCandidate = $"{prefix}{numStr}";
                    if (await _context.Equipment.AnyAsync(e => e.AssetCode.ToUpper() == codeCandidate.ToUpper()))
                    {
                        currentNum++;
                    }
                    else
                    {
                        break;
                    }
                } while (true);

                var finalNumStr = currentNum.ToString("D3");
                newEquipments.Add(new Equipment
                {
                    AssetCode = codeCandidate,
                    Name = $"{nameToUse} #{finalNumStr}",
                    Status = "Available",
                    EquipmentTypeId = equipmentType.Id
                });
            }

            await _context.Equipment.AddRangeAsync(newEquipments);
            await _context.SaveChangesAsync();

            return newEquipments.Select(e => new EquipmentDto
            {
                Id = e.Id,
                AssetCode = e.AssetCode,
                Name = e.Name,
                Status = e.Status,
                EquipmentTypeId = equipmentType.Id,
                EquipmentTypeName = equipmentType.Name,
                CategoryId = equipmentType.CategoryId,
                CategoryName = equipmentType.Category?.Name ?? ""
            });
        }

        private static (string prefix, int lastNumber) DeterminePrefixAndLastNumber(List<Equipment> existing, EquipmentType equipmentType)
        {
            var catCode = !string.IsNullOrWhiteSpace(equipmentType.Category?.Code) ? equipmentType.Category.Code.Trim().ToUpper() : "CAT";
            var typeCode = !string.IsNullOrWhiteSpace(equipmentType.Code) ? equipmentType.Code.Trim().ToUpper() : "TYP";
            var defaultPrefix = $"{catCode}-{typeCode}-";

            if (existing.Any())
            {
                int maxNumber = 0;

                foreach (var item in existing)
                {
                    if (string.IsNullOrWhiteSpace(item.AssetCode)) continue;

                    var match = Regex.Match(item.AssetCode.Trim(), @"^(.*?)(\d+)$");
                    if (match.Success)
                    {
                        if (int.TryParse(match.Groups[2].Value, out int num))
                        {
                            if (num > maxNumber)
                            {
                                maxNumber = num;
                            }
                        }
                    }
                }

                return (defaultPrefix, maxNumber);
            }

            return (defaultPrefix, 0);
        }

        public async Task<bool> UpdateEquipmentStatusAsync(int id, string status)
        {
            var item = await _context.Equipment.FindAsync(id);
            if (item == null) return false;

            item.Status = status;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateEquipmentAsync(int id, UpdateEquipmentDto dto)
        {
            var item = await _context.Equipment.FindAsync(id);
            if (item == null) return false;

            if (!string.IsNullOrWhiteSpace(dto.AssetCode))
            {
                var assetCodeTrim = dto.AssetCode.Trim().ToUpper();
                if (await _context.Equipment.AnyAsync(e => e.Id != id && e.AssetCode.ToUpper() == assetCodeTrim))
                {
                    throw new InvalidOperationException($"Mã AssetCode '{assetCodeTrim}' đã tồn tại trên một thiết bị khác trong hệ thống!");
                }
                item.AssetCode = assetCodeTrim;
            }

            item.Name = dto.Name;
            item.Status = dto.Status;
            if (dto.CategoryId > 0)
            {
                var eqType = await _context.EquipmentTypes.FindAsync(dto.CategoryId);
                if (eqType != null)
                {
                    item.EquipmentTypeId = eqType.Id;
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteEquipmentAsync(int id)
        {
            var item = await _context.Equipment
                .Include(e => e.BorrowRequestDetails)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (item == null) return false;

            if (item.BorrowRequestDetails.Any())
            {
                throw new InvalidOperationException("Không thể xóa thiết bị đã phát sinh lịch sử đăng ký mượn.");
            }

            _context.Equipment.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
