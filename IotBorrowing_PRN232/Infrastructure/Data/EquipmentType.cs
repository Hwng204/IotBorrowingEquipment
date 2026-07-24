using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IotBorrowing_PRN232.Infrastructure.Data;

public partial class EquipmentType
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int CategoryId { get; set; }

    [StringLength(20, ErrorMessage = "EquipmentType code cannot exceed 20 characters.")]
    public string Code { get; set; } = "TYP";

    [Required(ErrorMessage = "EquipmentType name is required.")]
    [StringLength(150, ErrorMessage = "Name cannot exceed 150 characters.")]
    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string? Image { get; set; }

    public string? Specification { get; set; }

    [ForeignKey("CategoryId")]
    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();
}
