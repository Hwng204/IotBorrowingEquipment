using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IotBorrowing_PRN232.Infrastructure.Data;

public partial class BorrowRequestDetail
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int BorrowRequestId { get; set; }

    [Required]
    public int EquipmentId { get; set; }

    [Required(ErrorMessage = "Initial condition description is required.")]
    [StringLength(255, ErrorMessage = "Condition description cannot exceed 255 characters.")]
    public string InitialCondition { get; set; } = null!;

    [StringLength(255, ErrorMessage = "Return condition description cannot exceed 255 characters.")]
    public string? ReturnCondition { get; set; }

    [StringLength(255, ErrorMessage = "Note cannot exceed 255 characters.")]
    public string? Note { get; set; }

    [ForeignKey("BorrowRequestId")]
    public virtual BorrowRequest BorrowRequest { get; set; } = null!;

    [ForeignKey("EquipmentId")]
    public virtual Equipment Equipment { get; set; } = null!;
}