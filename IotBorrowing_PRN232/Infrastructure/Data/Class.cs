using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IotBorrowing_PRN232.Infrastructure.Data;

public partial class Class
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Class code is required.")]
    [StringLength(50, ErrorMessage = "Class code cannot exceed 50 characters.")]
    public string ClassCode { get; set; } = null!;

    [Required(ErrorMessage = "Class name is required.")]
    [StringLength(150, ErrorMessage = "Class name cannot exceed 150 characters.")]
    public string ClassName { get; set; } = null!;

    [Required]
    public int TeacherId { get; set; }

    [ForeignKey("TeacherId")]
    public virtual User Teacher { get; set; } = null!;

    public virtual ICollection<BorrowRequest> BorrowRequests { get; set; } = new List<BorrowRequest>();

    public virtual ICollection<User> Students { get; set; } = new List<User>();
}