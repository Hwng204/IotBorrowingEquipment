namespace IotBorrowing_PRN232.Core.Application.Dtos
{
    public class EquipmentTypeDto
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public string CategoryCode { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Image { get; set; }
        public string? Specification { get; set; }
        public int AvailableCount { get; set; }
        public int TotalCount { get; set; }
    }
}
