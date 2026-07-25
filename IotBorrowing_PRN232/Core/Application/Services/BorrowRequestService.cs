using IotBorrowing_PRN232.Core.Application.Dtos;
using IotBorrowing_PRN232.Core.Application.Interfaces;
using IotBorrowing_PRN232.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace IotBorrowing_PRN232.Core.Application.Services
{
    public class BorrowRequestService : IBorrowRequestService
    {
        private readonly IotBorrowingContext _context;

        public BorrowRequestService(IotBorrowingContext context)
        {
            _context = context;
        }

        public async Task<BorrowRequestDto> CreateBorrowRequestAsync(int userId, string userRole, CreateBorrowRequestDto request)
        {
            var now = DateTime.Now;
            if (request.PlanReturnDate <= now)
                request.PlanReturnDate = now.AddDays(7);

            // Giảng viên mượn đồ cho lớp học được phép mượn mà không bị chặn bởi tài khoản giảng viên
            if (userRole != "Teacher")
            {
                await CheckOverdueAndPenaltyAsync(userId, userRole);
            }
            else if (request.ResponsibleStudentId.HasValue)
            {
                // Kiểm tra sinh viên chịu trách nhiệm nếu được chỉ định
                await CheckOverdueAndPenaltyAsync(request.ResponsibleStudentId.Value, "User");
            }

            var typeIds = new List<int>();
            if (request.EquipmentTypeId > 0)
            {
                typeIds.Add(request.EquipmentTypeId);
            }
            else if (request.EquipmentTypeIds != null && request.EquipmentTypeIds.Any())
            {
                typeIds.AddRange(request.EquipmentTypeIds);
            }

            var selectedEquipments = new List<Equipment>();

            if (typeIds.Any())
            {
                foreach (var typeId in typeIds)
                {
                    var availableItem = await _context.Equipment
                        .Include(e => e.EquipmentType)
                        .FirstOrDefaultAsync(e => e.EquipmentTypeId == typeId 
                                               && e.Status == "Available" 
                                               && !selectedEquipments.Select(s => s.Id).Contains(e.Id));

                    if (availableItem == null)
                    {
                        var typeObj = await _context.EquipmentTypes.FindAsync(typeId);
                        string typeName = typeObj?.Name ?? $"ID {typeId}";
                        throw new InvalidOperationException($"Mẫu thiết bị '{typeName}' hiện đã bị mượn hết trong kho!");
                    }

                    selectedEquipments.Add(availableItem);
                }
            }
            else if (request.EquipmentIds != null && request.EquipmentIds.Any())
            {
                var requestedEquipments = await _context.Equipment
                    .Include(e => e.EquipmentType)
                    .Where(e => request.EquipmentIds.Contains(e.Id))
                    .ToListAsync();

                foreach (var reqEq in requestedEquipments)
                {
                    if (reqEq.Status == "Available" && !selectedEquipments.Any(s => s.Id == reqEq.Id))
                    {
                        selectedEquipments.Add(reqEq);
                    }
                    else
                    {
                        var replacement = await _context.Equipment
                            .Include(e => e.EquipmentType)
                            .FirstOrDefaultAsync(e => e.EquipmentTypeId == reqEq.EquipmentTypeId 
                                                   && e.Status == "Available" 
                                                   && !selectedEquipments.Select(s => s.Id).Contains(e.Id));

                        if (replacement != null)
                        {
                            selectedEquipments.Add(replacement);
                        }
                        else
                        {
                            throw new InvalidOperationException($"Mẫu thiết bị '{reqEq.EquipmentType?.Name ?? reqEq.Name}' hiện đã bị mượn hết trong kho!");
                        }
                    }
                }
            }
            else
            {
                throw new ArgumentException("Vui lòng chọn mẫu thiết bị muốn mượn.");
            }

            var borrowRequest = new BorrowRequest
            {
                UserId = userId,
                ClassId = request.ClassId,
                ResponsibleStudentId = request.ResponsibleStudentId,
                RequestDate = now,
                PlanReturnDate = request.PlanReturnDate,
                Status = "Pending"
            };

            foreach (var item in selectedEquipments)
            {
                item.Status = "Reserved";
                borrowRequest.BorrowRequestDetails.Add(new BorrowRequestDetail
                {
                    EquipmentId = item.Id,
                    InitialCondition = item.Status == "Available" ? "Good" : "Available",
                    Note = "Mượn qua hệ thống"
                });
            }

            _context.BorrowRequests.Add(borrowRequest);
            await _context.SaveChangesAsync();

            return await GetBorrowRequestByIdAsync(borrowRequest.Id);
        }

        public async Task<IEnumerable<BorrowRequestDto>> GetAllBorrowRequestsAsync(string? status = null)
        {
            var query = _context.BorrowRequests
                .AsNoTracking()
                .Include(r => r.User)
                .Include(r => r.ResponsibleStudent)
                .Include(r => r.BorrowRequestDetails)
                    .ThenInclude(d => d.Equipment)
                        .ThenInclude(e => e.EquipmentType)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(r => r.Status == status);
            }

            var list = await query.OrderByDescending(r => r.RequestDate).ToListAsync();
            return list.Select(MapToDto);
        }

        public async Task<IEnumerable<BorrowRequestDto>> GetMyBorrowRequestsAsync(int userId)
        {
            var list = await _context.BorrowRequests
                .AsNoTracking()
                .Include(r => r.User)
                .Include(r => r.ResponsibleStudent)
                .Include(r => r.BorrowRequestDetails)
                    .ThenInclude(d => d.Equipment)
                        .ThenInclude(e => e.EquipmentType)
                .Where(r => r.UserId == userId || r.ResponsibleStudentId == userId)
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();

            return list.Select(MapToDto);
        }

        public async Task CancelBorrowRequestAsync(int id, int userId)
        {
            var request = await _context.BorrowRequests
                .Include(r => r.BorrowRequestDetails)
                    .ThenInclude(d => d.Equipment)
                .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

            if (request == null)
                throw new KeyNotFoundException("Không tìm thấy đơn mượn hoặc bạn không có quyền hủy đơn này.");

            if (request.Status != "Pending")
                throw new InvalidOperationException("Chỉ được hủy các đơn mượn đang ở trạng thái Chờ Duyệt (Pending).");

            request.Status = "Cancelled";
            foreach (var detail in request.BorrowRequestDetails)
            {
                detail.Equipment.Status = "Available";
            }

            await _context.SaveChangesAsync();
        }

        private async Task CheckOverdueAndPenaltyAsync(int uid, string userRole = "User")
        {
            if (userRole == "Teacher") return;

            var user = await _context.Users.FindAsync(uid);
            string userName = user?.FullName ?? $"ID {uid}";

            var hasOverdue = await _context.BorrowRequests
                .AnyAsync(r => (r.UserId == uid || r.ResponsibleStudentId == uid) && r.Status == "Overdue");
            
            var hasActivePenalty = await _context.Penalties
                .AnyAsync(p => p.UserId == uid && p.Status == "Active" && p.EndDate > DateTime.Now);

            if (hasOverdue || hasActivePenalty)
            {
                throw new InvalidOperationException($"Sinh viên '{userName}' đang có đơn mượn quá hạn hoặc án phạt active trong hệ thống. Vui lòng liên hệ Staff!");
            }
        }

        private async Task<BorrowRequestDto> GetBorrowRequestByIdAsync(int id)
        {
            var request = await _context.BorrowRequests
                .Include(r => r.User)
                .Include(r => r.ResponsibleStudent)
                .Include(r => r.BorrowRequestDetails)
                    .ThenInclude(d => d.Equipment)
                        .ThenInclude(e => e.EquipmentType)
                .FirstAsync(r => r.Id == id);
            return MapToDto(request);
        }

        private static BorrowRequestDto MapToDto(BorrowRequest request)
        {
            return new BorrowRequestDto
            {
                Id = request.Id,
                UserId = request.UserId,
                UserName = request.User?.FullName ?? "N/A",
                RequestDate = request.RequestDate,
                PlanReturnDate = request.PlanReturnDate,
                ActualReturnDate = request.ActualReturnDate,
                Status = request.Status,
                ClassId = request.ClassId,
                ResponsibleStudentId = request.ResponsibleStudentId,
                ResponsibleStudentName = request.ResponsibleStudent?.FullName ?? "",
                Details = request.BorrowRequestDetails.Select(d => new BorrowRequestDetailDto
                {
                    Id = d.Id,
                    EquipmentId = d.EquipmentId,
                    EquipmentName = d.Equipment?.EquipmentType?.Name ?? d.Equipment?.Name ?? "N/A",
                    EquipmentTypeName = d.Equipment?.EquipmentType?.Name ?? d.Equipment?.Name ?? "N/A",
                    AssetCode = d.Equipment?.AssetCode ?? "N/A",
                    InitialCondition = d.InitialCondition,
                    ReturnCondition = d.ReturnCondition,
                    Note = d.Note
                }).ToList()
            };
        }
    }
}
