using System.ComponentModel.DataAnnotations;

namespace IotBorrowingManagement.DTOs.User
{
    public class UpdateUserDto
    {
        [Required(ErrorMessage = "Họ và tên không được để trống")]
        public string FullName { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? Role { get; set; }

        public string? CodeIdentify { get; set; }

        public string? NewPassword { get; set; }

        public string? Status { get; set; }
    }
}
