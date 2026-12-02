using System;
using System.Collections.Generic;

namespace PersonalDeportament.Models;

public partial class EmployeePlacement
{
    public int PlacementId { get; set; }

    public int EmployeeId { get; set; }

    public int PositionId { get; set; }

    public int OrderId { get; set; }

    public string IsIrregularWork { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual HrOrder Order { get; set; } = null!;

    public virtual StaffingTable Position { get; set; } = null!;
}
