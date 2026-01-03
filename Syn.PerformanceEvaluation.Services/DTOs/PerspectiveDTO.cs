
using System.ComponentModel.DataAnnotations;

namespace Syn.PerformanceEvaluation.Entities
{
    public class PerspectiveDTO
    {
        public Guid Goalperspectiveid { get; set; }
        public string? Goalperspectivename { get; set; }
        public bool Deleted { get; set; }
    }
}
