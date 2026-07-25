using IotBorrowing_PRN232.Core.Application.Dtos;
using IotBorrowing_PRN232.Core.Application.Interfaces;
using IotBorrowing_PRN232.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace IotBorrowing_PRN232.Core.Application.Services
{
    public class ReportService : IReportService
    {
        private readonly IotBorrowingContext _context;

        public ReportService(IotBorrowingContext context)
        {
            _context = context;
        }

        public async Task<BorrowSummaryDto> GetBorrowSummaryAsync()
        {
            var summary = new BorrowSummaryDto();
            
            summary.TotalBorrows = await _context.BorrowRequests.CountAsync();
            summary.SuccessfulBorrows = await _context.BorrowRequests.CountAsync(r => r.Status == "Completed");

            var categories = await _context.BorrowRequestDetails
                .Include(d => d.Equipment)
                    .ThenInclude(e => e.EquipmentType)
                        .ThenInclude(t => t.Category)
                .GroupBy(d => d.Equipment.EquipmentType.Category.Name)
                .Select(g => new CategoryBorrowCount
                {
                    CategoryName = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            summary.CategoryCounts = categories;

            var topEquipment = await _context.BorrowRequestDetails
                .Include(d => d.Equipment)
                .GroupBy(d => d.Equipment)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key.Name)
                .FirstOrDefaultAsync();

            summary.MostBorrowedEquipmentName = topEquipment ?? "N/A";

            return summary;
        }

        public async Task<OverdueReportDto> GetOverdueAndPenaltiesAsync()
        {
            var report = new OverdueReportDto();

            report.OverdueEquipments = await _context.BorrowRequests
                .Include(r => r.User)
                .Include(r => r.BorrowRequestDetails)
                    .ThenInclude(d => d.Equipment)
                .Where(r => r.Status == "Overdue" || (r.Status == "Approved" && r.PlanReturnDate < DateTime.Now))
                .SelectMany(r => r.BorrowRequestDetails.Select(d => new OverdueEquipmentDto
                {
                    EquipmentName = d.Equipment.Name,
                    AssetCode = d.Equipment.AssetCode,
                    BorrowerName = r.User.FullName,
                    PlanReturnDate = r.PlanReturnDate
                }))
                .ToListAsync();

            report.ActivePenalties = await _context.Penalties
                .Include(p => p.User)
                .Where(p => p.Status == "Active" && p.EndDate > DateTime.Now)
                .Select(p => new ActivePenaltyDto
                {
                    UserName = p.User.FullName,
                    Reason = p.PenaltyReason,
                    EndDate = p.EndDate
                })
                .ToListAsync();

            return report;
        }

        public async Task<object> GetDashboardStatsAsync()
        {
            var totalUsers = await _context.Users.CountAsync();
            var totalEquipment = await _context.Equipment.CountAsync();
            return new
            {
                totalUsers,
                totalEquipment
            };
        }

        public async Task<AdminDashboardStatsDto> GetAdminDashboardStatsAsync()
        {
            var totalUsers = await _context.Users.CountAsync();
            var adminCount = await _context.Users.CountAsync(u => u.Role == "Admin");
            var staffCount = await _context.Users.CountAsync(u => u.Role == "Staff");
            var teacherCount = await _context.Users.CountAsync(u => u.Role == "Teacher");
            var studentCount = await _context.Users.CountAsync(u => u.Role == "User");

            var totalCategories = await _context.Categories.CountAsync();
            var totalEquipmentTypes = await _context.EquipmentTypes.CountAsync();
            var totalEquipment = await _context.Equipment.CountAsync();
            var availableEquipment = await _context.Equipment.CountAsync(e => e.Status == "Available");
            var borrowedEquipment = await _context.Equipment.CountAsync(e => e.Status == "Borrowed");
            var maintenanceEquipment = await _context.Equipment.CountAsync(e => e.Status == "Maintenance");

            return new AdminDashboardStatsDto
            {
                TotalUsers = totalUsers,
                AdminCount = adminCount,
                StaffCount = staffCount,
                TeacherCount = teacherCount,
                StudentCount = studentCount,
                TotalCategories = totalCategories,
                TotalEquipmentTypes = totalEquipmentTypes,
                TotalEquipment = totalEquipment,
                AvailableEquipment = availableEquipment,
                BorrowedEquipment = borrowedEquipment,
                MaintenanceEquipment = maintenanceEquipment
            };
        }

        public async Task<StaffDashboardStatsDto> GetStaffDashboardStatsAsync()
        {
            var now = DateTime.Now;
            var totalPenaltiesCount = await _context.Penalties.CountAsync();
            var pendingRequestsCount = await _context.BorrowRequests.CountAsync(r => r.Status == "Pending");
            var activeRequestsCount = await _context.BorrowRequests.CountAsync(r => r.Status == "Approved");

            var overdueRequests = await _context.BorrowRequests
                .Include(r => r.User)
                .Include(r => r.ResponsibleStudent)
                .Include(r => r.BorrowRequestDetails)
                    .ThenInclude(d => d.Equipment)
                        .ThenInclude(e => e.EquipmentType)
                .Where(r => r.Status == "Overdue" || (r.Status == "Approved" && r.PlanReturnDate < now))
                .ToListAsync();

            var penalizedRequestIds = await _context.Penalties
                .Select(p => p.BorrowRequestId)
                .ToListAsync();

            var overdueItems = new List<OverdueDetailDto>();
            foreach (var req in overdueRequests)
            {
                int overdueDays = (int)Math.Ceiling((now - req.PlanReturnDate).TotalDays);
                if (overdueDays < 1) overdueDays = 1;

                bool isPenalized = penalizedRequestIds.Contains(req.Id);
                int targetUserId = req.ResponsibleStudentId ?? req.UserId;
                string targetUserName = req.ResponsibleStudent?.FullName ?? req.User?.FullName ?? "N/A";
                string targetUserCode = req.ResponsibleStudent?.CodeIdentify ?? req.User?.CodeIdentify ?? "N/A";

                foreach (var detail in req.BorrowRequestDetails)
                {
                    overdueItems.Add(new OverdueDetailDto
                    {
                        RequestId = req.Id,
                        BorrowerId = targetUserId,
                        BorrowerName = targetUserName,
                        BorrowerCode = targetUserCode,
                        EquipmentName = detail.Equipment?.EquipmentType?.Name ?? detail.Equipment?.Name ?? "N/A",
                        AssetCode = detail.Equipment?.AssetCode ?? "N/A",
                        PlanReturnDate = req.PlanReturnDate,
                        OverdueDays = overdueDays,
                        IsPenalized = isPenalized
                    });
                }
            }

            return new StaffDashboardStatsDto
            {
                TotalPenaltiesCount = totalPenaltiesCount,
                OverdueCount = overdueItems.Count,
                ActiveRequestsCount = activeRequestsCount,
                PendingRequestsCount = pendingRequestsCount,
                OverdueItems = overdueItems
            };
        }
    }
}
