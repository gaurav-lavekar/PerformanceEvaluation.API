using System;
using System.Collections.Generic;

namespace Syn.PerformanceEvaluation.Entities;

public partial class Assessmentqualitative
{
    public Guid Assessmentqualitativeid { get; set; }

    public Guid? Assessmentid { get; set; }

    public Guid? Qualitativeitemid { get; set; }

    public string? Qualitativeitemcomment { get; set; }

    public int? Qualitativeitemscale { get; set; }

    public bool Deleted { get; set; }

    public string? Qualitativeitemname { get; set; }

    public virtual Assessment? Assessment { get; set; }
}
