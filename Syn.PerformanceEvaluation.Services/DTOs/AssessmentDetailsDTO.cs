using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Syn.PerformanceEvaluation.Entities
{
    public class AssessmentDetailsDTO
    {
        public Guid Assessmentdetailsid { get; set; }
        public Guid Assessmentid { get; set; }
        public Guid Goalsettingid { get; set; }
        public int? Selfrating { get; set; }
        public string? Actual { get; set; }
        public int Appraiserrating { get; set; }
        public string? Appraisercomments { get; set; }
        public string? Appraiseecomments { get; set; }
        public bool Deleted { get; set; }
    }
}
