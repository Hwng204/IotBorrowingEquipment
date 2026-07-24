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

            if (request == null) throw new ArgumentException("Request not found");
            if (request.Status != "Pending") throw new InvalidOperationException("Can only approve pending requests");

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

            if (request == null) throw new ArgumentException("Request not found");
            if (request.Status != "Pending") throw new InvalidOperationException("Can only reject pending requests");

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

            if (request == null) throw new ArgumentException("Request not found");
            if (request.Status != "Approved") throw new InvalidOperationException("Only approved requests can be returned");

            request.ActualReturnDate = dto.ActualReturnDate;
            bool isOverdue = dto.ActualReturnDate > request.PlanReturnDate;
            bool hasDamaged = false;

            if (isOverdue)
            {
                request.Status = "Overdue";
                var penalty = new Penalty
                {
                    UserId = request.UserId, // Actually, maybe we should penalize ResponsibleStudentId if it's not null. For simplicity, apply to the request owner (UserId) per default logic.
                    BorrowRequestId = request.Id,
                    PenaltyReason = "Late return",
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

                        var penalty = new Penalty
                        {
                            UserId = request.UserId,
                            BorrowRequestId = request.Id,
                            PenaltyReason = $"Equipment damaged: {detail.Equipment.Name}",
                            StartDate = DateTime.Now,
                            EndDate = DateTime.Now.AddDays(14), // Assuming 2 weeks for damaged as well, or as required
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

            if (!isOverdue && !hasDamaged)
            {
                request.Status = "Completed";
            }
            else if (!isOverdue && hasDamaged)
            {
                // If damaged but returned on time, status can still be considered completed or we can leave it as completed but with penalty
                request.Status = "Completed";
            }

            await _context.SaveChangesAsync();
        }
    }
}
