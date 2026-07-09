using System;
using System.Collections.Generic;

namespace IotBorrowing_PRN232.Infrastructure.Data;

public partial class User
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string Role { get; set; } = null!;

    public string CodeIdentify { get; set; } = null!;

    public virtual ICollection<BorrowRequest> BorrowRequestApprovedBies { get; set; } = new List<BorrowRequest>();

    public virtual ICollection<BorrowRequest> BorrowRequestUsers { get; set; } = new List<BorrowRequest>();
}
