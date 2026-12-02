using System;
using System.Collections.Generic;

namespace PersonalDeportament.Models;

public partial class VacationSchedule
{
    public int VacationId { get; set; }

    public int EmployeeId { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public int DaysCount { get; set; }

    public string Status { get; set; } = null!;

    public virtual Employee Employee { get; set; } = null!;
}
