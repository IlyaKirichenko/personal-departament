using System;
using System.Collections.Generic;

namespace PersonalDeportament.Models;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string LastName { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string? MiddleName { get; set; }

    public DateOnly BirthDate { get; set; }

    public string Passport { get; set; } = null!;

    public string Gender { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string? Email { get; set; }

    public DateOnly HireDate { get; set; }

    public string Status { get; set; } = null!;

    public string? MilitaryRecord { get; set; }

    public virtual ICollection<EmployeePlacement> EmployeePlacements { get; set; } = new List<EmployeePlacement>();

    public virtual ICollection<TimeSheet> TimeSheets { get; set; } = new List<TimeSheet>();

    public virtual ICollection<VacationSchedule> VacationSchedules { get; set; } = new List<VacationSchedule>();
}
