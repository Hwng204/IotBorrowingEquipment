namespace IotBorrowing_PRN232.Core.Application.Dtos
{
    public class BorrowSummaryDto
    {
        public int TotalBorrows { get; set; }
        public int SuccessfulBorrows { get; set; }
        public double SuccessRate => TotalBorrows == 0 ? 0 : Math.Round((double)SuccessfulBorrows / TotalBorrows * 100, 2);
        public List<CategoryBorrowCount> CategoryCounts { get; set; } = new();
        public string MostBorrowedEquipmentName { get; set; } = string.Empty;
    }

    public class CategoryBorrowCount
    {
        public string CategoryName { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class OverdueReportDto
    {
        public List<OverdueEquipmentDto> OverdueEquipments { get; set; } = new();
        public List<ActivePenaltyDto> ActivePenalties { get; set; } = new();
    }

    public class OverdueEquipmentDto
    {
        public string EquipmentName { get; set; } = string.Empty;
        public string AssetCode { get; set; } = string.Empty;
        public string BorrowerName { get; set; } = string.Empty;
        public DateTime PlanReturnDate { get; set; }
    }

    public class ActivePenaltyDto
    {
        public string UserName { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public DateTime EndDate { get; set; }
    }

    public class AdminDashboardStatsDto
    {
        public int TotalUsers { get; set; }
        public int AdminCount { get; set; }
        public int StaffCount { get; set; }
        public int TeacherCount { get; set; }
        public int StudentCount { get; set; }

        public int TotalCategories { get; set; }
        public int TotalEquipmentTypes { get; set; }
        public int TotalEquipment { get; set; }
        public int AvailableEquipment { get; set; }
        public int BorrowedEquipment { get; set; }
        public int MaintenanceEquipment { get; set; }
    }

    public class StaffDashboardStatsDto
    {
        public int TotalPenaltiesCount { get; set; }
        public int OverdueCount { get; set; }
        public int ActiveRequestsCount { get; set; }
        public int PendingRequestsCount { get; set; }
        public List<OverdueDetailDto> OverdueItems { get; set; } = new();
    }

    public class OverdueDetailDto
    {
        public int RequestId { get; set; }
        public int BorrowerId { get; set; }
        public string BorrowerName { get; set; } = string.Empty;
        public string BorrowerCode { get; set; } = string.Empty;
        public string EquipmentName { get; set; } = string.Empty;
        public string AssetCode { get; set; } = string.Empty;
        public DateTime PlanReturnDate { get; set; }
        public int OverdueDays { get; set; }
        public bool IsPenalized { get; set; }
    }
}
