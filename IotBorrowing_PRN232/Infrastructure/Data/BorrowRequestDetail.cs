using System;
using System.Collections.Generic;

namespace IotBorrowing_PRN232.Infrastructure.Data;

public partial class BorrowRequestDetail
{
    public int Id { get; set; }

    public int BorrowRequestId { get; set; }

    public int EquipmentId { get; set; }

    public string InitialCondition { get; set; } = null!;

    public string? ReturnCondition { get; set; }

    public string? Note { get; set; }

    public virtual BorrowRequest BorrowRequest { get; set; } = null!;

    public virtual Equipment Equipment { get; set; } = null!;
}
