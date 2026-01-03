using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Syn.PerformanceEvaluation.Entities
{
    public class QualitativeDTO
    {
        public Guid Assessmentqualitativeid { get; set; }
        public Guid Assessmentid { get; set; }
        public Guid Qualitativeitemid { get; set; }
        public string? Qualitativeitemname { get; set; }
        public int Qualitativeitemscale { get; set; }
        public string? Qualitativeitemcomment { get; set; }
        public bool Deleted { get; set; }
    }
}
