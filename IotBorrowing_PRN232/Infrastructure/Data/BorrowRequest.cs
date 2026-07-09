using System;
using System.Collections.Generic;

namespace IotBorrowing_PRN232.Infrastructure.Data;

public partial class BorrowRequest
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public DateTime RequestDate { get; set; }

    public DateTime PlanReturnDate { get; set; }

    public DateTime? ActualReturnDate { get; set; }

    public string Status { get; set; } = null!;

    public int? ApprovedById { get; set; }

    public virtual User? ApprovedBy { get; set; }

    public virtual ICollection<BorrowRequestDetail> BorrowRequestDetails { get; set; } = new List<BorrowRequestDetail>();

    public virtual User User { get; set; } = null!;
}
