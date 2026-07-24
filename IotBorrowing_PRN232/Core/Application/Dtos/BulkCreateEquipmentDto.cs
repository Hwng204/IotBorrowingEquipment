using System.ComponentModel.DataAnnotations;

namespace IotBorrowing_PRN232.Core.Application.Dtos
{
    public class BulkCreateEquipmentDto
    {
        public string? Prefix { get; set; }

        public int StartNumber { get; set; } = 1;

        [Range(1, 100, ErrorMessage = "Số lượng thiết bị mỗi lần thêm phải từ 1 đến 100.")]
        public int Count { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn mẫu thiết bị.")]
        public int CategoryId { get; set; } // EquipmentTypeId

        public string? Name { get; set; }
    }
}
