using System;
using System.Collections.Generic;

namespace PersonalDeportament.Models;

public partial class StaffingTable
{
    public int PositionId { get; set; }

    public int DepartamentId { get; set; }

    public string PositionName { get; set; } = null!;

    public string StaffUnits { get; set; } = null!;

    public decimal BaseSalary { get; set; }

    public virtual Departament Departament { get; set; } = null!;

    public virtual ICollection<EmployeePlacement> EmployeePlacements { get; set; } = new List<EmployeePlacement>();
}
