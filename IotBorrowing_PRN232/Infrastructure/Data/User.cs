using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IotBorrowing_PRN232.Infrastructure.Data;

public partial class User
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Full Name is required.")]
    [StringLength(100, ErrorMessage = "Full Name cannot exceed 100 characters.")]
    public string FullName { get; set; } = null!;

    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "Invalid email address format.")]
    [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Password hash is required.")]
    [StringLength(255)]
    public string PasswordHash { get; set; } = null!;

    [Required(ErrorMessage = "User Role is required.")]
    [StringLength(20)]
    [RegularExpression("^(Admin|Staff|Teacher|User)$", ErrorMessage = "Role must be either Admin, Staff, Teacher, or User.")]
    public string Role { get; set; } = null!; // Admin, Staff, Teacher, User (Student)

    [Required(ErrorMessage = "Identify Code (Student/Staff/Teacher ID) is required.")]
    [StringLength(50, ErrorMessage = "Code Identify cannot exceed 50 characters.")]
    public string CodeIdentify { get; set; } = null!;

    [Required(ErrorMessage = "Account Status is required.")]
    [StringLength(20)]
    [RegularExpression("^(Active|Inactive)$", ErrorMessage = "Status must be either Active or Inactive.")]
    public string Status { get; set; } = null!; // Active, Inactive


    public virtual ICollection<BorrowRequest> BorrowRequestApprovedBies { get; set; } = new List<BorrowRequest>();

    public virtual ICollection<BorrowRequest> BorrowRequestResponsibleStudents { get; set; } = new List<BorrowRequest>();

    public virtual ICollection<BorrowRequest> BorrowRequestUsers { get; set; } = new List<BorrowRequest>();

    public virtual ICollection<Class> Classes { get; set; } = new List<Class>();

    public virtual ICollection<Penalty> Penalties { get; set; } = new List<Penalty>();

    public virtual ICollection<Class> ClassesNavigation { get; set; } = new List<Class>();
}