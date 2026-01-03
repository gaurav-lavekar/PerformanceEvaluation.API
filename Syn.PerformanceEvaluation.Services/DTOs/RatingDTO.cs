
using System.ComponentModel.DataAnnotations;

namespace Syn.PerformanceEvaluation.Entities
{
    public class RatingDTO
    {
        public Guid Ratingid { get; set; }
        public int Ratingscale { get; set; }
        public Guid Ratingcategoryid { get; set; }
        public string? Ratingcategory { get; set; }        
        public bool Deleted { get; set; }
    }
}
