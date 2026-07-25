using IotBorrowing_PRN232.Core.Application.Dtos;
using IotBorrowing_PRN232.Core.Application.Interfaces;
using IotBorrowing_PRN232.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace IotBorrowing_PRN232.Core.Application.Services
{
    public class ReturnAndPenaltyService : IReturnAndPenaltyService
    {
        private readonly IotBorrowingContext _context;
        private readonly IPenaltyNotificationService _notificationService;

        public ReturnAndPenaltyService(IotBorrowingContext context, IPenaltyNotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;
        }

        public async Task ApproveRequestAsync(int requestId, int staffId)
        {
            var request = await _context.BorrowRequests
                .Include(r => r.BorrowRequestDetails)
                    .ThenInclude(d => d.Equipment)
                .FirstOrDefaultAsync(r => r.Id == requestId);

            if (request == null) throw new ArgumentException("Không tìm thấy đơn mượn.");
            if (request.Status != "Pending") throw new InvalidOperationException("Chỉ được duyệt các đơn mượn ở trạng thái Chờ Duyệt.");

            request.Status = "Approved";
            request.ApprovedById = staffId;

            foreach (var detail in request.BorrowRequestDetails)
            {
                detail.Equipment.Status = "Borrowed";
            }

            await _context.SaveChangesAsync();
        }

        public async Task RejectRequestAsync(int requestId, int staffId)
        {
            var request = await _context.BorrowRequests
                .Include(r => r.BorrowRequestDetails)
                    .ThenInclude(d => d.Equipment)
                .FirstOrDefaultAsync(r => r.Id == requestId);

            if (request == null) throw new ArgumentException("Không tìm thấy đơn mượn.");
            if (request.Status != "Pending") throw new InvalidOperationException("Chỉ được từ chối các đơn mượn ở trạng thái Chờ Duyệt.");

            request.Status = "Rejected";
            request.ApprovedById = staffId;

            foreach (var detail in request.BorrowRequestDetails)
            {
                detail.Equipment.Status = "Available";
            }

            await _context.SaveChangesAsync();
        }

        public async Task ReturnEquipmentAsync(int requestId, int staffId, ReturnEquipmentDto dto)
        {
            var request = await _context.BorrowRequests
                .Include(r => r.BorrowRequestDetails)
                    .ThenInclude(d => d.Equipment)
                .FirstOrDefaultAsync(r => r.Id == requestId);

            if (request == null) throw new ArgumentException("Không tìm thấy đơn mượn.");
            if (request.Status != "Approved" && request.Status != "Overdue") throw new InvalidOperationException("Chỉ được xử lý nhận trả các đơn mượn Đang Mượn hoặc Quá Hạn.");

            request.ActualReturnDate = dto.ActualReturnDate;
            bool isOverdue = dto.ActualReturnDate > request.PlanReturnDate;
            bool hasDamaged = false;

            if (isOverdue)
            {
                request.Status = "Overdue";
                int targetUserId = request.ResponsibleStudentId.HasValue ? request.ResponsibleStudentId.Value : request.UserId;
                var penalty = new Penalty
                {
                    UserId = targetUserId,
                    BorrowRequestId = request.Id,
                    PenaltyReason = "Trả thiết bị quá hạn quy định",
                    StartDate = DateTime.Now,
                    EndDate = DateTime.Now.AddDays(14),
                    Status = "Active"
                };
                _context.Penalties.Add(penalty);
                _notificationService.NotifyPenalty(penalty.UserId, request.Id, penalty.PenaltyReason, penalty.EndDate);
            }

            foreach (var detailDto in dto.Details)
            {
                var detail = request.BorrowRequestDetails.FirstOrDefault(d => d.EquipmentId == detailDto.EquipmentId);
                if (detail != null)
                {
                    detail.ReturnCondition = detailDto.ReturnCondition;
                    detail.Note = detailDto.Note;

                    if (detailDto.ReturnCondition != "Good")
                    {
                        hasDamaged = true;
                        detail.Equipment.Status = "Maintenance";

                        int targetUserId = request.ResponsibleStudentId.HasValue ? request.ResponsibleStudentId.Value : request.UserId;
                        var penalty = new Penalty
                        {
                            UserId = targetUserId,
                            BorrowRequestId = request.Id,
                            PenaltyReason = $"Thiết bị hư hỏng / mất mát: {detail.Equipment.Name}",
                            StartDate = DateTime.Now,
                            EndDate = DateTime.Now.AddDays(14),
                            Status = "Active"
                        };
                        _context.Penalties.Add(penalty);
                        _notificationService.NotifyPenalty(penalty.UserId, request.Id, penalty.PenaltyReason, penalty.EndDate);
                    }
                    else
                    {
                        detail.Equipment.Status = "Available";
                    }
                }
            }

            request.Status = "Completed";
            await _context.SaveChangesAsync();
        }

        public async Task CreatePenaltyAsync(CreatePenaltyDto dto)
        {
            var user = await _context.Users.FindAsync(dto.UserId);
            if (user == null)
            {
                throw new InvalidOperationException("Không tìm thấy người dùng cần đánh phạt.");
            }

            var days = dto.PenaltyDays > 0 ? dto.PenaltyDays : 14;
            var penalty = new Penalty
            {
                UserId = dto.UserId,
                BorrowRequestId = dto.BorrowRequestId.HasValue ? dto.BorrowRequestId.Value : 1,
                PenaltyReason = string.IsNullOrWhiteSpace(dto.PenaltyReason) ? "Đánh phạt vi phạm mượn thiết bị quá hạn" : dto.PenaltyReason.Trim(),
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(days),
                Status = "Active"
            };

            _context.Penalties.Add(penalty);
            await _context.SaveChangesAsync();

            _notificationService.NotifyPenalty(penalty.UserId, dto.BorrowRequestId ?? 0, penalty.PenaltyReason, penalty.EndDate);
        }
    }
}
