
namespace Syn.PerformanceEvaluation.Entities
{
    public class EmployeeDTO
    {
        public Guid Employeeid { get; set; }
        public string Empid { get; set; } = null!;
        public string? Firstname { get; set; } = null!;
        public string? Middlename { get; set; }
        public string? Lastname { get; set; } = null!;
        public string? Gender { get; set; }
        public string? Highesteducationqualification { get; set; }
        public string? Department { get; set; }
        public string? Emailid { get; set; }
        public string? Phone { get; set; }
        public DateTime? Dateofjoining { get; set; }
        public DateTime? Dateofconfirmation { get; set; }
        public string? Designation { get; set; }
        public Guid? Supervisorid { get; set; }
        public string? Employeeloginid { get; set; }
        public DateTime? Createdon { get; set; }
        public string? Createdby { get; set; }
        public DateTime? Modifiedon { get; set; }
        public string? Modifiedby { get; set; }
        public DateTime? Activefromdate { get; set; }
        public DateTime? Inactivefromdate { get; set; }
        public bool Active { get; set; }
        public bool Deleted { get; set; }
        public List<SupervisorDTO>? supervisor { get; set; }
        public List<SupervisorDTO>? reportees { get; set; }

    }
}
