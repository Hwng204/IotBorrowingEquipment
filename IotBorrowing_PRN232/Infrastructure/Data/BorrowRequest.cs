using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IotBorrowing_PRN232.Infrastructure.Data;

public partial class BorrowRequest
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int UserId { get; set; }

    public int? ClassId { get; set; }

    [Required]
    public DateTime RequestDate { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "Planned return date is required.")]
    public DateTime PlanReturnDate { get; set; }

    public DateTime? ActualReturnDate { get; set; }

    [Required(ErrorMessage = "Borrow request status is required.")]
    [StringLength(20)]
    [RegularExpression("^(Pending|Approved|Rejected|Completed|Overdue|Cancelled)$", ErrorMessage = "Invalid status value.")]
    public string Status { get; set; } = null!; //

    public int? ApprovedById { get; set; }

    public int? ResponsibleStudentId { get; set; }

    [ForeignKey("UserId")]
    public virtual User User { get; set; } = null!;

    [ForeignKey("ClassId")]
    public virtual Class? Class { get; set; }

    [ForeignKey("ApprovedById")]
    public virtual User? ApprovedBy { get; set; }

    [ForeignKey("ResponsibleStudentId")]
    public virtual User? ResponsibleStudent { get; set; }

    public virtual ICollection<BorrowRequestDetail> BorrowRequestDetails { get; set; } = new List<BorrowRequestDetail>();

    public virtual ICollection<Penalty> Penalties { get; set; } = new List<Penalty>();
}