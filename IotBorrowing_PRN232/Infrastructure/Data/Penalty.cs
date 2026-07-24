using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IotBorrowing_PRN232.Infrastructure.Data;

public partial class Penalty
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int UserId { get; set; }

    [Required]
    public int BorrowRequestId { get; set; }

    [Required(ErrorMessage = "Reason for penalty is required.")]
    [StringLength(255, ErrorMessage = "Penalty reason cannot exceed 255 characters.")]
    public string PenaltyReason { get; set; } = null!;

    [Required]
    public DateTime StartDate { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "Penalty end date is required.")]
    public DateTime EndDate { get; set; }

    [Required]
    [StringLength(20)]
    [RegularExpression("^(Active|Resolved)$", ErrorMessage = "Status must be either 'Active' or 'Resolved'.")]
    public string Status { get; set; } = null!; //

    [ForeignKey("UserId")]
    public virtual User User { get; set; } = null!;

    [ForeignKey("BorrowRequestId")]
    public virtual BorrowRequest BorrowRequest { get; set; } = null!;
}