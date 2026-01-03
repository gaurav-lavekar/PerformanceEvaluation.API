using System;
using System.Collections.Generic;

namespace Syn.PerformanceEvaluation.Entities;

public partial class Employee
{
    public Guid Employeeid { get; set; }

    public string Firstname { get; set; } = null!;

    public string? Middlename { get; set; }

    public string Lastname { get; set; } = null!;

    public string? Gender { get; set; }

    public string? Highesteducationqualification { get; set; }

    public string? Department { get; set; }

    public string? Emailid { get; set; }

    public string? Phone { get; set; }

    public DateTime? Dateofjoining { get; set; }

    public DateTime? Dateofconfirmation { get; set; }

    public string? Designation { get; set; }

    public Guid? Supervisorid { get; set; }

    public string Employeeloginid { get; set; } = null!;

    public DateTime? Createdon { get; set; }

    public string? Createdby { get; set; }

    public DateTime? Modifiedon { get; set; }

    public string? Modifiedby { get; set; }

    public DateTime? Activefromdate { get; set; }

    public DateTime? Inactivefromdate { get; set; }

    public bool Deleted { get; set; }

    public bool Active { get; set; }

    public string Empid { get; set; } = null!;

    public virtual ICollection<Assessment> Assessments { get; set; } = new List<Assessment>();

    public virtual ICollection<Goalsetting> Goalsettings { get; set; } = new List<Goalsetting>();

    public virtual ICollection<Employee> InverseSupervisor { get; set; } = new List<Employee>();

    public virtual Employee? Supervisor { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
