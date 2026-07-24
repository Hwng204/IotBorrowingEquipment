namespace IotBorrowing_PRN232.Core.Application.Dtos
{
    public class EquipmentDto
    {
        public int Id { get; set; }
        public string AssetCode { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Status { get; set; } = null!;
        public int EquipmentTypeId { get; set; }
        public string EquipmentTypeName { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
    }
}
