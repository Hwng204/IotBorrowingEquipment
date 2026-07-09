using System;
using System.Collections.Generic;

namespace IotBorrowing_PRN232.Infrastructure.Data;

public partial class Equipment
{
    public int Id { get; set; }

    public string AssetCode { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Status { get; set; } = null!;

    public int CategoryId { get; set; }

    public virtual ICollection<BorrowRequestDetail> BorrowRequestDetails { get; set; } = new List<BorrowRequestDetail>();

    public virtual Category Category { get; set; } = null!;
}
