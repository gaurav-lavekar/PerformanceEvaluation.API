using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Syn.PerformanceEvaluation.Entities
{
    public class GoalsDTO
    {
        public Guid Goaldetailsid { get; set; }
        public Guid Goalsettingid { get; set; }
        public Guid Employeeid { get; set; }
        public Guid Goalperspectiveid { get; set; }
        public string? Goalperspectivename { get; set; }
        public Guid Financialyearid { get; set; }
        public string? financialyear { get; set; }
        public string? Goaldescription { get; set; }
        public DateTime? Goalstartdate { get; set; }
        public DateTime? Goalenddate { get; set; }
        public string? Goalmeasurementunit { get; set; }
        public string? Goaltargetvalue { get; set; }
        public string? Goalstatus { get; set; }
        public string? Createdby { get; set; }
        public bool Deleted { get; set; } 

    }
}
