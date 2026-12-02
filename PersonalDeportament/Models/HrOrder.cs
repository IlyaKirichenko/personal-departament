using System;
using System.Collections.Generic;

namespace PersonalDeportament.Models;

public partial class HrOrder
{
    public int OrdersId { get; set; }

    public string OrderNumber { get; set; } = null!;

    public DateOnly OrderDate { get; set; }

    public string OrderType { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public string? Comment { get; set; }

    public virtual ICollection<EmployeePlacement> EmployeePlacements { get; set; } = new List<EmployeePlacement>();
}
