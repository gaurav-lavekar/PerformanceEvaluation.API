using System;
using System.Collections.Generic;

namespace Syn.PerformanceEvaluation.Entities;

public partial class Rating
{
    public Guid Ratingid { get; set; }

    public int? Ratingscale { get; set; }

    public Guid? Ratingcategoryid { get; set; }

    public bool Deleted { get; set; }

    public virtual Ratingcategory? Ratingcategory { get; set; }
}
