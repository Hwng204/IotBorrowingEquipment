namespace IotBorrowing_PRN232.Core.Application.Dtos
{
    public class BorrowRequestDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public DateTime RequestDate { get; set; }
        public DateTime PlanReturnDate { get; set; }
        public DateTime? ActualReturnDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public int? ClassId { get; set; }
        public int? ResponsibleStudentId { get; set; }
        public string ResponsibleStudentName { get; set; } = string.Empty;
        public List<BorrowRequestDetailDto> Details { get; set; } = new List<BorrowRequestDetailDto>();
    }

    public class BorrowRequestDetailDto
    {
        public int Id { get; set; }
        public int EquipmentId { get; set; }
        public string EquipmentName { get; set; } = string.Empty;
        public string AssetCode { get; set; } = string.Empty;
        public string EquipmentTypeName { get; set; } = string.Empty;
        public string InitialCondition { get; set; } = string.Empty;
        public string? ReturnCondition { get; set; }
        public string? Note { get; set; }
    }
}
