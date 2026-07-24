using System.ComponentModel.DataAnnotations;

namespace IotBorrowing_PRN232.Core.Application.Dtos
{
    public class CategoryDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Mã danh mục không được để trống.")]
        [StringLength(20, ErrorMessage = "Mã danh mục không vượt quá 20 ký tự.")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên danh mục không được để trống.")]
        [StringLength(100, ErrorMessage = "Tên danh mục không vượt quá 100 ký tự.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(255, ErrorMessage = "Mô tả không vượt quá 255 ký tự.")]
        public string? Description { get; set; }

        public int EquipmentCount { get; set; }
    }
}
