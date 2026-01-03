using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Syn.PerformanceEvaluation.Services
{
    public class APIResponse<T>
    {
        public List<T>? records { get; set; }

    }
}
