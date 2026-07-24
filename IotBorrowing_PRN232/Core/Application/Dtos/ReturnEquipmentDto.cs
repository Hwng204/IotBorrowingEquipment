namespace IotBorrowing_PRN232.Core.Application.Dtos
{
    public class ReturnEquipmentDto
    {
        public DateTime ActualReturnDate { get; set; }
        public List<ReturnDetailDto> Details { get; set; } = new List<ReturnDetailDto>();
    }

    public class ReturnDetailDto
    {
        public int EquipmentId { get; set; }
        public string ReturnCondition { get; set; } = string.Empty;
        public string? Note { get; set; }
    }
}
