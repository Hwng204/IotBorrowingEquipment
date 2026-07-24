using System.ComponentModel.DataAnnotations;

namespace IotBorrowing_PRN232.Core.Application.Dtos
{
    public class UpdateEquipmentDto
    {
        [Required(ErrorMessage = "Tên thiết bị không được để trống.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mã thiết bị không được để trống.")]
        public string AssetCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Trạng thái không được để trống.")]
        public string Status { get; set; } = "Available";

        public int CategoryId { get; set; }
    }

    public class UpdateEquipmentStatusDto
    {
        [Required(ErrorMessage = "Trạng thái không được để trống.")]
        public string Status { get; set; } = "Available";
    }
}
