using System;
using System.Collections.Generic;

namespace Syn.PerformanceEvaluation.Entities;

public partial class Assessmentdetail
{
    public Guid Assessmentdetailsid { get; set; }

    public Guid? Assessmentid { get; set; }

    public Guid? Goalsettingid { get; set; }

    public string? Appraisercomments { get; set; }

    public bool Deleted { get; set; }

    public string? Appraiseecomments { get; set; }

    public string? Actual { get; set; }

    public int? Selfrating { get; set; }

    public int? Appraiserrating { get; set; }

    public virtual Assessment? Assessment { get; set; }

    public virtual Goalsetting? Goalsetting { get; set; }
}
