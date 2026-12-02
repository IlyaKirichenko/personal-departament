using System;
using System.Collections.Generic;

namespace PersonalDeportament.Models;

public partial class TimeSheet
{
    public int TimeSheetId { get; set; }

    public int EmployeeId { get; set; }

    public DateOnly WorkDate { get; set; }

    public string Status { get; set; } = null!;

    public int WorkHours { get; set; }

    public int DepartmentId { get; set; }

    public virtual Departament Department { get; set; } = null!;

    public virtual Employee Employee { get; set; } = null!;
}
