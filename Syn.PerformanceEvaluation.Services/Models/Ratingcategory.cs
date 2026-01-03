using System;
using System.Collections.Generic;

namespace Syn.PerformanceEvaluation.Entities;

public partial class Ratingcategory
{
    public Guid Ratingcategoryid { get; set; }

    public string? Ratingcategoryname { get; set; }

    public bool Deleted { get; set; }

    public virtual ICollection<Rating> Ratings { get; set; } = new List<Rating>();
}
