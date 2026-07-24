using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IotBorrowing_PRN232.Infrastructure.Data;

public partial class Equipment
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Asset code is required.")]
    [StringLength(50, ErrorMessage = "Asset code cannot exceed 50 characters.")]
    public string AssetCode { get; set; } = null!;

    [Required(ErrorMessage = "Equipment name is required.")]
    [StringLength(150, ErrorMessage = "Equipment name cannot exceed 150 characters.")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Status is required.")]
    [StringLength(20)]
    [RegularExpression("^(Available|Borrowed|Maintenance|Reserved|Lost|Disabled)$", ErrorMessage = "Status must be either 'Available', 'Borrowed', 'Reserved', 'Maintenance', 'Lost' or 'Disabled'.")]
    public string Status { get; set; } = null!;

    [Required]
    public int EquipmentTypeId { get; set; }

    [ForeignKey("EquipmentTypeId")]
    public virtual EquipmentType EquipmentType { get; set; } = null!;

    public virtual ICollection<BorrowRequestDetail> BorrowRequestDetails { get; set; } = new List<BorrowRequestDetail>();
}