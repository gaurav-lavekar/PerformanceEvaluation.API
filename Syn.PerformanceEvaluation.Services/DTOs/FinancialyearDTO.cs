using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Syn.PerformanceEvaluation.Entities
{
    public class FinancialyearDTO
    {
        public Guid Financialyearid { get; set; }
        public string? financialyear { get; set; }
        public bool Deleted { get; set; }
    }
}
