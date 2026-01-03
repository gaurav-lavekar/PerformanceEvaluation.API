using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Syn.PerformanceEvaluation.Entities
{
    public class CategoryDTO
    {
        public Guid Ratingcategoryid { get; set; }
        public string? Ratingcategoryname { get; set; } 
        public bool Deleted  { get; set; }
    }
}
