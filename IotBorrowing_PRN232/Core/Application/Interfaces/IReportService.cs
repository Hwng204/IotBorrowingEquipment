using IotBorrowing_PRN232.Core.Application.Dtos;

namespace IotBorrowing_PRN232.Core.Application.Interfaces
{
    public interface IReportService
    {
        Task<BorrowSummaryDto> GetBorrowSummaryAsync();
        Task<OverdueReportDto> GetOverdueAndPenaltiesAsync();
        Task<object> GetDashboardStatsAsync();

        Task<AdminDashboardStatsDto> GetAdminDashboardStatsAsync();
        Task<StaffDashboardStatsDto> GetStaffDashboardStatsAsync();
    }
}
