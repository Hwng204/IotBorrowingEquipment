using System.ComponentModel.DataAnnotations;
using IotBorrowingManagement.DTOs.User;

namespace IotBorrowing_PRN232.Core.Application.Dtos
{
    public class ClassDto
    {
        public int Id { get; set; }
        public string ClassCode { get; set; } = null!;
        public string ClassName { get; set; } = null!;
        public int TeacherId { get; set; }
        public string TeacherName { get; set; } = string.Empty;
        public int StudentCount { get; set; }
        public List<UserResponseDto> Students { get; set; } = new();
    }

    public class CreateClassDto
    {
        [Required(ErrorMessage = "Mã lớp học không được để trống.")]
        public string ClassCode { get; set; } = null!;

        [Required(ErrorMessage = "Tên lớp học không được để trống.")]
        public string ClassName { get; set; } = null!;

        [Required(ErrorMessage = "Vui lòng chọn giảng viên phụ trách.")]
        public int TeacherId { get; set; }
    }

    public class AddStudentToClassDto
    {
        [Required(ErrorMessage = "Vui lòng chọn sinh viên.")]
        public int StudentId { get; set; }
    }
}
