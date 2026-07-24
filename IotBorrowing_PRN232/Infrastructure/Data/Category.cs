using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace IotBorrowing_PRN232.Infrastructure.Data;

public partial class Category
{
    [Key]
    public int Id { get; set; }

    [StringLength(20, ErrorMessage = "Category code cannot exceed 20 characters.")]
    public string Code { get; set; } = "CAT";

    [Required(ErrorMessage = "Category name is required.")]
    [StringLength(100, ErrorMessage = "Category name cannot exceed 100 characters.")]
    public string Name { get; set; } = null!;

    [StringLength(255, ErrorMessage = "Description cannot exceed 255 characters.")]
    public string? Description { get; set; }

    [StringLength(500, ErrorMessage = "Image URL cannot exceed 500 characters.")]
    [Url(ErrorMessage = "Invalid image URL format.")]
    public string? Image { get; set; }

    public virtual ICollection<EquipmentType> EquipmentTypes { get; set; } = new List<EquipmentType>();
}