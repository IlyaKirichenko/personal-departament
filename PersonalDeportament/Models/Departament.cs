using System;
using System.Collections.Generic;

namespace PersonalDeportament.Models;

public partial class Departament
{
    public int DepartamentId { get; set; }

    public string DepartamentName { get; set; } = null!;

    public string? CabinetNumber { get; set; }

    public string? Phone { get; set; }

    public virtual ICollection<StaffingTable> StaffingTables { get; set; } = new List<StaffingTable>();

    public virtual ICollection<TimeSheet> TimeSheets { get; set; } = new List<TimeSheet>();
}
