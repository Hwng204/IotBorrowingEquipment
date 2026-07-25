using System.ComponentModel.DataAnnotations;

namespace IotBorrowing_PRN232.Core.Application.Dtos
{
    public class CreatePenaltyDto
    {
        [Required(ErrorMessage = "Vui lòng chọn người dùng bị phạt.")]
        public int UserId { get; set; }

        public int? BorrowRequestId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập lý do phạt.")]
        public string PenaltyReason { get; set; } = null!;

        public int PenaltyDays { get; set; } = 14;
    }
}
